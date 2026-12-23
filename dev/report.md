# EventForge extraction report - zona-origin

source: dump/zona-origin\dump.cs
generated: 2026-12-19T09:45:48 by eventforge 0.1.0

types: 20582   methods: 128381   candidates: 2221   kept: 2212

## Categories

| category | events | best |
|---|---|---|
| impact | 500 | AILookAtPlayer.OnTriggerEnter (0.99) |
| ui | 500 | Lovatto.MiniMap.bl_MiniMapTexture.OnPointerClick (0.78) |
| progression | 243 | QuestStateChanger.CompleteQuest (0.88) |
| combat | 209 | EmeraldAI.EmeraldAIEventsManager.UpdateAIMeleeAttackSpeed (0.90) |
| death | 175 | CaptainScript.OnAIDeath (0.88) |
| item | 158 | Health.Heal (0.82) |
| signal | 155 | AZ.onCreated (0.45) |
| damage | 129 | CreatureDamageTransferer.ApplyDamage (0.99) |
| movement | 122 | FootstepSoundAI.PlayFootstepSound (0.83) |
| status | 21 | RageRunGames.EasyFlyingSystem.DroneController.SlowDown (0.72) |

## Player candidates

- **EmeraldAI.EmeraldAINonAIDamage** (Assembly-CSharp.dll) score 0.7: hp fields ['Health'], damage methods ['SendNonAIDamage', 'DefaultDamage']
- **TacticalAI.HealthScript** (Assembly-CSharp.dll) score 0.7: hp fields ['health'], damage methods ['Damage', 'SingleHitBoxDamage']
- **TacticalAI.ExplosiveBarrelScript** (Assembly-CSharp.dll) score 0.7: hp fields ['health'], damage methods ['Damage', 'SingleHitBoxDamage']
- **CreatureHealth** (Assembly-CSharp.dll) score 0.65: hp fields ['health'], damage methods ['TriggerOffDamageEvent']

## Top 60 events overall

