# ELearning

Platforma e-learningowa tworzona w ramach przedmiotu **Aplikacje webowe w ASP MVC**

Nauczyciele definiują przedmioty i zajęcia oraz dodają do nich dokumenty. Studenci po zalogowaniu przeglądają materiały, do których mają dostęp.

## Technologie

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core + SQL Server 2022 (w Dockerze)
- ASP.NET Core Identity (konta, logowanie, role)
- Bootstrap 5

## Wstępne założenia

- **Role:** administrator, nauczyciel, student.
- **Przedmioty** z opisem i dokumentami, podzielone na **zajęcia** (każde z opisem i dokumentami).
- **Studenci i grupy:** student może należeć do wielu grup, a nauczyciel nadaje grupom dostęp do przedmiotów.
- **Wielu nauczycieli:** każdy widzi tylko swoje przedmioty, grupy i studentów.
- **Wiadomości:** ogólne (strona główna) lub dotyczące konkretnego przedmiotu.
- **Projekty** dla studentów: wysyłanie plików oraz komentarze nauczyciela.
- **Testy:** pytania jednokrotnego i wielokrotnego wyboru oraz z wpisywaną wartością, punktacja i oceny.
- **Pozostałe:** formularz pytań do nauczyciela (e-mail), wyszukiwanie, reset hasła.

## Uruchomienie

Wymagane: .NET 10 SDK i Docker Desktop.

1. Skopiuj `.env.example` jako `.env` i ustaw `DB_PASSWORD` — hasło do bazy w Dockerze (plik `.env` nie trafia do repozytorium).
2. Uruchom bazę danych:

   ```bash
   docker compose up -d
   ```

3. Ustaw connection string w User Secrets (w Visual Studio: PPM na projekt → *Manage User Secrets*, albo w terminalu w folderze `ELearning/ELearning`):

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=ELearning;User Id=sa;Password=<DB_PASSWORD>;TrustServerCertificate=True;MultipleActiveResultSets=true"
   ```

4. Ustaw hasło kont testowych (min. 6 znaków, wielka litera i cyfra):

   ```bash
   dotnet user-secrets set "TestAccounts:Password" "<hasło>"
   ```

5. Uruchom aplikację w Visual Studio (F5) albo w terminalu:

   ```bash
   dotnet run --project ELearning
   ```

Przy starcie aplikacja sama tworzy tabele (migracje). W środowisku Development dodaje też role, konta testowe oraz przykładowe przedmioty i zajęcia.

## Konta testowe

Wszystkie nowo utworzone konta mają hasło z `TestAccounts:Password`. Istniejącym kontom seeder nie zmienia hasła.

| Rola | E-mail |
|---|---|
| Administrator | `admin@elearning.pl` |
| Nauczyciel | `nowak@elearning.pl`, `wisniewska@elearning.pl` |
| Student | `kowalski@elearning.pl`, `zielinska@elearning.pl`, `lewandowski@elearning.pl` |
