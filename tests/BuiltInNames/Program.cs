using System; using System.IO; using System.Linq; using System.Collections.Generic; using System.Reflection;
using Koch3DconnexionKeys;
class T {
  static Settings S(){ var s=new Settings(); var d=new Dictionary<string,string[]>{
   {"f_boss_extrude",new[]{"Boss Extrude","BOSS_EXTRUDE"}},{"f_cut_extrude",new[]{"Cut Extrude","CUT_EXTRUDE"}},{"f_fillet",new[]{"Fillet","FILLET_EDGE"}},
   {"f_chamfer",new[]{"Chamfer","CHAMFER_EDGE"}},{"f_undo",new[]{"Undo","UNDO"}},{"f_redo",new[]{"Redo","REDO"}},{"f_select_all",new[]{"Select All","SELECTALL"}},
   {"f_save",new[]{"Save","SAVE_DESIGN"}},{"f_copy",new[]{"Copy","COPY"}},{"f_paste",new[]{"Paste","PASTE"}}};
   foreach(var k in d) s.Functions.Add(new KeyFunction{Id=k.Key,Name=k.Value[0],Command=k.Value[1]}); return s; }
  static void Run(string title, List<FoundCommand> found, string lang){
    var m=typeof(Settings).Assembly.GetType("Koch3DconnexionKeys.BuiltInNames");
    var s=S(); int n=(int)m.GetMethod("Localize").Invoke(null,new object[]{s,found,lang});
    Console.WriteLine("== "+title+" [language "+(lang==""?"not readable":lang)+"]: renamed "+n+"  why: "+m.GetProperty("LastWhy").GetValue(null));
    foreach(var f in s.Functions) Console.WriteLine("   "+f.Id+" -> "+f.Name); }
  static void Main(string[] a){
    var en=File.ReadAllLines(a[0]).Skip(1).Select(l=>l.Split('\t')).Where(p=>p.Length>4).Select(p=>new FoundCommand{Caption=p[0],Id=p[1],Page=p[4],Shortcut=p[5]}).ToList();
    foreach(var l in new[]{"enu",""}) Run("English Alibre ("+en.Count+" commands)", en, l);
    var de=new List<FoundCommand>();
    var g=new Dictionary<string,string>{{"UNDO","Rückgängig"},{"REDO","Wiederholen"},{"COPY","Kopieren"},{"PASTE","Einfügen"},{"SELECTALL","Alles auswählen"},
      {"FILLET_EDGE","Verrundung"},{"CHAMFER_EDGE","Fase"},{"SAVE_DESIGN","Speichern"},{"BOSS_EXTRUDE","Linear austragen"},{"CUT_EXTRUDE","Linear ausschneiden"},
      {"SKETCH_CHAMFER","Chamfer"},{"SKETCH_FILLET","Fillet"},{"CMD_SKETCH3D_FILLET","Fillet"},{"MIRROR_SKETCH","Mirror"}};
    foreach(var k in g) de.Add(new FoundCommand{Id=k.Key,Caption=k.Value,Page="Modell / Bearbeiten"});
    de.Add(new FoundCommand{Id="Copy",Caption="Copy"}); // id in second spelling, caption left as-is
    for(int i=0;i<60;i++) de.Add(new FoundCommand{Id="X"+i,Caption="Befehl "+i});
    foreach(var l in new[]{"deu",""}) Run("German Alibre", de, l);
    Run("English list but setting says German (setting wins)", en, "deu");
  } }
