# 루이는 토모를 부른다 한국어 패치 · 2026.12.09-r2

본편 **풀보이스판**과 **팬디스크**용 비공식 한국어 패치입니다. 두 게임의 시나리오·시스템·UI·그래픽·오프닝 자막 한국어화와 조작 편의 기능을 묶었습니다. 원본 게임, 실행 파일, 개인 세이브는 포함하지 않습니다. 2008년 초판은 이 배포의 대상이 아닙니다.

[최신 패치 다운로드 (GitHub 릴리즈 페이지)](https://github.com/sirecoymarsh/ruitomo-korean-patch/releases)

> **2026.12.09-r2 긴급 수정 안내**:
> - `2026.12.09` 초기판에서 글꼴 자동 선택 함수(`koPickFont`)가 Kirikiri2 `font.getList()` 필수 인자를 누락해 **`Noto Sans KR Medium`이 설치돼 있어도 무조건 얇은 `맑은 고딕(Malgun Gothic)`으로 떨어지던 버그**를 수정했습니다.
> - 기존 `2026.12.09`에서 `Malgun Gothic`이 저장돼 버린 세이브(`datasc.ksd`)도 이번 패치를 덮어쓰고 실행하면 **자동으로 `Noto Sans KR Medium`으로 복구**됩니다.
> - **`Start-Korean.exe`**에 Windows 11 매니페스트 캐시 자동 갱신(원본 EXE 내용은 단 1바이트도 변경하지 않고 타임스탬프만 1회 갱신)을 추가했습니다.

## 설치 및 실행 (원본 파일 무손상 · 3초 복사)

원본 EXE와 팬디스크 공식 1.02 `patch.xp3`를 단 한 바이트도 덮어쓰지 않고, 패치 파일만 게임 폴더에 복사해 사용하는 통합 패치입니다.

1. 소유한 원본 게임을 먼저 설치하고 실행되는지 확인합니다. 팬디스크는 **공식 1.02 업데이트**(`patch.xp3`)가 적용돼 있어야 합니다.
2. [GitHub 릴리즈 페이지](https://github.com/sirecoymarsh/ruitomo-korean-patch/releases)에서 최신 패치 파일을 받아 압축을 풉니다.
3. **본편 풀보이스판** (`ruitomo_fve.exe`가 있는 폴더):
   - `full-voice` 폴더 안의 모든 파일·폴더(`patch2.xp3`, `version.dll`, `ruitomo_fve.exe.manifest`, `Start-Korean.exe`, `Start-Korean.cfg`, `ko-fonts`)를 게임 폴더에 그대로 복사합니다.
4. **팬디스크** (공식 1.02 `patch.xp3`가 있는 폴더):
   - 공식 1.02의 `patch.xp3`(및 `patch.xp3.sig`)는 건드리지 말고 그대로 둡니다.
   - `fan-disc` 폴더 안의 모든 파일·폴더(`patch2.xp3`, `version.dll`, `ruitomofd.exe.manifest`, `ruitomofd_start.exe.manifest`, `Start-Korean.exe`, `Start-Korean.cfg`, `ko-fonts`)를 게임 폴더에 그대로 복사합니다.

## Windows 11 vs Windows 10 실행 방법 & `Start-Korean.exe` 안내

### 1) Windows 11 사용자 (로케일 에뮬레이터 불필요)
- 동봉된 `*.exe.manifest`(`activeCodePage=ja-JP`, `asInvoker`)가 게임 프로세스에만 자동으로 일본어 코드페이지(CP932)를 적용합니다.
- **권장 실행**: **`Start-Korean.exe`** 더블클릭 → 로케일 에뮬레이터 없이 바로 실행되며 **상단 윈도우 메뉴·창 제목까지 100% 한국어 + `Noto Sans KR Medium` 글꼴 자동 임시 등록**이 한 번에 적용됩니다.
- **원본 EXE 직접 실행**: 원본 `ruitomo_fve.exe` / `ruitomofd_start.exe`로도 바로 실행됩니다(상단 메뉴만 영문, 게임 내부 100% 한국어).
- **Windows 11 매니페스트 캐시(SxS 캐시) 참고**:
  - 패치를 넣기 전에 **같은 폴더에서 원본 게임을 한 번이라도 실행한 적이 있다면**, Windows 11이 이전 매니페스트 상태를 캐시해 두어 원본 EXE를 단독으로 바로 눌렀을 때 코드페이지 오류가 날 수 있습니다.
  - **`Start-Korean.exe`로 1회 실행**하면 원본 EXE 바이트를 건드리지 않고 캐시만 자동 갱신해 해결되며, 원본 EXE만 쓰시는 경우 **PC 1회 재부팅** 또는 **게임 폴더 이름을 살짝 변경**(또는 Locale Emulator 실행)하시면 즉시 해결됩니다.

### 2) Windows 10 사용자 (또는 Locale Emulator를 사용하는 경우)
- Microsoft Windows 스펙상 매니페스트의 `activeCodePage=ja-JP`는 **Windows 11 이상**에서만 지원됩니다. 따라서 **Windows 10**에서는 기존처럼 **Locale Emulator(일본어 로케일)** 또는 일본어 시스템 로캘로 원본 실행 파일(`ruitomo_fve.exe` / `ruitomofd_start.exe`)을 실행해 주세요.
- **이미 Locale Emulator로 게임을 켠 상태에서 `Start-Korean.exe`를 눌러도 됩니다!**
  - `Start-Korean.exe`는 게임이 꺼져 있으면 게임을 실행하고, **이미 게임이 실행 중이면 중복 실행하지 않고 떠 있는 게임 창에만 붙어서 상단 윈도우 메뉴(`파일/화면/진행/텍스트 표시/도움말`)와 창 제목을 즉시 한국어로 바꿔 줍니다.**
  - 따라서 Locale Emulator 사용자는 아래 순서로 실행하시면 상단 메뉴와 선명한 글꼴까지 모두 완벽하게 적용됩니다:
    1. 최초 1회만 `ko-fonts\NotoSansKR-VF.ttf`를 더블클릭해 **설치** *(권장 글꼴 적용 — 아래 글꼴 항목 참고)*
    2. 원본 게임 실행 파일(`ruitomo_fve.exe` / `ruitomofd_start.exe`)을 **Locale Emulator(일본어 로케일)**로 실행
    3. *(선택)* 상단 메뉴·창 제목도 한국어로 보고 싶다면, **게임이 켜진 상태에서 `Start-Korean.exe`를 한 번 더블클릭** *(게임이 꺼질 때 함께 자동 종료됩니다)*
- *(참고: `Start-Korean.exe`에 로케일 에뮬레이터 기능을 직접 내장하는 방안도 검토했으나, DLL 인젝션 방식으로 인해 백신·Windows Defender에서 오탐(악성코드 판정)될 우려가 있어 제외했습니다.)*

### 3) 공통 주의사항
- **폴더 경로**: 게임 폴더 및 상위 폴더 이름에 **한글**이 들어가면 CP932 경로에서 오류가 나므로, 영문·숫자 경로(예: `D:\Games\ruitomo`) 또는 원본 일본어 폴더명(`るいは智を呼ぶ`, `暁WORKS` 등)을 사용해 주세요.
- **글꼴 (`Noto Sans KR Medium` 권장)**:
  - `Start-Korean.exe`로 게임을 직접 실행하면 `ko-fonts\NotoSansKR-VF.ttf`(`Noto Sans KR Medium`)가 자동 임시 등록되어 선명하게 표시됩니다.
  - 원본 EXE를 직접 실행하거나 **Locale Emulator로 실행**하시는 경우, **`ko-fonts\NotoSansKR-VF.ttf`를 더블클릭해 1회 설치**해 두시면 구형 Kirikiri2 엔진에서 `맑은 고딕`이 1px로 얇고 거칠게 보이는 현상 없이 깔끔한 `Noto Sans KR Medium`으로 표시됩니다. *(미설치 시에도 오류 없이 Windows 기본 `맑은 고딕`으로 자동 폴백됩니다.)*
- **기존 세이브 보존**:
  - 세이브 폴더를 강제로 변경하지 않으므로 기존에 플레이하던 세이브를 그대로 이어서 사용할 수 있습니다.
- **필수 런타임**:
  - `version.dll`(KirikiriTools 1.7) 동작에 Microsoft Visual C++ 2015–2022 재배포 가능 패키지 (**x86**)가 필요합니다. ([Microsoft 공식 안내](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist))
- **기존 구버전(2026.12.08 이전) 설치기판에서 갈아타실 때**:
  - 기존 구버전 설치기로 깔아 두신 분은 먼저 기존 `Restore-*.cmd`로 원복하신 뒤 이번 패치를 복사해 주세요 *(구버전 팬디스크 설치기는 공식 1.02를 `patch2.xp3`로, 한글 그래픽을 `patch.xp3`로 배치했으므로 원복 후 공식 1.02가 `patch.xp3` 상태일 때 이번 `patch2.xp3`를 넣으시면 깔끔합니다)*.
- **되돌리기 (원본 파일 무손상)**:
  - 게임 폴더에 복사한 패치 파일(`patch2.xp3`, `version.dll`, `*.exe.manifest`, `Start-Korean.exe`, `Start-Korean.cfg`, `ko-fonts` 폴더)만 삭제하면 100% 설치 전 순정 상태로 돌아갑니다.
- **설치·실행이 어렵거나 오류가 날 때**:
  - 설치·실행 과정이 어렵게 느껴지거나 PC 환경(OS·보안 프로그램·런타임 등)에 따라 실행 오류가 발생할 때는 **이 안내문과 게임 폴더(또는 오류 메시지)를 Codex · Claude Code · Antigravity 등 로컬 AI 도구에 그대로 넘겨 맡기시면 해결이 쉬울 수 있습니다.** 게임이 오래되어 현세대 컴퓨터에서 실행이 까다로운 탓입니다. 필요한 패치 데이터는 다 들어 있으니 아마 해결이 될 겁니다. *(작업 전 백업 권장)*

## 포함 기능과 최신 수정

- **2026.12.09-r2 (글꼴 자동 선택 수정 + Win11 캐시 자동 갱신)**:
  - `config.tjs`의 `koPickFont()`가 `font.getList()`를 무인자로 호출해 예외로 빠지며 항상 `"Malgun Gothic"`(얇은 1px 맑은 고딕)으로 떨어지던 버그 수정 → `font.getList(fsfNoVertical | fsfTrueTypeOnly)`로 정상 조회해 **`Noto Sans KR Medium`** 최우선 적용(`맑은 고딕` 폴백도 한국어 Windows GDI 이름 우선).
  - `custom.tjs`의 `koReadableFontVersion`을 `3`으로 올리고 문자열 치환 버그 수정 → 기존 `2026.12.09` 실행으로 `"Malgun Gothic"`이 저장된 세이브(`datasc.ksd`)도 덮어쓰고 켜는 즉시 자동으로 `Noto Sans KR Medium`으로 복구.
  - `Start-Korean.exe`에 Windows 11 매니페스트 캐시(SxS 캐시) 자동 갱신(`LastWriteTimeUtc` 1회 갱신, 원본 EXE 바이트·SHA-256 무변경) 및 `WM_FONTCHANGE` 브로드캐스트 추가.
  - `README.md` 및 동봉 `README_ko.txt`에 Windows 11 vs Windows 10 실행법과 Locale Emulator 실행 후 `Start-Korean.exe` 보조 실행(중복 실행 없이 상단 메뉴 한국어화) 안내 보강.
- **2026.12.09 (통합 하이브리드 개편)**:
  - 그래픽·시나리오를 **단일 `patch2.xp3`**로 통합하여 본편·팬디스크 모두 **원본 파일 및 팬디스크 공식 1.02 `patch.xp3` 무손상 보존** + 순정 1.02 환경에서의 `patch2.xp3` 공백 문제 원천 해결.
  - PowerShell 설치기·실행기(`Install.ps1`, `Start-Korean.ps1`)와 원본 EXE SHA-256 해시 잠금 전면 제거 → 패키지판·DL판 등 판본에 관계없이 단순 복사 적용.
  - `*.exe.manifest`(`activeCodePage=ja-JP`, `asInvoker`) 정식 동봉 및 경량 네이티브 실행기 겸 메뉴 브리지 **`Start-Korean.exe`**(소스 `source/Start-Korean.cs` 공개) 도입.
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