| score | id | category | signature |
|---|---|---|---|
| 0.99 | `AILookAtPlayer.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AILookAtPlayer.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AILookAtPlayer2.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AILookAtPlayer2.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AILookAtPlayer3.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AILookAtPlayer3.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AZ.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AZ.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AZ.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AmplifyColorVolume.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AmplifyColorVolume.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AnomalyZone.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AnomalyZone.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AnomalyZone.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AnomalyZone1.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AnomalyZone1.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AnomalyZone2.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AnomalyZone2.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AnomalyZoneVR.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AnomalyZoneVR.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AnomalyZoneVR.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AtmoXfade.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider c)` |
| 0.99 | `AtmoXfade.OnTriggerExit` | impact | `private void OnTriggerExit(Collider c)` |
| 0.99 | `AudioDampeningTrigger.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AudioDampeningTrigger.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `BackpackTrigger.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `BackpackTrigger.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `Biostart.Blood.BloodProjector.OnCollisionEnter` | impact | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `Biostart.Blood.BloodProjector.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `Biostart.Impact.ImpactEffect.OnCollisionEnter` | impact | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `Biostart.Impact.ImpactEffect.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `BlazeAIDemo.PlayHitSound.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider col)` |
| 0.99 | `BoltSoundOnImpact.OnCollisionEnter` | impact | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `CollisionSoundsAndSparks.OnCollisionEnter` | impact | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `CreatureDamageTransferer.ApplyDamage` | damage | `public void ApplyDamage(float amount, Transform source)` |
| 0.99 | `CreatureEyes.OnDamage` | damage | `public void OnDamage(float amount, CreatureTarget target)` |
| 0.99 | `CreatureEyes.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `CreatureEyes.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DSTrigger.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider all)` |
| 0.99 | `DVTriggerNOT.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider all)` |
| 0.99 | `DVTriggerProsto.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider all)` |
| 0.99 | `DeamoAnomaly.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DeamoAnomaly.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DeamoAnomaly.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `DigitalRuby.ThunderAndLightning.DemoPlayerControllerScript.OnCollisionEnter` | impact | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `DissolveOnCollision.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVREraserController.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVREraserController.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVREraserController.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVRMarkerController.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVRMarkerController.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVRMarkerController.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `Door.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider coll)` |
| 0.99 | `Door.OnTriggerExit` | impact | `private void OnTriggerExit(Collider coll)` |
| 0.99 | `DoorSciFi.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoorSciFi.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DoorSciFi.OnTriggerStay` | impact | `private void OnTriggerStay(Collider other)` |
| 0.99 | `DoorScript.OnTriggerEnter` | impact | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoorScript.OnTriggerExit` | impact | `private void OnTriggerExit(Collider other)` |
| 0.99 | `EmeraldAI.Example.DamageAIByCollision.OnCollisionEnter` | impact | `private void OnCollisionEnter(Collision collision)` |

## combat (209)

| score | id | signature |
|---|---|---|
| 0.90 | `EmeraldAI.EmeraldAIEventsManager.UpdateAIMeleeAttackSpeed` | `public void UpdateAIMeleeAttackSpeed(int MinAttackSpeed, int MaxAttackSpeed)` |
| 0.80 | `EmeraldAI.Utility.EmeraldAICombatManager.GenerateMeleeAttack` | `public static void GenerateMeleeAttack(EmeraldAISystem EmeraldComponent)` |
| 0.80 | `EmeraldAI.Utility.EmeraldAICombatManager.GenerateMeleeRunAttack` | `public static void GenerateMeleeRunAttack(EmeraldAISystem EmeraldComponent)` |
| 0.79 | `TacticalAI.BaseScript.AttackInMelee` | `private IEnumerator AttackInMelee()` |
| 0.78 | `EmeraldAI.EmeraldAIEventsManager.PlayAttackSound` | `public void PlayAttackSound()` |
| 0.78 | `TacticalAI.AnimationScript.PlayGrenadeAnimation` | `public void PlayGrenadeAnimation()` |
| 0.78 | `TacticalAI.AnimationScript.PlayReloadAnimation` | `public void PlayReloadAnimation()` |
| 0.78 | `TacticalAI.SoundScript.PlayReloadAudio` | `public void PlayReloadAudio()` |
| 0.76 | `TacticalAI.GunScript.FireOneGrenade` | `private void FireOneGrenade()` |
| 0.76 | `HurricaneVR.Framework.Weapons.HVRGunSounds.PlayGunFire` | `public virtual void PlayGunFire()` |
| 0.75 | `DigitalRuby.ThunderAndLightning.LightningBeamSpellScript.OnCastSpell` | `protected override void OnCastSpell()` |
| 0.75 | `DigitalRuby.ThunderAndLightning.LightningParticleSpellScript.OnCastSpell` | `protected override void OnCastSpell()` |
| 0.75 | `DigitalRuby.ThunderAndLightning.LightningWhipSpell.OnCastSpell` | `protected override void OnCastSpell()` |
| 0.74 | `AmmoVisualUpdater.OnAmmoChanged` | `public void OnAmmoChanged()` |
| 0.73 | `DigitalRuby.ThunderAndLightning.LightningSpellScript.CastSpell` | `public bool CastSpell()` |
| 0.72 | `BlazeAISpace.AttackStateBehaviour.PlayAttackIdleAudios` | `private void PlayAttackIdleAudios()` |
| 0.72 | `EmeraldAI.EmeraldAISystem.EndAttackEvent` | `private void EndAttackEvent()` |
| 0.71 | `CreatureHealth.ReduceAttackDistanceTemporarily` | `private IEnumerator ReduceAttackDistanceTemporarily(BasicAttackCreatureBehaviour attack, float newValue, float duration)` |
| 0.70 | `HurricaneVR.Framework.Core.Stabbing.HVRStabber.OnStabEnter` | `protected internal virtual void OnStabEnter(HVRStabbable stabbable, Collision collision, ContactPoint contact)` |
| 0.70 | `AtackAnimator.AnimateAttack` | `public void AnimateAttack()` |
| 0.70 | `BlazeAI.Attack` | `public void Attack()` |
| 0.70 | `BlazeAI.StopAttack` | `public void StopAttack()` |
| 0.70 | `BlazeAI.TurnToAttackState` | `public void TurnToAttackState()` |
| 0.70 | `BlazeAIDemo.FlagAttack.StopAttack` | `public void StopAttack()` |
| 0.70 | `BlazeAIDemo.Shoot.ShootTarget` | `public void ShootTarget()` |
| 0.70 | `BlazeAISpace.CoverShooterBehaviour.ResetTimeUntilAttack` | `public void ResetTimeUntilAttack()` |
| 0.70 | `BlazeAISpace.CoverShooterBehaviour.TimeUntilAttack` | `public void TimeUntilAttack()` |
| 0.70 | `EffectAlise.Attack` | `public void Attack()` |
| 0.70 | `EffectAmnesiya.Attack` | `public void Attack()` |
| 0.70 | `EffectAmnesiya2.Attack` | `public void Attack()` |
| 0.70 | `EmeraldAI.EmeraldAIBehaviors.AttackState` | `public void AttackState()` |
| 0.70 | `EmeraldAI.EmeraldAIEventsManager.CancelAttackAnimation` | `public void CancelAttackAnimation()` |
| 0.70 | `EmeraldAI.EmeraldAIEventsManager.UpdateAIRangedAttackSpeed` | `public void UpdateAIRangedAttackSpeed(int MinAttackSpeed, int MaxAttackSpeed)` |
| 0.70 | `EmeraldAI.EmeraldAISystem.EmeraldAttackEvent` | `public void EmeraldAttackEvent()` |
| 0.70 | `TacticalAI.BaseScript.CheckToSeeIfWeShouldDodge` | `public void CheckToSeeIfWeShouldDodge()` |
| 0.70 | `TacticalAI.BaseScript.StopMelee` | `public void StopMelee()` |
| 0.70 | `TacticalAI.BaseScript.ThrowGrenade` | `public void ThrowGrenade(GameObject prefab, Vector3 tPos, Transform spawnPos)` |
| 0.70 | `TacticalAI.BaseScript.WarnOfGrenade` | `public void WarnOfGrenade(Transform t, float d)` |
| 0.70 | `TacticalAI.GrenadeScript.DropGrenade` | `public void DropGrenade()` |
| 0.70 | `TacticalAI.TargetScript.WarnOfGrenade` | `public void WarnOfGrenade(Transform t, float d)` |
| 0.66 | `AmmoVisualUpdater.UpdateAmmoVisuals` | `public void UpdateAmmoVisuals()` |
| 0.66 | `EmeraldAI.EmeraldAIEventsManager.CreateDroppableWeapon` | `public void CreateDroppableWeapon()` |
| 0.66 | `EmeraldAI.EmeraldAIEventsManager.UnequipWeapon` | `public void UnequipWeapon(string WeaponTypeToDisable)` |
| 0.66 | `EmeraldAI.Utility.EmeraldAIInitializer.InitializeWeaponTypeAnimationAndSettings` | `public void InitializeWeaponTypeAnimationAndSettings()` |
| 0.66 | `EmeraldAI.Utility.EmeraldAIProjectile.InitializeProjectile` | `public void InitializeProjectile(EmeraldAISystem SentEmeraldComponent, EmeraldAIAbility SentProjectileData)` |
| 0.66 | `ME_AnimatorEvents.ActivateSword` | `public void ActivateSword()` |
| 0.66 | `WeaponSoundAI.UnequipWeapon` | `public void UnequipWeapon()` |
| 0.65 | `BasicAttackCreatureBehaviour.onAfterAttack` | (UnityEvent field) |
| 0.65 | `BasicAttackCreatureBehaviour.onAttack` | (UnityEvent field) |
| 0.65 | `BasicAttackCreatureBehaviour.onBeforeAttack` | (UnityEvent field) |
| 0.65 | `BlazeAISpace.AttackStateBehaviour.attackEvent` | (UnityEvent field) |
| 0.65 | `BlazeAISpace.CoverShooterBehaviour.attackEvent` | (UnityEvent field) |
| 0.65 | `DigitalRuby.ThunderAndLightning.DemoScript.ReloadCurrentScene` | `public static void ReloadCurrentScene()` |
| 0.65 | `EmeraldAI.EmeraldAISystem.OnAttackEndEvent` | (UnityEvent field) |
| 0.65 | `EmeraldAI.EmeraldAISystem.OnAttackEvent` | (UnityEvent field) |
| 0.65 | `IntroDialogSCR.Attack` | (UnityEvent field) |
| 0.65 | `IntroDialogSCR.StartAttack` | (UnityEvent field) |
| 0.65 | `Reloader.onCantReload` | (UnityEvent field) |
| 0.65 | `Reloader.onReloadLeft` | (UnityEvent field) |
| 0.65 | `Reloader.onReloadRight` | (UnityEvent field) |
| ... | 149 more | |

## damage (129)

| score | id | signature |
|---|---|---|
| 0.99 | `CreatureDamageTransferer.ApplyDamage` | `public void ApplyDamage(float amount, Transform source)` |
| 0.99 | `CreatureEyes.OnDamage` | `public void OnDamage(float amount, CreatureTarget target)` |
| 0.99 | `PlayerDamageTransferer.ApplyDamage` | `public void ApplyDamage(float amount, DamageKind damageKind)` |
| 0.99 | `TacticalAI.BaseScript.DealDamage` | `private void DealDamage(float damage, float range, Vector3 enemyPos)` |
| 0.99 | `TacticalAI.ExplosiveBarrelScript.SingleHitBoxDamage` | `private void SingleHitBoxDamage(float damage)` |
| 0.99 | `TacticalAI.HealthScript.SingleHitBoxDamage` | `public IEnumerator SingleHitBoxDamage(float damage)` |
| 0.99 | `TacticalAI.HitBox.SingleHitBoxDamage` | `public void SingleHitBoxDamage(float damage)` |
| 0.98 | `HurricaneVR.Framework.Components.HVRDamageHandlerBase.TakeDamage` | `public virtual void TakeDamage(float damage)` |
| 0.95 | `Health.ApplyDamage` | `public void ApplyDamage(float damage)` |
| 0.95 | `TacticalAI.HitBox.ApplyDamage(float)` | `public void ApplyDamage(float damage)` |
| 0.95 | `TacticalAI.HitBox.ApplyDamage(float,float,Vector3)` | `public void ApplyDamage(float damage, float force, Vector3 dir)` |
| 0.93 | `HurricaneVR.Framework.Components.HVRDamageHandler.TakeDamage` | `public override void TakeDamage(float damage)` |
| 0.92 | `EmeraldAI.EmeraldAINonAIDamage.SendNonAIDamage` | `public void SendNonAIDamage(int DamageAmount, Transform Target, bool CriticalHit = False)` |
| 0.92 | `EmeraldAI.EmeraldAIPlayerDamage.SendPlayerDamage` | `public void SendPlayerDamage(int DamageAmount, Transform Target, EmeraldAISystem EmeraldComponent, bool CriticalHit = False)` |
| 0.92 | `EmeraldAI.EmeraldAISystem.Damage` | `public void Damage(int DamageAmount, Nullable<EmeraldAISystem.TargetType> TypeOfTarget, Transform AttackerTransform, int RagdollForce = 100, bool CriticalHit = False)` |
| 0.92 | `EmeraldAI.Example.EmeraldAIPlayerHealth.DamagePlayer` | `public void DamagePlayer(int DamageAmount)` |
| 0.92 | `EmeraldAI.LocationBasedDamageArea.DamageArea` | `public void DamageArea(int DamageAmount, Nullable<EmeraldAISystem.TargetType> TypeOfTarget, Transform AttackerTransform, int RagdollForce = 0, bool CriticalHit = False)` |
| 0.92 | `TacticalAI.HealthScript.Damage` | `public void Damage(float damage)` |
| 0.88 | `DamageApplier.ApplyDamage` | `public void ApplyDamage()` |
| 0.88 | `RadiationZone.ApplyDamage` | `public void ApplyDamage()` |
| 0.88 | `TacticalAI.TargetScript.ApplyDamage` | `public void ApplyDamage(float h)` |
| 0.87 | `TacticalAI.HitBox.Damage(float)` | `public void Damage(float damage)` |
| 0.87 | `TacticalAI.HitBox.Damage(float,float,Vector3)` | `public void Damage(float damage, float force, Vector3 dir)` |
| 0.86 | `EmeraldAI.EmeraldAINonAIDamage.DefaultDamage` | `private void DefaultDamage(int DamageAmount, Transform Target)` |
| 0.86 | `EmeraldAI.EmeraldAIPlayerDamage.DamagePlayerStandard` | `private void DamagePlayerStandard(int DamageAmount)` |
| 0.86 | `TacticalAI.ExplosiveBarrelScript.Damage` | `private void Damage(float damage)` |
| 0.86 | `Zenject.SpaceFighter.PlayerFacade.TakeDamage` | `public void TakeDamage(Vector3 moveDirection)` |
| 0.83 | `HVREmeraldDamageHandler.HandleDamageProvider` | `public override void HandleDamageProvider(HVRDamageProvider damageProvider, Vector3 hitPoint, Vector3 direction)` |
| 0.83 | `TacticalAI.HitBox.HandleDamageProvider` | `public override void HandleDamageProvider(HVRDamageProvider damageProvider, Vector3 hitPoint, Vector3 direction)` |
| 0.82 | `Stat.Damage` | `public float Damage(float amount)` |
| 0.81 | `Zenject.SpaceFighter.Player.TakeDamage` | `public void TakeDamage(float healthLoss)` |
| 0.81 | `Zenject.SpaceFighter.PlayerDamageHandler.TakeDamage` | `public void TakeDamage(Vector3 moveDirection)` |
| 0.80 | `EmeraldAI.EmeraldAIEventsManager.UpdateAIMeleeDamage` | `public void UpdateAIMeleeDamage(int MeleeAttackNumber, int MinDamage, int MaxDamage)` |
| 0.80 | `EmeraldAI.EmeraldAISystem.SendEmeraldDamage` | `public void SendEmeraldDamage()` |
| 0.80 | `EmeraldAI.LocationBasedDamage.InitializeLocationBasedDamage` | `public void InitializeLocationBasedDamage()` |
| 0.78 | `HurricaneVR.Framework.Components.HVRDamageHandlerBase.HandleDamageProvider` | `public virtual void HandleDamageProvider(HVRDamageProvider damageProvider, Vector3 hitPoint, Vector3 direction)` |
| 0.77 | `CreatureHealth.TriggerOffDamageEvent` | `private IEnumerator TriggerOffDamageEvent(float delay)` |
| 0.77 | `TacticalAI.BulletScript.ApplyDamage` | `private IEnumerator ApplyDamage()` |
| 0.75 | `CreatureHealth.offDamage` | (UnityEvent field) |
| 0.75 | `CreatureHealth.onDamage` | (UnityEvent field) |
| 0.75 | `EffectsHandler.onDamage` | (UnityEvent field) |
| 0.75 | `EffectsHandler.onDamageIndicationEnd` | (UnityEvent field) |
| 0.75 | `EffectsHandler.onDamageIndicationStart` | (UnityEvent field) |
| 0.75 | `EmeraldAI.EmeraldAISystem.DamageEvent` | (UnityEvent field) |
| 0.75 | `EmeraldAI.EmeraldAISystem.OnDoDamageEvent` | (UnityEvent field) |
| 0.75 | `EmeraldAI.Example.EmeraldAIPlayerHealth.DamageEvent` | (UnityEvent field) |
| 0.74 | `EmeraldAI.Utility.EmeraldAIProjectile.DamageNonAITarget` | `private void DamageNonAITarget(int SentDamage)` |
| 0.74 | `EmeraldAI.Utility.EmeraldAIProjectile.DamagePlayer` | `private void DamagePlayer(int SentDamage)` |
| 0.74 | `EmeraldAI.EmeraldAIEventsManager.PlayCriticalHitSound` | `public void PlayCriticalHitSound()` |
| 0.74 | `Lovatto.MiniMap.bl_MiniMapUI.DoHitEffect` | `public void DoHitEffect()` |
| 0.74 | `WeaponSoundEventHandler.OnGunHit` | `public void OnGunHit(GunHitArgs args)` |
| 0.74 | `bl_MiniMap.DoHitEffect` | `public void DoHitEffect()` |
| 0.73 | `HurricaneVR.Framework.Components.HVRDamageHandler.HandleDamageProvider` | `public override void HandleDamageProvider(HVRDamageProvider damageProvider, Vector3 hitPoint, Vector3 direction)` |
| 0.73 | `Valve.VR.InteractionSystem.ArcheryTarget.onTakeDamage` | (UnityEvent field) |
| 0.72 | `Valve.VR.InteractionSystem.ArcheryTarget.ApplyDamage` | `private void ApplyDamage()` |
| 0.72 | `Valve.VR.InteractionSystem.ArcheryTarget.OnDamageTaken` | `private void OnDamageTaken()` |
| 0.72 | `Valve.VR.InteractionSystem.Balloon.ApplyDamage` | `private void ApplyDamage()` |
| 0.70 | `TacticalAI.HitBox.StoreDamageTakenRecently` | `public IEnumerator StoreDamageTakenRecently(float d)` |
| 0.68 | `BlazeAISpace.HitStateBehaviour.FinishHitState` | `private void FinishHitState()` |
| 0.66 | `BlazeAI.Hit` | `public void Hit(GameObject enemy)` |
| ... | 69 more | |

## death (175)

| score | id | signature |
|---|---|---|
| 0.88 | `CaptainScript.OnAIDeath` | `public void OnAIDeath()` |
| 0.88 | `EmeraldAI.EmeraldAIEventsManager.PlayDeathSound` | `public void PlayDeathSound()` |
| 0.88 | `TacticalAI.AnimationScript.PlayDeathAnimation` | `public void PlayDeathAnimation()` |
| 0.88 | `TacticalAI.DismembermentScript.OnAIDeath` | `public void OnAIDeath()` |
| 0.88 | `TacticalAI.SoundScript.OnAIDeath` | `public void OnAIDeath()` |
| 0.88 | `TacticalAI.SoundScript.PlayDeathAudio` | `public void PlayDeathAudio()` |
| 0.83 | `bl_MiniMapEntity.HandleDeath` | `public void HandleDeath()` |
| 0.82 | `ZombieDeathSound.PlayRandomDeathSound` | `private void PlayRandomDeathSound()` |
| 0.80 | `BlazeAI.Death` | `public void Death()` |
| 0.80 | `DeathHandler.Die` | `public void Die()` |
| 0.80 | `EmeraldAI.Example.EmeraldAIPlayerHealth.PlayerDeath` | `public void PlayerDeath()` |
| 0.80 | `EmeraldAI.Utility.EmeraldAIInitializer.InitializeAIDeath` | `public void InitializeAIDeath()` |
| 0.80 | `FloatRagdoll.Die` | `public void Die()` |
| 0.78 | `DG.Tweening.DOTweenAnimation.DOKill` | `public override void DOKill()` |
| 0.78 | `DG.Tweening.DOTweenAnimation.DOKillAllById` | `public void DOKillAllById(string id)` |
| 0.78 | `DG.Tweening.DOTweenAnimation.DOKillById` | `public void DOKillById(string id)` |
| 0.75 | `ChangeLayerAfterDeath.ChangeLayerToDead` | `public void ChangeLayerToDead()` |
| 0.75 | `EmeraldAI.EmeraldAIBehaviors.DeadState` | `public void DeadState()` |
| 0.75 | `EmeraldAI.EmeraldAIEventsManager.KillAI` | `public void KillAI()` |
| 0.75 | `EmeraldAI.EmeraldAISystem.Kill` | `public void Kill()` |
| 0.75 | `TacticalAI.BaseScript.KillAI` | `public void KillAI()` |
| 0.75 | `TacticalAI.BaseScript.KillOnLoad` | `public void KillOnLoad()` |
| 0.75 | `TacticalAI.BaseScript.KillOverrideBehaviour` | `public void KillOverrideBehaviour()` |
| 0.75 | `TacticalAI.CustomAIBehaviour.KillBehaviour` | `public void KillBehaviour()` |
| 0.75 | `TacticalAI.DeathMarker.MarkAsDead` | `public void MarkAsDead()` |
| 0.75 | `TacticalAI.HealthScript.KillAI` | `public void KillAI()` |
| 0.75 | `TacticalAI.HealthScript.KillOnLoad` | `public void KillOnLoad()` |
| 0.75 | `BlazeAI.deathEvent` | (UnityEvent field) |
| 0.75 | `CreatureHealth.onDeath` | (UnityEvent field) |
| 0.75 | `EffectsHandler.onPlayerDeath` | (UnityEvent field) |
| 0.75 | `EmeraldAI.EmeraldAISystem.DeathEvent` | (UnityEvent field) |
| 0.75 | `EmeraldAI.Example.EmeraldAIPlayerHealth.DeathEvent` | (UnityEvent field) |
| 0.75 | `TacticalAI.HealthScript.onDeath` | (UnityEvent field) |
| 0.74 | `EmeraldAI.EmeraldAIBehaviors.CheckForTargetDeath` | `private void CheckForTargetDeath()` |
| 0.74 | `EmeraldAI.EmeraldAIBehaviors.DeathReset` | `private void DeathReset()` |
| 0.74 | `EmeraldAI.Utility.EmeraldAIInitializer.RagdollDeath` | `private void RagdollDeath()` |
| 0.74 | `MimicSpace.Leg.EnableDeath` | `private void EnableDeath()` |
| 0.74 | `TacticalAI.HealthScript.DeathCheck` | `private void DeathCheck()` |
| 0.70 | `Zenject.SpaceFighter.EnemyFacade.Die` | `public void Die()` |
| 0.70 | `EmeraldAI.EmeraldAISystem.OnKillTargetEvent` | (UnityEvent field) |
| 0.69 | `EmeraldAI.Utility.EmeraldAIInitializer.AnimationDeath` | `private IEnumerator AnimationDeath()` |
| 0.69 | `MimicSpace.Leg.WaitAndDie` | `private IEnumerator WaitAndDie(float lifeTime)` |
| 0.68 | `DG.Tweening.DOTweenPath.DOKill` | `public override void DOKill()` |
| 0.68 | `DG.Tweening.DOTweenPath.DOKillAllById` | `public void DOKillAllById(string id)` |
| 0.68 | `DG.Tweening.DOTweenModuleAudio.DOKill` | `public static int DOKill(AudioMixer target, bool complete = False)` |
| 0.65 | `HurricaneVR.Framework.Components.HVRDestructible.Kill` | `public void Kill(bool loading)` |
| 0.65 | `Zenject.SpaceFighter.EnemyDeathHandler.Die` | `public void Die()` |
| 0.64 | `MimicSpace.Leg.AutoKill` | `private IEnumerator AutoKill(float lifeTime)` |
| 0.63 | `DG.Tweening.TweenParams.OnKill` | `public TweenParams OnKill(TweenCallback action)` |
| 0.62 | `BlazeAI.CancelDestroy` | `public void CancelDestroy()` |
| 0.62 | `FlockController.destroyBirds` | `public void destroyBirds()` |
| 0.62 | `HurricaneVR.TechDemo.Scripts.DemoKeyHologram.Destroy` | `public void Destroy()` |
| 0.62 | `HurricaneVR.TechDemo.Scripts.DemoValveHologram.Destroy` | `public void Destroy()` |
| 0.62 | `Lovatto.MiniMap.bl_MiniMapIconBase.DestroyIcon` | `public virtual void DestroyIcon(bool inmediate, Sprite overrideDeathIcon)` |
| 0.62 | `ParticleLineSpawner.DestroyAll` | `public void DestroyAll()` |
| 0.62 | `Savable.DestroySavable` | `public void DestroySavable()` |
| 0.62 | `Savable.MakeDestroyOnMapExit` | `public void MakeDestroyOnMapExit()` |
| 0.60 | `System.Diagnostics.Process.Kill` | `public void Kill()` |
| 0.60 | `DG.Tweening.DOTweenModuleUnityVersion.AsyncWaitForKill` | `public static Task AsyncWaitForKill(Tween t)` |
| 0.60 | `DG.Tweening.DOTweenModuleUnityVersion.WaitForKill` | `public static CustomYieldInstruction WaitForKill(Tween t, bool returnCustomYieldInstruction)` |
| ... | 115 more | |

## impact (500)

| score | id | signature |
|---|---|---|
| 0.99 | `AILookAtPlayer.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AILookAtPlayer.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AILookAtPlayer2.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AILookAtPlayer2.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AILookAtPlayer3.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AILookAtPlayer3.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AZ.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AZ.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AZ.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AmplifyColorVolume.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AmplifyColorVolume.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AnomalyZone.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AnomalyZone.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AnomalyZone.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AnomalyZone1.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AnomalyZone1.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AnomalyZone2.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AnomalyZone2.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AnomalyZoneVR.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AnomalyZoneVR.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `AnomalyZoneVR.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `AtmoXfade.OnTriggerEnter` | `private void OnTriggerEnter(Collider c)` |
| 0.99 | `AtmoXfade.OnTriggerExit` | `private void OnTriggerExit(Collider c)` |
| 0.99 | `AudioDampeningTrigger.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `AudioDampeningTrigger.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `BackpackTrigger.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `BackpackTrigger.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `Biostart.Blood.BloodProjector.OnCollisionEnter` | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `Biostart.Blood.BloodProjector.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `Biostart.Impact.ImpactEffect.OnCollisionEnter` | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `Biostart.Impact.ImpactEffect.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `BlazeAIDemo.PlayHitSound.OnTriggerEnter` | `private void OnTriggerEnter(Collider col)` |
| 0.99 | `BoltSoundOnImpact.OnCollisionEnter` | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `CollisionSoundsAndSparks.OnCollisionEnter` | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `CreatureEyes.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `CreatureEyes.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DSTrigger.OnTriggerEnter` | `private void OnTriggerEnter(Collider all)` |
| 0.99 | `DVTriggerNOT.OnTriggerEnter` | `private void OnTriggerEnter(Collider all)` |
| 0.99 | `DVTriggerProsto.OnTriggerEnter` | `private void OnTriggerEnter(Collider all)` |
| 0.99 | `DeamoAnomaly.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DeamoAnomaly.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DeamoAnomaly.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `DigitalRuby.ThunderAndLightning.DemoPlayerControllerScript.OnCollisionEnter` | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `DissolveOnCollision.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVREraserController.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVREraserController.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVREraserController.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVRMarkerController.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVRMarkerController.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DoodleItVR.DoodleItVRMarkerController.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `Door.OnTriggerEnter` | `private void OnTriggerEnter(Collider coll)` |
| 0.99 | `Door.OnTriggerExit` | `private void OnTriggerExit(Collider coll)` |
| 0.99 | `DoorSciFi.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoorSciFi.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `DoorSciFi.OnTriggerStay` | `private void OnTriggerStay(Collider other)` |
| 0.99 | `DoorScript.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `DoorScript.OnTriggerExit` | `private void OnTriggerExit(Collider other)` |
| 0.99 | `EmeraldAI.Example.DamageAIByCollision.OnCollisionEnter` | `private void OnCollisionEnter(Collision collision)` |
| 0.99 | `EmeraldAI.Example.DisableProjectileObject.OnTriggerEnter` | `private void OnTriggerEnter(Collider other)` |
| 0.99 | `EmeraldAI.SoundDetection.AttractModifier.OnCollisionEnter` | `private void OnCollisionEnter(Collision collision)` |
| ... | 440 more | |

