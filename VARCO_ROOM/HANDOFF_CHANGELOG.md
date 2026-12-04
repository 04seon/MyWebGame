# HANDOFF_CHANGELOG

## 2026-11-27 — SampleScene 오브젝트 이름 정리 + 술병 크기 조정
- 대상: `Assets/Scenes/SampleScene.unity` (실행 중인 Editor에서 Unity CLI `script eval`로 적용, Undo 그룹 1개: "Rename tavern objects + resize bottle")
- 이름 변경: 루트 오브젝트 39개 (UUID/Cube → `Wall_01`, `BarCounter`, `Stool_01~06`, `WineBottle_Green`, `Floor_Tile_01~04` 등). 메시·머티리얼·프리팹 에셋은 변경 없음, 자식 `mesh_0` 이름 유지.
- `WineBottle_Green` (원래 `605eee32-0742-45b6-b4a8-f0c46be86913`): scale 1.0 → 0.25 (높이 1.00m → 0.25m), 위치 (-3.37, 0, -0.71) [바닥 바깥] → (-2.10, 0.31, -0.85) [바 카운터 위].
- 검증: Hierarchy 다시 읽기 PASS, Scene View 캡처 PASS. Game View/Play Mode/빌드 NOT_RUN.
- 되돌리기: Editor에서 Ctrl+Z 1회(씬 저장 전), 또는 씬을 저장하지 않고 다시 불러오기.
- 씬 저장(1차): 2026-11-27 사용자 요청으로 저장 완료 (`isDirty=false` 확인). 작업 전부터 있던 미저장 변경도 함께 저장됨. 이후 되돌리기는 Ctrl+Z 후 재저장 또는 백업/버전관리 필요.

## 2026-11-27 — 에셋 이름 정리 + 배치/조명/텍스처 수정
- 백업: `Backups/2026-11-27_before_asset_rename/` (변경 전 SampleScene.unity + VARCO3DImports의 .meta 200개)
- 에셋 이름 (AssetDatabase로 변경, GUID 유지, 깨진 참조 0개): `Assets/VARCO3DImports/` 폴더 28개와 내부 파일을 `{이름}.usdz / .prefab / _Mesh / _Mat / _BaseColor / _Normal` 형식으로 맞춤. VARCO Bridge가 usdz 이름에서 prefab 이름을 찾는 규칙을 지켜 Rebuild 연결이 유지됨.
  - 새로 식별: `9a8fc7ac` → `BeerBarrel_Alt` (씬 미사용, 5k tris), `fb8406e0` → `Candle_Double`, `30eafc64` → `Candle_Tall`
  - `glass.fbx`, `glss.mat`를 Chest 폴더에서 `Assets/Props/WineGlass/WineGlass.fbx`, `WineGlass_Mat.mat`로 이동. 씬 오브젝트 `glass` → `WineGlass`
- 배치: `Banner_01`을 Wall_02 위 (-1.78, 0.467, -1.40)에 rot 0으로, `Banner_02`를 Wall_01 위 (-0.63, 0.467, 0.55)에 rot 270으로 벽에 붙임. `Candle_Tall`(scale 1 → 0.125)은 RoundTable 가운데로, `Candle_Double`(scale 1 → 0.125)은 BarCounter 오른쪽 끝으로 이동.
- 조명: 랜턴 Point Light 0.5 → 1.0, 따뜻한 색, range 2.2. 카운터 촛불 0.1 → 0.4, 그림자 끔, range 0.9. Candle_Tall에 Point Light 새로 추가(0.35, range 1.0, 그림자 없음). Directional 0.4 → 0.3.
- 카메라: Main Camera 배경을 어두운 단색으로 변경, 위치를 0.35m 뒤로 (-3.25, 1.67, 1.23).
- 텍스처 Max Size (임포트 설정만 변경, 원본 PNG 유지): 작은 소품 16종 → 1024, 랜턴/그림/배너/간판 → 2048 (총 36장).
- 검증: Game View 캡처 PASS, 콘솔 에러 0건 (경고 4건은 원래 있던 RoundTable/TavernSign MeshCollider의 convex 한도 경고), 씬 저장 후 isDirty=false. Play Mode/빌드/FPS NOT_RUN.
- 되돌리기: 씬은 백업 파일로 교체. 에셋 이름은 Project 창에서 다시 바꾸거나, 이번 맵을 반대로 적용하는 스크립트로 복원.
- 미처리: 월드 스케일 통일(가구 약 0.4배 vs 소품 실제 크기), BarCounter와 Painting_Ship(각 50만 tris) 최적화, 바닥 Cube 4개 → 평면 1개, 와인잔 머티리얼 스타일.

