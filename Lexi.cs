using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Microsoft.Win32;
class Lexi:Form{
 [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LexiVN");
 static string file=Path.Combine(dir,"lexi.json");
 const string run=@"Software\Microsoft\Windows\CurrentVersion\Run";
 Store db;
 NotifyIcon tray=new NotifyIcon();
 Color bg,fg,soft,blue,muted;
 float scale,DeviceDpiValue;
 string hot="QIRFD",warn="";
 List<Card> deck;
 int index,good;
 bool shown,quit;
 int px(int n){return (int)Math.Round(scale*n);}
 T Add<T>(T c,int x,int y,int w,int h,int size=11,bool bold=false) where T:Control{
  c.Font=new Font("Segoe UI",size*scale*96f/DeviceDpiValue,bold?FontStyle.Bold:FontStyle.Regular);
  c.ForeColor=fg;c.BackColor=bg;c.SetBounds(px(x),px(y),px(w),px(h));Controls.Add(c);return c;
 }
 Label L(string t,int x,int y,int w,int h,int size=11,bool strong=false){
  return Add(new Label{Text=t,UseMnemonic=false,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true},x,y,w,h,size,strong);
 }
 Button B(string t,int x,int y,int w,Action a,bool main=false){
  var b=Add(new Button{Text=t,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,40,10,true);
  b.FlatAppearance.BorderSize=0;b.BackColor=main?blue:soft;if(main)b.ForeColor=Color.White;
  using(var p=new System.Drawing.Drawing2D.GraphicsPath()){
   int r=px(18);p.AddArc(0,0,r,r,180,90);p.AddArc(b.Width-r,0,r,r,270,90);p.AddArc(b.Width-r,b.Height-r,r,r,0,90);p.AddArc(0,b.Height-r,r,r,90,90);p.CloseFigure();b.Region=new Region(p);
  }
  b.Click+=(o,e)=>a();return b;
 }
 TextBox Box(string s,int x,int y,int w,int h,bool read=false){
  var b=Add(new TextBox{Multiline=h>40,ReadOnly=read,BorderStyle=BorderStyle.FixedSingle,ScrollBars=h>40?ScrollBars.Vertical:ScrollBars.None,MaxLength=500000},x,y,w,h,12);
  b.BackColor=soft;if(read){b.BorderStyle=BorderStyle.None;b.BackColor=bg;b.Font=new Font("Segoe UI",14*scale*96f/DeviceDpiValue,FontStyle.Bold);}b.Text=s.Replace("\r","").Replace("\n","\r\n");b.Select(0,0);return b;
 }
 void Page(string name,int height=520){
  deck=null;AcceptButton=null;SuspendLayout();
  while(Controls.Count>0)Controls[0].Dispose();
  int light=Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1)??1);
  bg=ColorTranslator.FromHtml(light==1?"#F6F7F3":"#161C28");soft=ColorTranslator.FromHtml(light==1?"#E3ECE8":"#273347");
  fg=light==1?Color.FromArgb(24,40,68):Color.WhiteSmoke;muted=light==1?Color.SlateGray:Color.LightSteelBlue;blue=Color.FromArgb(14,112,96);
  BackColor=bg;ClientSize=new Size(px(710),px(height));
  L("Lexi",24,10,98,46,21,true).ForeColor=light==1?blue:Color.LightSkyBlue;
  L(name,120,14,370,40,12,true);if(name!="Hôm nay")B("Trang chủ",548,14,138,Home);else B("Cập nhật",548,14,138,()=>CheckUpdate(true));
  ResumeLayout();CenterToScreen();
 }
 bool Save(){try{db.Save(file);return true;}catch(Exception e){MessageBox.Show("Chưa lưu được. Hãy sao lưu trước khi thoát. "+e.Message);return false;}}
 void Home(){
  Page("Hôm nay");
  var due=db.Due();int n=0;db.days.TryGetValue(DateTime.Today.ToString("yyyy-MM-dd"),out n);
  bool fresh=db.words.Count==0,ready=due.Count>0;
  var hero=Add(new Panel(),24,72,662,180);
  hero.BackColor=Color.FromArgb(24,47,65);
  hero.Paint+=(o,e)=>{
   var g=e.Graphics;g.ScaleTransform(scale,scale);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   using(var haze=new SolidBrush(Color.FromArgb(36,79,89)))g.FillEllipse(haze,438,-57,310,310);
   using(var mint=new SolidBrush(Color.FromArgb(147,239,204)))
   using(var peach=new SolidBrush(Color.FromArgb(255,191,128)))
   using(var ink=new SolidBrush(hero.BackColor))
   using(var title=new Font("Segoe UI",25,FontStyle.Bold,GraphicsUnit.Pixel))
   using(var small=new Font("Segoe UI",14,FontStyle.Regular,GraphicsUnit.Pixel)){
    g.DrawString(fresh?"BÀI ĐẦU TIÊN    /    DEUTSCH":"HÔM NAY    /    "+n+" LƯỢT ÔN",small,mint,22,16);
    g.DrawString(fresh?"Học thử với berücksichtigen":ready?due.Count+" thẻ đang chờ bạn":"Đã ôn hết thẻ đến hạn",title,Brushes.White,20,42);
    g.DrawString(fresh?"4 thẻ  ·  Luyện nói, điền từ, họ từ và NVV":ready?"Thử nói đáp án trước khi lật thẻ.":"Thêm một cụm từ bạn vừa gặp hôm nay.",small,Brushes.White,22,85);
    g.TranslateTransform(546,92);g.RotateTransform(-14);g.FillRectangle(peach,-66,-51,104,103);
    g.RotateTransform(23);g.FillRectangle(mint,-46,-58,104,108);g.FillRectangle(Brushes.White,-36,-47,104,108);
    g.DrawString("Aa",title,ink,-18,-29);g.FillRectangle(ink,-17,12,65,4);g.FillRectangle(ink,-17,24,41,4);
   }
  };
  var cta=B(fresh?"Học thử ngay   →":ready?"Bắt đầu ôn   →":"Nhập từ GPT   →",46,193,184,()=>{if(fresh)Sample();else if(ready)Review(20);else Import("");});
  cta.BackColor=Color.FromArgb(153,239,206);cta.ForeColor=hero.BackColor;cta.BringToFront();
  if(ready){
   B("5 thẻ",243,193,76,()=>Review(5)).BringToFront();
   B("Tất cả",331,193,90,()=>Review(int.MaxValue)).BringToFront();
  }
  L("Kho từ của bạn",24,264,256,38,14,true);
  L(db.words.Count+" mục từ    /    "+db.inbox.Count+" đang chờ    /    "+n+" lượt ôn",340,265,346,36,10).TextAlign=ContentAlignment.MiddleRight;
  B("＋   Ghi nhanh",24,312,151,()=>Quick(""));B("Nhập GPT   "+hot[1],186,312,170,()=>Import(""),true);
  B("Tra cứu",367,312,146,FindWords);B("Chờ xử lý",524,312,162,Inbox);
  if(fresh)L("Đã có bài từ GPT? Sao chép khối JSON rồi nhấn Ctrl + Alt + "+hot[1]+".",24,360,662,56,11);
  else L("Nhớ / Dễ     "+String.Join("     ",db.All().GroupBy(c=>c.kind).Select(g=>Kind(g.Key)+" "+(g.Sum(c=>c.tries)==0?"—":(100*g.Sum(c=>c.ok)/g.Sum(c=>c.tries))+"%"))),24,360,666,56,10);
  B("Sao lưu",24,423,155,Backup);
  B(StartOn()?"Tắt mở cùng Windows":"Mở cùng Windows",192,423,260,Toggle);
  B("Bài mẫu · 4 thẻ",465,423,221,Sample);
  L(warn==""?"Ctrl + Alt + "+String.Join("  /  ",hot.ToCharArray())+"      •      Esc để ẩn":"Phím bận "+warn+"  •  Dùng nút trên trang chủ",24,468,667,43,10).ForeColor=muted;
 }
 void Sample(){
  var w=Demo.Create();
  var current=db.words.FirstOrDefault(x=>x.lang==w.lang&&x.term==w.term&&x.meaning==w.meaning);
  if(current==null){
   db.words.Add(w);
   if(!Save()){db.words.Remove(w);return;}
   current=w;
  }
  index=good=0;Draw(current.cards.ToList(),false);
 }
 bool StartOn(){return Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"LexiVN",null)!=null;}
 void Toggle(){
  using(var k=Registry.CurrentUser.CreateSubKey(run)){
   if(StartOn())k.DeleteValue("LexiVN",false);else k.SetValue("LexiVN","\""+Application.ExecutablePath+"\" --tray");
  }Home();
 }
 void Backup(){using(var d=new SaveFileDialog{Filter="JSON|*.json",FileName="Lexi-"+DateTime.Now.ToString("yyyyMMdd-HHmm")+".json"})if(d.ShowDialog()==DialogResult.OK)File.WriteAllText(d.FileName,Store.JS().Serialize(db));}
 void Quick(string t){
  Page("Ghi nhanh   /   Enter để lưu",205);
  var b=Box(t,24,75,662,34);
  AcceptButton=B("Lưu vào danh sách chờ",24,136,662,()=>{
   var v=b.Text.Trim();if(v.Length==0)return;
   if(!db.inbox.Contains(v))db.inbox.Add(v);Save();Hide();
  },true);ActiveControl=b;b.SelectAll();
 }
 void Inbox(){
  Page("Chờ xử lý");
  L("Mỗi dòng một từ. Sao chép sang GPT, rồi gõ LƯU để lấy JSON.",24,65,660,43);
  var b=Box(String.Join("\n",db.inbox),24,117,662,306);
  Action save=()=>{db.inbox=b.Lines.Select(x=>x.Trim()).Where(x=>x!="").Distinct().ToList();Save();};
  B("Lưu chỉnh sửa",24,447,290,()=>{save();Home();});
  B("Lưu và sao chép cho GPT",332,447,354,()=>{save();if(db.inbox.Count>0)Clipboard.SetText(String.Join("\r\n",db.inbox.Take(5)));Hide();},true);
  L("Sao chép tối đa 5 dòng đầu. Xóa các dòng đã xử lý rồi lưu.",24,488,665,28,9);
 }
 void Import(string t){
  Page("Nhập từ GPT");
  L("Kiểm tra nội dung trước khi lưu. Mục trùng ngôn ngữ, từ và nghĩa sẽ được bỏ qua.",24,63,666,51,10);
  var b=Box(t,24,120,662,300);
  B("Dán từ clipboard",24,448,250,()=>b.Text=Clipboard.GetText());
  B("Lưu vào kho",292,448,394,()=>{
   int n;
   try{n=db.Import(b.Text);}
   catch(Exception ex){MessageBox.Show("Không đọc được bài. "+ex.GetType().Name+" — "+ex.GetBaseException().Message);return;}
   if(!Save()){db.words.RemoveRange(db.words.Count-n,n);return;}
   MessageBox.Show(n>0?"Đã lưu "+n+" mục mới.":"Bài này đã có trong kho.");Home();
  },true);
 }
 void FindWords(){
  Page("Kho từ   /   Tìm từ hoặc nghĩa");
  var b=Box("",24,75,662,34);
  var l=Add(new ListBox{BorderStyle=BorderStyle.None,HorizontalScrollbar=true},24,132,216,350);
  l.BackColor=soft;var detail=Box("",254,132,432,350,true);
  l.SelectedIndexChanged+=(o,e)=>{var w=l.SelectedItem as Word;detail.Text=w==null?"":w.Detail().Replace("\n","\r\n");detail.Select(0,0);detail.ScrollToCaret();};
  Action filter=()=>{l.Items.Clear();detail.Clear();foreach(var w in db.words)if(w.Detail().IndexOf(b.Text,StringComparison.OrdinalIgnoreCase)>=0)l.Items.Add(w);if(l.Items.Count>0)l.SelectedIndex=0;};
  b.TextChanged+=(o,e)=>filter();filter();ActiveControl=b;
 }
 string Kind(string k){return new Dictionary<string,string>{{"speak","Nói"},{"nvv","NVV"},{"grammar","Ngữ pháp"},{"family","Họ từ"},{"gap","Điền từ"}}[k];}
 void Review(int limit){
  var list=db.Due().Take(limit).ToList();
  if(list.Count==0){Home();return;}index=good=0;Draw(list,false);
 }
 void Draw(List<Card> list,bool answer){
  var c=list[index];Page(Kind(c.kind)+"     /     "+(index+1)+" trên "+list.Count);
  deck=list;shown=answer;
  Add(new Panel{ },24,72,662,5).BackColor=soft;
  if(index>0){var bar=Add(new Panel(),24,72,662*index/list.Count,5);bar.BackColor=blue;bar.BringToFront();}
  L("Hãy nói thành tiếng trước khi xem đáp án.",24,88,662,35,11,true);
  Box(c.front,24,134,662,145,true);
  if(!answer)B("Hiện đáp án     ·     Space",24,439,662,()=>Draw(list,true),true);
  else{
   Box(c.back,24,295,662,121,true);
   for(int i=1;i<=4;i++){int r=i;B(i+"   "+new[]{"Quên","Khó","Nhớ","Dễ"}[i-1],24+168*(i-1),439,158,()=>Rate(r),i==3);}
  }
 }
 void Rate(int r){
  deck[index].Rate(r,DateTime.UtcNow.Ticks);if(r>=3)good++;
  string day=DateTime.Today.ToString("yyyy-MM-dd");if(!db.days.ContainsKey(day))db.days[day]=0;db.days[day]++;Save();
  if(++index<deck.Count)Draw(deck,false);
  else{Page("Kết thúc lượt ôn",280);L("Bạn đã ôn "+index+" thẻ",24,78,660,54,22,true);L(good+" thẻ được đánh giá Nhớ hoặc Dễ. Thẻ Quên đến hạn lại sau 5 phút.",24,133,660,50);B("Hoàn tất",24,206,662,Home,true);}
 }
 protected override bool ProcessCmdKey(ref Message m,Keys k){
  if(k==Keys.Escape){Hide();return true;}
  if(deck!=null){
   if(k==Keys.Space){if(!shown)Draw(deck,true);return true;}
   int r=(int)k-(int)Keys.D0;if(shown&&r>=1&&r<=4){Rate(r);return true;}
  }
  return base.ProcessCmdKey(ref m,k);
 }
 [DllImport("user32.dll")]static extern uint GetClipboardSequenceNumber();
 [DllImport("user32.dll")]static extern short GetAsyncKeyState(int v);
 void CaptureSelection(){
  int ticks=0;uint seq=0;bool sent=false;
  var timer=new Timer{Interval=40};
  timer.Tick+=(o,e)=>{
   ticks++;
   if(!sent&&ticks<24){
    if(GetAsyncKeyState(17)<0||GetAsyncKeyState(18)<0||GetAsyncKeyState(81)<0)return;
    seq=GetClipboardSequenceNumber();sent=true;
    try{SendKeys.SendWait("^c");}catch{ticks=24;}
    return;
   }
   if(sent&&seq==GetClipboardSequenceNumber()&&ticks<32)return;
   timer.Stop();timer.Dispose();
   string text="";
   try{if(sent&&seq!=GetClipboardSequenceNumber())text=Clipboard.GetText().Trim();}catch{}
   Quick(text.Length<=500?text.Replace("\r"," ").Replace("\n"," "):"");
   WindowState=FormWindowState.Normal;Show();Activate();SetForegroundWindow(Handle);
  };
  timer.Start();
 }
 void Open(int i){
  if(i==0){CaptureSelection();return;}else if(i==1)Import(Clipboard.GetText());else if(i==2)Review(20);else if(i==3)FindWords();else Home();
  WindowState=FormWindowState.Normal;Show();Activate();SetForegroundWindow(Handle);
 }
 protected override void WndProc(ref Message m){
  if(m.Msg==0x312){int i=m.WParam.ToInt32()-1;BeginInvoke((Action)(()=>Open(i)));return;}base.WndProc(ref m);
 }
 protected override void OnFormClosing(FormClosingEventArgs e){
  if(!quit&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();return;}
  for(int i=1;i<=5;i++)UnregisterHotKey(Handle,i);tray.Dispose();base.OnFormClosing(e);
 }
 void CheckUpdate(bool manual){LexiUpdate.Check(this,file,manual,()=>{quit=true;Close();Application.ExitThread();});}
 Lexi(){
  Directory.CreateDirectory(dir);db=Store.Load(file);
  Text="Lexi "+LexiUpdate.Current+"   •   Từ vựng";FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;AutoScaleMode=AutoScaleMode.None;
  using(var g=CreateGraphics())DeviceDpiValue=g.DpiX;using(var g=CreateGraphics())scale=Math.Min(g.DpiX/96f,Math.Min((Screen.PrimaryScreen.WorkingArea.Height-55)/520f,Screen.PrimaryScreen.WorkingArea.Width/720f));
  StartPosition=FormStartPosition.CenterScreen;
  for(int i=0;i<5;i++)if(!RegisterHotKey(Handle,i+1,0x4003,hot[i])){
   if(i==1&&RegisterHotKey(Handle,2,0x4003,'J'))hot="QJRFD";
   else warn+=" "+hot[i];
  }
  tray.Icon=SystemIcons.Application;tray.Text="Lexi";tray.DoubleClick+=(o,e)=>Open(4);
  var menu=new ContextMenuStrip();menu.Items.Add("Mở Lexi",null,(o,e)=>Open(4));menu.Items.Add("Ôn bài",null,(o,e)=>Open(2));
  menu.Items.Add("Thoát",null,(o,e)=>{quit=true;Close();Application.ExitThread();});tray.ContextMenuStrip=menu;tray.Visible=true;Home();
 }
 [STAThread]static void Main(string[] args){
  bool first;using(var mutex=new System.Threading.Mutex(true,"Local\\LexiVN1",out first)){
   if(!first&&args.Contains("--restart")){try{first=mutex.WaitOne(10000);}catch(System.Threading.AbandonedMutexException){first=true;}}
   if(!first){MessageBox.Show("Lexi đang chạy. Nhấn Ctrl + Alt + D để mở.");return;}
   try{SetProcessDPIAware();Application.EnableVisualStyles();Application.ThreadException+=(o,e)=>MessageBox.Show(e.Exception.Message);
    var app=new Lexi();if(!args.Contains("--tray"))app.Show();var timer=new Timer{Interval=15000};timer.Tick+=(o,e)=>{timer.Interval=86400000;app.CheckUpdate(false);};timer.Start();Application.Run();
   }catch(Exception e){MessageBox.Show("Lexi chưa mở được. "+e.Message);}
  }
 }
}
