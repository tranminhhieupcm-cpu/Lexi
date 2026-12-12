// FSRS-6 memory model. See THIRD-PARTY-NOTICES.txt for MIT attribution.
using System;
using System.Linq;
using System.Collections.Generic;
public partial class Card {
 public double stability,difficulty;
 public long last;
 public int lapses;
 static readonly double[] w={.212,1.2931,2.3065,8.2956,6.4133,.8334,3.0194,.001,1.8722,.1666,.796,1.4835,.0614,.2629,1.6483,.6014,1.8729,.5425,.0912,.0658,.1542};
 static double Initial(int rating){return w[4]-Math.Exp(w[5]*(rating-1))+1;}
 public Card Copy(){return (Card)MemberwiseClone();}
 public Card Fresh(){return new Card{kind=kind,front=front,back=back};}
 public string Forecast(int r,long t){
  var c=Copy();c.Rate(r,t);
  return r==1?"5 phút":((c.due-t)/TimeSpan.TicksPerDay)+" ngày";
 }
 public void Rate(int r,long now){
  if(r<1||r>4)throw new ArgumentOutOfRangeException("rating");
  double s=stability,d=difficulty;
  double days=Math.Floor(Math.Max(0,(now-last)/(double)TimeSpan.TicksPerDay));
  if(s<=0||last==0){
   s=w[r-1];d=Initial(r);
  }else{
   if(days==0){
    double k=Math.Exp(w[17]*(r-3+w[18]))*Math.Pow(s,-w[19]);
    s*=r==1?k:Math.Max(1,k);
   }else{
    double recall=Math.Pow(1+(Math.Pow(.9,-1/w[20])-1)*days/s,-w[20]);
    if(r==1)s=Math.Min(w[11]*Math.Pow(d,-w[12])*(Math.Pow(s+1,w[13])-1)*Math.Exp((1-recall)*w[14]),s/Math.Exp(w[17]*w[18]));
    else s*=1+Math.Exp(w[8])*(11-d)*Math.Pow(s,-w[9])*(Math.Exp((1-recall)*w[10])-1)*(r==2?w[15]:r==4?w[16]:1);
   }
   d=w[7]*Initial(4)+(1-w[7])*(d-w[6]*(r-3)*(10-d)/9);
  }
  stability=Math.Max(.001,Math.Min(s,36500));
  difficulty=Math.Max(1,Math.Min(10,d));
  last=now;tries++;if(r>=3)ok++;if(r==1)lapses++;
  // At target retention 0.9 the interval equals stability in days.
  due=now+(r==1?TimeSpan.TicksPerMinute*5:TimeSpan.TicksPerDay*(long)Math.Max(1,Math.Round(stability)));
 }
}
public partial class Store {
 public int goal;
 public int Goal(){return goal>0?goal:20;}
 public int Count(DateTime d){int n;return days.TryGetValue(d.ToString("yyyy-MM-dd"),out n)?n:0;}
 public int Streak(){
  DateTime d=DateTime.Today;if(Count(d)==0)d=d.AddDays(-1);
  int i=0;while(Count(d.AddDays(-i))>0)i++;return i;
 }
 public List<Card> QueueFor(IEnumerable<Word> source,long now,bool weak){
  var groups=source.Where(x=>!x.archived).Select(x=>x.cards.Where(c=>weak?c.tries>0&&c.ok*5L<c.tries*4L:c.due<=now)
   .OrderBy(c=>c.due==0?long.MaxValue:c.due).ToArray()).ToList();
  var result=new List<Card>();
  for(int i=0;i<4;i++)result.AddRange(groups.Where(a=>a.Length>i).Select(a=>a[i]).OrderBy(c=>c.due==0?long.MaxValue:c.due));
  return result;
 }
 public static Store ParseBackup(string json){
  var data=JS().Deserialize<BackupData>(json);Check(data!=null);var d=new Store{words=data.words,inbox=data.inbox,days=data.days,goal=data.goal};
  Check(d!=null&&d.words!=null&&d.inbox!=null&&d.days!=null&&d.inbox.All(x=>x!=null)&&d.days.Values.All(x=>x>=0));
  foreach(var x in d.words){
   Validate(x);
   foreach(var c in x.cards)Check(c.ok>=0&&c.tries>=c.ok&&c.tries<10000000&&c.due>=0&&c.due<=DateTime.MaxValue.Ticks&&c.last>=0&&c.last<=DateTime.MaxValue.Ticks&&c.stability>=0&&c.stability<=36500&&c.difficulty>=0&&c.difficulty<=10);
  }
  return d;
 }
}
public class BackupData { public List<Word> words; public List<string> inbox; public Dictionary<string,int> days; public int goal; }
