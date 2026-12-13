# Astral Observatory | 우주 관측소

## 1. 프로젝트 개요

Astral Observatory는 밤하늘과 천체의 움직임을 감상할 수 있는 우주 관측소를 주제로 제작한 Unity 3D 그래픽스 프로젝트이다.

중간 프로젝트에서 구현한 나선 계단, 행성의 공전, 별자리를 기반으로 정상부에 천체 관측 공간을 구성하고, 주변 환경과 그래픽스 효과를 발전시켰다.

나선 계단을 따라 올라가면서 다양한 높이와 방향에서 천체를 감상할 수 있으며, 정상부에서는 유리 돔과 망원경을 통해 관측소의 분위기를 경험할 수 있도록 구성하였다.

남색과 보라색의 야간 환경을 바탕으로 황금색 금속 장식과 청백색 별빛을 사용하여 전체적인 색감에 통일성을 주었다.

### 개발 환경

- Unity 6000.3.23f1
- Universal Render Pipeline 17.3.0
- ProBuilder 6.1.4
- C#, HLSL, Shader Graph
- GitHub

### 실행 씬

`Assets/Final/AstralObservatory.unity`

---

## 2. 요구사항 점검표

| 구분 | 평가 항목 | 구현 대상 |
|---|---|---|
| 중간 | ① 기하 모델링 | 나선 계단 |
| 중간 | ④ 변환 | 행성 및 위성의 공전 |
| 중간 | ③ OpenGL 프로그래밍 | 실제 별자리 형태의 별과 연결선 |
| 기말 | 코드 메시 | 관측소 플랫폼 |
| 기말 | ProBuilder 메시 | 천체 망원경 |
| 기말 | ⑤ 조명 1 | Half Lambert 및 Rim Lighting |
| 기말 | ⑤ 조명 2 | Blinn-Phong 기반 금속 조명 |
| 기말 | ⑥ 곡면 메시 | 타원 반구 형태의 유리 돔 |
| 기말 | ⑥ 카메라 경로 | 곡선 기반 관측소 투어 |
| 심화 | 데칼 | 천체 좌표 문양 |
| 심화 | 반사 | 망원경, 유리 돔 및 혼천의 |
| 심화 | 포스트프로세싱 | 색 보정, 비네트, Bloom |

---

## 3. 중간 프로젝트 요구사항

### 3.1. 기하 모델링 — 나선 계단

나선 계단은 반복문을 이용하여 생성한 메시로, 관측소의 중심 구조물이자 플레이어의 이동 경로이다.

- 계단 개수: 90개
- 회전 반경: 5m
- 전체 회전 각도: 720°
- 계단 높이 간격: 0.2m
- 마지막 계단 높이: 17.8m

각 계단의 회전 각도와 높이를 순차적으로 증가시켜 나선형 구조를 형성한다.

기말 프로젝트에서는 계단과 관측소의 중심축을 일치시키고, 마지막 계단이 정상부 플랫폼의 개방부와 연결되도록 구조를 개선하였다.

### 3.2. 변환 — 행성 및 위성의 공전

관련 파일:

- `Assets/Final/ObservatoryOrbits.cs`
- `Assets/Mid/SolarSystemSpawner.cs`

행성과 위성의 위치를 이동 및 회전 변환을 이용하여 계산한다.

행성마다 서로 다른 공전 반경과 각속도를 적용하고, 위성에는 행성의 위치와 궤도 기울기를 반영한 변환을 추가한다.

행렬을 합성하여 천체의 상대적인 위치 관계와 공전 운동을 표현하였다.

기말 프로젝트에서는 행성의 움직임을 보다 여유롭게 감상할 수 있도록 공전 각속도를 기존의 절반으로 조정하였다. 또한 정상부 관측소 및 외곽 장식과 공전 궤도가 간섭하지 않도록 배치 범위를 고려하였다.

### 3.3. OpenGL 프로그래밍 — 별자리

관련 파일:

- `Assets/Final/SkyFigures.cs`

중간 프로젝트에서는 임의의 별 좌표를 설정하고 연결하여 별자리 형태를 표현하였다.

기말 프로젝트에서는 실제 별자리의 상대적인 별 배치와 연결 형태를 반영하여 천체 관측소라는 주제를 강화하였다.

구현한 별자리 및 별의 배열은 다음과 같다.

