using EcoWaste.Data;
using UnityEditor;
using UnityEngine;

namespace EcoWaste.Editor
{
  public static class WasteCategoryDataValidator
  {
    [MenuItem("EcoWaste/Validate All Waste Category Data")]
    public static void ValidateAll()
    {
      var guids = AssetDatabase.FindAssets("t:WasteCategoryData");
      var issueCount = 0;

      foreach (var guid in guids)
      {
        var path = AssetDatabase.GUIDToAssetPath(guid);
        var asset = AssetDatabase.LoadAssetAtPath<WasteCategoryData>(path);
        issueCount += ValidateAsset(asset, path);
      }

      if (issueCount == 0)
        Debug.Log("[EcoWaste] All WasteCategoryData assets passed validation.");
      else
        Debug.LogWarning($"[EcoWaste] Validation finished with {issueCount} issue(s).");
    }

    static int ValidateAsset(WasteCategoryData asset, string path)
    {
      var issues = 0;
      if (asset == null)
        return issues;

      if (string.IsNullOrWhiteSpace(asset.displayNameID))
      {
        Debug.LogWarning($"[{path}] Missing displayNameID.", asset);
        issues++;
      }

      if (asset.questions == null || asset.questions.Length == 0)
      {
        Debug.LogWarning($"[{path}] No quiz questions configured.", asset);
        issues++;
      }
      else
      {
        for (var i = 0; i < asset.questions.Length; i++)
        {
          if (asset.questions[i].IsValid())
            continue;
          Debug.LogWarning($"[{path}] Question index {i} has invalid answers or correct index.", asset);
          issues++;
        }
      }

      return issues;
    }
  }
}
