using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.Networking.Types;
using static Unity.VisualScripting.Member;
using System.Text.RegularExpressions;
using System;
using UnityEngine.TextCore.Text;
using System.Threading;
using System.IO.Compression;
using System.Linq;

public class CourseScript : MonoBehaviour
{
    string debugLog = "";

    public string courseName = "My Course";

    public string learningUnityPath = "";

    public string graphicEditor = "";

    public string LUCoursePath
    {
        get { return Path.Combine(learningUnityPath, "Learning Unity_Data", "StreamingAssets", "Courses"); }
    }

    public string TeacherPackRoot
    {
        get { return Application.dataPath.Replace("/", "\\"); }
    }

    public string TeacherPackDir
    {
        get { return Path.GetDirectoryName(Path.GetDirectoryName(TeacherPackRoot)); }
    }

    public string CoursePath
    {
        get { return Path.Combine(TeacherPackRoot, "Courses", courseName); }
    }

    public string TemplatesPath
    {
        get { return Path.Combine(TeacherPackDir, "Templates"); }
    }

    public string UtilsPath
    {
        get { return Path.Combine(TeacherPackDir, "Utils"); }
    }

    public string PackagesPath
    {
        get { return Path.Combine(TeacherPackDir, "Templates", "Packages"); }
    }

    public string ImagesPath
    {
        get { return Path.Combine(TeacherPackDir, "Templates", "Images"); }
    }

    public string AddsPath
    {
        get { return Path.Combine(TeacherPackDir, "Templates", "Adds"); }
    }

    public string CourseText
    {
        get { return Path.Combine(CoursePath, courseName.ToLower() + ".txt"); }
    }

    public string CourseIcon
    {
        //get { return Path.Combine(CourseFinalPack, courseName.ToLower() + ".png"); }
        get { return Path.Combine(CourseFinalPack, "icon.png"); }
    }

    public string CourseImages
    {
        get { return Path.Combine(CoursePath, "Images"); }
    }

    public string CourseFinalPack
    {
        get { return Path.Combine(CoursePath, "Final Pack"); }
    }

    public string CourseJsonFile
    {
        get { return Path.Combine(CourseFinalPack, courseName.ToLower() + ".json"); }
    }

    public string CourseBundleFile
    {
        get { return Path.Combine(CourseFinalPack, "lessons.txt"); }
    }

    public string CourseProjectFile
    {
        get { return Path.Combine(CourseFinalPack, "project.txt"); }
    }

    public string ProjectRoot
    {
        get { return Path.Combine(TeacherPackDir, "Projects"); }
    }

    public string ProjectPath
    {
        get { return Path.Combine(ProjectRoot, courseName); }
    }

    public string CheckCourseTemplate()
    {
        if (!Directory.Exists(CoursePath))
            return $"No directory \"{CoursePath}\"";
        //if (!File.Exists(CourseText))
        //    return $"No file \"{CourseText}\"";
        if (!Directory.Exists(CourseFinalPack))
            return $"No directory \"{CourseFinalPack}\"";
        //if (!File.Exists(CourseIcon))
        //    return $"No file \"{CourseIcon}\"";
        if (!Directory.Exists(CourseImages))
            return $"No directory \"{CourseImages}\"";
        //if (!File.Exists(Path.Combine(CourseImages, "01-01.png")))
        //
        //
        //
        //
        //return $"No file \"{Path.Combine(CourseImages, "01-01.png")}\"";
        return "";

    }

    void CopyReplace(string source, string destination, params string[] args)
    {
        var s = File.ReadAllText(source);
        for (int i = 0; i < args.Length / 2; i++)
            s = s.Replace(args[2 * i], args[2 * i + 1]);
        File.WriteAllText(destination, s);
    }

