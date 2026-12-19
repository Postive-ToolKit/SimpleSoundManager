# SimpleSoundManager

SimpleSoundManager is a Unity package designed for easy management and usage of sound assets. 
With the help of SoundDB, you can add new sounds, adjust volume, pitch, 3D sound settings, and more.

This package is based on the [CategorizedDB](https://github.com/Postive-ToolKit/CategorizedDB) package. 
Please install [CategorizedDB](https://github.com/Postive-ToolKit/CategorizedDB) first.

## Table of Contents
- [SimpleSoundManager](#simplesoundmanager)
  - [Table of Contents](#table-of-contents)
  - [Other Languages](#other-languages)
  - [Features](#features)
  - [Getting Started](#getting-started)
    - [Creating SoundDB](#creating-sounddb)
    - [SoundDB Editor](#sounddb-editor)
    - [Adding SoundData](#adding-sounddata)
    - [Modifying SoundData Values](#modifying-sounddata-values)
      - [Settings Overview:](#settings-overview)
      - [2D and 3D Sound](#2d-and-3d-sound)
      - [3D Sound Settings](#3d-sound-settings)
    - [Deleting SoundData](#deleting-sounddata)
    - [Selecting Sound](#selecting-sound)
    - [Playing Sound](#playing-sound)
    - [v2 usage](#v2-usage)
    - [Effects and playback events](#effects-and-playback-events)
    - [Custom effects](#custom-effects)
    - [Upgrading](#upgrading)
  - [Installation](#installation)
    - [Using Git URL](#using-git-url)
  - [Conclusion](#conclusion)
## Other Languages
- [한국어](Doc/README-kr.md)
## Features
- Manage sounds
- Add and modify sound properties
- Change sound categories

## Getting Started
Here’s how to install using the [Unity Package Manager](#using-git-url).

### Creating SoundDB
![image](https://github.com/user-attachments/assets/f792856b-9d35-4925-a8fa-155a4cab6cf2)

Use `Assets > Create > Data > SoundDB` to create `Assets/Resources/SoundDB.asset`. The default sound manager loads this database by name.

### SoundDB Editor
![image](https://github.com/user-attachments/assets/e4b94d4b-99ff-4448-9a2a-2ca358d28c2a)

The SoundDB Editor is used to manage the database of SimpleSoundManager. Using the editor, you can add or edit sounds.

- The left TreeView allows selecting categories or sounds, and you can open a context menu with a right-click to add or delete sounds.
- The right Inspector lets you modify the selected category or sound data and settings.

### Adding SoundData
![image](https://github.com/user-attachments/assets/2d63fda4-58b2-4193-9b30-8c1465a6c9a9)

You can open the context menu in the left TreeView by right-clicking. The currently selected category is shown at the top of the menu. If no category is selected, sounds will be added to the Root category.

To return to the Root category after selecting a specific category, double-click in the TreeView.

### Modifying SoundData Values
![image](https://github.com/user-attachments/assets/52e2ac77-6992-4a80-ad1c-c6e03c363ec4)

At the top of the sound settings, you can set the category and name of the SoundData. These settings determine the path displayed in the editor.

The `Sound Settings` section below allows you to configure the volume, pitch, and whether the sound is 2D or 3D.

#### Settings Overview:
- `Mixer`: Select the mixer to adjust the volume of the sound.
- `Clips`: Choose sound clips to play. If more than one is selected, one is played randomly.
- `Spatial Blend`: Adjust the blend between 2D and 3D sound. 0 means 2D, and 1 means 3D. Enabling 3D sound activates additional options.
- `Volume` and `Pitch` set the base values for playback.
- Configure random ranges and start events in the [effects list](#effects-and-playback-events).

#### 2D and 3D Sound
2D sounds are unaffected by position, while 3D sounds vary with distance. Adjust the `Spatial Blend` to configure the ratio of 2D to 3D sound.

For 3D sound, set the `Spatial Blend` to a value above 0 and configure `Min Distance` and `Max Distance`. These determine the effective range of the sound.

#### 3D Sound Settings
![image](https://github.com/user-attachments/assets/c22cef17-b1ad-421d-ac89-0d2014913300)

When using 3D sound, additional settings appear:
- `Min Distance`: Set the minimum distance for the sound.
- `Max Distance`: Set the maximum distance for the sound.

**Graph Properties:**
- `Doppler Level`: Adjust the Doppler effect.
- `Volume Rolloff`: Configure volume attenuation over distance.
- `Spatial Blend`: Control the extent of 3D sound.
- `Reverb Zone Mix`: Adjust the effect of reverb zones.

### Deleting SoundData
![image](https://github.com/user-attachments/assets/0a52bcac-ab4d-4cf5-8d23-0b64d42eff43)

Select the sound you want to delete, right-click, and choose `Delete` from the menu.

### Selecting Sound
![image](https://github.com/user-attachments/assets/e7480efa-722e-4a56-9184-027df7a63b19)

### Playing Sound
Sound playback is managed via the `SoundManager` class. Use the following code to play sounds:

```csharp
using Postive.SimpleSoundAssetManager.Runtime;
using Postive.SimpleSoundAssetManager.Runtime.Attributes;
using UnityEngine;
public class TestComponent : MonoBehaviour
{
    [SoundSelector] [SerializeField] private string _sound;

    private void PlaySound() {
        SoundManager.PlaySound(_sound, transform.position);
    }
}
```

- Use the `SoundSelector` attribute to choose a sound from the SoundDB.
- `SoundManager.PlaySound` plays the sound using its GUID.

You can pass a `Vector3` or `Transform` to specify the playback position.


### v2 usage

Assign a `SoundChannel` to each sound in SoundDB. An exclusive channel, such as BGM, cross-fades automatically. The keys below are selected with `[SoundSelector]`; the ambience sounds use a non-exclusive channel.

```csharp
using System;
using Postive.SimpleSoundAssetManager.Runtime;
using Postive.SimpleSoundAssetManager.Runtime.Attributes;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

public sealed class V2SoundExample : MonoBehaviour
{
    [SerializeField] private SoundChannel _bgmChannel;
    [SerializeField] private SuppressPreset _popupPreset;
    [SoundSelector] [SerializeField] private string _lobbyBgm;
    [SoundSelector] [SerializeField] private string _bossBgm;
    [SoundSelector] [SerializeField] private string _rain;
    [SoundSelector] [SerializeField] private string _storm;

    private SoundHandle _ambience;
    private IDisposable _suppression;
    private IDisposable _systemMute;

    public void StartLobbyMusic() => SoundManager.Play(_lobbyBgm);

    public void StartBossMusic() => SoundManager.Play(_bossBgm, new PlayParams
    {
        CrossFade = new CrossFadeOptions { Duration = 0.3f, Curve = FadeCurveType.EqualPower }
    });

    public void StopMusic() => SoundManager.StopChannel(_bgmChannel, 1f);

    public void StartRain() => _ambience = SoundManager.Play(_rain);

    public void StartStorm() => _ambience = _ambience.CrossFadeTo(_storm,
        new CrossFadeOptions { Duration = 2f, Curve = FadeCurveType.EqualPower });

    public void OpenPopup() => _suppression = SoundManager.Suppress(_popupPreset);

    public void ClosePopup()
    {
        _suppression?.Dispose();
        _suppression = null;
    }

    public void SetBgmPreferences(float volume01, bool muted)
    {
        SoundManager.SetVolume(_bgmChannel, volume01);
        SoundManager.SetMuted(_bgmChannel, muted, 0.2f);
    }

    public void BeginSystemMute() => _systemMute = SoundManager.PushSystemMute(SoundManager.MasterChannel);

    public void EndSystemMute()
    {
        _systemMute?.Dispose();
        _systemMute = null;
    }

    private void OnDisable()
    {
        ClosePopup();
        EndSystemMute();
    }
}
```

`SoundManager.Suppress` and `PushSystemMute` return disposable handles. Dispose them when the popup closes or the system mute ends. `SoundHandle` controls a pooled voice and becomes invalid after that voice is released.

### Effects and playback events

Select a sound in SoundDB, then choose **Effects → Add Effect**. The checkbox enables an effect for new plays. Use **Up**, **Down**, and **Remove** to edit the list. Each enabled random effect samples once per play in list order. A loop keeps its values until it restarts.

| Effect | Mode | Example |
| --- | --- | --- |
| Random Pitch | Pitch | Base 1 with ±0.20 gives 0.80–1.20 in `AudioSource.pitch` units. |
| Random Pitch | Semitones | Base 1 with ±12 gives 0.50–2.00, one octave either way. |
| Random Volume | Relative | Base 0.50 with ±0.20 gives 0.40–0.60. |
| Random Volume | Decibels | Base 0.50 with ±6 dB gives about 0.25–1.00. |

Each mode remembers its own amount. The preview shows that effect alone at the base value. Stacking effects changes the input to the next one.

Add **Play Event** to a sound to connect a persistent asset listener. For scene objects, bind **On Play** on the `SoundPlayerComponent` that starts playback. C# callers can set `PlayParams.OnPlay` for one request, or subscribe to `SoundManager.Instance.System.Played` for all starts on an initialized system. Unsubscribe when the listener is disabled.

The effects' `OnPlay` hooks run in list order when the source starts after any delay, followed by the request callback and the system event. A cancelled delay, a rejected request, or reuse of an exclusive track produces no new start. Keep the `SoundHandle` for control and check `IsValid` before using its pooled source.

### Custom effects

Create a serializable `SoundEffect` in a runtime assembly with a public parameterless constructor. The optional menu path adds this example under **Add Effect → Game → Impact**.

```csharp
using System;
using Postive.SimpleSoundAssetManager.Runtime.Attributes;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

[Serializable, SoundEffectMenu("Game/Impact")]
public sealed class ImpactEffect : SoundEffect
{
    [SerializeField, Range(0f, 1f)] private float _gain = 0.8f;

    public override void OnBeforePlay(ref VoiceStartParams start) => start.Volume *= _gain;

    public override void OnPlay(SoundHandle handle)
    {
        Debug.Log($"Started {handle.Key} at pitch {handle.Source.pitch}");
    }
}
```

`OnBeforePlay` changes the parameters for this play. Use `Apply` for source settings and undo them in `Reset` when the source returns to the pool. Resets run in reverse order. Overlapping plays share an effect instance, so keep per-play state off the effect itself.

### Upgrading

Back up your SoundDB assets in source control first. Opening the project in the editor upgrades and saves older databases to data version 3. Version 1 pitch ranges become linear offsets and volume ranges become relative offsets. Version 2.0 variances become semitone and relative effects ahead of existing effects. Restore the backup if you downgrade.

When upgrading from 1.0, replace `UseRandomVolume`, `VolumeRange`, `UseRandomPitch`, and `PitchRange` with the effect list. Use serialized properties for editor changes to volume, pitch, or spatial blend. `SoundPlayer.PlaySound` now returns a `SoundHandle`. The existing `SoundManager.PlaySound` overloads still return a pooled `AudioSource`.

## Installation
Before installing, ensure you’ve already installed [CategorizedDB](https://github.com/Postive-ToolKit/CategorizedDB).

### Using Git URL
The package declares Unity 2021.3 as its minimum version. Add this Git URL in Unity Package Manager.

`https://github.com/Postive-ToolKit/SimpleSoundManager.git`

![image](https://github.com/user-attachments/assets/c1a97d72-5be2-429f-89ac-0198418abf2d)

![image](https://github.com/user-attachments/assets/186f3c73-23e9-4c41-96c6-5256b43a234a)

## Conclusion
Follow the steps above to install and use SimpleSoundManager. Simplify sound management and usage in Unity with SimpleSoundManager!