- 북두칠성(큰곰자리의 일부)
- 카시오페이아자리
- 오리온자리
- 백조자리
- 사자자리
- 전갈자리
- 쌍둥이자리
- 황소자리

별의 적경과 적위를 단위 방향 벡터로 변환하고, 각 별자리의 중심 접평면에 정사영한 뒤 동일한 비율로 확대하였다.

별자리 사이의 연결선은 기존 OpenGL 방식인 `GL.LINES`와 `GL.Vertex()`를 사용하여 표현한다.

총 91개의 별과 87개의 선분으로 구성되며, 별의 발광 재질을 공유하여 불필요한 재질 생성과 개별 광원 사용을 줄였다.

실제 별자리의 형태를 활용하되, 천구상의 절대적인 위치와 방향은 관측소의 공간 구성에 맞게 재배치하였다.

---

## 4. 기말 프로젝트 요구사항

### 4.1. 코드 메시 — 관측소 플랫폼

관련 강의: S17, S19

관련 파일:

- `ObservatoryPlatform.cs`
- `ObservatorySurface.cs`
- `Marble.mat`

정상부 관측 공간을 구성하는 다각형 플랫폼이다.

정점 좌표, 삼각형 인덱스, UV 좌표를 코드에서 계산하여 메시를 구성한다.

층마다 반지름을 0.18m씩 감소시켜 여러 단으로 이루어진 플랫폼의 측면을 표현하였다.

면별 정점을 분리하여 각진 모서리가 나타나도록 구성하였으며, 법선과 탄젠트를 재계산하여 텍스처 맵이 정상적으로 표현되도록 하였다.

기본 설정인 `segments = 12`에서 총 478개의 삼각형으로 구성된다.

Inspector에서 `segments` 값을 변경하면 플랫폼의 분할 개수와 형태를 변경할 수 있다.

#### 텍스처 맵

- Base Map: 대리석의 기본 색상과 무늬
- Normal Map: 표면의 세부적인 요철
- Occlusion Map: 홈과 굴곡 부분의 차폐 표현

동일한 별 문양 높이장을 기반으로 색상, 법선 방향 및 차폐 정보를 구성하였다.

#### 구조 개선

기존에는 계단 옆에 별도의 플랫폼과 연결 통로가 위치하였다.

기말 프로젝트에서는 플랫폼을 나선 계단의 중심축 위로 이동하고, 바닥 일부에 부채꼴 개방부를 구성하였다.

계단의 마지막 구간이 플랫폼 내부로 연결되며, 메시의 개방부와 MeshCollider의 형상이 일치하도록 처리하였다.

### 4.2. ProBuilder 메시 — 천체 망원경

관련 강의: S26 ProBuilder

관련 파일:

- `TelescopeMount.cs`
- `Editor/ObservatoryBuilder.cs`

관측소 내부의 주요 오브젝트인 천체 망원경은 ProBuilder의 면 편집 기능을 활용하여 구성하였다.

24면 원기둥을 기본 형태로 사용하며, 원기둥 끝부분의 면을 반복적으로 돌출시키고 정점의 위치와 반지름을 조정하여 망원경의 형태를 구성한다.

- 망원경 본체: Extrude 10회
- 망원경 받침: Extrude 5회
- 정점 이동을 통한 형태 조정
- 단일 ProBuilder 메시로 구성

여러 기본 도형을 단순히 겹치는 방식이 아니라 하나의 메시를 연속적으로 편집하여 본체와 받침을 연결하였다.

황동, 청동 및 렌즈 재질을 적용하여 고전적인 천체 관측 기구의 느낌을 표현하였다.

### 4.3. 조명 1 — Half Lambert와 Rim Lighting

관련 강의: S19, S20

관련 파일:

- `LunarStone.shader`
- `MoonlitStair.mat`

야간 환경에서도 계단의 형태와 표면 무늬가 구분될 수 있도록 Half Lambert 조명과 Rim Lighting을 결합하였다.

Half Lambert 계산에는 다음 식을 사용한다.

`Diffuse = (0.5 × dot(N, L) + 0.5)²`

- N: 표면 법선 벡터
- L: 광원의 방향 벡터

일반적인 Lambert 조명보다 어두운 면의 밝기 변화를 부드럽게 표현한다.

또한 시선 방향과 표면 법선 사이의 관계를 이용하여 가장자리의 빛을 계산한다.

`Rim = (1 - saturate(dot(N, V)))^p`

- V: 시선 방향 벡터
- p: 가장자리 빛의 집중도를 결정하는 지수

