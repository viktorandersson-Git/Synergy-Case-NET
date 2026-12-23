# Överlämning

Skriv kort, som till en kollega. Punktform går bra.

## Ärende 1: Buggen
**Vad var orsaken?**
Kassan kontrollerade lagret rad för rad i varukorgen, inte per produkt. Om hörlurarna lades i varukorgen två gånger, till exempel först 2 st och sedan 1 st, blev det två separata rader. Båda raderna godkändes var för sig, eftersom både 2 och 1 ryms inom saldot 2. Sedan drogs alla 3 av, och saldot blev -1.

Därför gick felet inte att återskapa varje gång. Läggs 3 st i varukorgen på en gång blir det en enda rad, och då stoppas köpet som det ska.

**Hur rättade du den, och varför på just det sättet?**
Först skrevs ett test som lägger samma produkt på två rader och kontrollerar att köpet nekas och att saldot inte ändras. Testet blev rött, vilket bekräftade orsaken. Sedan ändrades kontrollen i kassan så att antalet räknas ihop per produkt innan det jämförs med lagret.

Rättningen ligger i kassan och inte i varukorgen, eftersom det är i kassan saldot faktiskt minskar. Då skyddas lagret oavsett hur varukorgen har byggts upp.

## Ärende 2: Rabattkoder
**Vilka antaganden gjorde du?**
- Rabattkoder ger alltid en procentuell rabatt, till exempel JUL20 = 20 %.
- Rabatten dras på varusumman, inte på frakten. Gränsen för fri frakt (500 kr) räknas på beloppet efter rabatt.
- Det finns två koder som startdata: JUL20 (20 %) och JUL10 (10 %). Båda gäller hela december 2026. Koder kan inte läggas till via admin.
- Koden anges vid utcheckningen. En order kan bara ha en rabattkod.
- En kod som inte finns nekar utcheckningen med ett felmeddelande. En kod utanför sin giltighetsperiod nekar utcheckningen med meddelandet att den inte är aktiv.
- Stora och små bokstäver och mellanslag runt koden spelar ingen roll.
- Varje kod har ett start- och ett slutdatum, där båda dagarna räknas med, i svensk tid. Det finns ingen gräns för hur många gånger en kod kan användas.
- Rabatten avrundas till hela ören.


**Vad byggde du?**
- Kunden kan ange en rabattkod vid utcheckningen (`POST /carts/{id}/checkout` med `{ "discountCode": "JUL20" }`). Utan kod fungerar utcheckningen som tidigare.
- Ordern visar vilken kod som användes och rabatten i kronor. Totalt räknas som varusumma minus rabatt plus frakt.
- Koderna ligger som startdata med procentsats och giltighetsperiod. Datumen kontrolleras i svensk tid.
- En kod som inte finns eller inte är aktiv nekar utcheckningen med ett tydligt meddelande, innan lagersaldot ändras.
- Fem tester täcker giltig kod, små bokstäver och mellanslag, fraktgränsen efter rabatt, okänd kod och kod utanför perioden. Testerna använder en fast tid, så att datumen går att testa.
- `GLOSSARY.md` skapades med begreppen för varukorg, belopp och rabatter, så att kod och överlämning använder samma ord.


