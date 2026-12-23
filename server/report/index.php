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
    step($code . ' ' . (!$a['ok'] ? $a['error'] : (isset($a['hello']) ? $a['note'] : 'saved as ' . $a['id'] . ', mail ' . ($a['mailed'] ? 'sent' : 'NOT sent'))));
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

// GET ?files: the scripts' short SHA-256, so it can be checked from outside which files are up to date.
// Only hashes of the scripts (they are public on GitHub) - nothing about reports.
if (($_SERVER['REQUEST_METHOD'] ?? '') === 'GET' && isset($_GET['files'])) {
    $out = [];
    foreach (glob(__DIR__ . '/*.php') ?: [] as $f) $out[basename($f)] = substr(hash_file('sha256', $f), 0, 12);
    ksort($out);
    echo json_encode(['files' => $out]);
    exit;
}

if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    done(405, ['ok' => false, 'error' => 'This address receives problem reports from the KOCH Engineering add-ons for Alibre Design.']);
}
if (($_SERVER['HTTP_X_KOCH_REPORT'] ?? '') !== '1') {
    done(403, ['ok' => false, 'error' => 'Not a report.']);
}

// old reports, their notes and rate files go
if (!is_dir("$data/pending")) mkdir("$data/pending", 0700);
foreach (array_merge(glob("$data/*.zip") ?: [], glob("$data/*.json") ?: [], glob("$data/pending/*.json") ?: []) as $f)
    if (filemtime($f) < time() - KEEP_DAYS * 86400) @unlink($f);
foreach (glob("$data/rate/*") ?: [] as $f) if (filemtime($f) < time() - 7200) @unlink($f);

// larger than PHP takes at all: then PHP drops the whole upload, fields included - say so, not just "no file"
function ini_bytes(string $v): int { $n = (int)$v; $u = strtolower(substr(trim($v), -1));
    return $u === 'g' ? $n << 30 : ($u === 'm' ? $n << 20 : ($u === 'k' ? $n << 10 : $n)); }
if ((int)($_SERVER['CONTENT_LENGTH'] ?? 0) > ini_bytes((string)ini_get('post_max_size')) && ini_bytes((string)ini_get('post_max_size')) > 0)
    done(413, ['ok' => false, 'error' => 'The report is larger than this server takes (' . ini_get('post_max_size') . ').']);

// The add-on's report number: made by the add-on, so the "hello" and the upload can be matched
$rid = preg_match('/^[0-9]{8}-[0-9]{6}-[0-9a-f]{6}$/', $_POST['rid'] ?? '') ? $_POST['rid'] : '';

// "hello" before the upload: a small request that says a report is coming. It is logged and kept in data/pending
// until the report arrives - so a send that breaks off on the way still shows (status.php).
if (($_POST['action'] ?? '') === 'hello') {
    if ($rid === '') done(400, ['ok' => false, 'error' => 'No report number.']);
    if (count(glob("$data/pending/*.json") ?: []) >= 500) done(429, ['ok' => false, 'error' => 'Too many unfinished reports.']);
    $size = max(0, (int)($_POST['size'] ?? 0));
    file_put_contents("$data/pending/$rid.json", json_encode([
        'id' => $rid, 'time' => date('Y-m-d H:i:s'),
        'product' => in_array($_POST['product'] ?? '', PRODUCTS, true) ? $_POST['product'] : 'unknown add-on',
        'version' => preg_match('/^[0-9][0-9.]{0,14}$/', $_POST['version'] ?? '') ? $_POST['version'] : '?',
        'size' => $size]));
    done(200, ['ok' => true, 'hello' => $rid, 'note' => 'started ' . $rid . ', expects ' . round($size / 1024, 1) . ' KB']);
}

// rate limit per sender (the IP address is only kept as a hash, for two hours)
$rate = "$data/rate/" . hash('sha256', ($_SERVER['REMOTE_ADDR'] ?? '') . date('YmdH'));
$count = is_file($rate) ? (int)file_get_contents($rate) : 0;
if ($count >= PER_HOUR) done(429, ['ok' => false, 'error' => 'Too many reports from here this hour - please try again later.']);

// the file
$up = $_FILES['report'] ?? null;
if (!$up) done(400, ['ok' => false, 'error' => 'No report file received.' . ($rid !== '' ? " ($rid)" : '')]);
if ($up['error'] !== UPLOAD_ERR_OK) {
    $why = [UPLOAD_ERR_INI_SIZE => 'larger than the server allows', UPLOAD_ERR_FORM_SIZE => 'too large',
            UPLOAD_ERR_PARTIAL => 'only part of it arrived - the connection broke during the upload',
            UPLOAD_ERR_NO_FILE => 'no file in the upload', UPLOAD_ERR_NO_TMP_DIR => 'server has no temp folder',
            UPLOAD_ERR_CANT_WRITE => 'server could not write it', UPLOAD_ERR_EXTENSION => 'stopped by a PHP extension'];
    done(400, ['ok' => false, 'error' => 'The report file did not arrive whole: ' . ($why[$up['error']] ?? 'error ' . $up['error']) . ($rid !== '' ? " ($rid)" : '')]);
}
step('received ' . ($rid !== '' ? "$rid, " : '') . round($up['size'] / 1024, 1) . ' KB');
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

$id = ($rid !== '' && !is_file("$data/$rid.zip")) ? $rid : date('Ymd-His') . '-' . bin2hex(random_bytes(3));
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

// what status.php shows; the unfinished mark goes
file_put_contents("$data/$id.json", json_encode(['id' => $id, 'time' => date('Y-m-d H:i:s'), 'product' => $product,
    'version' => $version, 'size' => (int)$up['size'], 'mailed' => (bool)$sent, 'email' => $email,
    'alibre' => $alibre, 'windows' => $windows, 'note' => mb_substr($note, 0, 600)]));
if ($rid !== '') @unlink("$data/pending/$rid.json");

// the report is saved either way; the mail is the notice
done(200, ['ok' => true, 'id' => $id, 'mailed' => (bool)$sent]);