## item (158)

| score | id | signature |
|---|---|---|
| 0.82 | `Health.Heal` | `public void Heal(float amount)` |
| 0.75 | `EmeraldAI.EmeraldAIEventsManager.HealOverTimeAbility` | `public void HealOverTimeAbility(EmeraldAIAbility AbilityObject)` |
| 0.73 | `FIMSpace.FOptimizing.OptimizersManager.OnDrop` | `public void OnDrop(PointerEventData data)` |
| 0.70 | `EmeraldAI.EmeraldAIEventsManager.EquipWeapon` | `public void EquipWeapon(string WeaponTypeToEnable)` |
| 0.70 | `Medkit.Heal` | `public UniTask Heal(Transform target, CancellationToken token)` |
| 0.70 | `Medkit2.Heal` | `public UniTask Heal(Transform target, CancellationToken token)` |
| 0.70 | `RepareTool.StartConsume` | `public void StartConsume()` |
| 0.70 | `RepareTool.StopConsume` | `public void StopConsume()` |
| 0.70 | `WeaponSoundAI.EquipWeapon` | `public void EquipWeapon()` |
| 0.70 | `EmeraldAI.EmeraldAISystem.OnHealEvent` | (UnityEvent field) |
| 0.70 | `Steamworks.NativeMethods.ISteamInventory_ConsumeItem` | `public static extern bool ISteamInventory_ConsumeItem(IntPtr instancePtr, out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemConsume, uint unQuantity)` |
| 0.70 | `Steamworks.NativeMethods.ISteamInventory_SendItemDropHeartbeat` | `public static extern void ISteamInventory_SendItemDropHeartbeat(IntPtr instancePtr)` |
| 0.68 | `FIMSpace.FOptimizing.EssentialOptimizer.OnDrop` | `public void OnDrop(PointerEventData data)` |
| 0.68 | `FIMSpace.FOptimizing.Optimizer2.OnDrop` | `public void OnDrop(PointerEventData data)` |
| 0.68 | `FIMSpace.FOptimizing.Optimizer2D.OnDrop` | `public void OnDrop(PointerEventData data)` |
| 0.68 | `FIMSpace.FOptimizing.ScriptableOptimizer.OnDrop` | `public void OnDrop(PointerEventData data)` |
| 0.68 | `FIMSpace.FOptimizing.TerrainOptimizer.OnDrop` | `public void OnDrop(PointerEventData data)` |
| 0.65 | `Valve.VR.InteractionSystem.ItemPackageSpawner.pickupEvent` | (UnityEvent field) |
| 0.65 | `Steamworks.NativeMethods.ISteamInventory_TriggerItemDrop` | `public static extern bool ISteamInventory_TriggerItemDrop(IntPtr instancePtr, out SteamInventoryResult_t pResultHandle, SteamItemDef_t dropListDefinition)` |
| 0.64 | `EmeraldAI.EmeraldAIEventsManager.HealOverTimeCoroutine` | `private IEnumerator HealOverTimeCoroutine(int HealLength, int HealPointsPerSecond, EmeraldAIAbility AbilityObject)` |
| 0.63 | `UnityEngine.EventSystems.EventTrigger.OnDrop` | `public virtual void OnDrop(PointerEventData eventData)` |
| 0.63 | `bl_MiniMapEntity.OnUpdateItem` | `public override void OnUpdateItem()` |
| 0.60 | `EmeraldAI.EmeraldAIEventsManager.DisableItem` | `public void DisableItem(int ItemID)` |
| 0.60 | `EmeraldAI.EmeraldAIEventsManager.EnableItem` | `public void EnableItem(int ItemID)` |
| 0.60 | `Unity.MemoryProfiler.DefaultMetadataCollect.CollectMetadata` | `public override void CollectMetadata(MemorySnapshotMetadata data)` |
| 0.60 | `UnityEngine.UIElements.Layout.LayoutManager.Collect` | `public void Collect()` |
| 0.60 | `bl_MiniMap.RegisterItem` | `public void RegisterItem(bl_MiniMapEntityBase item)` |
| 0.59 | `EmeraldAI.EmeraldAIBehaviors.DelayEquipAnimations` | `private IEnumerator DelayEquipAnimations()` |
| 0.59 | `RepareTool.Consume` | `private UniTask Consume(CancellationToken token)` |
| 0.58 | `Steamworks.SteamGameServerInventory.TriggerItemDrop` | `public static bool TriggerItemDrop(out SteamInventoryResult_t pResultHandle, SteamItemDef_t dropListDefinition)` |
| 0.58 | `Steamworks.SteamInventory.TriggerItemDrop` | `public static bool TriggerItemDrop(out SteamInventoryResult_t pResultHandle, SteamItemDef_t dropListDefinition)` |
| 0.58 | `UnityEngine.UIElements.BaseReorderableDragAndDropController.OnDrop` | `public virtual void OnDrop(IListDragAndDropArgs args)` |
| 0.58 | `UnityEngine.UIElements.ListViewReorderableDragAndDropController.OnDrop` | `public override void OnDrop(IListDragAndDropArgs args)` |
| 0.58 | `UnityEngine.UIElements.TreeViewReorderableDragAndDropController.OnDrop` | `public override void OnDrop(IListDragAndDropArgs args)` |
| 0.57 | `FreeHoldSocket.HandleItem` | `private UniTask HandleItem(HVRGrabbable grabbable, CancellationToken token)` |
| 0.57 | `FreeHoldSocketShoulder.HandleItem` | `private UniTask HandleItem(HVRGrabbable grabbable, CancellationToken token)` |
| 0.55 | `BlazeAISpace.Vision.CheckHostileAndAlertItemEqual` | `public void CheckHostileAndAlertItemEqual(bool dialogue = False)` |
| 0.55 | `FreeHoldSocket.IsItemMatch` | `public bool IsItemMatch(HVRGrabbable grabbable)` |
| 0.55 | `PaintCore.CwSpawner.UpgradeLegacy` | `public void UpgradeLegacy()` |
| 0.55 | `PaintIn3D.CwVrTool.Drop` | `public void Drop()` |
| 0.55 | `PaintIn3D.CwVrTool.DropAndGrabNextTool` | `public void DropAndGrabNextTool()` |
| 0.55 | `Steamworks.SteamGameServerInventory.ConsumeItem` | `public static bool ConsumeItem(out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemConsume, uint unQuantity)` |
| 0.55 | `Steamworks.SteamGameServerInventory.SendItemDropHeartbeat` | `public static void SendItemDropHeartbeat()` |
| 0.55 | `Steamworks.SteamInventory.ConsumeItem` | `public static bool ConsumeItem(out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemConsume, uint unQuantity)` |
| 0.55 | `Steamworks.SteamInventory.SendItemDropHeartbeat` | `public static void SendItemDropHeartbeat()` |
| 0.55 | `System.GC.Collect` | `public static void Collect()` |
| 0.55 | `bl_MiniMap.CreateNewItem` | `public bl_MiniMapEntityBase CreateNewItem(MiniMapIconSettings item)` |
| 0.55 | `bl_MiniMapEntity.HideItem` | `public void HideItem()` |
| 0.55 | `bl_MiniMapEntity.ShowItem` | `public void ShowItem()` |
| 0.55 | `FreeHoldSocket.onItemPut` | (UnityEvent field) |
| 0.55 | `FreeHoldSocket.onItemRemoved` | (UnityEvent field) |
| 0.55 | `FreeHoldSocketShoulder.onItemFailed` | (UnityEvent field) |
| 0.55 | `FreeHoldSocketShoulder.onItemPut` | (UnityEvent field) |
| 0.54 | `Aura2API.PointLightsManager.CollectData` | `private void CollectData()` |
| 0.54 | `Aura2API.SpotLightsManager.CollectData` | `private void CollectData()` |
| 0.54 | `Aura2API.VolumesManager.CollectData` | `private void CollectData()` |
| 0.54 | `Lovatto.MiniMap.bl_CreateItemExample.CreateItem` | `private void CreateItem()` |
| 0.54 | `System.Data.XSDSchema.CollectElementsAnnotations(XmlSchema)` | `private void CollectElementsAnnotations(XmlSchema schema)` |
| 0.54 | `System.Data.XSDSchema.CollectElementsAnnotations(XmlSchema,ArrayList)` | `private void CollectElementsAnnotations(XmlSchema schema, ArrayList schemaList)` |
| 0.54 | `UnityEngine.UIElements.TreeViewReorderableDragAndDropController.DelayExpandDropItem` | `private void DelayExpandDropItem()` |
| ... | 98 more | |

