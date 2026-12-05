using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Threading;

class KoreanMenuBridge {
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
 struct MII { public uint cbSize,fMask,fType,fState,wID; public IntPtr hSubMenu,hbmpChecked,hbmpUnchecked,dwItemData; [MarshalAs(UnmanagedType.LPWStr)] public string dwTypeData; public uint cch; public IntPtr hbmpItem; }
 [DllImport("user32.dll")] static extern bool IsWindow(IntPtr w);
 [DllImport("user32.dll")] static extern IntPtr GetMenu(IntPtr w);
 [DllImport("user32.dll")] static extern IntPtr GetSubMenu(IntPtr m,int p);
 [DllImport("user32.dll")] static extern int GetMenuItemCount(IntPtr m);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool GetMenuItemInfoW(IntPtr m,uint p,bool byPos,ref MII v);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool SetMenuItemInfoW(IntPtr m,uint p,bool byPos,ref MII v);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetMenuStringW(IntPtr m,uint p,StringBuilder b,int n,uint f);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out uint p);
 [DllImport("user32.dll")] static extern bool DrawMenuBar(IntPtr w);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool SetWindowTextW(IntPtr w,string s);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowTextW(IntPtr w,StringBuilder b,int n);
 [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr w,uint cmd);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr FindWindowExW(IntPtr parent,IntPtr after,string cls,string title);
 // fv 검수 고침(2026-12-04): 제목을 붙을 때 한 번만 쓰지 않고, 다를 때마다 다시 쓴다.
 // 게임 창(TTVPWindowForm)뿐 아니라 그 소유 창(TApplication — 작업 표시줄 단추·Alt+Tab 에 나오는 창)도 같은 제목으로.
 static void Titles(IntPtr w,uint pid,string t) {
  foreach(IntPtr h in new[]{w,GetWindow(w,4)}) {
   if(h==IntPtr.Zero)continue;uint p;GetWindowThreadProcessId(h,out p);if(p!=pid)continue;
   var sb=new StringBuilder(512);GetWindowTextW(h,sb,512);
   if(sb.ToString()!=t)SetWindowTextW(h,t);
  }
 }
 static string Root=AppDomain.CurrentDomain.BaseDirectory;
 static HashSet<string> Seen=new HashSet<string>();
 static string Hash(string p) { using(var f=File.OpenRead(p))using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(f)).Replace("-","").ToLowerInvariant(); }
 static void Log(string s) { try { File.AppendAllText(Path.Combine(Root,"KoreanMenuBridge.log"),DateTime.UtcNow.ToString("o")+" "+s+"\r\n",Encoding.UTF8); }catch{} }
 static void Menus(IntPtr menu,string path,Dictionary<string,IntPtr> all) {
  if(menu==IntPtr.Zero)return;all[path]=menu;int n=0;
  for(int i=0;i<GetMenuItemCount(menu);i++){
   var mi=new MII();mi.cbSize=(uint)Marshal.SizeOf(typeof(MII));mi.fMask=0x100|4;
   if(!GetMenuItemInfoW(menu,(uint)i,true,ref mi))return;
   if((mi.fType&0x800)!=0)continue;
   Menus(mi.hSubMenu,path+"."+n,all);n++;
  }
 }
 static IntPtr Ptr(string s) { return new IntPtr(unchecked((long)(uint)long.Parse(s))); }
 // 주 세션 고침(2026-12-04): 게임이 따로 만드는 창도 고친다.
 //  - 모니터가 둘 이상이면 전체 화면이 「가상 최대화」가 된다. 그때는 게임 창의 메뉴가 꺼지고, 화면 맨 위에 마우스를 대거나
 //    Alt·F10 을 누를 때마다 새 창(menus.tjs 의 PopupMenuWindow)에 메뉴를 통째로 복사해 띄운다. 그 메뉴도 엔진이 ANSI 로 만들어 한글이 「?」가 된다.
 //  - 「버전 정보」 창(따로 만든 게임 창)의 제목도 같은 길로 「?? ??」가 된다.
 // 그런 창은 뜰 때마다 새로 만들어지므로 15ms 간격으로 훑는다. 한 번 다 입힌 (창, 메뉴)는 250ms 마다의 전체 확인에만 맡긴다.
 static Encoding Sjis=Encoding.GetEncoding(932);
 static string Ansi(string s) { return Sjis.GetString(Sjis.GetBytes(s)); }
 static string[] SubTitles={"버전 정보"};
 class Mark { public IntPtr menu; public int tries; }
 static Dictionary<IntPtr,Mark> Marks=new Dictionary<IntPtr,Mark>();
 // 한 창의 메뉴에 TSV 의 유니코드 캡션을 입힌다. 항목 수·하위 메뉴 유무가 맞고 지금 글자가 그 캡션(또는 그 CP932 변환)인 묶음만 고친다.
 static int Apply(IntPtr w,string[] lines,bool log,out int eligible,out int skipped) {
  eligible=0;skipped=0;
  var valid=new Dictionary<string,IntPtr>();Menus(GetMenu(w),"r",valid);
  var groups=new Dictionary<IntPtr,List<string[]>>();
  foreach(string line in lines.Skip(2)) {
   var a=line.Split(new[]{'\t'},5);
   if(a.Length>=3 && a[0]=="G"){IntPtr h;if(valid.TryGetValue(a[1],out h))groups[h]=new List<string[]>();}
   else if(a.Length==5 && a[0]=="I"){IntPtr h;if(valid.TryGetValue(a[1],out h)&&groups.ContainsKey(h))groups[h].Add(a);}
  }
  int changed=0;
  foreach(var pair in groups) {
   var positions=new List<int>();var submenu=new List<bool>();
   int count=GetMenuItemCount(pair.Key);
   for(int i=0;i<count;i++) {
    var mi=new MII();mi.cbSize=(uint)Marshal.SizeOf(typeof(MII));mi.fMask=0x100|4;
    if(!GetMenuItemInfoW(pair.Key,(uint)i,true,ref mi))continue;
    if((mi.fType&0x800)==0){positions.Add(i);submenu.Add(mi.hSubMenu!=IntPtr.Zero);}
   }
   if(positions.Count!=pair.Value.Count){skipped++;continue;}
   bool shape=true;for(int j=0;j<positions.Count;j++)if(submenu[j]!=(pair.Value[j][3]=="1"))shape=false;
   if(!shape){skipped++;continue;}
   for(int j=0;j<positions.Count;j++) {
    string cap=pair.Value[j][4];var sb=new StringBuilder(2048);
    GetMenuStringW(pair.Key,(uint)positions[j],sb,2048,0x400);
    string ansi=Ansi(cap);
    if(sb.ToString()!=cap && sb.ToString()!=ansi) { shape=false;string info="MISMATCH native=["+sb+"] unicode=["+cap+"] ansi=["+ansi+"]";if(log&&Seen.Add(info))Log(info); }
   }
   if(!shape){skipped++;continue;}
   for(int j=0;j<positions.Count;j++) {
    string caption=pair.Value[j][4];var sb=new StringBuilder(2048);GetMenuStringW(pair.Key,(uint)positions[j],sb,2048,0x400);eligible++;
    if(sb.ToString()==caption)continue;
    var mi=new MII();mi.cbSize=(uint)Marshal.SizeOf(typeof(MII));mi.fMask=0x40;mi.dwTypeData=caption;mi.cch=(uint)caption.Length;
    if(SetMenuItemInfoW(pair.Key,(uint)positions[j],true,ref mi))changed++;
   }
  }
  if(changed>0)DrawMenuBar(w);
  return changed;
 }
 // 게임 프로세스의 게임 창(TTVPWindowForm)을 모두 훑는다. full=전체 확인(주 창의 메뉴는 Main 이 바로 앞에서 입혔으므로 건너뛴다).
 static void Extra(IntPtr main,uint pid,string[] lines,bool full) {
  var live=new HashSet<IntPtr>();IntPtr h=IntPtr.Zero;
  for(int guard=0;guard<4096;guard++) {
   h=FindWindowExW(IntPtr.Zero,h,"TTVPWindowForm",null);if(h==IntPtr.Zero)break;
   uint p;GetWindowThreadProcessId(h,out p);if(p!=pid)continue;
   live.Add(h);
   if(h!=main) {
    var sb=new StringBuilder(512);GetWindowTextW(h,sb,512);string cur=sb.ToString();
    if(cur.IndexOf('?')>=0)foreach(string t in SubTitles)if(cur==Ansi(t)){SetWindowTextW(h,t);break;}
   }
   if(h==main && full)continue;
   IntPtr m=GetMenu(h);
   if(m==IntPtr.Zero){Marks.Remove(h);continue;}
   Mark k;
   if(!Marks.TryGetValue(h,out k)||k.menu!=m){k=new Mark();k.menu=m;k.tries=8;Marks[h]=k;}
   if(!full && k.tries<=0)continue;
   int eligible,skipped;Apply(h,lines,false,out eligible,out skipped);
   if(skipped==0 && eligible>0)k.tries=0;else if(!full)k.tries--;
  }
  if(Marks.Count>0)foreach(IntPtr gone in Marks.Keys.Where(x=>!live.Contains(x)).ToList())Marks.Remove(gone);
 }
 [STAThread] static int Main() {
  try {
   var cfg=File.ReadAllLines(Path.Combine(Root,"KoreanMenuBridge.cfg"),Encoding.UTF8);
   string exe=Path.GetFullPath(Path.Combine(Root,cfg[0]));
   if(!exe.StartsWith(Path.GetFullPath(Root),StringComparison.OrdinalIgnoreCase)||Hash(exe)!=cfg[1]) {Log("STOP executable hash mismatch");return 2;}
   DateTime deadline=DateTime.UtcNow.AddSeconds(50);uint acceptedPid=0;IntPtr acceptedWindow=IntPtr.Zero;int lastChanged=-1;string[] cached=null;IntPtr current=IntPtr.Zero;
   while(true) {
    if(acceptedPid!=0 && !IsWindow(acceptedWindow)) {
     try { if(Process.GetProcessById((int)acceptedPid).HasExited)break; }catch {break;}
    }
    if(acceptedPid==0 && DateTime.UtcNow>deadline){Log("STOP no verified game window");return 3;}
    try {
     string[] lines=File.ReadAllLines(Path.Combine(Root,"KoreanMenuState.tsv"),Encoding.Unicode);
     if(lines.Length<3 || lines[0]!="RUITOMO_MENU_V1"){Thread.Sleep(100);continue;}
     IntPtr w=Ptr(lines[1]);uint pid;GetWindowThreadProcessId(w,out pid);
     if(!IsWindow(w)||pid==0){Thread.Sleep(100);continue;}
     if(pid!=acceptedPid) {
      var p=Process.GetProcessById((int)pid);
      if(!String.Equals(Path.GetFullPath(p.MainModule.FileName),exe,StringComparison.OrdinalIgnoreCase)){Thread.Sleep(100);continue;}
      acceptedPid=pid;acceptedWindow=w;Marks.Clear();Log("Attached verified game pid="+pid);
     }
     acceptedWindow=w;Titles(w,pid,cfg[2]);
     int eligible,skipped;int changed=Apply(w,lines,true,out eligible,out skipped);
     if(lastChanged<0 || (changed>0&&changed!=lastChanged)){Log("Unicode captions applied="+changed+" eligible="+eligible);lastChanged=changed;}
     cached=lines;current=w;
     Extra(w,pid,lines,true);
    }catch(IOException){}catch(ArgumentException){}catch(InvalidOperationException){}catch(Exception e){Log(e.GetType().Name+": "+e.Message);}
    // 전체 확인(250ms) 사이에는 15ms 간격으로 새로 뜬 창과 새로 만들어진 메뉴만 훑는다.
    var sw=Stopwatch.StartNew();
    do {
     Thread.Sleep(15);
     if(acceptedPid!=0 && cached!=null) { try { Extra(current,acceptedPid,cached,false); }catch(Exception x){string info="Extra "+x.GetType().Name+": "+x.Message;if(Seen.Add(info))Log(info);} }
    } while(sw.ElapsedMilliseconds<235);
   }
   Log("Game closed");return 0;
  }catch(Exception e){Log("STOP "+e);return 1;}
 }
}

