//using System.IO;
using System.ComponentModel.Composition.Primitives;
using System.Diagnostics.Eventing.Reader;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.SearchService;
using UnityEngine;
using static Codice.Client.Common.Connection.AskCredentialsToUser;
using static PlasticPipe.PlasticProtocol.Messages.Serialization.ItemHandlerMessagesSerialization;
using static Unity.VisualScripting.Member;

[CustomEditor(typeof(CourseScript))]
public class CourseEditor : Editor
{
    const int buttonWidth = 600;
    const int buttonHeight = 30;


    static void ChangeTextureToSprite(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.SaveAndReimport();
        }
    }


    public void CreateFinalPack(CourseScript courseScript)
    {
        AssetBundleBuild[] buildMap = new AssetBundleBuild[1];
        buildMap[0].assetBundleName = courseScript.courseName;
        var buildNames = new string[] { courseScript.CourseIcon, courseScript.CourseBundleFile, courseScript.CourseProjectFile, courseScript.CourseJsonFile };
        for (int i = 0; i < buildNames.Length; i++)
        {
            buildNames[i] = Path.Combine("Assets", "Courses", courseScript.courseName, Path.GetFileName(courseScript.CourseFinalPack), Path.GetFileName(buildNames[i]));
        }
        ChangeTextureToSprite(buildNames[0]); // ВАЖНО!!

        buildMap[0].assetNames = buildNames;
        BuildPipeline.BuildAssetBundles(courseScript.CourseFinalPack,
            buildMap, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows64);
        AssetDatabase.Refresh();
        File.Copy(Path.Combine(courseScript.CourseFinalPack, courseScript.courseName),
             Path.Combine(courseScript.LUCoursePath, courseScript.courseName), true);
    }



    string ProjectButtonTitle(string courseName, int n, bool create, string projectPath)
    {
        if (n == 0)
            return Directory.Exists(Path.Combine(projectPath, "Assets")) ? $"Browse project template ({courseName} {n})" :
                $"Create course project template ({courseName} {n})";
        else if (n > 0)
            return create ? $"Create project template for lesson {n} ({courseName} {n})" :
                $"Run the project for lesson {n} ({courseName} {n})";
        else
            return create ? (Directory.Exists(projectPath + " All") ? $"Update project with all tests for {-n - 1} lesson{(-n - 1 == 1 ? "" : "s")} ({courseName + " All"})"
                : $"Create project with all tests for {-n - 1} lesson{(-n - 1 == 1 ? "" : "s")} ({courseName + " All"})") :
                $"There are no lessons in the course";
    }

    public override void OnInspectorGUI()
    {
        // Сначала рисуем стандартные поля

        DrawDefaultInspector();
        //
        CourseScript courseScript = (CourseScript)target;
        //DrawPropertiesExcluding(serializedObject, "learningUnityPath");
        // Отступ


        //        EditorGUILayout.LabelField("Learning Unity Path:", EditorStyles.boldLabel);





        //GUILayout.Space(10);

        if (!Directory.Exists(courseScript.LUCoursePath))
            EditorGUILayout.LabelField("<color=red>Wrong Learning Unity path</color>", new GUIStyle(EditorStyles.label) { richText = true });

        bool correctGraphicEditor = false;

        if (courseScript.graphicEditor == "")
            EditorGUILayout.LabelField("<color=red>Graphic editor is not defined</color>", new GUIStyle(EditorStyles.label) { richText = true });
        else if (!File.Exists(courseScript.graphicEditor))
            EditorGUILayout.LabelField("<color=red>Graphic editor not found</color>", new GUIStyle(EditorStyles.label) { richText = true });
        else if (Path.GetExtension(courseScript.graphicEditor).ToUpper() != ".EXE")
            EditorGUILayout.LabelField("<color=red>Graphic editor if not executable file</color>", new GUIStyle(EditorStyles.label) { richText = true });
        else
            correctGraphicEditor = true;

        if (GUILayout.Button("Find Learning Unity path", GUILayout.Width(200)))
        {
            string path = EditorUtility.OpenFolderPanel("Select Learning Unity folder", "", "");
            if (System.IO.Directory.Exists(path))
            {
                courseScript.learningUnityPath = path;
                EditorUtility.SetDirty(courseScript);
                //                Repaint();
            }
        }

        if (GUILayout.Button("Find graphic editor", GUILayout.Width(200)))
        {
            string path = EditorUtility.OpenFilePanel("Select graphic editor file", "", "");
            if (System.IO.File.Exists(path))
            {
                courseScript.graphicEditor = path;
                EditorUtility.SetDirty(courseScript);
                //                Repaint();
            }
        }

        GUILayout.Space(10);
        var teacherPackRoot = Path.GetDirectoryName(Path.GetDirectoryName(Application.dataPath));


        if (!Directory.Exists(courseScript.TemplatesPath))
        {
            EditorGUILayout.LabelField($"<color=red>The folder \"{courseScript.TemplatesPath}\" not found</color>", new GUIStyle(EditorStyles.label) { richText = true });
            return;
        }
        if (!Directory.Exists(courseScript.UtilsPath))
        {
            EditorGUILayout.LabelField($"<color=red>The folder \"{courseScript.UtilsPath}\" not found</color>", new GUIStyle(EditorStyles.label) { richText = true });
            return;
        }
        string[] templates = new string[] {
          Path.Combine(courseScript.TemplatesPath, "CourseIcon_Template.png"),
          Path.Combine(courseScript.TemplatesPath, "CourseText_Template.txt"),
          Path.Combine(courseScript.TemplatesPath, "Adds", "RunTestsFromMenu.cs"),
          Path.Combine(courseScript.TemplatesPath, "Images", "01-01.png")};
        for (int i = 0; i < templates.Length; i++)
            if (!File.Exists(templates[i]))
            {
                EditorGUILayout.LabelField($"<color=red>The template file \"{templates[i]}\" not found</color>", new GUIStyle(EditorStyles.label) { richText = true });
                return;
            }

        string[] utils = new string[] {
          Path.Combine(courseScript.UtilsPath, "LUTextEditor", "LUTextEditor.exe"),
          Path.Combine(courseScript.UtilsPath, "LUTextEditor", "LUTextEditor.dll"),
          Path.Combine(courseScript.UtilsPath, "LUTextEditor", "Newtonsoft.Json.dll"),
          Path.Combine(courseScript.UtilsPath, "LUTextEditor", "LUTextEditor.deps.json"),
          Path.Combine(courseScript.UtilsPath, "LUTextEditor", "LUTextEditor.runtimeconfig.json"),
//          Path.Combine(utilsPath, "PreparingImages", "PreparingImages.html"),  // Не требуется!
            };
        for (int i = 0; i < utils.Length; i++)
            if (!File.Exists(utils[i]))
            {
                EditorGUILayout.LabelField($"<color=red>The file \"{utils[i]}\" not found</color>", new GUIStyle(EditorStyles.label) { richText = true });
                return;
            }

        string[] adds = new string[] {
          Path.Combine(courseScript.AddsPath, "RunTestsFromMenu.cs"),
            };
        for (int i = 0; i < adds.Length; i++)
            if (!File.Exists(adds[i]))
            {
                EditorGUILayout.LabelField($"<color=red>The file \"{utils[i]}\" not found</color>", new GUIStyle(EditorStyles.label) { richText = true });
                return;
            }

        string[] packagesDirs = new string[] {
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Runtime"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor", "EditMode"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor", "Tests"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Runtime", "PlayMode"),
        };

        string[] packagesFiles = new string[] {
            Path.Combine(courseScript.PackagesPath, "manifest.json"),
           // Path.Combine(packagesPath, "packages-lock.json"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "package.json"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor", "LUnity.asmdef"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor", "RunTestsFromMenu_Mini.cs"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor", "EditMode", "EditMode.asmdef"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor", "EditMode", "Lesson_Template.cs"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor", "EditMode", "TestAssistant.cs"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Editor", "Tests", "Tests.asmdef"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Runtime", "PlayMode", "Lesson_Template.cs"),
            Path.Combine(courseScript.PackagesPath, "com.learningunity.lunity", "Runtime", "PlayMode", "PlayMode.asmdef"),
        };

        for (int i = 0; i < packagesDirs.Length; i++)
            if (!Directory.Exists(packagesDirs[i]))
            {
                EditorGUILayout.LabelField($"<color=red>The directory \"{packagesDirs[i]}\" not found</color>", new GUIStyle(EditorStyles.label) { richText = true });
                return;
            }

        for (int i = 0; i < packagesFiles.Length; i++)
            if (!File.Exists(packagesFiles[i]))
            {
                EditorGUILayout.LabelField($"<color=red>The file \"{packagesFiles[i]}\" not found</color>", new GUIStyle(EditorStyles.label) { richText = true });
                return;
            }

        string title = "Create course";
        if (courseScript.courseName.Length == 0)
            title = "Empty course name";
        else
        {
            string check = courseScript.CheckCourseTemplate();
            if (check == "")
                //if (System.IO.Directory.Exists(Path.Combine(Application.dataPath, "Courses", courseScript.courseName)))
                title = "Course already exists";
            //else
            //{
            //    EditorGUILayout.LabelField($"<color=red>{check}</color>", new GUIStyle(EditorStyles.label) { richText = true });
            //}
        }

        GUI.enabled = title == "Create course";
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(title, GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
        {
            courseScript.CreateCourseTemplate();
            AssetDatabase.Refresh();
            Debug.Log($"Course \"{courseScript.courseName}\" is created in the \"Assets\\Courses\" folder (see the Project panel)");
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUI.enabled = true;


        GUILayout.Space(10);
        var color = File.Exists(courseScript.CourseIcon) ? "green" : "blue";
        EditorGUILayout.LabelField($"<color={color}><b>Preparing the course icon</b></color>", new GUIStyle(EditorStyles.label) { richText = true });

        GUI.enabled = title == "Course already exists" && correctGraphicEditor;

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Edit the course icon", GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
            courseScript.RunExternalProgram("Icon");
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();


        GUI.enabled = true;

        GUILayout.Space(10);

        color = File.Exists(courseScript.CourseText) && File.Exists(courseScript.CourseJsonFile) ? "green" : "blue";
        EditorGUILayout.LabelField($"<color={color}><b>Preparing the course text</b></color>", new GUIStyle(EditorStyles.label) { richText = true });


        string textEditor = utils[0];
        bool isRunning = courseScript.TextEditorIsRunning();

        string titleTextEditor = "Edit the course text";
        if (isRunning)
            titleTextEditor += " (the editor is already running)";

        GUI.enabled = title == "Course already exists" && !isRunning;

        string titleJsonEditor = "Export course text from JSON-file";
        //        if (noJsonFile)
        //            titleJsonEditor += " (JSON-file not found)";

        if (isRunning)
            titleJsonEditor += " (the editor is already running)";

        //        if (noJsonFile)
        //            EditorGUILayout.LabelField($"<color=red>No file \"{courseScript.CourseJsonFile}\"</color>", new GUIStyle(EditorStyles.label) { richText = true });



        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(titleTextEditor, GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
            courseScript.RunTextEditor(textEditor, false);
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();



        GUI.enabled = title == "Course already exists" && File.Exists(courseScript.CourseJsonFile) && !isRunning;

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(titleJsonEditor, GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
        {
            bool res = EditorUtility.DisplayDialog("Confirmation",
                                "WARNING: exporting course text from a JSON-file will result in the loss of comments in the original text file! Continue this operation?",
                                "Yes", "No");

            if (res)
                courseScript.RunTextEditor(textEditor, true);
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();



        GUI.enabled = true;


        GUILayout.Space(10);
        bool bundleExists = File.Exists(courseScript.CourseBundleFile);
        color = bundleExists ? "green" : "blue";
        var createOrUpdate = bundleExists ? "Update" : "Create";

        EditorGUILayout.LabelField($"<color={color}><b>Preparing the course images</b></color>", new GUIStyle(EditorStyles.label) { richText = true });



        //EditorGUILayout.LabelField("Preparing the course images", EditorStyles.boldLabel);


        /*      // Теперь в этой кнопке нет необходимости!
                GUI.enabled = true;


                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Show instructions for preparing course illustrations",
                    GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
                    courseScript.RunExternalProgram(utils[1]);
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                GUILayout.Space(5);
        */

        //        bool noBundleFile = !File.Exists(courseScript.CourseBundleFile);

        GUI.enabled = true;

        //        if (noBundleFile)
        //            EditorGUILayout.LabelField($"<color=red>No file \"{courseScript.CourseBundleFile}\"</color>", new GUIStyle(EditorStyles.label) { richText = true });


        GUI.enabled = title == "Course already exists" && Directory.GetFiles(courseScript.CourseImages, "01-01.png").Length > 0;
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button($"{createOrUpdate} bundle with images from the Images directory", GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
        {
            LessonSpritesBuilder.BuildLessonsBundle(courseScript);
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();


        GUI.enabled = title == "Course already exists" && bundleExists;

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Extract images from image bundle", GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
        {
            LessonImages.ExportSpriteSheetsFromBundle(courseScript.CourseBundleFile, courseScript.CourseImages);
            AssetDatabase.Refresh();
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();



        GUI.enabled = true;


        GUILayout.Space(10);
        color = Directory.Exists(courseScript.ProjectPath + " All") && File.Exists(courseScript.CourseProjectFile) ? "green" : "blue";
        EditorGUILayout.LabelField($"<color={color}><b>Preparing the course project template and tests for all lessons</b></color>", new GUIStyle(EditorStyles.label) { richText = true });

        GUI.enabled = title == "Course already exists";

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(ProjectButtonTitle(courseScript.courseName, 0, GUI.enabled, courseScript.ProjectPath + " 0"),
            GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
            if (!courseScript.CheckProjectTemplate(0))
                courseScript.CreateProjectTemplate(0, 0);
            else
                EditorUtility.RevealInFinder(Path.Combine(courseScript.ProjectPath + " 0", "Assets"));
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
        int lessonsPreparedPlus1 = 1;

        if (title == "Course already exists" && courseScript.CheckProjectTemplate(0))
            for (int n = 1; n < 100; n++)
            {
                GUI.enabled = true;
                bool create = title == "Course already exists" && !courseScript.CheckProjectTemplate(n);


                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button(ProjectButtonTitle(courseScript.courseName, n, create, courseScript.ProjectPath + " " + n),
                    GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
                {
                    if (create)
                    {
                        bool res = true;
                        if (Directory.Exists(courseScript.ProjectPath + " All"))
                        {
                            res = EditorUtility.DisplayDialog("Confirmation",
                                "WARNING: The existing project with all tests for all lessons will be deleted! Continue this operation?",
                                "Yes", "No");
                            if (res)
                            {
                                File.Delete(courseScript.CourseProjectFile);
                                Directory.Delete(courseScript.ProjectPath + " All", true);
                            }
                        }
                        if (res)
                            courseScript.CreateProjectTemplate(n, n - 1);
                    }
                    else
                    {
                        ProjectLauncher.LaunchUnityProject(courseScript.ProjectPath + " " + n);
                    }
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                if (create)
                    break;
                lessonsPreparedPlus1++;
            }
        GUILayout.Space(5);

        GUI.enabled = title == "Course already exists" && lessonsPreparedPlus1 > 1;


        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(ProjectButtonTitle(courseScript.courseName, -lessonsPreparedPlus1, GUI.enabled, courseScript.ProjectPath),
            GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
            courseScript.CreateFinalProject(lessonsPreparedPlus1);
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        if (GUI.enabled)
        {
            GUI.enabled = title == "Course already exists" && lessonsPreparedPlus1 > 1 && courseScript.CheckProjectTemplate(-1);

            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button($"Run the project with all tests for {lessonsPreparedPlus1 - 1} lesson{(lessonsPreparedPlus1 - 1 == 1 ? "" : "s")} ({courseScript.courseName + " All"})",
                GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
                ProjectLauncher.LaunchUnityProject(courseScript.ProjectPath + " All");
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }

        GUI.enabled = true;

        GUILayout.Space(10);
        bool finalPackExists = File.Exists(Path.Combine(courseScript.CourseFinalPack, courseScript.courseName)) &&
            File.Exists(Path.Combine(courseScript.LUCoursePath, courseScript.courseName));
        color = finalPackExists ? "green" : "blue";
        createOrUpdate = finalPackExists ? "Update" : "Create";
        EditorGUILayout.LabelField($"<color={color}><b>Preparing the course final pack</b></color>", new GUIStyle(EditorStyles.label) { richText = true });


        GUI.enabled = title == "Course already exists" && Directory.Exists(courseScript.LUCoursePath) &&
            File.Exists(courseScript.CourseIcon) && File.Exists(courseScript.CourseJsonFile) &&
            File.Exists(courseScript.CourseBundleFile) && File.Exists(courseScript.CourseProjectFile);

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button($"{createOrUpdate} course final pack", GUILayout.Width(buttonWidth), GUILayout.Height(buttonHeight)))
        {
            //Debug.Log("Start2");
            CreateFinalPack(courseScript);
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }
}