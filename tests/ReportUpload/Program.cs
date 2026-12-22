using System; using System.IO; using System.Collections.Generic; using System.Reflection;
class T{ static void Main(string[] a){
 var asm=typeof(Koch3DconnexionKeys.Settings).Assembly;
 var m=asm.GetType("Koch3DconnexionKeys.ReportUpload").GetMethod("Upload");
 Action<string> log=s=>Console.WriteLine(DateTime.Now.ToString("HH:mm:ss")+"  "+s);
 foreach(var url in a){ Console.WriteLine("== "+url);
  try{ var r=m.Invoke(null,new object[]{url,"/tmp/phpt/t.zip",new Dictionary<string,string>{{"product","3Dconnexion Keys"},{"version","0.15.4"}},log}); Console.WriteLine("   answer: "+r);}
  catch(TargetInvocationException e){ log("Report step: sending failed - "+e.InnerException.GetType().Name+": "+e.InnerException.Message);} } } }
