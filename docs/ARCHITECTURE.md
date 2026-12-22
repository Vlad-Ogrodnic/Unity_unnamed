# Arhitectura codului

Cum e organizat codul de gameplay. Regulile generale de lucru (branch-uri, PR-uri, prefabs cu `Visual`) sunt în [CONTRIBUTING.md](../CONTRIBUTING.md); design-ul jocului e în [GDD](gdd/GDD.md). Aici sunt deciziile tehnice: ce sisteme există, cum comunică și unde stă fiecare lucru.

Dacă un feature nou nu se potrivește cu ce scrie aici, se discută și se actualizează documentul **înainte** de a scrie codul.

---

## 1. Principii

1. **Componente mici, cu o singură responsabilitate.** `Health` nu știe de UI, `PlayerMovement` nu știe de arme. Un obiect de gameplay e o compoziție de componente.
2. **Comunicare prin contracte, nu prin tipuri concrete.** Sistemele vorbesc prin interfețe (`IDamageable`, `IAimProvider`, `IInteractable`) și prin evenimente C# (`event Action<...>`). Proiectilul lovește un `IDamageable`, nu un `Enemy`.
3. **Date separate de logică.** Toate valorile de balans (HP, damage, viteze, cooldowns, prețuri) stau în ScriptableObjects din `_Game/Data/`. În cod nu există numere magice de gameplay.
4. **Logica pură e C# simplu, testabil.** Generarea etajelor, calculul încadrării camerei, stats cu modificatori: clase fără `MonoBehaviour`, cu teste EditMode. `MonoBehaviour`-ul doar le apelează și aplică rezultatul în scenă.
5. **Gameplay separat de grafică.** Root-ul prefab-ului are scripturile și colliderele; copilul `Visual` are doar grafica. Gameplay-ul nu caută nimic în `Visual`; feedback-ul vizual ascultă evenimente (vezi §6).
6. **Fără căutări globale la runtime.** Fără `FindObjectOfType`, `GameObject.Find`, tag-uri în `Update`. Referințele se setează în Inspector sau sunt injectate de cine creează obiectul (de exemplu `FloorBuilder` dă fiecărui `Room` referințele de care are nevoie).
7. **Simplu înainte de general.** Nu construim sisteme generice „pentru viitor”. Când al doilea caz real apare, atunci extragem abstracția.

---

## 2. Structura de foldere

```
Assets/_Game/
├── Scripts/
│   ├── Runtime/            Game.Runtime.asmdef
│   │   ├── Core/           Health, DamageInfo, Team, interfețe comune, pooling, utilitare
│   │   ├── Player/         input, mișcare, aim, inventar, interacțiune
│   │   ├── Combat/         ranged, melee, proiectile, bombe
│   │   ├── Enemies/        comportamente de inamici, contact damage
│   │   ├── Rooms/          Room, Door, spawn de inamici
│   │   ├── Dungeon/        generarea etajului (logică pură) + construirea lui în scenă
│   │   ├── CameraRig/      camera orthographic și încadrarea room-ului
│   │   ├── Items/          pickups, items pasive, stats cu modificatori
│   │   ├── Economy/        coins, Forge, choice room
│   │   ├── Run/            starea run-ului, trecerea între etaje, final de run
│   │   ├── Tutorial/       lecțiile și textele din scena Tutorial
│   │   ├── Feedback/       hit flash, hit stop, screen shake
│   │   └── UI/             HUD, minimap, meniuri
│   ├── Editor/             Game.Editor.asmdef (unelte de editor, opțional)
│   └── Tests/
│       ├── EditMode/       Game.Tests.EditMode.asmdef
│       └── PlayMode/       Game.Tests.PlayMode.asmdef
├── Data/                   ScriptableObjects de balans (PlayerConfig, EnemyConfig_Chaser, ...)
├── Art/, Audio/            grafica, fonturile și sunetele finale (deocamdată main menu)
├── Input/                  GameControls.inputactions
├── Prefabs/                Player, Enemies/, Projectiles/, Rooms/, Pickups/, UI/
├── Materials/              materialele placeholder, colorate pe categorii
└── Scenes/
    ├── Main/               scenele jocului (MainMenu, Game)
    └── Sandbox/            o scenă personală per programator
```

