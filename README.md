# MovieBox

**Autorja:** Amira Sela

MovieBox është një aplikacion universitar për organizimin e një koleksioni filmash. Ai
ofron shfletim publik, llogari me role dhe mjete për administrimin e filmave.

## Veçoritë

- Regjistrim, hyrje dhe dalje me ASP.NET Core Identity.
- Rolet `Admin` dhe `User`; regjistrimet e reja marrin automatikisht rolin `User`.
- Administratori mund të krijojë, shohë, përditësojë dhe fshijë filma.
- Të gjithë vizitorët dhe përdoruesit mund të shohin listën dhe hollësitë e filmave.
- Kërkim sipas titullit dhe zhanrit, filtra për filmat e parë dhe të paparë, si dhe
  pastrim i filtrave.
- Renditje e filmave sipas vitit, nga më i riu te më i vjetri.
- Validim dhe ndërfaqe në gjuhën shqipe.
- Teste automatike xUnit dhe integrim i vazhdueshëm me GitHub Actions.

## Teknologjitë

- ASP.NET Core 10 MVC dhe C#
- Entity Framework Core 10
- SQLite
- Bootstrap
- ASP.NET Core Identity
- xUnit dhe GitHub Actions

## Instalimi dhe ekzekutimi lokal

Kërkohet .NET 10 SDK. Nga PowerShell:

```powershell
git clone https://github.com/AmiraSela/MovieBox.git
Set-Location MovieBox
dotnet restore
dotnet run --project .\MovieBox.csproj
```

Hap adresën lokale që shfaq `dotnet run` në terminal. Në nisje, aplikacioni zbaton
migrimet e bazës së të dhënave dhe krijon `moviebox.db` sipas nevojës. Nëse katalogu
është bosh, shtohen disa filma shembull.

### Llogaria Admin për testim lokal

Përdor User Secrets për kredencialet fillestare të administratorit; mos i vendos në
kod ose në Git:

```powershell
dotnet user-secrets init --project .\MovieBox.csproj
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project .\MovieBox.csproj
dotnet user-secrets set "BootstrapAdmin:Password" "<fjalëkalim-i-fortë-me-të-paktën-12-karaktere>" --project .\MovieBox.csproj
```

Konfiguro të dyja vlerat. Aplikacioni krijon llogarinë Admin gjatë nisjes; regjistrimi
publik nuk mund të japë këtë rol. Rolet e zakonshme krijohen automatikisht. Fjalëkalimi
duhet të ketë të paktën 12 karaktere.

Për udhëzime të hollësishme dhe verifikim të sigurt të migrimeve, shih
[udhëzuesin e autentikimit](./specs/001-user-role-auth/quickstart.md).

## Përdorimi

- Vizitorët dhe përdoruesit e regjistruar mund të shfletojnë filmat dhe hollësitë e tyre.
- `User` mund të regjistrohet, të hyjë dhe të dalë, por nuk mund të ndryshojë katalogun.
- `Admin` ka qasje në të gjitha veprimet CRUD të filmave.
- Filtrat e titullit dhe zhanrit pranojnë përputhje të pjesshme pa dallim të shkronjave
  të mëdha e të vogla. Filtrat e kombinuar zbatohen së bashku.
- Lista ruan renditjen zbritëse sipas vitit; butoni i pastrimit kthen të gjithë katalogun.

## Testet

Ekzekuto të gjitha testet xUnit nga rrënja e projektit:

```powershell
dotnet test .\tests\MovieBox.Tests\MovieBox.Tests.csproj
```

Paketa aktuale përmban **31 teste** për autentikimin, autorizimin, migrimet, kërkimin,
filtrat, renditjen dhe sjelljen e katalogut.

## GitHub Actions dhe Spec Kit

Workflow-i [CI](./.github/workflows/ci.yml) ekzekutohet për dërgimet në `main` dhe për
Pull Request-et që synojnë `main`. Ai përdor .NET 10 për të rikthyer paketat, ndërtuar
projektin dhe ekzekutuar testet xUnit.

Dokumentet Spec Kit për kërkesat, planifikimin dhe detyrat gjenden te:

- [Autentikimi dhe rolet](./specs/001-user-role-auth/)
- [Kërkimi dhe filtrimi i filmave](./specs/002-movie-search-filter/)

Për secilën veçori, procesi lidh kërkesat dhe kriteret e pranimit me planin teknik,
detyrat e zbatimit dhe verifikimin.

Konfigurimi i ripërdorshëm i Specify CLI ruhet në `.specify/`, ndërsa aftësitë e
GitHub Copilot për komandat Spec Kit ruhen në `.github/skills/`.

## Promptimi i drejtpërdrejtë dhe zhvillimi i drejtuar nga specifikimi

| Qasja | Dëshmi nga MovieBox | Rezultati praktik |
|---|---|---|
| Promptim i drejtpërdrejtë me AI | Kërkesat fillestare për autentikimin dhe kërkimin u shprehën si udhëzime në gjuhë natyrore. | Një mënyrë e drejtpërdrejtë për të përshkruar qëllimin dhe kufizimet; prompti vetë nuk krijon automatikisht dokumente të qëndrueshme për gjurmimin e punës. |
| Zhvillim i drejtuar nga specifikimi (SDD) | U krijuan specifikimet, planet dhe listat e detyrave te `specs/001-user-role-auth/` dhe `specs/002-movie-search-filter/`; zbatimi u kontrollua me 31 teste dhe CI. | Kërkesat u ndanë në hapa të verifikueshëm, me lidhje më të qarta mes sjelljes së kërkuar, zbatimit dhe testeve. |

Në këtë projekt, promptimi shërbeu për të nisur dhe sqaruar kërkesat, ndërsa Spec Kit i
ktheu ato në dokumente pune dhe kritere të kontrollueshme. Testet dhe CI ofrojnë mënyrë
të përsëritshme për të kontrolluar funksionalitetin ekzistues. Përvoja tregon gjithashtu
se gatishmëria e kodit nuk garanton publikim: vendosja në Azure mbetet e bllokuar nga
kufizimet e kuotës së abonimit Azure for Students.

## Vendosja në Azure

Aktualisht nuk është vendosur asnjë burim Azure. Kuota e disponueshme e App Service në
abonimin Azure for Students nuk mjafton për vendosjen e aplikacionit. Nuk është krijuar
burim me pagesë dhe aplikacioni nuk është publikuar.

Workflow-i [CD për Azure App Service](./.github/workflows/azure-cd.yml) është manual
dhe i çaktivizuar si parazgjedhje. Ai kërkon që të jenë konfiguruar:

1. Variabla e depos `AZURE_DEPLOYMENT_ENABLED=true`.
2. Variabla e depos `AZURE_WEBAPP_NAME` me emrin e aplikacionit ekzistues.
3. Sekreti i depos `AZURE_WEBAPP_PUBLISH_PROFILE` me profilin e publikimit.
4. Konfirmimi `enable_deployment` gjatë nisjes manuale të workflow-it.

Mos e aktivizo workflow-in derisa abonimi të ketë kuotë dhe objektivi i App Service të
jetë konfiguruar e miratuar. Për SQLite në App Service, cakto veçmas cilësimin
`ConnectionStrings__MovieBoxConnection` me vlerën `Data Source=/home/data/moviebox.db`.
Aplikacioni krijon drejtorinë e bazës së të dhënave gjatë nisjes; kjo nuk krijon vetë
burime Azure.
