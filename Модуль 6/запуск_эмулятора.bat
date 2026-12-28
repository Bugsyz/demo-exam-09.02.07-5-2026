@echo off
cd /d "%~dp0"
"C:\Program Files\Android\Android Studio\jbr\bin\java.exe" "-Djdk.net.unixdomain.tmpdir=C:\Users\Public" -jar TransferSimulator.jar
pause
