using System.IO;
using EcoWaste.Core;
using EcoWaste.Data;
using UnityEditor;
using UnityEngine;

namespace EcoWaste.Editor
{
  public static class CreateDefaultDataAssets
  {
    const string DataFolder = "Assets/Data";
    const string PrefabFolder = "Assets/Prefabs/AR/Models";

    [MenuItem("EcoWaste/Generate Default Project Assets")]
    public static void GenerateAll()
    {
      Directory.CreateDirectory(DataFolder);
      Directory.CreateDirectory(PrefabFolder);
      Directory.CreateDirectory("Assets/Prefabs/AR");
      Directory.CreateDirectory("Assets/Models/Waste");
      Directory.CreateDirectory("Assets/UI/Sprites");
      Directory.CreateDirectory("Assets/Vuforia/Markers");

      CreatePlaceholderModel("Waste_Organik_BananaPeel", new Color(0.55f, 0.75f, 0.25f));
      CreatePlaceholderModel("Waste_Anorganik_Bottle", new Color(0.25f, 0.55f, 0.95f));
      CreatePlaceholderModel("Waste_B3_Battery", new Color(0.85f, 0.25f, 0.2f));

      CreateOrganikAsset();
      CreateAnorganikAsset();
      CreateB3Asset();
      CreateQualityTierAsset();

      AssetDatabase.SaveAssets();
      AssetDatabase.Refresh();
      Debug.Log("[EcoWaste] Default data assets and placeholder models generated.");
    }

    static void CreatePlaceholderModel(string name, Color color)
    {
      var path = $"{PrefabFolder}/{name}.prefab";
      if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
        return;

      var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
      go.name = name;
      go.transform.localScale = new Vector3(0.04f, 0.06f, 0.04f);

      var renderer = go.GetComponent<Renderer>();
      var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
      renderer.sharedMaterial = new Material(shader) { color = color };

      PrefabUtility.SaveAsPrefabAsset(go, path);
      Object.DestroyImmediate(go);
    }

    static void CreateOrganikAsset()
    {
      var asset = GetOrCreate<WasteCategoryData>($"{DataFolder}/WasteCategory_Organik.asset");
      asset.category = WasteCategory.Organik;
      asset.displayNameID = "Sampah Organik";
      asset.displayNameEN = "Organic Waste";
      asset.infoDescription =
        "Sampah organik berasal dari sisa makhluk hidup yang dapat terurai secara alami oleh mikroorganisme.";
      asset.decompositionDuration = "2-4 minggu";
      asset.recyclingInstructions =
        "Pisahkan sisa organik dari sampah lain. Gunakan komposter atau tempat pengomposan. Hindari mencampur dengan plastik.";
      asset.modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/Waste_Organik_BananaPeel.prefab");
      asset.modelLocalPosition = new Vector3(0f, 0.03f, 0f);
      asset.modelUniformScale = 1f;
      asset.questions = new[]
      {
        CreateQuestion(
          "Apakah kulit pisang termasuk sampah organik?",
          new[] { "Ya", "Tidak" },
          0,
          "Benar! Kulit pisang dapat terurai secara alami.",
          "Kulit pisang adalah sampah organik."),
        CreateQuestion(
          "Berapa lama perkiraan penguraian sampah organik?",
          new[] { "2-4 minggu", "100 tahun", "Tidak pernah" },
          0,
          "Tepat! Organik terurai relatif cepat.",
          "Sampah organik umumnya terurai dalam hitungan minggu."),
        CreateQuestion(
          "Metode terbaik mengelola sampah organik di rumah?",
          new[] { "Kompos", "Bakar sembarangan", "Campur ke got" },
          0,
          "Kompos adalah solusi ramah lingkungan.",
          "Kompos membantu mengurangi volume sampah.")
      };
      EditorUtility.SetDirty(asset);
    }

