using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;
using UnityEngine.Networking.Types;
using static Unity.VisualScripting.Member;

public class LessonImages : MonoBehaviour
{ 

    static string LessonName(string name)
    {
        var n = Regex.Match(name.ToUpper(), "^LESSON([0-9]+)$").Groups[1].Value;
        return n.Length == 0 ? name : n.PadLeft(2, '0');  
        // Имя файла состоит только из цифр и тире между ними, например, 01-01.
        // Нумерация уроков от 1, файлов в пределах урока - тоже от 1.
    }

    public static void ExportSpriteSheetsFromBundle(string sourceBundlePath, string targetDirectory)
    {
        if (!Directory.Exists(targetDirectory))
            Directory.CreateDirectory(targetDirectory);

        AssetBundle bundle = AssetBundle.LoadFromFile(sourceBundlePath);
        if (bundle == null)
        {
            print("Could not load bundle from: " + sourceBundlePath);
            return;
        }

        try
        {
            TMP_SpriteAsset[] tmpSpriteAssets = bundle.LoadAllAssets<TMP_SpriteAsset>();

            if (tmpSpriteAssets.Length == 0)
            {
                print("No TMP_SpriteAsset found in the bundle");
                return;
            }

            foreach (TMP_SpriteAsset asset in tmpSpriteAssets)
            {
                if (asset != null && asset.spriteSheet != null)
                {
                    string lesName = LessonName(asset.name);
                    string pngFileName = $"L{lesName}.png";
                    string fullPngPath = Path.Combine(targetDirectory, pngFileName);
                    SaveTextureAsPNG(asset.spriteSheet, fullPngPath);
                    byte[] pngData = File.ReadAllBytes(fullPngPath);
                    Texture2D sourceTexture = new Texture2D(2, 2);
                    sourceTexture.LoadImage(pngData);
                    for (int i = 0; i < asset.spriteCharacterTable?.Count; i++)
                    {
                        TMP_SpriteCharacter chr = asset.spriteCharacterTable[i];
                        if (chr != null && chr.glyph != null)
                        {
                            string outputPath = Path.Combine(targetDirectory, $"{lesName}-{i+1:d2}.png");

                            ExtractFragment(sourceTexture, chr.glyph.glyphRect.x, chr.glyph.glyphRect.y,
                                chr.glyph.glyphRect.width, chr.glyph.glyphRect.height, outputPath);
                        }
                    }
                    DestroyImmediate(sourceTexture);
                }
            }
        }
        finally
        {
            bundle.Unload(false);
        }
    }

