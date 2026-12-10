using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// v42: 와인 창고. 포도와 와인을 품종·빈티지(·숙성한 통)별 '묶음'으로 따로 보관한다.
// 원래 코드가 쓰던 grapes, wine, wineQuality 같은 이름은 '지금 고른 묶음'의 값을 가리키는 속성이다.
// 그래서 양조·판매·숙성·품평회 코드는 거의 그대로 두고 재고만 여러 개가 된다 (v37 숙성 칸과 같은 방식).
public partial class Village
{
    [System.Serializable]
    public class Batch
    {
        public int variety = -1, year = 1, weather, count, yeast, temp = 1, oak = -1;   // oak: -1 숙성 안 함, 0~2 숙성한 통
        public float quality, acid;
        public Batch Copy() { return (Batch)MemberwiseClone(); }
    }

    const int MaxBatches = 8;   // 선반 칸 수
    List<Batch> grapeLots = new List<Batch>(), wineLots = new List<Batch>();
    int grapePick, winePick;     // 지금 고른 묶음 번호
    Batch CurGrape => grapePick >= 0 && grapePick < grapeLots.Count ? grapeLots[grapePick] : null;
    Batch CurWine => winePick >= 0 && winePick < wineLots.Count ? wineLots[winePick] : null;

    // ---- 예전 이름들 = 고른 묶음의 값 ----
    int grapes { get => CurGrape != null ? CurGrape.count : 0; set { if (CurGrape != null) CurGrape.count = value; } }
    float grapeQuality { get => CurGrape != null ? CurGrape.quality : 0f; set { if (CurGrape != null) CurGrape.quality = value; } }
    int grapeVariety { get => CurGrape != null ? CurGrape.variety : -1; set { if (CurGrape != null) CurGrape.variety = value; } }
    int grapeWeather { get => CurGrape != null ? CurGrape.weather : 0; set { if (CurGrape != null) CurGrape.weather = value; } }
    int wine { get => CurWine != null ? CurWine.count : 0; set { if (CurWine != null) CurWine.count = value; } }
    float wineQuality { get => CurWine != null ? CurWine.quality : 0f; set { if (CurWine != null) CurWine.quality = value; } }
    int wineVariety { get => CurWine != null ? CurWine.variety : -1; set { if (CurWine != null) CurWine.variety = value; } }
    int wineYear { get => CurWine != null ? CurWine.year : 1; set { if (CurWine != null) CurWine.year = value; } }
    int wineWeather { get => CurWine != null ? CurWine.weather : 0; set { if (CurWine != null) CurWine.weather = value; } }
    float wineAcid { get => CurWine != null ? CurWine.acid : 0f; set { if (CurWine != null) CurWine.acid = value; } }
    int wineYeast { get => CurWine != null ? CurWine.yeast : 0; set { if (CurWine != null) CurWine.yeast = value; } }
    int wineTemp { get => CurWine != null ? CurWine.temp : 1; set { if (CurWine != null) CurWine.temp = value; } }
    int wineOak { get => CurWine != null ? CurWine.oak : -1; set { if (CurWine != null) CurWine.oak = value; } }

    // ---- 묶음 넣기·합치기·정리 ----
    // 같은 품종·빈티지·통이면 한 묶음으로 합치고(품질은 개수로 평균), 다르면 새 칸에 둔다. 넣은 칸 번호를 돌려준다
    int Put(List<Batch> lots, Batch b)
    {
        for (int i = 0; i < lots.Count; i++)
            if (lots[i].count > 0 && lots[i].variety == b.variety && lots[i].year == b.year && lots[i].oak == b.oak) { Merge(lots[i], b); return i; }
        int pick = 0;
        CleanList(lots, ref pick);
        if (lots.Count >= MaxBatches) MakeRoom(lots);
        lots.Add(b);
        return lots.Count - 1;
    }

    static void Merge(Batch a, Batch b)
    {
        a.quality = (a.quality * a.count + b.quality * b.count) / Mathf.Max(1, a.count + b.count);
        a.count += b.count;
        a.year = Mathf.Max(a.year, b.year); a.weather = b.weather; a.acid = b.acid; a.yeast = b.yeast; a.temp = b.temp;
    }

