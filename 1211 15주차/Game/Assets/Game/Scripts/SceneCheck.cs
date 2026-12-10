using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// 안전장치: 씬 연결(인스펙터에 끌어다 놓은 버튼·그림 등)이 빠졌을 때 오류가 매 프레임 수천 개 쏟아지지 않게 한다.
// 1) 시작할 때 Village의 public 연결 칸을 모두 훑어서, 비어 있는 칸 이름을 오류 한 줄로 알려 준다.
// 2) 매 프레임 할 일(UpdateBody)에서 오류가 나면 같은 오류는 처음 한 번만 기록하고 나머지는 세기만 한다.
public partial class Village
{
    readonly HashSet<string> seenErrors = new HashSet<string>();
    int hiddenErrors;

    void Update()
    {
        try { UpdateBody(); }
        catch (System.Exception e)
        {
            string key = e.GetType().Name + e.StackTrace?.Split('\n')[0];
            if (seenErrors.Add(key)) Debug.LogException(e);   // 처음 보는 오류만 기록
            else hiddenErrors++;
        }
    }

    void CheckSceneLinks()
    {
        var missing = new List<string>();
        foreach (FieldInfo f in typeof(Village).GetFields(BindingFlags.Public | BindingFlags.Instance))
        {
            object v = f.GetValue(this);
            if (typeof(Object).IsAssignableFrom(f.FieldType) && (v as Object) == null) missing.Add(f.Name);
            else if (v is IList list && f.FieldType.IsArray && typeof(Object).IsAssignableFrom(f.FieldType.GetElementType()))
            {
                if (list.Count == 0) missing.Add(f.Name + "[]");
                else for (int i = 0; i < list.Count; i++) if ((list[i] as Object) == null) { missing.Add(f.Name + "[" + i + "]"); break; }
            }
        }
        if (missing.Count > 0)
            Debug.LogError("씬 연결이 빠졌습니다 (" + missing.Count + "개): " + string.Join(", ", missing) + "\n씬을 다시 불러오거나(Reload) 빌더를 다시 실행하세요.");
    }
}