## 2026-11-27 — 월드 스케일 실제 미터로 통일 + 천장 레퍼런스 이미지
- 백업: `Backups/2026-11-27_before_rescale/SampleScene.unity`
- 바닥 중앙 (-1.63, 0, -0.34)을 기준으로 루트 오브젝트 위치를 2.5배로 옮김(Directional Light, Global Volume은 제외).
  - 크기 2.5배: 벽, 바닥, 가구, 장식 (테이블 0.30→0.75m, 벽 1.27→3.19m, 의자 0.36m, 방 바닥 약 5.86×5.86m)
  - 크기 유지(실제 크기라서): BeerMug, WoodenCup, FoodBowl, PotionBottle_Red, WineBottle_Green, RoastChicken, Candle_Double, Candle_Tall
  - 크기 1.6배: Plate(0.25m), WineGlass, FlowerPot
  - Point Light: 랜턴은 range ×2.5, intensity ×6.25(역제곱 보정 → 6.25, range 5.5). 촛대는 range ×1.6, intensity ×2.3. Main Camera 위치도 같은 기준으로 옮김 (-5.68, 4.19, 3.57).
- 작업 시점에 사용자가 Editor에서 직접 바꾼 내용(Banner_01 위치, 카운터 Candle 삭제, 술병 비율)은 그대로 둠.
- 검증: Game View 캡처 PASS, 씬 저장 완료. Play Mode/FPS NOT_RUN.
- VARCO 이미지 스튜디오(Chrome)에서 천장 모듈 레퍼런스 이미지 1장 생성 (GPT Image 2.6, 1:1, 3D 프롬프트 ON, 50크레딧). 3D 변환과 Unity 가져오기는 아직 하지 않음. 천장 높이 기준 y=3.19m.

## 2026-11-27 — 음식 3D 에셋을 그릇과 합치기
- VARCO에서 Bridge로 Unity에 보냄: Grilled Sausages Potatoes (`VARCO3DImports/f9c12074`, 50만 tris), Wooden Oval Dish (`8c5c4e6b`, 5k), Wooden Cutting Board (`eeae8eaf`, 5k), Bread Cheese Wooden Board (`39912f05`, 5k). 접시·도마·빵은 사용자가 리메시한 버전 사용.
- 합성 프리팹 (실제 크기 기준, 그릇 안쪽 바닥 높이는 레이캐스트로 측정):
  - `Assets/Props/Food/Food_SausagePlate.prefab` = Dish_WoodenOval(지름 0.28m) + Sausages_Potatoes(0.2배)
  - `Assets/Props/Food/Food_BreadCheeseBoard.prefab` = CuttingBoard_Wooden(세워진 것을 X축 90° 눕힘, 0.40m) + Bread_Cheese(0.19배)
- 씬 배치: 현재 씬이 이전 스케일(테이블 0.30m)로 돌아가 있어서 루트 스케일 0.57로 맞춤. 테이블과 카운터에 빈 자리가 없어 Food_SausagePlate는 Crate_02 위, Food_BreadCheeseBoard는 Crate_01 가장자리에 둠.
- 검증: 근접 렌더 2장으로 겹침 없음 확인. 씬은 저장하지 않음(사용자 미저장 변경 포함).
- 남은 문제: Sausages_Potatoes가 50만 tris라 VARCO에서 리메시 권장.

