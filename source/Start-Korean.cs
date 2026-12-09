using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

internal static class StartKorean
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct MENUITEMINFO
    {
        public uint cbSize;
        public uint fMask;
        public uint fType;
        public uint fState;
        public uint wID;
        public IntPtr hSubMenu;
        public IntPtr hbmpChecked;
        public IntPtr hbmpUnchecked;
        public IntPtr dwItemData;
        [MarshalAs(UnmanagedType.LPWStr)]
        public string dwTypeData;
        public uint cch;
        public IntPtr hbmpItem;
    }

    private const uint MIIM_STRING = 0x00000040;
    private const uint MIIM_SUBMENU = 0x00000004;
    private const uint MIIM_FTYPE = 0x00000100;
    private const uint MFT_SEPARATOR = 0x00000800;
    private const uint MF_BYPOSITION = 0x00000400;
    private const uint GW_OWNER = 4;
    private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int AddFontResourceExW(string lpszFilename, uint fl, IntPtr pdv);

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool RemoveFontResourceExW(string lpFileName, uint fl, IntPtr pdv);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr hObject);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool QueryFullProcessImageNameW(IntPtr hProcess, uint dwFlags, StringBuilder lpExeName, ref uint lpdwSize);

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern IntPtr GetMenu(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern IntPtr GetSubMenu(IntPtr hMenu, int nPos);

    [DllImport("user32.dll")]
    private static extern int GetMenuItemCount(IntPtr hMenu);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetMenuItemInfoW(IntPtr hMenu, uint uItem, bool fByPosition, ref MENUITEMINFO lpmii);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool SetMenuItemInfoW(IntPtr hMenu, uint uItem, bool fByPosition, ref MENUITEMINFO lpmii);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetMenuStringW(IntPtr hMenu, uint uIDItem, StringBuilder lpString, int nMaxCount, uint uFlag);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("user32.dll")]
    private static extern bool DrawMenuBar(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool SetWindowTextW(IntPtr hWnd, string lpString);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowTextW(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindowExW(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool SendNotifyMessageW(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    private static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);
    private const uint WM_FONTCHANGE = 0x001D;

    private static readonly Dictionary<string, string> ExactMap = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        // Top-level & File menu
        { "File(&F)", "파일(&F)" },
        { "System(&S)", "시스템(&S)" },
        { "Save(&S)", "저장(&S)" },
        { "Load(&L)", "불러오기(&L)" },
        { "Quick Save", "빠른 저장" },
        { "Quick Load", "빠른 불러오기" },
        { "Character Volume(V)", "캐릭터별 음량 조절(V)" },
        { "Return to Title(&T)", "타이틀로 돌아가기(&T)" },
        { "Return to Start(&R)", "처음으로 돌아가기(&R)" },
        { "Hide Message(&S)", "대화창 숨기기(&S)" },
        { "Hide Message", "화면 표시" },
        { "Message History(&H)", "대화 기록 보기(&H)" },
        { "Go Back(&B)", "이전으로 돌아가기(&B)" },
        { "Exit(&X)", "종료(&X)" },

        // Display menu
        { "Display(&S)", "화면(&S)" },
        { "Display(&V)", "화면(&V)" },
        { "Window(&W)", "창 모드(&W)" },
        { "Fullscreen(&F)", "전체 화면(&F)" },
        { "Toggle Window / Fullscreen", "창 모드\u21D4전체 화면 전환" },
        { "Window Size(&S)", "창 모드 크기(&S)" },
        { "Default (Original Size)(&D)", "기본 (원래 크기)(&D)" },
        { "Default Window Size(&D)", "기본 창 크기(&D)" },
        { "Fix Window Size(&F)", "창 크기 고정(&F)" },
        { "Lock Window Size(&Z)", "창 크기 조절 잠금(&Z)" },
        { "Fullscreen Resolution(&R)", "전체 화면 해상도(&R)" },
        { "Auto(&A)", "자동 설정(&A)" },
        { "Keep Resolution(&O)", "해상도 유지(&O)" },
        { "Nearest(&N)", "가장 가까운 해상도(&N)" },
        { "Proportional(&P)", "화면 비율이 같은 해상도(&P)" },
        { "Fit Inside (Letterbox)(&I)", "화면 안에 맞춰 확대 (검은 여백)(&I)" },
        { "Fill Screen (Crop Edges)(&C)", "화면을 채워 확대 (가장자리 자름)(&C)" },
        { "Center Without Scaling(&D)", "확대 없이 중앙에 표시(&D)" },
        { "Intermediate Zoom(&M)", "중간 배율 확대 (자르기와 검은 여백)(&M)" },
        { "Set Zoom Ratio(&Z)", "확대 비율 지정(&Z)" },
        { "Renderer(&D)", "화면 렌더링 방식(&D)" },
        { "Use DI&B at Original Size", "원래 크기에서 DI&B 방식 사용" },
        { "Draw Threads(&N)", "렌더링 스레드 수(&N)" },
        { "Single Thread(&D)", "스레드 분할 안 함(&D)" },
        { "Auto (CPU Cores)(&A)", "프로세서 수에 따라 자동 분할(&A)" },
        { "2 Threads", "2개 스레드" },
        { "4 Threads", "4개 스레드" },
        { "8 Threads", "8개 스레드" },
        { "Smooth Scaling(&T)", "확대할 때 부드럽게 표시(&T)" },
        { "Screen Effects(&E)", "화면 효과(&E)" },
        { "Heavy Motion Effects", "고부하 특수 연출" },
        { "On(&S)", "켬(&S)" },
        { "Off(&N)", "끔(&N)" },
        { "Max FPS(&M)", "최대 프레임률(&M)" },
        { "Unlimited(&N)", "제한 없음(&N)" },
        { "&60 FPS", "&60프레임/초" },
        { "&30 FPS", "&30프레임/초" },
        { "&15 FPS", "&15프레임/초" },

        // Control menu
        { "Control(&M)", "진행(&M)" },
        { "Backlog(&L)", "대화 기록(&L)" },
        { "Auto Mode(&A)", "자동 진행(&A)" },
        { "Skip(&S)", "건너뛰기(&S)" },
        { "Skip to Next Choice/Unread(&F)", "다음 선택지/읽지 않은 문장까지 건너뛰기(&F)" },
        { "Skip to Next Choice(&F)", "다음 선택지까지 건너뛰기(&F)" },
        { "Jump to Next Choice(&N)", "다음 선택지로 이동(&N)" },
        { "Back to Prev Choice(&B)", "이전 선택지로 돌아가기(&B)" },
        { "Config(&O)", "설정(&O)" },
        { "Replay Voice(&R)", "음성 다시 듣기(&R)" },
        { "Scenario Select(F11)", "시나리오 선택(F11)" },

        // Text menu
        { "Text(&C)", "텍스트 표시(&C)" },
        { "Text Speed(&C)", "글자 표시 속도(&C)" },
        { "No Wait(&W)", "즉시 표시(&W)" },
        { "Fast(&F)", "빠르게(&F)" },
        { "Normal(&N)", "보통(&N)" },
        { "Slow(&S)", "느리게(&S)" },
        { "All at Once to Page Break(&P)", "페이지 끝까지 한 번에(&P)" },
        { "Read Text Speed(&I)", "이미 읽은 문장(&I)" },
        { "Same as Unread(&M)", "유지(&M)" },
        { "Auto Mode Wait(&D)", "자동 진행 대기 시간(&D)" },
        { "Fast(&1)", "짧게(&1)" },
        { "Faster(&2)", "조금 짧게(&2)" },
        { "Medium(&3)", "보통(&3)" },
        { "Slower(&4)", "조금 길게(&4)" },
        { "Slow(&5)", "길게(&5)" },
        { "Stop Auto on Click(&K)", "클릭하면 자동 진행 정지(&K)" },
        { "Skip Unread Text(&I)", "읽지 않은 대사 건너뛰기(&I)" },
        { "Antialias(&A)", "안티앨리어싱(&A)" },
        { "Font(&F)...", "글꼴(&F) ..." },
        { "Font(&D)...", "글꼴(&D) ..." },

        // Bookmark menu (fallback)
        { "Bookmark(&J)", "책갈피(&J)" },
        { "Load Bookmark(&J)...", "책갈피 불러오기(&J) ..." },
        { "Save Bookmark(&M)...", "책갈피 저장(&M) ..." },
        { "Load Bookmark(&J)", "책갈피 불러오기(&J)" },
        { "Save Bookmark(&M)", "책갈피 저장(&M)" },

        // Help & Troubleshooting menu
        { "Help(&H)", "도움말(&H)" },
        { "Help Index(&I)...", "목차(&I) ..." },
        { "Index(&I)...", "목차(&I) ..." },
        { "About(&A)...", "프로그램 정보(&A) ..." },
        { "Open &Website", "&WEB 사이트 열기" },
        { "Run Support Tool(&S)", "지원 도구 실행(&S)" },
        { "Troubleshooting(&T)", "환경별 오류 방지(&T)" },
        { "Video Display", "영상 표시" },
        { "Auto", "자동 설정" },
        { "Overlay", "오버레이" },
        { "Mixer", "믹서" },
        { "Layer", "레이어" },
        { "Multi-Monitor Fullscreen", "다중 모니터 전체 화면" },
        { "Primary Monitor Only", "항상 주 모니터 사용" },
        { "Auto Pseudo Fullscreen", "주 모니터 여부에 따라 선택" },
        { "Always Pseudo Fullscreen", "항상 가상 최대화로 표시" },
        { "Alternate Fullscreen Switch", "해상도 전환 방식 변경" },
        { "Wait for VSync", "화면 갱신 시 수직 동기화 대기" },
        { "Disable Auto Cursor Move", "마우스 커서 자동 이동 금지" },
        { "Alternate Mouse Wheel Input", "마우스 휠 입력 방식 변경" },
        { "Disable Gamepad", "게임패드 사용 금지" },
        { "Configure Gamepad Buttons", "게임패드 버튼 설정 변경" },
        { "Low Memory Mode", "메모리 절약 모드" },
        { "Version Info(&A)", "버전 정보(&A)" },
        { "Shortcuts(F1)", "단축키 목록(F1)" },
        { "Shortcuts(&S)", "단축키 목록(&S)" },

        // Debug menu (if ever enabled)
        { "Debug(&D)", "디버그(&D)" },
        { "Load Scenario(&L)", "시나리오 불러오기(&L)" },
        { "Load Scenario(&R)", "시나리오 불러오기(&R)" },
        { "Reload Scenario(&R)", "시나리오 다시 불러오기(&R)" },
        { "Restart Scenario(&S)", "현재 시나리오를 처음부터 실행(&S)" },
        { "Jump to Line(&J)", "현재 시나리오의 지정한 줄로 이동(&J)" },
        { "Edit Current Scenario(&E)", "현재 시나리오 편집(&E)" },
        { "Back to Last Checkpoint", "직전 지점으로 돌아가기" },
        { "Select Checkpoint to Return", "이전 지점을 선택해 돌아가기" },
        { "Edit Flags(&F)", "플래그 보기 및 편집(&F)" },
        { "All Seen Mode O&N", "모든 감상 모드 O&N" },
        { "System Reset (Reload Macros)", "시스템 초기화(매크로 다시 읽기)" },
        { "System Reset", "시스템 초기화" },
        { "Restart System", "시스템 재시작" },
        { "Write Bug Report(&B)", "버그 보고서 작성(&B)" },
        { "Show Debug Info(&I)", "디버그 정보 표시(&I)" },
        { "Debug Log Level(&D)", "디버그 로그 수준(&D)" },
        { "Simple(&S)", "기본(&S)" },
        { "Verbose(&D)", "상세(&D)" },
        { "KAGEX Log Window(&X)", "KAGEX 로그 창(&X)" },
        { "Auto Open KAGEX Log(&O)", "KAGEX 로그 자동 열기(&O)" },
        { "Sync KAGEX Log Pos(&M)", "KAGEX 로그 창 함께 이동(&M)" },
        { "Show Env in Debug Info(&C)", "디버그 정보의 환경 항목 표시(&C)" },
        { "Voice Speed(&V)", "음성 재생 속도(&V)" },
        { "1.5x(&F)", "1.5배속(&F)" },
        { "2.0x(&D)", "2배속(&D)" },
        { "2.5x(&E)", "2.5배속(&E)" },
        { "3.0x(&T)", "3배속(&T)" },
        { "Advanced Tools(&T)", "고급 도구(&T)" },
        { "Controller(&S)", "컨트롤러(&S)" },
        { "Console(&C)", "콘솔(&C)" },
        { "Restore Console Pos(&R)", "실행 시 콘솔 위치 보정(&R)" },
        { "Sync Console Pos(&M)", "콘솔 창 함께 이동(&M)" },
        { "Export KAGEX Log by Category(&O)", "분류별 KAGEX 로그 파일 저장(&O)" },
        { "Copy Voice ID(&V)", "음성 번호를 클립보드에 복사(&V)" },
        { "Edit Current Voice Label(&L)", "현재 음성의 라벨 편집(&L)" },
        { "Copy Env Info(&T)", "현재 환경 정보를 클립보드에 복사(&T)" },
        { "Capture Screen(&P)", "현재 화면 캡처(&P)" },
        { "List Unused Resources", "사용하지 않는 리소스 목록 만들기" },
    };

    // Base labels used when KAG replaces (&X) with function keys like Save(F4), Backlog(F12), Config(F3)
    private static readonly Dictionary<string, string> BaseMap = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        { "Save", "저장" },
        { "Load", "불러오기" },
        { "Backlog", "대화 기록" },
        { "Auto Mode", "자동 진행" },
        { "Skip", "건너뛰기" },
        { "Jump to Next Choice", "다음 선택지로 이동" },
        { "Back to Prev Choice", "이전 선택지로 돌아가기" },
        { "Config", "설정" },
        { "Replay Voice", "음성 다시 듣기" },
        { "Toggle Window / Fullscreen", "창 모드\u21D4전체 화면 전환" },
        { "Shortcuts", "단축키 목록" },
        { "Scenario Select", "시나리오 선택" },
        { "Character Volume", "캐릭터별 음량 조절" },
        { "Return to Title", "타이틀로 돌아가기" },
        { "Version Info", "버전 정보" },
    };

    private static readonly Regex ReSlashKey = new Regex(@"(\s+/\s+(?:ESC|[A-Z]))$", RegexOptions.Compiled);
    private static readonly Regex ReBracketPrefix = new Regex(@"^\[([^\]]+)\]\s+(.+)$", RegexOptions.Compiled);
    private static readonly Regex ReFixedSize = new Regex(@"^(\d+\s*x\s*\d+)\s+Fixed Size(\(&F\))?$", RegexOptions.Compiled);
    private static readonly Regex ReFuncKey = new Regex(@"^(.+?)(\(F\d+\))$", RegexOptions.Compiled);

    private static string TranslateMenuText(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return raw;

        // Split off right-aligned shortcut tab (\tShift+S, \tAlt+F4, etc.)
        string tabSuffix = "";
        string core = raw;
        int tabIdx = raw.IndexOf('\t');
        if (tabIdx >= 0)
        {
            core = raw.Substring(0, tabIdx);
            tabSuffix = raw.Substring(tabIdx);
        }

        // Split off " / S", " / ESC" shortcut hint suffix
        string slashSuffix = "";
        Match mSlash = ReSlashKey.Match(core);
        if (mSlash.Success)
        {
            slashSuffix = mSlash.Groups[1].Value;
            core = core.Substring(0, mSlash.Index);
        }

        // Handle leading bracket prefix like "[Video Display] Auto"
        string bracketPrefix = "";
        Match mBr = ReBracketPrefix.Match(core);
        if (mBr.Success)
        {
            string tag = mBr.Groups[1].Value;
            string rest = mBr.Groups[2].Value;
            string koTag;
            if (ExactMap.TryGetValue(tag, out koTag))
            {
                bracketPrefix = "[" + koTag + "] ";
                core = rest;
            }
        }

        string translated = null;
        string val;
        if (ExactMap.TryGetValue(core, out val))
        {
            translated = val;
        }
        else
        {
            Match mFix = ReFixedSize.Match(core);
            if (mFix.Success)
            {
                translated = mFix.Groups[1].Value + " 크기로 고정" + mFix.Groups[2].Value;
            }
            else
            {
                Match mFk = ReFuncKey.Match(core);
                if (mFk.Success && BaseMap.TryGetValue(mFk.Groups[1].Value, out val))
                {
                    translated = val + mFk.Groups[2].Value;
                }
            }
        }

        if (translated == null && bracketPrefix.Length == 0)
            return raw;

        return bracketPrefix + (translated ?? core) + slashSuffix + tabSuffix;
    }

    private static int TranslateMenuTree(IntPtr hMenu)
    {
        if (hMenu == IntPtr.Zero) return 0;
        int changed = 0;
        int count = GetMenuItemCount(hMenu);
        for (int i = 0; i < count; i++)
        {
            var mi = new MENUITEMINFO();
            mi.cbSize = (uint)Marshal.SizeOf(typeof(MENUITEMINFO));
            mi.fMask = MIIM_FTYPE | MIIM_SUBMENU;
            if (!GetMenuItemInfoW(hMenu, (uint)i, true, ref mi)) continue;
            if ((mi.fType & MFT_SEPARATOR) != 0) continue;

            var sb = new StringBuilder(512);
            if (GetMenuStringW(hMenu, (uint)i, sb, sb.Capacity, MF_BYPOSITION) > 0)
            {
                string cur = sb.ToString();
                string next = TranslateMenuText(cur);
                if (!string.Equals(cur, next, StringComparison.Ordinal))
                {
                    var setMi = new MENUITEMINFO();
                    setMi.cbSize = (uint)Marshal.SizeOf(typeof(MENUITEMINFO));
                    setMi.fMask = MIIM_STRING;
                    setMi.dwTypeData = next;
                    setMi.cch = (uint)next.Length;
                    if (SetMenuItemInfoW(hMenu, (uint)i, true, ref setMi))
                        changed++;
                }
            }

            if (mi.hSubMenu != IntPtr.Zero)
                changed += TranslateMenuTree(mi.hSubMenu);
        }
        return changed;
    }

    private static string GetProcessExePath(int pid)
    {
        IntPtr h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
        if (h == IntPtr.Zero) return null;
        try
        {
            var sb = new StringBuilder(1024);
            uint len = (uint)sb.Capacity;
            if (QueryFullProcessImageNameW(h, 0, sb, ref len))
                return Path.GetFullPath(sb.ToString());
        }
        catch { }
        finally { CloseHandle(h); }
        return null;
    }

    private static Process FindTargetProcess(string expectedFullExePath)
    {
        string procName = Path.GetFileNameWithoutExtension(expectedFullExePath);
        foreach (Process p in Process.GetProcessesByName(procName))
        {
            try
            {
                string exe = GetProcessExePath(p.Id);
                if (exe != null && string.Equals(exe, expectedFullExePath, StringComparison.OrdinalIgnoreCase))
                    return p;
            }
            catch { }
            p.Dispose();
        }
        return null;
    }

    private static void SetTitleIfDifferent(IntPtr hwnd, uint pid, string title)
    {
        if (hwnd == IntPtr.Zero) return;
        uint ownerPid;
        GetWindowThreadProcessId(hwnd, out ownerPid);
        if (ownerPid != pid) return;
        var sb = new StringBuilder(512);
        GetWindowTextW(hwnd, sb, sb.Capacity);
        if (!string.Equals(sb.ToString(), title, StringComparison.Ordinal))
            SetWindowTextW(hwnd, title);
    }

    private static void PatchAllWindows(uint pid, string koreanTitle)
    {
        IntPtr h = IntPtr.Zero;
        for (int guard = 0; guard < 1024; guard++)
        {
            h = FindWindowExW(IntPtr.Zero, h, "TTVPWindowForm", null);
            if (h == IntPtr.Zero) break;
            uint wPid;
            GetWindowThreadProcessId(h, out wPid);
            if (wPid != pid) continue;

            var sb = new StringBuilder(512);
            GetWindowTextW(h, sb, sb.Capacity);
            string curTitle = sb.ToString();

            if (string.Equals(curTitle, "Version Info", StringComparison.Ordinal) ||
                string.Equals(curTitle, "버전 정보", StringComparison.Ordinal))
            {
                SetWindowTextW(h, "버전 정보");
            }
            else if (curTitle.Length > 0 && !string.Equals(curTitle, "Notice", StringComparison.Ordinal))
            {
                SetTitleIfDifferent(h, pid, koreanTitle);
                SetTitleIfDifferent(GetWindow(h, GW_OWNER), pid, koreanTitle);
            }

            IntPtr hMenu = GetMenu(h);
            if (hMenu != IntPtr.Zero)
            {
                if (TranslateMenuTree(hMenu) > 0)
                    DrawMenuBar(h);
            }
        }
    }

    private static string QuoteArgs(string[] args)
    {
        if (args == null || args.Length == 0) return "";
        var sb = new StringBuilder();
        for (int i = 0; i < args.Length; i++)
        {
            if (i > 0) sb.Append(' ');
            string a = args[i] ?? "";
            if (a.IndexOfAny(new[] { ' ', '\t', '"' }) >= 0)
                sb.Append('"').Append(a.Replace("\"", "\\\"")).Append('"');
            else
                sb.Append(a);
        }
        return sb.ToString();
    }

    private static void TouchForManifestCacheIfNeeded(string exePath)
    {
        try
        {
            if (Environment.OSVersion.Version.Build < 20348) return; // Windows 11+ (activeCodePage=ja-JP)
            if (!File.Exists(exePath)) return;
            string manifestPath = exePath + ".manifest";
            if (!File.Exists(manifestPath)) return;
            // If the EXE predates the copied .exe.manifest, Windows 11's SxS cache may remember a pre-patch launch.
            // Updating LastWriteTimeUtc once invalidates the SxS cache with zero byte changes (SHA-256 unchanged).
            DateTime exeTime = File.GetLastWriteTimeUtc(exePath);
            DateTime manTime = File.GetLastWriteTimeUtc(manifestPath);
            if (exeTime < manTime)
            {
                File.SetLastWriteTimeUtc(exePath, DateTime.UtcNow);
            }
        }
        catch { }
    }

    private static string FolderMutexName(string root)
    {
        using (var sha = SHA256.Create())
        {
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(root.ToLowerInvariant()));
            var sb = new StringBuilder("Local\\RuitomoKoStart_");
            for (int i = 0; i < 8; i++) sb.Append(hash[i].ToString("x2"));
            return sb.ToString();
        }
    }

    [STAThread]
    private static int Main(string[] args)
    {
        string root = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory).TrimEnd('\\');
        string cfgPath = Path.Combine(root, "Start-Korean.cfg");
        if (!File.Exists(cfgPath))
        {
            MessageBox.Show("Start-Korean.cfg 파일이 없습니다. 패치 폴더의 모든 파일을 게임 폴더에 복사해 주세요.", "루이토모 한국어 패치", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return 1;
        }

        var cfgList = new List<string>();
        foreach (string rawLine in File.ReadAllLines(cfgPath, Encoding.UTF8))
        {
            string trimmed = rawLine.Trim();
            if (trimmed.Length > 0) cfgList.Add(trimmed);
        }
        if (cfgList.Count < 3)
        {
            MessageBox.Show("Start-Korean.cfg 형식이 올바르지 않습니다.", "루이토모 한국어 패치", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return 1;
        }

        string targetExe = Path.GetFullPath(Path.Combine(root, cfgList[0]));
        string launcherExe = Path.GetFullPath(Path.Combine(root, cfgList[1]));
        string koreanTitle = cfgList[2];

        // Check VC++ x86 runtime (required by KirikiriTools version.dll)
        string sysDir = Environment.Is64BitOperatingSystem
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SysWOW64")
            : Environment.GetFolderPath(Environment.SpecialFolder.System);
        if (!File.Exists(Path.Combine(sysDir, "MSVCP140.dll")) || !File.Exists(Path.Combine(sysDir, "VCRUNTIME140.dll")))
        {
            MessageBox.Show(
                "Microsoft Visual C++ 2015-2022 재배포 가능 패키지 (x86)가 필요합니다.\nMicrosoft 공식 홈페이지에서 vc_redist.x86.exe를 설치한 뒤 다시 실행해 주세요.",
                "루이토모 한국어 패치",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return 1;
        }

        bool createdNew;
        using (var mutex = new Mutex(true, FolderMutexName(root), out createdNew))
        {
            if (!createdNew) return 0; // Bridge already active for this game folder

            string fontPath = Path.Combine(root, "ko-fonts", "NotoSansKR-VF.ttf");
            bool fontLoaded = false;
            try
            {
                if (File.Exists(fontPath))
                {
                    try
                    {
                        fontLoaded = AddFontResourceExW(fontPath, 0, IntPtr.Zero) > 0;
                        if (fontLoaded) SendNotifyMessageW(HWND_BROADCAST, WM_FONTCHANGE, IntPtr.Zero, IntPtr.Zero);
                    }
                    catch { fontLoaded = false; }
                }

                Process game = FindTargetProcess(targetExe);
                if (game == null)
                {
                    string toLaunch = File.Exists(launcherExe) ? launcherExe : (File.Exists(targetExe) ? targetExe : null);
                    if (toLaunch == null)
                    {
                        MessageBox.Show("실행 파일을 찾을 수 없습니다: " + Path.GetFileName(launcherExe) + "\n게임이 설치된 폴더에 패치 파일을 복사해 주세요.", "루이토모 한국어 패치", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return 1;
                    }

                    TouchForManifestCacheIfNeeded(launcherExe);
                    if (!string.Equals(targetExe, launcherExe, StringComparison.OrdinalIgnoreCase))
                        TouchForManifestCacheIfNeeded(targetExe);

                    var psi = new ProcessStartInfo
                    {
                        FileName = toLaunch,
                        Arguments = QuoteArgs(args),
                        WorkingDirectory = root,
                        UseShellExecute = false,
                    };
                    Process.Start(psi);

                    DateTime deadline = DateTime.UtcNow.AddSeconds(60);
                    while (DateTime.UtcNow < deadline)
                    {
                        game = FindTargetProcess(targetExe);
                        if (game != null) break;
                        Thread.Sleep(150);
                    }
                    if (game == null) return 0;
                }

                using (game)
                {
                    uint pid = (uint)game.Id;
                    while (!game.HasExited)
                    {
                        try { PatchAllWindows(pid, koreanTitle); } catch { }
                        Thread.Sleep(35);
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("실행 중 오류가 발생했습니다:\n" + ex.Message, "루이토모 한국어 패치", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 1;
            }
            finally
            {
                if (fontLoaded)
                {
                    try
                    {
                        RemoveFontResourceExW(fontPath, 0, IntPtr.Zero);
                        SendNotifyMessageW(HWND_BROADCAST, WM_FONTCHANGE, IntPtr.Zero, IntPtr.Zero);
                    }
                    catch { }
                }
            }
        }
    }
}
