using System.Collections.Generic;
using System;
using System.IO;
using UnityEngine;

namespace AnimeDungeon {
// Test profiles start empty: missing keys use game defaults, never the real save.
// Gameplay uses a versioned snapshot; existing preferences keep their keys/types.
public static class ProfileStore {
 static readonly Dictionary<string,int> testInts=new();
 static readonly Dictionary<string,float> testFloats=new();
 static ProgressRepository repository,reviewRepository;
 static bool transaction;
 #if UNITY_EDITOR
 const string ProgressFileName="HuyenVucProgress.Editor.json";
 #else
 const string ProgressFileName="HuyenVucProgress.json";
 #endif
 static ProgressRepository Progress=>reviewRepository??(repository??=CreateRepository());
 static ProgressRepository CreateRepository()=>PlaytestProfile.Active?new ProgressRepository(PlaytestProfile.ProgressPath):new ProgressRepository(Path.Combine(Application.persistentDataPath,ProgressFileName),PlayerPrefs.HasKey,k=>PlayerPrefs.GetInt(k));
 static bool IsolatedSettings=>CampaignProgress.TestMode||reviewRepository!=null||PlaytestProfile.Active;
 public static string ProgressError=>CampaignProgress.TestMode?"":(reviewRepository??repository)?.LastError??"";

 public static int GetInt(string key,int fallback=0)=>CampaignProgress.TestMode
  ?(testInts.TryGetValue(key,out var value)?value:fallback):ProgressRepository.Owns(key)?Progress.Get(key,fallback):IsolatedSettings?(testInts.TryGetValue(key,out var setting)?setting:fallback):PlayerPrefs.GetInt(key,fallback);
 public static float GetFloat(string key,float fallback=0)=>IsolatedSettings
  ?(testFloats.TryGetValue(key,out var value)?value:fallback):PlayerPrefs.GetFloat(key,fallback);
 public static bool HasKey(string key)=>CampaignProgress.TestMode
  ?testInts.ContainsKey(key)||testFloats.ContainsKey(key):ProgressRepository.Owns(key)?Progress.Has(key):IsolatedSettings?testInts.ContainsKey(key)||testFloats.ContainsKey(key):PlayerPrefs.HasKey(key);
 public static void SetInt(string key,int value){
  if(CampaignProgress.TestMode)testInts[key]=value;else if(ProgressRepository.Owns(key))Progress.Set(key,value);else if(IsolatedSettings)testInts[key]=value;else PlayerPrefs.SetInt(key,value);
 }
 public static void SetFloat(string key,float value){
  if(IsolatedSettings)testFloats[key]=value;else PlayerPrefs.SetFloat(key,value);
 }
 public static bool Save(){if(transaction||CampaignProgress.TestMode)return true;bool saved=Progress.Save();if(!IsolatedSettings)PlayerPrefs.Save();return saved;}
 // Group multi-key changes into one durable snapshot. A failed commit rolls
 // back the in-memory changes so callers cannot acknowledge an unpaid reward.
 public static bool Transaction(Action action){
  if(transaction)throw new InvalidOperationException("Nested progress transaction");
  var snapshot=CampaignProgress.TestMode?new Dictionary<string,int>(testInts):Progress.Capture();
  transaction=true;
  try{
   action();transaction=false;
   if(Save())return true;
   Restore(snapshot);return false;
  }catch{transaction=false;Restore(snapshot);throw;}
 }
 static void Restore(Dictionary<string,int> snapshot){if(CampaignProgress.TestMode){testInts.Clear();foreach(var item in snapshot)testInts[item.Key]=item.Value;}else Progress.Restore(snapshot);}
 internal static void ResetTest(){testInts.Clear();testFloats.Clear();}
 internal static void ResetTestPreferences()=>testFloats.Clear();
 #if UNITY_EDITOR
 // File-backed fixtures exercise the production path without touching user data.
 public static IDisposable ReviewProfile(ProgressRepository fixture){if(CampaignProgress.TestMode||reviewRepository!=null)throw new InvalidOperationException("Profile already in use");reviewRepository=fixture??throw new ArgumentNullException(nameof(fixture));ResetTest();return new ReviewScope();}
 public static void ReloadReviewProfile(ProgressRepository fixture){if(reviewRepository==null)throw new InvalidOperationException("No review profile");reviewRepository=fixture;}
 sealed class ReviewScope:IDisposable {public void Dispose(){reviewRepository=null;ResetTest();}}
 #endif
}
}
