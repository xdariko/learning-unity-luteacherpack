using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Diagnostics;
using System.IO;
using System.Linq;

#if UNITY_EDITOR

public class ProjectLauncher : EditorWindow
{

    public static Process LaunchUnityProject(string projectPath)
    {
        if (!Directory.Exists(projectPath) || !Directory.Exists(Path.Combine(projectPath, "Assets")))
        {
            UnityEngine.Debug.LogError($"Project not found or is not correct: {projectPath}");
            return null;
        }

        string unityExePath = GetUnityExecutablePath();
        
        if (string.IsNullOrEmpty(unityExePath))
        {
            UnityEngine.Debug.LogError("Cannot fount the Unity executeble file");
            return null;
        }

        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = unityExePath,
                Arguments = $"-projectPath \"{projectPath}\"",
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Normal
            };

            return Process.Start(startInfo);
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError($"Error for launching Unity: {e.Message}");
            return null;
        }
    }

    private static string GetUnityExecutablePath()
    {
        string editorPath = Path.GetDirectoryName(EditorApplication.applicationPath);
        
        if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            return Path.Combine(editorPath, "Unity.exe");
        }
        else if (Application.platform == RuntimePlatform.OSXEditor)
        {
            return Path.Combine(editorPath, "Unity");
        }
        
        return null;
    }
}
#endif