    public void CreateCourseTemplate()
    {
        Directory.CreateDirectory(CoursePath);
        //if (!File.Exists(CourseText))
        //    CopyReplace(Path.Combine(TemplatesPath, "CourseText_Template.txt"), CourseText, "%%CourseName%%", courseName);
        Directory.CreateDirectory(CourseFinalPack);
        //if (!File.Exists(CourseIcon))
        //    File.Copy(Path.Combine(templatePath, "CourseIcon_Template.png"), CourseIcon);
        Directory.CreateDirectory(CourseImages);
        var imgFile = Path.Combine(CourseImages, "01-01.png");
        if (!File.Exists(imgFile))
            File.Copy(Path.Combine(TemplatesPath, "Images", "01-01.png"), imgFile);
    }

    Process textEditorProc = new Process();

    public bool TextEditorIsRunning()
    {
        try
        {
            return !textEditorProc.HasExited;
        }
        catch { return false; }
    }


    public void RunTextEditor(string appName, bool fromJSON)
    {
        print(appName);
        textEditorProc.StartInfo.FileName = appName;
        textEditorProc.StartInfo.WorkingDirectory = Path.GetDirectoryName(appName);
        if (fromJSON)
            textEditorProc.StartInfo.Arguments = $"\"{CourseJsonFile}\" \"{CoursePath}\"";
        else
        {
            if (!File.Exists(CourseText))
                CopyReplace(Path.Combine(TemplatesPath, "CourseText_Template.txt"), CourseText, "%%CourseName%%", courseName);
            textEditorProc.StartInfo.Arguments = $"\"{CourseText}\" \"{CourseFinalPack}\"";
        }
        textEditorProc.Start();
    }


#if UNITY_EDITOR
    public void RunExternalProgram(string filePath)
    {
        try
        {
            if (filePath == "Icon")
            {
                if (!File.Exists(CourseIcon))
                    File.Copy(Path.Combine(TemplatesPath, "CourseIcon_Template.png"), CourseIcon);
                Process.Start(graphicEditor, $"\"{CourseIcon}\"");
            }
            else
                Process.Start(filePath);
        }
        catch (System.Exception e)
        {
            EditorUtility.DisplayDialog("Error", e.Message, "OK");
        }
    }
#else
    public void RunExternalProgram(string filePath) { }
#endif


    public bool CheckProjectTemplate(int n)
    {
        if (n >= 0)
            return Directory.Exists(Path.Combine(ProjectPath + " " + n, "Assets"));
        if (n == -1)
            return Directory.Exists(Path.Combine(ProjectPath + " All", "Assets"));
        return Directory.Exists(ProjectPath);
    }


    void CopyLessons(int nMax)
    {
        var spath = Path.Combine("Packages", "com.learningunity.lunity");
        var sspath = new string[2] { Path.Combine("Editor", "EditMode"), Path.Combine("Runtime", "PlayMode") };
        var dstPath = Path.Combine(ProjectPath + " All", spath);
        var srcFile = "";
        var dstFile = "";
        for (int i = 1; i <= nMax; i++)
        {
            var lesName = $"Lesson {i}.cs";
            var srcPath = Path.Combine(ProjectPath + " " + i, spath);
            for (int j = 0; j < 2; j++)
            {
                try
                {
                    srcFile = Path.Combine(srcPath, sspath[j], lesName);
                    dstFile = Path.Combine(dstPath, sspath[j], lesName);
                    File.Copy(srcFile, dstFile, true);
                    //debugLog += srcFile + " -> " + dstFile + "\n";
                }
                catch
                {
                    var dd = "-1: PROBLEM: cannot copy file " + srcFile + " to " + dstFile;
                    debugLog += dd + "\n";
                }
            }

        }
    }

