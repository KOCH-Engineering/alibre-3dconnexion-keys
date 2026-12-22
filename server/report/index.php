<?php
// KOCH Engineering - receives problem reports from the KOCH Alibre add-ons (3Dconnexion Keys, Export Parts, Send to Slicer, KOCH Tools)
//
// The add-on sends a report only when the user clicks "Send report". This script checks the upload, keeps the zip in
// data/ (not reachable from the web) and e-mails it to KOCH Engineering. Reports older than 90 days are deleted.
// Install: put this folder as /report/ on koch-engineering.com (Simply.com web host). PHP 7.4 or newer.

const TO_ADDR   = 'mail@koch-engineering.com';
const FROM_ADDR = 'mail@koch-engineering.com';      // an address on the domain, so the mail passes SPF
const MAX_BYTES = 10 * 1024 * 1024;
const PER_HOUR  = 5;                                  // reports per sender per hour
const KEEP_DAYS = 90;
const PRODUCTS  = ['3Dconnexion Keys', 'Export Parts', 'Send to Slicer', 'KOCH Tools'];

date_default_timezone_set('Europe/Copenhagen');
header('Content-Type: application/json; charset=utf-8');
header('X-Content-Type-Options: nosniff');

// One line per request in data/requests.log, so it shows whether an add-on reached the server at all and where it
// stopped (a report from Parallels on a Mac vanished, 2026-12-21). No IP address, no e-mail, no text from the user.
function step(string $what): void {
    $log = __DIR__ . '/data/requests.log';
    if (!is_dir(dirname($log))) return;
    if (is_file($log) && filesize($log) > 1024 * 1024) @rename($log, "$log.old");
    $p = preg_replace('/[^0-9A-Za-z .-]/', '', mb_substr((string)($_POST['product'] ?? ''), 0, 30));
    $v = preg_replace('/[^0-9.]/', '', mb_substr((string)($_POST['version'] ?? ''), 0, 15));
    @file_put_contents($log, date('Y-m-d H:i:s') . '  ' . ($p !== '' ? "$p $v: " : '') . $what . "\n", FILE_APPEND | LOCK_EX);
}

function done(int $code, array $a): void {
    step($code . ' ' . ($a['ok'] ? 'saved as ' . $a['id'] . ', mail ' . ($a['mailed'] ? 'sent' : 'NOT sent') : $a['error']));
    http_response_code($code);
    echo json_encode($a);
    exit;
}

function one_line(string $s, int $max): string {
    $s = preg_replace('/[\x00-\x1F\x7F]+/', ' ', $s);
    return mb_substr(trim($s), 0, $max);
}

// storage, closed to the web
$data = __DIR__ . '/data';
if (!is_dir($data)) mkdir($data, 0700, true);
if (!is_file("$data/.htaccess")) file_put_contents("$data/.htaccess", "Require all denied\nDeny from all\n");
if (!is_dir("$data/rate")) mkdir("$data/rate", 0700);

step('request: ' . ($_SERVER['REQUEST_METHOD'] ?? '?') . ', ' . (int)($_SERVER['CONTENT_LENGTH'] ?? 0) . ' bytes');

if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    done(405, ['ok' => false, 'error' => 'This address receives problem reports from the KOCH Engineering add-ons for Alibre Design.']);
}
if (($_SERVER['HTTP_X_KOCH_REPORT'] ?? '') !== '1') {
    done(403, ['ok' => false, 'error' => 'Not a report.']);
}

// old reports and rate files go
foreach (glob("$data/*.zip") ?: [] as $f) if (filemtime($f) < time() - KEEP_DAYS * 86400) @unlink($f);
foreach (glob("$data/rate/*") ?: [] as $f) if (filemtime($f) < time() - 7200) @unlink($f);

// rate limit per sender (the IP address is only kept as a hash, for two hours)
$rate = "$data/rate/" . hash('sha256', ($_SERVER['REMOTE_ADDR'] ?? '') . date('YmdH'));
$count = is_file($rate) ? (int)file_get_contents($rate) : 0;
if ($count >= PER_HOUR) done(429, ['ok' => false, 'error' => 'Too many reports from here this hour - please try again later.']);

// the file
$up = $_FILES['report'] ?? null;
if (!$up || $up['error'] !== UPLOAD_ERR_OK) done(400, ['ok' => false, 'error' => 'No report file received.']);
if ($up['size'] <= 0 || $up['size'] > MAX_BYTES) done(413, ['ok' => false, 'error' => 'The report is too large.']);
$head = file_get_contents($up['tmp_name'], false, null, 0, 4);
if ($head !== "PK\x03\x04") done(415, ['ok' => false, 'error' => 'The report is not a zip file.']);

// the fields (nothing from them goes into a mail header unchecked)
$product = in_array($_POST['product'] ?? '', PRODUCTS, true) ? $_POST['product'] : 'unknown add-on';
$version = preg_match('/^[0-9][0-9.]{0,14}$/', $_POST['version'] ?? '') ? $_POST['version'] : '?';
$email   = filter_var(trim($_POST['email'] ?? ''), FILTER_VALIDATE_EMAIL) ?: '';
$note    = mb_substr(str_replace("\r", '', (string)($_POST['note'] ?? '')), 0, 4000);
$alibre  = one_line((string)($_POST['alibre'] ?? ''), 120);
$windows = one_line((string)($_POST['windows'] ?? ''), 120);

$id = date('Ymd-His') . '-' . bin2hex(random_bytes(3));
$file = "$data/$id.zip";
if (!move_uploaded_file($up['tmp_name'], $file)) done(500, ['ok' => false, 'error' => 'The report could not be saved.']);
file_put_contents($rate, (string)($count + 1));

// e-mail with the zip attached
$name = 'KOCH ' . $product . ' report ' . $id . '.zip';
$subject = "[$product $version] Problem report $id";
$body = ($note !== '' ? $note : '(no description)') . "\n\n"
      . "Add-on: $product $version\n"
      . ($alibre !== '' ? "Alibre Design: $alibre\n" : '')
      . ($windows !== '' ? "Windows: $windows\n" : '')
      . 'Reply to: ' . ($email !== '' ? $email : '(no address given)') . "\n"
      . "Report: $id (kept on the web server for " . KEEP_DAYS . " days)\n";
$b = 'koch-' . bin2hex(random_bytes(8));
$headers = 'From: KOCH add-on reports <' . FROM_ADDR . ">\r\n"
         . ($email !== '' ? "Reply-To: $email\r\n" : '')
         . "MIME-Version: 1.0\r\n"
         . "Content-Type: multipart/mixed; boundary=\"$b\"";
$msg = "--$b\r\nContent-Type: text/plain; charset=utf-8\r\nContent-Transfer-Encoding: 8bit\r\n\r\n"
     . str_replace("\n", "\r\n", $body) . "\r\n"
     . "--$b\r\nContent-Type: application/zip; name=\"$name\"\r\nContent-Transfer-Encoding: base64\r\n"
     . "Content-Disposition: attachment; filename=\"$name\"\r\n\r\n"
     . chunk_split(base64_encode(file_get_contents($file))) . "--$b--\r\n";
$sent = @mail(TO_ADDR, '=?UTF-8?B?' . base64_encode($subject) . '?=', $msg, $headers, '-f' . FROM_ADDR);

// the report is saved either way; the mail is the notice
done(200, ['ok' => true, 'id' => $id, 'mailed' => (bool)$sent]);
