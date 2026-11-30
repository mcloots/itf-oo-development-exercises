# 1. Parcel Delivery Quote

Maak eerst de oefening uit hoofdstuk 2 van de cursus. De cursus blijft de opdracht; hieronder staan de gewone dotnet-opdrachten om je consoleproject te maken en aan de tests te koppelen.

Voer deze opdrachten uit **vanuit de hoofdmap van de oefeningenrepo**:

```bash
cd Chapter02/Ch02ParcelDelivery
dotnet new console --name Ch02ParcelDelivery --output Ch02ParcelDelivery --framework net10.0 --use-program-main
dotnet sln Ch02ParcelDelivery.sln add Ch02ParcelDelivery/Ch02ParcelDelivery.csproj
dotnet add Ch02ParcelDelivery.Tests/Ch02ParcelDelivery.Tests.csproj reference Ch02ParcelDelivery/Ch02ParcelDelivery.csproj
```

Implementeer de oefening in je nieuwe project, met namespace `Ch02ParcelDelivery` en één bestand per klasse. Maak de geteste klassen en methoden `public`. Het testproject verwijst al naar het juiste pad. Voeg geen testbestanden toe aan je consoleproject. Maak het consoleproject eenmalig. Het toevoegen van de projectreferentie mag opnieuw: een bestaande referentie wordt niet dubbel toegevoegd.

```powershell
dotnet run --project Ch02ParcelDelivery
dotnet test Ch02ParcelDelivery.sln
```

Zolang het project of een gevraagd onderdeel ontbreekt, krijg je een bouwfout. Zodra alles compileert, tonen de tests welke gecontroleerde gedragingen slagen of falen. Verander de tests niet om een fout te verbergen.

De optie `--use-program-main` maakt een `Program`-klasse en `Main` aan. Laat die structuur staan en voeg je eigen `public static` rekenmethoden naast `Main` toe. De meegeleverde projectinstelling in `Chapter02/Directory.Build.props` geeft de bijbehorende tests toegang tot de standaard `Program`-klasse; je hoeft die klasse niet zelf publiek te maken. Losse methoden bij top-level statements zijn lokaal en niet bereikbaar vanuit het testproject. Dit gaat alleen over de structuur; werk de berekeningen zelf uit. Ongeldige invoer moet de aanroeper vóór de berekening weigeren, zoals de cursus vraagt. De rekentests roepen daarom alleen geldige invoer aan.

## Verwachte publieke onderdelen

Dit overzicht beschrijft de gevraagde rekenmethoden, geen uitwerking. Vertaal de beschrijvingen zelf naar C# en gebruik de cursus voor de validatieregels. Laat de gegenereerde Program-klasse staan; die hoeft niet publiek te worden gemaakt.

### Program.cs

- Implementeer een methode `IsValidWeight` met parameter `decimal weight` die een boolean teruggeeft.
- Implementeer een methode `CalculateDeliveryPrice` met parameters `decimal weight` en `bool express` die een decimal teruggeeft.

## Zelf controleren

Vergelijk ook je console-uitvoer met de cursus. UML, verklaringen, gekozen constructies en de scheiding tussen console en domeinklassen blijven onderdeel van de oefening; groene tests bewijzen die niet.
