using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class MergingTextures
{
    private const int DefaultOffset = 25;

    [MenuItem("Assets/Merge Textures")]
    private static void MergeTexturesMenu()
    {
        var images = Selection.objects
            .OfType<Texture2D>()
            .ToArray();

        if (images.Length == 0)
        {
            EditorUtility.DisplayDialog("Merge Textures", "Select Texture2D assets first.", "OK");
            return;
        }

        MergeTexturesToAsset(images, "Assets/Merge Sprite.png", DefaultOffset, overwrite: true);

        AssetDatabase.Refresh();
    }

    /// <summary>
    /// —клеивает переданные текстуры в один PNG-ассет.
    /// ¬озвращает путь ассета (Assets/...).
    /// </summary>
    public static string MergeTexturesToAsset(
        IList<Texture2D> images,
        string outputAssetPath,
        int offset = DefaultOffset,
        bool overwrite = true)
    {
        // добавлены различные проверки
        if (images == null || images.Count == 0)
            throw new ArgumentException("images is null or empty");

        if (string.IsNullOrWhiteSpace(outputAssetPath))
            throw new ArgumentException("outputAssetPath is empty");

        outputAssetPath = outputAssetPath.Replace("\\", "/");
        if (!outputAssetPath.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("outputAssetPath must be inside Assets/");

        if (overwrite && File.Exists(outputAssetPath))
            AssetDatabase.DeleteAsset(outputAssetPath);


        int maxHeight = 0;
        int widthTexture = 0;

        foreach (var image in images)
        {
            if (image == null) continue;
            maxHeight = maxHeight < image.height ? image.height : maxHeight;
            widthTexture += image.width + offset;
        }

        Texture2D newTexture = new Texture2D(
            2 * offset + widthTexture,
            2 * offset + maxHeight,
            TextureFormat.RGBA32,
            false
        );

        newTexture.name = Path.GetFileNameWithoutExtension(outputAssetPath);

        // изменена прозрачна€ заливка (через SetPixels32 быстрее, чем SetPixel в двойном цикле)
        var clear = new Color32(0, 0, 0, 0);
        var fill = new Color32[newTexture.width * newTexture.height];
        for (int i = 0; i < fill.Length; i++) fill[i] = clear;
        newTexture.SetPixels32(fill);

        widthTexture = 0;

        foreach (var image in images)
        {
            if (image == null) continue;

            for (int x = 0; x < image.width; x++)
            {
                for (int y = 0; y < image.height; y++)
                {
                    newTexture.SetPixel(offset + widthTexture + x, offset + y, image.GetPixel(x, y));
                }
            }
            widthTexture += image.width + offset;
        }

        newTexture.Apply(false, false);

        byte[] bytes = newTexture.EncodeToPNG();
        // освобождение временной Texture2D
        UnityEngine.Object.DestroyImmediate(newTexture);
        
        // проверка существовани€ родительских папок (создание при отстутствии)
        EnsureParentFolderExists(outputAssetPath);
        // запись через WriteAllBytes, вместо FileStream/BinaryWriter
        File.WriteAllBytes(outputAssetPath, bytes);

        // вместо общего Refresh() точечный импорт ассета
        AssetDatabase.ImportAsset(outputAssetPath, ImportAssetOptions.ForceUpdate);

        return outputAssetPath;
    }

    /// <summary>
    /// ѕровер€ет существование папки assetPath (при отсутствии создаЄт все родительские папки дл€ assetPath).
    /// </summary>
    private static void EnsureParentFolderExists(string assetPath)
    {
        var dir = Path.GetDirectoryName(assetPath)?.Replace("\\", "/");
        if (string.IsNullOrEmpty(dir)) return;

        if (AssetDatabase.IsValidFolder(dir)) return;

        var parts = dir.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || parts[0] != "Assets")
            throw new Exception($"Folder path must start with 'Assets': {dir}");

        string current = "Assets";
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}