## movement (122)

| score | id | signature |
|---|---|---|
| 0.83 | `FootstepSoundAI.PlayFootstepSound` | `public void PlayFootstepSound()` |
| 0.82 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.OnAfterDashTeleport` | `protected virtual void OnAfterDashTeleport()` |
| 0.82 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.OnBeforeDashTeleport` | `protected virtual void OnBeforeDashTeleport()` |
| 0.80 | `DG.Tweening.DOTweenModulePhysics.DOJump` | `public static Sequence DOJump(Rigidbody target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = False)` |
| 0.80 | `DG.Tweening.DOTweenModulePhysics2D.DOJump` | `public static Sequence DOJump(Rigidbody2D target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = False)` |
| 0.80 | `DG.Tweening.DOTweenModuleUI.DOJumpAnchorPos` | `public static Sequence DOJumpAnchorPos(RectTransform target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = False)` |
| 0.77 | `Lovatto.MiniMap.MinimapPlayerController.PlayJumpSound` | `private void PlayJumpSound()` |
| 0.75 | `EmeraldAI.EmeraldAIEventsManager.RunFootstepSound` | `public void RunFootstepSound()` |
| 0.75 | `EmeraldAI.EmeraldAIEventsManager.WalkFootstepSound` | `public void WalkFootstepSound()` |
| 0.75 | `FootstepSoundAI.RunFootstepSound` | `public void RunFootstepSound()` |
| 0.75 | `FootstepSoundAI.WalkFootstepSound` | `public void WalkFootstepSound()` |
| 0.74 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.UpdateDashTeleport` | `protected virtual void UpdateDashTeleport()` |
| 0.72 | `AdvancedEnemyTeleporter.PlayTeleportSound` | `private void PlayTeleportSound(AudioSource sound)` |
| 0.72 | `AnomalyManager.OnTeleportExitCheck` | `private void OnTeleportExitCheck()` |
| 0.72 | `EnemyTeleporter.PlayTeleportSound` | `private void PlayTeleportSound(AudioSource sound)` |
| 0.72 | `HoaxGames.FootIK.playFootstepLeftEventDelayed` | `private IEnumerator playFootstepLeftEventDelayed(float delay)` |
| 0.72 | `HoaxGames.FootIK.playFootstepRightEventDelayed` | `private IEnumerator playFootstepRightEventDelayed(float delay)` |
| 0.72 | `TeleportToggler.OnTeleportModeChanged` | `private void OnTeleportModeChanged(bool isEnabled)` |
| 0.70 | `TeleportAfterAttack.TryTeleport` | `public void TryTeleport()` |
| 0.70 | `TeleportSingle.TryTeleport` | `public void TryTeleport()` |
| 0.70 | `Teleporter.Teleport` | `public void Teleport()` |
| 0.70 | `DG.Tweening.ShortcutExtensions.DOJump` | `public static Sequence DOJump(Transform target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = False)` |
| 0.70 | `DG.Tweening.ShortcutExtensions.DOLocalJump` | `public static Sequence DOLocalJump(Transform target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = False)` |
| 0.70 | `HoaxGames.FootIK.m_onFootstepLeftStop` | (UnityEvent field) |
| 0.70 | `HoaxGames.FootIK.m_onFootstepRightStop` | (UnityEvent field) |
| 0.68 | `Lovatto.MiniMap.MinimapPlayerController.ProgressStepCycle` | `private void ProgressStepCycle(float speed)` |
| 0.68 | `HurricaneVR.Framework.Core.Player.HVRTeleportMarkerBase.OnValidTeleportChanged` | `public virtual void OnValidTeleportChanged(bool isTeleportValid)` |
| 0.68 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.OnValidTeleportChanged` | `public virtual void OnValidTeleportChanged(bool isTeleportValid)` |
| 0.65 | `Valve.VR.InteractionSystem.Sample.JoeJeff.Jump` | `public void Jump()` |
| 0.64 | `AdvancedEnemyTeleporter.TeleportToNearestPosition` | `private void TeleportToNearestPosition()` |
| 0.64 | `TeleportAfterAttack.TeleportTo` | `private void TeleportTo(Vector3 position)` |
| 0.64 | `TeleportSingle.TeleportTo` | `private void TeleportTo(Vector3 position)` |
| 0.64 | `Lovatto.MiniMap.MinimapPlayerController.PlayFootStepAudio` | `private void PlayFootStepAudio()` |
| 0.63 | `HurricaneVR.Framework.Core.Player.HVRTeleportMarker.OnValidTeleportChanged` | `public override void OnValidTeleportChanged(bool isTeleportValid)` |
| 0.62 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.OnAfterTeleport` | `protected virtual void OnAfterTeleport()` |
| 0.62 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.OnBeforeTeleport` | `protected virtual void OnBeforeTeleport()` |
| 0.62 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.OnTeleportActivated` | `protected virtual void OnTeleportActivated()` |
| 0.62 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.OnTeleportDeactivated` | `protected virtual void OnTeleportDeactivated()` |
| 0.62 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.OnValidTeleport` | `protected virtual void OnValidTeleport()` |
| 0.60 | `HurricaneVR.Framework.Core.Player.HVRTeleportCollisonHandler.AfterTeleport` | `public virtual void AfterTeleport()` |
| 0.60 | `HurricaneVR.Framework.Core.Player.HVRTeleportCollisonHandler.BeforeTeleport` | `public virtual void BeforeTeleport(Vector3 position)` |
| 0.60 | `HurricaneVR.Framework.Core.Player.HVRTeleportCollisonHandler.TeleportUpdate` | `public virtual void TeleportUpdate(Vector3 position)` |
| 0.60 | `HurricaneVR.Framework.Core.Player.HVRTeleporter.Teleport(Vector3,Vector3)` | `public virtual void Teleport(Vector3 position, Vector3 direction)` |
| 0.60 | `UnityEngine.XR.Interaction.Toolkit.Locomotion.Jump.JumpProvider.Jump` | `public void Jump()` |
| 0.60 | `Valve.VR.InteractionSystem.HandCollider.TeleportTo` | `public void TeleportTo(Vector3 position, Quaternion rotation)` |
| 0.60 | `Valve.VR.InteractionSystem.Teleport.CancelTeleportHint` | `public void CancelTeleportHint()` |
| 0.60 | `Valve.VR.InteractionSystem.Teleport.HideTeleportPointer` | `public void HideTeleportPointer()` |
| 0.60 | `Valve.VR.InteractionSystem.Teleport.ShowTeleportHint` | `public void ShowTeleportHint()` |
| 0.60 | `Valve.VR.InteractionSystem.TeleportMarkerBase.TeleportPlayer` | `public virtual void TeleportPlayer(Vector3 pointedAtPosition)` |
| 0.59 | `AdvancedEnemyTeleporter.TeleportEnemyRandomly` | `private IEnumerator TeleportEnemyRandomly(float teleportDistance, bool reverse = False)` |
| 0.59 | `AdvancedEnemyTeleporter.TeleportRoutine` | `private IEnumerator TeleportRoutine()` |
| 0.59 | `AdvancedEnemyTeleporter.TeleportTo` | `private bool TeleportTo(Vector3 position)` |
| 0.59 | `EnemyTeleporter.TeleportEnemyRandomly` | `private IEnumerator TeleportEnemyRandomly(float teleportDistance, bool reverse = False)` |
| 0.59 | `EnemyTeleporter.TeleportRoutine` | `private IEnumerator TeleportRoutine()` |
| 0.59 | `EnemyTeleporter.TeleportTo` | `private bool TeleportTo(Vector3 position)` |
| 0.59 | `RandomTeleporter.TeleportRoutine` | `private IEnumerator TeleportRoutine()` |
| 0.59 | `TacticalAI.BaseScript.TryStartEngageVisionBoost` | `private void TryStartEngageVisionBoost()` |
| 0.59 | `TeleportAfterAttack.PerformTeleportSeries` | `private IEnumerator PerformTeleportSeries()` |
| 0.59 | `TeleportSingle.PerformTeleport` | `private IEnumerator PerformTeleport()` |
| 0.59 | `HurricaneVR.TechDemo.Scripts.DemoSafeDial.OnStepChanged` | `protected override void OnStepChanged(int step, bool raiseEvents)` |
| ... | 62 more | |

## progression (243)

| score | id | signature |
|---|---|---|
| 0.88 | `QuestStateChanger.CompleteQuest` | `public void CompleteQuest(string id)` |
| 0.88 | `QuestStateHolder.CompleteQuest` | `public void CompleteQuest(string id)` |
| 0.79 | `MonsterKillTrackerV2.UnlockAchievement` | `private void UnlockAchievement(string achievementName)` |
| 0.77 | `SteamLeaderboardUploader.UpladScore` | `public void UpladScore(int score)` |
| 0.73 | `MedkitRotation.OnAnimationComplete` | `public void OnAnimationComplete()` |
| 0.73 | `TacticalAI.NavmeshInterface.CompleteOffMeshLink` | `public virtual void CompleteOffMeshLink()` |
| 0.72 | `TacticalAI.SpawnerScript.EndWave` | `private void EndWave()` |
| 0.71 | `HitReactionTrigger.SpawnBlood` | `private void SpawnBlood(Collision collision)` |
| 0.68 | `DG.Tweening.DOTweenAnimation.DOComplete` | `public override void DOComplete()` |
| 0.67 | `StoreEventProcessor.OnScoreUploaded` | `private void OnScoreUploaded(LeaderboardScoreUploaded_t result, bool bIOFailure)` |
| 0.65 | `Biostart.Impact.ImpactEffect.SpawnBloodEffect` | `public void SpawnBloodEffect(Vector3 position, Vector3 normal)` |
| 0.65 | `DateGateWithMemory.ConfirmUnlock` | `public void ConfirmUnlock()` |
| 0.65 | `DateGateWithMemory.ResetUnlock` | `public void ResetUnlock()` |
| 0.65 | `DoorScript.Unlock` | `public void Unlock()` |
| 0.65 | `EmeraldAI.EmeraldAIEventsManager.SpawnAdditionalEffect` | `public void SpawnAdditionalEffect(GameObject EffectObject)` |
| 0.65 | `EmeraldAI.EmeraldAIEventsManager.SpawnBloodSplatEffect` | `public void SpawnBloodSplatEffect(GameObject BloodSplatObject)` |
| 0.65 | `EmeraldAI.EmeraldAIEventsManager.SpawnEffectOnTarget` | `public void SpawnEffectOnTarget(GameObject EffectObject)` |
| 0.65 | `EmeraldAI.Example.SpawnObjectEvent.SpawnObject` | `public void SpawnObject()` |
| 0.65 | `HurricaneVR.TechDemo.Scripts.DemoGlassRotate.Unlock` | `public void Unlock()` |
| 0.65 | `HurricaneVR.TechDemo.Scripts.DemoHatchDoor.Unlock` | `public void Unlock()` |
| 0.65 | `HurricaneVR.TechDemo.Scripts.DemoLockedDoor.Unlock` | `public void Unlock()` |
| 0.65 | `InventorySpawner.TrySpawn` | `public void TrySpawn()` |
| 0.65 | `PrefabSpawner.SpawnPrefab` | `public void SpawnPrefab()` |
| 0.65 | `QuestStateChanger.DisableQuest` | `public void DisableQuest(string id)` |
| 0.65 | `QuestStateChanger.EnableQuest` | `public void EnableQuest(string id)` |
| 0.65 | `QuestStateChanger.FailQuest` | `public void FailQuest(string id)` |
| 0.65 | `QuestStateChanger.ResetQuest` | `public void ResetQuest(string id)` |
| 0.65 | `QuestStateHolder.DisableQuest` | `public void DisableQuest(string id)` |
| 0.65 | `QuestStateHolder.EnableQuest` | `public void EnableQuest(string id)` |
| 0.65 | `QuestStateHolder.FailQuest` | `public void FailQuest(string id)` |
| 0.65 | `QuestStateHolder.ResetQuest` | `public void ResetQuest(string id)` |
| 0.65 | `SimpleAchievementUnlocker.Unlock` | `public void Unlock()` |
| 0.65 | `Spawner.Spawn` | `public void Spawn()` |
| 0.64 | `BlowingLeavesA.RespawnLeaves` | `private IEnumerator RespawnLeaves()` |
| 0.64 | `TacticalAI.SpawnerScript.StartWave` | `private void StartWave()` |
| 0.62 | `LODSwitcher.ReleaseFixedLODLevel` | `public void ReleaseFixedLODLevel()` |
| 0.61 | `BasicAttackCreatureBehaviour.onLoseTarget` | (UnityEvent field) |
| 0.60 | `PL_RandomMovement.Spawn` | `public IEnumerator Spawn()` |
| 0.60 | `Medkit.onComplete` | (UnityEvent field) |
| 0.60 | `Medkit.onInjectionComplete` | (UnityEvent field) |
| 0.60 | `Medkit2.onComplete` | (UnityEvent field) |
| 0.60 | `Medkit2.onInjectionComplete` | (UnityEvent field) |
| 0.60 | `Medkit2.onTimerComplete` | (UnityEvent field) |
| 0.59 | `HurricaneVR.TechDemo.Scripts.DemoKeypad.Unlock` | `protected virtual void Unlock()` |
| 0.59 | `Lovatto.MiniMap.bl_MiniMapTexture.SpawnPointer` | `private void SpawnPointer(Vector2 position)` |
| 0.59 | `FIMSpace.FOptimizing.EssentialLODsController.ApplyLODLevelSettings` | `internal override void ApplyLODLevelSettings(ILODInstance currentLOD)` |
| 0.59 | `FIMSpace.FOptimizing.Optimizer2020LODsController.ApplyLODLevelSettings` | `internal override void ApplyLODLevelSettings(ILODInstance currentLOD)` |
| 0.59 | `FIMSpace.FOptimizing.ScriptableLODsController.ApplyLODLevelSettings` | `internal override void ApplyLODLevelSettings(ILODInstance currentLOD)` |
| 0.58 | `DG.Tweening.DOTweenModuleAudio.DOComplete` | `public static int DOComplete(AudioMixer target, bool withCallbacks = False)` |
| 0.58 | `DG.Tweening.DOTweenPath.DOComplete` | `public override void DOComplete()` |
| 0.58 | `InputActionRebindingExtensions.RebindingOperation.Complete` | `public void Complete()` |
| 0.58 | `System.Net.Sockets.SocketAsyncResult.Complete()` | `public void Complete()` |
| 0.58 | `System.Net.Sockets.SocketAsyncResult.Complete(Exception)` | `public void Complete(Exception e)` |
| 0.58 | `System.Net.Sockets.SocketAsyncResult.Complete(Exception,bool)` | `public void Complete(Exception e, bool synch)` |
| 0.58 | `System.Net.Sockets.SocketAsyncResult.Complete(Socket)` | `public void Complete(Socket s)` |
| 0.58 | `System.Net.Sockets.SocketAsyncResult.Complete(Socket,int)` | `public void Complete(Socket s, int total)` |
| 0.58 | `System.Net.Sockets.SocketAsyncResult.Complete(bool)` | `public void Complete(bool synch)` |
| 0.58 | `System.Net.Sockets.SocketAsyncResult.Complete(int)` | `public void Complete(int total)` |
| 0.58 | `System.Xml.Schema.AutoValidator.CompleteValidation` | `public override void CompleteValidation()` |
| 0.58 | `System.Xml.Schema.BaseValidator.CompleteValidation` | `public virtual void CompleteValidation()` |
| ... | 183 more | |

## signal (155)

| score | id | signature |
|---|---|---|
| 0.45 | `AZ.onCreated` | (UnityEvent field) |
| 0.45 | `AZ.onExite` | (UnityEvent field) |
| 0.45 | `AnisotropicSettings.m_AnisotropicDisabled` | (UnityEvent field) |
| 0.45 | `AnisotropicSettings.m_AnisotropicForcedOn` | (UnityEvent field) |
| 0.45 | `AnisotropicSettings.m_AnisotropicPerTexture` | (UnityEvent field) |
| 0.45 | `AnomalyZone.onCreated` | (UnityEvent field) |
| 0.45 | `AnomalyZone.onExite` | (UnityEvent field) |
| 0.45 | `AnomalyZone1.onCreated` | (UnityEvent field) |
| 0.45 | `AnomalyZone2.onCreated` | (UnityEvent field) |
| 0.45 | `AnomalyZoneVR.onCreated` | (UnityEvent field) |
| 0.45 | `AntiAliasingSettings.m_AntiAliasingON_2X` | (UnityEvent field) |
| 0.45 | `AntiAliasingSettings.m_AntiAliasingON_4X` | (UnityEvent field) |
| 0.45 | `AntiAliasingSettings.m_AntiAliasingON_8X` | (UnityEvent field) |
| 0.45 | `AntiAliasingSettings.m_AntiAliasingON_OFF` | (UnityEvent field) |
| 0.45 | `Artefact.onFound` | (UnityEvent field) |
| 0.45 | `Artefact.onNotFound` | (UnityEvent field) |
| 0.45 | `BasicAttackCreatureBehaviour.onApproachBlocked` | (UnityEvent field) |
| 0.45 | `CallForHelpBehaviour.onAfterCallForHelp` | (UnityEvent field) |
| 0.45 | `CallForHelpBehaviour.onBeforeCallForHelp` | (UnityEvent field) |
| 0.45 | `CallForHelpBehaviour.onCallForHelp` | (UnityEvent field) |
| 0.45 | `CamuflageBehaviour.onBecomeInvincible` | (UnityEvent field) |
| 0.45 | `CamuflageBehaviour.onBecomeUsual` | (UnityEvent field) |
| 0.45 | `CreatureEyes.onEnemyLostUnityEvent` | (UnityEvent field) |
| 0.45 | `CreatureEyes.onEnemySpottedUnityEvent` | (UnityEvent field) |
| 0.45 | `DateGateWithMemory.onAlreadyUnlocked` | (UnityEvent field) |
| 0.45 | `DateGateWithMemory.onWindowActive` | (UnityEvent field) |
| 0.45 | `DateGateWithMemory.onWindowInactive` | (UnityEvent field) |
| 0.45 | `Detector.onDisabled` | (UnityEvent field) |
| 0.45 | `Detector.onEnabled` | (UnityEvent field) |
| 0.45 | `Detector.onFound` | (UnityEvent field) |
| 0.45 | `DialoguePart.Option.OnOptionSelected` | (UnityEvent field) |
| 0.45 | `DialoguePart.Statement.OnStatementShown` | (UnityEvent field) |
| 0.45 | `DifficultyListener.easy` | (UnityEvent field) |
| 0.45 | `DifficultyListener.stalker` | (UnityEvent field) |
| 0.45 | `DifficultyListener.warrior` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAINeedsSystem.GatherEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAINonAIDamage.m_MyEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAISystem.OnDetectTargetEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAISystem.OnEnabledEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAISystem.OnFleeEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAISystem.OnPlayerDetectionEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAISystem.OnStartCombatEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAISystem.OnStartEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.EmeraldAISystem.ReachedDestinationEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.SoundDetection.SoundDetector.AwareEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.SoundDetection.SoundDetector.SuspiciousEvent` | (UnityEvent field) |
| 0.45 | `EmeraldAI.SoundDetection.SoundDetector.UnawareEvent` | (UnityEvent field) |
| 0.45 | `EventHandler.onCompleted` | (UnityEvent field) |
| 0.45 | `EventSpark.Event1Games` | (UnityEvent field) |
| 0.45 | `EventSpark.EventGames` | (UnityEvent field) |
| 0.45 | `EventSpark2.EventGames` | (UnityEvent field) |
| 0.45 | `FIMSpace.FOptimizing.LODI_MonoBehaviour.Event` | (UnityEvent field) |
| 0.45 | `FollowTargetBehaviour.onStart` | (UnityEvent field) |
| 0.45 | `FollowTargetBehaviour.onStop` | (UnityEvent field) |
| 0.45 | `FollowTargetBehaviour.onStopFollowingByTimeout` | (UnityEvent field) |
| 0.45 | `ForceStartOBJ.OnTriggered` | (UnityEvent field) |
| 0.45 | `FreeHoldSocket.onDefaultState` | (UnityEvent field) |
| 0.45 | `FreeHoldSocket.onDoesntMatchState` | (UnityEvent field) |
| 0.45 | `FreeHoldSocket.onMatchState` | (UnityEvent field) |
| 0.45 | `FreeHoldSocket.onMixedState` | (UnityEvent field) |
| ... | 95 more | |