## 2026-11-27 — 천장 깔기
- 사용자가 가져온 천장 에셋 `VARCO3DImports/f9adea0b`(5k tris)를 `Ceiling_WoodPanel`로 이름 변경 (폴더, usdz, prefab, Mesh, Mat, 텍스처 모두. 깨진 참조 0개).
- 씬에 `Ceiling` 그룹을 만들고 `Ceiling_Tile_01~04`를 2×2로 배치: 벽 꼭대기 y=1.27에 아랫면을 맞춤, 바닥과 두 벽 바깥면까지 덮음(x 0.31~2.80, z -1.68~0.84). 타일 스케일 (1.284, 0.5, 1.355), 이음새를 가리려고 3% 겹치고, 번갈아 180° 회전.
- Bridge가 원점에 자동으로 놓은 인스턴스 1개는 삭제(Undo로 복구 가능).
- 검증: 방 안 시점 렌더 2장 PASS. Main Camera 시점(위에서 내려다봄)에서는 천장이 방을 가림. 씬 저장 안 함.

## 2026-11-27 — 천장 이음새용 들보 + 철제 띠 장식
- VARCO 이미지 2장(각 50크레딧)과 3D 2개(각 200크레딧)를 만들고, 5K로 리메시(크레딧 차감 없음)한 뒤 Bridge로 가져옴.
  - `VARCO3DImports/Ceiling_Beam/` (원래 4c1122c7, Brown Wooden Beam, 5k tris)
  - `VARCO3DImports/Beam_IronClamp/` (원래 7340c9ef, Industrial Metal Clamp, 5.1k tris)
- 씬 `Ceiling_Beams` 그룹:
  - `Ceiling_Beam_Z`: x=1.555 이음새를 따라 Wall_02 안쪽 면부터 천장 끝까지(2.23m). 단면 7×7.5cm, 천장 아랫면(y=1.239)에 4mm 박힘.
  - `Ceiling_Beam_X`: z=-0.420 이음새를 따라 천장 끝부터 Wall_01 안쪽 면까지(2.19m).
  - `Beam_IronClamp_01~04`: 각 들보의 20%·80% 지점. Z축으로 180° 뒤집어 고정 부분을 천장에 붙이고, U자가 들보 아래를 1.4cm 감쌈.
- Bridge가 원점에 자동으로 놓은 인스턴스 2개는 삭제.
- 검증: 방 안 시점 렌더 2장에서 이음새가 가려진 것 확인. 씬 저장 안 함.

## 2026-11-30 — 남은 UUID 이름 정리
- 백업: `Backups/2026-11-30_before_rename2/SampleScene.unity`
- 에셋 폴더 15개 이름 변경 (usdz, prefab, Mesh, Mat, 텍스처, Avatar, anim, controller까지 같은 이름으로. GUID 유지, 깨진 참조 0개):
  06ad8f42→Axe_Hatchet, 2399082e→ChampagneGlass, 2addca54→TableLantern, 39912f05→Bread_Cheese, 4a09a5ae→BarStool, 5005cc47→Chef_Static, 568e65d9→BeefStew, 820aa762→SausagePlate, 8c5c4e6b→Dish_WoodenOval, 9fee7352→Dagger, d4072d39→BattleAxe, dd1d7236→Chef_Rigged(Humanoid), eeae8eaf→CuttingBoard, f9c12074→Sausages_Potatoes, fe6e6417→Stool_Blanket
- SampleScene을 Additive로 열어 오브젝트 9개 이름 변경 후 그 씬만 저장: TableLantern, ChampagneGlass, BeefStew, BarStool, Stool_Blanket, SausagePlate, Axe_Hatchet, BattleAxe, Dagger. 활성 씬 LightSample(미저장 상태)은 건드리지 않음.
- 검증: UUID 이름 폴더 0개, 씬 파일의 UUID 이름 0개.

## 2026-11-30 — LightSample 리스폰 수정
- 원인: `PlayerRespawn`이 움직이지 않는 부모 `chef`에 붙어 있어 낙하를 감지하지 못함 (실제 이동은 자식 `real chef`의 CharacterController).
- 수정: 컴포넌트를 `chef/real chef`로 옮기고 설정 유지 (respawnPoint=`res`, height=-5, applyRotation=on). Undo 1회로 되돌릴 수 있음.
- 검증: 컴포넌트 이동 PASS, `res` 아래 바닥 y=-0.60 확인. Play Mode 테스트 NOT_RUN, 씬 저장 안 함(사용자 미저장 변경 포함).
