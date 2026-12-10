using UnityEngine;
using UnityEngine.UI;

// v32: 튜토리얼. '새로 시작'을 누르면 화면 아래 안내 상자와 통통 튀는 화살표가 할 일을 하나씩 가리킨다.
// 단계마다 '다 했는지' 조건을 매 프레임 검사해서(예: 토양 분석을 했는가) 채워지면 다음 단계로 넘어간다.
// 처음 6단계(밭 고르기·심기)는 시간이 멈춘 채 진행하고, 그 뒤 수확·양조·판매 안내는 그 때가 오면 시간이 흐르는 중에 나타난다.
public partial class Village
{
    public GameObject tutorialRoot;      // 안내 상자 + 화살표 (화면 전체를 덮지만 눌림은 막지 않음)
    public Text tutorialText;
    public Button tutorialNext, tutorialSkip;
    public RectTransform tutorialArrow;  // 아래를 가리키는 세모

    const int TutorialGuided = 6, TutorialDone = 10;   // 0~6 시간 멈춤 안내, 7 수확 8 양조 9 판매, 10 끝
    int tutorialStep = -1;                              // -1 꺼짐

    bool TutorialPausing() { return tutorialStep >= 0 && tutorialStep <= TutorialGuided; }

    void StartTutorialSystem()
    {
        titlePanel.GetComponent<TitleScreen>().start.onClick.AddListener(() => tutorialStep = 0);   // 새로 시작할 때만
        tutorialNext.onClick.AddListener(() => tutorialStep++);
        tutorialSkip.onClick.AddListener(() => tutorialStep = TutorialDone);
        tutorialArrow.GetComponent<Image>().sprite = MakeArrow();
        tutorialRoot.SetActive(false);
    }

