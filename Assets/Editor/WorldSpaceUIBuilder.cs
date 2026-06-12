using EcoWaste.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace EcoWaste.Editor
{
  public static class WorldSpaceUIBuilder
  {
    public static TabPanelController BuildTabbedCanvas(Transform parent, out CategoryUIRefs refs)
    {
      var canvasGo = SceneSetupWizard.CreateWorldSpaceCanvasPublic(parent);
      refs = new CategoryUIRefs();

      var tabBar = CreatePanel(canvasGo.transform, "TabBar", new Vector2(0f, 85f), new Vector2(280f, 36f));
      var infoPanel = CreateContentPanel(canvasGo.transform, "Panel_Info", out refs.InfoPanel);
      var recyclingPanel = CreateContentPanel(canvasGo.transform, "Panel_Recycling", out refs.RecyclingPanel);
      var quizPanel = CreateQuizPanel(canvasGo.transform, out refs.QuizPanel);

      recyclingPanel.SetActive(false);
      quizPanel.SetActive(false);

      var tabController = canvasGo.AddComponent<TabPanelController>();
      var tabButtons = new[]
      {
        CreateTabButton(tabBar.transform, "Tab_Info", "Info", TabId.Info),
        CreateTabButton(tabBar.transform, "Tab_Recycling", "Daur Ulang", TabId.Recycling),
        CreateTabButton(tabBar.transform, "Tab_Quiz", "Kuis", TabId.Quiz)
      };

      var so = new SerializedObject(tabController);
      so.FindProperty("panels").arraySize = 3;
      so.FindProperty("panels").GetArrayElementAtIndex(0).objectReferenceValue = infoPanel;
      so.FindProperty("panels").GetArrayElementAtIndex(1).objectReferenceValue = recyclingPanel;
      so.FindProperty("panels").GetArrayElementAtIndex(2).objectReferenceValue = quizPanel;
      so.FindProperty("tabButtons").arraySize = 3;
      for (var i = 0; i < 3; i++)
        so.FindProperty("tabButtons").GetArrayElementAtIndex(i).objectReferenceValue =
          tabButtons[i].GetComponent<TabButtonView>();
      so.ApplyModifiedPropertiesWithoutUndo();

      refs.TabController = tabController;
      refs.CanvasRoot = canvasGo;
      return tabController;
    }

    static GameObject CreatePanel(Transform parent, string name, Vector2 anchoredPos, Vector2 size)
    {
      var go = new GameObject(name);
      go.transform.SetParent(parent, false);
      var rect = go.AddComponent<RectTransform>();
      rect.anchorMin = new Vector2(0.5f, 0.5f);
      rect.anchorMax = new Vector2(0.5f, 0.5f);
      rect.pivot = new Vector2(0.5f, 0.5f);
      rect.anchoredPosition = anchoredPos;
      rect.sizeDelta = size;
      return go;
    }

    static GameObject CreateContentPanel(Transform parent, string name, out MonoBehaviour viewComponent)
    {
      var panel = CreatePanel(parent, name, new Vector2(0f, -10f), new Vector2(280f, 120f));
      var title = CreateText(panel.transform, "Title", new Vector2(0f, 45f), 22, FontStyles.Bold);
      var body = CreateText(panel.transform, "Body", new Vector2(0f, -5f), 16, FontStyles.Normal);
      body.rectTransform.sizeDelta = new Vector2(260f, 80f);
      body.enableWordWrapping = true;

      if (name.Contains("Info"))
      {
        var info = panel.AddComponent<InfoPanelView>();
        var so = new SerializedObject(info);
        so.FindProperty("titleText").objectReferenceValue = title;
        so.FindProperty("descriptionText").objectReferenceValue = body;
        so.FindProperty("durationText").objectReferenceValue =
          CreateText(panel.transform, "Duration", new Vector2(0f, -50f), 14, FontStyles.Italic);
        so.ApplyModifiedPropertiesWithoutUndo();
        viewComponent = info;
      }
      else
      {
        var recycling = panel.AddComponent<RecyclingPanelView>();
        var so = new SerializedObject(recycling);
        so.FindProperty("titleText").objectReferenceValue = title;
        so.FindProperty("instructionsText").objectReferenceValue = body;
        so.ApplyModifiedPropertiesWithoutUndo();
        viewComponent = recycling;
      }

      return panel;
    }

    static GameObject CreateQuizPanel(Transform parent, out QuizUIController quiz)
    {
      var panel = CreatePanel(parent, "Panel_Quiz", new Vector2(0f, -10f), new Vector2(280f, 120f));
      var questionPanel = CreatePanel(panel.transform, "QuestionPanel", Vector2.zero, new Vector2(280f, 120f));
      var question = CreateText(questionPanel.transform, "Question", new Vector2(0f, 35f), 16, FontStyles.Normal);
      question.rectTransform.sizeDelta = new Vector2(260f, 50f);
      question.enableWordWrapping = true;
      var progress = CreateText(questionPanel.transform, "Progress", new Vector2(0f, 55f), 12, FontStyles.Italic);

      var answerButtons = new Button[4];
      for (var i = 0; i < 4; i++)
        answerButtons[i] = CreateAnswerButton(questionPanel.transform, $"Answer{i}", new Vector2(-70f + i * 47f, -25f));

      var feedbackPanel = CreatePanel(panel.transform, "FeedbackPanel", Vector2.zero, new Vector2(280f, 120f));
      feedbackPanel.SetActive(false);
      var feedbackText = CreateText(feedbackPanel.transform, "Feedback", Vector2.zero, 16, FontStyles.Bold);

      var scorePanel = CreatePanel(panel.transform, "ScorePanel", Vector2.zero, new Vector2(280f, 120f));
      scorePanel.SetActive(false);
      var scoreText = CreateText(scorePanel.transform, "Score", Vector2.zero, 22, FontStyles.Bold);

      quiz = panel.AddComponent<QuizUIController>();
      var so = new SerializedObject(quiz);
      so.FindProperty("questionText").objectReferenceValue = question;
      so.FindProperty("progressText").objectReferenceValue = progress;
      so.FindProperty("feedbackText").objectReferenceValue = feedbackText;
      so.FindProperty("scoreText").objectReferenceValue = scoreText;
      so.FindProperty("feedbackPanel").objectReferenceValue = feedbackPanel;
      so.FindProperty("scorePanel").objectReferenceValue = scorePanel;
      so.FindProperty("questionPanel").objectReferenceValue = questionPanel;
      so.FindProperty("answerButtons").arraySize = 4;
      for (var i = 0; i < 4; i++)
        so.FindProperty("answerButtons").GetArrayElementAtIndex(i).objectReferenceValue = answerButtons[i];
      so.ApplyModifiedPropertiesWithoutUndo();

      return panel;
    }

    static Button CreateAnswerButton(Transform parent, string name, Vector2 pos)
    {
      var go = new GameObject(name);
      go.transform.SetParent(parent, false);
      var rect = go.AddComponent<RectTransform>();
      rect.anchoredPosition = pos;
      rect.sizeDelta = new Vector2(44f, 44f);
      var image = go.AddComponent<Image>();
      image.color = new Color(0.9f, 0.9f, 0.9f, 1f);
      var button = go.AddComponent<Button>();
      CreateText(go.transform, "Label", Vector2.zero, 10, FontStyles.Normal);
      return button;
    }

    static GameObject CreateTabButton(Transform parent, string name, string label, TabId tabId)
    {
      var go = new GameObject(name);
      go.transform.SetParent(parent, false);
      var rect = go.AddComponent<RectTransform>();
      rect.sizeDelta = new Vector2(88f, 32f);
      var image = go.AddComponent<Image>();
      image.color = new Color(0.85f, 0.85f, 0.85f, 1f);
      go.AddComponent<Button>();

      var underline = new GameObject("Underline");
      underline.transform.SetParent(go.transform, false);
      var underlineRect = underline.AddComponent<RectTransform>();
      underlineRect.anchorMin = new Vector2(0f, 0f);
      underlineRect.anchorMax = new Vector2(1f, 0f);
      underlineRect.sizeDelta = new Vector2(0f, 3f);
      var underlineImage = underline.AddComponent<Image>();
      underlineImage.color = Color.white;
      underlineImage.enabled = false;

      var text = CreateText(go.transform, "Label", Vector2.zero, 12, FontStyles.Normal);
      text.text = label;

      var tabView = go.AddComponent<TabButtonView>();
      var so = new SerializedObject(tabView);
      so.FindProperty("tabId").enumValueIndex = (int)tabId;
      so.FindProperty("background").objectReferenceValue = image;
      so.FindProperty("underline").objectReferenceValue = underlineImage;
      so.FindProperty("label").objectReferenceValue = text;
      so.ApplyModifiedPropertiesWithoutUndo();
      return go;
    }

    static TextMeshProUGUI CreateText(Transform parent, string name, Vector2 pos, float size, FontStyles style)
    {
      var go = new GameObject(name);
      go.transform.SetParent(parent, false);
      var rect = go.AddComponent<RectTransform>();
      rect.anchoredPosition = pos;
      rect.sizeDelta = new Vector2(260f, 30f);
      var tmp = go.AddComponent<TextMeshProUGUI>();
      tmp.fontSize = size;
      tmp.fontStyle = style;
      tmp.alignment = TextAlignmentOptions.Center;
      tmp.color = Color.black;
      return tmp;
    }
  }

  public class CategoryUIRefs
  {
    public GameObject CanvasRoot;
    public TabPanelController TabController;
    public InfoPanelView InfoPanel;
    public RecyclingPanelView RecyclingPanel;
    public QuizUIController QuizPanel;
  }
}
