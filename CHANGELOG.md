# Changelog

## 2.1.0
- Add **Random Pitch**, **Random Volume**, and **Play Event** from the SoundData dropdown. Enable, reorder, or remove effects independently. The inspector shows each random range at the base value.
- Choose linear pitch offsets or semitones, and relative volume offsets or decibels. Each voice samples once before playback.
- Extend `SoundEffect` with `OnPlay(SoundHandle)`. An optional `[SoundEffectMenu]` path organizes custom effects. The inspector discovers serializable runtime subclasses automatically.
- Listen for starts with `SoundPlayerComponent.OnPlay`, `PlayParams.OnPlay`, or `SoundSystem.Played`. Waiting voices trigger at start. Cancelled requests and reused exclusive voices skip the notification.
- SoundData schema 3 migrates v1 ranges and v2 variances into effects. Existing filters, timing effects, and clip references stay in place. See the [upgrade notes](README.md#upgrading).

## 2.0.0
- Channels (`SoundChannel`) with mixer group, exposed volume parameter, persisted volume and mute.
- Exclusive channels cross-fade automatically; `SoundHandle.CrossFadeTo` for other channels.
- `SuppressPreset` and `SoundManager.Suppress` for event-driven ducking.
- User mute and ref-counted system mute.
- Base volume/pitch with centered random variance (v1 random ranges migrate automatically).
- Per-sound effect list (`SoundEffect`), 9 built-in effects.
- Pool with prewarm, cap, voice stealing, MaxInstances and Cooldown; voices are no longer parented to targets.
- Breaking: `SoundData.UseRandomVolume/VolumeRange/UseRandomPitch/PitchRange` were removed; `SoundPlayer.PlaySound` now returns `SoundHandle`.