    // 아래를 가리키는 세모 그림을 코드로 그린다: 줄(y)마다 가운데에서 양쪽으로 y에 비례한 폭만큼 칠한다
    static Sprite MakeArrow()
    {
        int W = 64, H = 56;
        var px = new Color[W * H];
        for (int y = 0; y < H; y++)
        {
            float half = W / 2f * y / (H - 1);   // 아래(y=0)는 뾰족, 위는 넓게
            for (int x = 0; x < W; x++) if (Mathf.Abs(x + 0.5f - W / 2f) <= half) px[y * W + x] = Color.white;
        }
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0f));
    }

    // 0번 밭 포도가 지금 수확할 수 있는가
    bool FirstFieldRipe()
    {
        Field f = fields[0];
        return f.planted && !f.harvestedThisYear && (month == RipeMonth[f.variety] || month == RipeMonth[f.variety] + 1);
    }

    void UpdateTutorial()
    {
        if (tutorialStep < 0 || tutorialStep >= TutorialDone || titlePanel.activeSelf) { tutorialRoot.SetActive(false); return; }
        RectTransform target = null;   // 화살표가 가리킬 것
        string msg = "";
        string next = "";              // 비어 있으면 '다음' 버튼 없이 조건을 채워야 넘어감
        bool show = true;
        bool vineyardOpen = panels[0].activeSelf && current == 0;
        switch (tutorialStep)
        {
            case 0:
                msg = "<b>와이너리에 오신 것을 환영합니다!</b>\n포도를 길러 와인을 만들고 팔아 세계 최고의 와이너리를 만들어 봅시다. 안내 중에는 시간이 멈춰 있어요.";
                next = "다음"; break;
            case 1:
                msg = "먼저 <b>포도밭</b> 건물을 눌러 밭을 살펴보세요.\n(지도는 끌어서 움직이고, 휠로 확대·축소할 수 있어요)";
                target = (RectTransform)buildings[0].transform;
                if (vineyardOpen) tutorialStep++;
                break;
            case 2:
                msg = "<b>토양 분석</b>(" + SoilCost + "G)을 눌러 이 밭의 흙을 알아보세요.\n흙마다 잘 맞는 품종이 달라서, 흙을 알아야 좋은 포도를 고를 수 있어요.";
                target = vineyardOpen ? (RectTransform)soilButton.transform : (RectTransform)buildings[0].transform;
                if (fields[0].soilAnalyzed) tutorialStep++;
                break;
            case 3:
                msg = "흙과 궁합이 좋은 <b>품종</b>을 골라 심으세요 (" + PlantCost + "G, 봄에만).\n자갈 → 카베르네, 점토 → 메를로, 석회질 → 피노 누아·샤르도네, 점판암 → 리슬링, 화강암 → 시라";
                int best = 0;   // 이 밭의 흙과 궁합이 가장 좋은 품종을 가리킨다
                for (int k = 1; k < varietyButtons.Length; k++) if (SoilMatch[fields[0].soil, k] > SoilMatch[fields[0].soil, best]) best = k;
                target = vineyardOpen ? (RectTransform)varietyButtons[best].transform : (RectTransform)buildings[0].transform;
                if (fields[0].planted) tutorialStep++;
                break;
            case 4:
                msg = "잘 심었어요! 포도나무는 해마다 자라서 <b>가을에 한 번</b> 수확합니다.\n오른쪽 위 <b>일기예보</b>를 보고 서리·우박에 대비하고, 비 온 뒤 생기는 병충해도 살펴 주세요.";
                target = (RectTransform)forecastIcons[1].transform;
                next = "다음"; break;
            case 5:
                msg = "지도에는 <b>양조장</b>(와인 만들기), <b>숙성고</b>(숙성), <b>판매소</b>(판매·주문), <b>라벨 공방</b>이 있어요.\n'매물' 밭을 사서 포도밭을 늘릴 수도 있어요.";
                next = "다음"; break;
            case 6:
                msg = "<b>목표: " + ClearYears + "년차까지 12월 품평회에서 금상!</b>\n이제 시간이 흐릅니다. 수확할 때가 되면 다시 알려 드릴게요.";
                next = "시작!"; break;
            case 7:   // 수확 안내 (때가 올 때까지 숨김)
                show = FirstFieldRipe();
                msg = "<b>수확할 때예요!</b> 포도밭 창에서 당도·산도 막대를 보고, 좋은 범위(초록 띠)에 들어오면 수확하세요.";
                target = vineyardOpen ? (RectTransform)harvestButton.transform : (RectTransform)buildings[0].transform;
                if (TotalGrapes() > 0) tutorialStep++;
                break;
            case 8:
                msg = "포도를 땄어요! <b>양조장</b>에 들어가 ① 파쇄 → ② 효모 → ③ 온도 → ④ 발효 순서로 와인을 만드세요.";
                target = wineryRoot.activeSelf ? null : (RectTransform)buildings[1].transform;   // v38: 안에서는 양조장 화살표가 대신 안내
                if (TotalWine() > 0) tutorialStep++;
                break;
            case 9:
                msg = "와인 완성! <b>판매소</b>에서 시장에 팔거나, 조건이 맞는 주문에 납품하면 더 비싸게 팔 수 있어요.";
                target = shopRoot.activeSelf ? (shopCardIndex == 3 ? (RectTransform)sellButton.transform : (RectTransform)shopCounter.transform) : (RectTransform)buildings[3].transform;   // v40: 가게 안에서는 계산대
                if (stats.sold > 0 || histProfit.Count > 0) tutorialStep = TutorialDone;
                break;
        }
        tutorialRoot.SetActive(show);
        if (!show) return;
        tutorialText.text = msg;
        tutorialNext.gameObject.SetActive(next != "");
        tutorialNext.GetComponentInChildren<Text>().text = next;
        tutorialSkip.GetComponentInChildren<Text>().text = tutorialStep <= TutorialGuided ? "건너뛰기" : "닫기";
        // 화살표: 가리킬 것의 위쪽 가운데에 두고, 위아래로 통통 튄다
        bool arrow = target != null && target.gameObject.activeInHierarchy;
        tutorialArrow.gameObject.SetActive(arrow);
        if (arrow)
        {
            Vector3 top = target.TransformPoint(new Vector3(target.rect.center.x, target.rect.yMax, 0f));
            float bounce = 10f + 12f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f));
            tutorialArrow.position = top + Vector3.up * bounce * tutorialRoot.transform.lossyScale.y;
        }
    }
}
