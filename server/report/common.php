<?php
// KOCH Engineering - what the report pages share: look, session, helpers. The login itself is in auth.php.
// versions.php is public and uses only this; status.php needs the login (auth.php).

if (realpath($_SERVER['SCRIPT_FILENAME'] ?? '') === __FILE__) { http_response_code(404); exit; }   // only included, never opened

date_default_timezone_set('Europe/Copenhagen');
header('Cache-Control: no-store');
header('X-Content-Type-Options: nosniff');
header('X-Frame-Options: DENY');
header("Content-Security-Policy: default-src 'none'; style-src 'unsafe-inline'; form-action 'self'");

$data = __DIR__ . '/data';
if (!is_dir($data)) mkdir($data, 0700, true);
if (!is_file("$data/.htaccess")) file_put_contents("$data/.htaccess", "Require all denied\nDeny from all\n");

session_set_cookie_params(['lifetime' => 0, 'path' => dirname($_SERVER['SCRIPT_NAME']) . '/', 'secure' => !empty($_SERVER['HTTPS']),
                           'httponly' => true, 'samesite' => 'Strict']);
session_name('kochstatus');
session_start();
if (isset($_GET['logout'])) { $_SESSION = []; session_destroy(); header('Location: ' . $_SERVER['SCRIPT_NAME']); exit; }

function logged_in(): bool { return !empty($_SESSION['in']); }

// the links at the top of a page for Henrik
function menu(string $here): string {
    $out = '';
    foreach (['status.php' => 'Reports', 'versions.php' => 'Versions'] as $f => $t)
        $out .= $f === $here ? '<a class="btn on" href="' . $f . '">' . $t . '</a> ' : '<a class="btn" href="' . $f . '">' . $t . '</a> ';
    return $out . '<a class="btn" href="?">Refresh</a> <a class="btn" href="' . $here . '?logout=1">Log out</a>';
}

function h($s): string { return htmlspecialchars((string)$s, ENT_QUOTES, 'UTF-8'); }
// the server's own copy of each script (short SHA-256 and time) - to see at a glance which files are up to date
function server_files(): array {
    $out = [];
    foreach (glob(__DIR__ . '/*.php') ?: [] as $f) $out[basename($f)] = ['sha' => substr(hash_file('sha256', $f), 0, 12), 'time' => date('Y-m-d H:i', filemtime($f))];
    ksort($out);
    return $out;
}
function files_line(): string {
    $p = [];
    foreach (server_files() as $n => $f) $p[] = h($n) . ' <code>' . $f['sha'] . '</code> ' . $f['time'];
    return '<p class="dim" style="margin-top:28px;font-size:12px">Server files: ' . implode(' · ', $p) . '</p>';
}

function page(string $title, string $body, string $css = ''): void {   // $css: the page's own styles
    global $public;
    echo '<!DOCTYPE html><html lang="en"><head><meta charset="utf-8">' . (empty($public) ? '<meta name="robots" content="noindex,nofollow">' : '')
       . '<meta name="viewport" content="width=device-width,initial-scale=1"><title>' . h($title) . '</title><style>'
       . 'body{font:14px/1.45 system-ui,Segoe UI,sans-serif;margin:24px;color:#1d1d1f;background:#fafafa}'
       . 'h1{font-size:20px;margin:0 0 4px}h2{font-size:16px;margin:28px 0 8px}small,.dim{color:#6e6e73}'
       . 'table{border-collapse:collapse;width:100%;background:#fff;border:1px solid #ddd}'
       . 'th,td{text-align:left;padding:6px 10px;border-bottom:1px solid #eee;vertical-align:top}th{background:#f2f2f2;font-weight:600}'
       . 'a.btn,button{display:inline-block;padding:4px 10px;border:1px solid #c45a00;border-radius:4px;color:#c45a00;background:#fff;'
       . 'text-decoration:none;font:inherit;cursor:pointer}pre{background:#fff;border:1px solid #ddd;padding:10px;overflow:auto;font-size:12px}'
       . '.bad{color:#b00020;font-weight:600}.ok{color:#1b7f3a}input{font:inherit;padding:5px 8px}.top{display:flex;justify-content:space-between}.on{background:#c45a00;color:#fff}.notes p{margin:0 0 6px}.notes ul{margin:0 0 6px;padding-left:20px}code{background:#f2f2f2;padding:0 3px}'
       . $css . '</style></head><body>' . $body . (logged_in() ? files_line() : '') . '</body></html>';
    exit;
}

