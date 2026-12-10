using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// v41: UI 스킨. 단색 네모였던 창·버튼·카드를 '포도원 테마'로 한 번에 바꾼다.
// 1) 둥근 사각형·리본·점선 그림을 코드로 그리고 9-slice(모서리는 그대로, 가운데만 늘림)로 쓴다. 그래서 크기가 다른 모든 UI에 그림 하나면 된다.
// 2) 게임이 시작될 때 캔버스의 모든 Image를 훑어서 '그림이 없는 단색 네모'만 골라 종류별로 옷을 입힌다.
//    버튼 → 둥근 판 + 아래 그림자(눌리는 버튼), 창 → 둥근 판 + 그림자 + 안쪽 금색 점선, 창 제목 → 끝이 접힌 와인색 리본, 그 밖의 판 → 둥근 판.
// 3) 버튼에 마우스를 올리면 그림자가 길어지며 떠오르고, 누르면 그림자가 짧아지며 꾹 눌린다 (ButtonPress).
// 4) 위쪽 HUD를 아이콘 알약 4개(돈·포도·와인·명성)로 나누고, 왼쪽 버튼과 주문 카드에도 아이콘과 품질 막대를 붙인다.
// 위치·크기·색은 그대로 두고 그림(sprite)과 효과만 바꾸기 때문에, 원래 게임 코드는 거의 건드리지 않는다.
public partial class Village
{
    public Sprite[] uiIcons;   // 0 금화 1 포도 2 병 3 별 4 트로피 5 책 6 그래프 7 확성기 8 톱니 9 와인잔

    Sprite roundSprite, ribbonSprite, dashSprite, pillSprite;
    Text[] hudParts;           // 돈·포도·와인·명성 글자
    Image[] orderBars, orderMarks;
    string lastHud = "";

    void StartSkin()
    {
        roundSprite = MakeRound(64, 24);
        pillSprite = MakeRound(64, 31);
        ribbonSprite = MakeRibbon();
        dashSprite = MakeDash();
        foreach (Image im in GetComponentsInChildren<Image>(true)) SkinImage(im);
        bool icons = uiIcons != null && uiIcons.Length >= 9;   // 아이콘 연결이 빠져도 나머지 스킨은 입힌다
        if (icons) MakeHudPills();
        if (icons) AddButtonIcons();
        AddOrderBars();
    }

    // 그림 없는 단색 네모만 골라 옷을 입힌다
    void SkinImage(Image im)
    {
        if (im.sprite != null && im.sprite.name != "UISprite" && im.sprite.name != "Background") return;   // 이미 그림이 있는 것(배경·건물·아이콘)은 그대로
        if (im.type == Image.Type.Filled)                                                                   // 채워지는 막대: 네모 그림으로 채우고, 둥근 바탕(BarBg)이 모양대로 잘라 준다
        {
            im.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
            if (im.transform.parent != null && im.transform.parent.name.StartsWith("BarBg") && im.transform.parent.GetComponent<Mask>() == null) im.transform.parent.gameObject.AddComponent<Mask>();
            return;
        }
        var r = im.rectTransform;
        if (r.anchorMin == Vector2.zero && r.anchorMax == Vector2.one) return;                             // 화면 전체를 덮는 막·배경
        if (r.parent != null && r.parent.name == "Graph") return;                                          // 그래프 막대
        float w = r.rect.width, h = r.rect.height;
        if (im.name == "Pin") { im.sprite = pillSprite; im.type = Image.Type.Simple; return; }            // 주문 카드 압정 → 동그라미
        if (im.name == "Bar" || im.name.StartsWith("BarBg")) { im.sprite = pillSprite; im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 64f / Mathf.Max(8f, h); return; }   // 가는 막대 → 알약 모양
        if (Mathf.Min(w, h) < 20f) return;
        bool button = im.GetComponent<Button>() != null;
        bool clear = im.color.a < 0.05f;                                                                    // 그림 위 투명 버튼(작업대·통)
        im.sprite = roundSprite; im.type = Image.Type.Sliced;
        if (im.name == "Title" && im.transform.childCount > 0 && !button) { MakeRibbonTitle(im); return; }
        if (button)
        {
            im.pixelsPerUnitMultiplier = 1.6f;   // 버튼은 모서리를 조금 작게
            if (clear) return;
            AddShadow(im.gameObject, new Vector2(0f, -5f), 0.3f);
            im.gameObject.AddComponent<ButtonPress>();
            return;
        }
        bool window = im.name == "Window" || im.name == "Card" || (w >= 300f && h >= 200f && !clear);
        if (window)
        {
            im.pixelsPerUnitMultiplier = 0.8f;
            AddShadow(im.gameObject, new Vector2(0f, -8f), 0.25f);
            var dash = new GameObject("Stitch", typeof(RectTransform), typeof(Image));   // 안쪽 금색 바느질 점선
            var dr = (RectTransform)dash.transform;
            dr.SetParent(r, false); dr.SetAsFirstSibling();
            dr.anchorMin = Vector2.zero; dr.anchorMax = Vector2.one; dr.offsetMin = new Vector2(9f, 9f); dr.offsetMax = new Vector2(-9f, -9f);
            var di = dash.GetComponent<Image>();
            di.sprite = dashSprite; di.type = Image.Type.Tiled; di.color = new Color(0.85f, 0.68f, 0.35f, 0.75f); di.raycastTarget = false;
            return;
        }
        im.pixelsPerUnitMultiplier = 1.4f;
    }

