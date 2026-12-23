<?php
// KOCH Engineering - private status page for the add-ons' problem reports. Only for Henrik.
//
// Shows sends that started but never finished, the reports that arrived (with Download), and requests.log.
// It only reads data/ - it changes and deletes nothing. Not linked from anywhere; noindex.
//
// Password: the first visit after the upload asks for one (at least 10 characters) and keeps only its hash in
// data/status.pass. To choose a new one, delete data/status.pass on the web host and open the page again.
// After 10 wrong passwords in a row the page refuses for 15 minutes.

const KEEP_DAYS = 90;
date_default_timezone_set('Europe/Copenhagen');
header('X-Robots-Tag: noindex, nofollow');
header('Cache-Control: no-store');
header('X-Content-Type-Options: nosniff');
header('X-Frame-Options: DENY');
header("Content-Security-Policy: default-src 'none'; style-src 'unsafe-inline'; form-action 'self'");

$data = __DIR__ . '/data';
if (!is_dir($data)) mkdir($data, 0700, true);
if (!is_file("$data/.htaccess")) file_put_contents("$data/.htaccess", "Require all denied\nDeny from all\n");
$passFile = "$data/status.pass";
$failFile = "$data/status.fails";

session_set_cookie_params(['lifetime' => 0, 'path' => dirname($_SERVER['SCRIPT_NAME']) . '/', 'secure' => !empty($_SERVER['HTTPS']),
                           'httponly' => true, 'samesite' => 'Strict']);
session_name('kochstatus');
session_start();

function h($s): string { return htmlspecialchars((string)$s, ENT_QUOTES, 'UTF-8'); }
function page(string $title, string $body): void {
    echo '<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"><meta name="robots" content="noindex,nofollow">'
       . '<meta name="viewport" content="width=device-width,initial-scale=1"><title>' . h($title) . '</title><style>'
       . 'body{font:14px/1.45 system-ui,Segoe UI,sans-serif;margin:24px;color:#1d1d1f;background:#fafafa}'
       . 'h1{font-size:20px;margin:0 0 4px}h2{font-size:16px;margin:28px 0 8px}small,.dim{color:#6e6e73}'
       . 'table{border-collapse:collapse;width:100%;background:#fff;border:1px solid #ddd}'
       . 'th,td{text-align:left;padding:6px 10px;border-bottom:1px solid #eee;vertical-align:top}th{background:#f2f2f2;font-weight:600}'
       . 'a.btn,button{display:inline-block;padding:4px 10px;border:1px solid #c45a00;border-radius:4px;color:#c45a00;background:#fff;'
       . 'text-decoration:none;font:inherit;cursor:pointer}pre{background:#fff;border:1px solid #ddd;padding:10px;overflow:auto;font-size:12px}'
       . '.bad{color:#b00020;font-weight:600}.ok{color:#1b7f3a}input{font:inherit;padding:5px 8px}.top{display:flex;justify-content:space-between}'
       . '</style></head><body>' . $body . '</body></html>';
    exit;
}

// too many wrong passwords: wait
$fails = is_file($failFile) ? json_decode((string)file_get_contents($failFile), true) : ['n' => 0, 't' => 0];
if (($fails['n'] ?? 0) >= 10 && time() - ($fails['t'] ?? 0) < 900) page('Locked', '<p>Too many wrong passwords. Try again in 15 minutes.</p>');

// first visit: choose the password
if (!is_file($passFile)) {
    $msg = '';
    if ($_SERVER['REQUEST_METHOD'] === 'POST') {
        $p = (string)($_POST['p'] ?? '');
        if (mb_strlen($p) < 10) $msg = '<p class="bad">At least 10 characters.</p>';
        elseif ($p !== (string)($_POST['p2'] ?? '')) $msg = '<p class="bad">The two are not the same.</p>';
        else {
            file_put_contents($passFile, password_hash($p, PASSWORD_DEFAULT), LOCK_EX);
            session_regenerate_id(true);
            $_SESSION['in'] = true;
            header('Location: ' . $_SERVER['SCRIPT_NAME']);
            exit;
        }
    }
    page('Choose a password', '<h1>Report status - choose a password</h1><p class="dim">Only the hash is kept, in data/status.pass.</p>'
        . $msg . '<form method="post"><p><input type="password" name="p" placeholder="Password" autofocus></p>'
        . '<p><input type="password" name="p2" placeholder="Once more"></p><p><button>Save</button></p></form>');
}

if (isset($_GET['logout'])) { $_SESSION = []; session_destroy(); header('Location: ' . $_SERVER['SCRIPT_NAME']); exit; }

// log in
if (empty($_SESSION['in'])) {
    $msg = '';
    if ($_SERVER['REQUEST_METHOD'] === 'POST') {
        if (password_verify((string)($_POST['p'] ?? ''), trim((string)file_get_contents($passFile)))) {
            @unlink($failFile);
            session_regenerate_id(true);
            $_SESSION['in'] = true;
            header('Location: ' . $_SERVER['SCRIPT_NAME']);
            exit;
        }
        sleep(1);
        $fails = ['n' => ($fails['n'] ?? 0) + 1, 't' => time()];
        file_put_contents($failFile, json_encode($fails), LOCK_EX);
        $msg = '<p class="bad">Wrong password.</p>';
    }
    page('Log in', '<h1>Report status</h1>' . $msg . '<form method="post"><p><input type="password" name="p" placeholder="Password" autofocus></p>'
        . '<p><button>Log in</button></p></form>');
}

