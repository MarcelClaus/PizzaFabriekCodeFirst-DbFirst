# Pizzafabriek met Entity Framework Core

In deze oefening haal je pizzanamen op met EF Core, op twee manieren:

1. **Database first** (`PizzaEfDbFirst`): de database bestaat al, EF genereert de classes.
2. **Code first** (`PizzaEfCodeFirst`): de classes bestaan al, EF genereert de database.

## Vooraf

- SQL Server draait op `localhost` en de database **Pizzafabriek** is aangemaakt met het SQL-script.
- Installeer **eenmalig** de EF-tool:

```powershell
dotnet tool install --global dotnet-ef --version 10.*
```

Controleer met `dotnet ef --version` dat de versie met `10.` begint. Heb je al een nieuwere versie, verwijder die dan eerst met `dotnet tool uninstall --global dotnet-ef` en installeer opnieuw.

**Zo open je een terminal:** klik in de Solution Explorer met de rechtermuisknop op het **project** en kies **Open in Terminal**. Alle commando's hieronder voer je in die terminal uit.

---

## Stap 1 – Database first (`PizzaEfDbFirst`)

Open een terminal in het project **`PizzaEfDbFirst`**.

**1. Installeer het Design-package:**

```powershell
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.*
```

**2. Genereer de classes voor de tabel `Pizzas` (scaffolden):**

```powershell
dotnet ef dbcontext scaffold "Server=localhost;Database=Pizzafabriek;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context PizzafabriekContext --table Pizzas
```

Er verschijnt een map `Models` met `Pizza.cs` en `PizzafabriekContext.cs`. Bekijk beide bestanden.

> Een waarschuwing over de connectionstring of over een overgeslagen foreign key naar `Bodems` mag je negeren.

**3. Print alle pizzanamen.** Vervang de inhoud van `Program.cs` door:

```csharp
using PizzaEfDbFirst.Models;

namespace PizzaEfDbFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new PizzafabriekContext();

            foreach (var pizza in db.Pizzas)
            {
                Console.WriteLine(pizza.PizzaNaam);
            }
        }
    }
}
```

**4. Sla op (Ctrl+S) en start:**

```powershell
dotnet run
```

Je ziet de 15 pizza's uit het SQL-script.

---

## Stap 2 – Code first (`PizzaEfCodeFirst`)

Open een **nieuwe** terminal in het project **`PizzaEfCodeFirst`**.

De class `Models/Pizza.cs` en de context `Data/PizzaContext.cs` staan al klaar. Bekijk ze eerst: welke database wordt gebruikt, en welke pizza's worden toegevoegd?

**1. Installeer het Design-package:**

```powershell
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.*
```

**2. Maak de migration:**

```powershell
dotnet ef migrations add InitialCreate
```

Er verschijnt een map `Migrations`. Bekijk de methode `Up()`: welke tabel wordt aangemaakt?

**3. Maak de database aan:**

```powershell
dotnet ef database update
```

In SQL Server Management Studio staat nu de database **PizzafabriekCF**.

**4. Print alle pizzanamen.** Vervang de inhoud van `Program.cs` door:

```csharp
using PizzaEfCodeFirst.Data;

namespace PizzaEfCodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new PizzaContext();

            foreach (var pizza in db.Pizzas)
            {
                Console.WriteLine(pizza.PizzaNaam);
            }
        }
    }
}
```

**5. Sla op (Ctrl+S) en start:**

```powershell
dotnet run
```

Je ziet: Margherita, Pepperoni en Funghi.

---

## Problemen?

| Melding | Oplossing |
|---|---|
| `dotnet ef` wordt niet gevonden | Installeer de tool (zie *Vooraf*) en open een nieuwe terminal |
| *doesn't reference Microsoft.EntityFrameworkCore.Design* | Installeer het Design-package in **dit** project |
| *No project was found* | Je terminal staat in de verkeerde map. Controleer met `dir *.csproj` |
| *No DbContext was found* | Sla je bestanden op (Ctrl+S) en controleer dat je in het juiste project zit |
| *There is already an object named 'Pizzas'* | Controleer dat `PizzaContext` `Database=PizzafabriekCF` gebruikt, niet `Pizzafabriek` |
| Verbinding mislukt | Controleer dat SQL Server draait |

## Vraag om over na te denken

Beide projecten printen pizzanamen. Wat was bij database first je startpunt, en wat bij code first?