    // 창 제목 띠 → 창 위쪽 테두리에 걸친 리본
    void MakeRibbonTitle(Image im)
    {
        var r = im.rectTransform;
        im.sprite = ribbonSprite; im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 1f;
        r.sizeDelta = new Vector2(Mathf.Min(r.sizeDelta.x, 620f), 62f);
        r.anchoredPosition += new Vector2(0f, 26f);
        AddShadow(im.gameObject, new Vector2(0f, -4f), 0.35f);
        foreach (Transform c in r)
        {
            var t = c.GetComponent<Text>();
            if (t != null) { ((RectTransform)c).anchoredPosition = new Vector2(0f, 2f); t.alignment = TextAnchor.MiddleCenter; t.fontSize = Mathf.Min(t.fontSize, 32); }
            else ((RectTransform)c).anchoredPosition -= new Vector2(0f, 26f);   // 닫기 버튼 등은 원래 자리에 남긴다
        }
    }

    static void AddShadow(GameObject go, Vector2 d, float a)
    {
        var s = go.GetComponent<Shadow>();
        if (s == null) s = go.AddComponent<Shadow>();
        s.effectColor = new Color(0.25f, 0.13f, 0.06f, a); s.effectDistance = d;
    }

    // 위쪽 HUD → 아이콘 알약 4개
    void MakeHudPills()
    {
        var hud = transform.Find("HUD").GetComponent<Image>();
        hud.color = new Color(0, 0, 0, 0);
        hudText.enabled = false;
        hudParts = new Text[4];
        float[] widths = { 270, 200, 190, 300 };   // 돈 칸은 큰 금액(천만 G 이상)도 들어가게 넓게
        float x = -(widths[0] + widths[1] + widths[2] + widths[3] + 36f) / 2f;
        int[] icon = { 0, 1, 2, 3 };
        for (int i = 0; i < 4; i++)
        {
            var pill = new GameObject("Pill" + i, typeof(RectTransform), typeof(Image));
            var pr = (RectTransform)pill.transform;
            pr.SetParent(hud.transform, false);
            pr.sizeDelta = new Vector2(widths[i], 52f); pr.anchoredPosition = new Vector2(x + widths[i] / 2f, 0f);
            x += widths[i] + 12f;
            var pi = pill.GetComponent<Image>();
            pi.sprite = pillSprite; pi.type = Image.Type.Sliced; pi.color = new Color(1f, 0.97f, 0.91f); pi.raycastTarget = false;
            AddShadow(pill, new Vector2(0f, -4f), 0.3f);
            if (i == 1 || i == 2) { bool g = i == 1; pi.raycastTarget = true; pill.AddComponent<Button>().onClick.AddListener(() => OpenShelf(g)); Tip(pill.transform, () => g ? "포도 바구니 열기 (품종별 포도)" : "와인 선반 열기 (품종·빈티지별 와인)"); }   // v42
            var ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            var ir = (RectTransform)ic.transform; ir.SetParent(pr, false);
            ir.anchorMin = ir.anchorMax = new Vector2(0f, 0.5f); ir.sizeDelta = new Vector2(50f, 50f); ir.anchoredPosition = new Vector2(30f, 2f);
            ic.GetComponent<Image>().sprite = uiIcons[icon[i]]; ic.GetComponent<Image>().preserveAspect = true; ic.GetComponent<Image>().raycastTarget = false;
            var tg = new GameObject("Text", typeof(RectTransform), typeof(Text));
            var tr = (RectTransform)tg.transform; tr.SetParent(pr, false);
            tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(58f, 0f); tr.offsetMax = new Vector2(-10f, 0f);
            var t = tg.GetComponent<Text>();
            t.font = hudText.font; t.fontSize = 28; t.color = new Color(0.29f, 0.18f, 0.12f); t.alignment = TextAnchor.MiddleLeft; t.raycastTarget = false; t.supportRichText = true;
            hudParts[i] = t;
        }
    }