- **Namespace = folder:** `Game.Core`, `Game.Player`, `Game.Combat` etc.
- **Input:** `GameControls.cs` e generat automat din `Input/GameControls.inputactions` (în `Scripts/Runtime/Player/`, namespace `Game.Player`). Nu se editează de mână; se modifică asset-ul și Unity regenerează clasa.
- **Un singur asmdef de runtime** (`Game.Runtime`). Pentru mărimea proiectului, mai multe asmdefs ar adăuga doar fricțiune; folderele și namespace-urile țin ordinea.
- Codul vechi din `Assets/Scripts/` rămâne neatins până când echipa decide să-l înlocuiască.

---

## 3. Lumea jocului

- **3D, gameplay pe planul XZ.** Y e „în sus”. Tot ce se mișcă are Y fixat (constraints pe Rigidbody).
- **Unități:** 1 unitate = 1 metru. Jucătorul e o capsulă de ~1 m înălțime.
- **Camera:** orthographic, înclinată la 75° (reglabil 60–90°). Vezi §5, Camera.

### Layers (Project Settings → Tags and Layers)

| Layer | Ce conține |
|---|---|
| `Ground` | podeaua (există deja) |
| `Obstacle` | pereți, pietre, obstacole |
| `Player` | jucătorul |
| `Enemy` | inamicii |
| `PlayerProjectile` | proiectilele jucătorului |
| `EnemyProjectile` | proiectilele inamicilor |
| `Pickup` | coins, potions, bombe pe jos |
| `Interactable` | obiecte cu F (choice room, Forge) |
| `RoomTrigger` | triggerele care detectează intrarea în room |

Collision matrix: proiectilele jucătorului lovesc doar `Enemy` și `Obstacle`; cele ale inamicilor doar `Player` și `Obstacle`; `Pickup` și `Interactable` interacționează doar cu `Player`. Astfel nu există friendly fire și nu trebuie verificat în cod.

Perechile care se ciocnesc (toate celelalte combinații între layers de mai sus sunt ignorate):

| Layer | Se ciocnește cu |
|---|---|
| `Ground` | `Ground`, `Player`, `Enemy` |
| `Obstacle` | `Player`, `Enemy`, `PlayerProjectile`, `EnemyProjectile` |
| `Player` | `Ground`, `Obstacle`, `Enemy`, `EnemyProjectile`, `Pickup`, `Interactable`, `RoomTrigger` |
| `Enemy` | `Ground`, `Obstacle`, `Player`, `Enemy`, `PlayerProjectile` |
| `PlayerProjectile` | `Obstacle`, `Enemy` |
| `EnemyProjectile` | `Obstacle`, `Player` |
| `Pickup`, `Interactable`, `RoomTrigger` | `Player` |

`Enemy` × `Enemy` e **provizoriu**: se decide în GDD cap. 5. Dacă unii inamici trebuie să treacă prin alții (de exemplu zburători), primesc un layer separat.

Layers vechi (`Default` etc.) se ciocnesc doar cu `Ground`, `Obstacle`, `Player`, `Enemy`, ca obiectele vechi să rămână solide. Testul EditMode `CollisionMatrixTests` verifică matricea; dacă o schimbi intenționat, actualizează tabelul și testul.

---

## 4. Contracte de bază (`Game.Core`)

```csharp
public enum Team { Player, Enemy }

public readonly struct DamageInfo
{
    public readonly int Amount;
    public readonly Vector3 Direction;      // pentru knockback, normalizat pe XZ
    public readonly float KnockbackForce;
    public readonly GameObject Source;
}

public interface IDamageable
{
    Team Team { get; }
    bool TryTakeDamage(in DamageInfo damage); // false dacă e invulnerabil (i-frames) sau mort
}
```

