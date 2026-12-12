using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Microsoft.Win32;
partial class Lexi:Form{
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
  L(name,120,14,370,40,12,true);if(!name.StartsWith("Hôm nay"))B("Trang chủ",548,14,138,Home);else B("Thiết lập",548,14,138,Settings);
  ResumeLayout();CenterToScreen();
 }
 bool Save(){try{db.Save(file);return true;}catch(Exception e){MessageBox.Show("Chưa lưu được. Hãy sao lưu trước khi thoát. "+e.Message);return false;}}
 void Home(){
  Page("Hôm nay    /    "+DateTime.Today.ToString("dd.MM"));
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
  var cta=B(fresh?"Học thử ngay   →":ready?"Bắt đầu ôn   →":"Nhập từ GPT   →",46,193,184,()=>{if(fresh)Sample();else if(ready)Review(db.Goal());else Import("");});
  cta.BackColor=Color.FromArgb(153,239,206);cta.ForeColor=hero.BackColor;cta.BringToFront();
  if(ready){
   B("5 thẻ",243,193,76,()=>Review(5)).BringToFront();
   B("Tất cả",331,193,90,()=>Review(int.MaxValue)).BringToFront();
  }
  L("Hôm nay    "+n+" / "+db.Goal()+" lượt",24,261,317,36,12,true);
  L(db.Streak()+" ngày liên tiếp",369,261,317,36,11,true).TextAlign=ContentAlignment.MiddleRight;
  Add(new Panel(),24,301,662,7).BackColor=soft;
  if(n>0){var progress=Add(new Panel(),24,301,(int)(662*Math.Min(1,n/(double)db.Goal())),7);progress.BackColor=blue;progress.BringToFront();}
  B("Ghi nhanh   Q",24,333,151,()=>Quick(""));B("Nhập GPT   "+hot[1],186,333,170,()=>Import(""),true);
  B("Kho từ   "+db.words.Count,367,333,146,FindWords);B("Chờ xử lý   "+db.inbox.Count,524,333,162,Inbox);
  B("Tiến độ  •  Thẻ yếu",24,390,222,Stats);
  B("Sao lưu",256,390,170,Backup);
  if(fresh)B("Bài mẫu · 4 thẻ",437,390,249,Sample);
  else B("Luyện từ yêu thích",437,390,249,()=>Practice(db.words.Where(x=>x.star&&!x.archived).SelectMany(x=>x.cards).OrderBy(x=>Guid.NewGuid())));
  L(fresh?"Sao chép khối JSON từ GPT rồi nhấn Ctrl + Alt + "+hot[1]+".":"Ôn theo lịch để cập nhật trí nhớ. Luyện thêm để giữ nguyên lịch.",24,437,660,31,10);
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
  practice=false;index=good=0;Draw(current.cards.ToList(),false);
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
   if(!db.inbox.Contains(v))db.inbox.Add(v);if(Save())Hide();
  },true);ActiveControl=b;b.SelectAll();
 }
 void Inbox(){
  Page("Chờ xử lý");
  L("Mỗi dòng một từ. Sao chép sang GPT, rồi gõ LƯU để lấy JSON.",24,65,660,43);
  var b=Box(String.Join("\n",db.inbox),24,117,662,306);
  Func<bool> save=()=>{db.inbox=b.Lines.Select(x=>x.Trim()).Where(x=>x!="").Distinct().ToList();return Save();};
  B("Lưu chỉnh sửa",24,447,290,()=>{if(save())Home();});
  B("Lưu và sao chép cho GPT",332,447,354,()=>{if(!save())return;if(db.inbox.Count>0)Clipboard.SetText(String.Join("\r\n",db.inbox.Take(5)));Hide();},true);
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
   var matched=db.inbox.Where(v=>db.words.Any(w=>w.term.Equals(v.Trim(),StringComparison.OrdinalIgnoreCase))).ToList();
   if(matched.Count>0&&MessageBox.Show("Dọn "+matched.Count+" dòng trùng từ đã có trong kho khỏi danh sách chờ?","Đã lưu",MessageBoxButtons.YesNo)==DialogResult.Yes){db.inbox.RemoveAll(x=>matched.Contains(x));Save();}
   if(n==0)MessageBox.Show("Bài này đã có trong kho.");
   Home();
  },true);
 }
 string Kind(string k){return new Dictionary<string,string>{{"speak","Nói"},{"nvv","NVV"},{"grammar","Ngữ pháp"},{"family","Họ từ"},{"gap","Điền từ"}}[k];}
 void Review(int limit){
  practice=false;var list=db.Due().Take(limit).ToList();
  if(list.Count==0){Home();return;}index=good=0;Draw(list,false);
 }
 void Draw(List<Card> list,bool answer){
  var c=list[index];Page((practice?"Luyện   /   ":"")+Kind(c.kind)+"     /     "+(index+1)+" trên "+list.Count);
  deck=list;shown=answer;
  Add(new Panel{ },24,72,662,5).BackColor=soft;
  if(index>0){var bar=Add(new Panel(),24,72,662*index/list.Count,5);bar.BackColor=blue;bar.BringToFront();}
  var w=db.words.First(x=>x.cards.Contains(c));
  L(w.lang.ToUpper()+"   /   "+(answer?"So sánh với câu trả lời của bạn":"Thử nói trước khi lật thẻ"),24,88,441,35,11,true);
  if(answer){B("Nghe từ",475,84,98,()=>Speak(w,w.term));B("Nghe câu",580,84,106,()=>Speak(w,w.example));}
  Box(c.front,24,134,662,145,true);
  if(!answer)B("Hiện đáp án     ·     Space",24,439,662,()=>Draw(list,true),true);
  else{
   Box(c.back,24,295,662,121,true);
   for(int i=1;i<=4;i++){int r=i;B(i+"  "+new[]{"Quên","Khó","Nhớ","Dễ"}[i-1]+(practice?"":" · "+c.Forecast(i,DateTime.UtcNow.Ticks)),24+168*(i-1),439,158,()=>Rate(r),i==3);}
  }
 }
 void Rate(int r){
  if(!practice){
   var old=deck[index];var next=old.Copy();next.Rate(r,DateTime.UtcNow.Ticks);
   var owner=db.words.First(w=>w.cards.Contains(old));int slot=Array.IndexOf(owner.cards,old);owner.cards[slot]=next;
   string day=DateTime.Today.ToString("yyyy-MM-dd");int n=db.Count(DateTime.Today);db.days[day]=n+1;
   if(!Save()){owner.cards[slot]=old;db.days[day]=n;return;}
  }
  if(r>=3)good++;
  if(++index<deck.Count)Draw(deck,false);
  else{Page("Kết thúc lượt ôn",280);L("Bạn đã ôn "+index+" thẻ",24,78,660,54,22,true);L(good+" thẻ được đánh giá Nhớ hoặc Dễ. "+(practice?"Lịch ôn giữ nguyên.":"Thẻ Quên đến hạn lại sau 5 phút."),24,133,660,50);B("Hoàn tất",24,206,662,Home,true);}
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
  if(i==0){CaptureSelection();return;}else if(i==1)Import(Clipboard.GetText());else if(i==2)Review(db.Goal());else if(i==3)FindWords();else Home();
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
  Directory.CreateDirectory(dir);
  try{db=File.Exists(file)?Store.ParseBackup(File.ReadAllText(file)):new Store();}
  catch{
   MessageBox.Show("Không đọc được kho. Lexi sẽ giữ nguyên tệp gốc. Chọn bản sao hợp lệ để mở lại.");
   using(var dlg=new OpenFileDialog{InitialDirectory=dir,Filter="Bản sao|*.bak;*.daily;*.json"}){
    if(dlg.ShowDialog()!=DialogResult.OK)throw new Exception("Đã hủy khôi phục.");
    db=Store.ParseBackup(File.ReadAllText(dlg.FileName));File.Copy(file,file+"."+DateTime.Now.Ticks+".original");db.Save(file);
   }
  }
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
   if(args.Contains("--smoke")){Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
    dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));file=Path.Combine(dir,"lexi.json");
    try{Application.EnableVisualStyles();using(var app=new Lexi()){
      app.Show();app.Sample();app.Draw(app.deck,true);app.Rate(3);app.Home();app.Stats();app.FindWords();app.Edit(app.db.words[0]);app.Settings();app.Inbox();app.Import("");app.Quick("");app.quit=true;app.Close();
    }}catch(Exception e){File.WriteAllText("smoke-error.txt",e.ToString());Environment.ExitCode=1;}return;
   }
   try{SetProcessDPIAware();Application.EnableVisualStyles();Application.ThreadException+=(o,e)=>MessageBox.Show(e.Exception.Message);
    var app=new Lexi();if(!args.Contains("--tray"))app.Show();var timer=new Timer{Interval=15000};timer.Tick+=(o,e)=>{timer.Interval=86400000;app.CheckUpdate(false);};timer.Start();Application.Run();
   }catch(Exception e){MessageBox.Show("Lexi chưa mở được. "+e.Message);}
  }
 }
}
