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
