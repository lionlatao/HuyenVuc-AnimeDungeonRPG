using System.Collections;
using UnityEngine;
namespace AnimeDungeon {
// Keep PlayerPrefs' existing product namespace while giving the Windows window
// the public game title. No registry migration or save-file rename is needed.
public class GameWindow:MonoBehaviour {
 #if UNITY_STANDALONE_WIN && !UNITY_EDITOR
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern bool SetWindowText(System.IntPtr hwnd,string title);
 #endif
 IEnumerator Start(){yield return null;
 #if UNITY_STANDALONE_WIN && !UNITY_EDITOR
 var handle=System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;if(handle!=System.IntPtr.Zero)SetWindowText(handle,GameIdentity.Title+" — "+GameIdentity.Subtitle);
 #endif
 }
}
}
