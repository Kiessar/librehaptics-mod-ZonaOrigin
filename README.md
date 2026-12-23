# Z.O.N.A: Origin EventTap (clean-room LibreHaptics haptics)

Clean-room **0.1.0-beta** haptics mod for **Z.O.N.A: Origin** (Steam appid 2539520, Unity IL2CPP).
Generated with EventForge from the game's own decompiled code (`dump.cs` -> extracted events -> hook
selection -> generated BepInEx plugin); 7 hooks, 7 LHFX rules,
7 effect tags, original first-pass mapping (no vendor code or assets).

Speaks the **LibreHaptics LH Native ABI** (64-byte `LH_EventPacket` over UDP 127.0.0.1:19800
+ Windows SHM ring; `SendSetActiveGame("pc-ZonaOrigin")`); the release asset is the `LhNative` variant.
The LibreHaptics Player forwards the packets to the vest/haptics device.

## Install

- **LibreHaptics Player (MODS tab, catalogue):** install the release asset; it drops `ZonaOriginEventTap.dll` into
  `BepInEx/plugins`.
- **Manual:** copy `ZonaOriginEventTap.dll ` from the release zip into `<game>/BepInEx/plugins/`.
- **Requires** BepInEx 6.0.0-be.788 (IL2CPP, with `BepInEx/interop`) installed in the game folder (the zip carries only the plugin DLL).

Config: `BepInEx/config/dev.chris.eventforge.zonaorigin.cfg` (transport host/port/ActiveGame, capture). Runtime mapping override:
`<game>/BepInEx/config/EventForge/ZonaOriginEventTap/mapping.json` (hot reload, no rebuild;
the same JSON is embedded in the DLL as `src/DefaultMapping.g.cs`).

## Effect tags (LHFX `metadata.id`, `.lhfxpack` override keys)

| effect tag | hooks (game events) | bus | intensity | fill/position | decay ms |
|---|---|---|---|---|---|
| `ZonaOriginDamage` | `Health.ApplyDamage` | CRITICAL_IMPACT | `0.80` | `front` | 220 |
| `ZonaOriginDeath` | `EmeraldAI.Example.EmeraldAIPlayerHealth.PlayerDeath` | PLAYER_VITALS | `0.60` | `both` | 700 |
| `ZonaOriginHeal` | `Health.Heal` | PLAYER_VITALS | `0.30` | `both` | 250 |
| `ZonaOriginGunfire` | `Biostart.Character.FirstPersonController.Shoot` | WEAPON_RECOIL | `0.35` | `front` | 170 |
| `ZonaOriginReload` | `TacticalAI.AnimationScript.PlayReloadAnimation` | WEAPON_RECOIL | `0.40` | `front` | 200 |
| `ZonaOriginExplosion` | `DamageAIByExplosion.Explode` | ENVIRONMENT | `0.70` | `both` | 450 |
| `ZonaOriginGrenade` | `TacticalAI.GunScript.FireOneGrenade` | WEAPON_RECOIL | `0.30` | `front` | 150 |

## Mapping

`mapping.json` is the source of truth; table in `docs/MAPPING.md`, tuning state and open items in
`docs/TUNING.md`. Check offline:

    python -m lhmodengine validate mapping.json
    python -m lhmodengine dispatch mapping.json <Event> k=v --dry-run

## Build

    export EVENTFORGE_GAME_DIR="<game install dir>"
    ./scripts/build_release.sh 0.1.0-beta        # builds src/ (LhNative) -> dist/ZonaOriginEventTap-0.1.0-beta.zip

`src/` is the generated plugin project (Plugin.cs, Defs.g.cs, Patches.g.cs, Runtime/); the mapping is
embedded with `python -m eventforge gen ... --default-mapping mapping.json`.

## Status

`0.1.0-beta`: built and installed offline, **playtest pending** (first in-game run = capture + tune).
`dev/` holds the extracted event list (`events.json`) and the extraction report.
