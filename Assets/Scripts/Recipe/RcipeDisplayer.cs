using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RcipeDisplayer : MonoBehaviour
{
    [SerializeField] private TMP_Text textField;
    [SerializeField] private RecipeCipher _recipeCipher;
    private List<string> textList;
    private int currentIndex = 0;

    private void OnEnable()
    {
        _recipeCipher.RecipesCiphered += SetText;
    }

    private void OnDisable()
    {
        _recipeCipher.RecipesCiphered -= SetText;
    }

    private void Start()
    {
        SetText(_recipeCipher.RecipesText);
    }

    private void SetText(List<string> recipes)
    {
        textList = recipes;
        DisplayText(0);
    }

    public void NextText()
    {
        if (currentIndex >= textList.Count - 1)
            currentIndex = 0;
        else
            currentIndex += 1;
        DisplayText(currentIndex);
    }

    public void LastText()
    {
        if (currentIndex < 0)
            currentIndex = textList.Count - 1;
        else
            currentIndex -= 1;
        DisplayText(currentIndex);
    }
    
    private void DisplayText(int index)
    {
        Debug.Log($"textField null: {textField == null}");
        Debug.Log($"textList null: {textList == null}");

        textField.SetText(textList[index]);
    }
}
