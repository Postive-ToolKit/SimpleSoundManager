# SimpleSoundManager
SimpleSoundManager은 유니티에서 손쉽게 사운드 에셋을 관리하고 사용하기 위해 만들어진 패키지입니다. SoundDB을 이용해 새로운 사운드를 추가하거나, 볼륨, 피치, 3D 사운드 여부 등을 설정할 수 있습니다.
해당 패키지는 [CategorizedDB](https://github.com/Postive-ToolKit/CategorizedDB) 패키지를 기반으로 제작되었으며 [CategorizedDB](https://github.com/Postive-ToolKit/CategorizedDB) 패키지를 먼저 설치해야 합니다.
## 목차
- [SimpleSoundManager](#simplesoundmanager)
  - [목차](#목차)
  - [Features](#features)
  - [Getting Started](#getting-started)
    - [SoundDB 생성](#sounddb-생성)
    - [SoundDB 에디터](#sounddb-에디터)
    - [SoundData 추가](#sounddata-추가)
    - [SoundData 값 변경](#sounddata-값-변경)
      - [2D 사운드와 3D 사운드](#2d-사운드와-3d-사운드)
      - [3D 사운드 설정](#3d-사운드-설정)
    - [SoundData 삭제](#sounddata-삭제)
    - [Sound 선택](#sound-선택)
    - [Sound 재생](#sound-재생)
    - [v2 사용법](#v2-사용법)
    - [효과와 재생 이벤트](#효과와-재생-이벤트)
    - [직접 효과 만들기](#직접-효과-만들기)
    - [업데이트](#업데이트)
  - [설치 방법](#설치-방법)
    - [Git URL](#git-url)
  - [마무리](#마무리)
## Features
- 사운드 관리
- 사운드 추가 및 수치 조정
- 사운드 카테고리 변경
## Getting Started
[유니티 패키지 매니저](#git-url)를 이용해 설치하는 방법을 설명합니다.

### SoundDB 생성
![image](https://github.com/user-attachments/assets/f792856b-9d35-4925-a8fa-155a4cab6cf2)

`Assets > Create > Data > SoundDB`를 선택해 `Assets/Resources/SoundDB.asset`을 만듭니다. 기본 사운드 매니저는 이 이름으로 데이터베이스를 불러옵니다.
### SoundDB 에디터
![image](https://github.com/user-attachments/assets/e4b94d4b-99ff-4448-9a2a-2ca358d28c2a)

SoundDB 에디터는 SimpleSoundManager의 데이터베이스를 관리하는 에디터입니다. SoundDB 에디터를 통해 사운드를 추가하거나 수정할 수 있습니다.

좌측에 TreeView를 통해 카테고리나 사운드 등을 선택할 수 있으며 우클릭을 통해 메뉴를 열어 사운드를 추가하거나 삭제하는 것이 가능합니다.

우측에 인스펙터에서 사운드가 속한 카테고리 혹은 사운드 데이터 및 설정 등을 변경할 수 있습니다.

### SoundData 추가
![image](https://github.com/user-attachments/assets/2d63fda4-58b2-4193-9b30-8c1465a6c9a9)

좌측 TreeView에서 우클릭을 통해 메뉴를 여는 것이 가능합니다. 메뉴 상단에는 현재 선택되어 있는 카테고리가 표시됩니다. 아무 카테고리도 선택되어 있지 않을 경우 Root 카테고리에 사운드를 추가하게 됩니다.

만일 특정 카테고리를 선택한 이후 Root 카테고리로 돌아가고 싶다면 TreeView에 더블클릭을 하면 됩니다.

### SoundData 값 변경
![image](https://github.com/user-attachments/assets/52e2ac77-6992-4a80-ad1c-c6e03c363ec4)

사운드 설정 상단에는 해당 사운드 데이터의 카테고리와 이름 등을 설정할 수 있는 공간이 있습니다. 해당 설정을 변경하는 것을 통해 에디터 상에 표시될 사운드의 경로를 정할 수 있습니다.

그 아래 `Sound Settings` 섹션에는 사운드의 볼륨, 피치, 2D 사운드 여부, 3D 사운드 여부 등을 설정할 수 있습니다.

설정 값들은 다음과 같습니다.
- `Mixer` : 해당 사운드의 볼륨을 조절할 믹서를 선택합니다.
- `Clips` : 해당 사운드의 클립을 선택합니다. 만일 1개 이상의 클립을 선택할 경우 랜덤으로 재생됩니다.
- `Spatial Blend` : 3D 사운드일 경우 3D 사운드의 정도를 조절합니다. 만약 0이면 2D 사운드, 1이면 3D 사운드가 됩니다. 값이 0 이상일 경우 3D 사운드 옵션이 활성화됩니다.
- `Volume`과 `Pitch`는 재생할 때 사용할 기본값입니다.
- 랜덤 범위와 재생 이벤트는 [효과 목록](#효과와-재생-이벤트)에서 설정합니다.

#### 2D 사운드와 3D 사운드
2D 사운드는 3D 사운드와 달리 사운드의 위치에 따라 볼륨이 변하지 않습니다. 3D 사운드는 사운드의 위치에 따라 볼륨이 변하며, `Spatial Blend` 값을 조절하여 2D 사운드와 3D 사운드의 비율을 조절할 수 있습니다.

만약 3D 사운드를 사용할 경우 `Spatial Blend` 값을 0 이상으로 설정하고, `Min Distance`와 `Max Distance`를 설정해야합니다. `Min Distance`는 사운드의 최소 거리, `Max Distance`는 사운드의 최대 거리를 나타냅니다. `Min Distance` 이상에서 `Max Distance` 이하의 거리에서 사운드가 재생됩니다.

#### 3D 사운드 설정
![image](https://github.com/user-attachments/assets/c22cef17-b1ad-421d-ac89-0d2014913300)

3D 사운드의 경우 아래와 같은 설정들이 활성화 되어 표시됩니다.
- `Min Distance` : 사운드의 최소 거리를 설정합니다.
- `Max Distance` : 사운드의 최대 거리를 설정합니다.

**그래프 프로퍼티**
- `Doppler Level` : 도플러 효과의 정도를 설정합니다.
- `Volume Rolloff` : 사운드의 볼륨이 변화하는 정도를 설정합니다.
- `Spatial Blend` : 3D 사운드의 정도를 설정합니다.
- `Reverb Zone Mix` : 리버브 존의 정도를 설정합니다.
### SoundData 삭제
![image](https://github.com/user-attachments/assets/0a52bcac-ab4d-4cf5-8d23-0b64d42eff43)

### Sound 선택
![image](https://github.com/user-attachments/assets/e7480efa-722e-4a56-9184-027df7a63b19)

삭제하고 싶은 사운드를 선택한 후 우클릭을 통해 `Delete`를 선택하면 해당 사운드가 삭제됩니다.

### Sound 재생
사운드 재생은 `SoundManager`를 통해 이루어집니다. `SoundManager`는 사운드를 재생하고 관리하는 클래스입니다. `SoundManager`를 통해 사운드를 재생하려면 다음과 같이 코드를 작성하면 됩니다.

```csharp
using Postive.SimpleSoundAssetManager.Runtime;
using Postive.SimpleSoundAssetManager.Runtime.Attributes;
using UnityEngine;
public class TestComponent : MonoBehaviour
{
    // The SoundSelector attribute is used to select a sound from the SoundDB database
    [SoundSelector] [SerializeField] private string _sound;
    // Start is called before the first frame update
    private void PlaySound() {
        // Play the sound by using the SoundManager
        SoundManager.PlaySound(_sound,transform.position);
    }
}
```
`SoundSelector` 어트리뷰트를 사용하여 사운드를 선택할 수 있습니다. `SoundManager.PlaySound`를 통해 사운드를 재생할 수 있습니다.

`SoundSelector`을 통해 사운드를 선택하면 GUID 정보를 가지고 데이터를 저장하기 때문에 사운드의 이름이 변경되거나 경로가 변경되어도 문제없이 사용할 수 있습니다.

`SoundManager.PlaySound` 함수에 SoundData의 GUID를 인자로 넘겨주면 해당 사운드가 재생됩니다.

`SoundManager.PlaySound` 함수의 경우 Vector3 혹은 Transform을 인자로 받을 수 있습니다. 만약 Vector3를 인자로 받을 경우 해당 위치에서 사운드가 재생되며, Transform을 인자로 받을 경우 해당 Transform의 위치에서 사운드가 재생됩니다.


### v2 사용법

SoundDB의 각 사운드에 `SoundChannel`을 지정합니다. BGM처럼 `Exclusive`가 켜진 채널은 새 사운드를 재생할 때 자동으로 크로스페이드합니다. 아래 키는 `[SoundSelector]`로 선택하며, 빗소리와 폭풍 소리는 독점 채널이 아닌 채널을 사용합니다.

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

`SoundManager.Suppress`와 `PushSystemMute`가 반환하는 핸들은 팝업을 닫거나 시스템 음소거를 끝낼 때 `Dispose()`로 해제합니다. `SoundHandle`은 풀에 있는 사운드를 제어하며, 소스가 반환되면 무효가 됩니다.

### 효과와 재생 이벤트

SoundDB에서 사운드를 선택하고 **Effects → Add Effect**를 엽니다. 체크박스로 효과를 켜고 끌 수 있습니다. **Up**, **Down**으로 순서를 바꾸거나 **Remove**로 삭제합니다. 재생할 때마다 위에서 아래로 각 효과의 난수를 한 번씩 뽑습니다. 루프가 도는 동안에는 같은 값을 유지합니다.

| 효과 | 모드 | 설정 예시 |
| --- | --- | --- |
| Random Pitch | Pitch | 기본값 1에 ±0.20을 설정하면 `AudioSource.pitch`가 0.80~1.20 사이에서 정해집니다. |
| Random Pitch | Semitones | 기본값 1에 ±12를 설정하면 위아래 한 옥타브인 0.50~2.00 범위가 됩니다. |
| Random Volume | Relative | 기본값 0.50에 ±0.20을 설정하면 볼륨이 0.40~0.60 사이에서 정해집니다. |
| Random Volume | Decibels | 기본값 0.50에 ±6 dB를 설정하면 볼륨이 약 0.25~1.00 사이에서 정해집니다. |

모드를 바꿔도 각 모드의 설정값은 유지됩니다. 미리보기는 해당 효과만 기본값에 적용한 범위입니다. 여러 효과를 쌓으면 앞선 효과의 결과가 다음 효과의 입력이 됩니다.

- 프로젝트 에셋에 있는 함수를 연결할 때는 사운드에 **Play Event**를 추가합니다.
- 씬 오브젝트에서 이벤트를 받을 때는 재생을 요청하는 `SoundPlayerComponent`의 **On Play**에 연결합니다.
- 코드에서 특정 요청만 받으려면 `PlayParams.OnPlay`를 지정합니다. 모든 재생 시작을 받으려면 초기화된 `SoundManager.Instance.System.Played`를 구독하고 비활성화할 때 구독을 해제합니다.

지연이 끝나고 소스가 재생을 시작하면 목록 순서대로 각 효과의 `OnPlay`를 호출한 다음 요청 콜백과 시스템 이벤트를 호출합니다. 시작 전에 취소되거나 거절된 요청, 독점 채널에서 기존 트랙을 그대로 쓰는 요청은 이벤트를 발생시키지 않습니다. 소스는 풀로 돌아가므로 재생을 제어할 때는 `SoundHandle`을 보관하고 `IsValid`를 확인하세요.

### 직접 효과 만들기

런타임 어셈블리에 직렬화 가능한 `SoundEffect` 하위 클래스를 만들고 인자 없는 공개 생성자를 둡니다. 메뉴 경로는 생략할 수 있습니다. 아래 예제는 **Add Effect → Game → Impact**에서 선택할 수 있습니다.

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

`OnBeforePlay`에서 이번 재생의 값을 조절합니다. `Apply`에서 소스의 설정을 바꿨다면 풀로 반환될 때 `Reset`에서 복구합니다. `Reset`은 적용 순서의 역순으로 실행됩니다. 여러 소리가 겹칠 때도 같은 효과 인스턴스를 공유하므로 각 재생의 상태를 효과 필드에 저장하지 마세요.

### 업데이트

먼저 SoundDB 에셋을 버전 관리에 저장해 두세요. 에디터에서 프로젝트를 열면 이전 데이터베이스를 데이터 버전 3으로 변환해 저장합니다. 1.0의 피치 범위는 피치 단위로, 볼륨 범위는 상대 비율로 옮깁니다. 2.0의 편차는 세미톤과 상대 비율 효과로 바뀌어 기존 효과 앞에 붙습니다. 이전 버전으로 돌아가려면 백업한 에셋을 복원하세요.

1.0에서 올릴 때는 `UseRandomVolume`, `VolumeRange`, `UseRandomPitch`, `PitchRange`를 참조하던 코드를 효과 목록을 사용하도록 수정하세요. 에디터에서 볼륨, 피치, 공간 설정을 바꿀 때는 직렬화된 프로퍼티를 사용합니다. `SoundPlayer.PlaySound`의 반환형은 `SoundHandle`로 변경됐습니다. 기존 `SoundManager.PlaySound`는 계속 풀의 `AudioSource`를 반환합니다.

## 설치 방법
패키지를 설치하기 전에 [CategorizedDB](https://github.com/Postive-ToolKit/CategorizedDB) 패키지를 먼저 설치해야 합니다.
### Git URL
패키지에 지정된 최소 Unity 버전은 2021.3입니다. Unity 패키지 매니저에서 다음 Git URL을 추가합니다.

`https://github.com/Postive-ToolKit/SimpleSoundManager.git`

![image](https://github.com/user-attachments/assets/c1a97d72-5be2-429f-89ac-0198418abf2d)

![image](https://github.com/user-attachments/assets/186f3c73-23e9-4c41-96c6-5256b43a234a)

## 마무리
위와 같은 방법으로 SimpleSoundManager을 설치하고 사용할 수 있습니다. SimpleSoundManager을 이용해 유니티에서 손쉽게 사운드를 관리하고 사용해보세요.
