# Feature plan

Lista de lucru pentru MVP, împărțită pe milestones, în ordinea din GDD cap. 13. Ce am scos din MVP stă la final, în **După MVP**.

**Cum se citește un task**
- **Depinde de:** ce trebuie să fie gata înainte.
- **Gata când:** criteriile de acceptare; se verifică manual în scena sandbox (plus testele, unde scrie).
- **GDD:** capitolul cu regulile de design.
- Detaliile tehnice (ce clase, unde stau) sunt în [ARCHITECTURE.md](ARCHITECTURE.md).

**Status:** `[ ]` de făcut · `[~]` în lucru · `[x]` gata. Se bifează aici și în checklist-ul issue-ului.

**ID-urile nu se renumerotează.** Un task scos din MVP își păstrează ID-ul și se mută în secțiunea **După MVP**, ca să rămână valabile referințele din issues, branch-uri și commit-uri.

## Issues pe GitHub

Un issue pe milestone, cu task-urile ca checklist (titlu: `[M2] Lupta completă`), în milestone-ul GitHub cu același nume. PR-ul care termină milestone-ul închide issue-ul (`Closes #<nr>`).

**Paralelizare:** în fiecare milestone, task-urile fără dependențe între ele pot fi luate de oameni diferiți. Sunt marcate sub tabelul fiecărui milestone.

---

## M0 · Fundația proiectului

Scop: o bază curată pe care pot lucra mai mulți oameni fără conflicte. Rapid, dar înaintea oricărui feature.

| ID | Task | Depinde de |
|---|---|---|
| M0-01 | Structura de foldere și asmdefs | – |
| M0-02 | Input System: acțiunile jocului | M0-01 |
| M0-03 | Layers și collision matrix | – |
| M0-04 | Contractele de bază (`Game.Core`) | M0-01 |
| M0-05 | Scena sandbox și materialele placeholder | M0-01 |

- [x] **M0-01 Structura de foldere și asmdefs**
  Creează `Assets/_Game/` conform ARCHITECTURE §2, cu `Game.Runtime`, `Game.Editor`, `Game.Tests.EditMode`, `Game.Tests.PlayMode`.
  *Gata când:* proiectul compilează; un test EditMode gol rulează și trece. Codul vechi din `Assets/Scripts/` nu e modificat.

- [x] **M0-02 Input System: acțiunile jocului**
  `GameControls.inputactions` cu action map-ul `Gameplay`: Move (WASD), Aim (poziția mouse-ului), Fire (LMB, ținut), Melee (RMB), Bomb (E, apăsat/eliberat), Potion (Q), Interact (F), Dash (Space), Pause (Esc). Clasa C# generată.
  *Gata când:* acțiunile există și pot fi citite dintr-un script de test. **GDD:** cap. 3, Controale.
  *Notă:* setarea `activeInputHandler` rămâne pe „Both” cât timp codul vechi mai folosește `Input.GetAxis`.

- [x] **M0-03 Layers și collision matrix**
  Layers și matricea din ARCHITECTURE §3.
  *Gata când:* layers există, matricea e setată conform tabelului.

- [x] **M0-04 Contractele de bază**
  `Team`, `DamageInfo`, `IDamageable`, `IAimProvider`, `IInteractable`, `PrefabPool`.
  *Gata când:* compilează; teste EditMode pentru `PrefabPool` (ia/returnează obiecte).

- [x] **M0-05 Scena sandbox și materialele placeholder**
  `Scenes/Sandbox/Sandbox_Template.unity`: podea, câțiva pereți, lumină, camera. Materiale simple: jucător, inamic, proiectil jucător, proiectil inamic, obstacol, pickup.
  *Gata când:* scena se deschide și arată un room gol; fiecare programator își poate face o copie.

---

## M1 · Un room jucabil

Scop: primul lucru jucabil. Jucătorul se mișcă, țintește, trage și omoară un inamic, văzut prin camera finală.

