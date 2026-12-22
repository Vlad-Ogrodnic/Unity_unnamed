# Room layouts

Fiecare fișier `Room_<Nume>.txt` descrie un room. Din ele, meniul **Game → Rooms → Rebuild Room Prefabs** construiește prefab-urile din `Prefabs/Rooms/`. Nu modifica prefab-urile de mână: se suprascriu la rebuild.

## Format

```
size: 1x1
..................
...##........##...
```

- Prima linie: `size: LxH` în celule de grid: `1x1`, `2x1` (lat), `1x2` (adânc) sau `2x2`.
- Opțional, a doua linie: `floors: 2+` (de la etajul 2 în sus), `floors: 1-2` sau `floors: 3`. Fără ea, room-ul apare pe orice etaj. Rooms care încep de la etajul 2 sau 3 sunt alese mai des acolo (`Later Room Weight` în `FloorGenerationConfig`).
- Apoi câte un rând de caractere pentru fiecare rând de podea, **primul rând = nordul** (sus pe ecran). Un caracter = 1 m.
- Mărimi: `1x1` = 18 × 10, `2x1` = 38 × 10, `1x2` = 18 × 22, `2x2` = 38 × 22 (coloane × rânduri). Pereții nu se desenează.
- Liniile care încep cu `//` sunt comentarii.
- Fișierele `Room_Start*.txt` sunt start rooms (fără inamici), `Room_Boss*.txt` sunt boss rooms (1×1, cu boss-ul; ce boss apare pe fiecare etaj se alege în `Data/FloorGenerationConfig.asset`), `Room_Choice*.txt` choice rooms, `Room_Forge*.txt` Forge (toate 1×1); restul sunt combat rooms. Generatorul de etaj le ia din `Data/RoomCatalog.asset`, completat automat la rebuild.
- Fișierele `Room_Tutorial_<n>_<Nume>.txt` sunt rooms fixe din scena Tutorial: se construiesc la fel, dar nu intră în catalog, deci nu apar pe etaje normale.

| Caracter | Ce e |
|---|---|
| `.` | podea |
| `#` | obstacol (blochează mișcarea și proiectilele) |
| `X` | obstacol distructibil: blochează ca `#`, dar îl distrug bombele și charge-ul unui Charger / Warden |
| `C` | Chaser |
| `S` | Shooter |
| `R` | Charger |
| `G` | Turret (de la etajul 2) |
| `Y` | Spinner (de la etajul 3) |
| `F` | Bat (zboară peste obstacole) |
| `M` | Slime (se împarte în două) |
| `V` | Wisp (zboară și trage, de la etajul 2) |
| `E` | Bomber (explodează lângă jucător, de la etajul 3) |
| `W` | Warden (boss) |
| `T` | Tower (boss) |
| `H` | Rider (boss, etajul 3) |
| `K` | Forgemaster (boss, etajul 4) |
| `I` | item pe pedestal (choice room, exact 3) |
| `U` | upgrade de la Forge (câte unul pentru fiecare asset din `Data/ForgeUpgrades`) |
| `p` / `b` / `o` | potion / bombă / coins care stau acolo de la început (de obicei închise cu `X`) |

## Reguli (verificate de testul `RoomLayoutTests` și la rebuild)

- Ușile sunt la mijlocul fiecărei laturi de celulă, late de 2 tiles. Primele 2 tiles din fața fiecărei uși trebuie să fie podea.
- Ușile, inamicii și locul unde cad drop-urile (podeaua accesibilă cea mai apropiată de mijloc) trebuie să se poată atinge **fără** a distruge vreun `X`.
- O zonă de podea poate fi închisă doar cu `X` (de exemplu un colț cu surprize), dar niciodată complet cu `#`.
- Inamicii stau la cel puțin 3 tiles de orice ușă, ca intrarea să fie corectă.
