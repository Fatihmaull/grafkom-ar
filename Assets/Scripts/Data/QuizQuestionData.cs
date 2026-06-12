using System;
using UnityEngine;

namespace EcoWaste.Data
{
  [Serializable]
  public class QuizQuestionData
  {
    [TextArea(2, 5)] public string questionText;
    public Sprite questionImage;
    public QuizAnswerData[] answers;
    [Range(0, 3)] public int correctAnswerIndex;
    [TextArea(1, 3)] public string feedbackCorrect;
    [TextArea(1, 3)] public string feedbackIncorrect;

    public bool IsValid()
    {
      if (answers == null || answers.Length < 2)
        return false;
      if (correctAnswerIndex < 0 || correctAnswerIndex >= answers.Length)
        return false;
      return !string.IsNullOrWhiteSpace(questionText);
    }

    public bool IsCorrect(int selectedIndex) => selectedIndex == correctAnswerIndex;
  }
}