## status (21)

| score | id | signature |
|---|---|---|
| 0.72 | `RageRunGames.EasyFlyingSystem.DroneController.SlowDown` | `public void SlowDown(float speed)` |
| 0.67 | `StunBehaviour.onStun` | (UnityEvent field) |
| 0.67 | `StunBehaviour.onStunFinished` | (UnityEvent field) |
| 0.64 | `SleepPanel.ApplySleepEffects` | `private void ApplySleepEffects(float hours)` |
| 0.62 | `SleepCamera.Sleep` | `public void Sleep()` |
| 0.60 | `HeneGames.CookingSystem.Food.BurnTimerVertex` | `protected virtual void BurnTimerVertex(int _index, float _cookingSpeed)` |
| 0.60 | `HeneGames.CookingSystem.Food.BurnVertex` | `protected virtual void BurnVertex(int _index, float _cookingSpeed)` |
| 0.57 | `SleepPanel.sleepEnd` | (UnityEvent field) |
| 0.57 | `SleepPanel.sleepStart` | (UnityEvent field) |
| 0.55 | `System.Runtime.Remoting.Contexts.Context.Freeze` | `public virtual void Freeze()` |
| 0.54 | `Valve.VR.InteractionSystem.CircularDrive.Freeze` | `private void Freeze(Hand hand)` |
| 0.54 | `Valve.VR.InteractionSystem.CircularDrive.UnFreeze` | `private void UnFreeze()` |
| 0.51 | `SleepPanel.Sleep` | `private UniTask Sleep()` |
| 0.50 | `Valve.VR.InteractionSystem.CircularDrive.onFrozenDistanceThreshold` | (UnityEvent field) |
| 0.49 | `HurricaneVR.Framework.Core.Utils.HVRTimeManager.SlowMo` | `private void SlowMo(Nullable<float> timeScale)` |
| 0.47 | `UnityEngine.Rigidbody.Sleep` | `public void Sleep()` |
| 0.44 | `HurricaneVR.Framework.Core.Utils.HVRTimeManager.SlowMotionRoutine` | `private IEnumerator SlowMotionRoutine(float scale)` |
| 0.44 | `System.Xml.XmlTextReaderImpl.ParseAttributeValueSlow` | `private void ParseAttributeValueSlow(int curPos, char quoteChar, XmlTextReaderImpl.NodeData attr)` |
| 0.42 | `Internal.Runtime.Augments.RuntimeThread.Sleep` | `public static void Sleep(int millisecondsTimeout)` |
| 0.42 | `System.Threading.Thread.Sleep(TimeSpan)` | `public static void Sleep(TimeSpan timeout)` |
| 0.42 | `System.Threading.Thread.Sleep(int)` | `public static void Sleep(int millisecondsTimeout)` |

