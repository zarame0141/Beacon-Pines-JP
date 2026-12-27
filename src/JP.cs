using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Security.Cryptography;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using TMPro;
using UnityEngine.TextCore.LowLevel;
[assembly:AssemblyTitle("Beacon Pines JP")]
[assembly:AssemblyCompany("zarame0141")]
[assembly:AssemblyProduct("Beacon Pines JP")]
[assembly:AssemblyDescription("https://zarame0141.github.io/Beacon-Pines-JP/")]
[assembly:AssemblyVersion("1.0.0.0")]
[BepInPlugin("local.bp.jp","Beacon Pines JP","1.0.0")]
public class BPJP:BaseUnityPlugin {
 static Dictionary<string,string> table=new Dictionary<string,string>();
 static Dictionary<string,string> cache=new Dictionary<string,string>();
 static ConditionalWeakTable<string,string> voice=new ConditionalWeakTable<string,string>();
 static Harmony h=new Harmony("local.bp.jp");
 static string dir;
 static TMP_FontAsset asset;
 static bool tried;
 static MethodInfo eval;
 static string Get(string s){
  if(String.IsNullOrEmpty(s)||s.Length>4000)return s;
  string t;
  if(cache.TryGetValue(s,out t))return t;
  using(var hash=new SHA256Managed()){
   string key=BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-","");
   if(!table.TryGetValue(key,out t))t=s;
  }
  if(cache.Count>25000)cache.Clear();
  cache[s]=t;return t;
 }
 public static string Display(string s,bool quote){
  string en=(string)eval.Invoke(null,new object[]{s,quote});
  string t=Get(s);
  if(t==s)return en;
  string jp=new string(((string)eval.Invoke(null,new object[]{t,quote})).ToCharArray());
  voice.Add(jp,en);return jp;
 }
 static IEnumerable<CodeInstruction> RenderOnly(IEnumerable<CodeInstruction> instructions){
  foreach(var ins in instructions){
   var m=ins.operand as MethodInfo;
   if(m==eval)ins.operand=AccessTools.Method(typeof(BPJP),"Display");
   yield return ins;
   if(m!=null&&m.Name=="get_nameText")
    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Call,AccessTools.Method(typeof(BPJP),"Get"));
  }
 }
 static void Voice(ref string __0){string e;if(__0!=null&&voice.TryGetValue(__0,out e))__0=e;}
 static readonly HashSet<string> labels=new HashSet<string>("再開|リンク|音声|映像|はじめから|終了|全体音量|音楽の音量|語りの音量|文字送り音量|音量を初期化|解像度|全画面|キャンセル|本当によろしいですか？|進行状況が消去されます。|サイト|続きから|分岐をやり直す|前回の続きまで飛ばす|この分岐は途中までプレイ済みです。".Split('|'));
 static void Label(TMP_Text x,string t){
  if(asset==null||String.IsNullOrEmpty(t)||(!labels.Contains(t.Trim())&&x.name!="word"))return;
  if(x.font!=asset){x.font=asset;x.fontSharedMaterial=asset.material;}
 }
 static void Translate(TMP_Text __instance,ref string __0){__0=Get(__0);Label(__instance,__0);}
 static void Enable(TMP_Text __instance){
  FontSetup();
  string s=__instance.text,t=Get(s);
  Label(__instance,t);
  if(t!=s)__instance.text=t;
 }
 static Font font;
 static bool Face(Font __0,int __1,ref FontEngineError __result){
  if(ReferenceEquals(__0,null)||!ReferenceEquals(__0,font))return true;
  __result=FontEngine.LoadFontFace(Path.Combine(dir,"BIZUDPGothic-Regular.ttf"),__1,0);
  return false;
 }
 static void FontSetup(){
  if(tried||TMP_Settings.instance==null)return;
  tried=true;
  font=new Font();
  asset=TMP_FontAsset.CreateFontAsset(font,64,6,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic,true);
  if(asset==null){Debug.LogError("BPJP font unavailable");return;}
  asset.name="BPJP";
  DontDestroyOnLoad(asset);DontDestroyOnLoad(font);
  TMP_Settings.fallbackFontAssets.Insert(0,asset);
 }
 static void Hook(MethodInfo m,string name,bool after=false){
  var p=new HarmonyMethod(typeof(BPJP),name);
  h.Patch(m,after?null:p,after?p:null);
 }
 void Awake(){
  var type=AccessTools.TypeByName("HidingSpot.Story.TextEvaluator");
  if(type==null||type.Module.ModuleVersionId.ToString()!="3c8b8827-c4c4-45b7-a8eb-6ce4e35330c5")return;
  dir=Path.GetDirectoryName(Info.Location);
  foreach(string row in File.ReadAllLines(Path.Combine(dir,"ja.tsv"),Encoding.UTF8)){
   int i=row.IndexOf('\t');if(i==64)table[row.Substring(0,i)]=row.Substring(i+1).Replace("\\n","\n").Replace("\\r","\r");
  }
  eval=AccessTools.Method(type,"FillVariables");
  Hook(AccessTools.Method(typeof(FontEngine),"LoadFontFace",new Type[]{typeof(Font),typeof(int)}),"Face");
  Hook(AccessTools.Method(typeof(FontEngine),"LoadFontFace",new Type[]{typeof(Font),typeof(int),typeof(int)}),"Face");
  Hook(AccessTools.Method(AccessTools.TypeByName("VoiceOverPlayer"),"PlayClipFromLine"),"Voice");
  foreach(var name in new[]{"HidingSpot.Story.BookChoiceNode:Start","HidingSpot.Story.StatementChoiceNode:Start","HidingSpot.Story.StatementNode:Start","HidingSpot.Story.BookTextNode:Start","HidingSpot.Story.AddToDoNode:Start","StoryTree:Highlight","TextBubble:ShowText","HidingSpot.Story.BookChoiceNode:OnCardHighlighted","HidingSpot.Story.StatementChoiceNode:OnCardHighlighted"})
   h.Patch(AccessTools.Method(name,name=="StoryTree:Highlight"?new Type[]{AccessTools.TypeByName("TurningPoint"),typeof(bool),typeof(bool)}:null),transpiler:new HarmonyMethod(typeof(BPJP),"RenderOnly"));
  Hook(AccessTools.Method(typeof(TMP_Text),"set_text"),"Translate");
  Hook(AccessTools.Method(typeof(TextMeshProUGUI),"OnEnable"),"Enable",true);
  Hook(AccessTools.Method(typeof(TextMeshPro),"OnEnable"),"Enable",true);
  Logger.LogInfo("BPJP "+table.Count);
 }
}





