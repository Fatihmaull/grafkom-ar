using System;
using EcoWaste.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EcoWaste.UI
{
  public class QuizUIController : MonoBehaviour
  {
    [SerializeField] TMP_Text questionText;
    [SerializeField] TMP_Text progressText;
    [SerializeField] TMP_Text feedbackText;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] Image questionImage;
    [SerializeField] Button[] answerButtons;
    [SerializeField] GameObject feedbackPanel;
    [SerializeField] GameObject scorePanel;
    [SerializeField] GameObject questionPanel;

    QuizQuestionData[] questions;
    int currentIndex;
    int correctCount;
    Action<float> onCompleted;

    public void LoadQuestions(QuizQuestionData[] quizQuestions, Action<float> completedCallback)
    {
      questions = quizQuestions ?? Array.Empty<QuizQuestionData>();
      onCompleted = completedCallback;
      currentIndex = 0;
      correctCount = 0;

      if (scorePanel != null)
        scorePanel.SetActive(false);
      if (feedbackPanel != null)
        feedbackPanel.SetActive(false);
      if (questionPanel != null)
        questionPanel.SetActive(questions.Length > 0);

      for (var i = 0; i < answerButtons.Length; i++)
      {
        var captured = i;
        answerButtons[i].onClick.RemoveAllListeners();
        answerButtons[i].onClick.AddListener(() => SubmitAnswer(captured));
      }

      ShowCurrentQuestion();
    }

    void ShowCurrentQuestion()
    {
      if (questions.Length == 0 || currentIndex >= questions.Length)
      {
        ShowFinalScore();
        return;
      }

      var question = questions[currentIndex];
      if (questionText != null)
        questionText.text = question.questionText;
      if (progressText != null)
        progressText.text = $"Soal {currentIndex + 1}/{questions.Length}";

      if (questionImage != null)
      {
        questionImage.sprite = question.questionImage;
        questionImage.enabled = question.questionImage != null;
      }

      for (var i = 0; i < answerButtons.Length; i++)
      {
        var button = answerButtons[i];
        var hasAnswer = question.answers != null && i < question.answers.Length;
        button.gameObject.SetActive(hasAnswer);
        if (!hasAnswer)
          continue;

        var label = button.GetComponentInChildren<TMP_Text>();
        if (label != null)
          label.text = question.answers[i].answerText;
      }
    }

    void SubmitAnswer(int selectedIndex)
    {
      if (questions == null || currentIndex >= questions.Length)
        return;

      var question = questions[currentIndex];
      var isCorrect = question.IsCorrect(selectedIndex);
      if (isCorrect)
        correctCount++;

      if (feedbackPanel != null)
        feedbackPanel.SetActive(true);
      if (feedbackText != null)
        feedbackText.text = isCorrect ? question.feedbackCorrect : question.feedbackIncorrect;

      Invoke(nameof(AdvanceQuestion), 1.25f);
    }

    void AdvanceQuestion()
    {
      if (feedbackPanel != null)
        feedbackPanel.SetActive(false);

      currentIndex++;
      if (currentIndex >= questions.Length)
        ShowFinalScore();
      else
        ShowCurrentQuestion();
    }

    void ShowFinalScore()
    {
      if (questionPanel != null)
        questionPanel.SetActive(false);
      if (scorePanel != null)
        scorePanel.SetActive(true);

      var ratio = questions.Length == 0 ? 0f : (float)correctCount / questions.Length;
      if (scoreText != null)
        scoreText.text = $"Skor: {correctCount}/{questions.Length}";

      onCompleted?.Invoke(ratio);
    }
  }
}
