# Gebruik als startrepo

Deze map is een zelfstandige lokale Git-repo, buiten de cursusinhoud in `docs`. De repo bevat geen studentprojecten en geen uitwerkingen. De projectnamen en contracten volgen de 23 standalone oefeningen uit hoofdstuk 2–7; de oudere oefenreeksen, de campus-uitleendienst en het vrije eigen project vallen buiten deze repo.

Deze lokale repo is gekoppeld aan `https://github.com/mcloots/itf-oo-development-exercises`. Je kunt de oefeningen via een template of een persoonlijke opdrachtrepo verdelen. Iedere student begint met dezelfde tests en maakt de consoleprojecten zelf. Controleer voor verspreiding welke lokale wijzigingen al naar de gedeelde repo zijn gepubliceerd.

Elke oefening heeft een eigen solution. Daardoor blokkeren ontbrekende klassen in andere oefeningen de huidige oefening niet. In de beginsituatie is een bouwfout bij het testen verwacht: de student moet eerst het project en de gevraagde publieke onderdelen maken. Er staan geen lege implementaties, voorbeeldantwoorden of altijd groene placeholdertests in de repo.

Studenten maken de projecten met `dotnet new console --use-program-main`, voegen ze met `dotnet sln add` aan de bestaande solution toe en leggen de testreferentie met `dotnet add ... reference ...`. Er is geen script nodig om projecten aan te maken. `Chapter02/Directory.Build.props` voegt voor de vier consoleprojecten een `InternalsVisibleTo`-assemblyattribuut toe, uitsluitend voor het bijbehorende testproject. Daardoor is de standaard interne `Program`-klasse vanuit de tests bereikbaar. Studenten schrijven nog steeds zelf de gevraagde publieke statische rekenmethoden naast `Main`. De assertions in de tests blijven ongewijzigd.

De tests controleren voorbeeldgevallen en aanvullende waarden, grenzen, validatie, toestand na weigering, collectiegedrag, objectidentiteit en polymorfisme waar relevant. De testprojecten gebruiken .NET 10, xUnit 2 en de Visual Studio testadapter. Pakketversies staan vast per project. Eerste restore kan internet vereisen.

Beoordeel UML, verklaringen, de gebruikte lesconcepten, private gegevens en toegang tot setters ook zelf. De tests bewijzen niet dat een student daadwerkelijk LINQ, een vaste array, base-aanroepen of een specifieke lus gebruikt. Hoofdstuk 2 test berekeningen met geldige invoer; weigeringen en uitvoer in Program worden handmatig gecontroleerd. De lokale LINQ-timingexperimenten in Program van hoofdstuk 5 blijven eveneens een handmatige controle.

Publieke tests zijn nuttig voor feedback, maar studenten kunnen ze in hun eigen repo aanpassen. Gebruik bij beoordeling een eigen ongewijzigde kopie van de tests. Groene tests zijn geen volledige beoordeling en geen bewijs dat de code zelfstandig is gemaakt.

De tests zijn vóór oplevering in een aparte tijdelijke kopie uitgevoerd met de bestaande cursusuitwerkingen. Die uitwerkingen worden niet meegeleverd in de studentrepo. Zie VALIDATION.md voor het resultaat van die controle.
