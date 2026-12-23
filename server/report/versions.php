<?php
// KOCH Engineering - public page: the add-ons' versions, when they were released and what each brought.
// Open to anyone (share the link). Logged in (status.php), Henrik also sees pre-releases, unreleased add-ons,
// reminders and the menu. Only the reports and logs (status.php) need the login.
//
// Asks GitHub itself (the releases the add-ons' own update check reads), kept 15 minutes in data/versions-cache.json
// so GitHub's limit for unsigned requests (60 an hour) is never near. Changes nothing.

$public = true;
require __DIR__ . '/common.php';
$in = logged_in();

const ADDONS = ['3Dconnexion Keys' => 'alibre-3dconnexion-keys', 'Export Parts' => 'alibre-export-parts',
                'Send to Slicer' => 'alibre-send-to-slicer', 'KOCH Tools' => 'alibre-koch-tools'];
const CACHE_MIN = 15;

function github(string $path): array {
    $url = 'https://api.github.com/repos/KOCH-Engineering/' . $path;
    $hdr = ['User-Agent: KOCH-Engineering-status', 'Accept: application/vnd.github+json'];
    if (function_exists('curl_init')) {
        $c = curl_init($url);
        curl_setopt_array($c, [CURLOPT_RETURNTRANSFER => true, CURLOPT_HTTPHEADER => $hdr, CURLOPT_TIMEOUT => 15, CURLOPT_FOLLOWLOCATION => true]);
        $body = curl_exec($c);
        $code = (int)curl_getinfo($c, CURLINFO_RESPONSE_CODE);
        $err = curl_error($c);
        curl_close($c);
    } else {
        $body = @file_get_contents($url, false, stream_context_create(['http' => ['header' => implode("\r\n", $hdr), 'timeout' => 15, 'ignore_errors' => true]]));
        $code = preg_match('#HTTP/\S+ (\d+)#', $http_response_header[0] ?? '', $m) ? (int)$m[1] : 0;
        $err = $body === false ? 'no connection' : '';
    }
    if ($body === false || $code !== 200) return ['error' => 'GitHub answered ' . ($code ?: $err)];
    return ['data' => json_decode($body, true) ?: []];
}

$cacheFile = "$data/versions-cache.json";
$cache = is_file($cacheFile) ? json_decode((string)file_get_contents($cacheFile), true) : null;
$fresh = isset($_GET['fresh']) && ($in || time() - ($cache['at'] ?? 0) > 60);   // others at most once a minute
if (!$cache || $fresh || time() - ($cache['at'] ?? 0) > CACHE_MIN * 60) {
    $new = ['at' => time(), 'repos' => []];
    foreach (ADDONS as $name => $repo) $new['repos'][$repo] = github("$repo/releases?per_page=100");
    // keep the old data for a repo GitHub did not answer for
    foreach ($new['repos'] as $repo => $r) if (isset($r['error']) && isset($cache['repos'][$repo]['data'])) $new['repos'][$repo] = $cache['repos'][$repo] + ['stale' => $r['error']];
    file_put_contents($cacheFile, json_encode($new), LOCK_EX);
    $cache = $new;
}

// the release text (GitHub markdown) as simple HTML: headings, bold, lists, links - everything escaped first
function md(string $t): string {
    $out = ''; $inList = false;
    foreach (preg_split('/\r?\n/', trim($t)) as $line) {
        $l = h(rtrim($line));
        $l = preg_replace('/\*\*(.+?)\*\*/', '<b>$1</b>', $l);
        $l = preg_replace('/`([^`]+)`/', '<code>$1</code>', $l);
        $l = preg_replace('/(?<![\w*])\*([^*\s][^*]*?)\*(?![\w*])/', '<i>$1</i>', $l);
        $l = preg_replace('/\[([^\]]+)\]\((https:\/\/[^\s)]+)\)/', '<a href="$2">$1</a>', $l);
        if (preg_match('/^\s*[-*] (.*)$/', $l, $m)) { if (!$inList) { $out .= '<ul>'; $inList = true; } $out .= '<li>' . $m[1] . '</li>'; continue; }
        if ($inList) { $out .= '</ul>'; $inList = false; }
        if (preg_match('/^#{1,6} (.*)$/', $l, $m)) $out .= '<p><b>' . $m[1] . '</b></p>';
        elseif ($l !== '') $out .= '<p>' . $l . '</p>';
    }
    return $out . ($inList ? '</ul>' : '');
}

$age = function (?string $iso): string {   // 2026-12-19 (4 days ago)
    if (!$iso) return '';
    $t = strtotime($iso);
    $d = (int)floor((strtotime('today') - strtotime(date('Y-m-d', $t))) / 86400);
    return date('Y-m-d', $t) . ' (' . ($d === 0 ? 'today' : ($d === 1 ? 'yesterday' : "$d days ago")) . ')';
};

$when = function (?string $iso): string {
    if (!$iso) return '';
    $t = strtotime($iso);
    $d = (int)floor((time() - $t) / 86400);
    return date('Y-m-d H:i', $t) . ' <small>(' . ($d === 0 ? 'today' : ($d === 1 ? 'yesterday' : "$d days ago")) . ')</small>';
};

$b = '<div class="top"><div><h1>KOCH Engineering add-ons for Alibre Design - versions</h1><small>From GitHub ' . date('Y-m-d H:i', $cache['at'])
   . ' · asked again every ' . CACHE_MIN . ' minutes · <a href="?fresh=1">ask now</a></small></div><div>' . ($in ? menu('versions.php') : '') . '</div></div>';

