# Webbshop

En liten webbshop där kunder lägger produkter i en varukorg och checkar ut till en order.

## Språk

### Varukorg och order

**Varukorg**:
Kundens samling av rader med produkter och antal, innan utcheckning.
_Undvik_: Kundvagn, cart

**Rad**:
En post i varukorgen med en produkt och ett antal. Samma produkt kan ligga på flera rader.
_Undvik_: Item, artikel

**Order**:
Det som skapas när en varukorg checkas ut, med rader, belopp och eventuell rabatt.
_Undvik_: Köp, beställning

**Lagersaldo**:
Hur många exemplar av en produkt som finns kvar att sälja.
_Undvik_: Lager, stock

### Belopp

**Varusumma**:
Summan av orderns rader, före rabatt och frakt.
_Undvik_: Subtotal, delsumma

**Frakt**:
Avgiften för leverans. Gratis när varusumman efter rabatt är minst 500 kr.

**Totalt**:
Det kunden betalar: varusumma minus rabatt plus frakt.
_Undvik_: Slutsumma, pris

### Rabatter

**Rabattkod**:
En kod som kunden anger vid utcheckning för att få en procentuell rabatt på varusumman.
_Undvik_: Kupong, voucher, kampanjkod

**Rabatt**:
Beloppet i kronor som dras av från varusumman när en rabattkod används.
_Undvik_: Avdrag, nedsättning

**Giltighetsperiod**:
Datumen då en rabattkod är aktiv, där både första och sista dagen räknas med.
_Undvik_: Kampanjperiod, giltighetstid