| ID | Task | Depinde de |
|---|---|---|
| M1-01 | Player movement | M0-02 |
| M1-02 | Player aim | M0-02, M0-04 |
| M1-03 | Health și damage | M0-04 |
| M1-04 | Atacul ranged și proiectile | M1-02, M1-03 |
| M1-05 | Inamicul Chaser | M1-03 |
| M1-06 | Camera orthographic pentru un room | M0-05 |

Paralel: M1-01 / M1-02 / M1-03 / M1-06 se pot face simultan.

- [x] **M1-01 Player movement**
  `PlayerInputReader`, `PlayerMovement`, `PlayerConfig`. Prefab `Player` (capsulă în `Visual`).
  *Gata când:* jucătorul se mișcă în 8 direcții, cu viteză constantă pe diagonală, se oprește la pereți, nu se rotește și nu cade. Viteza se schimbă din `PlayerConfig`. **GDD:** cap. 3.

- [x] **M1-02 Player aim**
  `PlayerAim` (`IAimProvider`): raycast de la mouse pe planul podelei. Un indicator simplu de direcție în `Visual` (ascuns deocamdată: `AimPivot` e dezactivat în prefab).
  *Gata când:* direcția urmează cursorul corect în orice colț al ecranului, la unghiuri de cameră între 60° și 90°. **GDD:** cap. 1, Țintire.

- [x] **M1-03 Health și damage**
  `Health` (`IDamageable`) cu i-frames opționale și evenimente; `HitFlash` pe `Visual`.
  *Gata când:* teste EditMode/PlayMode: damage scade HP, i-frames blochează damage-ul repetat, la 0 HP se declanșează `Died` o singură dată. Obiectul lovit clipește alb. **GDD:** cap. 3 HP, cap. 4.

- [x] **M1-04 Atacul ranged și proiectile**
  `RangedAttack`, `Projectile`, `RangedAttackConfig`; proiectile din pool.
  *Gata când:* cât timp e ținut LMB, jucătorul trage cam 3 proiectile/s spre cursor; proiectilele dispar la obstacole și după bătaia maximă; fac 1 damage inamicilor și nu lovesc jucătorul. **GDD:** cap. 4, Atacul ranged.

- [x] **M1-05 Inamicul Chaser**
  `ChaserBehaviour`, `ContactDamage`, `EnemyConfig`. Prefab `Enemy_Chaser`.
  *Gata când:* inamicul merge spre jucător, îi ia 1 HP la contact, moare din 3–4 proiectile. Jucătorul are i-frames ~1 s și knockback mic după lovitură. **GDD:** cap. 4, Damage primit.

- [x] **M1-06 Camera orthographic pentru un room**
  `RoomCameraRig`, `CameraConfig`, `CameraFraming` (funcție pură, cu teste).
  *Gata când:* camera orthographic la 75° încadrează tot room-ul la 16:9 și 16:10; unghiul se schimbă din config fără să iasă room-ul din cadru. **GDD:** cap. 1, Camera.

**Demo M1:** în scena sandbox, jucătorul omoară 3 Chasers fără să fie omorât.

---

## M2 · Lupta completă

Scop: kit-ul de luptă al jucătorului din MVP și cele 3 tipuri de inamici, într-un singur room.

| ID | Task | Depinde de |
|---|---|---|
| M2-01 | Atacul melee | M1-02, M1-03 |
| M2-02 | Moartea jucătorului și restart (provizoriu) | M1-03 |
| M2-03 | Inventar, potions, pickups automate | M1-03 |
| M2-06 | Inamicul Shooter | M1-04, M1-05 |
| M2-07 | Inamicul Charger | M1-05 |
| M2-09 | Hit stop și screen shake | M1-03 |

Paralel: melee / inventar / inamici / feedback sunt independente. (M2-04, M2-05 și M2-08 sunt în **După MVP**.)

