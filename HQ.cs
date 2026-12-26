using Microsoft.Win32;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

using System;
using System.Runtime.InteropServices;
[assembly: AssemblyTitle("小米耳机 · 高音质模式")]
[assembly: AssemblyVersion("0.1.1.2")]
[ComImport, Guid("f8679f50-850a-41cf-9c72-430f290290c8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPolicy {
 void a();void b();void c();void d();void e();void f();void g();void h();void i();void j();
 void SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)]string id,int role);
 void SetEndpointVisibility([MarshalAs(UnmanagedType.LPWStr)]string id,int visible);
}
class Stereo {
    static readonly string[] names = { "REDMI Buds 8 Pro", "Redmi Buds 6", "REDMI 头戴降噪耳机" };
    static readonly string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XiaomiEarbuds-HQ");
    static readonly string child = Path.Combine(dir, "XiaomiEarbuds-ZH.exe");
    static readonly string flag = Path.Combine(dir, "hq-enabled");
    static bool enabled;
    static NotifyIcon tray;
    static ToolStripMenuItem toggle;
    static string report;
    static IPolicy policy;

    // Keep COM activation lazy so status checks never need write access.
    static void SetVisible(string id, bool visible) {
        if (policy == null)
            policy = (IPolicy)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")));
        policy.SetEndpointVisibility(id, visible ? 1 : 0);
    }

    static bool Disabled(RegistryKey key) {
        return ((int)key.GetValue("DeviceState", 0) & 0x10000000) != 0;
    }

    static bool Check(bool apply, bool restore) {
        var results = new List<string>();
        int count = 0, good = 0;
        foreach (string flow in new[]{"Capture","Render"}) {
            using (var root = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\" + flow)) {
                if (root == null) continue;
                foreach (string g in root.GetSubKeyNames()) {
                    using (var k = root.OpenSubKey(g))
                    using (var p = k == null ? null : k.OpenSubKey("Properties")) {
                        if (p == null) continue;
                        string label = p.GetValue("{b3f8fa53-0004-438e-9003-51a46e139bfc},26") as string;
                        string model = names.FirstOrDefault(x => String.Equals(x+" Hands-Free", label, StringComparison.OrdinalIgnoreCase));
                        if (model == null) continue;
                        bool input = flow == "Capture";
                        string id = (input ? "{0.0.1.00000000}." : "{0.0.0.00000000}.") + g;
                        string line = model + (input ? " · 免提麦克风" : " · 免提播放");
                        string marker = Path.Combine(dir, flow + g + ".managed");
                        count++;
                        try {
                            // Restore only endpoints that HQ found enabled and disabled itself.
                            if (apply && !Disabled(k)) {
                                File.WriteAllText(marker, "managed");
                                SetVisible(id, false);
                            }
                            if (restore && File.Exists(marker)) {
                                if (Disabled(k)) SetVisible(id, true);
                                if (!Disabled(k)) File.Delete(marker);
                            }
                            bool hidden = Disabled(k);
                            if (enabled ? hidden : !File.Exists(marker)) good++;
                            results.Add(line + (hidden ? "    已停用" : "    未停用"));
                        } catch (Exception ex) { results.Add(line + "    " + ex.Message); }
                    }
                }
            }
        }
        if (count == 0) results.Add("未找到匹配的 Hands-Free 通道。");
        report = String.Join("\r\n", results) + "\r\n\r\n仅管理匹配的蓝牙免提通道，保留立体声与 USB 音频。";
        if (tray != null) {
            tray.Text = "小米耳机 · 高音质模式" + (enabled ? "已开启 "+good+"/"+count : "已关闭");
            toggle.Checked = enabled;
        }
        return count > 0 && good == count;
    }

