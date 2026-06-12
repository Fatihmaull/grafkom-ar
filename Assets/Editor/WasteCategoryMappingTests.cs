using EcoWaste.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace EcoWaste.Editor.Tests
{
  public class WasteCategoryMappingTests
  {
    [Test]
    public void EachCategoryAsset_HasDistinctCategoryEnum()
    {
      var organik = Load("Assets/Data/WasteCategory_Organik.asset");
      var anorganik = Load("Assets/Data/WasteCategory_Anorganik.asset");
      var b3 = Load("Assets/Data/WasteCategory_B3.asset");

      Assume.That(organik, Is.Not.Null);
      Assume.That(anorganik, Is.Not.Null);
      Assume.That(b3, Is.Not.Null);

      Assert.AreEqual(WasteCategory.Organik, organik.category);
      Assert.AreEqual(WasteCategory.Anorganik, anorganik.category);
      Assert.AreEqual(WasteCategory.B3, b3.category);
      Assert.AreNotEqual(organik.category, anorganik.category);
      Assert.AreNotEqual(organik.category, b3.category);
    }

    [Test]
    public void QuizQuestions_HaveValidCorrectIndex()
    {
      foreach (var asset in LoadAll())
      {
        Assert.IsNotNull(asset.questions);
        foreach (var question in asset.questions)
          Assert.IsTrue(question.IsValid(), $"{asset.name} has invalid quiz question.");
      }
    }

    static WasteCategoryData Load(string path) =>
      AssetDatabase.LoadAssetAtPath<WasteCategoryData>(path);

    static WasteCategoryData[] LoadAll()
    {
      var guids = AssetDatabase.FindAssets("t:WasteCategoryData");
      var result = new WasteCategoryData[guids.Length];
      for (var i = 0; i < guids.Length; i++)
        result[i] = Load(AssetDatabase.GUIDToAssetPath(guids[i]));
      return result;
    }
  }
}