기존 조명 계산에 Half Lambert와 Rim Lighting을 결합하고 청색 계열의 음영을 적용하여 야간 관측소의 분위기를 표현하였다.

### 4.4. 조명 2 — Blinn-Phong 기반 금속 조명

관련 강의: S19, S20

관련 파일:

- `OrreryMetal.shader`
- `BeaconGold.mat`

외곽 별빛 기둥과 혼천의의 금속 표면에는 Blinn-Phong 기반 조명 계산을 적용하였다.

광원의 방향과 시선 방향을 합성하여 Half Vector를 구한다.

`H = normalize(L + V)`

표면 법선과 Half Vector의 내적을 이용하여 반사광의 강도를 계산한다.

`Specular = saturate(dot(N, H))^s`

- H: Half Vector
- N: 표면 법선
- s: 반사광의 집중도를 조절하는 지수

반사광에 입사광에 따른 감쇠와 황금색 자체 발광 표현을 결합하였다.

첫 번째 조명 셰이더가 확산광과 가장자리 빛을 중심으로 구성된 것과 달리, 두 번째 셰이더는 금속 표면의 집중된 하이라이트를 중심으로 구성하였다.

### 4.5. 곡면 메시 — 관측소 유리 돔

관련 강의: S23 곡면

관련 파일:

- `ObservatoryDome.cs`
- `ObservatorySurface.cs`

관측소의 지붕은 타원 반구 형태의 곡면 메시로 구성하였다.

각도를 이용하여 곡면 위의 정점 좌표를 계산하고, 인접한 정점을 삼각형으로 연결한다.

- 반지름: 5.65m
- 높이: 5m
- 수평 분할: 48
- 수직 분할: 16
- 개방 각도: 60°

전체 원형 영역 중 일부를 개방하여 관측소의 입구를 형성한다.

수업의 격자 기반 곡면 생성 방식을 타원 반구의 좌표 계산으로 변경하였으며, 곡면 위에 금색 경선과 위선을 배치하여 천체 관측소의 구조적 특징을 표현하였다.

#### 양방향 충돌 처리

돔의 유리 곡면은 두께가 없는 메시이므로 기존 MeshCollider에서 한쪽 방향으로만 충돌하는 문제가 발생하였다.

이를 해결하기 위해 시각적 메시와 별도의 충돌용 메시를 사용하고, 기존 삼각형의 정점 순서를 반대로 구성한 내부 충돌면을 추가하였다.

유리의 투명도와 기존 개방부를 유지하면서 안쪽과 바깥쪽의 충돌을 모두 처리하도록 수정하였다.

### 4.6. 카메라 경로 — 관측소 투어

관련 강의: S22 곡선

관련 파일:

- `ObservatoryTour.cs`
- `ObservatoryLabel.cs`

곡선 보간을 활용하여 관측소 주변을 자동으로 이동하는 카메라 경로를 구성하였다.

카메라의 위치뿐 아니라 바라보는 방향도 함께 보간하여 장면이 자연스럽게 전환되도록 하였다.

투어는 총 60초로 구성되며 다음과 같은 요소를 보여 준다.

- 외곽 혼천의와 반사 효과
- 나선 계단 및 행성 공전
- 별자리
- 천체 문양 데칼
- 정상부 플랫폼
- 유리 돔과 망원경
- 관측소 전체 전경

기존 장면의 카메라를 재사용하며, 투어가 종료되면 플레이어의 자유 이동 상태로 복귀하도록 구성하였다.

---

## 5. 심화 그래픽스 기법

### 5.1. 데칼 — Celestial Dial

관련 강의: S25 반사, 데칼, 레이마칭

관련 에셋:

- `CelestialDial.shadergraph`
- Celestial Dial 전용 텍스처 및 재질

천체 좌표판을 모티브로 한 문양을 지면에 투영하였다.

512 × 512 크기의 RGBA 텍스처에 별자리와 120개의 방사형 눈금을 구성하고, Shader Graph에서 텍스처의 RGB와 Alpha 값을 데칼의 색상 및 투명도에 연결하였다.

URP Decal Projector를 사용하여 5.8 × 5.8m 범위의 지면에 문양을 투영한다.

기존 수업의 데칼 재질을 그대로 사용하는 대신 관측소의 천체 관측 콘셉트에 맞는 새로운 문양과 투영 범위를 사용하였다.

