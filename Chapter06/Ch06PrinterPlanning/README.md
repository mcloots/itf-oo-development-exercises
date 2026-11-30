# 4. Printer Planning: Keep Your Functional Programming Skills

Maak eerst de oefening uit hoofdstuk 6 van de cursus. De cursus blijft de opdracht; hieronder staan de gewone dotnet-opdrachten om je consoleproject te maken en aan de tests te koppelen.

Voer deze opdrachten uit **vanuit de hoofdmap van de oefeningenrepo**:

```bash
cd Chapter06/Ch06PrinterPlanning
dotnet new console --name Ch06PrinterPlanning --output Ch06PrinterPlanning --framework net10.0 --use-program-main
dotnet sln Ch06PrinterPlanning.sln add Ch06PrinterPlanning/Ch06PrinterPlanning.csproj
dotnet add Ch06PrinterPlanning.Tests/Ch06PrinterPlanning.Tests.csproj reference Ch06PrinterPlanning/Ch06PrinterPlanning.csproj
```

Implementeer de oefening in je nieuwe project, met namespace `Ch06PrinterPlanning` en één bestand per klasse. Maak de geteste klassen en methoden `public`. Het testproject verwijst al naar het juiste pad. Voeg geen testbestanden toe aan je consoleproject. Maak het consoleproject eenmalig. Het toevoegen van de projectreferentie mag opnieuw: een bestaande referentie wordt niet dubbel toegevoegd.

```powershell
dotnet run --project Ch06PrinterPlanning
dotnet test Ch06PrinterPlanning.sln
```

Zolang het project of een gevraagd onderdeel ontbreekt, krijg je een bouwfout. Zodra alles compileert, tonen de tests welke gecontroleerde gedragingen slagen of falen. Verander de tests niet om een fout te verbergen.

## Verwachte publieke onderdelen

Dit overzicht toont namen en signatures, geen uitwerking. Gebruik de cursus voor validatieregels en toegangsrechten.

### Printer.cs

```csharp
public class Printer
public string Code { get; }
public decimal CostPerPage { get; }
public Printer(string code, decimal costPerPage)
public decimal GetPrintCost(int pages)
```

### PhotoPrinter.cs

```csharp
public class PhotoPrinter : Printer
public int MaxWidth { get; }
public PhotoPrinter(string code, decimal costPerPage, int maxWidth)
public bool CanPrintWidth(int width)
```

### PrintShop.cs

```csharp
public class PrintShop
public int Count { get; }
public bool AddPrinter(PhotoPrinter? printer)
public List<string> GetSuitableCodes(int width)
```

## Zelf controleren

Vergelijk ook je console-uitvoer met de cursus. UML, verklaringen, gekozen constructies en de scheiding tussen console en domeinklassen blijven onderdeel van de oefening; groene tests bewijzen die niet.