    private static void SaveTextureAsPNG(Texture texture, string filePath)
    {
        if (texture == null) return;

        try
        {
            // Преобразуем Texture в Texture2D для сохранения
            Texture2D texture2D = texture as Texture2D;
            if (texture2D == null)
                return;

            // Создаем временную RenderTexture для чтения пикселей
            RenderTexture rt = RenderTexture.GetTemporary(
                texture2D.width,
                texture2D.height,
                0,
                RenderTextureFormat.ARGB32
            );

            Graphics.Blit(texture2D, rt);

            // Читаем пиксели из RenderTexture
            Texture2D tempTexture = new Texture2D(texture2D.width, texture2D.height, TextureFormat.ARGB32, false);
            RenderTexture.active = rt;
            tempTexture.ReadPixels(new Rect(0, 0, texture2D.width, texture2D.height), 0, 0);
            tempTexture.Apply();

            // Сохраняем как PNG
            byte[] pngData = tempTexture.EncodeToPNG();
            File.WriteAllBytes(filePath, pngData);

            // Очищаем
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);
            DestroyImmediate(tempTexture);

        }
        catch (System.Exception e)
        {
            print($"Failed to save texture {filePath}: {e.Message}");
        }
    }
    /*
    private static void SaveSpriteInfo(TMP_SpriteAsset asset, string targetDirectory)
    {
        string infoFileName = $"{asset.name}_SpriteInfo.txt";
        string infoFilePath = Path.Combine(targetDirectory, infoFileName);

        using (StreamWriter writer = new StreamWriter(infoFilePath))
        {
            writer.WriteLine($"Sprite Asset: {asset.name}");
            writer.WriteLine($"Sprite Sheet Size: {asset.spriteSheet.width}x{asset.spriteSheet.height}");
            writer.WriteLine($"Total Sprites: {asset.spriteCharacterTable?.Count ?? 0}");
            writer.WriteLine();

            if (asset.spriteCharacterTable != null)
            {
                writer.WriteLine("Sprite Index Information:");
                writer.WriteLine("Index | Name | Position | Size");
                writer.WriteLine("------|------|----------|------");

                for (int i = 0; i < asset.spriteCharacterTable.Count; i++)
                {
                    TMP_SpriteCharacter character = asset.spriteCharacterTable[i];
                    if (character != null && character.glyph != null)
                    {
                        float x = character.glyph.glyphRect.x;
                        float y = character.glyph.glyphRect.y;
                        float width = character.glyph.glyphRect.width;
                        float height = character.glyph.glyphRect.height;

                        // Создаем Rect вручную
                        Rect rect = new Rect(x, y, width, height);
                        writer.WriteLine($"{i,5} | {character.name,-15} | {rect.x,3},{rect.y,3} | {rect.width,3}x{rect.height,3}");
                    }
                }
            }
        }

        print($"Saved sprite info: {infoFileName}");
    }

    public void ExtractSpriteFragment(
       string combinedPngPath,
       int index,
       int posX,
       int posY,
       int sizeX,
       int sizeY,
       string outputDirectory)
    {
        if (!File.Exists(combinedPngPath))
        {
            print("PNG file not found: " + combinedPngPath);
            return;
        }
        if (!Directory.Exists(outputDirectory))
            Directory.CreateDirectory(outputDirectory);

        byte[] pngData = File.ReadAllBytes(combinedPngPath);
        Texture2D sourceTexture = new Texture2D(2, 2);

        if (!sourceTexture.LoadImage(pngData))
        {
            print("Failed to load PNG file");
            return;
        }

        print($"Loaded texture: {sourceTexture.width}x{sourceTexture.height}");

        // Создаем имя файла с индексом
        string baseName = Path.GetFileNameWithoutExtension(combinedPngPath);
        string outputFileName = $"{baseName}_{index}.png";
        string outputPath = Path.Combine(outputDirectory, outputFileName);

        // Извлекаем фрагмент
        if (ExtractFragment(sourceTexture, posX, posY, sizeX, sizeY, outputPath))
        {
            print($"Successfully extracted: {outputFileName}");
        }
        else
        {
            print($"Failed to extract fragment {index}");
        }

        // Очищаем текстуру
        UnityEngine.Object.DestroyImmediate(sourceTexture);
    }
    */
    private static bool ExtractFragment(Texture2D sourceTexture, int x, int y, int width, int height, string outputPath)
    {
        try
        {
            // ПРЯМОЕ использование координат из файла
            // Проверяем границы
            if (x < 0 || y < 0 || x + width > sourceTexture.width || y + height > sourceTexture.height)
            {
                print($"Fragment out of bounds: {x},{y} {width}x{height}");
                return false;
            }

            Texture2D fragmentTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = sourceTexture.GetPixels(x, y, width, height); // Используем x,y как есть
            fragmentTexture.SetPixels(pixels);
            fragmentTexture.Apply();

            byte[] pngData = fragmentTexture.EncodeToPNG();
            File.WriteAllBytes(outputPath, pngData);

            UnityEngine.Object.DestroyImmediate(fragmentTexture);
            return true;
        }
        catch (System.Exception e)
        {
            print($"Error extracting fragment: {e.Message}");
            return false;
        }
    }




}
