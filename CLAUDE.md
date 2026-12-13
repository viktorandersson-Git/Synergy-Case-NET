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

## Agent skills

### Issue tracker

GitHub Issues i `viktorandersson-Git/Synergy-Case-NET`, via `gh`. See `docs/agents/issue-tracker.md`.

### Domain docs

Single-context: `GLOSSARY.md` och `docs/adr/` i roten, skapas först när de behövs. See `docs/agents/domain.md`.
