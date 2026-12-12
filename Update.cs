using System;
using System.Net;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Reflection;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
public class Asset {public string name,digest,browser_download_url;public long size;}
public class Release {public string tag_name;public Asset[] assets;}
static class LexiUpdate {
 const string Repo="tranminhhieupcm-cpu/Lexi";
 public static string Current=Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
 static bool busy;
 static WebClient Client(){
  var c=new WebClient();c.Headers["User-Agent"]="Lexi-Windows/"+Current;return c;
 }
 public static bool Valid(Asset a,string tag,byte[] data){
  if(a==null||a.name!="Lexi.exe"||a.browser_download_url!="https://github.com/"+Repo+"/releases/download/"+tag+"/Lexi.exe"||a.size<=0||a.size>16000000)return false;
  if(data==null)return true;
  using(var sha=SHA256.Create())return data.Length==a.size&&a.digest=="sha256:"+BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
 }
 public static async void Check(Form app,string file,bool manual,Action close){
  if(busy)return;busy=true;
  try{
   Release rel;
   using(var c=Client())rel=Store.JS().Deserialize<Release>(await c.DownloadStringTaskAsync("https://api.github.com/repos/"+Repo+"/releases/latest"));
   Version next;
   if(rel==null||rel.tag_name==null||!rel.tag_name.StartsWith("v")||!Version.TryParse(rel.tag_name.Substring(1),out next)||next.Build<0||next.Revision>=0)throw new Exception("Phiên bản không hợp lệ.");
   if(next<=new Version(Current)){if(manual)MessageBox.Show("Bạn đang dùng Lexi "+Current+". Chưa có bản mới hơn.");return;}
   var a=rel.assets.FirstOrDefault(x=>Valid(x,rel.tag_name,null));
   if(a==null||String.IsNullOrEmpty(a.digest))throw new Exception("Thiếu tệp hoặc mã kiểm tra SHA-256.");
   if(MessageBox.Show("Đã có Lexi "+next+". Tải từ GitHub, sao lưu và khởi động lại? Hãy lưu phần đang nhập trước.","Lexi",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
   manual=true;byte[] bytes;
   using(var c=Client())bytes=await c.DownloadDataTaskAsync(a.browser_download_url);
   if(!Valid(a,rel.tag_name,bytes))throw new Exception("Mã SHA-256 không khớp.");
   string exe=Application.ExecutablePath,tmp=exe+"."+Guid.NewGuid().ToString("N")+".tmp",old=exe+"."+Current+".bak";
   try{
    File.WriteAllBytes(tmp,bytes);
    if(AssemblyName.GetAssemblyName(tmp).Version.ToString(3)!=next.ToString())throw new Exception("Sai phiên bản.");
    if(File.Exists(file))File.Copy(file,file+"."+Current+"."+DateTime.Now.Ticks+".bak");
    File.Move(exe,old);
    try{File.Move(tmp,exe);Process.Start(exe,"--restart");}
    catch{if(File.Exists(exe))File.Move(exe,tmp);File.Move(old,exe);throw;}
   }finally{if(File.Exists(tmp))File.Delete(tmp);}
   close();
  }catch(Exception e){if(manual)MessageBox.Show("Không thể cập nhật. "+e.Message);}
  finally{busy=false;}
 }
}
