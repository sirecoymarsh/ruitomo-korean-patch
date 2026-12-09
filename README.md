# 루이는 토모를 부른다 한국어 패치 · 2026.12.09

본편 **풀보이스판**과 **팬디스크**용 비공식 한국어 패치입니다. 두 게임의 시나리오·시스템·UI·그래픽·오프닝 자막 한국어화와 조작 편의 기능을 묶었습니다. 원본 게임, 실행 파일, 개인 세이브는 포함하지 않습니다. 2008년 초판은 이 배포의 대상이 아닙니다.

[최신 패치 다운로드 (GitHub 릴리즈 페이지)](https://github.com/sirecoymarsh/ruitomo-korean-patch/releases)

> **2026.12.09 전면 개편 안내**: PowerShell 설치기·원본 EXE SHA-256 해시 잠금·강제 세이브 분리를 모두 없애고, 그래픽·시나리오를 **단일 `patch2.xp3`**로 통합했습니다. **원본 EXE와 팬디스크 공식 1.02 `patch.xp3`를 단 한 바이트도 덮어쓰지 않으며**, 동봉된 **`Start-Korean.exe`**로 실행해도(상단 메뉴까지 100% 한국어), **원본 EXE로 직접 실행해도**(상단 메뉴만 영문, 게임 내부 100% 한국어) 모두 오류 없이 작동합니다.

## 설치 및 실행 (원본 파일 무손상 · 3초 복사)

1. 소유한 원본 게임을 먼저 설치하고 실행되는지 확인합니다. 팬디스크는 **공식 1.02 업데이트**(`patch.xp3`)가 적용돼 있어야 합니다.
2. GitHub 릴리즈 페이지에서 최신 패치 압축 파일을 받아 압축을 풉니다.
3. **본편 풀보이스판** (`ruitomo_fve.exe`가 있는 폴더):
   - `full-voice` 폴더 안의 모든 파일·폴더(`patch2.xp3`, `version.dll`, `ruitomo_fve.exe.manifest`, `Start-Korean.exe`, `Start-Korean.cfg`, `ko-fonts`)를 게임 폴더에 그대로 복사합니다.
   - **권장 실행**: **`Start-Korean.exe`** 실행 *(상단 윈도우 메뉴·창 제목까지 100% 한국어 + 권장 글꼴 자동 적용)*
   - **대체 실행**: 원본 `ruitomo_fve.exe` 직접 실행 *(상단 메뉴·창 제목만 영문, 게임 내부 100% 한국어)*
4. **팬디스크** (공식 1.02 `patch.xp3`가 있는 폴더):
   - 공식 1.02의 `patch.xp3`(및 `patch.xp3.sig`)는 건드리지 말고 그대로 둡니다.
   - `fan-disc` 폴더 안의 모든 파일·폴더(`patch2.xp3`, `version.dll`, `ruitomofd.exe.manifest`, `ruitomofd_start.exe.manifest`, `Start-Korean.exe`, `Start-Korean.cfg`, `ko-fonts`)를 게임 폴더에 그대로 복사합니다.
   - **권장 실행**: **`Start-Korean.exe`** 실행 *(상단 윈도우 메뉴·창 제목까지 100% 한국어 + 권장 글꼴 자동 적용)*
   - **대체 실행**: 원본 `ruitomofd_start.exe`(또는 보유 판본의 기존 원본 실행 파일) 직접 실행 *(상단 메뉴·창 제목만 영문, 게임 내부 100% 한국어)*

## 실행 환경 및 안내

- **로케일 에뮬레이터 안내 (Windows 11 불필요 / Windows 10은 Locale Emulator 사용)**:
  - **Windows 11**: 동봉된 `*.exe.manifest`(`activeCodePage=ja-JP`, `asInvoker`)가 해당 게임 프로세스에만 자동으로 일본어 코드페이지(CP932)를 적용하므로, 별도 로케일 에뮬레이터 없이 바로 실행됩니다.
  - **Windows 10**: Microsoft 스펙상 `activeCodePage`의 `ja-JP` 값은 Windows 11 이상부터 지원되므로, Windows 10에서는 기존처럼 **Locale Emulator(또는 일본어 시스템 로캘)**로 원본 EXE를 실행해 주세요. *(Locale Emulator로 게임을 켠 뒤 `Start-Korean.exe`를 한 번 눌러 주면 상단 메뉴·창 제목 한국어화도 그대로 적용됩니다.)*
  - **주의(Windows 11 매니페스트 캐시)**: 패치 적용 전에 같은 폴더에서 원본 게임을 한 번이라도 실행한 적이 있다면, Windows가 이전 상태를 기억해 첫 실행에서 코드페이지 오류가 날 수 있습니다. 이 경우 **PC를 한 번 재부팅**하거나 **Locale Emulator**로 실행하시면 바로 해결됩니다.
  - **폴더 경로**: 게임 폴더 및 상위 폴더 이름에 **한글**이 들어가면 CP932 경로에서 오류가 나므로, 영문·숫자 경로(예: `D:\Games\ruitomo`) 또는 원본 일본어 폴더명(`るいは智を呼ぶ`, `暁WORKS` 등)을 사용해 주세요.
- **글꼴**:
  - `Start-Korean.exe`로 실행하면 `ko-fonts\NotoSansKR-VF.ttf`(`Noto Sans KR Medium`)가 게임 실행 중 자동 임시 등록됩니다.
  - 원본 EXE로 직접 실행해도 별도 글꼴 설치 없이 Windows 기본 **맑은 고딕(`Malgun Gothic`)**으로 자동 표시되며, `ko-fonts\NotoSansKR-VF.ttf`를 더블클릭해 1회 설치하면 원본 EXE 직접 실행 시에도 `Noto Sans KR Medium`이 자동 적용됩니다.
- **기존 세이브 보존**:
  - 세이브 폴더를 강제로 변경하지 않으므로 기존에 플레이하던 세이브를 그대로 이어서 사용할 수 있습니다.
- **필수 런타임**:
  - `version.dll`(KirikiriTools 1.7) 동작에 Microsoft Visual C++ 2015–2022 재배포 가능 패키지 (**x86**)가 필요합니다. ([Microsoft 공식 안내](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist))
- **기존 구버전(2026.12.08 이전) 설치기판에서 갈아타실 때**:
  - 기존 구버전 설치기로 깔아 두신 분은 먼저 기존 `Restore-*.cmd`로 원복하신 뒤 이번 패치를 복사해 주세요 *(구버전 팬디스크 설치기는 공식 1.02를 `patch2.xp3`로, 한글 그래픽을 `patch.xp3`로 배치했으므로 원복 후 공식 1.02가 `patch.xp3` 상태일 때 이번 `patch2.xp3`를 넣으시면 깔끔합니다)*.
- **되돌리기 (원본 파일 무손상)**:
  - 게임 폴더에 복사한 패치 파일(`patch2.xp3`, `version.dll`, `*.exe.manifest`, `Start-Korean.exe`, `Start-Korean.cfg`, `ko-fonts` 폴더)만 삭제하면 100% 설치 전 순정 상태로 돌아갑니다.

## 포함 기능과 최신 수정

- **2026.12.09 (통합 하이브리드 개편)**:
  - 그래픽·시나리오를 **단일 `patch2.xp3`**로 통합하여 본편·팬디스크 모두 **원본 파일 및 팬디스크 공식 1.02 `patch.xp3` 무손상 보존** + 순정 1.02 환경에서의 `patch2.xp3` 공백 문제 원천 해결.
  - PowerShell 설치기·실행기(`Install.ps1`, `Start-Korean.ps1`)와 원본 EXE SHA-256 해시 잠금 전면 제거 → 패키지판·DL판 등 판본에 관계없이 단순 복사 적용.
  - 누락돼 있던 `*.exe.manifest`(`activeCodePage=ja-JP`, `asInvoker`) 정식 동봉으로 한국어 Windows 11 및 일본어 폴더명에서 별도 로케일 에뮬레이터 없이 원본 실행 파일·`Start-Korean.exe` 모두 바로 구동 지원 *(Windows 10은 Locale Emulator 실행 후 `Start-Korean.exe` 보조 실행 지원)*.
  - 경량 네이티브 실행기 겸 메뉴 브리지 **`Start-Korean.exe`**(소스 `source/Start-Korean.cs` 공개) 도입: PowerShell·임시 컴파일·`KoreanMenuState.tsv` 없이 메모리상에서 영문 상단 메뉴·창 제목을 100% 유니코드 한국어로 실시간 변환하고 권장 글꼴을 임시 등록.
  - 원본 EXE 직접 실행 시에도 상단 메뉴·창 제목이 영문 ASCII로 깔끔하게 표시되고, TJS 자동 글꼴 선택(`Noto Sans KR Medium` → `Malgun Gothic`)으로 오류 없이 구동.
- **2026.12.08**: 두 오프닝의 처음·마지막 한글 타이틀 로고 위치와 장면 전환 보정.
- **2026.12.06-r2**: 시나리오 118개 파일(257행) 번역 다듬기 — 히라가나 루비 잔존·조사 경계 교정, 일본 관용구 8곳 현지화, 일본식 음차 감탄사·호흡 한국어 자연화, 줄바꿈 조사 분리 및 오타 교정(줄 수 100% 보존).
- **2026.12.06**: 팬디스크 인물 소개 6컷·본편 제작진 3컷 기울기 조판, 가사 깨짐 글리프 4곳 수정, 두 오프닝 보컬 가사 40구간(본편 21·팬디스크 19) 이중 자막 수록.
- **편의 기능**: 단축키(`A` 자동 진행, `S` 저장, `L` 불러오기, `H` 대화 기록, `K` 건너뛰기, `R` 음성 다시 듣기, `F` 전체 화면, `N/B` 선택지 이동, `ESC` 설정) 및 옵션 내 감상 전체 개방·개방 취소·초기화·초기화 취소 기능.

## 제작과 사용 자료

- 시나리오·UI·그래픽·가사 한국어화 및 전 엔딩(본편 5·팬디스크 12)·전 감상실 검증을 거쳐 배포합니다.
- 게임과 원본 그림·음악·영상의 권리는 원 권리자에게 있습니다. 원본 게임을 보유한 사용자를 위한 비공식 패치이며 공식 제작사와 관계가 없습니다.
- `version.dll`: [KirikiriTools 1.7](https://github.com/arcusmaximus/KirikiriTools), MIT. 원문 라이선스 동봉.
- 동봉 글꼴: [Noto Sans KR](https://github.com/google/fonts/tree/main/ofl/notosanskr), SIL Open Font License 1.1. 원문 라이선스 동봉.
- 영상 일본어 글자 보완: [Noto Sans CJK JP](https://github.com/notofonts/noto-cjk/blob/main/Sans/README.md), SIL Open Font License 1.1.
- 경량 실행기·메뉴 브리지 소스: `source/Start-Korean.cs`
