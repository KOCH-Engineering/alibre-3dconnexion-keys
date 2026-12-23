<?php
// KOCH Engineering - private status page for the add-ons' problem reports. Only for Henrik (login: auth.php).
//
// Shows sends that started but never finished, the reports that arrived (with Download), and requests.log.
// It only reads data/ - it changes and deletes nothing. Not linked from anywhere; noindex.

const KEEP_DAYS = 90;
require __DIR__ . '/auth.php';   // reports and logs: login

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
   . '<div>' . menu('status.php') . '</div></div>';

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
