# Z.O.N.A: Origin EventTap — tuning state (0.1.0-beta)

## Status

- **Built and installed offline, not yet playtested.** No in-game capture exists yet, so every
  intensity/decay/cooldown number in `mapping.json` is a first-pass design value (own design, clean-room).
- First playtest run: start the LibreHaptics Player (LH Native, UDP 19800) and the game, play 2-3 min,
  then read `<game>/BepInEx/eventforge/*events.jsonl` / `BepInEx/LogOutput.log` to see which hooks fired.

## Target

- **Z.O.N.A: Origin** Steam appid 2539520, `ZONAORIGIN.exe`, folder `ZONAORIGIN`, Unity IL2CPP,
  BepInEx 6.0.0-be.788, `ZonaOriginEventTap.dll`.
- Plugin guid `dev.chris.eventforge.zonaorigin`, active game `pc-ZonaOrigin`, variant `LhNative`.
- 7 hooks / 7 rules / 7 effect tags.

## Hooks (from `src/generation.json`)

| event id | category | score |
|---|---|---|
| `Health.ApplyDamage` | damage | 0.95 |
| `Health.Heal` | item | 0.82 |
| `DamageAIByExplosion.Explode` | impact | 0.8 |
| `EmeraldAI.Example.EmeraldAIPlayerHealth.PlayerDeath` | death | 0.8 |
| `TacticalAI.AnimationScript.PlayReloadAnimation` | combat | 0.78 |
| `TacticalAI.GunScript.FireOneGrenade` | combat | 0.76 |
| `Biostart.Character.FirstPersonController.Shoot` | combat | 0.64 |

## Rebuild / re-tune

- Mapping only (no rebuild): edit `mapping.json` and copy it to
  `<game>/BepInEx/config/EventForge/ZonaOriginEventTap/mapping.json` (hot reload).
- Ship a changed default mapping: embed it (`eventforge gen ... --default-mapping mapping.json` or update
  `src/DefaultMapping.g.cs` + `src/mapping.default.json`), then
  `EVENTFORGE_GAME_DIR=<game dir> ./scripts/build_release.sh <version>`.
- A hook that never fires while the game clearly does the action is a wrong hook, not a tuning problem:
  pick another candidate from `dev/events.json` and regenerate.

## Open items

- First playtest capture: hook fire counts per rule, parameter ranges (`eventforge analyze`), then tune.
- Intensity ladder confirmed by vest feel; add `mutex`/`cooldown_ms` if sibling hooks double-fire.
