# Webbshop – Synergy-case

Case: två ärenden i `ARENDEN.md`, överlämning i `LAMNA-OVER.md`. Tidsram ca 75 min, max 90.

## Arbetssätt

- Viktor styr. Agenten föreslår, förklarar varför och väntar på OK innan den ändrar kod.
- Allt som görs ska Viktor kunna förklara med egna ord i följdfrågorna.
- En branch per ärende (`fix/...`, `feature/...`). PR mot `main` som stänger sitt issue (`Closes #N`).
- Små commits på svenska som säger vad och varför. Historiken bedöms.
- Test först: ett rött test som visar problemet, sedan rättningen.
- Antaganden skrivs i `LAMNA-OVER.md` när de görs, inte i efterhand.
- `dotnet test` ska vara grönt före varje commit.
- Test och rättning committas tillsammans, så att `dotnet test` är grönt. Den röda testkörningen visas i PR-beskrivningen.
- Agenten öppnar PR med `gh` och `Closes #N` efter Viktors OK. Viktor mergar. Ett ärende mergas innan nästa påbörjas.
- `/code-review` körs före varje PR.
- Agenten förklarar utförligt på vanlig svenska.
- `LAMNA-OVER.md`: agenten skriver texten direkt när något händer, på naturlig och lättförståelig svenska. Viktor godkänner den före commit. AI-avsnittet fylls på löpande.
- Fynd utanför ärendet: skapa ett issue och anteckna i `LAMNA-OVER.md`. Fixas bara när båda ärendena är mergade och tid finns kvar.
- Tiden räknas från 15:03. Agenten säger till vid 60 min (16:03). Max 90 min (16:33).

## Agent skills

### Issue tracker

GitHub Issues i `viktorandersson-Git/Synergy-Case-NET`, via `gh`. See `docs/agents/issue-tracker.md`.

### Domain docs

Single-context: `GLOSSARY.md` och `docs/adr/` i roten, skapas först när de behövs. See `docs/agents/domain.md`.
