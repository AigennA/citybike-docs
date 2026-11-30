

# Integrationstest: administratörsfunktionen kräver nyckel
 
## Syfte
 Teste kontrollerar att man inkan hämta kundlistan utan nyckel. Det är testfall T11 från lekt. 1: bara en administtratör får se kunduppgifter.
## Förutsättningar
 Tester startar API:et i en testserver med WebApplicationFactory, i samma process som testet. Det finns ingen riktig db . Kuntlistan är två påhittade namn står direkt i kod.
## Anrop
 GET /api/admin/customers, utan huvudet x-Api-Key 
## Förväntat resultat
 API:et svarar med statuskod 401 Unauthorized och skickar inga kundnamn.

## Hur det körs
Kör 
dotnet test tests/CityBike.Api.Tests --filter "FullyQualifiedName~GetAdminCustomers_WithoutKey".
I svaret ska det stå succeeded: 1 och failed: 0.