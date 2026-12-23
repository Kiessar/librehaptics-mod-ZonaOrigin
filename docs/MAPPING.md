# Z.O.N.A: Origin EventTap — mapping (0.1.0-beta)

`mapping.json` (LHFX v1.1, 7 rules -> 7 effect tags) for **Z.O.N.A: Origin** (`pc-ZonaOrigin`, Steam appid 2539520).

First-pass original design: each rule fires one LHFX effect on one hook (`on`, plus optional `when` condition and `cooldown_ms`/`mutex`). Edit in the LH Mapper / LH Editor; verify offline with `python -m lhmodengine validate mapping.json` and `python -m lhmodengine dispatch mapping.json <Event> k=v --dry-run`.

## Rules

| # | event (`on`) | when | effect tag | effect name | bus | intensity | zone/fill | decay ms | cooldown ms | mutex |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | `Health.ApplyDamage` | — | `ZonaOriginDamage` | Player damage | CRITICAL_IMPACT | `0.80` | Torso/`front` | 220 | 100 | — |
| 2 | `EmeraldAI.Example.EmeraldAIPlayerHealth.PlayerDeath` | — | `ZonaOriginDeath` | Player death | PLAYER_VITALS | `0.60` | Torso/`both` | 700 | 1000 | — |
| 3 | `Health.Heal` | — | `ZonaOriginHeal` | Heal | PLAYER_VITALS | `0.30` | Torso/`both` | 250 | 300 | — |
| 4 | `Biostart.Character.FirstPersonController.Shoot` | — | `ZonaOriginGunfire` | Gun fire | WEAPON_RECOIL | `0.35` | Torso/`front` | 170 | 70 | — |
| 5 | `TacticalAI.AnimationScript.PlayReloadAnimation` | — | `ZonaOriginReload` | Weapon reload | WEAPON_RECOIL | `0.40` | Torso/`front` | 200 | 250 | — |
| 6 | `DamageAIByExplosion.Explode` | — | `ZonaOriginExplosion` | Explosion | ENVIRONMENT | `0.70` | Torso/`both` | 450 | 300 | — |
| 7 | `TacticalAI.GunScript.FireOneGrenade` | — | `ZonaOriginGrenade` | Grenade thrown | WEAPON_RECOIL | `0.30` | Torso/`front` | 150 | 300 | — |

## Effect tags (LHFX `metadata.id`, `.lhfxpack` override keys)

| effect tag | hooks | bus | tags |
|---|---|---|---|
| `ZonaOriginDamage` | `Health.ApplyDamage` | CRITICAL_IMPACT | damage |
| `ZonaOriginDeath` | `EmeraldAI.Example.EmeraldAIPlayerHealth.PlayerDeath` | PLAYER_VITALS | death |
| `ZonaOriginHeal` | `Health.Heal` | PLAYER_VITALS | heal |
| `ZonaOriginGunfire` | `Biostart.Character.FirstPersonController.Shoot` | WEAPON_RECOIL | combat, gunfire |
| `ZonaOriginReload` | `TacticalAI.AnimationScript.PlayReloadAnimation` | WEAPON_RECOIL | combat, reload |
| `ZonaOriginExplosion` | `DamageAIByExplosion.Explode` | ENVIRONMENT | impact, explosion |
| `ZonaOriginGrenade` | `TacticalAI.GunScript.FireOneGrenade` | WEAPON_RECOIL | combat |
