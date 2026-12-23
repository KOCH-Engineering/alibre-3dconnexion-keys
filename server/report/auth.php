<?php
// KOCH Engineering - login shared by the private pages (status.php, versions.php). Only for Henrik.
//
// Password: the first visit after the upload asks for one (at least 10 characters) and keeps only its hash in
// data/status.pass. To choose a new one, delete data/status.pass on the web host and open the page again.
// After 10 wrong passwords in a row the page refuses for 15 minutes.

if (realpath($_SERVER['SCRIPT_FILENAME'] ?? '') === __FILE__) { http_response_code(404); exit; }   // only included, never opened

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
       . '.bad{color:#b00020;font-weight:600}.ok{color:#1b7f3a}input{font:inherit;padding:5px 8px}.top{display:flex;justify-content:space-between}.on{background:#c45a00;color:#fff}.rel{background:#fff;border:1px solid #ddd;border-top:0}.rel:first-of-type{border-top:1px solid #ddd}.rel summary{padding:7px 10px;cursor:pointer;display:flex;align-items:baseline;list-style:none}.rel summary::before{content:"\25B8";width:16px;flex:none;color:#6e6e73}.rel[open] summary::before{content:"\25BE"}.rel summary::-webkit-details-marker{display:none}.rel .c1{flex:none;min-width:72px;white-space:nowrap;padding-right:6px}.rel .c2{flex:none;width:178px}.rel .c3{flex:1;min-width:0;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.rel[open] summary{background:#f7f7f7}.rel[open] .c3{white-space:normal}.rel .notes{padding:8px 14px 10px 276px}.notes p{margin:0 0 6px}.notes ul{margin:0 0 6px;padding-left:20px}code{background:#f2f2f2;padding:0 3px}'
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
            header('Location: ' . $_SERVER['REQUEST_URI']);
            exit;
        }
    }
    page('Choose a password', '<h1>Report status - choose a password</h1><p class="dim">Only the hash is kept, in data/status.pass.</p>'
        . $msg . '<form method="post"><p><input type="password" name="p" placeholder="Password" autofocus></p>'
        . '<p><input type="password" name="p2" placeholder="Once more"></p><p><button>Save</button></p></form>');
}

if (isset($_GET['logout'])) { $_SESSION = []; session_destroy(); header('Location: ' . $_SERVER['REQUEST_URI']); exit; }

// log in
if (empty($_SESSION['in'])) {
    $msg = '';
    if ($_SERVER['REQUEST_METHOD'] === 'POST') {
        if (password_verify((string)($_POST['p'] ?? ''), trim((string)file_get_contents($passFile)))) {
            @unlink($failFile);
            session_regenerate_id(true);
            $_SESSION['in'] = true;
            header('Location: ' . $_SERVER['REQUEST_URI']);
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

// the links at the top of each private page
function menu(string $here): string {
    $out = '';
    foreach (['status.php' => 'Reports', 'versions.php' => 'Versions'] as $f => $t)
        $out .= $f === $here ? '<a class="btn on" href="' . $f . '">' . $t . '</a> ' : '<a class="btn" href="' . $f . '">' . $t . '</a> ';
    return $out . '<a class="btn" href="?">Refresh</a> <a class="btn" href="?logout=1">Log out</a>';
}