## ui (500)

| score | id | signature |
|---|---|---|
| 0.78 | `Lovatto.MiniMap.bl_MiniMapTexture.OnPointerClick` | `public void OnPointerClick(PointerEventData eventData)` |
| 0.78 | `Lovatto.MiniMap.bl_MiniMapUI.OnCentralizeClick` | `public void OnCentralizeClick()` |
| 0.78 | `Lovatto.MiniMap.bl_MiniMapUI.OnZoomClick` | `public void OnZoomClick(bool zoomIn)` |
| 0.73 | `DG.Tweening.DOTweenAnimation.DOPause` | `public override void DOPause()` |
| 0.73 | `DG.Tweening.DOTweenAnimation.DOPauseAllById` | `public void DOPauseAllById(string id)` |
| 0.73 | `DG.Tweening.DOTweenAnimation.DOTogglePause` | `public override void DOTogglePause()` |
| 0.73 | `Lovatto.MiniMap.bl_MiniMapIcon.OnPointerClick` | `public void OnPointerClick(PointerEventData eventData)` |
| 0.73 | `SkyChange.OnBehaviourPause` | `public override void OnBehaviourPause(Playable playable, FrameData info)` |
| 0.70 | `HurricaneVR.TechDemo.Scripts.DemoUIManager.TogglePause` | `public void TogglePause()` |
| 0.70 | `PanelGroup.SelectPanel` | `public void SelectPanel(PalmtopPanel panel)` |
| 0.68 | `DialogPovtor.Dialog` | `public void Dialog()` |
| 0.68 | `DialogPovtor.Dialog2` | `public void Dialog2()` |
| 0.68 | `DialogPovtor.DialogStop` | `public void DialogStop()` |
| 0.68 | `PaintCore.CwButtonClearAll.OnPointerClick` | `public void OnPointerClick(PointerEventData eventData)` |
| 0.68 | `PaintCore.CwButtonRecolor.OnPointerClick` | `public void OnPointerClick(PointerEventData eventData)` |
| 0.68 | `PaintCore.CwButtonRedoAll.OnPointerClick` | `public void OnPointerClick(PointerEventData eventData)` |
| 0.68 | `PaintCore.CwButtonUndoAll.OnPointerClick` | `public void OnPointerClick(PointerEventData eventData)` |
| 0.68 | `TMPro.TMP_ScrollbarEventHandler.OnPointerClick` | `public void OnPointerClick(PointerEventData eventData)` |
| 0.68 | `UnityEngine.EventSystems.EventTrigger.OnPointerClick` | `public virtual void OnPointerClick(PointerEventData eventData)` |
| 0.68 | `Valve.VR.Extras.SteamVR_LaserPointer.OnPointerClick` | `public virtual void OnPointerClick(PointerEventArgs e)` |
| 0.65 | `EmeraldAI.EmeraldAIEventsManager.ResumeFollowing` | `public void ResumeFollowing()` |
| 0.65 | `EmeraldAI.EmeraldAIEventsManager.ResumeMovement` | `public void ResumeMovement()` |
| 0.65 | `TriggerButton.onClick` | (UnityEvent field) |
| 0.63 | `DG.Tweening.DOTweenPath.DOPause` | `public override void DOPause()` |
| 0.63 | `DG.Tweening.DOTweenPath.DOTogglePause` | `public override void DOTogglePause()` |
| 0.63 | `TMPro.TMP_Dropdown.OnPointerClick` | `public virtual void OnPointerClick(PointerEventData eventData)` |
| 0.63 | `TMPro.TMP_InputField.OnControlClick` | `public void OnControlClick()` |
| 0.63 | `TMPro.TMP_InputField.OnPointerClick` | `public virtual void OnPointerClick(PointerEventData eventData)` |
| 0.63 | `UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause` | `public virtual void OnBehaviourPause(Playable playable, FrameData info)` |
| 0.63 | `UnityEngine.Timeline.TimeNotificationBehaviour.OnBehaviourPause` | `public override void OnBehaviourPause(Playable playable, FrameData info)` |
| 0.63 | `UnityEngine.UI.Button.OnPointerClick` | `public virtual void OnPointerClick(PointerEventData eventData)` |
| 0.63 | `UnityEngine.UI.Dropdown.OnPointerClick` | `public virtual void OnPointerClick(PointerEventData eventData)` |
| 0.63 | `UnityEngine.UI.InputField.OnPointerClick` | `public virtual void OnPointerClick(PointerEventData eventData)` |
| 0.63 | `UnityEngine.UI.Toggle.OnPointerClick` | `public virtual void OnPointerClick(PointerEventData eventData)` |
| 0.63 | `UnityEngine.UIElements.PanelEventHandler.OnPointerClick` | `public void OnPointerClick(PointerEventData eventData)` |
| 0.63 | `DG.Tweening.DOTweenModuleAudio.DOPause` | `public static int DOPause(AudioMixer target)` |
| 0.63 | `DG.Tweening.DOTweenModuleAudio.DOTogglePause` | `public static int DOTogglePause(AudioMixer target)` |
| 0.62 | `UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator.OnMenuCanceled` | `private void OnMenuCanceled(InputAction.CallbackContext context)` |
| 0.62 | `UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator.OnMenuPerformed` | `private void OnMenuPerformed(InputAction.CallbackContext context)` |
| 0.62 | `UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator.OnPrimary2DAxisClickCanceled` | `private void OnPrimary2DAxisClickCanceled(InputAction.CallbackContext context)` |
| 0.62 | `UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator.OnPrimary2DAxisClickPerformed` | `private void OnPrimary2DAxisClickPerformed(InputAction.CallbackContext context)` |
| 0.62 | `UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator.OnSecondary2DAxisClickCanceled` | `private void OnSecondary2DAxisClickCanceled(InputAction.CallbackContext context)` |
| 0.62 | `UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator.OnSecondary2DAxisClickPerformed` | `private void OnSecondary2DAxisClickPerformed(InputAction.CallbackContext context)` |
| 0.62 | `UnityEngine.XR.Interaction.Toolkit.UI.BodyUI.HandMenu.OnMenuHidden` | `private void OnMenuHidden()` |
| 0.62 | `UnityEngine.XR.Interaction.Toolkit.UI.BodyUI.HandMenu.OnMenuVisible` | `private void OnMenuVisible()` |
| 0.62 | `Valve.VR.InteractionSystem.UIElement.OnButtonClick` | `protected virtual void OnButtonClick()` |
| 0.60 | `FIMSpace.FOptimizing.Optimizer_Base.Gizmos_SelectLOD` | `public void Gizmos_SelectLOD(int lod)` |
| 0.60 | `Unity.XR.Oculus.OculusRestarter.PauseAndRestart` | `public void PauseAndRestart()` |
| 0.60 | `UnityEngine.XR.OpenXR.OpenXRRestarter.PauseAndRetryInitialization` | `public void PauseAndRetryInitialization()` |
| 0.60 | `UnityEngine.XR.OpenXR.OpenXRRestarter.PauseAndShutdownAndRestart` | `public void PauseAndShutdownAndRestart()` |
| 0.60 | `Valve.VR.InteractionSystem.SoundPlayOneshot.Pause` | `public void Pause()` |
| 0.60 | `Valve.VR.InteractionSystem.SoundPlayOneshot.UnPause` | `public void UnPause()` |
| 0.60 | `Valve.VR.SteamVR_Menu.HideMenu` | `public void HideMenu()` |
| 0.60 | `Valve.VR.SteamVR_Menu.ShowMenu` | `public void ShowMenu()` |
| 0.59 | `MainMenuButton.LoadMainMenu` | `private UniTask LoadMainMenu()` |
| 0.59 | `Store.UpdateSellPriceLabel` | `private void UpdateSellPriceLabel()` |
| 0.58 | `TMPro.TMP_ScrollbarEventHandler.OnSelect` | `public void OnSelect(BaseEventData eventData)` |
| 0.58 | `UnityEngine.EventSystems.EventTrigger.OnSelect` | `public virtual void OnSelect(BaseEventData eventData)` |
| 0.58 | `HurricaneVR.Framework.Core.Sockets.HVRSocketHoverMaterial.OnHoverEnter` | `public override void OnHoverEnter(HVRSocket socket, HVRGrabbable grabbable, bool isValid)` |
| 0.58 | `HurricaneVR.Framework.Core.Sockets.HVRSocketHoverMaterial.OnHoverExit` | `public override void OnHoverExit(HVRSocket socket, HVRGrabbable grabbable, bool isValid)` |
| ... | 440 more | |

