# Plánovač směn

Program sestaví rozpis denních a nočních služeb pro lékaře na jednom oddělení. Dostane seznam lékařů a pravidla (kdo má dovolenou, kdo s kým nesmí sloužit, kolik lidí musí být na službě) a najde rozpisy, které všechna pravidla splňují. Počítá ve více vláknech.

Školní projekt do PV, Ondřej Kučera, C4c, SPŠE Ječná.

## Jak to pustit

1. Ve složce `bin` otevřít `Planovani.exe`. Instalovat se nemusí nic.
2. Napsat `nacti vt2`. Tím se načte příklad ze složky `config`.
3. Napsat `start`.
4. Až bude v titulku okna 100 %, napsat `ukaz 1`.

Vyjde něco takového:

```
Adam         den út 05.01., čt 07.01., pá 08.01., so 09.01., ne 10.01.
Barbora      den po 04.01.
             noc út 05.01., st 06.01., čt 07.01., pá 08.01.
Cyril        noc po 04.01., so 09.01.
David        den st 06.01.
             noc ne 10.01.
Eva          bez služby
```

Nahoře v titulku okna je celou dobu vidět, jak je výpočet daleko, a do konzole se dá normálně psát dál.

## Co se dá napsat

**Před výpočtem**

- `nacti vu3` vezme zadání ze souboru `config/vu3.json`
- `vlakna 4` kolik vláken má počítat
- `vse`, `limit 10` nebo `timeout 30` jestli hledat všechno, jen 10 rozpisů, nebo jen 30 sekund

**Při výpočtu**

- `start` (když už počítá, začne od začátku)
- `pauza` a `pokracuj`
- `stav` co zrovna dělá které vlákno
- `stop`

**S výsledky**

- `ukaz 1` vypíše první rozpis, `ukaz 2` druhý atd.
- `uloz` zapíše rozpisy do `rozpisy.txt`

**Navíc**

- `vypadek` vyzkouší, co se stane, když některý lékař vypadne. U každého napíše, jestli ho ostatní zvládnou zastoupit.

Program se vypíná příkazem `konec`.

## Vlastní zadání

Nejrychlejší je zkopírovat některý soubor v `config`, přepsat v něm jména a pravidla a načíst ho přes `nacti`. Když je v něm chyba, program napíše, kde ji hledat. Všechna pravidla jsou vypsaná v [dokumentaci](doc/dokumentace.md), je tam i popis, jak to celé funguje uvnitř.

Zdrojový kód je v `src` a testy v `test`.

## AI

Při práci na projektu jsem používal AI (Claude).