### 5.2. 반사 — Reflection Probe

관련 강의: S25 반사, 데칼, 레이마칭

관련 파일:

- `SummitReflection.cs`
- `ArmillaryArray.cs`
- `SilverMirror.mat`

관측소 정상부와 외곽 혼천의에 Reflection Probe를 배치하여 주변 환경이 매끄러운 표면에 반영되도록 구성하였다.

#### 정상부 반사

망원경의 황동 재질과 유리 돔을 주요 반사 대상으로 설정하였다.

- Reflection Probe 범위: 15 × 9 × 15m
- 해상도: 256
- HDR 및 Box Projection 적용
- 황동 재질 Metallic: 0.78
- 황동 재질 Smoothness: 0.84

#### 외곽 혼천의 반사

정상부의 반사만으로는 효과가 충분히 드러나지 않아 외곽 혼천의의 중심에 은색 반사 구체를 배치하였다.

- 반사 구체 개수: 4개
- 구체 지름: 1.86m
- Metallic: 1.0
- Smoothness: 0.98
- Emission: 비활성화
- 지상 Reflection Probe 범위: 6 × 6 × 6m
- 해상도: 256 또는 512

구체의 높은 금속도와 매끄러움을 이용하여 주변 별빛 기둥, 관측소 및 지면의 환경 반사를 강조하였다.

자기 자신이 반사되는 현상을 방지하기 위해 반사 구체와 회전 고리를 지상 Probe의 캡처 대상에서 제외하였다.

성능을 고려하여 실행 초기에 각 Reflection Probe가 환경을 순차적으로 캡처하도록 구성하였다. 매 프레임 갱신하는 실시간 반사 방식은 사용하지 않았다.

### 5.3. 포스트프로세싱

관련 강의: S28 Post Processing

관련 에셋:

- `AstralNight.asset`

관측소 전용 Volume Profile을 구성하여 야간 환경의 색감과 발광 효과를 조정하였다.

| 효과 | 설정 |
|---|---|
| Tonemapping | ACES |
| Post Exposure | -0.1 |
| Contrast | +7 |
| Saturation | +4 |
| Color Filter | 청색 계열 |
| Vignette | 0.19 |
| Bloom Threshold | 1.08 |
| Bloom Intensity | 0.56 |

Color Adjustments를 이용하여 남색 계열의 환경과 황금색 금속 장식이 조화를 이루도록 설정하였다.

Vignette를 약하게 적용하여 관측소 중심으로 시선을 유도하고, Bloom으로 별빛과 촛불 및 발광 장식 주변의 부드러운 빛 번짐을 표현하였다.

---

## 6. 디자인 및 세부 표현

### 6.1. 외곽 별빛 기둥

관련 파일: `StarBeaconPillars.cs`

관측소 주변에 총 12개의 별빛 기둥을 원형으로 배치하였다.

기둥에는 황금색 금속 장식, 청백색 발광 수정 및 상단 원형 장식을 적용하였다.

삼각함수를 이용하여 일정한 간격으로 배치하고, 여러 기둥과 장식을 하나의 메시로 구성하여 불필요한 오브젝트 생성을 줄였다.

### 6.2. 혼천의

관련 파일: `ArmillaryArray.cs`

천체의 움직임을 관측하는 전통적인 천문 기구인 혼천의를 모티브로 외곽 조형물을 구성하였다.

반경 22m 위치에 혼천의 4개를 대칭적으로 배치하고, 서로 다른 축으로 회전하는 고리를 이용하여 움직임을 표현하였다.

고리는 토러스 메시를 공유하며, 중심부의 은색 반사 구체를 통해 주변 환경을 감상할 수 있도록 구성하였다.

기존 행성과 위성의 최대 공전 범위를 고려하여 외곽 장식이 궤도 안쪽을 침범하지 않도록 배치하였다.

### 6.3. 촛불 및 식생

관련 파일:

- `NightGarden.cs`
- `Wick.shader`
- `Meadow.shader`

기존 촛불의 배치를 유지하면서 촛농, 심지 및 불꽃의 세부적인 형태를 발전시켰다.

불꽃에는 시간에 따른 형태 변화와 알파 블렌딩을 적용하였다. 개별 촛불마다 광원을 생성하는 대신 제한된 수의 광원을 사용하여 성능을 고려하였다.

지면에는 입체적인 잔디와 작은 발광 꽃을 배치하였다.

