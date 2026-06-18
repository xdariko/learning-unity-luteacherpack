using System.Collections;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
/// <summary>
/// using TMPro;
/// </summary>


public class LoadCourse : MonoBehaviour
{
    public string FullPath;
 /// <summary>
 ///   public TextMeshProUGUI lesson;
 /// </summary>
    Image icon;
    // Start is called before the first frame update

    //private void SaveSpriteAsset(string filePath)
    //{
    //    filePath = filePath.Substring(0, filePath.Length - 6);
    //    string dataPath = Application.dataPath;

    //    if (filePath.IndexOf(dataPath, StringComparison.InvariantCultureIgnoreCase) == -1)
    //    {
    //        Debug.LogError("You're saving the font asset in a directory outside of this project folder. This is not supported. Please select a directory under \"" + dataPath + "\"");
    //        return;
    //    }
    //    string path = filePath.Substring(dataPath.Length - 6);
    //    string directoryName = Path.GetDirectoryName(path);
    //    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
    //    string str = directoryName + "/" + fileNameWithoutExtension;

    //    m_SpriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
    //    AssetDatabase.CreateAsset(m_SpriteAsset, str + ".asset");
    //    m_SpriteAsset.hashCode = TMP_TextUtilities.GetSimpleHashCode(m_SpriteAsset.name);
    //    m_SpriteAsset.spriteSheet = m_SpriteAtlas;
    //    m_SpriteAsset.spriteInfoList = m_SpriteInfoList;
    //    AddDefaultMaterial(m_SpriteAsset);
    //}

    void Start()
    {
        if (!File.Exists(FullPath))
            return;
        Debug.Log("Found");
        icon = GameObject.Find("Icon").GetComponent<Image>();
        var loadedAssetBundle = AssetBundle.LoadFromFile(FullPath);
        TextAsset jsonFile = loadedAssetBundle.LoadAsset<TextAsset>(Path.GetFileName(FullPath));
        //TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(FullPath);
        //if (!ti.isReadable)
        //{
        //    ti.isReadable = true;
        //    ti.SaveAndReimport();
        //} 
        icon.sprite = loadedAssetBundle.LoadAsset<Sprite>("Icon");

        if (icon.sprite.texture != null)
        {
        //    Debug.Log("NOT Null!");
        //    icon.sprite.texture.isReadable = true;
        //    byte[] b = ImageConversion.EncodeToPNG(icon.sprite.texture);
        //    File.WriteAllBytes("C://Mario//Icon.png", b); // не работает! Texture 'Icon' is not readable.
        }


        var assetBundleLesson = loadedAssetBundle.LoadAsset<TextAsset>("lessons");
        File.WriteAllBytes(FullPath+".les", assetBundleLesson.bytes);

        //loadedAssetBundle.Unload(false);
/*
        var lessonsSprites = AssetBundle.LoadFromFile(FullPath + ".les");
        int[] fnum = new int[] { 0, 8, 15, 7, 13, 8, 6, 4, 2, 8, 3 };
        var lnum = 1;
        var spriteAsset = lessonsSprites.LoadAsset<TMP_SpriteAsset>("lesson" + lnum);
        //AssetDatabase.CreateAsset(spriteAsset, "Ass\\lesson1a.asset");
        lesson.spriteAsset = spriteAsset;
        lesson.text = "<style=\"sprite\">\n";
        for (int i = 0; i < fnum[lnum]; i++)
            lesson.text += $"<sprite index={i} >\n";
        lesson.text += "</style>\n";
*/

        /*
                „тобы начать проходить проверочное задани€, вам необходимо открыть Unity Hub, где вам нужно нажать на кнопку Open и выбрать папку с проектом. ќна находитс€ в папке, которую вы выбирали при регистрации в нашем приложении.
                < style = "sprite" >
                < sprite index = 0 >
                < sprite index = 1 >
                < sprite index = 2 >
                </ style >
        */

        /*
                < style = "sprite" >
                < sprite index = 0 >
                < sprite index = 1 >
                < sprite index = 2 >
                < sprite index = 3 >
                < sprite index = 4 >
                < sprite index = 5 >
                < sprite index = 6 >
                < sprite index = 7 >
                </ style >
        */



    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
