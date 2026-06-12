using EcoWaste.Data;
using EcoWaste.UI;
using UnityEngine;

namespace EcoWaste.AR
{
  public class CategoryContentController : MonoBehaviour
  {
    [SerializeField] Transform modelRoot;
    [SerializeField] ARTargetBundle bundle;
    [SerializeField] InfoPanelView infoPanel;
    [SerializeField] RecyclingPanelView recyclingPanel;
    [SerializeField] QuizUIController quizPanel;
    [SerializeField] TabPanelController tabController;
    [SerializeField] BillboardController billboard;
    [SerializeField] ParticleEffectController successParticles;

    WasteCategoryData currentData;
    GameObject spawnedModel;
    bool quizBound;

    void Awake()
    {
      if (tabController != null)
        tabController.OnTabSelected += HandleTabSelected;
    }

    void OnDestroy()
    {
      if (tabController != null)
        tabController.OnTabSelected -= HandleTabSelected;
    }

    void HandleTabSelected(TabId tab)
    {
      if (tab == TabId.Quiz)
        OnQuizTabOpened();
    }

    public void Initialize(WasteCategoryData data)
    {
      currentData = data;
      quizBound = false;
      SpawnModel(data);
      BindStaticPanels(data);
      tabController?.ResetToInfoTab();
      billboard?.SetEnabled(true);
    }

    void SpawnModel(WasteCategoryData data)
    {
      if (spawnedModel != null)
        Destroy(spawnedModel);

      if (data.modelPrefab == null)
        return;

      var parent = modelRoot != null ? modelRoot : bundle?.ModelRoot;
      if (parent == null)
        return;

      spawnedModel = Instantiate(data.modelPrefab, parent);
      spawnedModel.transform.localPosition = data.modelLocalPosition;
      spawnedModel.transform.localEulerAngles = data.modelLocalEulerAngles;
      spawnedModel.transform.localScale = Vector3.one * data.modelUniformScale;
    }

    void BindStaticPanels(WasteCategoryData data)
    {
      infoPanel?.Bind(data);
      recyclingPanel?.Bind(data);
    }

    public void OnQuizTabOpened()
    {
      if (quizBound || currentData == null)
        return;

      quizPanel?.LoadQuestions(currentData.questions, OnQuizCompleted);
      quizBound = true;
    }

    void OnQuizCompleted(float scoreRatio)
    {
      if (scoreRatio >= 0.8f)
        successParticles?.Play();
    }

    void OnDisable()
    {
      billboard?.SetEnabled(false);
      successParticles?.Stop();
    }
  }
}
