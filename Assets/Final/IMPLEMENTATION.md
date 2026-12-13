# Astral Observatory · Phase 1

Unity 6000.3.23f1 / URP 17.3.0 / ProBuilder 6.1.4. 기준 커밋 073afd0. CG_기말안내.pdf의 코드 메시, ProBuilder, 별도 곡면 항목을 대상으로 구현했다.

- AstralObservatory.unity — MidProject 복사본. 원본 계단·촛불·별자리·이동 및 행성 재질을 유지했다. 시작 위치를 계단 입구로 이동했다. ObservatoryOrbits.cs는 파일명과 클래스명이 다른 Mid/SolarSystemSpawner.cs의 SpiralSolarSystem을 상속해 행렬 계산을 재사용한다. 플랫폼과 궤도 간섭을 줄이기 위해 빨강·노랑의 수직 상한을 각각 15m, 14m로 조정했다.
- C-743 — 89 × 0.2 = 17.8m인 마지막 단에서 SummitBridge를 건너 서쪽 입구로 진입한다. 플랫폼 중심은 (10.65, 17.8, -0.34)이다.
- S17·S19 — ObservatorySurface.cs, ObservatoryPlatform.cs. 층마다 반지름을 0.18m씩 줄여 면을 분리하고 측면·턱·상하판 UV를 만든다. 기본 12각형 144삼각형. Marble.mat의 Stone, Relief, Cavity PNG는 동일한 별 문양 높이장에서 색, 기울기 법선, 홈의 차폐를 계산했다.
- S23 — ObservatoryDome.cs. S23Workshop의 격자 보간을 타원 반구 좌표로 바꾸고 300도만 연결했다. 단일 극점과 금색 경선·위선, Glass 및 Brass 재질을 사용한다.
- S26 — TelescopeMount.cs, Editor/ObservatoryBuilder.cs. S26Builder의 면 편집 방식을 응용했다. 24면 원기둥 끝 전체를 10회 돌출하고 반지름을 조정한다. 같은 메시의 하단 면을 5회 돌출해 받침을 만든다. Brass, Bronze, Lens 재질을 쓴다.
- AI 사용 — ChatGPT Codex가 씬 구성, C# 및 절차적 텍스처·재질 작성과 정적 검사를 수행했다. 신규 외부 에셋 없음. ProBuilder 6.1.4 소스는 API 대조에만 사용했다.

## 확인 상태

씬 YAML·내부 참조, 신규 GUID, 메시 수식의 별도 수치 검사를 수행했다. Unity 실행 환경이 없어 컴파일, 맵 표시, 물리 이동과 ProBuilder 결과는 미확인이다. 플랫폼·돔은 편집 및 실행 시 재생성된다. Final 씬을 열고 편집 모드에서 Tools → Astral → Build Phase 1을 실행하면 PB_Telescope를 생성하고 씬을 저장한다. 기존 본체가 있으면 유지한다. 저장 전에도 Play 시 임시 생성한다. 생성 후 Console, 망원경 단일 메시, segments 변경과 정상 진입을 확인한다. Phase 2·3은 아직 진행하지 않았다.

## Phase 2 · 구도와 외곽 장식

- AstralObservatory.unity (30652a7 기반) — C-743. 계단 Y축 −4°로 마지막 단 중앙을 +X에 정렬했다. 브리지 2.08 × 1.65m, 정상 중심 (12.35, 17.8, 0), 플랫폼 반경 6.55m, 돔 반경 5.65m·높이 5m. S23 곡면과 S26 ProBuilder 메시를 유지했다. TelescopeMount를 (1.50, 1.32, 1.35)로 조정하고 받침의 0.115m 틈을 없앴다.
- StarBeaconPillars.cs + StarIce.mat — 삼각함수로 반경 22m에 12개 기둥, 금색 후광, 발광 수정과 바닥 눈금을 한 메시로 생성한다. 추가 광원 없음. 가장 안쪽 눈금 20.84m, 위성 포함 반경 15.65m.
- C-578/C-766, C-652/C-504 일부 — AstralSky.shader/.mat의 방향 기반 별과 남색 하늘, NightMeadow.mat의 Mid 지면 텍스처 재사용. 1km 지면, 110회 반복, 안개 40–150m, 원거리 300m. Plane의 경계 충돌체 4개로 자유 이동을 X/Z ±149m 이내로 제한한다.
- Codex로 신규 코드와 설정 작성. 추가 외부 에셋 없음. YAML, GUID, 기존 행성 설정·망원경 메시 보존 및 배치 수치 검사. Unity 컴파일, Game 뷰와 이동은 미확인. 이번 변경 범위는 구도·장식·환경이며 별도 조명 셰이더와 후처리 등은 제외했다.