- [x] **M2-01 Atacul melee:** RMB, arc de ~90° spre aim (GDD: ~120°, redus după primul playtest), rază scurtă, ~3× damage-ul unui proiectil, knockback, cooldown ~0,8 s, separat de ranged. *Gata când:* lovește doar inamicii din arc, îi împinge, cooldown-ul se respectă, ranged și melee pot fi alternate. **GDD:** cap. 4, Atacul melee.
- [x] **M2-02 Moartea jucătorului și restart (provizoriu):** la 0 HP jocul se oprește și apare un ecran simplu „Ai murit — R pentru restart”. Tasta R există doar pe acest ecran provizoriu, care se înlocuiește în M4-07. *Gata când:* restart-ul readuce room-ul la starea inițială.
- [x] **M2-03 Inventar, potions, pickups automate:** `PlayerInventory` (deocamdată doar potions: max 3, inventar gol la start; coins vin în M4-02), `Pickup`. Q bea un potion: +2 HP, instant, fără încetinire. Cu HP plin nu se poate bea; apare un mic semnal vizual că n-a mers. *Gata când:* pickup-urile se iau la atingere doar dacă e loc, altfel rămân pe jos; potion-ul nu trece de HP maxim; teste EditMode pentru inventar. **GDD:** cap. 3, Healing și potions; Controale.
- [x] **M2-06 Inamicul Shooter:** păstrează distanța și trage proiectile lente spre jucător.
- [x] **M2-07 Inamicul Charger:** stă, „telegrafiază” (clipește ~0,5 s, iar o săgeată pe podea arată direcția), apoi face charge în linie dreaptă; se oprește în pereți.
- [x] **M2-09 Hit stop și screen shake:** la lovitura melee (și la explozia bombei, dacă bombele intră), prin evenimente. Intensitatea din config. **GDD:** cap. 4, Hit feedback.

Fiecare inamic: *Gata când* comportamentul e lizibil (jucătorul înțelege ce urmează să facă), valorile sunt în `EnemyConfig`, iar inamicul poate fi omorât cu ambele atacuri. **GDD:** cap. 13 (MVP); cap. 5 e încă de scris.

**Demo M2:** un room cu câte un Chaser, Shooter și Charger, învinși folosind ranged și melee.

---

## M3 · Dungeon

Scop: un etaj generat, cu rooms conectate și explorare. În M3 etajul are start room și combat rooms; boss room, choice room și Forge se adaugă în M4.

**Ținta imediată:** M2 + M3, adică un etaj jucabil.

| ID | Task | Depinde de |
|---|---|---|
| M3-01 | Room și Door | M1-05 |
| M3-02 | Generarea layout-ului (logică pură) | M0-04 |
| M3-03 | Construirea etajului în scenă | M3-01, M3-02 |
| M3-04 | Camera între rooms și în rooms mari | M1-06, M3-01 |
| M3-05 | Template-uri de rooms | M3-01 |
| M3-06 | Minimap | M3-03 |

Paralel: M3-01 și M3-02 sunt independente; M3-05 se poate face de un designer imediat ce există M3-01.

