# Validatie: 7 november 2026

- .NET SDK 10.0.401, Windows.
- Alle 23 testprojecten gebouwd en uitgevoerd tegen de bestaande cursusuitwerkingen in een aparte tijdelijke kopie.
- **120 testgevallen geslaagd, 0 gefaald, 0 overgeslagen.**
- De cursusuitwerkingen zitten niet in deze repo.
- Negatieve controle: de decimale deling in Ch02ProgressReport tijdelijk vervangen door integerdeling. Drie van vijf tests faalden zoals verwacht. Na herstel slaagden alle vijf opnieuw.
- Project toevoegen aan de bestaande solution gecontroleerd met `dotnet sln ... add`.
- Een ontbrekend studentproject geeft de bedoelde instructie bij het bouwen.
- PowerShell-script gecontroleerd op nog niet gemaakte oefeningen en een geselecteerde volledig gemaakte oefening; die oefening wordt succesvol getest.

De startrepo zelf bevat nog geen studentprojecten: die moet de student eerst maken en implementeren voordat de tests kunnen bouwen en draaien. Dit resultaat beschrijft de controle van het testmateriaal tegen de cursusuitwerkingen, niet een reeds ingevulde studentrepo.

## Gerichte hercontrole op 22 november 2026

Het exceptioncontract van hoofdstuk 7 is aangescherpt: niet-positieve bedragen en aantallen geven `ArgumentOutOfRangeException`, inclusief de juiste parameternaam. Positieve aanvragen die door saldo, capaciteit of voorraad worden geweigerd, behouden hun toestandsafhankelijke exception.

De drie aangepaste testprojecten zijn tegen de overeenkomstige cursusoplossingen in een aparte tijdelijke kopie uitgevoerd: **14 testgevallen geslaagd, 0 gefaald**. Ook de aansluitende SeatBooking-referentie uit hoofdstuk 8 is gecontroleerd: **12 testgevallen geslaagd, 0 gefaald**. De uitwerkingen zijn niet aan de startrepo toegevoegd.

## Volledige hercontrole op 30 november 2026

Alle controles gebruiken aparte verificatiekopieën. De startrepo bevat nog steeds geen uitgewerkte consoleprojecten.

- Alle 23 gedocumenteerde startroutes zijn uitgevoerd: standaard consoletemplate met `--use-program-main`, project aan de bestaande solution toevoegen, en de testreferentie toevoegen. Projectpaden, namespaces, publieke signatures in de README's en de huidige cursusoplossingen stemmen overeen.
- Alle 23 testprojecten bouwen met .NET SDK 10.0.401: **120 testgevallen geslaagd, 0 gefaald, 0 overgeslagen**. Hoofdstuk 2 is gecontroleerd met de standaard interne `Program`-klasse; alleen de gevraagde publieke rekenmethoden zijn toegevoegd.
- Een ontbrekend consoleproject geeft de bedoelde startinstructie. Het PowerShell-script is gecontroleerd met een gemaakte oefening, een onbekende oefening, een expliciet gekozen ontbrekende oefening, een lege startrepo en een gedeeltelijk gemaakte hoofdstukselectie.
- Negatieve controle: integerdeling in Ch02ProgressReport veroorzaakt falende assertions. Na herstel slagen de tests opnieuw.
- De verouderde titel van Ch06PrinterPlanning is gelijkgetrokken met de cursus en het manifest. De docentenhandleiding beschrijft nu de bestaande Git-repo in plaats van een nog te publiceren startrepo.

### Verschil met de gepubliceerde GitHub-versie

De tijdens deze controle uitgelezen GitHub-HEAD is `f2892e5aaed5c12f51fd3067a4940543a5416e03`, gelijk aan de lokale HEAD. De werkmap bevat aanvullende, nog niet gepubliceerde correcties. De resultaten hierboven gelden voor die gecorrigeerde werkmap.

- De gepubliceerde commit bevat `Chapter02/Directory.Build.props` nog niet. Met de standaard interne `Program`-klasse is het toegankelijkheidsprobleem gereproduceerd bij Ch02ParcelDelivery. De lokale props-correctie geldt voor alle vier oefeningen van hoofdstuk 2.
- De gepubliceerde tests voor Ch07Account, Ch07Booking en Ch07Stock verwachten nog het oude exceptioncontract voor niet-positieve argumenten. Tegen de huidige cursusoplossingen falen in elk project twee tests. De lokale tests volgen het huidige onderscheid tussen `ArgumentOutOfRangeException` en weigering op basis van objecttoestand en slagen wel.

Publiceer de lokale correcties mee voordat studenten de GitHub-repo met de huidige cursus gebruiken. Tijdens deze audit is niets gecommit of gepusht.

### Aanvullende cursuscontrole buiten deze startrepo

- De vier referentieprojecten van hoofdstuk 8, vier MVC-projecten van hoofdstuk 9 en vier SQLite-projecten van hoofdstuk 10: **82 testgevallen geslaagd**. Samen met de startrepo zijn dat **202 geslaagde testgevallen in 35 testprojecten**.
- Beide hoofdstuk 1-oplossingen geven de verwachte console-uitvoer. De downloadbare CampusLending-starter bouwt; ZIP, losse startbestanden en cursusfragmenten zijn gelijk.
- De SQLite-migraties zijn gegenereerd en toegepast. Programma's zijn opnieuw uitgevoerd op dezelfde database. Bij Service History blijft de bestaande rij inclusief ID behouden na de Notes-migratie; de opgeslagen notitie overleeft een nieuwe uitvoering.
- Alle 25 optionele referentieprojecten bouwen, inclusief beide Rentabike-varianten. Dit is een compileercontrole; de interactieve WinForms-bediening is niet handmatig doorlopen.
- De cursus vermeldt ook bij hoofdstukken 9 en 10 dat zelf tests schrijven ondersteunende oefening is en geen vereiste van het praktijkexamen. Overerving, overriding en polymorfisme blijven kerninhoud; abstracte klassen en interfaces blijven het afzonderlijke optionele hoofdstuk.

De automatische controles bewijzen het geteste gedrag, niet elke mogelijke invoer of de didactische aanpak. MVC-controllerunit tests voeren geen echte HTTP-binding, antiforgeryfilters of browserinteractie uit.
