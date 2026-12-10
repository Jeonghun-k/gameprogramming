using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// v34: 도움말 툴팁. 버튼이나 그림 위에 마우스를 0.4초 올려 두면 설명 상자가 마우스 옆에 뜬다.
// 원리: '물건 → 설명을 만드는 함수' 사전을 만들어 두고, 매 프레임 마우스 아래 UI를 찾아(Raycast)
//       사전에 있는 물건이면 그 함수를 불러 설명을 쓴다. 함수라서 '지금 이 밭의 흙과 궁합'처럼 상황에 따라 바뀌는 설명도 된다.
public partial class Village
{
    public RectTransform tipBox;
    public Text tipText;

    Dictionary<GameObject, System.Func<string>> tips = new Dictionary<GameObject, System.Func<string>>();
    GameObject tipTarget;   // 지금 마우스가 올라가 있는 물건
    float tipTimer;         // 올려 둔 시간
    const float TipDelay = 0.4f;
    static readonly string[] CureInfo = { "잎 앞면에 노란 기름 반점, 뒷면에 흰 솜털이 생기는 병에", "잎과 송이에 흰 가루가 덮이는 병에", "습한 날 송이에 회색 곰팡이가 피는 병에", "송이에 구멍이 나고 애벌레가 보일 때" };
    static readonly string[] BarrelInfo = { "금방(2달) 절정 · 깔끔한 맛 · 보너스 작음", "5달에 절정 · 바닐라 향 · 보너스 중간", "9달에 절정 · 오래 기다려야 하지만 보너스 최고" };
    static readonly string[] BuildingInfo = { "포도밭: 토양 분석, 품종 심기, 병충해 치료, 수확", "양조장: 효모와 발효 온도를 골라 포도로 와인을 만든다", "숙성고: 오크통에 와인을 묵혀 품질을 올린다 (절정을 지나면 떨어짐)", "판매소: 시장에 팔거나 주문에 납품, 병 디자인", "라벨 공방: 나만의 라벨을 만들어 판매가를 올린다" };

    void Tip(Component c, System.Func<string> f) { if (c != null) tips[c.gameObject] = f; }
    void Tip(Component c, string s) { Tip(c, () => s); }

