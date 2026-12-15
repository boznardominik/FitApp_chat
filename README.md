some commands:

Stop-Process -Id 23113 -Force

Get-Process dotnet

dodajanje samo v to sejo
$env:OPENAI_API_KEY= ""



ZA trajno dodajnaje
setx OPENAI_API_KEY "tvoj_api_kljuc"
preverjanje
echo %OPENAI_API_KEY%