// overview: what users are offered
$b .= '<h2>' . ($in ? 'What the add-ons offer as update now' : 'Current versions') . '</h2><table><tr><th>Add-on</th><th>Version</th><th>Released</th>' . ($in ? '<th>Note</th>' : '') . '</tr>';
foreach (ADDONS as $name => $repo) {
    $r = $cache['repos'][$repo] ?? [];
    $rel = array_values(array_filter($r['data'] ?? [], fn($x) => !$x['draft']));
    $latest = array_values(array_filter($rel, fn($x) => !$x['prerelease']))[0] ?? null;
    if (!$latest && !$in) continue;   // not released yet: only for Henrik
    $pre = $in ? array_filter($rel, fn($x) => $x['prerelease']) : [];
    $notes = [];
    if (isset($r['error'])) $notes[] = '<span class="bad">' . h($r['error']) . '</span>';
    if (isset($r['stale'])) $notes[] = '<span class="bad">GitHub did not answer (' . h($r['stale']) . ') - older data</span>';
    if ($pre) $notes[] = '<span class="bad">pre-release still there: ' . h(implode(', ', array_map(fn($x) => $x['tag_name'], $pre))) . ' - delete it and its tag after the real release</span>';
    $b .= '<tr><td><b>' . h($name) . '</b><br><small><a href="https://github.com/KOCH-Engineering/' . h($repo) . '/releases">' . h($repo) . '</a></small></td>'
        . '<td>' . ($latest ? '<a href="' . h($latest['html_url']) . '">' . h($latest['tag_name']) . '</a>' : '<span class="dim">not released yet</span>') . '</td>'
        . '<td>' . ($latest ? $when($latest['published_at']) : '') . '</td>' . ($in ? '<td>' . implode('<br>', $notes) . '</td>' : '') . '</tr>';
}
$b .= '</table>';

// history per add-on: one line per release, open it for the whole text (no script - ?open=all opens them all)
$all = isset($_GET['open']);
$first = function (string $t): string {   // the release text's first point, as one plain line
    foreach (preg_split('/\r?\n/', $t) as $l) if (preg_match('/^\s*[-*] (.+)$/', $l, $m)) { $t = $m[1]; break; }
    $t = trim(preg_replace('/[*`#]|\[([^\]]+)\]\([^)]*\)/', '$1', $t));
    return mb_strlen($t) > 120 ? mb_substr($t, 0, 120) . '…' : $t;
};
$b .= '<p>' . ($all ? '<a class="btn" href="versions.php">Close all</a>' : '<a class="btn" href="?open=all">Open all</a>') . '</p>';
foreach (ADDONS as $name => $repo) {
    $rel = array_values(array_filter($cache['repos'][$repo]['data'] ?? [], fn($x) => !$x['draft'] && ($in || !$x['prerelease'])));
    if (!$rel && !$in) continue;
    // the add-on itself folds too: one line with its newest version, open it for the releases
    $top = array_values(array_filter($rel, fn($x) => !$x['prerelease']))[0] ?? null;
    $b .= '<details class="app"' . ($all ? ' open' : '') . '><summary><b>' . h($name) . '</b> <span class="dim">· ' . count($rel) . ' releases'
        . ($top ? ' · newest ' . h($top['tag_name']) . ', ' . $age($top['published_at']) : '') . '</span></summary>';
    if (!$rel) { $b .= '<p class="dim">None.</p></details>'; continue; }
    foreach ($rel as $x) {
        $body = trim((string)$x['body']);
        $b .= '<details class="rel"' . ($all ? ' open' : '') . '><summary><span class="c1"><b>' . h($x['tag_name']) . '</b>'
            . ($x['prerelease'] ? ' <span class="bad">pre</span>' : '') . '</span>'
            . '<span class="c2 dim">' . $age($x['published_at']) . '</span><span class="c3">' . h($first($body)) . '</span></summary>'
            . '<div class="notes">' . ($body !== '' ? md($body) : '<span class="dim">no text</span>')
            . '<small class="dim"><a href="' . h($x['html_url']) . '">On GitHub</a> · Files: ' . h(implode(', ', array_map(fn($a) => $a['name'], $x['assets'] ?? []))) . '</small></div></details>';
    }
    $b .= '</details>';
}

// this page's own look: one line per release in fixed columns (version, date, first line), opened for the text
page('KOCH Engineering add-ons - versions', $b, '.app{margin:14px 0 0}.app>summary{font-size:16px;padding:6px 0;cursor:pointer;list-style:none}.app>summary::before{content:"\\25B8  ";color:#6e6e73}.app[open]>summary::before{content:"\\25BE  "}.app>summary::-webkit-details-marker{display:none}.app[open]>summary{margin-bottom:6px}.rel{background:#fff;border:1px solid #ddd;border-top:0}.rel:first-of-type{border-top:1px solid #ddd}.rel summary{padding:7px 10px;cursor:pointer;display:flex;align-items:baseline;list-style:none}.rel summary::before{content:"\25B8";width:16px;flex:none;color:#6e6e73}.rel[open] summary::before{content:"\25BE"}.rel summary::-webkit-details-marker{display:none}.rel .c1{flex:none;min-width:72px;white-space:nowrap}.rel .c2{flex:none;width:192px}.rel .c3{flex:1;min-width:0;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.rel[open] summary{background:#f7f7f7}.rel[open] .c3{white-space:normal}.rel .notes{padding:8px 14px 10px 290px}');
