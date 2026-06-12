using UnityEngine;

namespace EcoWaste.Data
{
  [CreateAssetMenu(fileName = "WasteCategory", menuName = "EcoWaste/Waste Category Data")]
  public class WasteCategoryData : ScriptableObject
  {
    [Header("Identity")]
    public WasteCategory category;
    public string displayNameID;
    public string displayNameEN;
    public Sprite cardIcon;

    [Header("3D Content")]
    public GameObject modelPrefab;
    public Vector3 modelLocalPosition;
    public Vector3 modelLocalEulerAngles;
    public float modelUniformScale = 1f;

    [Header("Info Tab")]
    [TextArea(3, 8)] public string infoDescription;
    public string decompositionDuration;
    public Sprite infoIllustration;

    [Header("Recycling Tab")]
    [TextArea(3, 8)] public string recyclingInstructions;
    public Sprite[] recyclingSteps;

    [Header("Quiz")]
    public QuizQuestionData[] questions;
  }
}
