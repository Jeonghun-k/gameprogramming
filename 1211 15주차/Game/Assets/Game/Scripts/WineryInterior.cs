using UnityEngine;
using UnityEngine.UI;

// v38: 양조장 내부 화면. 양조장 건물을 누르면 화면이 어두워졌다 밝아지며 양조장 안(힉스필드 배경)으로 들어간다.
// 그림 속 작업대 4곳을 차례로 누른다: ① 파쇄기(포도 으깨기) → ② 효모 선반 → ③ 온도 조절판 → ④ 발효 탱크(3초 동안 거품이 오르며 발효).
// 품질 계산은 원래 양조 코드(MakeWine)를 그대로 쓰고, 바뀐 것은 화면과 조작 순서다.
// 화면 전환: 검은 막의 투명도를 0 → 1(어두워짐) 사이에 화면을 바꾸고 1 → 0(밝아짐). 들어갈 때는 내부 그림이 살짝 큰 상태에서 제자리로 줄어든다(확대해서 들어가는 느낌).
public partial class Village
{
    public GameObject wineryRoot;          // 내부 화면 전체
    public RectTransform wineryScene;      // 확대 연출을 줄 배경 + 작업대
    public Image wineryFade;               // 화면 전환용 검은 막
    public Button wineryBack;
    public Button[] winerySpots;           // 0 파쇄기 1 효모 선반 2 온도 조절판 3 발효 탱크 (그림 위 투명 버튼)
    public Text[] winerySpotLabels;
    public GameObject[] wineryCards;       // 작업대마다 뜨는 카드
    public Button crushButton, fermentButton;
    public Button[] inYeastButtons, inTempButtons;
    public Text crushText, fermentText, wineryStatus, wineryCardTitle;
    public Image fermentBar;
    public RectTransform wineryArrow;

    static readonly string[] SpotNames = { "파쇄기", "효모 선반", "온도 조절판", "발효 탱크" };
    const float FermentSeconds = 3f;
    bool crushed, yeastPicked, tempPicked;
    float fermentTimer = -1f, bubbleTimer;   // fermentTimer < 0 이면 발효 중이 아님
    float transTimer = -1f; bool transEnter;
    GameObject transRoot;                  // v39: 들어가거나 나올 내부 화면 (양조장 또는 숙성고)
    int wineryCard = -1;
    GameObject weatherBox, guardBox;

