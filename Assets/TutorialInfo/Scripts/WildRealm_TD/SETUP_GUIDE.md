# WildRealm TD – Unity Setup Guide
## Level 1 (Farm) + Schuss-Mechanik

---

## 📁 Ordnerstruktur
```
Assets/
  Scripts/
    Core/
      WaveManager.cs        ← Waves & Spawning
      CurrencyManager.cs    ← Gold-System
      TowerPlacement.cs     ← Turm platzieren per Maus
    Towers/
      Tower.cs              ← Basis-Turm (Schuss-Mechanik)
      Projectile.cs         ← Homing Projektil
    Enemies/
      Enemy.cs              ← Basis-Gegner
      FarmerEnemy.cs        ← Leichter Gegner (Pestizid-Stun)
      SquirrelEnemy.cs      ← Schwerer Gegner (Nuss-Wurf)
      NutProjectile.cs      ← Nuss-Projektil des Eichhörnchens
    UI/
      HealthBar.cs          ← HP-Balken über Gegnern
      HUDController.cs      ← Gold / Leben / Wave-Anzeige
```

---

## 🚀 Schritt-für-Schritt Setup in Unity 6

### 1. Neues 2D Projekt anlegen
- Unity Hub → New Project → **2D (Built-in)**
- Name: `WildRealm_TD`

### 2. Scripts importieren
- Alle `.cs` Dateien in `Assets/Scripts/` kopieren (Ordnerstruktur beachten)

### 3. Layer einrichten
`Edit → Project Settings → Tags and Layers`:
- Layer 6: `Enemy`
- Layer 7: `Tower`
- Layer 8: `PlacementTile`
- Layer 9: `Path`

### 4. Enemy Prefab erstellen
1. Neues Sprite-Objekt in Szene → `farmer_sprite` (dein Pixel-Art Sprite)
2. Komponenten hinzufügen:
   - `FarmerEnemy` Script
   - `Collider2D` (BoxCollider2D oder CircleCollider2D)
   - `Rigidbody2D` (Body Type: **Kinematic**)
3. Child-Object: `HealthBar` Sprite (weißer Balken)
   - Darunter noch ein Child: `HealthBar_Fill` (grüner Balken)
   - `HealthBar.cs` dem HealthBar-Object hinzufügen, Fill-Transform zuweisen
4. **Layer auf `Enemy` setzen!**
5. Als Prefab speichern: `Assets/Prefabs/Enemies/`

### 5. Tower Prefab erstellen
1. Neues Sprite-Objekt → dein Turm-Sprite
2. Komponenten:
   - `Tower` Script
   - `Collider2D`
3. Child-Object: `FirePoint` (leeres GameObject, positioniert an der Turm-Spitze)
4. Tower Inspector:
   - `Projectile Prefab` → dein Projektil-Prefab (siehe unten)
   - `Fire Point` → das FirePoint Child-Objekt
   - `Range`, `Damage`, `Fire Rate` nach Wunsch
5. **Layer auf `Tower` setzen!**

### 6. Projektil Prefab erstellen
1. Kleines Sprite-Objekt (z.B. kleiner Kreis/Pfeil)
2. Komponente: `Projectile` Script
3. Als Prefab speichern: `Assets/Prefabs/Projectiles/`

### 7. Waypoints für Pfad einrichten
1. Leeres GameObject: `Waypoints`
2. Darunter: `WP_0`, `WP_1`, `WP_2`, ... (Wegpunkte entlang des Pfades platzieren)
   - Mit Gizmos sichtbar machen (Farbe im Inspector)

### 8. WaveManager Setup
1. Leeres GameObject: `WaveManager`
2. `WaveManager.cs` hinzufügen
3. Inspector ausfüllen:
   - `Spawn Point` → leeres GO am Anfang des Pfades
   - `Waypoints` → alle WP_0, WP_1... Objekte
   - `Waves` Liste:
     - Wave 1: 3× Farmer, Interval 2s
     - Wave 2: 5× Farmer, Interval 1.5s
     - Wave 3: 4× Farmer + 2× Squirrel, Interval 1.5s

### 9. CurrencyManager
1. Leeres GameObject: `CurrencyManager`
2. `CurrencyManager.cs` hinzufügen
3. Starting Gold: `150`

### 10. TowerPlacement
1. Leeres GameObject: `TowerPlacement`
2. `TowerPlacement.cs` hinzufügen
3. Placement Mask: `PlacementTile`
4. Blocked Mask: `Path` + `Tower`

### 11. Tilemap – Platzierungsfelder
1. 2D Object → Tilemap → `PlacementTiles` (Layer: PlacementTile)
2. Tiles malen wo Türme platziert werden dürfen
3. Tilemap Collider 2D hinzufügen (IsTrigger: false)

### 12. HUD
1. Canvas erstellen (Screen Space - Overlay)
2. TextMeshPro-Objekte für: Gold, Leben, Wave-Anzeige
3. Button: „Nächste Wave"
   - OnClick → `HUDController.OnNextWavePressed()`
4. HUDController.cs auf Canvas oder leerem GO
5. Referenzen im Inspector zuweisen

---

## 🎮 Wie das Spiel abläuft (Level 1 – Farm)

```
Start → Spieler platziert Türme auf PlacementTiles
      → Drückt "Nächste Wave"
      → Gegner spawnen am SpawnPoint, laufen Waypoints entlang
      → Türme erkennen Gegner (OverlapCircle), zielen, schießen
      → Projektile fliegen Homing zum Ziel
      → Gegner stirbt → Gold +10
      → Gegner erreicht Ziel → Leben -1
      → Alle Gegner einer Wave tot → nächste Wave freischalten
      → Nach 3 Waves → Level Complete!
```

---

## 💡 Tipps
- Gizmos einschalten (Scene View) um Tower-Range und Enemy-Pfad zu sehen
- Zum Testen: CurrencyManager.startingGold hoch setzen (z.B. 9999)
- Pixel-Art Sprites: Import Settings → Filter Mode: **Point (no filter)**, Compression: **None**