    void MakeFinalZipProject()
    {
#if UNITY_EDITOR
        // ƒанна€ директива нужна, чтобы не возникала ошибка при перекомпил€ции данного скрипта в Runtime режиме
        // (ошибка св€зана с попыткой обращени€ к классу ProjectLauncher, который в Runtime режиме недоступен).
        var packagesDir = Path.Combine(ProjectPath + " 0", "Packages");
        if (!Directory.Exists(packagesDir))
            Directory.CreateDirectory(packagesDir);
        var comDir = Path.Combine(packagesDir, "com.learningunity.lunity");
        if (!Directory.Exists(comDir))
            Directory.CreateDirectory(comDir);
        var editorDir = Path.Combine(comDir, "Editor");
        if (!Directory.Exists(editorDir))
            Directory.CreateDirectory(editorDir);
        var runtimeDir = Path.Combine(comDir, "Runtime");
        if (!Directory.Exists(runtimeDir))
            Directory.CreateDirectory(runtimeDir);
        var editModeDir = Path.Combine(editorDir, "EditMode");
        if (!Directory.Exists(editModeDir))
            Directory.CreateDirectory(editModeDir);
        var playModeDir = Path.Combine(runtimeDir, "PlayMode");
        if (!Directory.Exists(playModeDir))
            Directory.CreateDirectory(playModeDir);




        var dllsPath = Path.Combine(ProjectPath + " All", "Library", "ScriptAssemblies");
        var dllNames = new string[] { "EditMode.dll", "PlayMode.dll", "LUnity.dll" };
        var dllDests = new string[] { editModeDir, playModeDir, editorDir };
        foreach (var e in dllNames)
            File.Delete(Path.Combine(dllsPath, e));
        var csAdds = Path.Combine(AddsPath, "RunTestsFromMenu.cs");
        var csBase = Path.Combine(ProjectPath + " All", "Packages", "com.learningunity.lunity", "Editor", "RunTestsFromMenu.cs");
        var csTemp = Path.Combine(ProjectPath + " 0", "RunTestsFromMenu.cs");
        File.Copy(csBase, csTemp, true);
        File.Copy(csAdds, csBase, true);
        
        Process p = ProjectLauncher.LaunchUnityProject(ProjectPath + " All");
        while (true)
        {
            Thread.Sleep(200);
            bool f = true;
            foreach (var e in dllNames)
                f = f && File.Exists(Path.Combine(dllsPath, e));
            if (f)
            {
                Thread.Sleep(200);
                break;
            }
        }
        p.Kill();
        for (int i = 0; i < dllNames.Length; i++)
        {
            File.Copy(Path.Combine(dllsPath, dllNames[i]), Path.Combine(dllDests[i], dllNames[i]), true);
            File.Delete(Path.Combine(dllsPath, dllNames[i]));
        }
        File.Copy(csTemp, csBase, true);
        File.Delete(csTemp);
        var packagesAllDir = Path.Combine(ProjectPath + " All", "Packages");
        File.Copy(Path.Combine(packagesAllDir, "manifest.json"), Path.Combine(packagesDir, "manifest.json"), true);
        File.Copy(Path.Combine(packagesAllDir, "packages-lock.json"), Path.Combine(packagesDir, "packages-lock.json"), true);
        File.Copy(Path.Combine(packagesAllDir, "com.learningunity.lunity", "package.json"), Path.Combine(comDir, "package.json"), true);


        string pathZip = Path.Combine(CourseFinalPack, "project.txt");
        if (File.Exists(pathZip))
            File.Delete(pathZip);
        ZipFile.CreateFromDirectory(ProjectPath + " 0", pathZip);
#endif

    }

