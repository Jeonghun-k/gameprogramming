using UnityEngine;
using UnityEngine.UI;

// v36: 수확·숙성 알림 아이콘. 지도 위에서 바로 누른다.
// - 수확 기간이 된 밭 위에 포도 말풍선이 통통 튄다. 누르면 창을 열지 않고 바로 수확.
//   당도·산도가 둘 다 좋은 범위면 금색 테두리로 커졌다 작아졌다 하며 '지금이 최적'을 알린다.
// - 숙성 중인 와인이 절정 달이 되면 숙성고 위에 와인병 말풍선이 뜬다. 누르면 바로 꺼낸다. 절정이 지나면 빨갛게 깜빡인다.
//   (v37: 숙성 칸이 여러 개면 절정인 칸 수를 배지로 보여 주고, 누르면 절정인 칸을 모두 꺼낸다)
// 아이콘은 건물(밭)의 자식이라 지도를 끌거나 확대하면 함께 움직인다.
public partial class Village
{
    Button[] harvestIcons = new Button[9];   // 밭 9칸마다 하나 (0번 = 포도밭 건물)
    Image[] harvestRings = new Image[9];
    Button cellarIcon;
    Image cellarRing, cellarBottle;
    Text cellarBadge;   // v37: 절정인 칸 수

    void StartAlerts()
    {
        Sprite circle = MakeCircle();
        for (int i = 0; i < 9; i++)
        {
            int k = i;
            RectTransform owner = (RectTransform)(i == 0 ? buildings[0].transform : plotButtons[i - 1].transform);
            harvestIcons[i] = MakeIcon(owner, circle, emblemArt[0], out harvestRings[i], out _);
            harvestIcons[i].onClick.AddListener(() => HarvestFromIcon(k));
            Tip(harvestIcons[i], () => HarvestTip(k));
        }
        cellarIcon = MakeIcon((RectTransform)buildings[2].transform, circle, bottleArt[0], out cellarRing, out cellarBottle);
        cellarIcon.onClick.AddListener(() =>
        {
            if (MapView.Dragged) return;
            int keep = slot;
            for (slot = 0; slot < slotCount; slot++)
                if (SlotReady(slots[slot]))
                {
                    effectAt = cellarIcon.transform.position + Vector3.up * 50f * slot * cellarIcon.transform.lossyScale.y;   // v35 효과가 아이콘 자리에서 나게 (칸마다 조금씩 위로)
                    TakeOut();
                }
            slot = keep;
            effectAt = null;
        });
        Tip(cellarIcon, () =>
        {
            string s = "";
            for (int i = 0; i < slotCount; i++)
            {
                AgingSlot a = slots[i];
                if (!SlotReady(a)) continue;
                s += (i + 1) + "번 칸 · " + BarrelNames[a.barrel] + " " + (a.info != null && a.info.variety >= 0 ? Varieties[a.info.variety] + " " : "") + a.wine + "병 " + a.months + "달째 · " + (a.months == BarrelPeak[a.barrel] ? "절정!" : "<color=#FF9A8A>절정 지남</color>")
                   + "  품질 " + Mathf.RoundToInt(a.quality) + " → " + Mathf.RoundToInt(Mathf.Clamp(a.quality + AgingBonus(a.barrel, a.months), 0, 100)) + "\n";
            }
            return s + "누르면 절정인 칸을 모두 꺼냅니다";
        });
        var badge = new GameObject("Badge", typeof(RectTransform), typeof(Image));   // 오른쪽 위 빨간 동그라미 숫자
        badge.transform.SetParent(cellarIcon.transform, false);
        ((RectTransform)badge.transform).anchoredPosition = new Vector2(36, 36); ((RectTransform)badge.transform).sizeDelta = new Vector2(40, 40);
        badge.GetComponent<Image>().sprite = circle; badge.GetComponent<Image>().color = new Color(0.85f, 0.15f, 0.15f); badge.GetComponent<Image>().raycastTarget = false;
        var bt = new GameObject("Text", typeof(RectTransform), typeof(Text));
        bt.transform.SetParent(badge.transform, false);
        cellarBadge = bt.GetComponent<Text>();
        cellarBadge.font = hudText.font; cellarBadge.fontSize = 26; cellarBadge.fontStyle = FontStyle.Bold; cellarBadge.color = Color.white;
        cellarBadge.alignment = TextAnchor.MiddleCenter; cellarBadge.raycastTarget = false; ((RectTransform)bt.transform).sizeDelta = new Vector2(40, 40);
    }

