using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization.Json;
using System.Text;
public class Codec {
 DataContractJsonSerializer Get(Type t){return new DataContractJsonSerializer(t,new DataContractJsonSerializerSettings{ UseSimpleDictionaryFormat=true,MaxItemsInObjectGraph=4000000 });}
 public T Deserialize<T>(string raw){using(var stream=new MemoryStream(Encoding.UTF8.GetBytes(raw)))return (T)Get(typeof(T)).ReadObject(stream);}
 public string Serialize(Store db){using(var stream=new MemoryStream()){Get(typeof(Store)).WriteObject(stream,db);return Encoding.UTF8.GetString(stream.ToArray());}}
}

public class Card {
 public string kind,front,back;
 public long due;
 public int step,tries,ok;
 public void Rate(int r,long now){
  tries++;
  if(r==1){step=0;due=now+TimeSpan.TicksPerMinute*5;return;}
  if(r>=3)ok++;
  step=Math.Min(7,Math.Max(1,step+r-2));
  due=now+TimeSpan.TicksPerDay*(r==2?1:new int[]{0,1,3,7,14,30,60,120}[step]);
 }
}
public class Word {
 public string lang,term,pos,meaning,grammar,example,translation,focus;
 public string[] family,compounds,related,chunks,nvv;
 public Card[] cards;
 public override string ToString(){return lang.ToUpper()+"    "+term;}
 public string Detail(){
  string s=term+"   /   "+pos+"\n"+meaning+"\n\n"+grammar+"\n\n"+example+"\n"+translation+"\n\nCẦN NHỚ   •   "+focus;
  int i=0;
  foreach(var a in new[]{family,compounds,related,chunks,nvv}){
   string title=new[]{"HỌ TỪ","TỪ GHÉP","LIÊN QUAN","CỤM TỪ","NOMEN-VERB-VERBINDUNGEN"}[i++];
   if(a.Length>0)s+="\n\n"+title+"\n"+String.Join("\n",a);
  }
  return s;
 }
}
public class Pack {public int version; public Word[] entries;}
public class Store {
 public List<Word> words=new List<Word>();
 public List<string> inbox=new List<string>();
 public Dictionary<string,int> days=new Dictionary<string,int>();
 public static Codec JS(){return new Codec();}
 static void Check(bool yes){if(!yes)throw new FormatException("Cần JSON v1 gồm 1–5 mục, mỗi mục 2–4 thẻ đủ câu hỏi và đáp án.");}
 static bool Valid(params string[] v){return v.All(x=>!String.IsNullOrWhiteSpace(x)&&x.Length<=4000);}
 public int Import(string raw){
  raw=raw.Trim().TrimStart('\uFEFF');
  if(raw.StartsWith("```")&&raw.EndsWith("```")&&raw.Contains("\n")) raw=raw.Substring(0,raw.Length-3).Split(new[]{'\n'},2)[1];
  Check(raw.Length<500000 && !raw.Contains("\"__type\""));
  raw=raw.Trim();
  if(!raw.StartsWith("{")||!raw.EndsWith("}"))throw new FormatException("Cần sao chép trọn khối JSON, từ { đến }.");
  var p=JS().Deserialize<Pack>(raw);
  Check(p!=null&&p.version==1&&p.entries!=null&&p.entries.Length>=1&&p.entries.Length<=5);
  foreach(var w in p.entries){
   Check(w!=null&&Valid(w.term,w.lang,w.pos,w.meaning,w.grammar,w.example,w.translation,w.focus));
   foreach(var a in new[]{w.family,w.related,w.compounds,w.chunks,w.nvv})Check(a!=null&&a.Length<=5&&Valid(a));
   Check(w.cards!=null&&w.cards.Length>=2&&w.cards.Length<=4);
   foreach(var c in w.cards){
    Check(c!=null&&Valid(c.front,c.back)&&"speak gap family grammar nvv".Split(' ').Contains(c.kind));
    c.step=c.tries=c.ok=0;c.due=0;
   }
  }
  int n=0;
  foreach(var w in p.entries){
   w.term=w.term.Trim();w.lang=w.lang.Trim().ToLowerInvariant();
   if(words.Any(x=>x.lang==w.lang&&x.term==w.term&&x.meaning.Trim()==w.meaning.Trim()))continue;
   words.Add(w);n++;
  }
  return n;
 }
 public void Save(string path){
  string tmp=path+".tmp";
  File.WriteAllText(tmp,JS().Serialize(this));
  if(File.Exists(path))File.Replace(tmp,path,path+".bak");else File.Move(tmp,path);
 }
 public static Store Load(string path){return File.Exists(path)?JS().Deserialize<Store>(File.ReadAllText(path)):new Store();}
 public IEnumerable<Card> All(){return words.SelectMany(w=>w.cards);}
 public List<Card> Due(){long now=DateTime.UtcNow.Ticks;return All().Where(c=>c.due<=now).OrderBy(c=>c.due==0?long.MaxValue:c.due).ToList();}
}
