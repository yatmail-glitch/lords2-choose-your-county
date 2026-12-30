using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Globalization;
[assembly:System.Reflection.AssemblyTitle("Choose Your County")]
[assembly:System.Reflection.AssemblyCompany("YaT")]
[assembly:System.Reflection.AssemblyVersion("1.1.0.0")]
class County {
 const string title="Lords of the Realm II - Choose Your County 1.1 | YaT";
 const string steamOriginal="6fec043e59ed3d7ad5de5b313093b8e2ee2d7832ccc224705e010bfe164d004a";
 const string steamPatched="88641edfee2ff369080fff05f08df4c1d4e2eb068546129e964dd2169d61e229";
 const string stock="b077d0fb97b34590e031880b311269ed21645c9c479d67caa85d54eceb73ca37";
 const string v1="9b87061b572c02098a963e33990cd484f0beabed57a12d2437e10e3c91cc1ecb";
 const string current="f708dfb62a612cd766b6c97183ca92e04a83fc5cd2e6ab0ff239cf0652e5ec4a";
 static bool ru=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ru";
 static string L(string en,string rus){return ru?rus:en;}
 static void Require(bool ok,string text){if(!ok)throw new IOException(text);}
 static string Hash(byte[] bytes){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();}
 static string Digest(string p){return Hash(File.ReadAllBytes(p));}
 static string Locate(){
  string steam=null;
  try{steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;}catch(System.Security.SecurityException){}catch(UnauthorizedAccessException){}
  if(String.IsNullOrEmpty(steam)){
   foreach(string path in new[]{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam"),@"C:\Steam"})
    if(Directory.Exists(Path.Combine(path,"steamapps"))){steam=path;break;}
  }
  var roots=new List<string>();
  if(!String.IsNullOrEmpty(steam)){
   roots.Add(steam);
   var vdf=Path.Combine(steam,@"steamapps\libraryfolders.vdf");
   if(File.Exists(vdf))foreach(string line in File.ReadLines(vdf)){
    Match m=Regex.Match(line,"^\\s*\"path\"\\s*\"([^\"]+)\"",RegexOptions.IgnoreCase);
    if(m.Success)roots.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
   }
  }
  foreach(var root in roots){
   string exe=Path.Combine(root,@"steamapps\common\Lords of the Realm II\English\Lords of the Realm II\Lords2.exe");
   if(File.Exists(exe))return Path.GetFullPath(exe);
  }
  return null;
 }
 static byte[] Patch(byte[] bytes){
   bool steamBuild=Hash(bytes)==steamOriginal;
   Require(steamBuild||Hash(bytes)==stock,"Unsupported Lords2.exe");
   Array.Resize(ref bytes,1032704);
   Convert.FromBase64String("Bw==").CopyTo(bytes,134);
   Convert.FromBase64String("8A==").CopyTo(bytes,157);
   Convert.FromBase64String("oA==").CopyTo(bytes,209);
   Convert.FromBase64String("aA==").CopyTo(bytes,464);
   Convert.FromBase64String("LmNvdW50eQ==").CopyTo(bytes,616);
   Convert.FromBase64String("vQM=").CopyTo(bytes,624);
   Convert.FromBase64String("kB4=").CopyTo(bytes,629);
   Convert.FromBase64String("BA==").CopyTo(bytes,633);
   Convert.FromBase64String("vg8=").CopyTo(bytes,637);
   Convert.FromBase64String("IA==").CopyTo(bytes,652);
   Convert.FromBase64String("YA==").CopyTo(bytes,655);
   Convert.FromBase64String("P5ccAA==").CopyTo(bytes,126417);
   Convert.FromBase64String("6fR5Gw==").CopyTo(bytes,199204);
   Convert.FromBase64String("kA==").CopyTo(bytes,199209);
   Convert.FromBase64String("9Vcb").CopyTo(bytes,207879);
   Convert.FromBase64String("TFcb").CopyTo(bytes,208048);
   Convert.FromBase64String("uVYb").CopyTo(bytes,208195);
   Convert.FromBase64String("7BQVAA==").CopyTo(bytes,618256);
   Convert.FromBase64String("HRQV").CopyTo(bytes,619012);
   Convert.FromBase64String("YOgAAAAAW4HrBpBeAMeDYO5cAAAAAABh6RoQ6P8PhAeG5P9g6AAAAABbgespkF4Ag7swMFUAAA+F0QAAAIO78KBXAAAPhcQAAACDuyDTVwAAD4W3AAAAgLuM61oAAA+FqgAAAIC7UKxOAB8PhZ0AAACLg/AwVQCD6AeD+AEPh4sAAACAu7SvTgAAD4R+AAAAi4P8ZU4ALe4BAACD+H8Ph2oAAACLi/RlTgCD6QyD+X8Ph1gAAADB4QcByA+2hAPwr1IASIP4Dw+HQQAAAEA7g9zVVgAPhzQAAAA7g2DuXAAPhQIAAAAxwImDYO5cAIuDNPBTAImDZO5cAMeDSMlXAAEAAADHg0DTVwACAAAAYelSheT//3QkDP90JAz/dCQM6Ex74v+DxAxg6AAAAABbgesukV4Ag7swMFUAAA+F4QAAAIO78KBXAAAPhdQAAACDuyDTVwAAD4XHAAAAgLuM61oAAA+FugAAAIC7UKxOAB8Pha0AAACLg/AwVQCD6AeD+AEPh5sAAACLg2TuXAA7gzTwUwAPhYkAAACLg2DuXABIg/gPD4d5AAAAQDuD3NVWAA+HbAAAAInHMfaJ+DiEM/CvUgAPhUwAAAAPtoQzkJVWAIPoCoP4Aw+HOAAAAA+2i2rAVwCD+QUPhygAAACNjMsEKU0AD7YEAVCJ8MHoB4PADFCJ8IPgfwXuAQAAUOi0p+H/g8QMRoH+AEAAAA+CmP///2HD6DUq6/9g6AAAAABbgeswkl4AjYONKkMAOUUED4V1AQAAg7swMFUAAA+FaAEAAIO78KBXAAAPhVsBAACDuyDTVwAAD4VOAQAAgLuM61oAAA+FQQEAAIC7UKxOAB8PhTQBAACLg/AwVQCD6AeD+AEPhyIBAACDu8zIVwABD4UVAQAAi7Pc1VYAjUb+g/gOD4cDAQAAMf8xyUFpwWABAACAvAMFv1cAAA+FDgAAAIC8Awe/VwAAD4QDAAAAD6vPg/kFD4LR////98cCAAAAD4TEAAAAifgxydHog9EAhcAPhfP///858Q+HqwAAAIPsEDHAQIhEBP858A+C8////7kBAAAAD6PPD4N0AAAAg/kBD4U3AAAAi4Nk7lwAO4M08FMAD4UlAAAAi4Ng7lwASIP4Dw+HFQAAAEA7g9zVVgAPhwgAAABIicLpIwAAAFHo0Lbh/4uDXOpaAInBMdL39inRAfGB+QCAAAAPh9////9ZigQUiIRLsI1WAE6KBDSIBBRBg/kGD4J5////g8QQx4Ng7lwAAAAAAGHDAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA==").CopyTo(bytes,1031680);
   Require(Hash(bytes)==(steamBuild?steamPatched:current),"Patch validation failed");
   return bytes;
 }
 static void Apply(string p,string before){
   bool steamBuild=before==steamOriginal||before==steamPatched;
   string original=steamBuild?steamOriginal:stock;
   string patched=steamBuild?steamPatched:current;
   string backup=p+(steamBuild?".county-steam-original":".county-original");
   bool undo=before==patched;
   Require(before==original||undo||before==v1,"Unsupported build");
   Require((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,"Invalid path");
   bool exists=File.Exists(backup);
   Require((exists && Digest(backup)==original)||(!exists && before==original),L("Original backup missing or different. No changes made.","Резервная копия отсутствует или отличается. Изменений нет."));
   var data=File.ReadAllBytes(before==original?p:backup);
   if(!undo)data=Patch(data);
   string after=undo?original:patched;
   string temp=p+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{
    using(var s=new FileStream(temp,FileMode.CreateNew,FileAccess.Write))s.Write(data,0,data.Length);
    Require(Digest(temp)==after && Digest(p)==before && (exists?Digest(backup)==original:!File.Exists(backup)),"Files changed. Cancelled.");
    File.Replace(temp,p,exists?null:backup);
    Require(Digest(p)==after && Digest(backup)==original,"Verify game and backup files.");
   }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 [STAThread] static int Main(){
  try{
   Application.EnableVisualStyles();
   string p=null;
   try{p=Locate();}catch(IOException){}catch(UnauthorizedAccessException){}
   if(p==null){
    using(var dlg=new OpenFileDialog()){dlg.Title=L("Select Lords2.exe","Выберите Lords2.exe");dlg.Filter="Lords2.exe|Lords2.exe";if(dlg.ShowDialog()!=DialogResult.OK)return 0;p=dlg.FileName;}
   }
   string hash=Digest(p);
   Require(hash==steamOriginal||hash==steamPatched||hash==stock||hash==current||hash==v1,L("Unsupported build. No changes made. Please report this SHA-256 on GitHub.","Эта версия не поддерживается. Файлы не изменены. Сообщите этот SHA-256 на GitHub.")+"\n\n"+hash);
   Require(Process.GetProcessesByName("Lords2").Length==0,L("Please close the game.","Сначала закройте игру."));
   bool undo=hash==current||hash==steamPatched;
   string question=undo?L("Already installed. Restore the original?","Уже установлено. Восстановить оригинал?"):hash==v1?L("Update from 0.1 and keep the original backup?","Обновить 0.1 с сохранением резервной копии?"):L("Install the mod and back up Lords2.exe?","Установить мод и сохранить резервную копию Lords2.exe?");
   if(MessageBox.Show(question+"\n\n"+p,title,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return 0;
   Apply(p,hash);
   MessageBox.Show(undo?L("Original restored.","Оригинал восстановлен."):L("Installed. Launch from Steam. Run this tool again to restore the original.","Готово. Запускайте игру через Steam. Для отката снова откройте установщик."),title);return 0;
  }catch(Exception e){MessageBox.Show(e.Message,title,MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}
 }
}
