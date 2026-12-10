using UnityEngine;

// v0 원본: 버튼 4개로 포도를 심고, 수확하고, 와인을 만들어 판다.
// 그림은 땅과 밭 네모뿐. 선택지·품질·계절·날씨·소리·저장·목표는 없다.
public class OriginalGame : MonoBehaviour
{
    const int PlantCost = 20;     // 심는 값
    const float GrowTime = 5f;    // 심고 나서 수확까지 걸리는 시간(초)
    const int Harvest = 10;       // 한 번 수확하면 포도 10송이
    const int GrapesPerWine = 2;  // 포도 2송이 = 와인 1병
    const int WinePrice = 8;      // 와인 1병 값

    int money = 100;
    int grapes = 0;
    int wine = 0;
    bool planted = false;
    float growTimer = 0f;

    void Start()
    {
        // 땅(초록 네모)과 밭(갈색 네모)을 코드로 그린다. 그림은 이것뿐
        Box("Ground", new Vector2(0f, -3f), new Vector2(40f, 10f), new Color(0.40f, 0.65f, 0.30f), 0);
        Box("Field", new Vector2(2f, 0.6f), new Vector2(5f, 1.6f), new Color(0.50f, 0.33f, 0.20f), 1);
    }

    // 하얀 1x1 그림을 원하는 위치·크기·색으로 늘려서 네모를 만든다
    void Box(string name, Vector2 pos, Vector2 size, Color color, int order)
    {
        var tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        var sr = new GameObject(name).AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        sr.color = color;
        sr.sortingOrder = order;
        sr.transform.position = pos;
        sr.transform.localScale = new Vector3(size.x, size.y, 1f);
    }

    void Update()
    {
        if (planted) growTimer += Time.deltaTime;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 300, 25), "돈: " + money + "G");
        GUI.Label(new Rect(20, 45, 300, 25), "포도: " + grapes + "송이");
        GUI.Label(new Rect(20, 70, 300, 25), "와인: " + wine + "병");

        // 1. 심기: 돈을 내고 밭에 심는다
        if (GUI.Button(new Rect(20, 110, 160, 40), "심기 (" + PlantCost + "G)") && !planted && money >= PlantCost)
        {
            money -= PlantCost;
            planted = true;
            growTimer = 0f;
        }

        // 2. 수확: 다 자랐을 때만
        if (GUI.Button(new Rect(20, 160, 160, 40), "수확") && planted && growTimer >= GrowTime)
        {
            grapes += Harvest;
            planted = false;
        }

        // 3. 와인 만들기: 포도를 모두 와인으로
        if (GUI.Button(new Rect(20, 210, 160, 40), "와인 만들기"))
        {
            wine += grapes / GrapesPerWine;
            grapes %= GrapesPerWine;
        }

        // 4. 판매: 와인을 모두 판다
        if (GUI.Button(new Rect(20, 260, 160, 40), "판매"))
        {
            money += wine * WinePrice;
            wine = 0;
        }
    }
}
