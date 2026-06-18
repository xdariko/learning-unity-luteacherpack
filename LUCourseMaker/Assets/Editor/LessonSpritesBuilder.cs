using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro.EditorUtilities;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEditorInternal;
using UnityEngine;

public static class LessonSpritesBuilder
{
    private const int MergePadding = 25;
    private static readonly Vector2 SliceCustomPivot = new Vector2(0f, 0.1f);
    private static readonly Regex NameRegex = new Regex(@"^(?<lesson>\d{2})-(?<index>\d{2})$", RegexOptions.Compiled);

    /// <summary>
    /// Собирает итоговый бандл уроков из PNG-картинок курса.
    /// Проверяет папки, настраивает импорт текстур,
    /// группирует картинки по урокам, склеивает их в большие текстуры (LesXX.png),
    /// нарезает на спрайты, создаёт TMP Sprite Asset'ы и собирает AssetBundle.
    /// </summary>
    public static void BuildLessonsBundle(CourseScript courseScript)
    {
        string courseFolderAsset = AbsToAssetPath(courseScript.CoursePath);
        string imagesFolderAsset = AbsToAssetPath(courseScript.CourseImages);

        if (!AssetDatabase.IsValidFolder(courseFolderAsset))
        {
            EditorUtility.DisplayDialog("Error", $"Invalid course folder:\n{courseFolderAsset}", "OK");
            return;
        }

        if (!AssetDatabase.IsValidFolder(imagesFolderAsset))
        {
            EditorUtility.DisplayDialog("Error", $"Invalid images folder:\n{imagesFolderAsset}", "OK");
            return;
        }

        string spritesFolderAsset = $"{courseFolderAsset}/Sprites";
        EnsureFolderExists(spritesFolderAsset);

        var sourceImagePaths = FindPngTexturesInFolder(imagesFolderAsset);
        if (sourceImagePaths.Count == 0)
        {
            EditorUtility.DisplayDialog("Error", "No PNG images found.", "OK");
            return;
        }

        AssetDatabase.StartAssetEditing();
        try
        {
            SetReadWriteForTextures(sourceImagePaths);
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }

        var grouped = GroupByLesson(sourceImagePaths);
        MergeLessons(grouped, spritesFolderAsset);
        
        AssetDatabase.Refresh();

        SliceAllLessonSpritesInFolder(spritesFolderAsset);
        
        AssetDatabase.Refresh();

        CreateTmpSpriteAssetsForLessons(grouped.Keys, spritesFolderAsset);

        string bundle = BuildFinalLessonBundle(courseFolderAsset, grouped.Keys);

    //    EditorUtility.DisplayDialog("Done", $"Bundle:\n{bundle}", "OK");  // В этом сообщении нет необходимости.
    }

