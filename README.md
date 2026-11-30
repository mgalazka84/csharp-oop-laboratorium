# Programowanie obiektowe w C# - laboratorium 90 minut

Gotowy, prosty **Dziennik ocen dla .NET 10.0 LTS** do zajęć: klasa i obiekty, kolekcje, wyjątki, wyrażenie lambda, LINQ oraz testy MSTest. Repozytorium zawiera pełny kod końcowy zgodny z instrukcją PDF. Nie musisz tworzyć projektów ani przepisywać konfiguracji.

## Laboratoria Windows Forms

Otwórz [WindowsForms/LaboratoriaWindowsForms.sln](WindowsForms/LaboratoriaWindowsForms.sln) w Visual Studio na Windows z pakietem **.NET desktop development** i SDK **.NET 10**. Po rozpakowaniu repozytorium wybierz projekt, kliknij **Set as Startup Project** i uruchom go klawiszami **Ctrl+F5**.

| Projekt | Zawartość |
| --- | --- |
| [WinFormsStart](WindowsForms/WinFormsStart) | Pierwsze okno, powitanie po wpisaniu imienia i licznik kliknięć z zerowaniem. |
| [KalkulatorWinForms](WindowsForms/KalkulatorWinForms) | Klawiatura ekranowa, cztery działania, przecinek dziesiętny, czyszczenie i usuwanie ostatniego znaku. |
| [DziennikOcen](WindowsForms/DziennikOcen) | Tabela studentów, dialogi dodawania danych, lista ocen i średnia dla wybranego studenta. |

Zacznij od **WinFormsStart**. W Eksploratorze rozwiązań otwórz `Form1.cs` w widoku **View Designer**, aby zobaczyć kontrolki. Wybierz **View Code**, aby prześledzić obsługę kliknięć. Przykładowe dane dziennika dodajesz w aplikacji podczas uruchomionej sesji.

## Szybki start dla studenta

