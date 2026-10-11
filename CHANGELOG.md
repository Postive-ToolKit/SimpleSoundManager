# Changelog

## 2.0.0
- Channels (`SoundChannel`) with mixer group, exposed volume parameter, persisted volume and mute.
- Exclusive channels cross-fade automatically; `SoundHandle.CrossFadeTo` for other channels.
- `SuppressPreset` and `SoundManager.Suppress` for event-driven ducking.
- User mute and ref-counted system mute.
- Base volume/pitch with centered random variance (v1 random ranges migrate automatically).
- Per-sound effect list (`SoundEffect`), 9 built-in effects.
- Pool with prewarm, cap, voice stealing, MaxInstances and Cooldown; voices are no longer parented to targets.
- Breaking: `SoundData.UseRandomVolume/VolumeRange/UseRandomPitch/PitchRange` were removed; `SoundPlayer.PlaySound` now returns `SoundHandle`.