    // 왼쪽 세로 버튼에 아이콘
    void AddButtonIcons()
    {
        string[] names = { "AchieveButton", "BookButton", "StatsButton", "SoundButton", "MenuButton" };
        int[] icon = { 4, 5, 6, 7, 8 };
        for (int i = 0; i < names.Length; i++)
        {
            var b = transform.Find(names[i]);
            if (b == null) continue;
            var ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            var ir = (RectTransform)ic.transform; ir.SetParent(b, false);
            ir.anchorMin = ir.anchorMax = new Vector2(0f, 0.5f); ir.sizeDelta = new Vector2(40f, 40f); ir.anchoredPosition = new Vector2(26f, 0f);
            ic.GetComponent<Image>().sprite = uiIcons[icon[i]]; ic.GetComponent<Image>().preserveAspect = true; ic.GetComponent<Image>().raycastTarget = false;
            var t = b.GetComponentInChildren<Text>();
            ((RectTransform)t.transform).anchoredPosition = new Vector2(18f, 0f);
        }
    }

    // 주문 카드에 '내 와인 품질' 막대 + 손님이 원하는 기준선
    void AddOrderBars()
    {
        orderBars = new Image[3]; orderMarks = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            Transform card = orderTexts[i].transform.parent;
            var bg = new GameObject("QualityBar", typeof(RectTransform), typeof(Image));
            var br = (RectTransform)bg.transform; br.SetParent(card, false); br.sizeDelta = new Vector2(220f, 12f); br.anchoredPosition = new Vector2(0f, -46f);
            var bi = bg.GetComponent<Image>(); bi.sprite = pillSprite; bi.type = Image.Type.Sliced; bi.pixelsPerUnitMultiplier = 5f; bi.color = new Color(0.92f, 0.88f, 0.8f); bi.raycastTarget = false;
            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            var fr = (RectTransform)fill.transform; fr.SetParent(br, false); fr.anchorMin = Vector2.zero; fr.anchorMax = new Vector2(0f, 1f); fr.pivot = new Vector2(0f, 0.5f); fr.offsetMin = fr.offsetMax = Vector2.zero;
            var fi = fill.GetComponent<Image>(); fi.sprite = pillSprite; fi.type = Image.Type.Sliced; fi.pixelsPerUnitMultiplier = 5f; fi.raycastTarget = false;
            var mark = new GameObject("Need", typeof(RectTransform), typeof(Image));
            var mr = (RectTransform)mark.transform; mr.SetParent(br, false); mr.anchorMin = mr.anchorMax = new Vector2(0f, 0.5f); mr.sizeDelta = new Vector2(4f, 22f);
            mark.GetComponent<Image>().color = new Color(0.56f, 0.18f, 0.35f); mark.GetComponent<Image>().raycastTarget = false;
            orderBars[i] = fi; orderMarks[i] = mark.GetComponent<Image>();
        }
    }

    void UpdateSkin()
    {
        // HUD: 값이 바뀔 때만 글자를 다시 만든다
        if (hudParts == null) { hudText.enabled = true; return; }   // 아이콘 HUD를 못 만들었으면 원래 글자 HUD를 쓴다
        string key = money + "|" + TotalGrapes() + "|" + TotalWine() + "|" + reputation;   // v42: 모든 묶음의 합
        if (key != lastHud)
        {
            lastHud = key;
            hudParts[0].text = money + "G";
            hudParts[1].text = TotalGrapes() + "송이";
            hudParts[2].text = TotalWine() + "병";
            int stars = Mathf.Clamp(reputation / 20, 0, 5);
            hudParts[3].text = "<color=#D9A520>" + new string('★', stars) + "</color><color=#CFC3AE>" + new string('★', 5 - stars) + "</color> " + reputation;
        }
        for (int i = 0; i < 3; i++)
        {
            orderBars[i].transform.parent.gameObject.SetActive(!orderDone[i]);
            int lot = DeliverLot(i);   // v42: 납품할 묶음의 품질, 없으면 가진 것 중 최고 품질
            float q = lot >= 0 ? wineLots[lot].quality : BestWineQuality();
            orderBars[i].rectTransform.anchorMax = new Vector2(Mathf.Clamp01(q / 100f), 1f);
            orderBars[i].color = q >= orderMinQuality[i] ? new Color(0.5f, 0.7f, 0.37f) : new Color(0.85f, 0.45f, 0.4f);
            orderMarks[i].rectTransform.anchoredPosition = new Vector2(220f * orderMinQuality[i] / 100f, 0f);
        }
    }

    // ---- 코드로 그리는 그림 ----

    // 둥근 사각형 (가장자리는 부드럽게)
    static Sprite MakeRound(int size, float radius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false); tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, radius, size - radius), cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(radius - d + 0.5f)));
            }
        tex.Apply();
        float b = radius + 2f;
        return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
    }

    // 리본: 가운데는 판, 양 끝은 V자로 파인 꼬리, 아래쪽은 살짝 짙은 띠
    static Sprite MakeRibbon()
    {
        int w = 128, h = 64, notch = 16;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false); tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float edge = Mathf.Abs(y + 0.5f - h / 2f) / (h / 2f);          // 0 가운데 ~ 1 위아래
                float cut = notch * (1f - edge);                                  // 끝에서 파인 깊이
                float dx = Mathf.Min(x + 0.5f, w - x - 0.5f);
                float a = Mathf.Clamp01(dx - cut + 0.5f);
                float shade = y < 8 ? 0.8f : 1f;                                  // 아래쪽 짙은 띠
                tex.SetPixel(x, y, new Color(shade, shade, shade, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect, new Vector4(30, 10, 30, 10));
    }

    // 둥근 점선 테두리 (가운데는 비어 있음). Tiled로 쓰면 가장자리 점선이 반복된다
    static Sprite MakeDash()
    {
        int s = 64; float r = 18f, line = 2.2f;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false); tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, r, s - r), cy = Mathf.Clamp(y + 0.5f, r, s - r);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                float ring = Mathf.Clamp01(line / 2f - Mathf.Abs(d - (r - 2f)) + 0.5f);
                bool gap = (x > 24 && x < 40 && (x / 4) % 2 == 1) || (y > 24 && y < 40 && (y / 4) % 2 == 1);   // 곧은 부분만 끊어서 점선
                tex.SetPixel(x, y, new Color(1, 1, 1, gap ? 0f : ring));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect, new Vector4(24, 24, 24, 24));
    }
}