잔디의 위치에 따라 서로 다른 바람 변화를 적용하여 정적인 환경에 자연스러운 움직임을 추가하였다.

식생은 관측소 주변의 제한된 영역에 배치하고, 이동 경로와 천체 장식을 가리지 않도록 구성하였다.

### 6.4. 밤하늘 및 지면

관련 파일:

- `AstralSky.shader`
- `AstralSky.mat`
- `NightMeadow.mat`

방향 기반 별빛 표현을 이용하여 남색 계열의 밤하늘을 구성하였다.

넓은 지면과 안개 효과를 조합하여 지면의 경계가 쉽게 노출되지 않도록 하였다.

- 지면 크기: 1km
- 안개 시작 거리: 40m
- 안개 종료 거리: 150m
- 카메라 Far Clip Plane: 300m

지면의 경계가 드러나 장면의 몰입감을 떨어뜨리는 문제를 방지하기 위해 지면 크기와 카메라의 이동 및 렌더링 범위를 함께 고려하였다.

---

## 7. 피드백 및 개선 사항

중간 프로젝트의 구성과 갤러리워크 피드백을 바탕으로 다음과 같은 부분을 발전시켰다.

| 개선 항목 | 반영 내용 |
|---|---|
| 관측소 구조 | 나선 계단과 돔의 수직 중심축 일치 |
| 이동 동선 | 플랫폼 개방부와 마지막 계단 연결 |
| 중심 오브젝트 | 돔과 망원경의 크기 확대 |
| 외곽 공간 | 별빛 기둥과 혼천의 추가 |
| 지면 경계 | 지면 확대, 안개 및 카메라 거리 조정 |
| 천체 움직임 | 행성 공전 속도 감소 |
| 별자리 | 실제 별자리 형태 적용 |
| 촛불 | 촛농, 심지, 불꽃 및 밝기 표현 개선 |
| 주변 환경 | 입체 잔디와 발광 꽃 추가 |
| 야간 조명 | 별도의 조명 셰이더 2종과 후처리 적용 |
| 반사 가시성 | 외곽 혼천의에 반사 구체 추가 |
| 충돌 처리 | 유리 돔의 양방향 충돌 처리 |

전체적인 형태와 색감이 하나의 관측소 콘셉트로 연결되도록 구성하였으며, 기존 천체의 움직임을 보존하면서 주변 환경의 시각적 완성도를 높이는 방향으로 발전시켰다.

---

## 8. 실행 및 조작 방법

1. Unity에서 `Assets/Final/AstralObservatory.unity`를 연다.
2. Play 버튼을 눌러 실행한다.
3. 자유 이동을 통해 관측소 주변과 내부를 감상한다.
4. C 키를 이용하여 자동 카메라 투어를 실행하거나 중단한다.
5. L 키를 이용하여 평가 대상의 이름표를 표시하거나 숨긴다.

자동 투어의 처음 30초는 평가 항목의 확인 구간으로 구성하였다.

L 키로 이름표를 활성화한 뒤 C 키를 누르면 평가 대상이 순차적으로 표시된다. 이후 이름표가 없는 상태에서 관측소의 전체적인 모습을 감상할 수 있다.

---

## 9. 참고 자료 및 출처

### 외부 이미지 및 텍스처 출처

중간 프로젝트에서 사용한 일부 외부 이미지 텍스처를 기말 프로젝트에서도 재사용하였다.