    void StartTooltips()
    {
        for (int i = 0; i < buildings.Length; i++) { int k = i; Tip(buildings[i], BuildingInfo[k]); }
        for (int i = 0; i < plotButtons.Length; i++) { int k = i + 1; Tip(plotButtons[i], () => fields[k].owned ? PlotNames[k] + " · 내 밭 (누르면 포도밭 창)" : PlotNames[k] + " · 매물 " + fields[k].price + "G\n지역 " + RegionNames[PlotRegion[k]] + " (지역마다 날씨 효과가 다름)"); }
        Tip(soilButton, "흙 종류와 배수·비옥도·석회질·pH를 알아낸다 (" + SoilCost + "G)\n흙과 품종의 궁합이 포도 품질을 크게 좌우한다");
        for (int i = 0; i < varietyButtons.Length; i++)
        {
            int k = i;
            Tip(varietyButtons[i], () => "<b>" + Varieties[k] + "</b> · 심는 값 " + PlantCost + "G (봄에만)\n수확 " + RipeText(k) + " · " + HarvestAmount[k] + "송이 · 1병 " + WinePrice[k] + "G\n"
                + (soilAnalyzed ? "이 밭 흙(" + SoilNames[soil] + ")과 궁합: " + MatchWord(SoilMatch[soil, k]) : "토양 분석을 하면 이 밭과의 궁합이 보인다"));
        }
        Tip(harvestButton, "포도를 딴다. 당도·산도 막대가 초록 띠(좋은 범위) 안이면 각각 품질 +5\n늦으면 당도↑ 산도↓, 수확 기간이 지나면 포도가 사라진다");
        for (int i = 0; i < cureButtons.Length; i++) { int k = i; Tip(cureButtons[i], CureNames[k] + " (" + CureCost + "G): " + CureInfo[k] + "\n틀리면 돈만 들고 병은 그대로"); }
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            Tip(yeastButtons[i], YeastNames[k] + ": " + YeastInfo[k] + (k == 2 ? "\n밭에 사는 야생 효모. 복합미가 좋지만 발효가 멈출 수 있다" : k == 1 ? "\n과일 향을 살리는 효모. 청포도와 잘 맞는다" : "\n가장 안전한 기본 효모"));
            Tip(tempButtons[i], TempNames[k] + ": " + TempInfo[k] + "\n낮으면 향이 살고(청포도), 높으면 색·타닌이 우러난다(적포도)");
            Tip(barrelButtons[i], BarrelNames[k] + ": " + BarrelInfo[k]);
            Tip(orderButtons[i], () => "병 수·최소 품질을 채우면 납품 (시장보다 비쌈)\n병 취향(모양·유리 색)이 하나 맞을 때마다 +15%");
            Tip(shapeButtons[i], "병 모양. 레스토랑은 부르고뉴, 수출상은 알자스, 수집가는 보르도를 좋아하는 편");
        }
        for (int i = 0; i < glassButtons.Length; i++) Tip(glassButtons[i], GlassNames[i] + " 유리. 마트는 투명, 수집가는 검정·갈색, 수출상은 파랑을 좋아하는 편");
        Tip(makeWineButton, "가진 포도로 와인을 만든다. 와인 품질 = 포도 품질 + 효모 점수 + 온도 점수");
        Tip(ageButton, "와인을 통에 넣어 숙성. 숙성 중에는 팔 수 없다");
        Tip(takeOutButton, "숙성을 끝내고 꺼낸다. 절정 달에 꺼내면 보너스 최고");
        Tip(sellButton, () => "가진 와인을 모두 시장에 판다\n1병 값 = 품종 기본값 × 품질 ÷ 50 × 명성 배율" + (LabelRate() > 1f ? " × 라벨 배율" : ""));
        Tip(fireButton, "다음 달 봄 서리를 막는다 (" + FireCost + "G). 예보에 서리가 보이면 사 두자");
        Tip(netButton, "우박 피해를 계속 막는 그물 (" + NetCost + "G, 한 번만 사면 됨)");
        Tip(designButton, "병 모양·유리 색·라벨을 고른다. 손님 취향과 맞으면 납품가가 오른다");
        Tip(enterButton, "와인 1병을 출품한다. 심사위원 3명(산도파·타닌파·향파)의 평균 93↑ 금상");
        Tip(weatherIcon, "이번 달 날씨. 맑음·폭염은 당도↑, 비는 병충해 위험, 서리·우박은 피해");
        for (int i = 0; i < forecastIcons.Length; i++) Tip(forecastIcons[i], "앞으로의 날씨 예보. 먼 달일수록 틀릴 확률이 높다");
        Tip(achieveButton, "업적 목록. 처음 달성하면 20G");
        Tip(bookButton, "와인 도감. 품종마다 최고 기록이 남는다");
        Tip(soundButton, "소리 켜기·끄기 (음량은 메뉴 → 설정)");
        Tip(statsButton, "해마다 순이익·명성·최고 품질 그래프");
        Tip(menuButton, "저장·설정·타이틀로 (ESC 키도 같음)");
        for (int i = 0; i < emblemButtons.Length; i++)
        {
            int k = i - 1;
            Tip(emblemButtons[i], () => k < 0 ? "문양 없음" : EmblemNames[k] + LikedBy(k));
        }
        Tip(frameButtons[0], "테두리 없음"); for (int i = 1; i < 4; i++) Tip(frameButtons[i], FrameNames[i] + " 테두리. 문양과 함께 넣으면 디자인 점수 +20");
        for (int i = 0; i < 6; i++) { Tip(textColorButtons[i], TextColorNames[i] + " 글자. 바탕과 밝기 차이가 클수록 점수↑"); Tip(bgButtons[i + 6], BgColorNames[i] + " 단색 바탕"); Tip(bgButtons[i], LabelNames[i] + " 그림 바탕"); }
        Tip(printButton, "지금 라벨을 보관함에 인쇄한다 (" + PrintCost + "G, 최대 " + MaxLabels + "개)");
        Tip(applyButton, "고른 보관함 라벨을 병에 붙인다. 디자인 점수 ÷ 10 % 만큼 시장 판매가↑");
        tipBox.gameObject.SetActive(false);
    }

    static string MatchWord(int m) { return m >= 30 ? "<color=#8BE08B>최고 (+" + m + ")</color>" : m > 0 ? "좋음 (+" + m + ")" : m == 0 ? "보통" : "<color=#FF9090>나쁨 (" + m + ")</color>"; }

    static string LikedBy(int emblem)
    {
        string s = "";
        for (int v = 0; v < EmblemLikes.Length; v++) if (System.Array.IndexOf(EmblemLikes[v], emblem) >= 0) s += (s == "" ? "" : ", ") + Varieties[v];
        return s == "" ? (emblem == 0 ? "\n어느 품종에나 무난 (궁합 +10)" : "") : "\n어울리는 품종: " + s + " (궁합 +20)";
    }

    // 마우스 아래 UI 중 설명이 있는 것을 찾는다 (자식을 가리켜도 부모 버튼의 설명이 나오게 위로 올라가며 찾음)
    GameObject FindTipTarget()
    {
        if (Mouse.current == null || EventSystem.current == null) return null;
        var data = new PointerEventData(EventSystem.current) { position = Mouse.current.position.ReadValue() };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, hits);
        if (hits.Count == 0) return null;
        for (Transform t = hits[0].gameObject.transform; t != null; t = t.parent)
            if (tips.ContainsKey(t.gameObject)) return t.gameObject;
        return null;
    }

    void UpdateTooltip()
    {
        GameObject target = FindTipTarget();
        if (target != tipTarget) { tipTarget = target; tipTimer = 0f; }
        tipTimer += Time.unscaledDeltaTime;
        bool show = tipTarget != null && tipTimer >= TipDelay;
        tipBox.gameObject.SetActive(show);
        if (!show) return;
        tipText.text = tips[tipTarget]();
        tipBox.sizeDelta = new Vector2(tipBox.sizeDelta.x, tipText.preferredHeight + 28);   // 글 길이에 맞춰 상자 높이
        // 마우스 오른쪽 아래에 두되, 화면 밖으로 나가면 반대쪽으로
        Vector2 mouse = Mouse.current.position.ReadValue();
        float scale = tipBox.lossyScale.x;
        bool flipX = mouse.x + (tipBox.sizeDelta.x + 30) * scale > Screen.width;
        bool flipY = mouse.y - (tipBox.sizeDelta.y + 30) * scale < 0;
        tipBox.pivot = new Vector2(flipX ? 1f : 0f, flipY ? 0f : 1f);
        tipBox.position = mouse + new Vector2(flipX ? -18 : 18, flipY ? 18 : -22) * scale;
    }
}