// downloads
$idRe = '/^[0-9]{8}-[0-9]{6}-[0-9a-f]{6}$/';
if (isset($_GET['zip'])) {
    $id = (string)$_GET['zip'];
    if (!preg_match($idRe, $id) || !is_file("$data/$id.zip")) { http_response_code(404); page('Not found', '<p>No such report.</p>'); }
    $meta = is_file("$data/$id.json") ? json_decode((string)file_get_contents("$data/$id.json"), true) : [];
    $name = preg_replace('/[^0-9A-Za-z .-]/', '', 'KOCH ' . ($meta['product'] ?? 'add-on') . ' report ' . $id) . '.zip';
    header('Content-Type: application/zip');
    header('Content-Disposition: attachment; filename="' . $name . '"');
    header('Content-Length: ' . filesize("$data/$id.zip"));
    readfile("$data/$id.zip");
    exit;
}
if (isset($_GET['log'])) {
    header('Content-Type: text/plain; charset=utf-8');
    header('Content-Disposition: attachment; filename="requests.log"');
    foreach (["$data/requests.log.old", "$data/requests.log"] as $f) if (is_file($f)) readfile($f);
    exit;
}

// the page
$kb = fn($n) => number_format($n / 1024, 1) . ' KB';

$pending = [];
foreach (glob("$data/pending/*.json") ?: [] as $f) $pending[] = json_decode((string)file_get_contents($f), true) ?: [];
usort($pending, fn($a, $b) => strcmp($b['time'] ?? '', $a['time'] ?? ''));

$reports = [];
foreach (glob("$data/*.zip") ?: [] as $f) {
    $id = basename($f, '.zip');
    if (!preg_match($idRe, $id)) continue;
    $m = is_file("$data/$id.json") ? (json_decode((string)file_get_contents("$data/$id.json"), true) ?: []) : [];
    $reports[] = $m + ['id' => $id, 'time' => date('Y-m-d H:i:s', filemtime($f)), 'size' => filesize($f)];
}
usort($reports, fn($a, $b) => strcmp($b['id'], $a['id']));

$b = '<div class="top"><div><h1>Report status</h1><small>' . date('Y-m-d H:i:s') . ' · reports are kept ' . KEEP_DAYS . ' days</small></div>'
   . '<div><a class="btn" href="?">Refresh</a> <a class="btn" href="?logout=1">Log out</a></div></div>';

$b .= '<p class="dim">This server takes reports up to ' . h(ini_get('upload_max_filesize')) . ' (upload) / ' . h(ini_get('post_max_size'))
    . ' (whole request); the script itself up to 10 MB. Reports are usually 40-110 KB.</p>';

$b .= '<h2>Started, not finished (' . count($pending) . ')</h2>';
if (!$pending) $b .= '<p class="dim">None - every send that started also arrived.</p>';
else {
    $b .= '<table><tr><th>Started</th><th>Report number</th><th>Add-on</th><th>Expected size</th><th>What it means</th></tr>';
    foreach ($pending as $p)
        $b .= '<tr><td>' . h($p['time'] ?? '') . '</td><td>' . h($p['id'] ?? '') . '</td><td>' . h(($p['product'] ?? '') . ' ' . ($p['version'] ?? ''))
            . '</td><td>' . $kb((int)($p['size'] ?? 0)) . '</td><td class="bad">The add-on said a report was coming, but it never arrived. '
            . 'It is kept on the user\'s PC and sent again at their next Alibre start.</td></tr>';
    $b .= '</table>';
}

$b .= '<h2>Reports received (' . count($reports) . ')</h2>';
if (!$reports) $b .= '<p class="dim">No reports.</p>';
else {
    $b .= '<table><tr><th>Received</th><th>Report number</th><th>Add-on</th><th>Size</th><th>Mail</th><th>From / system</th><th>Description</th><th></th></tr>';
    foreach ($reports as $r)
        $b .= '<tr><td>' . h($r['time']) . '</td><td>' . h($r['id']) . '</td><td>' . h(($r['product'] ?? '?') . ' ' . ($r['version'] ?? ''))
            . '</td><td>' . $kb((int)$r['size']) . '</td><td>' . (!isset($r['mailed']) ? '<span class="dim">?</span>' : ($r['mailed'] ? '<span class="ok">sent</span>' : '<span class="bad">not sent</span>'))
            . '</td><td>' . h($r['email'] ?? '') . (($r['email'] ?? '') !== '' ? '<br>' : '') . '<small>' . h($r['alibre'] ?? '') . '<br>' . h($r['windows'] ?? '') . '</small>'
            . '</td><td>' . nl2br(h($r['note'] ?? '')) . '</td><td><a class="btn" href="?zip=' . h($r['id']) . '">Download</a></td></tr>';
    $b .= '</table>';
}

$lines = is_file("$data/requests.log") ? file("$data/requests.log", FILE_IGNORE_NEW_LINES) : [];
$b .= '<h2>requests.log - last ' . min(60, count($lines)) . ' lines <a class="btn" href="?log=1">Download</a></h2>';
$b .= $lines ? '<pre>' . h(implode("\n", array_reverse(array_slice($lines, -60)))) . '</pre>' : '<p class="dim">Empty.</p>';

page('Report status', $b);