| 파일명 | 사용처 | 이미지명 및 출처 |
|---|---|---|
| images.jpeg | 나선 계단 표면 | [Shutterstock – Cool Black Stone Background](https://www.shutterstock.com/ko/image-illustration/image-cool-black-stone-background-114633040), 이미지 ID: 114633040 |
| planet3.jpeg | 행성 표면 | [whothflukeisUranus – Planet X Texture V2, DeviantArt](https://www.deviantart.com/whothflukeisuranus/art/Planet-X-Texture-V2-1140513499) |
| planet2.jpg | 행성 표면 | [NASA/JPL – Embedded Moons Sculpt Saturn's Rings (PIA23167)](https://www.jpl.nasa.gov/images/pia23167-embedded-moons-sculpt-saturns-rings/) |
| earth.jpeg | 행성 표면 | [NASA Blue Marble – Land Shallow Topo 2048, Wikimedia Commons](https://commons.wikimedia.org/wiki/File:Land_shallow_topo_2048.jpg) |
| Plane_Ground02.png | 지면 | 수업 제공 Pavilion 에셋, Assets/ThirdParty/Pavilion/Textures/Plane_Ground02.png |

#### 제작자 및 저작권 정보

- Cool Black Stone Background: Shutterstock, 이미지 ID 114633040.
- Planet X Texture V2: whothflukeisUranus, DeviantArt.
- Embedded Moons Sculpt Saturn's Rings: NASA/JPL-Caltech/Space Science Institute. 2019년 6월 13일 공개.
- Land Shallow Topo 2048: Reto Stöckli, Robert Simmon 및 NASA GSFC 연구진. 2002년 2월 11일 공개. Public Domain.
- Plane_Ground02.png: 수업 프로젝트에 포함된 Pavilion 외부 에셋의 텍스처 재사용.

위 이미지는 외부 텍스처로 사용하였으며 직접 제작한 이미지로 분류하지 않는다. 외부 이미지 텍스처와 별개로 오브젝트의 메시 생성, 변환, 조명 계산 및 그래픽스 효과를 구현하였다.

### 9.1. 강의자료

- S17: 메시 모델링
- S19–S20: 재질 및 조명 관련 기법
- S22: 곡선
- S23: 곡면
- S24: 알파 블렌딩
- S25: 반사, 데칼, 레이마칭
- S26: ProBuilder
- S28: Post Processing
- CG 기말 프로젝트 안내

수업에서 배운 메시 생성, 조명 계산, 곡선 및 곡면 구성, 반사와 후처리 기법을 프로젝트의 주제에 맞게 응용하였다.

이름표는 기말 안내문의 표시 형식과 조작 요구사항을 참고하여 구성하였다.

### 9.2. 별자리 참고 데이터

- [Olaf Frohn — D3-Celestial](https://github.com/ofrohn/d3-celestial)
- [별자리 좌표 및 연결 데이터](https://github.com/ofrohn/d3-celestial/blob/7e720a3de062059d4c5400a379146a601d9010e0/data/constellations.lines.json)
- [International Astronomical Union — Constellations](https://www.iau.org/public/themes/constellations/)

별자리의 좌표 및 연결 정보를 참고하였으며, 해당 데이터를 관측소의 공간에 맞게 변환하였다.

외부 별자리 모델이나 렌더링 코드를 가져오는 대신 기존 GL 기반 렌더링 방식에 좌표 및 연결 정보를 적용하였다.

### 9.3. AI 활용

ChatGPT 및 Codex를 프로젝트 구현 과정에서 활용하였다.

주요 활용 범위는 C# 스크립트와 HLSL 셰이더 작성 및 수정, 메시 생성 로직, 절차적 텍스처, Shader Graph 및 씬 구성, 별자리 데이터 변환, Reflection Probe 설정과 코드 검토 및 오류 분석이다.

프로젝트의 콘셉트와 전체적인 디자인 방향, 관측소의 구조, 배치 및 개선 요구사항은 직접 결정하였다. Unity 실행 결과를 확인하면서 구조와 시각적 표현을 검토하였으며, 망원경 Collider 오류와 유리 돔의 양방향 충돌 문제에 대한 코드 수정 및 GitHub 반영도 진행하였다.

### 9.4. 별자리 데이터 라이선스

Copyright (c) 2015, Olaf Frohn  
All rights reserved.

Redistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met:

1. Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer.

2. Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution.

3. Neither the name of the copyright holder nor the names of its contributors may be used to endorse or promote products derived from this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

---

## 10. 검증 및 관리

구현 과정에서 Unity 실행 결과를 확인하고 관측소의 구조와 배치 및 충돌 문제를 수정하였다.

프로젝트 파일의 GUID, 씬 내부 참조, 메시 생성 수치, Shader Graph 연결, 별자리 좌표 및 카메라 경로에 대한 정적 검토도 진행하였다.

최종 제출 전에는 다음 사항을 Unity에서 확인한다.

- 메시 및 재질의 정상 표시
- 계단과 관측소 내부의 이동 가능 여부
- 유리 돔의 양방향 충돌
- 조명 셰이더 및 데칼의 정상 표시
- Reflection Probe의 환경 반사
- 자동 카메라 경로 및 이름표 동작
- Console 오류 및 에셋 참조 누락 여부
- GitHub 프로젝트 파일 및 meta 파일 반영 여부

프로젝트의 씬, 스크립트, 셰이더 및 관련 에셋은 GitHub를 통해 관리한다.
