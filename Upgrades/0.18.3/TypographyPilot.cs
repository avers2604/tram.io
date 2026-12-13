using System;
using TMPro;
using UnityEditor;
using UnityEngine;
namespace TramIO {
 public static class TypographyPilot {
  [MenuItem("Tram.io/Typography/Check selected TMP font")]
  public static void Check(){var font=Selection.activeObject as TMP_FontAsset;if(!font)throw new InvalidOperationException("Select a TMP font asset with the Russian glyph atlas first");
   if(!font.HasCharacters(TypographyGlyphs.Required,out uint[] missing,false,false))throw new InvalidOperationException("Missing glyphs: "+string.Join(", ",Array.ConvertAll(missing,x=>"U+"+x.ToString("X4"))));
   var go=new GameObject("Typography probe",typeof(RectTransform),typeof(Canvas));go.hideFlags=HideFlags.HideAndDontSave;
   try{var child=new GameObject("Label",typeof(RectTransform),typeof(CanvasRenderer));child.transform.SetParent(go.transform,false);var label=child.AddComponent<TextMeshProUGUI>();label.font=font;label.richText=false;label.raycastTarget=false;label.enableAutoSizing=false;label.enableWordWrapping=true;
    int failures=0;
    void CheckFit(string value,float width,float height,int size,int min){var rect=label.rectTransform;rect.sizeDelta=new Vector2(width,height);bool fits=false;for(int s=size;s>=min;s--){label.fontSize=s;var preferred=label.GetPreferredValues(value,width,float.PositiveInfinity);if(preferred.x<=width+.01f&&preferred.y<=height+.01f){fits=true;break;}}if(!fits){failures++;Debug.LogWarning("TMP pilot overflow: "+value);}else Debug.Log($"TMP pilot {value}: {label.fontSize} pt in {width}x{height}");}
    CheckFit("99,9%",128,34,24,24);CheckFit("1. Богатырь-М",112,30,13,12);CheckFit("Устранено: 99",106,42,14,12);CheckFit("05:00",102,40,22,22);CheckFit("Графика: Авто · Высокое",378,44,17,12);if(failures!=0)throw new InvalidOperationException("TMP pilot: "+failures+" overflow cases");Debug.Log("TMP pilot: required glyphs and five layout probes passed");
   }finally{UnityEngine.Object.DestroyImmediate(go);}
  }
 }
}