    // 선반이 꽉 차면 같은 품종 두 칸을 하나로 합쳐 자리를 만든다 (칸 8개 > 품종 6개라서 같은 품종 칸이 꼭 있다)
    static void MakeRoom(List<Batch> lots)
    {
        for (int i = 0; i < lots.Count; i++)
            for (int j = i + 1; j < lots.Count; j++)
                if (lots[i].variety == lots[j].variety) { Merge(lots[i], lots[j]); lots.RemoveAt(j); return; }
    }

    void PutGrapes(int kind, int amount, float quality, int weatherScore, float acidNow)
    {
        grapePick = Put(grapeLots, new Batch { variety = kind, year = year, weather = weatherScore, count = amount, quality = quality, acid = acidNow });
    }

    void PutWine(Batch b) { winePick = Put(wineLots, b); }

    // 다 쓴 묶음(0개)을 치운다. 고른 묶음이 사라지면 첫 칸을 고른다
    void CleanLots() { CleanList(grapeLots, ref grapePick); CleanList(wineLots, ref winePick); }

    static void CleanList(List<Batch> lots, ref int pick)
    {
        for (int i = lots.Count - 1; i >= 0; i--)
            if (lots[i].count <= 0) { lots.RemoveAt(i); if (pick > i) pick--; else if (pick == i) pick = -1; }
        if (pick < 0 || pick >= lots.Count) pick = 0;
    }

    int TotalGrapes() { int n = 0; foreach (Batch b in grapeLots) n += Mathf.Max(0, b.count); return n; }
    int TotalWine() { int n = 0; foreach (Batch b in wineLots) n += Mathf.Max(0, b.count); return n; }
    int MostBottles() { int n = 0; foreach (Batch b in wineLots) n = Mathf.Max(n, b.count); return n; }
    float BestWineQuality() { float q = 0f; foreach (Batch b in wineLots) if (b.count > 0) q = Mathf.Max(q, b.quality); return q; }

    // 주문 납품에 쓸 묶음: 병 수와 품질을 채우는 묶음 중 품질이 가장 낮은 것 (좋은 와인은 아껴 둔다). 없으면 -1
    int DeliverLot(int i)
    {
        int best = -1;
        for (int k = 0; k < wineLots.Count; k++)
        {
            Batch b = wineLots[k];
            if (b.count >= orderQty[i] && b.quality >= orderMinQuality[i] && (best < 0 || b.quality < wineLots[best].quality)) best = k;
        }
        return best;
    }

    // '메를로로', '리슬링으로'처럼 받침에 맞춰 '로/으로'를 붙인다 (받침 없음이나 ㄹ 받침이면 '로')
    static string Ro(string word)
    {
        char c = word[word.Length - 1];
        if (c < 0xAC00 || c > 0xD7A3) return word + "로";
        int jong = (c - 0xAC00) % 28;
        return word + (jong == 0 || jong == 8 ? "로" : "으로");
    }

    string LotName(Batch b)
    {
        if (b == null || b.variety < 0) return "";
        return Varieties[b.variety] + " " + b.year + "년차" + (b.oak >= 0 ? " · " + BarrelNames[b.oak] : "");
    }

    // ---- 선반 창 ----
    GameObject shelfPanel;
    Button[] shelfSlots = new Button[MaxBatches];
    Image[] shelfIcons = new Image[MaxBatches];
    Text[] shelfTexts = new Text[MaxBatches];
    Text shelfTitle, shelfHint;
    bool shelfGrapes;            // true면 포도 바구니, false면 와인 선반
    string shelfMessage = "";
    const string ChangeLink = "  <color=#8E2F5A><b>[바꾸기 ▸]</b></color>";

