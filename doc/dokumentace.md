# Dokumentace: Plánovač směn

Ondřej Kučera, C4c, kucera2@spsejecna.cz  
SPŠE Ječná, předmět PV, 1. 1. 2027

Je to školní projekt na zadání „Plánování směn v malé nemocnici“. Jak program pustit a ovládat, je v [README](../README.md). Tady je popsané, jak funguje uvnitř.

## Co měl program umět

- načíst lékaře a pravidla ze souboru, aby se kvůli jiné nemocnici nemusel přepisovat kód
- hledat všechny rozpisy, jen N rozpisů, nebo jen X sekund
- počítat ve více vláknech, počet si zvolí uživatel
- pozastavit, pokračovat, ukončit a začít znovu
- ukázat, co dělají jednotlivá vlákna
- psát log, který zůstane i po pádu
- vypsat rozpis tak, aby mu rozuměl lékař

Tohle všechno umí. Navíc jsem přidal příkaz `vypadek`.

## Z čeho se skládá

`Planovani` je konzole, ta jen čte příkazy a vypisuje. Všechno ostatní je v `Planovani.Core`.

![Třídy v Planovani.Core a kdo koho používá](tridy.png)

- `NacitaniOddeleni` přečte soubor a `OvereniOddeleni` v něm hledá chyby
- `PripravaSluzeb` udělá ze zadání seznam služeb a u každé zjistí, kdo na ní může být
- `ParalelniHledani` spouští vlákna a rozdává jim práci
- `HledaniRozpisu` hledá, každé vlákno má svoje vlastní
- `Rizeni` má na starost pauzu, zastavení a limity
- `Vysledky` si pamatuje nalezené rozpisy
- `Zaznam` píše log
- `Zastupitelnost` je příkaz `vypadek`

Zbylé třídy (`Oddeleni`, `Lekar`, `Pravidlo`, `Sluzba`) jen drží data.

## Jak hledá

Jde služby popořadě: první den, první noc, druhý den atd. Na každou zkusí dát lékaře a zkontroluje pravidla. Když to nevychází, vrátí se a zkusí někoho jiného. Špatnou možnost tak zahodí hned a nedopočítává ji do konce.

Lékaři jsou uložení jako bity v jednom čísle typu `ulong`. Jestli někdo na službě je, se zjistí pomocí `&`, což je rychlejší než hledat jméno v seznamu. Proto jich může být nejvýš 63.

### Vlákna

Nejdřív se připraví úlohy. Úloha je obsazení prvních pár služeb. Služby se přidávají, dokud úloh není aspoň 100. Každé vlákno si vezme číslo další úlohy, dopočítá ji a jde si pro další. Když jedna trvá déle, ostatní vlákna na ni nečekají.

Co hlídá, aby si vlákna nepřekážela:

- `Interlocked.Increment` u čísla úlohy, aby dvě vlákna nedostala stejnou. Používá se i u limitu, aby jich nebylo víc, než uživatel chtěl.
- `lock` u ukládání rozpisů a u logu, zapisovat smí vždy jen jedno vlákno
- `ManualResetEventSlim` je pauza. Funguje jako brána: když je zavřená, vlákna u ní stojí a nezatěžují procesor.
- `volatile` u zastavení, aby se o něm vlákna dozvěděla hned
- `Join` počká, až vlákna opravdu skončí

### Co se děje při výpočtu

![Stavy výpočtu](stavy.png)

### Výpadek lékaře

`vypadek` zkusí každého lékaře postupně vynechat a najít bez něj aspoň jeden rozpis. Na každého má 5 sekund. Když to nestihne, napíše „nerozhodnuto“, protože neví, jestli by se nějaký rozpis ještě nenašel.

## Soubor se zadáním

```json
{
  "Zacatek": "2027-01-04",
  "PocetDni": 7,
  "Lekari": [
    { "Jmeno": "Adam", "Kvalifikace": ["chirurgie"] },
    { "Jmeno": "Eva" }
  ],
  "Pravidla": [
    { "Typ": "Obsazeni", "Pocet": 1 },
    { "Typ": "Nemuze", "Lekari": ["Eva"], "Dny": ["ut", "ct"] }
  ]
}
```

Dní může být 1 až 31, lékařů 1 až 63. Kvalifikace je nepovinná.

| Typ | Co znamená | Musí mít |
|---|---|---|
| `Obsazeni` | kolik lidí má být na službě | `Pocet` |
| `Nemuze` | lékař nemůže sloužit | `Lekari` |
| `Minimum`, `Maximum` | počet služeb každého z lékařů | `Pocet` |
| `MaximumVKuse` | kolik dní za sebou nejvýš | `Pocet` |
| `PoNocniVolno` | po noční nesmí být hned denní | |
| `NeDveNoci` | nesmí dvě noční po sobě | |
| `Kvalifikace` | kolik lidí s kvalifikací musí být na službě | `Kvalifikace`, `Pocet` |
| `NesmiSpolu` | tihle lékaři nesmí sloužit spolu | `Lekari` |
| `JenS` | lékař může jen s některým z kolegů | `Lekari`, `Kolegove` |