- [x] **M3-01 Room și Door:** stările `Unvisited → Active → Cleared`; ușile unui combat room se închid la intrare și se deschid când moare ultimul inamic; rooms curățate rămân sigure. La curățare room-ul poate lăsa un drop (în M3: potion, cu șansă din config; coins se adaugă în M4-02). **GDD:** cap. 2, Bucla unui room.
- [x] **M3-02 Generarea layout-ului:** `FloorLayoutGenerator` cu seed, pe grid. Rooms ocupă 1×1, 2×1, 1×2 sau 2×2 celule. În M3: un start room și combat rooms (tipurile Boss, Choice, Forge vin în M4). *Gata când:* teste EditMode: toate rooms accesibile din start, exact un start room, rooms nu se suprapun, ușile leagă doar rooms vecine, același seed dă același layout. **GDD:** cap. 2, Structura unui etaj.
- [x] **M3-03 Construirea etajului:** `FloorBuilder` instanțiază template-uri potrivite ca mărime și le leagă ușile. *Gata când:* la fiecare Play apare un etaj diferit, toate ușile duc unde trebuie.
- [x] **M3-04 Camera între rooms și în rooms mari:** tranziție lină la intrarea într-un room nou; în rooms mai mari decât ecranul, camera urmărește jucătorul în limitele room-ului. Înlocuiește logica veche bazată pe tag-uri. **GDD:** cap. 1, Camera.
- [x] **M3-05 Template-uri de rooms:** ~15 prefabs, în toate cele 4 mărimi, cu obstacole și puncte de spawn. Rooms se descriu ca text în `Data/RoomLayouts/` (format și reguli în README-ul de acolo) și se construiesc cu **Game → Rooms → Rebuild Room Prefabs**. Primul set: 7 rooms de luptă (1×1, 2×1, 2×2), doar cu obstacole fixe, plus un start room; scena `Sandbox_M3_Rooms` le leagă într-o buclă, ca să poată fi jucate pe rând. Între timp sunt 31 de combat rooms (M5, R2-02). Ghid scurt pentru cine face rooms noi. **GDD:** cap. 8 (de scris).
- [x] **M3-06 Minimap:** arată rooms vizitate, room-ul curent și vecinii descoperiți. **GDD:** cap. 2.

**Demo M3:** un etaj complet explorabil, cu inamici în fiecare combat room. Scena: `Sandbox_M3_Floor` (alt etaj la fiecare Play; un seed fix se pune în `FloorGenerationConfig`).

---

## M4 · Run complet

Scop: de la main menu la final de run: 3 etaje cu boss, scară, items și economie.

Inventory system-ul (coins, items, `PlayerStats`), HUD-ul și main menu-ul se lucrează separat, în paralel cu M4; specificațiile lor sunt mai jos, la **Lucrate separat**. Task-urile din M4 care le folosesc (choice room, Forge, coins în HUD) se leagă de ele când sunt gata.

| ID | Task | Depinde de |
|---|---|---|
| M4-01 | RunManager, 3 etaje și scara | M3-03 |
| M4-04 | Choice room | M4-03 |
| M4-05 | Forge | M4-02, M4-03 |
| M4-07 | Pauză și final de run | M4-01 |
| M4-08 | Boss | M3-03 |
| M4-09 | Damage și HP-ul inamicilor ×10 | M2 |

Paralel: M4-01 / M4-08 / M4-09 sunt independente.

- [x] **M4-01 RunManager, 3 etaje și scara:** etajul se termină când ai învins boss-ul sau ai curățat toate combat rooms; atunci apare scara spre etajul următor **în ultimul room vizitat**, folosită cu F (cu prompt deasupra scării: componenta de interacțiune cu F și un prompt simplu, refolosite apoi de choice room și Forge). După etajul 3: victorie. HP-ul, potions, coins și items se păstrează între etaje. Fără creștere de dificultate în MVP. **GDD:** cap. 2, Structura unui run.
- [x] **M4-04 Choice room:** 3 items, alegi unul cu F, celelalte dispar; garantat pe fiecare etaj. Când stai lângă un item apar numele și efectul lui. Folosește items din M4-03. **GDD:** cap. 2.
- [x] **M4-05 Forge:** upgrades generice plătite cu coins, cumpărate cu F, cu prețul crescând la fiecare cumpărare: +1 HP maxim, +10% damage ranged, +10% fire rate, +10% damage melee, −10% cooldown melee, +1 potion. Room garantat pe fiecare etaj. Folosește coins (M4-02) și `PlayerStats` (M4-03). **GDD:** cap. 2.
- [x] **M4-07 Pauză și final de run:** minimal, doar cât să ne putem plimba între ecrane la playtest. Pauză (Esc): Resume / Main menu. Final de run: „Victory” sau „You died”, etajul atins, Restart / Main menu. Înlocuiește ecranul provizoriu din M2-02. Main menu-ul (Play / Quit) se face separat.
- [x] **M4-08 Boss „Warden”:** boss room, de obicei în cel mai îndepărtat punct față de start. Alternează un charge peste room (cu săgeata de avertizare a Charger-ului) cu un cerc de proiectile în toate direcțiile. La 50% HP: mai rapid și cheamă 2 Chasers. Are bară de viață, sus pe ecran, cât timp ești în boss room, și cam de 15–20 de ori HP-ul unui inamic obișnuit. Boss room-ul e un room 1×1 dedicat, fără alți inamici. Ușa spre boss room are un cadru roșu, iar pe minimap boss room-ul apare roșu de cum e descoperit, ca să nu intri din greșeală. **GDD:** cap. 2, cap. 6.
- [x] **M4-09 Damage și HP-ul inamicilor ×10:** valorile interne de damage și HP ale inamicilor se înmulțesc cu 10 (proiectil 10, Chaser 30 HP), ca procentele de la items și Forge să conteze. Jucătorul nu vede diferența; HP-ul jucătorului rămâne discret (6). Se face înainte de M4-03 și M4-05.