1. Kliknij zielony przycisk **Code → Download ZIP** i **rozpakuj** archiwum. Możesz też użyć [bezpośredniego pobrania ZIP](https://github.com/mgalazka84/csharp-oop-laboratorium/archive/refs/heads/main.zip).
2. Otwórz plik **LaboratoriumOOP.sln** w **Visual Studio 2026**. Poczekaj na przywrócenie pakietów NuGet.
3. W Eksploratorze rozwiązań kliknij prawym przyciskiem **LabObiektowe → Set as Startup Project / Ustaw jako projekt startowy**. Uruchom program przez **Ctrl+F5**.
4. Aby sprawdzić kod, otwórz **Test → Test Explorer / Eksplorator testów** i kliknij **Run All / Uruchom wszystkie**.

**Oczekiwany wynik:** 8 zaliczonych przypadków testowych, 0 niezaliczonych. W kodzie są łącznie 6 metod testowych; dwie używają po dwóch wierszach `DataRow`. To wynik oczekiwany, a nie raport z uruchomienia w środowisku przygotowania materiału.

Pierwsze uruchomienie wymaga internetu do pobrania pakietów. **Nie uruchamiaj pliku rozwiązania wewnątrz archiwum ZIP** - najpierw rozpakuj całość.

## Instrukcja laboratorium

[Otwórz PDF z instrukcją na 90 minut](materialy/Programowanie_obiektowe_CSharp_Laboratorium_90_min.pdf).

Jeśli korzystasz z tego repozytorium, pomiń ręczne tworzenie projektów opisane na stronach 2-3 PDF. Rozwiązanie jest już przygotowane. Na zajęciach czytaj przykłady, zmieniaj podane wartości, obserwuj wyniki i wykonuj zadania samodzielne. Przy porównywaniu z wcześniejszymi etapami pamiętaj, że repozytorium zawiera **wersję końcową**, a PDF pokazuje jej stopniowe budowanie.

## Wymagania

- Visual Studio 2026 w aktualnej wersji stabilnej; wariant materiału: **18.12.0**.
- Zainstalowany składnik **.NET desktop development / Programowanie aplikacji klasycznych dla platformy .NET**.
- **.NET 10 SDK (LTS)**. Plik `global.json` wybiera SDK 10.0.100 lub nowszy stabilny SDK z rodziny 10.0. Możesz zainstalować aktualne wydanie z [oficjalnej strony .NET 10.0](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
- Dostęp do NuGet przy pierwszym przywróceniu zależności. Projekt testowy używa **MSTest.Sdk 4.5.3**; potrzebne składniki zostaną pobrane automatycznie.

Stan wersji w materiale: **17 listopada 2026 r.** Prosta składnia przykładów nie wymaga funkcji Preview.

## Gdzie jest kod?

| Plik | Zawartość |
| --- | --- |
| `LaboratoriumOOP.sln` | Rozwiązanie otwierane w Visual Studio |
| `LabObiektowe/Dziennik.cs` | Klasa przechowująca oceny i kontrolująca poprawność danych |
| `LabObiektowe/Program.cs` | Gotowy przykład uruchamiany w konsoli |
| `LabObiektowe.Tests/DziennikTests.cs` | Testy dodawania, średniej, filtrowania, wyjątków i granic |
| `LabObiektowe.Tests/LabObiektowe.Tests.csproj` | Gotowa konfiguracja MSTest i odwołanie do programu |
| `materialy/Programowanie_obiektowe_CSharp_Laboratorium_90_min.pdf` | Instrukcja, zadania i wyjaśnienia krok po kroku |

## Co pokazuje program?

Program dodaje oceny 1, 3 i 5, liczy średnią, wybiera oceny pozytywne i próbuje dodać niepoprawną ocenę 7. Wyjątek jest obsługiwany, a błędna ocena nie zostaje zapisana.

Oczekiwany tekst w konsoli:

```text
Liczba ocen: 3
Srednia: 3,00
Pozytywne: 3, 5
Blad: ocena musi byc od 1 do 6.
Proba zakonczona.
Liczba po bledzie: 3
```

W zależności od ustawień systemu średnia może być pokazana jako `3.00`.

## Plan 90 minut

| Czas | Temat |
| --- | --- |
| 0-10 min | Pobranie projektu, otwarcie rozwiązania i uruchomienie konsoli |
| 10-25 min | Klasa `Dziennik`, obiekty, prywatna lista i właściwość `LiczbaOcen` |
| 25-40 min | Zakres ocen 1-6, `throw`, `try`, `catch`, `finally` i średnia |
| 40-50 min | Lambda `ocena => ocena >= 2`, `Where` i `ToList` |
| 50-70 min | Trzy pierwsze testy MSTest, schemat Arrange-Act-Assert i kontrolowana zmiana oczekiwania |
| 70-85 min | Testy dla 0, 7, pustego dziennika oraz poprawnych granic 1 i 6 |
| 85-90 min | Uruchomienie całego zestawu i omówienie wyników |

## Najczęstsze problemy

| Problem | Rozwiązanie |
| --- | --- |
| Brak zgodnego SDK | Zainstaluj .NET 10 SDK i zaktualizuj Visual Studio. Sam runtime nie wystarcza. |
| Konsola uruchamia projekt testowy | Ustaw `LabObiektowe` jako projekt startowy. Testy uruchamiaj w Test Explorer. |
| Test Explorer nie pokazuje testów | Poczekaj na przywrócenie NuGet, zapisz pliki i wybierz Build Solution. |
| Kod nie widzi `ThrowsExactly` | Zachowaj gotowy plik projektu testowego. Nie dodawaj pakietów z dawnych poradników. |
| Debugger zatrzymuje się na `throw` | Uruchom konsolę przez Ctrl+F5. Zatrzymanie na rzucanym wyjątku może zależeć od ustawień debuggera. |

## Dla osób używających terminala

Uruchom z głównego folderu repozytorium:

```shell
dotnet run --project LabObiektowe/LabObiektowe.csproj
dotnet run --project LabObiektowe.Tests/LabObiektowe.Tests.csproj
```

Druga komenda uruchamia projekt testowy przez runner dołączony do MSTest.Sdk. Dla osób rozpoczynających naukę zalecana jest obsługa przez Visual Studio opisana wyżej.

## Materiały wyjściowe

- [Testy jednostkowe - Modest Programmer](https://modestprogrammer.pl/testy-jednostkowe-100-procent-tego-co-musisz-o-nich-wiedziec)
- [MSTest Assert - Code4IT](https://www.code4it.dev/blog/mstests-assert-overview/)
- [Obsługa wyjątków - Paweł Łukasiewicz](https://www.plukasiewicz.net/CSharp_dla_poczatkujacych/Obsluga_wyjatkow)
- [Wyrażenia lambda - Paweł Łukasiewicz](https://www.plukasiewicz.net/Artykuly/Wyrazenia_lambda)
- [Kolekcje - Paweł Łukasiewicz](https://www.plukasiewicz.net/Csharp_dla_zaawansowanych/Kolekcje)

Aktualna konfiguracja: [MSTest.Sdk](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-sdk), [asercje MSTest](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-writing-tests-assertions), [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Pełna lista źródeł znajduje się na końcu PDF.
