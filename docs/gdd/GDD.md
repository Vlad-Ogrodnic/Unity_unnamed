<!-- GDD-ul oficial al proiectului. Lead game designer-ul îl modifică direct aici, pe GitHub. -->

# Game Design Document

## Cuprins

1. [Concept](#1-concept)
2. [Core loop și structura unui run](#2-core-loop-și-structura-unui-run)
3. [Jucătorul](#3-jucătorul)
4. [Lupta](#4-lupta)
5. [Inamici](#5-inamici)
6. [Bosses](#6-bosses)
7. [Items și economie](#7-items-și-economie)
8. [Dungeon și level design](#8-dungeon-și-level-design)
9. [Meta-progression](#9-meta-progression)
10. [UI / UX](#10-ui--ux)
11. [Direcție artistică](#11-direcție-artistică)
12. [Audio](#12-audio)
13. [Scope și roadmap](#13-scope-și-roadmap)

---

# 1. Concept

## Structura jocului

**Alegere: Roguelite**

Jocul e format din **runs**. Un run înseamnă urcarea prin mai multe etaje generate procedural, fiecare încheiat cu un boss. La moarte, run-ul se termină și jucătorul o ia de la capăt cu un dungeon nou. Etajele sunt asamblate din **rooms făcute de mână, combinate aleatoriu**. Așa fiecare run e diferit, dar fiecare room e proiectat deliberat.

Între runs jucătorul păstrează o formă limitată de progres (**meta-progression**). Aceasta e gândită să răsplătească skill-ul, nu grind-ul:

- **Unlocks orizontale (majoritatea):** items, arme, abilități și personaje noi care intră în pool-ul de joc. Ele dau jucătorului **mai multe opțiuni**, nu mai multă putere. Items mai puternice sau mai complexe se deblochează mai târziu, după ce jucătorul a învățat bazele. Așa începătorii nu sunt copleșiți de RNG.
- **Vertical upgrades (puține și mici):** bonusuri permanente de stats (de exemplu HP sau damage), **limitate pe tiers**. Înainte de primul boss sunt disponibile doar câteva. Fiecare boss bătut **pentru prima dată** deblochează tier-ul următor. Progresul permanent depinde astfel de skill: nu poți face grind la nesfârșit ca să treci de un obstacol.

Meta currency și ecranul de unlocks sunt accesibile din meniu. Un hub jucabil, ca spațiu între runs, e o posibilă extindere ulterioară.

## Stilul de luptă (overview)

**Alegere: luptă mixtă, ranged + melee**

Jucătorul are două tipuri de atac, ambele îndreptate spre cursor:

- **Atacul principal e ranged:** proiectile trase continuu cât timp e ținut butonul. E instrumentul de bază și cel folosit majoritar.
- **Atacul secundar e melee:** o lovitură de aproape, puternică, gândită pentru situații specifice: inamici care au ajuns lângă jucător, inamici protejați frontal împotriva proiectilelor, curățarea rapidă a unui grup. Melee adaugă un element de risk/reward: faci mai mult damage, dar trebuie să te apropii.

Cele două atacuri se completează, iar items găsite în run le pot modifica pe fiecare separat. Detaliile (damage, cooldowns, interacțiuni) sunt descrise în secțiunea **Lupta**.

## Țintire și control

**Alegere: aim liber la 360°, separat de mișcare (twin-stick)**

Jucătorul se deplasează cu **WASD** și țintește independent cu **mouse-ul**. Atacurile pleacă în direcția cursorului, oricare ar fi direcția de mers. Așa poți să te retragi de un inamic trăgând în el în același timp, mecanica de bază a luptei.

Aim-ul liber e cea mai intuitivă variantă, inclusiv pentru jucătorii mai puțin experimentați, și garantează că orice inamic vizibil poate fi lovit. Pentru că țintirea devine ușoară, dificultatea vine din **poziționare**. Inamicii sunt proiectați să-l forțeze pe jucător să se miște constant: inamici care urmăresc jucătorul, atacuri pe zonă (AoE), proiectile care trebuie evitate și inamici rapizi. Statul pe loc și tragerea de la distanță nu trebuie să fie niciodată o strategie sigură.

## Camera

**Alegere: cameră orthographic, unghi implicit 75°, reglabil**

Jocul folosește o cameră **orthographic**, deci fără perspectivă: obiectele au aceeași mărime oriunde s-ar afla pe ecran, iar liniile paralele rămân paralele. Distanțele, vitezele proiectilelor și hitboxes se citesc la fel în orice zonă a ecranului, lucru esențial pentru un joc în care evitarea proiectilelor e o mecanică centrală. O cameră în perspectivă înclinată ar face ca obiectele din partea de sus a ecranului să pară mai mici și mai departe, iar proiectilele care se îndepărtează să pară mai lente, ceea ce ar îngreuna citirea distanțelor și evitarea atacurilor.

Unghiul implicit e **75°** față de orizontală. Podeaua apare turtită vertical cu ~3%, uniform pe tot ecranul, deci efectul e practic imperceptibil. Unghiul e un **parametru reglabil între 60° și 90°**, iar valoarea finală se stabilește prin playtest.

Camera încadrează câte un room pe ecran. În rooms mai mari decât ecranul, urmărește jucătorul în limitele room-ului. Trecerea dintr-un room în altul se face printr-o tranziție lină.

## Design pillars

Pilonii descriu experiența pe care vrem s-o ofere jocul. Sunt **ghiduri, nu reguli stricte**: ajută la evaluarea ideilor noi și la deciziile de design, dar un feature care nu se aliniază perfect cu ei nu e respins automat. Contează ca, per total, jocul să rămână fidel acestor direcții.

1. **Skill-ul contează mai mult decât norocul.** RNG-ul e binevenit și creează varietate și momente memorabile, inclusiv efecte puternice bazate pe șansă. Totuși, rezultatul unui run trebuie să depindă în principal de priceperea jucătorului. Momentele-cheie, precum boss fights, nu ar trebui decise de noroc. Meta-progression răsplătește progresul real, nu grind-ul.
2. **Mișcarea e totul.** Statul pe loc ar trebui să fie rareori o strategie sigură. Inamicii, layout-ul rooms și atacurile îl încurajează pe jucător să se repoziționeze constant.
3. **Lizibilitate înainte de toate.** Jucătorul trebuie să înțeleagă rapid ce îl poate lovi, de unde și cât de repede. Grafica și efectele vizuale susțin gameplay-ul, nu îl ascund.
4. **Fiecare run e diferit.** Combinațiile de items și de rooms fac ca fiecare încercare să se simtă nouă și să încurajeze strategii diferite.

## Pitch

*TODO*

---

# 2. Core loop și structura unui run

## Bucla principală

**Run → victorie sau moarte → meta currency → unlocks → run nou.** Meta currency se câștigă în funcție de cât de departe a ajuns jucătorul în run.

## Structura unui run

Un run are mai multe **etaje**, fiecare cu un **boss**. Un etaj se termină când jucătorul a învins boss-ul sau a curățat toate combat rooms. Atunci apare o **scară** în ultimul room vizitat; jucătorul urcă la etajul următor cu **F** (apare un prompt). Terminarea ultimului etaj înseamnă câștigarea run-ului.

Inamicii devin mai puternici de la un etaj la altul, dar și jucătorul acumulează items și upgrades pe parcurs. Cele două cresc în paralel, astfel încât **dificultatea resimțită crește încet** pe parcursul run-ului. Creșterea de dificultate nu intră în MVP și **nu** se face crescând HP-ul aceluiași inamic (ar fi ciudat ca același inamic să devină mai puternic). Pe etajele de sus apar **rooms mai grele** (mai mulți inamici, combinații mai grele), **tipuri noi de inamici** (cap. 5) și **bosses mai grei** (cap. 6), fiindcă jucătorul are deja mai multe items.

*Valori inițiale: 3 etaje în MVP, un run complet de ~20–30 de minute. Acum un run are **4 etaje**; numărul se poate schimba.*

## Salvarea run-ului

- Run-ul se salvează **singur**, după fiecare room, nu doar la începutul etajului: altfel ai putea ieși din joc ca să refaci un etaj care a mers prost.
- Dacă ieși în mijlocul unei lupte, lupta o ia de la capăt, dar cu HP-ul, potions și bombele pe care le mai aveai.
- Sunt **6 sloturi**, câte un run în fiecare. Un run nou ia primul slot liber; dacă toate sunt pline, jucătorul alege ce run înlocuiește.
- La moarte sau la victorie salvarea **se șterge**. Meta-progression (cap. 9) se va păstra separat și nu se pierde la moarte.

## Structura unui etaj

Un etaj e un **grid de rooms** legate prin uși, generat la începutul etajului din rooms făcute de mână. Un room ocupă 1×1, 2×1, 1×2 sau 2×2 celule (detalii în cap. 8). Tipuri de rooms:

- **Start room:** sigur și gol.
- **Combat rooms (majoritatea):** inamici și obstacole.
- **Choice room (garantat):** 3 items, dintre care jucătorul alege unul, iar celelalte dispar.
- **Forge (garantat):** jucătorul cheltuie coins pe upgrades pentru atacul ranged sau melee și pe consumables.
- **Merchant (nu e garantat, după MVP):** face schimburi, de exemplu un item pe alt item sau HP pe un item.
- **Boss room:** un room 1×1 dedicat, de obicei în cel mai îndepărtat punct față de start.

Jucătorul explorează etajul în ce ordine vrea. Un **minimap** arată rooms vizitate și pe cele vecine descoperite (cap. 10).

Choice room și Forge se recunosc imediat: podea și lumină aurii în choice room, portocalii în Forge, iar ușile spre ele au un cadru de aceeași culoare (ca ușa boss-ului, roșie). La intrare apare câteva secunde un titlu mare: „TREASURE ROOM: Choose one item, free” sau „FORGE: Spend your coins”.

## Bucla unui room

Când jucătorul intră într-un combat room nou, **ușile se închid** până sunt eliminați toți inamicii. Apoi se deschid, iar room-ul poate lăsa un drop: coins, healing sau consumables. Inamicii nu lasă coins, doar room-ul curățat. Rooms curățate rămân sigure. Explorarea completă a etajului aduce mai multe resurse, dar costă HP și timp.

*Posibil pe viitor: items care permit ieșirea dintr-un room înainte de a fi curățat.*

## Resurse în run

- **HP:** nu se regenerează automat (healing-ul e detaliat în cap. 3).
- **Coins:** se cheltuie la Forge și se pierd la finalul run-ului.
- **Items:** modifică atacurile, stats sau comportamentul jucătorului și se cumulează pe parcursul run-ului.
- **Consumables:** potions și bombe (bombele după MVP), detaliate în cap. 3 și 7.
- **Arme și armură (după MVP):** câte una din fiecare tip, detaliate în cap. 7.

Jucătorul începe run-ul **fără nimic în inventar** (după MVP, cu excepția unei bombe, cap. 7). Tot ce are trece la etajul următor. La moarte pierde tot, în afară de unlocks și vertical upgrades (cap. 1).

---

# 3. Jucătorul

## Stats

Jucătorul are un set de stats de bază, modificate de items, de upgrades de la Forge și de vertical upgrades:

- **Max HP** și **viteza de mișcare**
- **Ranged:** damage, fire rate, viteza proiectilului, range
- **Melee:** damage, cooldown, raza și unghiul loviturii

Viteza de mișcare de pornire e de aproximativ 6 m/s. Valorile exacte se stabilesc la balans și stau în date configurabile, nu în cod.

## Controale

| Acțiune | Tastă |
|---|---|
| Mișcare | WASD |
| Aim | Mouse |
| Atac ranged (ținut apăsat) | Click stânga |
| Atac melee | Click dreapta |
| Potion | Q |
| Bombă (ții apăsat pentru țintire, eliberezi pentru aruncare) | E |
| Interacțiune (choice room, Forge, Merchant, scară) | F |
| Dash (doar dacă e deblocat) | Space |
| Inventar | Tab |
| Pauză | Esc |

Acțiunile folosite în luptă (potion, bombă) stau pe tastele apăsate fără a lua degetele de pe WASD. Interacțiunea se folosește doar în rooms curățate, deci poate sta pe F. Tastele pot fi schimbate din setări (vezi cap. 10).

**Pickups:** coins, potions și bombe se iau **automat, la atingere**. Dacă stocul e plin, pickup-ul rămâne pe jos. Deciziile care costă ceva sau sunt ireversibile (alegerea din choice room, cumpărăturile la Forge, schimburile la Merchant) cer apăsarea tastei **F**, iar un prompt apare deasupra obiectului când jucătorul e aproape.

## HP

HP-ul e **discret**: jucătorul începe cu, de exemplu, 6 HP, iar majoritatea loviturilor iau 1 HP, cele puternice 2. Pe ecran apare ca o bară segmentată, deci jucătorul știe mereu câte lovituri mai poate încasa. După ce e lovit, jucătorul are o scurtă perioadă de **i-frames**.

## Healing și potions

Jucătorul nu se vindecă la ridicarea unui pickup, ci prin **potions** pe care le bea când decide:

- poate avea **maximum 3 potions**;
- fiecare vindecă o cantitate fixă, de exemplu 2 HP;
- băutul e **instant** și nu încetinește jucătorul (de verificat în playtest);
- cu HP plin nu se poate bea; un mic semnal vizual arată că n-a mers;
- potions se găsesc ca drops și se cumpără de la Forge.

## Dash

Jucătorul **nu are dash la început**. Dash-ul poate fi obținut ca item sau unlock și oferă o opțiune de mobilitate în plus. Decizia finală se ia după playtest.

---

# 4. Lupta

*Toate valorile din acest capitol sunt de pornire și se reglează prin playtest.*

## Atacul ranged

- Cât ții apăsat click stânga, jucătorul trage automat, cam 3 proiectile pe secundă, în direcția aim-ului.
- Proiectilele au viteză medie și bătaie limitată: dispar după aproximativ jumătate din lățimea unui room.
- Proiectilele sunt blocate de obstacole.
- Fiecare proiectil face 1 damage, iar un inamic de bază moare din 3–4 lovituri.
- La Forge se pot îmbunătăți damage-ul, rata de tragere, bătaia și viteza proiectilelor.

## Atacul melee

- Click dreapta dă o lovitură în arc, de aproximativ 90°, în direcția aim-ului, cu rază scurtă.
- Face cam 3× damage-ul unui proiectil și aplică knockback.
- Are un cooldown de aproximativ 0,8 s.
- Melee-ul e varianta riscantă, dar puternică: trebuie să intri aproape, dar faci mult damage dintr-o dată.
- Ranged și melee au cooldown-uri separate și pot fi alternate.

## Damage primit și i-frames

- Contactul cu un inamic sau cu un proiectil inamic ia 1 HP. Unii inamici de pe etajele avansate și bosses pot lua 2.
- După o lovitură, jucătorul are aproximativ 1 s de i-frames, în care personajul clipește, plus un knockback mic.

## Hit feedback

- Inamicul lovit clipește alb.
- Lovitura melee și explozia bombei au un mic hit stop (o pauză de câteva frames) și un screen shake mic.
- Deasupra inamicilor loviți apar **cifre de damage**, care se pot opri din Settings → Graphics.
- Atacurile grele ale inamicilor (de exemplu lovitura în podea a lui Forgemaster) zguduie și ele puțin ecranul.
- Inamicii obișnuiți nu au bară de viață; doar boss-ul are.

---

# 5. Inamici

În MVP sunt **3 tipuri de inamici**. Fiecare are un comportament ușor de citit, ca jucătorul să înțeleagă ce urmează să facă.

- **Chaser:** merge direct spre jucător și ia HP la contact.
- **Shooter:** păstrează distanța față de jucător și trage proiectile lente spre el.
- **Charger:** stă, apoi **telegrafiază** atacul (clipește, iar o săgeată pe podea arată direcția), apoi face charge în linie dreaptă până într-un perete sau obstacol. Direcția se fixează la începutul avertizării, ca jucătorul să se poată feri.

Pe lângă ei, tot de la primul etaj (după MVP):

- **Bat:** zboară peste obstacole (pereții room-ului îl opresc) și vine șerpuit spre jucător. Are puțin HP și apare în grup.
- **Slime:** se mișcă în sărituri, cu pauze scurte. Când moare, se împarte în 2 Slimes mici; ușile rămân închise până mor și ele.

De la etajele mai sus apar inamici mai grei:

- **Turret (de la etajul 2):** stă pe loc. Avertizează (clipește, cu direcția fixată), apoi trage o rafală de 3 proiectile spre jucător.
- **Spinner (de la etajul 3):** se apropie încet și, din când în când, avertizează și trage un cerc de proiectile lente în toate direcțiile, cu spații prin care te poți strecura.
- **Wisp (de la etajul 2):** zboară în jurul jucătorului, peste obstacole. Se oprește, avertizează, apoi trage 3 proiectile în evantai.
- **Bomber (de la etajul 3):** fuge spre jucător, se oprește lângă el și avertizează (un cerc pe podea arată cât de mare e explozia), apoi explodează. Explozia rănește și ceilalți inamici și sparge obstacolele distructibile. Omorât înainte, nu mai explodează.

Toți inamicii iau 1 HP la contact și pot fi omorâți cu ambele atacuri.

**Dificultatea pe etaje:** crește prin rooms mai grele și inamici noi, nu prin HP mai mare. Unele rooms apar doar de la etajul 2, 3 sau 4, iar cele mai ușoare nu mai apar de la etajul 3 în sus.

---

# 6. Bosses

Fiecare etaj are un boss, în boss room. Boss-ul are o **bară de viață** pe ecran și cam de 15–20 de ori HP-ul unui inamic obișnuit; cel final are mult mai mult.

În MVP, Warden era pe fiecare etaj. Acum fiecare etaj are boss-ul lui:

| Etaj | Boss | HP |
|---|---|---|
| 1 | Warden | 500 |
| 2 | Tower | 450 (ia damage doar cât e deschis) |
| 3 | Rider | 600 |
| 4 | Forgemaster | 1500 |

Inamicii chemați de un boss mor odată cu el.

## Warden (MVP)

- Alternează un **charge** peste room, avertizat cu o săgeată pe podea (ca la Charger), cu un **cerc de proiectile** în toate direcțiile.
- La jumătate din HP intră în **faza a doua**: devine mai rapid și cheamă 2 Chasers.

## Tower (după MVP)

- Stă în centrul unui room cu stâlpi; stâlpii sunt acoperire.
- Alternează mai multe **attack patterns**: proiectile în **spirală**, o **rafală țintită** spre jucător, **linii (lasere)** avertizate pe podea, care apoi lovesc pe toată lungimea, și **chemarea a 1–2 Shooters**.
- Periodic se „deschide” câteva secunde: doar atunci ia damage, iar melee-ul îi face damage dublu. Asta îl împinge pe jucător să intre aproape, cu risc. Cât e deschis **trage la fel ca de obicei**.
- Înainte să se deschidă **clipește** scurt; cât e deschis are **altă culoare** și un cerc galben pe podea. Cât e închis, are un **scut** albastru în jur și loviturile nu-i fac nimic. Bara de viață scrie și ea dacă poate fi rănit.
- **Nu** devine mai rapid la jumătate din HP: la playtest, lupta era prea grea.

## Rider (după MVP)

- Plutește în jurul jucătorului, apoi **traversează room-ul în viteză**: iese printr-un perete lateral și intră prin cel opus, de mai multe ori la rând. Cât e afară nu poate fi lovit.
- Alege linia pe care intră după locul în care era jucătorul cu puțin înainte, deci te ferești mișcându-te. Avertizarea e doar un sunet, **fără benzi pe podea**: la playtest arătau urât, iar timpul de reacție ajunge.
- Între traversări trage **evantaie de proiectile** și cheamă 2 Bats.
- La jumătate din HP intră în **faza a doua**: e mai rapid, traversează o dată în plus și lasă proiectile de o parte și de alta a drumului.

## Forgemaster (după MVP, boss-ul final)

Un fierar uriaș, cu ciocan și cu un cuptor în spate. Merge spre jucător și alege între 4 atacuri, niciodată același de două ori la rând:

- **Aruncă ciocanul** pe lângă jucător. Unde se oprește scoate un cerc de proiectile, apoi se întoarce la boss. Rănește și la întoarcere și ia **2 HP**. Direcția se fixează cu puțin înainte de aruncare (boss-ul nu se mai rotește), ca jucătorul să se poată feri și fără viteză în plus.
- **Lovește podeaua:** crăpături pornesc de la el în evantai și iau foc pe rând, până la pereți.
- **Podeaua în flăcări:** focul izbucnește sub jucător de mai multe ori și mai arde câteva secunde, deci îi ia din spațiu.
- **Inele de proiectile** cu o breșă care se mută mereu în aceeași parte; jucătorul merge odată cu ea.

Focul e mereu avertizat: podeaua se înnegrește înainte să ardă. Are **3 faze**, fiecare mai rapidă:

- **sub 65% HP:** aruncă ciocanul de două ori și face 5 crăpături în loc de 3;
- **sub 30% HP:** podeaua ia foc sub jucător continuu, peste celelalte atacuri.

---

# 7. Items și economie

*TODO: raritate și item pools, Merchant.*

## Items pasive

Primele 13 sunt din MVP; restul au fost adăugate după, iar multe dintre ele au și un dezavantaj.

Items se găsesc în choice room. Un item luat **nu mai apare** în același run. Când jucătorul stă lângă un item, îi apar numele și efectul. Numele sunt în engleză, ca tot textul din joc.

| Item | Efect |
|---|---|
| Spare Heart | +1 HP maxim, vindecă 1 HP |
| Light Boots | +15% viteză de mișcare |
| Hair Trigger | +25% fire rate |
| Scope | +30% bătaie, +20% viteza proiectilului |
| Iron Tip | +20% damage ranged |
| Heavy Gloves | +30% damage melee |
| Long Blade | +30% rază melee |
| Wide Swing | +30° unghi melee |
| Balanced Grip | −25% cooldown melee |
| Double Barrel | 2 proiectile în evantai, fire rate −20% |
| Piercing Bolt | proiectilele străpung primul inamic |
| Ricochet | proiectilele ricoșează o dată din pereți |
| Potion Belt | +2 potions, +1 la numărul maxim de potions |
| Heavy Barrel | +45% damage ranged, fire rate −25% |
| Scatter Muzzle | încă 2 proiectile, damage ranged și bătaie −35% |
| Rail Slug | străpunge încă 2 inamici, +40% viteza proiectilului, fire rate −20% |
| Greatsword | +60% damage melee, +15% rază melee, +35% cooldown melee |
| Duelist's Sash | −20% cooldown melee, +10% viteză de mișcare, damage ranged −15% |
| Glass Core | +35% damage ranged și melee, −2 HP maxim |
| Iron Plate | +2 HP maxim, vindecă 2 HP, viteză de mișcare −10% |

## Forge (MVP)

Forge-ul vinde upgrades generice pe coins, cu **F**. Prețul unui upgrade crește de fiecare dată când e cumpărat. Upgrades puternice costă cam cât strângi pe un etaj întreg; din cele mai slabe îți permiți mai multe pe etaj.

- +1 HP maxim, vindecă 1 HP
- +10% damage ranged, +10% fire rate
- +10% damage melee, −10% cooldown melee
- +1 potion

## Coins

Coins cad la curățarea unui room (nu din inamici), cu o șansă; rooms mai mari dau în general recompense mai mari. Se cheltuie la Forge și se pierd la finalul run-ului. Meta currency e o monedă separată (cap. 1, 9).

## Arme și armură (după MVP)

Jucătorul păstrează cele două atacuri din cap. 4, dar arma cu care le face se poate schimba. În run se găsesc **arme diferite** pentru fiecare tip de atac, plus **armuri**.

- Jucătorul are **câte un slot**: o armă ranged, o armă melee și o armură. Așa, ambele atacuri sunt mereu disponibile.
- Nu există arme de rezervă. Când iei o armă nouă, cea veche **rămâne pe jos** și o poți lua înapoi.
- Schimbul se face cu **F**, cu prompt deasupra obiectului, pentru că înlocuiește ceva. Se poate face oricând, inclusiv în luptă.
- **Upgrade-urile de la Forge țin de atac, nu de armă:** dacă schimbi arma, cea nouă le primește.
- **Armura** transformă loviturile puternice (2 HP) în lovituri de 1 HP. Loviturile normale rămân de 1 HP.

## Bombe (după MVP; detaliile se confirmă prin playtest)

Bomba e un consumable cu stoc limitat, folosit pentru damage pe zonă și pentru a distruge obstacole distructibile (cap. 8).

- Cât timp ții tasta apăsată, pe podea apare un **cerc care arată unde va ateriza**. Cercul urmează cursorul, până la o distanță maximă.
- Bomba e aruncată **în arc, peste obstacole și inamici**, și explodează la aterizare. Zborul durează destul (cam o secundă) cât inamicii să poată reacționa; altfel bomba ar fi prea puternică. Spre deosebire de atacul ranged, nu e blocată de obstacole, deci poate lovi inamicii ascunși.
- Bomba are o **umbră pe podea**, ca să se vadă unde e, la orice unghi al camerei.
- Explozia lovește **tot ce e în rază**, inclusiv în spatele obstacolelor fixe, și îi împinge pe toți dinspre centru (knockback). Omoară dintr-o lovitură orice inamic obișnuit; jucătorului îi ia **1 HP** (jumătate de inimă). Distruge obstacolele distructibile din rază. Secret rooms nu intră în MVP.
- Run-ul începe cu **1 bombă**, ca jucătorul să afle că există; restul vin ca drop la curățarea unui room, cu o șansă proprie (independentă de potion, pot cădea amândouă). Stoc maxim: **5**.

*Variante de testat: items care modifică bomba (de exemplu mină sau shockwave).*

---

# 8. Dungeon și level design

## Grid și rooms

- Etajul e un grid de celule. Un room ocupă **1×1, 2×1, 1×2 sau 2×2** celule; o celulă are podea de 18 × 10 m, plus pereți.
- Ușile sunt la mijlocul fiecărei laturi de celulă. Între două rooms vecine există mereu o ușă, deci etajul poate avea bucle.
- Etajul se ramifică: un room nou atinge cel mult 2 rooms existente, ca să nu se adune grămadă.
- În MVP un etaj are cam 8 combat rooms, plus start room, choice room, Forge și boss room (valoare de reglat).
- În rooms mai mari decât ecranul, camera urmărește jucătorul (cap. 1).

## Obstacole

- **Obstacole fixe:** blochează mișcarea și proiectilele.
- **Obstacole distructibile (după MVP, odată cu bombele):** blochează la fel, dar le distruge explozia unei bombe sau charge-ul unui Charger / Warden (îl poți păcăli să-ți deschidă drumul). Foarte rar (~5%) lasă un potion sau o bombă (coins, când există).

## Ghid pentru rooms

Rooms se descriu ca text (`Assets/_Game/Data/RoomLayouts/`, format în README-ul de acolo). Reguli pentru orice room:

- intrarea în fiecare ușă e liberă;
- orice zonă de podea se poate atinge;
- inamicii nu încep lângă uși, ca intrarea să fie corectă.

---

# 9. Meta-progression

*TODO: meta currency, lista de unlocks orizontale, vertical upgrades și tier-urile lor.*

---

# 10. UI / UX

**Tot textul din joc e în engleză** (meniuri, HUD, prompts, items).

- **HUD:** HP ca bară segmentată, potions, coins (bombe după MVP) și prompt-ul de interacțiune deasupra obiectelor (F). Bara de viață a boss-ului apare doar în lupta cu el.
- **Inventar** (Tab): items și upgrades de la Forge luate în run, plus stats actuale ale jucătorului. Jocul stă pe pauză cât e deschis; se închide cu Tab sau Esc.
- **Minimap** (sus-dreapta): room-ul curent, rooms vizitate și vecinii descoperiți prin uși; restul e ascuns. *Idee:* rooms 1×1 desenate ca pătrat.
- **Meniuri (MVP, minimale):** main menu (Play / Load Game / Tutorial / Settings / Quit), pauză cu Esc (Resume / Main menu), ecran de final „Victory” sau „You died”, cu etajul atins, timpul, rooms curățate, inamicii învinși, damage-ul dat, items și upgrades, plus Restart / Main menu.
- **Load Game** (din main menu): cele 6 sloturi (cap. 2), cu etajul, timpul jucat și data salvării. Un slot plin continuă run-ul, unul gol începe un run nou.
- **Tutorial** (din main menu): 7 rooms scurte, în ordine: mișcare și tras, melee, potions, bombe și obstacole distructibile, choice room, Forge, apoi o luptă mică și scara. Ușa spre următorul room se deschide după ce faci lucrul învățat, iar textele arată tastele setate de jucător. Se poate ieși oricând din pauză.
- *După MVP:* meniul de unlocks.

**Settings:** volum, grafică (rezoluție, fullscreen, vsync, cifre de damage) și controale.

**Keybinds custom:** jucătorul poate schimba tastele din meniul de setări. Tastele din cap. 3 sunt doar default-urile.

---

# 11. Direcție artistică

*TODO (echipa de artă): stil vizual, temă. Constrângeri din gameplay: lizibilitate, cameră orthographic la 75°, grafica separată de logică în prefabs.*

---

# 12. Audio

*TODO: muzică (pe etaje / boss), SFX esențiale pentru feedback.*

---

# 13. Scope și roadmap

## MVP

Scopul MVP-ului e un run complet, jucabil de la început la final, cu placeholder art.

- **Jucătorul:** mișcare, aim 360°, ranged, melee, HP discret cu i-frames, potions.
- **Camera:** orthographic la 75°, încadrarea fiecărui room, urmărirea în rooms mari și tranziția între rooms.
- **Rooms:** uși care se blochează și se deblochează, obstacole fixe, template-uri făcute de mână în 4 mărimi.
- **Etaje:** generare pe grid cu start room, combat rooms, choice room, Forge și boss room, plus minimap și scara spre etajul următor. 3 etaje.
- **Inamici:** 3 tipuri: Chaser, Shooter, Charger (cap. 5).
- **Boss:** Warden, pe fiecare etaj (cap. 6).
- **Items și economie:** coins, 13 items pasive, choice room, upgrades la Forge (cap. 7).
- **UI:** HUD, minimap, main menu, pauză, ecranul de final de run, tot în engleză (cap. 10).

## Nice to have

- Meta-progression (meta currency, unlocks), primul pe listă după MVP.
- Merchant, dash-ul ca item.
- Arme și armură interschimbabile (cap. 7).
- Bombe și obstacole distructibile (cap. 7, 8): de implementat la un moment dat, nu neapărat în MVP.
- Inamici noi (de exemplu turret) și creșterea dificultății pe etaje.
- Bosses diferiți pe etaje (de exemplu Tower, cap. 6).
- Rooms cu mecanisme, de exemplu pressure plates care deschid ușile.
- Keybinds custom, setarea unghiului camerei.
- Secret rooms, mai multe personaje, hub.

## Out of scope

Controller, multiplayer, mobile, poveste sau dialoguri.

## Ordinea de implementare

1. **Cleanup:** structura de foldere, asmdefs, Input System, scene de test.
2. **Un room jucabil:** mișcare, aim, atacul ranged, un inamic, camera orthographic.
3. **Lupta completă:** melee, HP și i-frames, potions, cele 3 tipuri de inamici.
4. **Dungeon:** componenta Room, uși, generarea etajelor, minimap.
5. **Run complet:** 3 etaje cu scară și boss, coins, Forge, choice room, items, HUD, meniuri.
6. **Meta-progression și polish.**
