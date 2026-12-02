# Acceptanstest för CityBike

## US1 Registrera konto

Scenario: Registrera konto när kunden fyller 18 år i dag
  Given kunden fyller 18 år i dag
  And e-postadressen är anna@example.com
  When kunden registrerar ett konto
  Then skapas ett konto för anna@example.com
Spårbarhet: US1, ålderskravet (gränsvärde)
Nivå om det automatiseras: enhetstest

Scenario: Registrera konto som 17-åring
  Given kunden är 17 år
  And e-postadressen är anna@example.com
  When kunden registrerar ett konto
  Then skapas inget konto
  And kunden får veta att man måste vara minst 18 år
Spårbarhet: US1, ålderskravet
Nivå om det automatiseras: enhetstest

## US2 Boka och låsa upp

Scenario: Boka en ledig cykel med fullt batteri
  Given cykel 12 har status Available
  And batteriet är 80 procent
  When kunden bokar cykel 12
  Then låses cykel 12 upp
Spårbarhet: US2, B1
Nivå om det automatiseras: manuellt acceptanstest

Scenario: Boka en cykel som redan är bokad
  Given cykel 12 har status Booked
  When kunden försöker boka cykel 12
  Then visas meddelandet "Cykeln är inte ledig"
  And ingen upplåsning skickas
Spårbarhet: US2, B3
Nivå om det automatiseras: enhetstest

## US3 Se priset

Scenario: Pris för 61 sekunder
  Given kunden har cyklat i 61 sekunder
  When kunden lämnar tillbaka cykeln
  Then visas priset 15 kr
Spårbarhet: US3, P1, P2
Nivå om det automatiseras: enhetstest

Scenario: Priset går inte över taket
  Given kunden har cyklat i 6000 sekunder
  When kunden lämnar tillbaka cykeln
  Then visas priset 250 kr
  And inte 260 kr
Spårbarhet: US3, P3
Nivå om det automatiseras: enhetstest

## US4 Få kvitto

Scenario: Kvitto för student
  Given kunden är student
  And har cyklat cykel 7 i 18 minuter
  And e-postadressen är anna@example.com
  When kunden lämnar tillbaka cykeln
  Then skickas ett kvitto till anna@example.com
  And kvittot visar tid 18 minuter, pris 55,00 kr, rabatt 5,50 kr och att betala 49,50 kr
Spårbarhet: US4, studentrabatt 10 procent
Nivå om det automatiseras: enhetstest

Scenario: Inget kvitto vid ogiltig e-postadress
  Given kunden har e-postadressen anna.example.com
  And har cyklat cykel 7 i 18 minuter
  When kunden lämnar tillbaka cykeln
  Then skickas inget kvitto
  And kunden ser meddelandet "Ingen giltig e-postadress, kvittot skickas inte"
Spårbarhet: US4, giltig e-post
Nivå om det automatiseras: enhetstest

## US5 Underhåll av cykel

Scenario: Cykel på underhåll går inte att boka
  Given teknikern har satt cykel 5 till status Maintenance
  When kunden försöker boka cykel 5
  Then låses cykel 5 inte upp
  And visas meddelandet "Cykeln är inte ledig"
Spårbarhet: US5
Nivå om det automatiseras: integrationstest

Scenario: Cykel går att boka igen efter underhåll
  Given cykel 5 har status Maintenance
  And teknikern ändrar status till Available
  When kunden bokar cykel 5
  Then låses cykel 5 upp
Spårbarhet: US5
Nivå om det automatiseras: systemtest

## US6 Skydd av kunduppgifter

Scenario: Hämta kunduppgifter utan nyckel
  Given anropet har ingen header X-Api-Key
  When någon anropar GET /api/admin/customers
  Then svarar systemet 401 Unauthorized
  And inga kunduppgifter visas
Spårbarhet: US6
Nivå om det automatiseras: integrationstest

Scenario: Hämta kunduppgifter med giltig nyckel
  Given anropet har headern X-Api-Key med värdet test-admin-key
  When administratören anropar GET /api/admin/customers
  Then svarar systemet 200 OK
  And listan med kunder visas
Spårbarhet: US6
Nivå om det automatiseras: integrationstest


## Reflektion

Scenario: "Boka en ledig cykel med fullt batteri" måste se att låset på cykeln på riktigt och måste köra manuellet, eftersom det kan automatisk test inte  se och kontrollera..
