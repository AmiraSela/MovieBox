# MovieBox

**Autorja:** Amira Sela

MovieBox është një aplikacion universitar për organizimin e një koleksioni filmash. Ai
ofron shfletim publik, llogari me role dhe mjete për administrimin e filmave.

**Aplikacioni në Render:** [moviebox-amira.onrender.com](https://moviebox-amira.onrender.com)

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
migrimet dhe krijon `moviebox.db` sipas nevojës. Vetëm një bazë e re mbushet me filma
shembull; një katalog ekzistues bosh mbetet bosh. Për një bazë të vjetër pa migrime,
ruaj një kopje rezervë dhe ndiq procedurën e migrimit te udhëzuesi më poshtë.

### Llogaria Admin për testim lokal

Përdor User Secrets për kredencialet fillestare të administratorit; mos i vendos në
kod ose në Git:

```powershell
$email = Read-Host "Emaili i administratorit"
$password = Read-Host "Fjalëkalimi i administratorit" -AsSecureString
@{
    "BootstrapAdmin:Email" = $email
    "BootstrapAdmin:Password" = [System.Net.NetworkCredential]::new("", $password).Password
} | ConvertTo-Json -Compress | dotnet user-secrets set --project .\MovieBox.csproj
Remove-Variable email, password
```

Konfiguro të dyja vlerat. Aplikacioni krijon llogarinë Admin gjatë nisjes; regjistrimi
publik nuk mund të japë këtë rol. Rolet e zakonshme krijohen automatikisht. Fjalëkalimi
duhet të ketë të paktën 12 karaktere. Futja e fjalëkalimit është e fshehur, por User
Secrets nuk është ruajtje e enkriptuar. Hiq vlerat e përkohshme pas krijimit të
administratorit me `dotnet user-secrets remove "BootstrapAdmin:Email" --project .\MovieBox.csproj`
dhe `dotnet user-secrets remove "BootstrapAdmin:Password" --project .\MovieBox.csproj`.
Ndryshimi i këtyre vlerave nuk rivendos fjalëkalimin e një llogarie ekzistuese.

Për udhëzime të hollësishme dhe verifikim të sigurt të migrimeve, shih
[udhëzuesin e autentikimit](./specs/001-user-role-auth/quickstart.md).

## Përdorimi

- Vizitorët dhe përdoruesit e regjistruar mund të shfletojnë filmat dhe hollësitë e tyre.
- `User` mund të regjistrohet, të hyjë dhe të dalë, por nuk mund të ndryshojë katalogun.
- `Admin` ka qasje në të gjitha veprimet CRUD të filmave.
- Filtrat e titullit dhe zhanrit pranojnë përputhje të pjesshme pa dallim të shkronjave
  të mëdha e të vogla. Filtrat e kombinuar zbatohen së bashku.
- Lista ruan renditjen zbritëse sipas vitit; butoni i pastrimit kthen të gjithë katalogun.
- Nëse emaili është regjistruar tashmë, hyr me fjalëkalimin e llogarisë ekzistuese;
  një regjistrim i përsëritur nuk e ndryshon atë. Pas pesë përpjekjesh të pasuksesshme,
  llogaria bllokohet për pesë minuta.

## Testet

Ekzekuto të gjitha testet xUnit nga rrënja e projektit:

```powershell
dotnet test .\tests\MovieBox.Tests\MovieBox.Tests.csproj
```

Testet mbulojnë autentikimin, autorizimin, migrimet, kërkimin, filtrat, renditjen dhe
sjelljen e katalogut. Ato përdorin baza të përkohshme dhe jo `moviebox.db` lokale.

Testimi i fundit automatik lokal më 27 dhjetor 2026: **40 të kaluara, 0 të dështuara,
0 të anashkaluara**. Ky rezultat nuk përfaqëson testim të mjedisit të publikuar.

Sipas raportimit të përdoruesit, për SC-005 të autentikimit të 10 pjesëmarrësit, të
gjithë përdorues për herë të parë, përfunduan regjistrimin, hyrjen dhe daljen pa ndihmë
brenda pesë minutave ([formulari](./specs/001-user-role-auth/usability-test-template.md)).
Kohët individuale nuk janë regjistruar. Për SC-005 të kërkimit, përdoruesi raportoi se
një folës i rrjedhshëm i shqipes shqyrtoi dhe konfirmoi kuptueshmërinë e etiketave,
filtrave, veprimeve dhe mesazheve pa rezultate, si edhe shqyrtoi validimin dhe dallimin
nga katalogu bosh. Këto janë rezultate manuale të raportuara, jo rezultate të testeve
automatike.

## Render Free me Docker

Krijo një Web Service në Render dhe zgjidh Dockerfile-in në rrënjën e depos. Imazhi
dëgjon në `0.0.0.0:$PORT`; nëse `PORT` nuk caktohet lokalisht, përdoret porta `10000`.
Render përfundon TLS-në për lidhjet HTTPS. Përdor URL-në publike HTTPS të Render për
regjistrim dhe hyrje.
Cookie-ja e autentikimit e Identity shënohet `Secure` në mjedisin `Production`; në
mjediset e tjera siguria e saj ndjek skemën e kërkesës për të ruajtur zhvillimin lokal.

SQLite përdor `/tmp/moviebox.db`, një shteg të shkrueshëm brenda kontejnerit. Kjo bazë
është e përkohshme: hapësira e Render Free nuk garanton ruajtjen e saj pas rinisjes ose
publikimit të ri. Përdore vetëm për demonstrim ose testim; filmat dhe llogaritë mund të
humbasin. Për të dhëna të qëndrueshme duhet një shërbim ruajtjeje i përshtatshëm.

Nëse nevojitet llogaria fillestare Admin, vendos `BootstrapAdmin__Email` dhe
`BootstrapAdmin__Password` si variabla private të mjedisit në Render. Konfiguroji të dyja
së bashku; mos i vendos në kod, README, imazh Docker ose depo. Mund të mbishkruash
`ConnectionStrings__MovieBoxConnection`, por përdor vetëm një shteg të shkrueshëm.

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

## Krahasimi A/B i mënyrave të zhvillimit

| Aspekti | A: promptim i drejtpërdrejtë | B: zhvillim sipas specifikimit |
|---|---|---|
| Kërkesat | Qëllimi dhe kufizimet përshkruhen në kërkesën e përdoruesit. | Specifikimet në `specs/` regjistrojnë skenarët dhe kriteret e pranimit. |
| Planifikimi | Hapat teknikë duhet të sqarohen gjatë bisedës. | Planet dhe detyrat lidhin kërkesat me skedarët dhe testet përkatëse. |
| Verifikimi | Një përgjigje ose ndryshim kërkon kontroll të veçantë. | Testet xUnit, CI dhe analiza e konvergjencës verifikojnë sjelljen dhe zbulojnë mospërputhje. |
| Kufizimi | Prompti nuk është vetë dokumentacion i qëndrueshëm. | Dokumentet duhet të përditësohen dhe kutitë e shënuara nuk provojnë vetë që kodi funksionon. |

Krahasimi bazohet në dokumentet dhe testet e projektit, jo në një eksperiment të matur
me kohë ose produktivitet.

## Reflektim teknik

MovieBox filloi me një katalog të thjeshtë filmash dhe u zgjerua gradualisht.
Ndarja MVC e mbajti të qartë përgjegjësinë e kontrolluesve, modeleve dhe pamjeve.
ASP.NET Core Identity shmangu krijimin e një mekanizmi të veçantë për fjalëkalimet.
Kufizimi i veprimeve të administratorit në server është më i sigurt sesa vetëm fshehja e butonave.
Migrimet kërkuan kujdes të veçantë për të ruajtur filmat e bazës ekzistuese.
Spec Kit ndihmoi në lidhjen e kërkesave me detyrat dhe rastet e testimit.
Kontrolli i konvergjencës tregoi se një detyrë e shënuar si e përfunduar mund të fshehë një mangësi.
Testet automatike dhe CI ndihmojnë në zbulimin e regresioneve pas ndryshimeve.
Vendosja në Azure mbetet e bllokuar nga kufizimet e kuotës së abonimit Azure for Students.
