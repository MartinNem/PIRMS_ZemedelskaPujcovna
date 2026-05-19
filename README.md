# 🌾 Informační systém půjčovny zemědělské techniky

Projekt do předmětu **PIRMS** na **VŠB - Technická univerzita Ostrava**.

## 📝 Popis projektu
Tento systém nahrazuje neefektivní papírovou a telefonní evidenci dostupnosti agrární techniky za moderní, centralizované digitální řešení. Aplikace zajišťuje konzistenci dat o pronajímatelích, nájemcích a kompletním technickém skladu (traktory, kombajny, příslušenství). Implementuje celý životní cyklus výpůjčky: od registrace uživatele, podání žádosti, přes schvalování zaměstnancem s kontrolou dostupnosti kusů v reálném čase, až po fyzické vrácení stroje.

## 🛠️ Použité technologie
* **Jazyk:** C# (.NET Core)
* **Architektura:** ASP.NET Core MVC / Web API
* **Databáze:** MS SQL Server přes Entity Framework Core (Code-First)
* **Komunikace:** Asynchronní zpracování požadavků (async/await), Eager Loading (.Include())

## 📂 Struktura repozitáře
* `/Models` - Datové entity a databázový kontext (`ZemedelskaPujcovnaDbContext`)
* `/Controllers` - Aplikační a business logika transakcí (`VypujckyController`)
* `/Protokol` - Dokumentace projektu ve formátu PDF

## 🚀 Jak spustit projekt lokálně
1. Naklonujte repozitář.
2. V souboru `appsettings.json` upravte Connection String na vaši lokální instanci SQL Serveru.
3. V package Manager Console spusťte příkazy pro vygenerování databáze:
   ```bash
   Update-Database