    void CopyDirectory(int n, string sourceDir, string destinationDir)
    {
        if (!Directory.Exists(sourceDir))
            return;
        if (!Directory.Exists(destinationDir))
        {
            try
            { 
                Directory.CreateDirectory(destinationDir);
            }
            catch
            {
                var dd = n + ": PROBLEM: cannot create directory " + destinationDir;
                debugLog += dd + "\n";
                return;
            }
        }

        foreach (string subDir in Directory.GetDirectories(sourceDir))
        {
            string destSubDir = Path.Combine(destinationDir, Path.GetFileName(subDir));
            try
            {
                Directory.CreateDirectory(destSubDir);
                CopyDirectory(n, subDir, destSubDir);
            }
            catch
            {
                var dd = n + ": PROBLEM: cannot create directory " + destSubDir;
                debugLog += dd + "\n";
            }
        }

        foreach (string file in Directory.GetFiles(sourceDir))
        {
            string destFile = Path.Combine(destinationDir, Path.GetFileName(file));
            try
            {
                if (n != -1) 
                {
                    if (Path.GetFileName(file) == "RunTestsFromMenu_Mini.cs")
                        CopyReplace(file, Path.Combine(destinationDir, "RunTestsFromMenu.cs"), "%%numberLesson%%", (n - 1).ToString(),
                            "%%isAll%%", "false");
                    else if (Path.GetFileName(file) == "Lesson_Template.cs")
                        CopyReplace(file, Path.Combine(destinationDir, $"Lesson {n}.cs"), "%%numberLesson%%", n.ToString());
                    else
                        File.Copy(file, destFile, true);
                }
                else
                {
                    if (Path.GetFileName(file) == "RunTestsFromMenu_Mini.cs")
                        CopyReplace(file, Path.Combine(destinationDir, "RunTestsFromMenu.cs"), "%%numberLesson%%", "-1",
                            "%%isAll%%", "true");
                    else if (Path.GetFileName(file) != "Lesson_Template.cs")
                        File.Copy(file, destFile, true);
                }
            }
            catch
            {
                var dd = n + ": PROBLEM: cannot copy file " + file + " to " + destFile;
                debugLog += dd + "\n";
            }
        }
    }

    public void CreateProjectTemplate(int n, int nPrev)
    {
        debugLog = "";

        string path = ProjectPath + " " + n;
        if (n == -1)
            path = ProjectPath + " All";
        if (!Directory.Exists(ProjectRoot))
            Directory.CreateDirectory(ProjectRoot);
        Directory.CreateDirectory(path);
        if (n == 0)
        {
            string subpath = Path.Combine(path, "Assets");
            Directory.CreateDirectory(subpath);
            string[] subsubpaths = new string[] { "Prefabs", "Resources", "Scenes", "Scripts", "Audio", "Sprites" };
            for (int i = 0; i < subsubpaths.Length; i++)
                Directory.CreateDirectory(Path.Combine(subpath, subsubpaths[i]));
        }
        else  
        {
            List<string> subpaths = new List<string> { "Assets", "ProjectSettings", "UserSettings" };
            if (!Directory.Exists(Path.Combine(path, "Library"))) // в случае ќЅЌќ¬Ћ≈Ќ»я итогового проекта —”ў≈—“¬”ёў≈… каталог Library не копируетс€!
                subpaths.Add("Library");
            for (int i = 0; i < subpaths.Count; i++)
                CopyDirectory(n, Path.Combine(ProjectPath + " " + nPrev, subpaths[i]), Path.Combine(path, subpaths[i]));
            CopyDirectory(n, PackagesPath, Path.Combine(path, "Packages"));
            if (n == -1)
            { 
                CopyLessons(nPrev);
                MakeFinalZipProject();
            }
        }

        if (debugLog != "")
        {
            File.WriteAllText(ProjectRoot + $"\\DebugLog{n}.txt", debugLog);
            print("There were some problems. Info saved in the file " + ProjectRoot + $"\\DebugLog{n}.txt");

        }

    }

    public void CreateFinalProject(int lessonsPreparedPlus1)
    {
        //print(packagesPath + (lessonsPreparedPlus1 - 1));
        //debugLog = "";
        //CopyLessons(lessonsPreparedPlus1 - 1);
        //print(debugLog);
        CreateProjectTemplate(-1, lessonsPreparedPlus1 - 1);
    }








}


