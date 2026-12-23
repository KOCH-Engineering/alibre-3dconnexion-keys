<?php
// KOCH Engineering - login for the private pages (status.php). Only for Henrik. versions.php is public (common.php only).
//
// Password: the first visit after the upload asks for one (at least 10 characters) and keeps only its hash in
// data/status.pass. To choose a new one, delete data/status.pass on the web host and open the page again.
// After 10 wrong passwords in a row the page refuses for 15 minutes.

if (realpath($_SERVER['SCRIPT_FILENAME'] ?? '') === __FILE__) { http_response_code(404); exit; }   // only included, never opened

require __DIR__ . '/common.php';
header('X-Robots-Tag: noindex, nofollow');
$passFile = "$data/status.pass";
$failFile = "$data/status.fails";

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

