# Code smells i ReceiptHelper

## Före

1. Code smell: Otydliga namn
   Var: rad 7 (n, s, b, t, e, x), rad 9 (r), rad 26 (m), rad 31 (p), rad 38 (d), rad 55 (f)
   Åtgärd: Ge alla variabler och parametrar namn som säger vad de är.

2. Code smell: Magiska tal
   Var: rad 26–27 (60), rad 31 (10 och 2.5), rad 32–34 (250), rad 41, 45, 49 (0.1, 0.2, 0.5)
   Åtgärd: Gör konstanter med tydliga namn.

3. Code smell: Lång metod
   Var: rad 7–69, Make gör allt själv
   Åtgärd: Dela upp i små privata metoder.

4. Code smell: Duplicerad kod
   Var: rad 37, 53 och 56 formaterar belopp på samma sätt. Rad 18 och 23 är samma rad.
   Åtgärd: Gör en metod för att formatera belopp. Slå ihop hälsningen.

5. Code smell: Duplicering av prisregeln
   Var: rad 26–35, priset räknas här fast PriceCalculator redan gör det
   Åtgärd: Anropa PriceCalculator i stället.

6. Code smell: Kundtyp som heltal
   Var: rad 7 (t) och rad 39–49 (1, 2, 3)
   Åtgärd: Byt till en enum CustomerType.

7. Code smell: För många parametrar
   Var: rad 7, metoden har sex parametrar
   Åtgärd: Samla dem i en record.

8. Code smell: Djup nästling
   Var: rad 10–24 och rad 57–67, if inuti if
   Åtgärd: Gör villkoren enklare, till exempel med string.IsNullOrEmpty.

## Efter
Vad blev bättre: Tydliga namn, konstanter i stället för tal, Make är kort med fem små metoder, kundtypen är en enum och priset räknas bara i PriceCalculator.

Vad återstår: Metoden har fortfarande sex paramertrar
En sak jag medvetet lät vara, och varför: E-post kontrollern kollar bara"@". Om jagg ändrar den ändras beteendet, och det ska en refakturering inte göra