    // Only open the local dialog. Network requests cannot change audio settings.
    static System.Net.Sockets.TcpListener listener;
    static void Listen(Control dispatcher) {
        listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback,49871);
        try { listener.Start(4); } catch (System.Net.Sockets.SocketException) { return; }
        var worker = new System.Threading.Thread(delegate() {
            while(true) {
                try {
                    using (var client = listener.AcceptTcpClient())
                    using (var stream = client.GetStream()) {
                        stream.ReadTimeout = 1000;
                        stream.WriteTimeout = 1000;
                        byte[] data = new byte[8192];
                        int n = 0;
                        string text = "";
                        while (n < data.Length && !text.Contains("\r\n\r\n")) {
                            int read = stream.Read(data,n,data.Length-n);
                            if(read==0) break;
                            n += read;
                            text = System.Text.Encoding.ASCII.GetString(data,0,n);
                        }
                        string origin = new[]{"http://tauri.localhost","https://tauri.localhost"}.FirstOrDefault(
                            o=>text.IndexOf("\r\nOrigin: "+o+"\r\n",StringComparison.OrdinalIgnoreCase)>=0);
                        if (origin==null || !text.StartsWith("POST /hq HTTP/1.1\r\n") ||
                            !text.Contains("\r\nHost: 127.0.0.1:49871\r\n")) continue;
                        byte[] reply = System.Text.Encoding.ASCII.GetBytes("HTTP/1.1 204 No Content\r\nAccess-Control-Allow-Origin: "+origin+"\r\nConnection: close\r\n\r\n");
                        stream.Write(reply,0,reply.Length);
                        dispatcher.BeginInvoke(new Action(Display));
                    }
                } catch (IOException) { continue; }
                  catch (Exception) { break; }
            }
        });
        worker.IsBackground=true;
        worker.Start();
    }
    static bool showing;
    static void Display() {
        if(showing) return;
        showing = true;
        try {
            Check(false,false);
            string action = enabled ? "关闭 HQ，恢复由 HQ 停用的通道" : "开启 HQ，停用匹配的免提麦克风和播放通道";
            using(var f=new Form()){
                f.Text="HQ 高音质模式";
                f.StartPosition=FormStartPosition.CenterScreen;
                f.FormBorderStyle=FormBorderStyle.FixedDialog;
                f.MaximizeBox=false; f.MinimizeBox=false;
                f.Font=new Font("Microsoft YaHei UI",10);
                f.ClientSize=new Size(490,388);
                var title=new Label { Text=enabled?"高音质模式已开启":"高音质模式已关闭", Font=new Font(f.Font.FontFamily,15,FontStyle.Bold), ForeColor=Color.FromArgb(22,92,217), AutoSize=true,Left=20,Top=16};
                var info=new TextBox {Text=report, ReadOnly=true, Multiline=true, ScrollBars=ScrollBars.Vertical, Left=24, Top=62, Width=442,Height=196};
                var note=new Label { Text="开启后无法使用匹配耳机的蓝牙麦克风。退出应用后设置仍保留，需要通话时请先关闭 HQ。",Left=22,Top=272,Width=448,Height=52};
                var change=new Button {Text=action, Left=22,Top=332,Width=350,Height=38,DialogResult=DialogResult.OK};
                var cancel=new Button {Text="返回", Left=380,Top=332,Width=86,Height=38,DialogResult=DialogResult.Cancel};
                f.CancelButton=cancel;
                f.Controls.AddRange(new Control[]{title,info,note,change,cancel});
                f.Shown+=delegate{cancel.Focus();f.Activate();};
                if(f.ShowDialog()==DialogResult.OK) {
                    if(enabled) File.Delete(flag); else File.WriteAllText(flag,"on");
                    enabled=!enabled;
                    bool ok=Check(enabled,!enabled);
                    MessageBox.Show(report,ok?"HQ 设置已更新":"请核对通道状态");
                }
            }
        } catch(Exception ex) {MessageBox.Show(ex.Message);}
        finally {showing=false;}
    }
 [DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr h);
 static Icon Badge(){
 using(var b=new Bitmap(64,64))
 using(var g=Graphics.FromImage(b))
 using(var brush=new SolidBrush(Color.FromArgb(31,94,218)))
 using(var font=new Font("Segoe UI",34,FontStyle.Bold,GraphicsUnit.Pixel)){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 g.FillEllipse(brush,0,0,64,64);
 g.DrawString("HQ",font,Brushes.White,new RectangleF(-3,-2,70,66),new StringFormat(){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center});
 IntPtr handle=b.GetHicon();try{return (Icon)Icon.FromHandle(handle).Clone();}finally{DestroyIcon(handle);}
 }}
 static void Prepare(){
 Directory.CreateDirectory(dir);
 using(var resource=Assembly.GetExecutingAssembly().GetManifestResourceStream("Earbuds"))
 using(var sha=SHA256.Create()){
 if(File.Exists(child))using(var f=File.OpenRead(child)){if(sha.ComputeHash(f).SequenceEqual(sha.ComputeHash(resource)))return;}
 resource.Position=0;
 using(var f=File.Create(child))resource.CopyTo(f);
 }
 }
 [STAThread]static int Main(string[] args){
 bool audit=args.Contains("--status");
 try{
 enabled=File.Exists(flag);
 if(audit){if(args.Length!=2)return 2;bool ok=Check(false,false);File.WriteAllText(args[1],report);return ok?0:1;}
 Application.EnableVisualStyles();
 bool first;
 using(var gate=new System.Threading.Mutex(true,@"Local\XiaomiEarbudsHQ_0112",out first)){
 if(first){Prepare();}
 var proc=Process.Start(new ProcessStartInfo(child,args.Contains("--minimized")?"--minimized":""){WorkingDirectory=dir,UseShellExecute=false});
 if(!first)return 0;
 using(tray=new NotifyIcon())
 using(var menu=new ContextMenuStrip())
 using(var timer=new Timer()){
 tray.Icon=Badge();
 toggle=new ToolStripMenuItem("高音质模式（停用蓝牙免提）");
 toggle.Click+=delegate{Display();};
 menu.Items.Add(toggle);
 
 menu.Items.Add("打开小米耳机",null,delegate{Process.Start(child);});
 tray.ContextMenuStrip=menu;tray.DoubleClick+=delegate{Display();};
 Check(enabled,!enabled);tray.Visible=true; var dispatcher=new Control(); dispatcher.CreateControl(); Listen(dispatcher);
 timer.Interval=8000;timer.Tick+=delegate{
 if(proc.HasExited){tray.Visible=false;Application.ExitThread();return;}
 try{Check(enabled,!enabled);}catch{tray.Text="小米耳机 · 请检查音频通道";}
 };
 proc.EnableRaisingEvents=true;proc.Exited+=delegate{Application.Exit();};
 timer.Start();if(!proc.HasExited)Application.Run();
 }
 }
 return 0;
 }catch(Exception e){if(!audit)MessageBox.Show(e.Message,"小米耳机");return 2;}
 }
}





