using System;
using TMPro;
using UnityEngine;

public class TempUICheck : MonoBehaviour
{
   [SerializeField] private TMP_Text textField;
   [SerializeField] private RecipeCipher _recipeCipher;

   private void Update()
   {
      // textField.SetText(_recipeCipher.RecipesText[0]);
   }
}