// 버튼 반응: 올리면 그림자가 길어져 떠오르고, 누르면 그림자가 짧아지고 글자가 내려가 꾹 눌린다
public class ButtonPress : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    Shadow shadow; Button button;
    bool over, down;
    float lastLift;   // 지금 글자를 올리거나 내린 양 (다음에 그만큼 되돌린다)


    public void OnPointerEnter(PointerEventData e) { over = true; Apply(); }
    public void OnPointerExit(PointerEventData e) { over = false; down = false; Apply(); }
    public void OnPointerDown(PointerEventData e) { down = true; Apply(); }
    public void OnPointerUp(PointerEventData e) { down = false; Apply(); }
    void OnDisable() { over = down = false; Apply(); }

    void Apply()
    {
        if (shadow == null) { shadow = GetComponent<Shadow>(); button = GetComponent<Button>(); }   // 꺼진 창 안의 버튼도 있어서 처음 쓸 때 찾는다
        bool live = button == null || button.interactable;
        float lift = !live ? 0f : down ? -3f : over ? 2f : 0f;            // 글자가 움직이는 양
        if (shadow != null) shadow.effectDistance = new Vector2(0f, !live ? -3f : down ? -2f : over ? -7f : -5f);
        foreach (Transform c in transform) ((RectTransform)c).anchoredPosition += Vector2.up * (lift - lastLift);
        lastLift = lift;
    }
}