- **`Health`** (MonoBehaviour, implementează `IDamageable`): HP întreg, i-frames opționale, evenimente `Damaged(DamageInfo)`, `Healed(int)`, `Died`. Folosit atât de jucător, cât și de inamici. Logica stă în `HealthState` (C# simplu, testat). Un `IDamageModifier` pe același obiect poate schimba damage-ul (armură) sau îl poate bloca (`Blocked`); `DamageInfo.Kind` spune ce fel de atac e. Valorile vin din `HealthConfig`, din care derivă `PlayerConfig` și `EnemyConfig`, ca fiecare personaj să aibă un singur asset de config.
- **`KnockbackState`**: împingere care scade liniar în timp. Cine se mișcă (jucător, inamici) o folosește în locul mișcării proprii cât e activă.
- **`DisableOnDeath`**: la `Died` oprește componentele din listă și, opțional, tot obiectul.
- **`PlanarMath`**: direcții pe XZ și intersecția unei raze cu podeaua. **`PhysicsLayers.CollisionMaskFor(layer)`**: masca de layers din collision matrix, ca query-urile (proiectile) să urmeze matricea fără măști duplicate în config.
- **`IAimProvider`**: `Vector3 AimDirection` (normalizat, pe XZ) și `Vector3 AimPoint` (punctul de pe podea). Jucătorul îl implementează cu mouse-ul; inamicii care trag pot avea propria implementare. Atacurile depind doar de această interfață, deci modul de țintire se poate schimba fără a atinge armele.
- **`IInteractable`**: `string Prompt` (doar acțiunea, ex. „Climb”; tasta o adaugă `InteractionPrompt`), `bool CanInteract(PlayerContext)`, `void Interact(PlayerContext)`.
- **Pooling:** proiectilele și efectele frecvente folosesc `PrefabPool<T>` (peste `UnityEngine.Pool.ObjectPool<T>`). Cine creează pool-ul le dă instanțelor un callback de `Release`; instanțele nu știu de pool.
- **`GameTime`**: singurul loc care oprește timpul (`Freeze(holder)` / `Release(holder)`). Hit stop, pauza și ecranul de final îl țin fiecare separat; timpul pornește doar când nu-l mai ține nimeni. Meniurile blochează și inputul (`BlocksInput`), hit stop-ul nu. Nimeni nu scrie direct `Time.timeScale`.
- **`PlayerContext`**: ce poate accesa un `IInteractable` la jucător: `Health`, `PlayerInventory`, `PlayerItems`, `PlayerUpgrades`.

---

## 5. Sistemele

Secțiunea descrie și sisteme care vin **după MVP** sau care sunt **încă nedecise** (marcate așa), ca să fie clar unde vor sta; nu se implementează înainte de task-ul lor din [FEATURE_PLAN.md](FEATURE_PLAN.md).

### Player
- `PlayerInputReader`: singurul loc care citește Input System. Expune valori (`Move`, `AimScreenPosition`) și evenimente (`MeleePressed`, `BombPressed/Released`, `PotionPressed`, `InteractPressed`; provizoriu `RestartPressed` pentru ecranul de moarte din M2-02, scos în M4-07). Rămâne activ după moarte. Restul componentelor nu știu de Input System. Excepția e `InputBindings`: numele tastelor, schimbarea lor și salvarea; `PlayerInputReader` încarcă tastele salvate la pornire.
- `PlayerMovement`: mișcare pe Rigidbody (velocity, interpolare), viteza din `PlayerConfig`.
- `PlayerAim` (`IAimProvider`): raycast de la mouse pe planul podelei. Primește camera prin Inspector sau `SetCamera` (de la cine creează jucătorul).
- `PlayerInventory`: potions (max 3, gol la start), cu limite și eveniment `Changed`; logica în `InventoryState` (testat). `PlayerPotionUse` bea la Q: refuză cu HP plin sau fără potions și anunță `UseFailed` (feedback: `DeniedShake` pe `Visual`). Tot aici sunt coins.
- `PlayerInteractor`: găsește cel mai apropiat `IInteractable` (layer `Interactable`, în raza din `PlayerConfig`) și apelează `Interact` la F; `InteractionPrompt` (UI) afișează `Prompt` la `PromptPosition`.
- `PlayerStats` (`IStatProvider`): valorile curente = config de bază + modificatorii luați în run (`StatSheet`, C# pur, testat). Procentele aceluiași stat se adună (+20% și +10% = +30%). Atacurile primesc un `IStatProvider` opțional; inamicii nu au, deci folosesc direct config-ul.
- `PlayerItems`: items luate în run; aplică modificatorii. `PlayerUpgrades`: cumpărăturile de la Forge (plată, preț care crește, refuz). Toate țin cât obiectul jucătorului, deci un restart începe de la zero.

### Combat
- `RangedAttack`: trage cât timp `TriggerHeld` e true, după rata de tragere curentă; ia proiectile din pool. Nu știe de input: la jucător, `PlayerAttackInput` leagă input-ul de atacuri; un inamic care trage va seta singur `TriggerHeld`.
- `Projectile`: se mișcă singur, verifică coliziunea cu `SphereCast` în direcția mișcării (sigur la viteze mari), lovește primul `IDamageable` sau dispare la obstacol / la bătaia maximă. Ce poate lovi vine din collision matrix pentru layer-ul lui (`PlayerProjectile` / `EnemyProjectile`). Poate străpunge inamici (`Pierce`) și ricoșa din obstacole (`Ricochets`). Valorile (damage, viteză, bătaie) vin ca `ProjectileStats`, construite de atac.
- `MeleeAttack`: arc în fața aim-ului (`OverlapSphere` + `PlanarMath.IsWithinArc`), damage + knockback la toți `IDamageable` din echipa opusă, cooldown propriu. Evenimente: `Swung(direction)` pentru grafică (`MeleeSwingVisual`) și `Hit(count)` pentru hit stop și screen shake.
- `BombThrower` (în `Player/`) + `Bomb`: cerc de aterizare cât e ținută tasta, limitat la room-ul curent; zbor în arc calculat (lerp pe XZ + parabolă pe Y), umbră pe podea, explozie cu `OverlapSphere` care lovește `IDamageable` și distruge `DestructibleObstacle`.
- `DestructibleObstacle` (caracterul `X`) nu e `IDamageable`: proiectilele și melee-ul îl tratează ca pe un perete. Un charge îl sparge înainte de contact, prin `ChargePath`.

### Enemies
- Fiecare inamic: `Health` + `ContactDamage` + **un** component de comportament (`ChaserBehaviour`, `ShooterBehaviour`, `ChargerBehaviour`, `TurretBehaviour`, `SpinnerBehaviour`) + `EnemyConfig`.
- Tipurile cu valori proprii își extind config-ul: `ShooterConfig` și `ChargerConfig` derivă din `EnemyConfig`.
- `TurretBehaviour` (stă pe loc, avertizează, trage o rafală) și `SpinnerBehaviour` (merge încet, trage cercuri: `ProjectileRing`) anunță avertizarea prin `IAttackTelegraph`, interfața generală pe care o ascultă `TelegraphBlink`; `IChargeTelegraph` o extinde.
- `ShooterBehaviour` e și `IAimProvider` pentru propriul `RangedAttack` (proiectile pe layer-ul `EnemyProjectile`). `ChargerBehaviour` anunță `TelegraphStarted(direction)` / `TelegraphEnded`; pe `Visual`, `TelegraphBlink` clipește și `ChargeDirectionIndicator` arată o săgeată pe podea.
- Comportamentele sunt mașini de stări mici, scrise direct în cod (enum + switch). Fără NavMesh în MVP: rooms sunt mici, mișcarea directă spre jucător + ocolire simplă e suficientă. `ObstacleSteering` face ocolirea: drept spre țintă dacă drumul e liber, altfel cel mai scurt drum pe tiles de 1 m, căutat pe colliderele reale (o ladă spartă deschide drumul). O folosesc Chaser, Shooter (când se apropie), Spinner, Slime și Bomber.
- **Inamici zburători** (Bat, Wisp): rămân pe layer-ul `Enemy`, dar `Rigidbody.excludeLayers` conține `Obstacle`, deci trec peste obstacole. Room-ul le dă limitele prin `IRoomBound`, iar `FlightArea` îi ține între pereți.
- **Inamici care lasă alți inamici** (Slime): `IEnemySpawner.Spawned`; room-ul rămâne închis până mor și cei noi.
- **Rider** iese și intră prin pereți (`excludeLayers`), deci lovește jucătorul cu testul lui propriu, nu prin coliziune. Inamicii chemați de el stau în `BossMinions` și mor odată cu el. **Forgemaster** folosește `EruptionField` (pete care avertizează, apoi ard) și `ThrownHammer` (copil al boss-ului, dar cu poziția lui în lume); ambele lovesc prin `PlayerHit`, fără collider.
- `IShielded` spune HUD-ului că ceva nu poate fi rănit acum (`TowerArmor` → `BossHealthBar`).
- Inamicul nu își caută singur ținta: `Room` îi dă referința la jucător când îl activează.

### Rooms și Dungeon
- `RoomGrid`: dimensiunile fixe ale grid-ului: o celulă are 20 × 12 m cu pereți (podea 18 × 10), pereți de 1 m, uși de 2 m la mijlocul fiecărei laturi de celulă.
- `Room`: bounds (pentru cameră), lista de uși, inamicii (copii inactivi până intră jucătorul), starea (`Unvisited → Active → Cleared`), evenimentele `PlayerEntered`, `Cleared`. Collider-ul trigger al room-ului (layer `RoomTrigger`) detectează jucătorul. Când jucătorul intră într-un room necurățat: închide ușile, activează inamicii și le dă ținta prin `IEnemyBehaviour.SetTarget`; când moare ultimul: deschide ușile, dă drop-ul (`RoomConfig`).
- `Door`: o ușă pe fiecare latură de celulă. `Sealed` (fără vecin, arată ca perete), `Open` sau `Closed`; cine construiește etajul apelează `Connect(DoorLead)`. Grafica e pe `Visual` (`DoorVisual`); ușile spre boss room, choice room și Forge au un cadru roșu, auriu sau portocaliu, pe ambele părți.
- **Layout-uri de rooms ca text** (`Data/RoomLayouts/Room_*.txt`, format în README-ul de acolo): `RoomLayout` le citește, `RoomLayoutValidator` verifică regulile (uși libere, tot room-ul accesibil, inamici departe de uși), iar unealta de editor `RoomPrefabBuilder` (**Game → Rooms → Rebuild Room Prefabs**) generează prefab-urile din `Prefabs/Rooms/`. Prefab-urile nu se editează de mână. Caracterul `X` e rezervat pentru obstacole distructibile.
- `FloorLayoutGenerator` (C# pur, seed explicit, `System.Random`): produce un `FloorLayout` = grid de celule; fiecare room ocupă 1×1, 2×1, 1×2 sau 2×2 celule și are un tip, plus conexiunile dintre rooms vecine. Tipuri: Start, Combat, Boss, Choice, Forge. Are teste EditMode (toate rooms accesibile, exact un start room, fără suprapuneri, determinism pe același seed).
- Generatorul crește etajul din start room: alege un room deja pus și una din ușile lui, apoi pune în spate un room de mărime aleasă după ponderile din `FloorGenerationConfig`. Un room nou poate atinge cel mult 2 rooms existente, ca etajul să se ramifice în loc să se adune grămadă. Toate perechile de rooms vecine primesc ușă între ele, deci pot apărea bucle.
- `FloorBuilder`: transformă `FloorLayout` în scenă, alegând template-uri de mărimea potrivită din `RoomCatalog` (completat automat de rebuild-ul de rooms; layout-urile `Room_Start*` sunt start rooms). Conectează ușile, înregistrează rooms la cameră, pune jucătorul în start room și anunță `FloorBuilt`. Mărimile fără template sunt sărite. `Assemble(layout, templates)` pune în scenă un etaj dat din afară (folosit de tutorial, cu `Build On Start` oprit).
- Un layout poate avea linia `floors: 2+` / `1-2` / `3`: `Room.AppearsOn(floor)` spune pe ce etaje poate apărea, iar `FloorBuilder` alege doar din acelea. Rooms care încep mai târziu sunt alese mai des (`Later Room Weight`).
- În layout-uri, `p` / `b` / `o` pun un potion, o bombă sau coins pe jos. Layout-urile `Room_Tutorial*` se construiesc, dar nu intră în `RoomCatalog`.

### Camera
- `RoomCameraRig`: camera orthographic la unghiul din config. Când jucătorul intră într-un room, calculează mărimea orthographic și poziția din bounds-ul room-ului și face tranziția.
- Calculul încadrării e o funcție pură (`CameraFraming.Compute(playArea, roomArea, pitch, aspect, distance)`), cu teste. Regula: podeaua pe care se poate merge (`playArea`) se vede mereu toată; în rest room-ul cu tot cu pereți (`roomArea`) umple ecranul, deci se taie doar marginea exterioară a pereților. Fundalul apare doar când forma ecranului nu permite ambele (de exemplu 4:3).
- Rig-ul recalculează în fiecare frame, deci unghiul din `CameraConfig` și redimensionarea ferestrei se aplică pe loc. Până la M3-01, room-ul inițial se dă prin două collidere în scenă (`PlayArea` și `Floor`).
- În rooms mai mari decât ecranul (2×1, 1×2, 2×2), camera păstrează scara unui room 1×1 și urmărește jucătorul în limitele room-ului (`CameraFraming.ComputeFollow`).
- `RoomCameraRig` ascultă `Room.PlayerEntered` (rooms din scenă prin Inspector, cele generate prin `Register`) și face o tranziție lină (`CameraConfig.RoomTransitionDuration`).

### Items, economie, run
- `ItemDefinition` (`Data/Items/`): nume, descriere, listă de `StatModifier`. Și efectele speciale (evantai, străpungere, ricoșeu) sunt stats, deci un item nou e de obicei doar un asset nou, adăugat în `ItemCatalog`.
- `ChoiceRoom`: la prima intrare alege 3 items diferite pe care jucătorul nu le are (`ItemCatalog.PickOffer`) și le pune pe `ItemPedestal`; după alegere, celelalte dispar.
- `ForgeStation` vinde un `ForgeUpgrade` (`Data/ForgeUpgrades/`); prețul = preț de bază + pas × de câte ori a fost cumpărat. Layout-urile `Room_Choice*` (`I` = pedestal) și `Room_Forge*` (`U` = upgrade, în ordinea numelor de fișier) se construiesc ca orice room.
- Choice room și Forge sunt adăugate de generator după boss room, ca fundături 1×1 lângă un combat room.
- Drop-uri la curățarea unui room: `RoomConfig`, cu șansă separată pentru fiecare tip; rooms mai mari dau mai mult.
- `StandVisual` (pe `Visual` la pedestal și la Forge) arată modelul din `ItemDefinition.Model` / `ForgeUpgrade.Model` și prețul (pedestalele nu au etichetă: fără preț înseamnă gratis). Modelele sunt în `Prefabs/ItemModels/`: doar grafică, cam 0.7 m, înclinate spre cameră.
- `Pickup`: se ia automat la atingere dacă inventarul are loc; altfel rămâne pe jos.
- `RunManager`: etajul curent, trecerea la etajul următor, final de run (`RunEnded`: victorie / moarte). Un etaj e terminat când boss-ul e învins sau toate combat rooms sunt curățate (`FloorProgress`, testat); atunci apare `Stairs` (un `IInteractable`) la `DropPoint`-ul ultimului room vizitat. Urcarea reconstruiește etajul prin `FloorBuilder.Build`, cu același jucător (HP, potions etc. se păstrează).
- Generatorul adaugă boss room-ul (1×1) ca fundătură lângă room-ul cel mai îndepărtat de start. Layout-urile `Room_Boss*` sunt boss rooms; caracterul `W` e Warden-ul, `T` e Tower. Ce boss rooms poate avea fiecare etaj se alege în `FloorGenerationConfig` (`Bosses Per Floor`; intrare goală = oricare).
- `WardenBehaviour` (boss): mașină de stări charge → recover → cerc de proiectile (prin `RangedAttack.FireOnce`), faza a doua la jumătate din HP. Implementează `IChargeTelegraph`, ca și Charger-ul, deci refolosește `TelegraphBlink` și `ChargeDirectionIndicator`.
- `TowerBehaviour` (boss) alternează patterns; `TowerArmor` (`IDamageModifier`) ține ciclul închis / clipește / deschis, independent de atacuri. `LaserAttack` trage linii avertizate, oprite de obstacole. Un boss nou implementează `IBoss` (numele pentru bara de viață).
- **Damage-ul și HP-ul inamicilor sunt în zecimi** (M4-09): un proiectil face 10, un Chaser are 30 HP. Damage-ul primit de jucător rămâne discret (1, 2). Un singur obiect în scena `Game`; alte sisteme primesc de la el ce le trebuie, nu îl caută.

---

## 6. Feedback și UI

- Feedback-ul (hit flash, hit stop, screen shake, sunete) **ascultă evenimente** (`Health.Damaged`, lovitura melee, `Bomb.Exploded` dacă bombele intră). Gameplay-ul nu apelează direct efecte.
- `HitFlash` stă pe `Visual` și face flash alb când `Health` de pe root anunță damage. Așa, echipa de artă poate schimba grafica fără să atingă logica. Efectele care schimbă renderere (`HitFlash`, `InvulnerabilityBlink`, `TelegraphBlink`) primesc lista de renderere în Inspector (gol = toate din `Visual`), prin `RendererFlash`.
- `FaceDirection` stă pe un copil `Model` din `Visual` și îl întoarce spre `IAimProvider`-ul personajului. Indicatoarele de pe podea (săgeți, cercuri, lasere) rămân în afara lui `Model`, fiindcă au direcția lor. `FloatingMotion` mișcă ușor pickups și items.
- `HitStop` (unul pe scenă) oprește timpul câteva frames; `ScreenShake` stă pe cameră și rulează după rig. `ImpactFeedback` le declanșează la `MeleeAttack.Hit`. Efectele vizuale folosesc timp real (`unscaledTime`), ca să meargă și în hit stop.
- **Sunet:** asset-ul `SoundBank` (`Data/`) ține clipurile și volumele și e canalul prin care se cer sunete: componentele de pe prefabs (`PlayerSounds`, `EnemySounds`, `PickupSound`) ascultă evenimente și apelează `Play(SoundId)`, iar `SoundPlayer` din scenă le redă pe grupul SFX al mixerului. Orice inamic nou are nevoie de `EnemySounds` pe root. `SoundId` se salvează ca număr: valori noi doar la final.
- `GameMusic` trece de la muzica de dungeon la cea de boss cât ține lupta cu boss-ul. Volumele salvate se aplică prin `AudioVolumes` și în meniu, și în joc. Fișierele din `Audio/Game/` sunt placeholders: se înlocuiesc păstrând numele.
- **Salvare** (`Game.Saving`): `RunSaver` din scena `Game` adună starea într-un `RunSave` (JSON) la cel mult o scriere pe frame și o pune la loc la continuare; `SaveSlots` ține fișierele din `persistentDataPath/Saves`, iar `SaveSession` duce slotul ales din meniu în scenă. Fără slot (scena pornită direct în Editor) nu se salvează nimic. Etajul se reface din seed; dacă lista de rooms nu mai iese la fel (jocul s-a schimbat), etajul reîncepe cu ce avea jucătorul. Items și upgrades se țin după **numele asset-ului**: redenumirea unui asset îl scoate din salvările vechi. La un câmp nou incompatibil, crește `RunSave.CurrentVersion`.
- **Playtest** (`Game.Playtest`): `PlaytestMenu` folosește IMGUI, citește F1 direct din Input System (nu e un control al jocului) și există doar în Editor și development builds.
- `ISummoner` = un boss cheamă ajutoare care nu țin room-ul blocat (mor odată cu el); `IEnemySpawner` = un inamic lasă alții în urmă, iar room-ul îi așteaptă.
- **Efecte vizuale:** `EffectBank` + `EffectPlayer` merg la fel ca sunetul, cu câte un ParticleSystem comun pentru fiecare efect. Orice inamic nou are nevoie de `EnemyEffects` pe root, iar orice proiectil nou de `ProjectileEffects`. `EffectId` primește valori noi doar la final. `HurtVignette` rămâne primul copil din canvasul HUD.
- În pauză, `PauseVolumeSliders` schimbă aceleași volume salvate ca meniul principal, iar `OwnedItemsView` arată items și upgrades din run. `RunStats` numără timpul și inamicii învinși pentru `EndScreen`.
- `PauseMenu` (Esc) și `EndScreen` („Victory” / „You died”, etajul atins) sunt uGUI, în canvasul `Menus` al scenei `Game`; au nevoie de un `EventSystem` cu `InputSystemUIInputModule`. Încărcarea scenelor trece prin `SceneLoader`, care eliberează `GameTime`. `BossHealthBar` stă în HUD. Tot textul din joc e în engleză.
- Setările din main menu (`SettingsController` audio, `GraphicsSettingsController`, `ControlsSettingsController`) se salvează în `PlayerPrefs` la Apply; Back renunță la schimbări. În Editor, rezoluția și vsync doar se țin minte; efectul se vede în build.
- UI-ul se abonează la evenimente (`PlayerInventory.Changed`, `Health.Damaged`) și nu modifică starea jocului. UI-ul de joc e uGUI (Canvas cu `CanvasScaler` la 1920 × 1080).
- `HudView`: HP ca bară segmentată, potions, bombe, coins; un contor clipește roșu când o cumpărătură e refuzată din cauza lui.
- `RoomTitle` arată la intrare numele unui room special; explicația apare doar prima dată.
- Tutorial: `TutorialDirector` pune rooms din `TutorialConfig` în rând, urmărește ce face jucătorul și ține închisă ușa următoare până e gata lecția (`TutorialProgress`, testat). `TutorialHintView` înlocuiește `{Fire}` etc. cu tastele curente. Scena `Tutorial` e o copie a scenei `Game`: ce schimbi în HUD-ul din `Game` trebuie schimbat și acolo.
- `MinimapView` (în HUD, sus-dreapta) desenează etajul din `FloorBuilt` și se actualizează la `Room.PlayerEntered`; ce se vede decide `MinimapState` (vizitate, curent, vecini descoperiți).

---

## 7. Configurare și date

- Un ScriptableObject per tip de lucru: `PlayerConfig`, `RangedAttackConfig`, `MeleeAttackConfig`, `BombConfig`, `EnemyConfig`, `CameraConfig`, `FloorGenerationConfig`, `ItemDefinition`.
- Valorile de pornire sunt cele din GDD (cap. 3 și 4). Se reglează în Inspector în timpul playtest-ului, fără a modifica codul.

---

## 8. Teste

- Un test se scrie doar dacă verifică un comportament real care se poate strica: o regulă din GDD, logică pură netrivială sau un bug întâlnit. Fără teste pentru getters triviali, comportamentul engine-ului sau lucruri deja acoperite de alt test.

- **EditMode** pentru logica pură: generarea etajului, încadrarea camerei, stats cu modificatori, inventarul.
- **PlayMode** doar pentru câteva scenarii critice (proiectilul face damage, ușile se deschid după ce mor inamicii), când se stabilizează sistemele.
- Fiecare feature are o scenă sandbox în care se poate testa manual, conform criteriilor de acceptare din [FEATURE_PLAN.md](FEATURE_PLAN.md).