    // <summary>
    /// Приводит настройки импорта текстур к требованиям для дальнейшей обработки:
    /// - включает Read/Write (isReadable),
    /// - гарантирует maxTextureSize минимум 2048,
    /// - выставляет тип Sprite и режим Single.
    /// Переприменяет импорт (SaveAndReimport) только если были изменения.
    /// </summary>
    private static void SetReadWriteForTextures(List<string> texturePaths)
    {
        foreach (var path in texturePaths)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            bool changed = false;

            if (!importer.isReadable)
            {
                importer.isReadable = true;
                changed = true;
            }

            if (importer.maxTextureSize < 2048)
            {
                importer.maxTextureSize = 2048;
                changed = true;
            }

            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }

            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }

            if (changed)
                importer.SaveAndReimport();
        }
    }

    /// <summary>
    /// Группирует список путей к PNG по номеру урока на основе имени файла формата "LL-II" (например, "01-03.png"),
    /// где LL — номер урока, II — индекс внутри урока.
    /// Внутри каждого урока сортирует картинки по индексу и возвращает словарь, 
    /// где ключ является номером урока, а значение упорядоченным списком путей к картинкам этого урока.
    /// </summary>
    private static Dictionary<int, List<string>> GroupByLesson(List<string> paths)
    {
        var dict = new Dictionary<int, List<(int, string)>>();

        foreach (var p in paths)
        {
            var name = Path.GetFileNameWithoutExtension(p);
            var m = NameRegex.Match(name);
            if (!m.Success) continue;

            int lesson = int.Parse(m.Groups["lesson"].Value);
            int index = int.Parse(m.Groups["index"].Value);

            if (!dict.ContainsKey(lesson))
                dict[lesson] =
                    new List<(int, string)>();

            dict[lesson].Add((index, p));
        }

        return dict.ToDictionary(x => x.Key, x => x.Value.OrderBy(v => v.Item1).Select(v => v.Item2).ToList());
    }

    /// <summary>
    /// Для каждого урока берёт список исходных текстур и склеивает их в одну большую текстуру,
    /// сохраняя результат как PNG в папку Sprites.
    /// Между картинками добавляется отступ MergePadding.
    /// </summary>
    private static void MergeLessons(Dictionary<int, List<string>> grouped, string spritesFolderAsset)
    {
        foreach (var kv in grouped.OrderBy(x => x.Key))
        {
            var textures = kv.Value.Select(AssetDatabase.LoadAssetAtPath<Texture2D>).Where(x => x != null).ToList();
            if (textures.Count == 0) continue;

            string path = $"{spritesFolderAsset}/Les{kv.Key}.png";
            MergingTextures.MergeTexturesToAsset(textures, path, MergePadding, overwrite: true);
        }
    }

    /// <summary>
    /// Находит в указанной папке все Texture2D, чьё имя файла начинается с "Les",
    /// и автоматически нарезает их на несколько спрайтов (Multiple) с кастомным pivot.
    /// </summary>
    private static void SliceAllLessonSpritesInFolder(string folder)
    {
        var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { folder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(x => Path.GetFileName(x).StartsWith("Les"))
            .ToList();

        foreach (var p in paths)
            SliceTextureAutomatic(p, SliceCustomPivot);
    }

    /// <summary>
    /// Автоматически нарезает текстуру на спрайты:
    /// - выставляет импортёр как Sprite/Multiple, Readable,
    /// - подбирает maxTextureSize (минимально возможный из разрешённых, но не меньше исходного),
    /// - генерирует прямоугольники спрайтов через InternalSpriteUtility,
    /// - сортирует их в стабильном порядке и записывает в SpriteEditorDataProvider,
    /// - применяет изменения и переимпортирует текстуру.
    /// Возвращает true, если импортёр найден и операция выполнена.
    /// </summary>
    private static bool SliceTextureAutomatic(string path, Vector2 pivot)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return false;

        int srcW, srcH;
        importer.GetSourceTextureWidthAndHeight(out srcW, out srcH);

        int desired = Mathf.Min(GetClosestImporterMaxSizeAtLeast(Mathf.Max(srcW, srcH)), SystemInfo.maxTextureSize);

        importer.maxTextureSize = desired;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.isReadable = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        var rects = InternalSpriteUtility.GenerateAutomaticSpriteRectangles(texture, 4, 0);
        var rectList = SortRects(rects.ToList(), texture.width);

        var factory = new SpriteDataProviderFactories();
        factory.Init();

        var dp = factory.GetSpriteEditorDataProviderFromObject(importer);
        dp.InitSpriteEditorDataProvider();

        var newRects = rectList.Select((r, i) => new SpriteRect
        {
            rect = r,
            name = $"{texture.name}_{i}",
            pivot = pivot,
            alignment = SpriteAlignment.Custom,
            spriteID = GUID.Generate()
        }).ToArray();

        dp.SetSpriteRects(newRects);
        dp.Apply();

        importer.SaveAndReimport();

        return true;
    }

    /// <summary>
    /// Для каждого урока создаёт TMP Sprite Asset на основе склеенной текстуры LesN.png.
    /// Если asset уже существует, удаляет его и создаёт заново.
    /// </summary>
    private static void CreateTmpSpriteAssetsForLessons(IEnumerable<int> lessonNumbers, string spritesFolderAsset)
    {
        foreach (int lessonNumber in lessonNumbers)
        {
            string texturePath = $"{spritesFolderAsset}/Les{lessonNumber}.png";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (texture == null) continue;

            string outputPath = $"{spritesFolderAsset}/lesson{lessonNumber}.asset";
            AssetDatabase.DeleteAsset(outputPath);
            CreateTmpSpriteAsset(texture, outputPath);
        }

        AssetDatabase.SaveAssets();
    }

    /// <summary>
    /// Создаёт TMP Sprite Asset из заданной текстуры через стандартное меню TMP (TMP_SpriteAssetMenu).
    /// Временно подменяет Selection.activeObject, чтобы TMP-утилита создала asset именно из нужной текстуры.
    /// Затем перемещает созданный asset в outputPath и переименовывает объект по имени файла.
    /// </summary>
    private static UnityEngine.Object CreateTmpSpriteAsset(Texture2D texture, string outputPath)
    {
        var prev = Selection.activeObject;

        try
        {
            Selection.activeObject = texture;
            TMP_SpriteAssetMenu.CreateSpriteAsset();
            AssetDatabase.SaveAssets();

            string createdPath = Path.ChangeExtension(AssetDatabase.GetAssetPath(texture), ".asset");
            AssetDatabase.MoveAsset(createdPath, outputPath);

            var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(outputPath);
            if (obj != null)
            {
                obj.name = Path.GetFileNameWithoutExtension(outputPath);
                EditorUtility.SetDirty(obj);
            }

            return obj;
        }
        finally
        {
            Selection.activeObject = prev;
        }
    }

    /// <summary>
    /// Собирает финальный AssetBundle "lessons" из созданных TMP Sprite Asset'ов lessonN.asset.
    /// Бандл билдится во временную папку, после чего результирующий файл "lessons"
    /// копируется в папку "Final Pack" внутри курса под именем lessons.txt.
    /// Возвращает asset-путь к итоговому файлу (например, Assets/.../Final Pack/lessons.txt) или null, если нечего собирать.
    /// </summary>
    private static string BuildFinalLessonBundle(string courseFolderAsset, IEnumerable<int> lessonNumbers)
    {
        string sprites = $"{courseFolderAsset}/Sprites";
        string final = $"{courseFolderAsset}/Final Pack";

        EnsureFolderExists(final);

        var assets = lessonNumbers.Select(n => $"{sprites}/lesson{n}.asset").Where(p => AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(p)).ToArray();
        if (assets.Length == 0) return null;

        string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(temp);

        var build = new AssetBundleBuild
        {
            assetBundleName = "lessons",
            assetNames = assets
        };

        BuildPipeline.BuildAssetBundles(temp, new[] { build }, BuildAssetBundleOptions.None, EditorUserBuildSettings.activeBuildTarget);

        string src = Path.Combine(temp, "lessons");
        string dst = $"{final}/lessons.txt";

        File.Copy(src, AssetPathToAbs(dst), true);
        AssetDatabase.Refresh();
        return dst;
    }


    /// <summary>
    /// Гарантирует существование папки по указанному asset-пути.
    /// Если папки нет — рекурсивно создаёт родителя, затем создаёт текущую папку через AssetDatabase.CreateFolder.
    /// </summary>
    private static void EnsureFolderExists(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;

        var parent = Path.GetDirectoryName(path);
        var name = Path.GetFileName(path);
        EnsureFolderExists(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    /// <summary>
    /// Ищет в указанной папке Unity-ассеты Texture2D и возвращает пути только к тем, что имеют расширение .png.
    /// </summary>
    private static List<string> FindPngTexturesInFolder(string folder)
    {
        return AssetDatabase.FindAssets("t:Texture2D", new[] { folder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.EndsWith(".png"))
            .ToList();
    }

    /// <summary>
    /// Подбирает ближайшее допустимое значение maxTextureSize из списка Unity,
    /// которое не меньше, чем need.
    /// </summary>
    private static int GetClosestImporterMaxSizeAtLeast(int need)
    {
        int[] allowed = { 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192, 16384 };
        return allowed.First(x => x >= need);
    }

    private static List<Rect> SortRects(List<Rect> rects, float textureWidth)
    {
        rects.Sort((a, b) =>
        {
            int y = b.y.CompareTo(a.y);
            return y != 0 ? y : a.x.CompareTo(b.x);
        });

        return rects;
    }

    private static string AbsToAssetPath(string abs)
    {
        abs = abs.Replace("\\", "/");
        var data = Application.dataPath.Replace("\\", "/");
        return "Assets" + abs.Substring(data.Length);
    }

    private static string AssetPathToAbs(string assetPath)
    {
        assetPath = assetPath.Replace("\\", "/");
        if (!assetPath.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase) && !string.Equals(assetPath, "Assets", StringComparison.OrdinalIgnoreCase))
            throw new Exception($"Asset path must start with Assets/: {assetPath}");

        string projectRoot = Path.GetDirectoryName(Application.dataPath);
        string rel = assetPath.Replace("Assets", "Assets").Replace("/", Path.DirectorySeparatorChar.ToString());
        return Path.Combine(projectRoot, rel);
    }  
}