    void StartWinery()
    {
        weatherBox = transform.Find("Weather").gameObject;
        guardBox = transform.Find("Guard").gameObject;
        wineryBack.onClick.AddListener(ExitWinery);
        for (int i = 0; i < 4; i++)
        {
            int k = i;
            winerySpots[i].onClick.AddListener(() => wineryCard = wineryCard == k ? -1 : k);
            Tip(winerySpots[i], () => (k + 1) + ". " + SpotNames[k] + (k == CurrentBrewStep() ? "  <color=#FFD54A>← 지금 할 차례</color>" : ""));
        }
        crushButton.onClick.AddListener(Crush);
        fermentButton.onClick.AddListener(() => { if (crushed && fermentTimer < 0f) fermentTimer = 0f; });
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            inYeastButtons[i].onClick.AddListener(() => { yeast = k; yeastPicked = true; if (crushed && !tempPicked) wineryCard = 2; });
            inYeastButtons[i].GetComponentInChildren<Text>().text = "<b>" + YeastNames[i] + "</b>\n<size=20>" + YeastInfo[i] + "</size>";
            inTempButtons[i].onClick.AddListener(() => { temp = k; tempPicked = true; if (crushed) wineryCard = 3; });
            inTempButtons[i].GetComponentInChildren<Text>().text = "<b>" + TempNames[i] + "</b>\n<size=20>" + TempInfo[i] + "</size>";
        }
        wineryRoot.SetActive(false);
        wineryFade.gameObject.SetActive(false);
        wineryArrow.GetComponent<Image>().sprite = MakeArrow();
        fermentBar.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);   // 막대는 네모난 흰 그림을 채운다
    }

    void EnterWinery()
    {
        if (MapView.Dragged || transTimer >= 0f) return;
        transTimer = 0f; transEnter = true; transRoot = wineryRoot;
        wineryCard = -1;
    }

    // v39: 양조장·숙성고 공통으로 지금 들어가 있는 내부 화면에서 나온다
    void ExitWinery()
    {
        if (transTimer >= 0f) return;
        transTimer = 0f; transEnter = false; transRoot = wineryRoot.activeSelf ? wineryRoot : cellarRoot.activeSelf ? cellarRoot : shopRoot;
    }

    bool InInterior() { return wineryRoot.activeSelf || cellarRoot.activeSelf || shopRoot.activeSelf; }

    // 지금 할 차례 (0~3). 발효 중이면 3
    int CurrentBrewStep()
    {
        if (fermentTimer >= 0f || crushed && yeastPicked && tempPicked) return 3;
        if (!crushed) return 0;
        return !yeastPicked ? 1 : 2;
    }

    void Crush()
    {
        if (crushed || grapes < GrapesPerWine || fermentTimer >= 0f) return;
        crushed = true;
        Vector3 at = winerySpots[0].transform.position;
        GrapeBurst(at);
        FloatText("파쇄 완료! 포도 " + (grapes / GrapesPerWine * GrapesPerWine) + "송이", new Color(0.85f, 0.65f, 1f), at);
        Sound.Play("harvest");
        wineryCard = yeastPicked ? (tempPicked ? 3 : 2) : 1;   // 다음 작업대 카드를 바로 연다
    }

    void UpdateWinery()
    {
        // 화면 전환
        if (transTimer >= 0f)
        {
            transTimer += Time.unscaledDeltaTime;
            wineryFade.gameObject.SetActive(true);
            if (transTimer < 0.25f) wineryFade.color = new Color(0, 0, 0, transTimer / 0.25f);
            else
            {
                if (transRoot.activeSelf != transEnter) { transRoot.SetActive(transEnter); Open(-1); }   // 가장 어두울 때 화면을 바꾼다
                float k = Mathf.Clamp01((transTimer - 0.25f) / 0.35f);
                wineryFade.color = new Color(0, 0, 0, 1f - k);
                transRoot.transform.GetChild(0).localScale = Vector3.one * (transEnter ? 1.12f - 0.12f * k : 1f);
                if (k >= 1f) { transTimer = -1f; wineryFade.gameObject.SetActive(false); }
            }
        }
        // 발효는 밖에 나가 있어도 계속된다
        if (fermentTimer >= 0f)
        {
            fermentTimer += Time.deltaTime;
            bubbleTimer += Time.deltaTime;
            if (wineryRoot.activeSelf && bubbleTimer > 0.06f) { bubbleTimer = 0f; Bubble(); Bubble(); }
            if (fermentTimer >= FermentSeconds)
            {
                fermentTimer = -1f;
                effectAt = winerySpots[3].transform.position;
                MakeWine();
                effectAt = null;
                crushed = yeastPicked = tempPicked = false;
                wineryCard = -1;
            }
        }
        weatherBox.SetActive(!InInterior());
        guardBox.SetActive(!InInterior());
        if (!wineryRoot.activeSelf) return;

        int step = CurrentBrewStep();
        bool noGrapes = !crushed && grapes < GrapesPerWine && fermentTimer < 0f;
        for (int i = 0; i < 4; i++)
        {
            bool done = i < step || (i == 1 && yeastPicked) || (i == 2 && tempPicked);
            winerySpotLabels[i].text = (done && fermentTimer < 0f ? "<color=#8BE08B>✓</color> " : (i + 1) + ". ") + SpotNames[i];
            winerySpots[i].image.color = new Color(1f, 0.95f, 0.7f, winerySpots[i].gameObject == tipTarget || i == wineryCard ? 0.1f : 0f);   // 마우스를 올리거나 고른 작업대는 밝게
        }
        // 화살표: 지금 할 작업대 위
        bool arrow = !noGrapes && fermentTimer < 0f && wineryCard != step;
        wineryArrow.gameObject.SetActive(arrow);
        if (arrow)
        {
            var spot = (RectTransform)winerySpots[step].transform;
            wineryArrow.position = spot.TransformPoint(new Vector3(0f, spot.rect.yMax, 0f)) + Vector3.up * (8f + 12f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f))) * spot.lossyScale.y;
        }
        // 카드
        for (int i = 0; i < 4; i++) wineryCards[i].SetActive(i == wineryCard);
        wineryCardTitle.transform.parent.gameObject.SetActive(wineryCard >= 0);
        if (wineryCard >= 0) wineryCardTitle.text = (wineryCard + 1) + ". " + SpotNames[wineryCard];
        crushText.text = crushed ? "포도를 으깼습니다. 효모와 온도를 고르고 탱크에서 발효하세요."
                       : (grapes > 0 ? "으깰 포도: " + LotName(CurGrape) + " " + grapes + "송이 (품질 " + Mathf.RoundToInt(grapeQuality) + ")" + ChangeLink : "포도 없음") + "\n와인 1병 = 포도 " + GrapesPerWine + "송이 → " + grapes / GrapesPerWine + "병 분량";
        crushButton.interactable = !crushed && grapes >= GrapesPerWine && fermentTimer < 0f;
        for (int i = 0; i < 3; i++)
        {
            inYeastButtons[i].transform.localScale = Vector3.one * (yeastPicked && i == yeast ? 1.1f : 1f);
            inYeastButtons[i].image.color = yeastPicked && i == yeast ? new Color(0.75f, 0.58f, 0.15f) : new Color(0.45f, 0.35f, 0.25f);
            inTempButtons[i].transform.localScale = Vector3.one * (tempPicked && i == temp ? 1.1f : 1f);
            inTempButtons[i].image.color = tempPicked && i == temp ? new Color(0.75f, 0.58f, 0.15f) : new Color(0.45f, 0.35f, 0.25f);
        }
        if (fermentTimer >= 0f) fermentText.text = "보글보글... 발효 중 " + Mathf.RoundToInt(fermentTimer / FermentSeconds * 100f) + "%";
        else if (!crushed) fermentText.text = "먼저 파쇄기에서 포도를 으깨세요.";
        else fermentText.text = "예상 와인 품질 " + Mathf.RoundToInt(Mathf.Clamp(grapeQuality + YeastScore() + TempScore(), 0, 100)) + "  (포도 " + Mathf.RoundToInt(grapeQuality) + " + 효모 " + Signed(YeastScore()) + " + 온도 " + Signed(TempScore()) + ")"
                                + (yeastPicked && tempPicked ? "" : "\n<color=#B03030>효모·온도를 아직 안 골랐어요 (지금 값으로 발효됩니다)</color>");
        fermentBar.fillAmount = fermentTimer >= 0f ? fermentTimer / FermentSeconds : 0f;
        fermentButton.interactable = crushed && fermentTimer < 0f;
        fermentButton.GetComponentInChildren<Text>().text = fermentTimer >= 0f ? "발효 중..." : "발효 시작";
        // 아래 안내 줄
        string[] todo = { "① 파쇄기를 눌러 포도를 으깨세요", "② 효모 선반에서 효모를 고르세요", "③ 온도 조절판에서 발효 온도를 고르세요", "④ 발효 탱크에서 발효를 시작하세요" };
        wineryStatus.text = noGrapes ? "포도가 모자랍니다. 포도밭에서 수확해 오세요 (와인 1병 = 포도 " + GrapesPerWine + "송이)" + (brewMessage != "" ? "\n" + brewMessage : "")
                          : fermentTimer >= 0f ? "발효 중... 탱크에서 거품이 올라옵니다" : "지금 할 일: " + todo[step] + (brewMessage != "" ? "\n" + brewMessage : "");
    }

    // 탱크 아래쪽에서 작은 거품이 올라와 사라진다 (v35 효과를 그대로 씀)
    void Bubble()
    {
        var spot = (RectTransform)winerySpots[3].transform;
        float scale = spot.lossyScale.x;
        Vector3 p = spot.position + new Vector3(Random.Range(-spot.rect.width * 0.4f, spot.rect.width * 0.4f), Random.Range(60f, 200f), 0f) * scale;   // 탱크 윗부분에서
        var go = new GameObject("Bubble", typeof(RectTransform), typeof(Image));
        var im = go.GetComponent<Image>();
        im.sprite = MakeBubbleSprite(); im.raycastTarget = false; im.color = new Color(0.75f, 0.25f, 0.5f, 0.85f);   // 포도즙 거품
        var r = (RectTransform)go.transform;
        r.SetParent(effectLayer, false);
        r.sizeDelta = Vector2.one * Random.Range(26f, 52f);
        r.position = p;
        floaters.Add(new Floater { r = r, g = im, vel = new Vector2(Random.Range(-20f, 20f), Random.Range(60f, 130f)), life = Random.Range(0.8f, 1.4f) });
    }

    Sprite bubbleSprite;
    Sprite MakeBubbleSprite() { if (bubbleSprite == null) bubbleSprite = MakeCircle(); return bubbleSprite; }
}
