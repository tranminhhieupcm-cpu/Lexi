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
 var fresh=new Store();fresh.Import(a);
 var order=fresh.Due();Assert(order[0]==fresh.words[0].cards[0]&&order[1]==fresh.words[1].cards[0]);
 fresh.words[1].archived=true;Assert(!fresh.Due().Contains(order[1]));
 fresh.words[0].star=true;fresh.words[0].tag="Küche";
 var copy=Store.ParseBackup(Store.JS().Serialize(fresh));Assert(copy.words[0].star&&copy.words[0].tag=="Küche"&&copy.words[1].archived);
 try{Store.ParseBackup(b);throw new Exception();}catch(FormatException){}
 var old=Store.ParseBackup("{\"days\":{},\"inbox\":[],\"words\":"+b.Substring(b.IndexOf("["),b.LastIndexOf("]")-b.IndexOf("[")+1)+"}");
 Assert(old.Goal()==20&&old.Due().Count==4);
 var model=new Card();Assert(model.Forecast(3,now)=="2 ngày"&&model.tries==0);
 model.Rate(3,now);Assert(Math.Abs(model.stability-2.3065)<.00001&&model.due==now+2*TimeSpan.TicksPerDay);
 var failed=model.Copy();failed.Rate(1,model.due);Assert(failed.lapses==1&&failed.stability<model.stability);
 model.Rate(3,model.due);Assert(model.stability>4&&model.ok==2);
 var rand=new Random(25);for(int i=0;i<1000;i++){model.Rate(rand.Next(1,5),now+i*TimeSpan.TicksPerDay);Assert(model.stability>0&&model.difficulty>=1&&model.difficulty<=10&&model.due>model.last);}
 Assert(!LexiUpdate.Valid(asset,"v2.0.0",null));
 Console.WriteLine("PASS");
 }
}