    static void CreateAnorganikAsset()
    {
      var asset = GetOrCreate<WasteCategoryData>($"{DataFolder}/WasteCategory_Anorganik.asset");
      asset.category = WasteCategory.Anorganik;
      asset.displayNameID = "Sampah Anorganik";
      asset.displayNameEN = "Inorganic Waste";
      asset.infoDescription =
        "Sampah anorganik tidak terurai secara alami dalam waktu singkat. Contoh: plastik, kaca, logam.";
      asset.decompositionDuration = "10-1000 tahun";
      asset.recyclingInstructions =
        "Bersihkan dan keringkan material. Pisahkan berdasarkan jenis (plastik, kaca, logam). Serahkan ke bank sampah atau fasilitas daur ulang.";
      asset.modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/Waste_Anorganik_Bottle.prefab");
      asset.modelLocalPosition = new Vector3(0f, 0.03f, 0f);
      asset.questions = new[]
      {
        CreateQuestion(
          "Botol plastik termasuk kategori apa?",
          new[] { "Anorganik", "Organik", "B3" },
          0,
          "Benar! Plastik adalah sampah anorganik.",
          "Plastik tidak terurai cepat secara alami."),
        CreateQuestion(
          "Sebelum didaur ulang, botol plastik sebaiknya?",
          new[] { "Dicuci dan dikeringkan", "Dibuang basah", "Dibakar" },
          0,
          "Material bersih meningkatkan kualitas daur ulang.",
          "Cuci dan keringkan sebelum memilah."),
        CreateQuestion(
          "Apakah kaca dapat didaur ulang?",
          new[] { "Ya", "Tidak" },
          0,
          "Kaca dapat didaur ulang berkali-kali.",
          "Kaca termasuk material yang dapat didaur ulang.")
      };
      EditorUtility.SetDirty(asset);
    }

    static void CreateB3Asset()
    {
      var asset = GetOrCreate<WasteCategoryData>($"{DataFolder}/WasteCategory_B3.asset");
      asset.category = WasteCategory.B3;
      asset.displayNameID = "Sampah B3";
      asset.displayNameEN = "Hazardous Waste (B3)";
      asset.infoDescription =
        "B3 (Bahan Berbahaya dan Beracun) dapat mencemari lingkungan dan membahayakan kesehatan jika dibuang sembarangan.";
      asset.decompositionDuration = "Tidak terurai / sangat lama";
      asset.recyclingInstructions =
        "Jangan dibuang ke tempat sampah biasa. Kumpulkan di wadah tertutup dan serahkan ke pengumpul B3 resmi atau fasilitas pengelolaan limbah berbahaya.";
      asset.modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/Waste_B3_Battery.prefab");
      asset.modelLocalPosition = new Vector3(0f, 0.03f, 0f);
      asset.questions = new[]
      {
        CreateQuestion(
          "Baterai bekas termasuk kategori apa?",
          new[] { "B3", "Organik", "Anorganik biasa" },
          0,
          "Benar! Baterai mengandung bahan berbahaya.",
          "Baterai adalah limbah B3."),
        CreateQuestion(
          "Cara membuang baterai bekas yang benar?",
          new[] { "Serahkan ke pengumpul B3", "Buang ke tempat sampah organik", "Bakar di halaman" },
          0,
          "Penyerahan ke pengumpul resmi mencegah pencemaran.",
          "B3 harus dikelola oleh fasilitas khusus."),
        CreateQuestion(
          "Mengapa B3 tidak boleh dicampur sampah rumah tangga?",
          new[] { "Dapat mencemari tanah dan air", "Agar lebih cepat terurai", "Agar lebih ringan" },
          0,
          "B3 berisiko mencemari lingkungan.",
          "Pemisahan B3 mencegah kontaminasi.")
      };
      EditorUtility.SetDirty(asset);
    }

    static void CreateQualityTierAsset()
    {
      var asset = GetOrCreate<QualityTierSettings>($"{DataFolder}/QualityTierSettings.asset");
      var tier = QualityTierSettings.DetectTier();
      asset.tier = tier;
      asset.targetFps = tier == PerformanceTier.Low ? 30 : 60;
      asset.enableShadows = tier == PerformanceTier.High;
      asset.pixelLightCount = tier == Core.PerformanceTier.Low ? 0 : 1;
      EditorUtility.SetDirty(asset);
    }

    static QuizQuestionData CreateQuestion(
      string text,
      string[] answers,
      int correctIndex,
      string feedbackCorrect,
      string feedbackIncorrect)
    {
      var question = new QuizQuestionData
      {
        questionText = text,
        correctAnswerIndex = correctIndex,
        feedbackCorrect = feedbackCorrect,
        feedbackIncorrect = feedbackIncorrect,
        answers = new QuizAnswerData[answers.Length]
      };

      for (var i = 0; i < answers.Length; i++)
        question.answers[i] = new QuizAnswerData { answerText = answers[i] };

      return question;
    }

    static T GetOrCreate<T>(string path) where T : ScriptableObject
    {
      var existing = AssetDatabase.LoadAssetAtPath<T>(path);
      if (existing != null)
        return existing;

      var asset = ScriptableObject.CreateInstance<T>();
      AssetDatabase.CreateAsset(asset, path);
      return asset;
    }
  }
}
