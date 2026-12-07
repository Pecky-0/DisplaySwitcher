using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Xml.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

class DisplayWindow : Form {
 ComboBox screens=new ComboBox(), resolutions=new ComboBox();
 Label current=new Label(), status=new Label();
 Button apply=new Button(), restore=new Button(), refresh=new Button();
 DisplayNative.Device[] devices=new DisplayNative.Device[0];
 readonly Dictionary<string,Choice> remembered=new Dictionary<string,Choice>();
 readonly string preferencesPath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"resolution-preferences.xml");
 void ReadPreferences(){
  try{if(!File.Exists(preferencesPath))return;
   foreach(var item in XDocument.Load(preferencesPath).Root.Elements("display")){
    int w,h;string key=(string)item.Attribute("id");
    if(!string.IsNullOrEmpty(key)&&int.TryParse((string)item.Attribute("width"),out w)&&int.TryParse((string)item.Attribute("height"),out h)&&w>0&&h>0)remembered[key]=new Choice{W=w,H=h};
   }
  }catch(Exception){status.Text="无法读取分辨率偏好，将使用默认选择。";}
 }
 void RememberSelection(){
  if(screens.SelectedIndex<0)return;var choice=resolutions.SelectedItem as Choice;if(choice==null)return;
  remembered[DisplayNative.Monitor(devices[screens.SelectedIndex].name)]=choice;
  try{
   var document=new XDocument(new XElement("preferences",remembered.Select(p=>new XElement("display",new XAttribute("id",p.Key),new XAttribute("width",p.Value.W),new XAttribute("height",p.Value.H)))));
   string temporary=preferencesPath+".tmp";document.Save(temporary);
   if(File.Exists(preferencesPath))File.Replace(temporary,preferencesPath,null);else File.Move(temporary,preferencesPath);
  }catch(Exception){status.Text="已记住本次选择，但无法保存到文件；请检查软件目录的写入权限。";}
 }
 class Choice { public int W,H; public override string ToString(){return W+" × "+H;} }
 public DisplayWindow(){
  Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  Text="显示器分辨率助手"; ClientSize=new Size(640,445); MinimumSize=new Size(656,484); StartPosition=FormStartPosition.CenterScreen;
  Font=new Font("Microsoft YaHei UI",10); BackColor=Color.FromArgb(246,248,252); AutoScaleMode=AutoScaleMode.Dpi;
  var title=new Label {Text="显示器分辨率助手",Font=new Font(Font.FontFamily,20,FontStyle.Bold),Location=new Point(28,24),Size=new Size(550,42)};
  var hint=new Label {Text="游戏分辨率随时切换，所有屏幕自动匹配最高刷新率",Location=new Point(30,75),Size=new Size(575,28),ForeColor=Color.DimGray};
  Controls.Add(title);Controls.Add(hint);
  Controls.Add(new Label {Text="选择显示器",Location=new Point(30,125),Size=new Size(110,26)});
  screens.SetBounds(145,121,350,32);screens.DropDownStyle=ComboBoxStyle.DropDownList;
  refresh.Text="刷新列表";refresh.SetBounds(505,120,105,34);
  current.SetBounds(145,165,465,30);current.ForeColor=Color.FromArgb(70,85,110);
  Controls.Add(new Label {Text="目标分辨率",Location=new Point(30,218),Size=new Size(110,26)});
  resolutions.SetBounds(145,213,350,32);resolutions.DropDownStyle=ComboBoxStyle.DropDownList;
  apply.Text="调整分辨率";apply.SetBounds(145,274,215,48);apply.BackColor=Color.FromArgb(42,97,220);apply.ForeColor=Color.White;apply.FlatStyle=FlatStyle.Flat;
  restore.Text="还原至最高分辨率";restore.SetBounds(375,274,235,48);
  status.SetBounds(30,350,580,70);status.Text="还原将所选屏幕设为驱动支持的最高分辨率。\n点击按钮直接生效，同时设置所有屏幕最高刷新率。";
  Controls.AddRange(new Control[]{screens,resolutions,refresh,current,apply,restore,status});
  screens.SelectedIndexChanged+=(s,e)=>LoadModes();refresh.Click+=(s,e)=>Reload();apply.Click+=(s,e)=>Change(false);restore.Click+=(s,e)=>Change(true);
  ReadPreferences();
  resolutions.SelectionChangeCommitted+=(s,e)=>RememberSelection();
  Shown+=(s,e)=>Reload();
 }
 void Reload(){try{
  string selected=screens.SelectedIndex>=0?devices[screens.SelectedIndex].name:null;
  devices=DisplayNative.Devices();screens.Items.Clear();
  foreach(var d in devices){var mon=DisplayNative.Monitor(d.name).Split(' ');string id=mon[mon.Length-1];var parts=id.Split('\\');if(parts.Length>1)id=parts[1];screens.Items.Add(d.name.Replace("\\\\.\\","")+" · "+id);}
  if(devices.Length>0){int i=Array.FindIndex(devices,d=>d.name==selected);screens.SelectedIndex=i<0?0:i;}else{resolutions.Items.Clear();current.Text="未检测到活动显示器";}
  apply.Enabled=restore.Enabled=devices.Length>0;
 }catch(Exception ex){Error(ex);}}
 void LoadModes(){try{
  if(screens.SelectedIndex<0)return;var name=devices[screens.SelectedIndex].name;var c=DisplayNative.Current(name);
  current.Text="当前："+c.width+" × "+c.height+"  /  "+c.frequency+" Hz";
  resolutions.Items.Clear();
  var modes=DisplayNative.Modes(name).Where(m=>m.bits==c.bits&&(m.flags&2)==0).Select(m=>new {W=m.width,H=m.height}).Distinct().OrderByDescending(m=>m.W).ThenByDescending(m=>m.H);
  Choice saved;remembered.TryGetValue(DisplayNative.Monitor(name),out saved);
  int chosen=0,savedIndex=-1;foreach(var m in modes){int i=resolutions.Items.Add(new Choice{W=m.W,H=m.H});if(m.W==1600&&m.H==900)chosen=i;if(saved!=null&&m.W==saved.W&&m.H==saved.H)savedIndex=i;}
  if(savedIndex>=0)chosen=savedIndex;
  if(resolutions.Items.Count>0)resolutions.SelectedIndex=chosen;
 }catch(Exception ex){Error(ex);}}
 void Error(Exception ex){status.Text=ex.Message;MessageBox.Show(this,ex.Message,"无法完成操作",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 static void Check(int result,string operation){if(result!=0)throw new Exception(operation+"失败，驱动返回代码 "+result+"。"+(result==-2?"驱动不接受这个分辨率、刷新率或模式参数组合。":"显示驱动未能完成请求。")+"");}
 void Change(bool reset){
  if(screens.SelectedIndex<0)return;var choice=resolutions.SelectedItem as Choice;if(!reset&&choice==null)return;
  var before=new Dictionary<string,DisplayNative.Mode>();var plan=new Dictionary<string,DisplayNative.Mode>();bool started=false,keep=false;
  apply.Enabled=restore.Enabled=refresh.Enabled=screens.Enabled=resolutions.Enabled=false;
  try{
   string target=devices[screens.SelectedIndex].name;
   foreach(var d in DisplayNative.Devices()){
    var c=DisplayNative.Current(d.name);before[d.name]=c;int w=c.width,h=c.height;
    if(d.name==target){
     if(reset){
      var highest=DisplayNative.Modes(d.name).Where(m=>m.bits==c.bits&&(m.flags&2)==0&&m.width>0&&m.height>0)
       .OrderByDescending(m=>(long)m.width*m.height).ThenByDescending(m=>m.width).ThenByDescending(m=>m.height).ThenByDescending(m=>m.frequency).ToArray();
      if(highest.Length==0)throw new Exception("未找到所选显示器支持的分辨率，未修改显示设置。");
      w=highest[0].width;h=highest[0].height;
     }else{w=choice.W;h=choice.H;}
    }
    var modes=DisplayNative.Modes(d.name).Where(m=>m.width==w&&m.height==h&&m.bits==c.bits&&(m.flags&2)==0).OrderByDescending(m=>m.frequency).ToArray();
    if(modes.Length==0)throw new Exception(d.name+" 不支持 "+w+" × "+h+"，未修改显示设置。");
    var selected=modes[0]; selected.x=c.x; selected.y=c.y; selected.orientation=c.orientation; selected.extra=0; selected.fields=0x5C00A0; c=selected;
    Check(DisplayNative.Test(d.name,c),"检测 "+d.name+" 的 "+c.width+" × "+c.height+" @ "+c.frequency+" Hz 模式");plan[d.name]=c;
   }
   if(!plan.ContainsKey(target))throw new Exception("所选显示器已断开，请刷新列表。");
   started=true;foreach(var p in plan)Check(DisplayNative.Stage(p.Key,p.Value),"准备显示模式");Check(DisplayNative.Apply(),"应用显示模式");
   foreach(var p in plan){var a=DisplayNative.Current(p.Key);if(a.width!=p.Value.width||a.height!=p.Value.height||a.frequency!=p.Value.frequency)throw new Exception("驱动未应用请求的分辨率或刷新率，将尝试回退。");}
   keep=true;
   status.Text="已应用：所有屏幕均使用对应分辨率下驱动支持的最高刷新率。";
  }catch(Exception ex){Error(ex);}
  finally{
   if(started&&!keep){try{foreach(var p in before)Check(DisplayNative.Stage(p.Key,p.Value),"准备回退");Check(DisplayNative.Apply(),"回退显示模式");status.Text="已恢复切换前的显示设置。";}catch(Exception ex){Error(ex);}}
   apply.Enabled=restore.Enabled=refresh.Enabled=screens.Enabled=resolutions.Enabled=true;Reload();
  }
 }
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [STAThread] static void Main(string[] args){
  if(args.Contains("--check")){if(Marshal.SizeOf(typeof(DisplayNative.Mode))!=220)throw new Exception("DEVMODE layout invalid");foreach(var d in DisplayNative.Devices()){DisplayNative.Current(d.name);DisplayNative.Modes(d.name);}return;}
  SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new DisplayWindow());
 }
}




