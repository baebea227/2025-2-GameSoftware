# Dead Rail Escape

**탑다운 디펜스 로그라이크(Top-Down Defense Roguelike)** 게임.  
좀비 사태로 멸망한 세계에서 **기차를 타고 탈출**하기 위해 역마다 몰려오는 좀비를 막아내는 생존 디펜스 게임입니다.

플레이어는 총을 직접 발사하며 좀비를 제거하고, 동시에 설치물을 배치해 방어선을 구축합니다.  
라운드를 버티고 기차가 출발하면 다음 지역으로 이동하는 **로그라이크식 진행 구조**를 갖고 있습니다.

---

## 📌 기본 정보

- 🚀 **배포**: https://restdog.itch.io/dead-rail-escape
- ⚙️ **Unity**: 2022.3.62f2

---

## 🎮 게임 특징

- **장르: 탑다운 디펜스 로그라이크**
- **전투 + 설치 디펜스 하이브리드**  
  총을 발사해 싸우면서 설치물을 배치해 전략적 방어가 가능
- **철도 기반 탈출 스토리라인**  
  각 역에서 좀비 웨이브를 버티고 기차로 이동하는 구조

---

## 🕹️ 조작법

| 입력 | 기능 |
|------|------|
| **W / A / S / D** | 캐릭터 이동 |
| **좌클릭 (LMB)** | 총 발사 / 설치 배치 |
| **우클릭 (RMB)** | 설치 취소 |

---

## 🚆 스토리

좀비 팬데믹으로 폐허가 된 세계.  
사람들이 의지할 수 있는 것은 **유일하게 남은 철도 노선**뿐이다.  
플레이어는 각 역에서 좀비를 버텨내며 기차가 다시 출발할 시간을 확보해야 한다.  
**목표는 단 하나: 기차를 타고 끝까지 살아남아 희망을 찾아라.**

---

## ⚠️ 실행 시 주의사항

### 1) **반드시 16:9 화면 비율에서 실행**
- UI, 카메라, 이벤트 트리거는 모두 16:9 기준으로 설계됨
- 다른 비율에서는 UI가 틀어지거나 이벤트가 정상적으로 발생하지 않을 수 있음  
- 권장 해상도: 1920×1080, 1600×900, 1280×720

### 2) **반드시 `MainMenuScene`에서 실행 시작**
- 핵심 초기화 로직이 해당 씬에서만 수행됨
- 다른 씬을 직접 실행하면:
  - 웨이브 이벤트 미작동
  - 플레이어/맵 초기화 누락
  - 게임 진행 불가  
→ 테스트 및 플레이가 정상적으로 이루어지지 않음

---

## 🚀 실행 가이드

1. Unity Editor에서 프로젝트를 연다.
2. **Scenes/MainMenuScene**을 열고 Play 버튼으로 실행한다.
3. 화면 비율을 **반드시 16:9로 설정**한다.
4. Start Game을 눌러 게임을 진행한다.

---

## 🎨 활용한 에셋

itch.io, Gemini 2.5 Pro 에서 구한 무료 에셋들을 활용했습니다.

- **Sprite**
  - 픽셀에 어울리는 스프라이트를 찾은 후, 압축률 등의 옵션을 유니티에서 설정하였습니다.
  - 일부는 GIMP를 활용하여 편집 후 사용하였습니다.
- **UI**
  - UI 패널 배경, 재화 이미지 등 스프라이트를 적용하였습니다.
- **Font**
  - 한글을 표기하기 위해 유니티의 Font Asset Creator로 한글 폰트를 생성 후 적용하였습니다.
- **Sound**
  - 유니티의 음량 조절, pitch 조절을 활용하였습니다.
  - 일부 사운드는 재생길이를 조절하기 위해 웹 편집기를 활용하였습니다.

각 에셋별 자세한 활용 방법들은 노션에 정리해 적어두었습니다.

### 📜 License

본 프로젝트는 포트폴리오 및 학습 목적으로 제작되었습니다.

- itch.ioFREE Zombie Shooter (Soundtracks/FX pack)
- itch.io8-bit / 16-bit Sound Effects (x25) Pack
- Audio Assets by Tiziano Bellu Licensed under CC BY 4.0 https://creativecommons.org/licenses/by/4.0/ Website: tizianobellu.altervista.org Instagram: @tizianobellu.mp3 Telegram: @privatotizianobellu
- BGM: "Safe Zone" Composer: John Smith License: CC BY 4.0 https://creativecommons.org/licenses/by/4.0/
- https://crusenho.itch.io/complete-ui-book-styles-pack