Pravidlo se dá omezit na `Sluzba` (`denni`, `nocni`), na `Dny` (`po` až `ne`) nebo na část období přes `ZacinaDnem` a `KonciDnem` (dny se číslují od 1). Nejde to jen u `PoNocniVolno`, to platí vždycky a pro všechny.

Když u `Minimum`, `Maximum`, `MaximumVKuse` nebo `NeDveNoci` chybí `Lekari`, platí pravidlo pro všechny. Když sedí víc pravidel `Obsazeni` najednou, platí to, které je v souboru níž.

V `config` jsou všechny příklady ze zadání (`vo1`, `vt2`, `vu3`, `o4v`, `r5x`) a můj příklad `vypadek`.

## Co program ukládá

**Rozpisy** se příkazem `uloz` zapíšou do `rozpisy.txt`.

**Log** je ve složce `logs`, pro každé spuštění jeden soubor CSV. Jde otevřít v Excelu:

```
cas;vlakno;udalost;uloha;rozpisu
17:16:49.194;Vlákno 1;start;1;0
17:16:49.203;Vlákno 1;hotovo;1;38969
```

Zapisuje se hned na disk, takže po pádu je vidět, kde program skončil. Úloha, která má `start` a nemá `hotovo`, se zrovna počítala.

Program jde pustit i dvakrát najednou, každý má svůj log. Jen si berou procesor navzájem a `rozpisy.txt` mají společný.

## Když se něco pokazí

- soubor neexistuje: program to napíše a nechá načtené předchozí zadání
- překlep nebo chybějící čárka v souboru: napíše číslo řádku
- neznámé jméno, špatný den, chybějící počet: napíše číslo pravidla a co je špatně
- špatné číslo nebo neznámý příkaz: napíše to a nic se nezmění
- chyba uvnitř vlákna: zapíše se do logu, ostatní vlákna počítají dál

## Testy

Testy jsou v xUnit a pouští se přes `dotnet test`. Ověřují hlavně to, že vychází správný počet rozpisů: VO1 má 4, VT2 má 4 066 278 a VU3 zkrácené na dva dny 8 550. U VT2 se zkouší 1, 2 i 8 vláken, musí vyjít vždycky stejně. Zbylé hlídají limit, špatné jméno v zadání a `vypadek`.

![Výsledky testů](testy.webp)

Ručně se zkoušely i zbylé příklady. U O4V program našel rozpis na všech 28 dní a prošel i kontrolou, že splňuje zadání. U R5X správně vyšlo, že rozpis neexistuje: v pátek jsou jen dva lékaři a potřeba jsou čtyři.

### Rychlost

VT2 na mém notebooku (Intel Core Ultra 7 255HX, 20 jader), prostřední z naměřených časů:

| Vláken | 1 | 2 | 4 | 8 | 20 |
|---|---|---|---|---|---|
| Čas | 996 ms | 505 ms | 261 ms | 142 ms | 114 ms |

S jedním vláknem časy kolísaly (1271, 996 a 502 ms), takže zrychlení je jen přibližné. Zkusil jsem proto program pustit jen na jednom jádře. Výkonné jádro bylo rychlejší než úsporné (nejlépe 491 ms proti 627 ms), ale čas kolísal i tam skoro dvojnásobně, takže druhem jádra to není. První spuštění je vždycky pomalejší, než se program rozběhne. Mezi 8 a 20 vlákny už je rozdíl malý, protože na sebe čekají při psaní do logu.

## Co neumí

- pamatuje si jen prvních 1000 rozpisů, i když spočítá všechny
- nebere v úvahu přání, která nejsou povinná (v O4V Ivan a Jana)
- čas pauzy se počítá do `timeout`
- při `vypadek` nejde nic psát, dokud neskončí
- po pádu se musí začít znovu
- nehlídá spravedlnost

To poslední je důležité. V rozpisu pro O4V slouží Adam 21krát a Ivan ani jednou. Pravidla to neporušuje, ale do nemocnice by to takhle nešlo. Musí se přidat pravidla jako `Maximum`, `MaximumVKuse` a `PoNocniVolno` a rozpis má nakonec schválit člověk.

## Použité věci a licence

- .NET 11 (MIT)
- xUnit 2.9.3 a xunit.runner.visualstudio 3.1.5 (Apache 2.0), jen na testy
- Microsoft.NET.Test.Sdk 17.14.1 a coverlet.collector 6.0.4 (MIT), byly v šabloně testů

Projekt je školní práce a není pod otevřenou licencí. Lékaři jsou vymyšlení.

Při práci na projektu jsem používal AI (Claude).

## Verze

1.0 (1. 1. 2027) je první a odevzdaná. Jak vznikala, je v historii commitů.