**Demo M4 = MVP:** un run complet de 3 etaje, jucabil de la main menu până la ecranul de final. Scena jocului: `Scenes/Main/Game.unity`; build-ul pornește din `MainMenu.unity`.

---

## M5 · Bombe și al doilea boss (după MVP)

Primul pas după MVP. Nu depinde de inventarul lucrat separat, cu o excepție: stocul de bombe stă în `PlayerInventory`, deci se face coordonat cu cine lucrează la inventar.

| ID | Task | Depinde de |
|---|---|---|
| M2-04 | Bombe | M2 |
| M2-05 | Obstacole distructibile | M2-04 |
| M5-01 | Boss „Tower” și boss pe etaje | M4-08 |
| M3-05 | Restul rooms (până la ~15) | M3-05 (primul set); `X` după M2-05 |

Paralel: M2-04 și M5-01 sunt independente; rooms se pot face oricând.

- [x] **M2-04 Bombe:** cât e ținut E apare pe podea cercul de aterizare, care urmează cursorul până la o distanță maximă; la eliberare bomba zboară în arc peste obstacole și inamici (cam o secundă de zbor, ca inamicii să poată reacționa), cu umbră pe podea, și explodează la aterizare. Explozia lovește tot din rază, și prin obstacole: omoară orice inamic obișnuit (damage ~60), jucătorului îi ia 1 HP, îi împinge pe toți dinspre centru, cu hit stop și screen shake. Run-ul începe cu **1 bombă**; restul vin ca drop la curățarea unui room, cu șansă proprie (independentă de potion); se iau automat la atingere; stoc maxim **5**. Contorul din HUD se adaugă de cine face HUD-ul. *Gata când:* bomba aterizează unde arată cercul, explozia lovește în rază (inclusiv jucătorul), stocul respectă limitele. **GDD:** cap. 7, Bombe.
- [x] **M2-05 Obstacole distructibile:** `DestructibleObstacle`: blochează mișcarea și proiectilele ca un obstacol normal; e distrus de explozia unei bombe **și de charge-ul unui Charger sau al Warden-ului**. La distrugere, ~5% șansă de potion sau bombă. Caracterul `X` din layout-urile de rooms devine permis. *Gata când:* bomba și charge-ul distrug obstacolele `X`, proiectilele și melee-ul nu. **GDD:** cap. 8, Obstacole.
- [x] **M5-01 Boss „Tower” și boss pe etaje:** stă în centrul unui boss room 1×1 cu stâlpi (acoperire). Alternează patterns: spirală, rafală țintită spre jucător, linii (lasere) avertizate pe podea, chemarea a 1–2 Shooters (mor odată cu el). Periodic se „deschide” câteva secunde: clipește înainte, are altă culoare cât e deschis, trage la fel; doar atunci ia damage, iar melee-ul îi face dublu. Același HP ca Warden, aceeași bară de viață. La 50% HP puțin mai rapid, doar dacă rămâne echilibrat. Etajul 1 are Warden, etajul 2 Tower, etajul 3 unul dintre ei la întâmplare. *Gata când:* Tower ia damage doar deschis, melee-ul face dublu atunci, fiecare etaj are boss-ul corect. **GDD:** cap. 6.
- [x] **M3-05 Restul rooms:** de la primul set (7 combat rooms + start) la ~15, în toate mărimile (inclusiv 1×2), cu combinații de inamici; după M2-05 și rooms cu obstacole `X`. Se fac după ghidul din `Data/RoomLayouts/README.md` și GDD cap. 8. *Gata când:* fiecare mărime are cel puțin 2 rooms, toate trec validarea la **Rebuild Room Prefabs**. **GDD:** cap. 8.