    RectTransform ShelfRect(string name, Transform parent, Vector2 pos, Vector2 size, Color? color = null)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var r = (RectTransform)go.transform;
        r.SetParent(parent, false); r.anchoredPosition = pos; r.sizeDelta = size;
        if (color != null) go.AddComponent<Image>().color = color.Value;
        return r;
    }

    Text ShelfText(Transform parent, int size, Color c, Vector2 pos, Vector2 box)
    {
        var t = ShelfRect("Text", parent, pos, box).gameObject.AddComponent<Text>();
        t.font = hudText.font; t.fontSize = size; t.color = c; t.alignment = TextAnchor.MiddleCenter; t.supportRichText = true; t.raycastTarget = false;
        return t;
    }

    void StartShelf()
    {
        // 화면 전체를 어둡게 덮는 판 + 가운데 창
        var dim = ShelfRect("ShelfPanel", transform, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.55f));
        dim.anchorMin = Vector2.zero; dim.anchorMax = Vector2.one;
        shelfPanel = dim.gameObject;
        var win = ShelfRect("Window", dim, Vector2.zero, new Vector2(1060f, 640f), new Color(0.98f, 0.95f, 0.88f));
        var title = ShelfRect("Title", win, new Vector2(0f, 290f), new Vector2(1000f, 62f), new Color(0.56f, 0.18f, 0.35f));
        shelfTitle = ShelfText(title, 30, Color.white, Vector2.zero, new Vector2(600f, 60f));
        var close = ShelfRect("Close", win, new Vector2(495f, 290f), new Vector2(50f, 46f), new Color(0.45f, 0.18f, 0.25f));
        close.gameObject.AddComponent<Button>().onClick.AddListener(() => shelfPanel.SetActive(false));
        ShelfText(close, 26, Color.white, Vector2.zero, new Vector2(40f, 46f)).text = "X";
        shelfHint = ShelfText(win, 22, new Color(0.35f, 0.25f, 0.2f), new Vector2(0f, 225f), new Vector2(980f, 60f));
        for (int i = 0; i < MaxBatches; i++)
        {
            int k = i;
            var s = ShelfRect("Slot" + i, win, new Vector2(-375f + (i % 4) * 250f, 75f - (i / 4) * 250f), new Vector2(230f, 230f), new Color(0.45f, 0.35f, 0.25f));
            shelfSlots[i] = s.gameObject.AddComponent<Button>();
            shelfSlots[i].onClick.AddListener(() => PickShelf(k));
            var ic = ShelfRect("Icon", s, new Vector2(0f, 45f), new Vector2(110f, 120f)).gameObject.AddComponent<Image>();
            ic.sprite = bottleArt[0]; ic.preserveAspect = true; ic.raycastTarget = false;   // 처음부터 그림이 있어야 스킨이 네모 판으로 바꾸지 않는다
            shelfIcons[i] = ic;
            shelfTexts[i] = ShelfText(s, 21, Color.white, new Vector2(0f, -62f), new Vector2(222f, 100f));
        }
        shelfPanel.SetActive(false);

        // 양조장·숙성고·가게 카드의 '가진 포도/와인' 글자를 누르면 선반이 열린다
        MakeClickable(crushText, true);
        MakeClickable(cellarText, false);
        MakeClickable(shopText, false);
        MakeClickable(contestText, false);
    }

    void MakeClickable(Text t, bool grapesMode)
    {
        t.raycastTarget = true;
        var b = t.gameObject.GetComponent<Button>();
        if (b == null) b = t.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None;
        b.onClick.AddListener(() => OpenShelf(grapesMode));
    }

    void OpenShelf(bool grapesMode)
    {
        shelfGrapes = grapesMode;
        shelfMessage = "";
        shelfPanel.transform.SetAsLastSibling();
        shelfPanel.SetActive(true);
        Sound.Play("click");
    }

    void PickShelf(int i)
    {
        List<Batch> lots = shelfGrapes ? grapeLots : wineLots;
        if (i >= lots.Count || lots[i].count <= 0) return;
        if (shelfGrapes && (crushed || fermentTimer >= 0f)) { shelfMessage = "<color=#B03030>으깬 포도를 발효하기 전에는 다른 포도로 바꿀 수 없습니다.</color>"; return; }
        if (shelfGrapes) grapePick = i; else winePick = i;
        Sound.Play("click");
        FloatText(LotName(lots[i]) + " 고름", new Color(1f, 0.85f, 0.5f), shelfSlots[i].transform.position);
        shelfPanel.SetActive(false);
    }

    void UpdateShelf()
    {
        CleanLots();
        if (!shelfPanel.activeSelf) return;
        List<Batch> lots = shelfGrapes ? grapeLots : wineLots;
        int pick = shelfGrapes ? grapePick : winePick;
        shelfTitle.text = shelfGrapes ? "포도 바구니" : "와인 선반";
        shelfHint.text = shelfMessage != "" ? shelfMessage
            : lots.Count == 0 ? (shelfGrapes ? "포도가 없습니다. 포도밭에서 수확해 오세요." : "와인이 없습니다. 양조장에서 와인을 만들어 오세요.")
            : shelfGrapes ? "양조장 파쇄기에서 으깰 포도를 고르세요. 밭마다 딴 포도는 품종·해마다 따로 담깁니다."
            : "고른 와인으로 팔고, 숙성하고, 품평회에 냅니다.\n<size=19>손님 주문은 조건에 맞는 와인 중 품질이 가장 낮은 것을 알아서 골라 납품합니다.</size>";
        for (int i = 0; i < MaxBatches; i++)
        {
            bool has = i < lots.Count && lots[i].count > 0;
            shelfSlots[i].interactable = has;
            shelfIcons[i].enabled = has;
            shelfSlots[i].image.color = !has ? new Color(0.78f, 0.72f, 0.64f) : i == pick ? new Color(0.75f, 0.58f, 0.15f) : new Color(0.45f, 0.35f, 0.25f);
            shelfSlots[i].transform.localScale = Vector3.one * (has && i == pick ? 1.06f : 1f);
            if (!has) { shelfTexts[i].text = "<color=#9C8B78>빈 칸</color>"; continue; }
            Batch b = lots[i];
            bool red = IsRed[b.variety];
            shelfIcons[i].sprite = shelfGrapes ? vineStages[red ? 5 : 6] : bottleArt[bottleShape * 5 + (red ? 2 : 3)];   // 레드는 검은 병, 화이트는 투명 병
            shelfTexts[i].text = (i == pick ? "<color=#FFF3B0>✔ 고름</color>\n" : "") + "<b>" + Varieties[b.variety] + "</b> " + b.year + "년차"
                + (b.oak >= 0 ? "\n<size=18>" + BarrelNames[b.oak] + " 숙성</size>" : "")
                + "\n품질 " + Mathf.RoundToInt(b.quality) + " · " + b.count + (shelfGrapes ? "송이" : "병");
        }
    }

    // 예전 저장 파일(포도·와인이 한 묶음)이면 묶음 하나로 바꿔 담는다
    void LoadLots(SaveData d)
    {
        if (d.lotVersion >= 1)
        {
            grapeLots = d.grapeLots ?? new List<Batch>(); wineLots = d.wineLots ?? new List<Batch>();
            grapePick = d.grapePick; winePick = d.winePick;
        }
        else
        {
            grapeLots = new List<Batch>(); wineLots = new List<Batch>(); grapePick = winePick = 0;
            if (d.grapes > 0 && d.grapeVariety >= 0) grapeLots.Add(new Batch { variety = d.grapeVariety, year = d.year, weather = d.grapeWeather, count = d.grapes, quality = d.grapeQuality, acid = d.pickedAcid });
            if (d.wine > 0 && d.wineVariety >= 0) wineLots.Add(new Batch { variety = d.wineVariety, year = d.wineYear, weather = d.wineWeather, count = d.wine, quality = d.wineQuality, acid = d.wineAcid, yeast = d.wineYeast, temp = d.wineTemp, oak = d.wineOak });
        }
        foreach (AgingSlot a in slots)   // 숙성 칸에도 어떤 와인인지 기억시킨다
            if (a.info == null || a.info.variety < 0) a.info = new Batch { variety = Mathf.Max(0, d.wineVariety), year = d.wineYear };
        CleanLots();
    }
}
