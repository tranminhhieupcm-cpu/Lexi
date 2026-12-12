using System;
using System.IO;
using System.Linq;
class Test{
 static void Assert(bool b){if(!b)throw new Exception();}
 static void Main(){
 var s=new Store();var a=File.ReadAllText("Mau.json");var b=File.ReadAllText("Vi-du.json");
 Assert(s.Import("```json\n"+b+"\n```")==1);Assert(s.Import(b)==0);
 try{s.Import(a.Replace("\"nvv\":","\"missing\":"));throw new Exception();}catch(FormatException){}
 Assert(s.words.Count==1&&s.Due().Count==4);
 var c=s.Due()[0];long now=DateTime.UtcNow.Ticks;c.Rate(1,now);Assert(c.due==now+5*TimeSpan.TicksPerMinute);
 c.Rate(3,now);Assert(c.due==now+TimeSpan.TicksPerDay);Assert(s.Due().Count==3);
 Assert(s.Import(a)==3);Assert(s.Import(a)==0);s.inbox.Add("Hành tây");s.Save("test.db");s.Save("test.db");
 Assert(Store.Load("test.db").Due().Count==11&&Store.Load("test.db.bak").inbox.First()=="Hành tây");
 var demo=new Store();demo.words.Add(Demo.Create());demo.days["2026-12-12"]=4;demo.Save("test.db");var re=Store.Load("test.db");Assert(re.days["2026-12-12"]==4&&re.Due().Count==4&&re.Import(b)==0);Assert(new Store().Import(b.Replace("\n","\r\n"))==1);
 var asset=new Asset{name="Lexi.exe",size=3,digest="sha256:ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",browser_download_url="https://github.com/tranminhhieupcm-cpu/Lexi/releases/download/v1.2.0/Lexi.exe"}; Assert(LexiUpdate.Valid(asset,"v1.2.0",new byte[]{97,98,99}));Assert(!LexiUpdate.Valid(asset,"v1.2.0",new byte[]{97,98,98}));
 Console.WriteLine("PASS");
 }
}