**Demo M5:** un run în care bombele deschid drumul prin obstacole `X`, iar etajul 2 are Tower.

---

## Lucrate separat

Fac parte din MVP, dar se lucrează în paralel cu M4, în afara acestui plan. Specificațiile rămân aici ca referință.

- [x] **M4-02 Coins și drop-uri:** coins doar la curățarea unui room, nu din inamici, cu o șansă; rooms mai mari dau mai mult. Valorile în `RoomConfig`. **GDD:** cap. 2, Bucla unui room.
- [x] **M4-03 Items pasive și PlayerStats:** un item apare o singură dată pe run. `ItemDefinition`, `StatModifier`, items pasive; teste EditMode pentru stats. Lista (nume în engleză):
  - *Stats:* **Spare Heart** (+1 HP maxim, vindecă 1), **Light Boots** (+15% viteză), **Hair Trigger** (+25% fire rate), **Scope** (+30% bătaie, +20% viteza proiectilului), **Iron Tip** (+20% damage ranged), **Heavy Gloves** (+30% damage melee), **Long Blade** (+30% rază melee), **Wide Swing** (+30° unghi melee), **Balanced Grip** (−25% cooldown melee).
  - *Comportament:* **Double Barrel** (2 proiectile în evantai, fire rate −20%), **Piercing Bolt** (proiectilele străpung primul inamic), **Ricochet** (proiectilele ricoșează o dată din pereți), **Potion Belt** (+2 potions, +1 la numărul maxim).
- [x] **M4-06 HUD:** HP ca bară segmentată, potions, prompt-ul de interacțiune; coins când există M4-02 (și bombe, dacă intră). Inamicii obișnuiți nu au bară de viață; bara boss-ului se face în M4-08. **GDD:** cap. 3.
- [x] **Main menu:** Play / Quit și Settings: audio, grafică (rezoluție, fullscreen, vsync), controale cu taste care pot fi schimbate. Load Game e vizibil, dar inactiv: salvarea nu se face deocamdată.

---

## Runda 2 (după primul playtest)

