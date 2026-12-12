using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization.Json;
using System.Text;
public class Codec {
 DataContractJsonSerializer Get(Type t){return new DataContractJsonSerializer(t,new DataContractJsonSerializerSettings{ UseSimpleDictionaryFormat=true,MaxItemsInObjectGraph=4000000 });}
 public T Deserialize<T>(string raw){using(var stream=new MemoryStream(Encoding.UTF8.GetBytes(raw)))return (T)Get(typeof(T)).ReadObject(stream);}
 public string SerializeWord(Word w){using(var stream=new MemoryStream()){Get(typeof(Word)).WriteObject(stream,w);return Encoding.UTF8.GetString(stream.ToArray());}}
 public string Serialize(Store db){using(var stream=new MemoryStream()){Get(typeof(Store)).WriteObject(stream,db);return Encoding.UTF8.GetString(stream.ToArray());}}
}

public partial class Card {
 public string kind,front,back;
 public long due;
 public int step,tries,ok;

}
public class Word {
 public bool archived,star;
 public string tag;
 public string lang,term,pos,meaning,grammar,example,translation,focus;
 public string[] family,compounds,related,chunks,nvv;
 public Card[] cards;
 public override string ToString(){return (star?"★ ":"")+lang.ToUpper()+"    "+term;}
 public string Detail(){
  string s=(String.IsNullOrEmpty(tag)?"":tag+"\n")+term+"   /   "+pos+"\n"+meaning+"\n\n"+grammar+"\n\n"+example+"\n"+translation+"\n\nCẦN NHỚ   •   "+focus;
  int i=0;
  foreach(var a in new[]{family,compounds,related,chunks,nvv}){
   string title=new[]{"HỌ TỪ","TỪ GHÉP","LIÊN QUAN","CỤM TỪ","NOMEN-VERB-VERBINDUNGEN"}[i++];
   if(a.Length>0)s+="\n\n"+title+"\n"+String.Join("\n",a);
  }
  return s;
 }
}
public class Pack {public int version; public Word[] entries;}
public partial class Store {
 public List<Word> words=new List<Word>();
 public List<string> inbox=new List<string>();
 public Dictionary<string,int> days=new Dictionary<string,int>();
 public static Codec JS(){return new Codec();}
 static void Check(bool yes){if(!yes)throw new FormatException("Cần JSON v1 gồm 1–5 mục, mỗi mục 2–4 thẻ đủ câu hỏi và đáp án.");}
 static bool Valid(params string[] v){return v.All(x=>!String.IsNullOrWhiteSpace(x)&&x.Length<=4000);}
 public static void Validate(Word w){
   Check(w!=null&&Valid(w.term,w.lang,w.pos,w.meaning,w.grammar,w.example,w.translation,w.focus));
   foreach(var a in new[]{w.family,w.related,w.compounds,w.chunks,w.nvv})Check(a!=null&&a.Length<=5&&Valid(a));
   Check(w.cards!=null&&w.cards.Length>=2&&w.cards.Length<=4);
   foreach(var c in w.cards){
    Check(c!=null&&Valid(c.front,c.back)&&"speak gap family grammar nvv".Split(' ').Contains(c.kind));
   }
 }
 public int Import(string raw){
  raw=raw.Trim().TrimStart('\uFEFF');
  if(raw.StartsWith("```")&&raw.EndsWith("```")&&raw.Contains("\n")) raw=raw.Substring(0,raw.Length-3).Split(new[]{'\n'},2)[1];
  Check(raw.Length<500000 && !raw.Contains("\"__type\""));
  raw=raw.Trim();
  if(!raw.StartsWith("{")||!raw.EndsWith("}"))throw new FormatException("Cần sao chép trọn khối JSON, từ { đến }.");
  var p=JS().Deserialize<Pack>(raw);
  Check(p!=null&&p.version==1&&p.entries!=null&&p.entries.Length>=1&&p.entries.Length<=5);
  foreach(var w in p.entries){
   Validate(w);
   w.cards=w.cards.Select(c=>c.Fresh()).ToArray();
   w.tag="";w.archived=w.star=false;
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
  if(File.Exists(path)){
   string daily=path+"."+DateTime.Today.ToString("yyyyMMdd")+".daily";
   if(!File.Exists(daily))File.Copy(path,daily);
   foreach(var f in Directory.GetFiles(Path.GetDirectoryName(Path.GetFullPath(path)),Path.GetFileName(path)+".????????.daily").OrderByDescending(x=>x).Skip(7))
    if(System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(f),@"[.]\d{8}[.]daily$"))try{File.Delete(f);}catch(IOException){}
  }
  File.WriteAllText(tmp,JS().Serialize(this));
  if(File.Exists(path))File.Replace(tmp,path,path+".bak");else File.Move(tmp,path);
 }
 public static Store Load(string path){return File.Exists(path)?JS().Deserialize<Store>(File.ReadAllText(path)):new Store();}
 public IEnumerable<Card> All(){return words.SelectMany(w=>w.cards);}
 public List<Card> Due(){return QueueFor(words,DateTime.UtcNow.Ticks,false);}
}