## Vad hann du inte, eller valde bort?
- De tre fynden utanför ärendena (#3, #4, #5) är skapade som issues men inte åtgärdade. Tiden räckte till de två ärendena.
- Rabattkoder kan inte läggas till eller ändras utan en ny version av koden. Det finns ingen admin för dem, och de sparas bara i minnet som startdata.
- Granskningen före PR:en föreslog tre förbättringar som valdes bort för att hinna klart:
  - Låta rabattkoden själv avgöra om den är aktiv (`DiscountCode.IsActiveOn(datum)`) i stället för att `OrderService` gör det.
  - Samla testernas fasta tid på ett ställe i stället för två.
  - Testa via API:t att utcheckning utan body fungerar. Det är kontrollerat manuellt men inte med ett test.


## Vad märkte du i koden?
Något du tycker är bra, något som ser konstigt ut eller som du skulle ändra, och en fråga du skulle vilja ställa till den som skrev koden.

- Bra:
  - `Result<T>` ger tydliga felmeddelanden utan exceptions, och tjänsterna ligger skilda från endpointsen. Det gjorde det enkelt att testa både buggen och rabattkoderna direkt mot `OrderService`.
- Konstigt:
  - Samma produkt hamnar på en ny rad i varukorgen varje gång den läggs till, i stället för att antalet ökar (#4).
  - Lagerkontrollen och avdraget i kassan sker i två steg utan lås. Två samtidiga köp kan därför sälja mer än som finns i lager (#3).
  - Admin-endpointen som ändrar pris och lagersaldo kräver ingen inloggning (#5). Det finns en `TODO` om det, men i dag kan vem som helst ändra lagret.
  - Om samma produkt lades i varukorgen på flera rader med extremt stora antal kunde summan bli större än vad en `int` rymmer. Kassan svarade då med ett serverfel (500) i stället för ett vanligt felmeddelande. Rättat efter granskningen, se nedan.
- Fråga:
  - Är det medvetet att samma produkt läggs på en ny rad i varukorgen varje gång? Om raderna slogs ihop hade buggen i ärende 1 inte kunnat uppstå på det sättet.

## Rättning efter granskningen: överflöd vid stora antal
- **Orsak:** Kassan räknade ihop antalet per produkt som `int`. Blev summan för stor kastades ett `OverflowException`, och kunden fick ett serverfel (500). Lagersaldot påverkades inte.
- **Rättning:** Antalet räknas nu ihop som `long`, där summan får plats. Den vanliga lagerkontrollen nekar då utcheckningen med meddelandet "Det finns bara 2 st Trådlösa hörlurar i lager."
- **Varför i kassan:** Det är där raderna räknas ihop. Ett maxantal i varukorgen hade krävt en ny regel om hur många som får läggas till.
- **Tester:** Ett test med två rader på `int.MaxValue` var rött före rättningen och är grönt efter. Regeln att antal måste vara minst 1 fanns redan i varukorgen men saknade test, så ett sådant lades till.
- **Att tänka på i #4:** Om raderna slås ihop görs additionen i varukorgen i stället. Där kan `+=` ge ett negativt antal utan felmeddelande, så då behövs ett skydd även där.

## AI och andra hjälpmedel
Vad använde du till exempel ChatGPT, Copilot eller Google till? Var det något förslag du valde bort?

Claude Code användes som stöd tillsammans med Matt Pococks skills:

- `grill-me` användes för att gå igenom och bestämma arbetssättet innan något arbete gjordes.
- `diagnosing-bugs` användes för buggen. Den kräver ett test som återskapar felet innan några teorier om orsaken ställs upp. Det testet blev sedan regressionstestet.
- `code-review` användes före PR:en. Den granskade ändringen i två delar samtidigt: om koden följer projektets regler, och om den löser det ärendet bad om. Granskningen ledde till ett tydligare variabelnamn och en extra kontroll i testet av att ingen order skapas. Inför rabattkoderna ledde granskningen till tester av datumgränserna i svensk tid och till att ordvalen följer ordlistan.
- `grilling` och `domain-modeling` (det som `grill-with-docs` kombinerar) användes för rabattkoderna. Frågorna gick igenom hur koderna ska fungera, och svaren blev antagandena ovan och ordlistan.
- Vid rättningen av överflödet användes `grilling` för att bestämma var felet skulle rättas och vad som skulle lämnas utanför, och `code-review` före PR:en.

Varje kodändring godkändes innan den gjordes. Ett förslag som valdes bort var att också slå ihop raderna i varukorgen direkt. Det blev i stället ett eget issue (#4), för att hålla rättningen liten.

## Tid
Ungefär hur lång tid lade du totalt?

Ungefär 75 minuter (15:03–16:18), inklusive genomgång av arbetssätt och granskning före varje PR.
