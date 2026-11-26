# Products API (NZTP 01)

REST API do zarządzania produktami, zbudowane w ASP.NET Core 10 z EF Core i PostgreSQL.

## Architektura (N-Layer)

| Warstwa | Projekt | Odpowiedzialność |
|---|---|---|
| Prezentacji | `src/Products.Api` | Kontrolery, kody statusu HTTP, zamiana błędów na odpowiedzi problem details |
| Logiki biznesowej | `src/Products.Business` | Serwisy, walidacja reguł domenowych, DTO, limity cen dla kategorii |
| Dostępu do danych | `src/Products.DataAccess` | `DbContext` EF Core, repozytoria, migracje, historia zmian |

Zależności idą tylko w jedną stronę: `Api → Business → DataAccess`.

## Punkty końcowe

| Operacja | Metoda | Endpoint |
|---|---|---|
| Lista produktów (id, nazwa, cena) | GET | `/api/v1/products` |
| Szczegóły produktu | GET | `/api/v1/products/{id}` |
| Dodanie produktu | POST | `/api/v1/products` |
| Aktualizacja produktu | PUT | `/api/v1/products/{id}` |
| Usunięcie produktu | DELETE | `/api/v1/products/{id}` |
| Historia zmian produktu | GET | `/api/v1/products/{id}/history` |
| Lista zabronionych fraz | GET | `/api/v1/forbidden-phrases` |
| Pobranie zabronionej frazy | GET | `/api/v1/forbidden-phrases/{id}` |
| Dodanie zabronionej frazy | POST | `/api/v1/forbidden-phrases` |
| Usunięcie zabronionej frazy | DELETE | `/api/v1/forbidden-phrases/{id}` |

## Reguły biznesowe

- **Nazwa**: wymagana; od 3 do 20 znaków; tylko litery i cyfry; unikalna (bez względu na wielkość liter); nie może zawierać żadnej zabronionej frazy (bez względu na wielkość liter).
- **Kategoria**: `Electronics`, `Books` lub `Clothing`.
- **Cena**: musi mieścić się w przedziale dla danej kategorii i mieć najwyżej 2 miejsca po przecinku. Przedziały są ustawione w `appsettings.json`, w sekcji `PriceLimits`:
  - Elektronika (`Electronics`): 50–50 000 PLN
  - Książki (`Books`): 5–500 PLN
  - Odzież (`Clothing`): 10–5 000 PLN
- **Ilość**: liczba całkowita, co najmniej 0.
- **Zabronione frazy**: przechowywane w bazie danych i zarządzane przez API. Zmiany działają od razu, bez restartu aplikacji.
- **Historia zmian**: `ProductHistoryInterceptor` w warstwie dostępu do danych zapisuje każde dodanie, edycję i usunięcie produktu w tej samej transakcji co sama zmiana.
  - Dla każdej zmienionej właściwości zapisywana jest stara i nowa wartość.
  - Historia zostaje zachowana po usunięciu produktu.

Odrzucone żądanie zwraca `400` z `ValidationProblemDetails`. Klucze w `errors` to nazwy pól, więc widać, które pole trzeba poprawić. Przykład:

```json
{ "status": 400, "errors": { "name": ["Name may contain only letters and digits."], "price": ["Price for category Books must be between 5 and 500 PLN."] } }
```

## Uruchomienie (Docker)

Wszystko działa w Dockerze. Wystarczy, że Docker jest uruchomiony.

```bash
docker compose up -d --build              # PostgreSQL + API pod adresem http://localhost:5120
docker compose down                       # zatrzymanie (z -v usuwa też wolumen z bazą danych)
```

Migracje bazy danych wykonują się przy starcie API. Przykładowe żądania są w `src/Products.Api/Products.Api.http`. W trybie Development, którego używa docker compose, API udostępnia też:
- Swagger UI pod adresem `http://localhost:5120/swagger`
- dokument OpenAPI pod adresem `http://localhost:5120/openapi/v1.json`

## Testy

Testy integracyjne to scenariusze BDD napisane w Reqnroll (następcy SpecFlow), w katalogu `tests/Products.IntegrationTests/Features`. Komunikują się z API przez HTTP za pomocą klientów Refit i działają na prawdziwej bazie PostgreSQL.

```bash
docker compose run --rm --build tests
```

Kontener z testami używa własnej bazy (`productsdb_tests`) na serwerze PostgreSQL z docker compose, więc uruchomienie testów nigdy nie narusza danych API.

Testy można też uruchomić poza Dockerem poleceniem `dotnet test`. Jeśli zmienna `TESTS_DATABASE_CONNECTION_STRING` nie jest ustawiona, testy same uruchamiają tymczasowy PostgreSQL przez Testcontainers, więc Docker i tak musi działać.

## Uruchomienie bez Dockera (opcjonalnie)

```bash
docker compose up -d postgres             # tylko baza danych
dotnet run --project src/Products.Api     # http://localhost:5120
```

## Migracje

```bash
dotnet tool restore
dotnet ef migrations add <Nazwa> --project src/Products.DataAccess --startup-project src/Products.Api
```