- [x] **R2-01 Choice room și Forge clare:** titlu la intrare, podea, lumină și cadre de uși colorate, prețul mereu vizibil deasupra fiecărui upgrade. Potion Belt dă și 2 potions.
- [x] **R2-02 Rooms:** 15 combat rooms noi, cu obstacole `X` în grupuri mici și pickups închise în colțuri; Warehouse, Switchback și Crossroads refăcute.
- [x] **R2-03 Placeholders mai clare:** modele proprii pentru pickups, items, upgrades, jucător, inamici și boși; icons în HUD.
- [x] **R2-04 Tutorial:** scenă separată cu 7 rooms, pornită din main menu.
- [x] **R2-05 Dificultate pe etaje:** inamicii Turret (etajul 2+) și Spinner (etajul 3), rooms legate de etaje. **GDD:** cap. 5.
- [x] **R2-06 Sunet în joc:** efecte și muzică placeholder, prin mixer.
- [x] **R2-07 Finisaje:** inamicii ocolesc obstacolele, efecte vizuale de luptă, volum și items în meniul de pauză, timp și inamici învinși pe ecranul de final, buguri reparate.
- [~] **R2-08 Tower și inamici noi:** Tower mai ușor, cu scut și lasere clare; Shooter redesenat; Bat, Slime, Wisp, Bomber și 9 rooms. **GDD:** cap. 5, 6. (De verificat la playtest.)
- [~] **R2-09 Rider, Forgemaster, etajul 4:** boss nou pe etajul 3 (traversează room-ul dintr-o parte în alta, fără benzi pe podea), etaj 4 cu rooms grele și boss-ul final Forgemaster: 3 faze, ciocan care se întoarce, crăpături, podea în flăcări, inele cu breșă mobilă. L-a înlocuit pe Slime King (prea ușor, prea puțin original). (De verificat la playtest; GDD cap. 2 și 6 de actualizat.)
- [~] **R2-10 Inventar:** ecran pe Tab cu items, upgrades și stats; viteza jucătorului +10%. (GDD cap. 3 și 10 de actualizat.)
- [~] **R2-11 Conținut și feedback:** 7 items pasive noi (20 în total), 12 rooms de luptă noi, numere de damage deasupra inamicilor, end screen cu rooms, damage și items. (De verificat la playtest; GDD cap. 7 și 10 de actualizat.)
- [~] **R2-12 Salvare:** Load Game cu 6 sloturi. Run-ul se salvează singur după fiecare room și la orice schimbare (items, upgrades, coins, HP). O luptă întreruptă reîncepe, dar cu HP-ul și consumabilele rămase. Salvarea se șterge la moarte și la victorie; meta-progression, când va exista, se ține separat și rămâne. (De verificat la playtest; GDD cap. 10 de actualizat.)
- [x] **R2-13 Playtest mai rapid:** meniu pe F1 (doar în Editor și development builds): salt la orice etaj, boss sau room, items și upgrades gratis, „Can't die”. Toggle pentru numerele de damage în Settings → Graphics.

---

## Observații din playtest

- **Game feel (după M3):** lupta se simte mai mult ca un arena / horde shooter decât ca un dungeon crawler cu rooms. Suspect principal: aim-ul liber la 360° cu mouse-ul, dar vrem să rezolvăm **fără** să limităm aim-ul. Pârghii posibile, de încercat la playtest: viteza și bătaia proiectilelor, viteza jucătorului, numărul de inamici pe room și cât de „deliberate” sunt atacurile lor, pattern-uri de proiectile inamice care cer mișcare, knockback, mărimea rooms. De revăzut mai târziu.
  - Idee de încercat: inamici care trag și în alte direcții decât direct spre jucător (de exemplu în jurul lor), ca lupta să se apropie de un bullet hell ușor. Doar idee, nu se implementează acum.

---

## După MVP

Task-urile scoase din MVP (cu ID-ul păstrat) și ideile notate. Se detaliază în task-uri când ajungem la ele.

**Scoase din MVP**
- **M2-04 Bombe**, **M2-05 Obstacole distructibile**: mutate în M5.
- **M2-08 Inamicul Turret**: făcut în R2-05.

**Idei notate**
- Mai multe tipuri de inamici (vor fi necesare pentru dificultatea pe etaje; care anume, de decis).
- Dificultatea pe etaje: rooms mai grele **și** tipuri noi de inamici pe etajele de sus (decis ca direcție); **nu** prin HP mai mare pentru același inamic; cum exact, de decis când ajungem acolo.
- **Tot jocul e în engleză** (decis): meniuri, HUD, prompts, nume și descrieri de items.
- Un item care îți dă un avantaj la run-ul următor.
- Arme și armură interschimbabile (GDD cap. 7): câte un slot pentru armă ranged, armă melee și armură; schimb cu F, arma veche rămâne pe jos.
- Minimap: rooms 1×1 desenate ca pătrat, nu dreptunghi.

**Din GDD cap. 13, Nice to have:** meta-progression, Merchant, dash ca item, câte un boss pe fiecare etaj, rooms cu pressure plates, keybinds custom, setarea unghiului camerei, secret rooms, personaje noi, hub.
