# Лабораториялық жұмыс №12
.NET 8 SDK және Google Chrome орнатыңыз. Терминалда осы папканы ашыңыз:

```sh
dotnet restore
dotnet test --logger "trx;LogFileName=lab12.trx" --results-directory TestResults
```

4 тест орындалады. TRX есебі TestResults ішінде, сәтсіз тест скриншоттары NUnit жұмыс каталогындағы Screenshots папкасында сақталады. Selenium Manager ChromeDriver-ді автоматты түрде табады немесе жүктейді (интернет қажет). Visual Studio арқылы csproj файлын ашып, Test Explorer → Run All орындауға болады.

Бұл ортада .NET SDK жоқ, сондықтан нақты тест нәтижелері алынбаған.