## Phase 2 보완 · 수직 타워 (14c4981 기반)

- C-743 / AstralObservatory.unity, ObservatoryPlatform.cs — 계단 원점 위 (0,18,0)에 플랫폼과 돔을 놓고 SummitBridge를 제거했다. S17·S19의 면 분할 및 UV에 각도별 절단을 추가했다. 계단 Y 회전 −4°를 반영해 마지막 17단(73~89, 0부터 계산)의 방위각 228~364°를 반경 5.08m까지 비웠다. 마지막 단 17.8m에서 0.2m 상승한다. 낙차 쪽 0.86m 난간과 개방부에 같은 MeshCollider를 사용한다. 망원경 받침 중심은 (−0.75,18,0.70)이다.
- StarBeaconPillars.cs, ArmillaryArray.cs, BeaconGold.mat — 기둥 12개와 이중 눈금·금색 지그재그를 보강했다. 반경 22m의 네 방위에 S23 격자 방식으로 만든 토러스 하나를 공유하는 회전 고리 12개와 발광 구체 4개를 생성한다. 행성·위성 외곽 상한은 8.95/12.35/15.65m, 혼천의 안쪽 한계는 20.116m다.
- C-578/C-766 / MoonlitStair.mat, Marble.mat — 중간 계단 텍스처와 기존 플랫폼 맵을 유지하고 약한 자체 발광 및 하부 환경광을 적용했다. 추가 광원·외부 에셋 없음. Codex로 코드와 씬 작성 및 정적 검사.
- YAML·GUID·내부 참조, 원본 PB 메시·충돌체와 행성 설정 보존, 개방부·높이·궤도 여유 수치를 확인했다. Unity 컴파일 및 실제 이동, 밝기와 렌더링은 미확인이다. 씬을 열면 자동 생성되며 기존 Build Phase 1 메뉴도 유지했다.

## Phase 3 · 관측 투어와 이름표 (514105f 기반)

- AstralObservatory.unity, ObservatoryTour.cs — S22의 곡선 보간을 반경·높이·방위각과 월드 시선에 각각 적용했다. 시간 간격을 반영한 17개 제어점으로 초원에서 +X 돔 입구를 통과해 망원경을 돌아 외부 파노라마로 이어진다. C로 60초 투어를 시작하거나 중단한다. 기존 카메라와 AudioListener를 그대로 사용하며 종료 시 플레이어 입력, 로컬 자세와 시야각을 복원한다.
- ObservatoryLabel.cs — S30 원본을 확보하지 못해 기말 안내의 형식과 L 토글을 직접 구현했다. 일곱 대상에 컴포넌트를 연결했다. L을 켜고 C를 누르면 0~30초에 카메라, 계단, 행성·위성, GL 별자리, 플랫폼, 돔, 망원경 순으로 표시한다. 30초에 L을 다시 누르면 이름표 없는 투어가 이어진다. 자유 이동과 후반부에는 L로 화면 범위 안의 대상 목록을 전환한다.
- 양방향 돔 충돌 코드와 씬의 기존 컴포넌트를 유지했다. 신규 패키지·외부 에셋 없음. Codex로 스크립트와 씬 연결을 작성했다. 16:9 경로 6,001개 표본, 씬 참조와 GUID를 정적 검사했다. Unity 컴파일·실제 입력·가림·글꼴·영상은 미확인이다.
- 후속 연출에 통합할 항목 — 기존 촛불의 불꽃과 촛농·조명(C-602/C-652), 국소 잔디·발광 꽃·바람(C-652/C-504), 계단과 외곽의 별빛 입자, 금속·유리 반사와 후처리. 필수 조명 2종과 심화 효과는 적용 후 해당 대상에 이름표를 연결하고 확인 구간을 재분배한다. 이번 단계에서는 미구현 효과의 이름표를 표시하지 않는다.

## 제출용 통합본 · 108d722 이후

이 절이 위 단계별 중간 수치와 미완료 목록을 갱신한다. CG_기말안내.pdf 기준으로 구현을 대조했다. 아래 표는 코드와 씬의 연결 상태이며 Unity 실행 결과는 별도 확인이 필요하다.

