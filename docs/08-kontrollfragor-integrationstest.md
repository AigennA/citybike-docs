## Kontrollfrågor

## 1.	Vilken testnivå har dina tester i CityBike.Api.Tests enligt ISTQB, och varför är det inte systemtest?
Det är integrationstest. testarna kollar att API:et, PriceCalculator och InMemoryBikeRepository fungerar ihop. Det är inte systemtest, för det finns ingen riktig databas och ingen app.

## 2.	Varför har du ett separat testprojekt för integrationstesterna?
Du behöver andra paket och API:et. Då kan enhetstesterna köras själva och gå snabbt. 

## 3.	Vad skulle behöva ändras för att T3 från lektion 1 (en rad skapas i tabellen Trips i en riktig SQL Server-databas) skulle kunna skrivas?
Vi behöver en riktig databas mede tabellen Trips. (lekt. 1 (T3))
 Data måste spars där i stället för i minnet. teste kolar sedan att radenn finns.