    // 원 그림을 코드로 그린다 (가운데에서의 거리가 반지름보다 작으면 칠함, 가장자리는 1픽셀 부드럽게)
    static Sprite MakeCircle()
    {
        int N = 128;
        var px = new Color[N * N];
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(N / 2f, N / 2f));
                px[y * N + x] = new Color(1, 1, 1, Mathf.Clamp01(N / 2f - d));
            }
        var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f));
    }

    // 말풍선 아이콘: 테두리 원(ring) 위에 흰 원, 그 위에 그림
    Button MakeIcon(RectTransform owner, Sprite circle, Sprite art, out Image ring, out Image artImage)
    {
        var go = new GameObject("AlertIcon", typeof(RectTransform), typeof(Image), typeof(Button));
        var r = (RectTransform)go.transform;
        r.SetParent(owner, false);
        r.sizeDelta = new Vector2(96, 96);
        ring = go.GetComponent<Image>();
        ring.sprite = circle;
        var inner = new GameObject("Inner", typeof(RectTransform), typeof(Image));
        inner.transform.SetParent(r, false);
        ((RectTransform)inner.transform).sizeDelta = new Vector2(80, 80);
        inner.GetComponent<Image>().sprite = circle;
        inner.GetComponent<Image>().raycastTarget = false;
        var a = new GameObject("Art", typeof(RectTransform), typeof(Image));
        a.transform.SetParent(r, false);
        ((RectTransform)a.transform).sizeDelta = new Vector2(62, 62);
        artImage = a.GetComponent<Image>();
        artImage.sprite = art; artImage.preserveAspect = true; artImage.raycastTarget = false;
        go.SetActive(false);
        return go.GetComponent<Button>();
    }

    bool FieldRipe(int k)
    {
        Field f = fields[k];
        return f.owned && f.planted && !f.harvestedThisYear && (month == RipeMonth[f.variety] || month == RipeMonth[f.variety] + 1);
    }

    bool FieldPerfect(int k)
    {
        Field f = fields[k];
        return f.sugar >= SugarMin[f.variety] && f.sugar <= SugarMax[f.variety] && f.acid >= AcidMin[f.variety] && f.acid <= AcidMax[f.variety];
    }

    string HarvestTip(int k)
    {
        Field f = fields[k];
        if (!FieldRipe(k)) return "";
        return (k + 1) + "번 밭 · " + Varieties[f.variety] + (FieldPerfect(k) ? "  <color=#FFD54A>지금이 최적!</color>" : "")
            + "\n당도 " + f.sugar.ToString("0.0") + " Brix (좋음 " + SugarMin[f.variety] + "~" + SugarMax[f.variety] + ")\n산도 " + f.acid.ToString("0.0") + " g/L (좋음 " + AcidMin[f.variety] + "~" + AcidMax[f.variety] + ")\n누르면 바로 수확합니다";
    }

    void HarvestFromIcon(int k)
    {
        if (MapView.Dragged || !FieldRipe(k)) return;
        current = k;                                   // 그 밭을 고르고 원래 수확 코드를 그대로 쓴다
        effectAt = harvestIcons[k].transform.position;
        DoHarvest();
        effectAt = null;
    }

    void UpdateAlerts()
    {
        float t = Time.unscaledTime;
        for (int k = 0; k < 9; k++)
        {
            bool show = FieldRipe(k);
            harvestIcons[k].gameObject.SetActive(show);
            if (!show) continue;
            bool perfect = FieldPerfect(k);
            Place(harvestIcons[k], k * 0.7f);
            harvestRings[k].color = perfect ? new Color(1f, 0.8f, 0.2f) : new Color(0.45f, 0.25f, 0.45f);
            harvestIcons[k].transform.localScale = Vector3.one * (perfect ? 1.1f + 0.1f * Mathf.Sin(t * 6f) : 1f);   // 최적이면 두근두근
        }
        int ready = 0; bool late = false;
        for (int i = 0; i < slotCount; i++) if (SlotReady(slots[i])) { ready++; if (slots[i].months > BarrelPeak[slots[i].barrel]) late = true; }
        cellarIcon.gameObject.SetActive(ready > 0);
        if (ready > 0)
        {
            Place(cellarIcon, 0f);
            cellarBottle.sprite = bottleArt[bottleShape * 5 + glassColor];
            cellarBadge.transform.parent.gameObject.SetActive(ready > 1);
            cellarBadge.text = ready.ToString();
            cellarRing.color = late ? Color.Lerp(new Color(0.9f, 0.15f, 0.1f), Color.white, Mathf.PingPong(t * 3f, 1f)) : new Color(1f, 0.8f, 0.2f);   // 늦으면 빨강↔흰색 깜빡
        }
    }

    static bool SlotReady(AgingSlot a) { return a.wine > 0 && a.months >= BarrelPeak[a.barrel]; }   // v37: 절정이 된 칸

    // 주인(건물·밭) 그림의 위쪽 가운데에서 위아래로 통통 튀게
    static void Place(Button icon, float phase)
    {
        var owner = (RectTransform)icon.transform.parent;
        float bounce = 12f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 3f + phase));
        ((RectTransform)icon.transform).anchoredPosition = new Vector2(owner.rect.center.x, owner.rect.yMax + 30f + bounce);
    }
}
