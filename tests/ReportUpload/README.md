# Test: sending a problem report step by step (ReportUpload.Upload) and the server's requests.log

Runs the **built** Core DLL against the real server script, started locally with PHP:

    mkdir -p /tmp/phpt/report && cp ../../server/report/index.php /tmp/phpt/report/
    php -S 127.0.0.1:8099 -t /tmp/phpt &
    zip /tmp/phpt/t.zip <any file>
    dotnet restore --source /tmp/emptyfeed && dotnet build --no-restore
    NO_PROXY='*' dotnet run --no-build -- http://127.0.0.1:8099/report/index.php http://127.0.0.1:8098/report/index.php
    cat /tmp/phpt/report/data/requests.log

Expected: 8099 -> every step logged, "server answered 200", answer ok:true, and two lines in requests.log
(request + "200 saved as …"); 8098 (nothing there) -> the steps up to "sending failed - … refused".
(Mail is "NOT sent" locally - there is no mail server.)
