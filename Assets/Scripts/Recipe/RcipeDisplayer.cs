using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RcipeDisplayer : MonoBehaviour
{
    [SerializeField] private TMP_Text textField;
    [SerializeField] private RecipeCipher _recipeCipher;
    private List<string> textList;
    private int currentIndex;

    private void OnEnable()
    {
        _recipeCipher.RecipesCiphered += SetText;
    }

    private void OnDisable()
    {
        _recipeCipher.RecipesCiphered -= SetText;
    }

    private void SetText(List<string> list)
    {
        textList = list;
        DisplayText(textList, 0);
    }

    public void NextText()
    {
        if (currentIndex >= textList.Count)
            currentIndex = 0;
        else
            currentIndex += 1;
        DisplayText(textList, currentIndex);
    }

    public void LastText()
    {
        if (currentIndex < 0)
            currentIndex = textList.Count - 1;
        else
            currentIndex -= 1;
        DisplayText(textList,currentIndex);
    }

    private void DisplayText(List<string> textList, int index)
    {
        textField.SetText(textList[index]);
    }
}
