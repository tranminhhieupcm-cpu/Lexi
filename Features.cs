using System;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

partial class Lexi {
 dynamic voice;
 void Speak(Word w,string text){
  if(w==null)return;
  try{
   if(voice==null)voice=Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpVoice"));
   string lang=w.lang.Split('-')[0].ToLowerInvariant();
   dynamic voices=voice.GetVoices("","");
   for(int i=0;i<voices.Count;i++){
    dynamic v=voices.Item(i);
    int id;
    if(!int.TryParse(((string)v.GetAttribute("Language")).Split(';')[0],NumberStyles.HexNumber,CultureInfo.InvariantCulture,out id))continue;
    if(CultureInfo.GetCultureInfo(id).TwoLetterISOLanguageName!=lang)continue;
    voice.Voice=v;voice.Rate=-1;voice.Speak(text,19);return; // async, purge, plain text
   }
   MessageBox.Show("Chưa tìm thấy giọng "+lang.ToUpper()+" tương thích SAPI. Thêm giọng đọc trong phần Speech của Windows.");
  }catch(Exception ex){MessageBox.Show("Không thể đọc thành tiếng. "+ex.Message);}
 }
 void Restore(){
  using(var dlg=new OpenFileDialog{Filter="Kho Lexi|*.json;*.bak;*.daily|Tất cả|*.*",InitialDirectory=dir}){
   if(dlg.ShowDialog()!=DialogResult.OK)return;
   try{
    if(new FileInfo(dlg.FileName).Length>64000000)throw new FormatException("Tệp quá lớn.");
    var next=Store.ParseBackup(File.ReadAllText(dlg.FileName));
    if(MessageBox.Show("Thay kho đang dùng bằng "+next.words.Count+" mục từ và "+next.inbox.Count+" dòng chờ? Lexi sẽ giữ một bản trước khi thay.","Khôi phục",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
    File.WriteAllText(file+"."+DateTime.Now.Ticks+".restore.bak",Store.JS().Serialize(db));
    next.Save(file);db=next;Home();
   }catch(Exception ex){MessageBox.Show("Không thể khôi phục. "+ex.Message);}
  }
 }
 void Settings(){
  Page("Thiết lập và dữ liệu");
  L("Mục tiêu mỗi ngày",24,77,650,36,16,true);
  for(int i=0;i<4;i++){
   int n=new[]{5,10,20,40}[i];B(n+" lượt",24+168*i,125,158,()=>{db.goal=n;Save();Settings();},n==db.Goal());
  }
  L("Kho cá nhân",24,184,650,35,14,true);
  B("Xuất bản sao",24,230,206,Backup,true);B("Khôi phục",242,230,210,Restore);
  B("Mở thư mục",464,230,222,()=>System.Diagnostics.Process.Start("explorer.exe","\""+dir+"\""));
  L("Lexi giữ tối đa 7 bản theo ngày trên máy. Hãy xuất thêm một bản ra ổ khác để phòng mất máy.",24,276,662,54,10);
  B(StartOn()?"Tắt mở cùng Windows":"Mở cùng Windows",24,340,320,Toggle);
  B("Kiểm tra cập nhật",355,340,331,()=>CheckUpdate(true));
  L("Ctrl + Alt + Q   Ghi nhanh      •      "+hot[1]+"   Nhập GPT      •      R   Ôn tập\nF   Tra cứu      •      D   Trang chủ      •      Esc   Ẩn cửa sổ\nLexi "+LexiUpdate.Current+"    /    FSRS-6   ·   Mục tiêu ghi nhớ 90%",24,399,662,99,10);
 }
 void Stats(){
  Page("Tiến độ học");
  var today=DateTime.Today;
  int count=Enumerable.Range(0,28).Count(i=>db.Count(today.AddDays(-i))>0);
  L(db.Streak()+" ngày liên tiếp",24,69,405,46,20,true);
  L(count+" / 28 ngày có học",454,69,232,46,11,true).TextAlign=ContentAlignment.MiddleRight;
  L("28 ngày gần đây   •   Đậm hơn khi gần đạt mục tiêu",24,116,664,30,10);
  for(int i=0;i<28;i++){
   var date=today.AddDays(i-27);int n=db.Count(date);
   var a=L(n==0?"·":n.ToString(),24+i%14*47,153+i/14*38,43,34,9,true);a.TextAlign=ContentAlignment.MiddleCenter;
   if(n>0){a.BackColor=n>=db.Goal()?blue:Color.FromArgb(159,220,196);a.ForeColor=n>=db.Goal()?Color.White:Color.FromArgb(20,54,48);}
   a.AccessibleName=date.ToShortDateString();a.MouseEnter+=(o,e)=>Text=date.ToString("dd/MM/yyyy")+"  •  "+n+" lượt";a.MouseLeave+=(o,e)=>Text="Lexi "+LexiUpdate.Current;
  }
  L("Tỷ lệ chọn Nhớ hoặc Dễ   /   toàn bộ lịch sử",24,240,660,33,11,true);
  int row=281;
  foreach(string k in "speak gap family grammar nvv".Split(' ')){
   var set=db.All().Where(c=>c.kind==k);long all=set.Sum(c=>(long)c.tries);
   int pct=all==0?0:(int)(100*set.Sum(c=>(long)c.ok)/all);
   L(Kind(k),24,row,105,26,10);Add(new Panel(),140,row+9,360,9).BackColor=soft;
   if(pct>0){var bar=Add(new Panel(),140,row+9,360*pct/100,9);bar.BackColor=blue;bar.BringToFront();}
   L(all==0?"Chưa học":pct+"%   /   "+all+" lượt",512,row,173,26,10);row+=30;
  }
  B("Ôn thẻ đến hạn",24,451,321,()=>Review(db.Goal()),true);
  B("Luyện thẻ yếu · không đổi lịch",356,451,330,()=>Practice(db.QueueFor(db.words,DateTime.UtcNow.Ticks,true)));
 }
 bool practice;
 void Practice(IEnumerable<Card> cards){
  var list=cards.Take(20).ToList();
  if(list.Count==0){MessageBox.Show("Chưa có thẻ phù hợp để luyện.");return;}
  practice=true;index=good=0;Draw(list,false);
 }
 void FindWords(){
  Page("Kho từ");
  var b=Box("",24,76,399,34);
  var mode=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},437,76,249,34);
  mode.Items.AddRange(new object[]{"Đang học","★  Yêu thích","Đã lưu trữ","Tiếng Đức","Tiếng Anh"});mode.SelectedIndex=0;
  L("Tìm theo từ, nghĩa, ví dụ hoặc chủ đề",24,109,648,24,9);
  var l=Add(new ListBox{BorderStyle=BorderStyle.None,HorizontalScrollbar=true},24,140,213,268);
  l.BackColor=soft;var detail=Box("",252,140,434,268,true);detail.Font=Font;
  Func<Word> selected=()=>l.SelectedItem as Word;
  l.SelectedIndexChanged+=(o,e)=>{var w=selected();detail.Text=w==null?"":w.Detail().Replace("\n","\r\n");detail.Select(0,0);detail.ScrollToCaret();};
  Action filter=()=>{
   int m=mode.SelectedIndex;l.BeginUpdate();l.Items.Clear();detail.Clear();
   foreach(var w in db.words)if(w.archived==(m==2)&&(m!=1||w.star)&&(m!=3||w.lang=="de")&&(m!=4||w.lang=="en")&&w.Detail().IndexOf(b.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0)l.Items.Add(w);
   l.EndUpdate();if(l.Items.Count>0)l.SelectedIndex=0;else detail.Text="Chưa có mục nào trong nhóm này.";
  };
  b.TextChanged+=(o,e)=>filter();mode.SelectedIndexChanged+=(o,e)=>filter();filter();ActiveControl=b;
  B("Nghe từ",24,418,116,()=>{var w=selected();if(w!=null)Speak(w,w.term);});
  B("Nghe câu",149,418,118,()=>{var w=selected();if(w!=null)Speak(w,w.example);});
  B("★  Bật / tắt",276,418,119,()=>{var w=selected();if(w!=null){w.star=!w.star;if(!Save())w.star=!w.star;int i=l.SelectedIndex;filter();if(i<l.Items.Count)l.SelectedIndex=i;}});
  B("Chỉnh sửa",404,418,120,()=>{if(selected()!=null)Edit(selected());});
  B("Luyện từ này",533,418,153,()=>{if(selected()!=null)Practice(selected().cards);},true);
  B("Luyện nhóm đã lọc",24,465,222,()=>Practice(l.Items.Cast<Word>().SelectMany(x=>x.cards).OrderBy(x=>Guid.NewGuid())));
  B("Lưu trữ / Khôi phục",257,465,225,()=>{var w=selected();if(w!=null){w.archived=!w.archived;if(!Save())w.archived=!w.archived;filter();}});
  B("Xóa mục lưu trữ",493,465,193,()=>{
   var w=selected();if(w==null||!w.archived){MessageBox.Show("Hãy lưu trữ mục trước và chọn nhóm Đã lưu trữ.");return;}
   if(MessageBox.Show("Xóa hẳn "+w.term+" cùng lịch thẻ?","Xóa mục",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes){
    File.WriteAllText(file+"."+DateTime.Now.Ticks+".delete.bak",Store.JS().Serialize(db));db.words.Remove(w);if(!Save())db.words.Add(w);filter();
   }
  });
 }
 void Edit(Word original){
  Page("Chỉnh sửa   /   "+original.term);
  var w=Store.JS().Deserialize<Word>(new Codec().SerializeWord(original));
  var labels=new List<string>{"Từ","Nghĩa","Chủ đề","Ngữ pháp","Ví dụ","Dịch","Trọng tâm","Họ từ","Từ ghép","Liên quan","Cụm từ","NVV"};
  var values=new List<string>{w.term,w.meaning,w.tag??"",w.grammar,w.example,w.translation,w.focus};
  foreach(var a in new[]{w.family,w.compounds,w.related,w.chunks,w.nvv})values.Add(String.Join("\r\n",a));
  for(int i=0;i<w.cards.Length;i++){labels.Add("Câu "+(i+1));labels.Add("Đáp án "+(i+1));values.Add(w.cards[i].front);values.Add(w.cards[i].back);}
  var fields=Add(new ListBox(),24,83,164,350);fields.Items.AddRange(labels.ToArray());
  var txt=Box("",205,83,481,244);int at=-1;
  fields.SelectedIndexChanged+=(o,e)=>{if(at>=0)values[at]=txt.Text;at=fields.SelectedIndex;txt.Text=values[at];};fields.SelectedIndex=0;
  L("Chọn từng mục bên trái để sửa. Với danh sách, nhập mỗi dòng một cụm, tối đa 5 dòng. Thẻ đổi câu hỏi hoặc đáp án sẽ học lại từ đầu.",205,334,481,92,10);
  B("Hủy",24,450,164,FindWords);
  B("Lưu thay đổi",205,450,481,()=>{
   values[at]=txt.Text;var v=values.Select(x=>x.Trim()).ToArray();
   w.term=v[0];w.meaning=v[1];w.tag=v[2];w.grammar=v[3];w.example=v[4];w.translation=v[5];w.focus=v[6];
   Func<int,string[]> lines=i=>v[i].Split(new char[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);
   w.family=lines(7);w.compounds=lines(8);w.related=lines(9);w.chunks=lines(10);w.nvv=lines(11);
   for(int i=0;i<w.cards.Length;i++){
    var c=original.cards[i];w.cards[i]=c.Copy();
    if(c.front!=v[12+i*2]||c.back!=v[13+i*2]||w.term!=original.term)w.cards[i]=new Card{kind=c.kind,front=v[12+i*2],back=v[13+i*2]};
   }
   try{Store.Validate(w);}catch{MessageBox.Show("Kiểm tra ô bắt buộc và số dòng trong các danh sách.");return;}
   if(db.words.Any(x=>x!=original&&x.lang==w.lang&&x.term==w.term&&x.meaning==w.meaning)){MessageBox.Show("Mục này đã tồn tại.");return;}
   int slot=db.words.IndexOf(original);db.words[slot]=w;if(Save())FindWords();else db.words[slot]=original;
  },true);
 }
}
