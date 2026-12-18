using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Раскраска моделей МЧС в URP.
// Создаёт материалы URP/Lit по цветам из FBX и привязывает их к моделям через remap.
// Меню: Assets -> МЧС -> Раскрасить модели (URP)
//       Window -> МЧС -> Раскрасить модели (URP)
// Также запускается автоматически один раз при открытии проекта.
public static class FireFix
{
    [MenuItem("Assets/МЧС/Раскрасить модели (URP)", false, 100)]
    public static void FromAssetsMenu() { Run(); }

    [MenuItem("Window/МЧС/Раскрасить модели (URP)")]
    public static void FromWindowMenu() { Run(); }

    [InitializeOnLoadMethod]
    static void AutoRunOnce()
    {
        string key = "FireFix.AutoRan." + Application.dataPath.GetHashCode();
        EditorApplication.delayCall += () =>
        {
            if (EditorPrefs.GetBool(key, false)) return;
            EditorPrefs.SetBool(key, true);
            Run();
        };
    }

    static string RootDir()
    {
        foreach (var guid in AssetDatabase.FindAssets("FireFix t:MonoScript"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
            if (Path.GetFileNameWithoutExtension(p) != "FireFix") continue;
            string dir = Path.GetDirectoryName(p).Replace('\\', '/');
            if (Path.GetFileName(dir) == "Editor") dir = Path.GetDirectoryName(dir).Replace('\\', '/');
            return dir;
        }
        return "Assets/FireFix";
    }

    static void Run()
    {
        string root   = RootDir();
        string matDir = root + "/Materials";
        string texDir = root + "/Textures";
        EnsureFolder(matDir);

        Shader urp = Shader.Find("Universal Render Pipeline/Lit");
        if (urp == null)
        {
            Debug.LogError("[FireFix] Шейдер Universal Render Pipeline/Lit не найден — проект не на URP?");
            return;
        }

        SetupNormal(texDir + "/firetruck_normal.jpg");
        SetupNormal(texDir + "/firefighter_normal.jpg");

        int models = 0, made = 0, converted = 0;

        // 1) встроенные материалы FBX -> URP/Lit + remap
        foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var imp = AssetImporter.GetAtPath(path) as ModelImporter;
            if (imp == null) continue;

            bool dirty = false;
            foreach (var src in EmbeddedMaterials(path))
            {
                Material dst = MakeMaterial(path, src, matDir, texDir, urp);
                if (dst == null) continue;
                imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), src.name), dst);
                dirty = true; made++;
            }
            if (dirty) { imp.SaveAndReimport(); models++; }
        }

        // 2) уже существующие .mat с не-URP шейдером -> URP/Lit
        foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null || IsUrp(m.shader)) continue;

            Color c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor")
                    : m.HasProperty("_Color")     ? m.GetColor("_Color")
                    : Color.white;
            m.shader = urp;
            m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Metallic"))   m.SetFloat("_Metallic", 0.1f);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.35f);
            EditorUtility.SetDirty(m);
            converted++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[FireFix] Готово. Моделей обработано: " + models +
                  ", материалов создано: " + made +
                  ", .mat сконвертировано: " + converted);
    }

    static IEnumerable<Material> EmbeddedMaterials(string path)
    {
        var seen = new HashSet<Material>();
        foreach (var a in AssetDatabase.LoadAllAssetsAtPath(path))
            if (a is Material m && seen.Add(m)) yield return m;
        foreach (var a in AssetDatabase.LoadAllAssetRepresentationsAtPath(path))
            if (a is Material m && seen.Add(m)) yield return m;
    }

    static bool IsUrp(Shader s)
    {
        if (s == null) return false;
        return s.name.StartsWith("Universal Render Pipeline") || s.name.StartsWith("Shader Graphs");
    }

    static Material MakeMaterial(string modelPath, Material src, string matDir, string texDir, Shader urp)
    {
        string file = Path.GetFileNameWithoutExtension(modelPath);
        string assetPath = matDir + "/" + Sanitize(file + "_" + src.name) + ".mat";

        Material m = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (m == null)
        {
            m = new Material(urp);
            AssetDatabase.CreateAsset(m, assetPath);
        }
        else m.shader = urp;

        string nm = src.name.ToLowerInvariant();

        if (src.name == "Material_0")
        {
            bool truck = file.StartsWith("lLINOJMH");
            m.SetColor("_BaseColor", Color.white);
            m.SetTexture("_BaseMap", LoadTex(texDir + (truck ? "/firetruck_base.jpg" : "/firefighter_base.jpg")));
            Texture2D n = LoadTex(texDir + (truck ? "/firetruck_normal.jpg" : "/firefighter_normal.jpg"));
            if (n != null) { m.SetTexture("_BumpMap", n); m.EnableKeyword("_NORMALMAP"); }
            m.SetFloat("_Metallic", 0.15f);
            m.SetFloat("_Smoothness", 0.35f);
        }
        else if (nm.Contains("полотно") || nm.Contains("полотн"))
        {
            m.SetColor("_BaseColor", Color.white);
            m.SetTexture("_BaseMap", LoadTex(texDir + "/mchs_flag.png"));
            m.SetFloat("_Metallic", 0f);
            m.SetFloat("_Smoothness", 0.15f);
        }
        else
        {
            Color c = src.HasProperty("_BaseColor") ? src.GetColor("_BaseColor")
                    : src.HasProperty("_Color")     ? src.GetColor("_Color")
                    : Color.white;
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Metallic", 0.1f);
            m.SetFloat("_Smoothness", 0.35f);
        }

        EditorUtility.SetDirty(m);
        return m;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string name = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    static void SetupNormal(string path)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) return;
        if (ti.textureType != TextureImporterType.NormalMap)
        {
            ti.textureType = TextureImporterType.NormalMap;
            ti.SaveAndReimport();
        }
    }

    static Texture2D LoadTex(string path) => AssetDatabase.LoadAssetAtPath<Texture2D>(path);

    static string Sanitize(string s)
    {
        foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
        return s.Replace(' ', '_').Replace('/', '_');
    }
}