| 평가 항목 | 대상 및 근거 |
|---|---|
| [중간] ① 반복문 메시 | AstrologerStair. Mid의 반복문으로 90단, 반경 5m, 720°를 생성한다. |
| [중간] ④ 변환 | SolarSystemManager / ObservatoryOrbits.cs → Mid/SolarSystemSpawner.cs. 행성 이동·회전·반경과 위성의 기울기·공전을 행렬로 합성한다. C-652에 따라 공전 각속도만 절반으로 조절했다. 별도 자전 코드를 추가하지 않았다. |
| [중간] 추가 요소 (③ OpenGL 프로그래밍) | ConstellationManager / Mid/ConstellationDrawer.cs의 GL.LINES와 GL.Vertex. C-578에 따라 소프트웨어 래스터화로 세지 않는다. |
| [기말] 코드 메시 | ObservatoryPlatform.cs + ObservatorySurface.cs. S17·S19. segments 12에서 개방부 경계 포함 29구간 × 16 + 절단면·난간 14 = 478삼각형. 면 분할, UV, 탄젠트와 Marble의 Stone·Relief·Cavity 맵을 유지한다. |
| [기말] ProBuilder 메시 | PB_Telescope 한 개. S26 / TelescopeMount.cs의 원기둥 끝 10회, 받침 5회 돌출과 정점 이동. 저장된 본체·충돌체 보존. 여기까지 일반 오브젝트 5개다. |
| [기말] ⑤ 조명 1 | S19·S20 / MoonlitStair → LunarStone.shader. 텍스처에 (0.5 N·L + 0.5)²와 청색 음영을 곱하고 (1−sat(N·V))^p 림을 더한다. |
| [기말] ⑤ 조명 2 | BeaconGold → OrreryMetal.shader. 기둥·혼천의에 H=normalize(L+V), sat(N·H)^s 반사광, 입사광에 따른 감쇠와 금빛 자체 발광을 합산한다. 반사 대상 Brass는 URP Lit으로 유지한다. |
| [기말] ⑥ 곡면 메시 | S23 / ObservatoryDome.cs. 48×16 타원 반구와 단일 극점, 60° 입구. 일반 5개와 별도이며 양방향 충돌을 유지한다. |
| [기말] ⑥ 카메라 경로 | S22 / ObservatoryTour.cs. 60초 투어에 기둥과 데칼을 보는 초반 제어점을 추가했다. C로 복귀한다. |
| [심화] 데칼 | S25 / Celestial Dial. 별자리와 120개 눈금의 512² RGBA PNG를 직접 계산했다. CelestialDial.shadergraph의 UV0 샘플 RGB·A를 데칼 색·투명도에 연결했다. S25에서 데칼 타깃 직렬화, S15에서 텍스처 노드 형식을 참조했다. 전용 재질과 5.8m 정사각형 URP Projector를 사용한다. 기존 PC·Mobile 렌더러 목록의 인덱스 1을 Main Camera에서만 선택했다. |
| [심화] 반사 | S25 / Summit Reflections + SummitReflection.cs. 정상 15×9×15m, HDR 256, 박스 투영. Play 시작 2프레임 후 한 번 환경을 캡처하며 종료 시 기존 품질 플래그를 복원한다. PB_Telescope의 Brass 금속도 0.78, 매끄러움 0.84와 돔 Glass가 대상이다. VFX Graph는 선택하지 않았다. |
| [심화] 포스트프로세싱 | S28 / Astral Night → AstralNight.asset. 새 Global Volume Profile에 ACES, 노출 −0.1, 대비 +7, 채도 +4, 푸른 필터, 비네트 0.19, Bloom 1.08/0.56을 설정했다. HDR·Post Processing 활성화. |

- ObservatoryLabel.cs는 S30 원본을 확보하지 못해 안내문에 맞춰 직접 작성했다. Play에서 L 다음 C를 누르면 첫 30초에 12개 이름표를 순서대로 표시하고 30초에 숨긴다. 이후 L로 다시 켤 수 있다.
- C-602/C-652, C-504, C-578/C-766 — NightGarden.cs가 기존 비활성 StarCandleSpawner의 배치값(9m·36개)을 읽어 통합 메시를 만든다. 촛농·심지, Wick.shader의 위상별 불꽃 변형과 알파 혼합, 조명 4개. Meadow.shader는 잔디 끝과 꽃에 공간별 바람을 적용한다. 식생 중심은 반경 16.6~19.5m, 24.2~27.1m로 제한했다. 별은 발광 재질을 공유하고 개별 광원은 비활성화한다.
- AI 사용 — ChatGPT Codex로 HLSL, C#, 절차적 좌표판 텍스처, 그래프·재질·프로필·씬 연결과 정적 검사 작성. 기존 수업·Mid 자료 외 신규 외부 에셋과 패키지 없음.
- 정적 확인 — 프로젝트 GUID와 로컬 참조, 그래프 슬롯, 프로필, 12개 이름표 시간 범위, 16:9 곡선 경로 6,001표본, 기존 돔·PB·계단 보존. Unity Editor가 없어 실제 셰이더 컴파일, 데칼 투영, 반사 캡처, 효과 밝기, 조작·가림·프레임률은 확인하지 못했다. Game 뷰와 Console에서 확인 후 제출한다.
