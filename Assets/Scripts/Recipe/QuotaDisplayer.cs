using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using TMPro;

public class QuotaDisplayer : NetworkBehaviour
{
     [SerializeField] private QuotaManager quotaManager;
     [SerializeField] private TMP_Text textField;
     
     public void DisplayText(List<ItemData> itemList)
     {
          if (textField == null)
               return;
          var text = "";
          foreach (var item in itemList)
          {
               text += $"{item.itemLocName.GetLocalizedString()} \n";
          }
          textField.SetText(text);
     }
}
