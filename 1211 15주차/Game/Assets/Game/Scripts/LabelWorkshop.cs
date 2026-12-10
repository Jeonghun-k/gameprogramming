using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// v30: 라벨 공방. 지도 위 다섯 번째 건물에서 라벨을 직접 만든다.
// 라벨 = 그림 4장을 겹친 것: 바탕(라벨 그림 또는 단색) → 테두리(코드로 그린 선) → 문양(힉스필드 아이콘) → 이름(직접 입력한 글자).
// 위치와 크기는 '라벨 안에서의 비율'로 정해서, 큰 미리보기에도 병 위 작은 라벨에도 똑같은 모양으로 그려진다.
// 디자인 점수(0~100) = 글자 대비 40 + 품종 궁합 20 + 이름 길이 20 + 꽉 찬 정도 20. 내 라벨을 붙인 병은 시장 판매가가 점수 ÷ 10 % 오른다.
// (Village 클래스를 두 파일로 나눠 쓴 것: partial)
public partial class Village
{
    [System.Serializable]
    class LabelData
    {
        public int bg, frame, emblem = -1, emblemPos = 1, textColor;   // bg 0~5 라벨 그림, 6~11 단색 / emblem -1 없음 / emblemPos 0 위 1 가운데 2 아래
        public float emblemSize = 1f, textSize = 1f;                    // 0.5 ~ 1.5배, 0.5 ~ 1배
        public bool bold;
        public string name = "";
    }

    const int PrintCost = 30, MaxLabels = 6;
    static readonly string[] BgColorNames = { "크림", "흰색", "검정", "와인색", "남색", "올리브" };
    static readonly Color[] BgColors = { new Color(0.96f, 0.92f, 0.8f), Color.white, new Color(0.1f, 0.1f, 0.1f), new Color(0.45f, 0.1f, 0.18f), new Color(0.12f, 0.17f, 0.35f), new Color(0.4f, 0.45f, 0.25f) };
    static readonly float[] ArtBrightness = { 0.85f, 0.85f, 0.15f, 0.9f, 0.7f, 0.75f };   // 라벨 그림 6장의 평균 밝기 (미리 재 둠)
    static readonly string[] FrameNames = { "없음", "얇은 선", "이중 선", "금색 장식" };
    static readonly string[] EmblemNames = { "포도송이", "포도잎", "성", "왕관", "해", "달", "새", "오크통", "꽃", "별", "사슴", "와인잔" };
    static readonly int[][] EmblemLikes = { new[] { 2, 3 }, new[] { 7, 5 }, new[] { 10, 8 }, new[] { 4, 9 }, new[] { 11, 1 }, new[] { 6, 1 } };   // 품종마다 어울리는 문양
    static readonly string[] PosNames = { "위", "가운데", "아래" };
    static readonly string[] TextColorNames = { "검정", "흰색", "금색", "와인색", "남색", "갈색" };
    static readonly Color[] TextColors = { new Color(0.1f, 0.1f, 0.1f), Color.white, new Color(0.9f, 0.72f, 0.25f), new Color(0.5f, 0.1f, 0.2f), new Color(0.12f, 0.2f, 0.45f), new Color(0.4f, 0.25f, 0.12f) };

    // 씬에서 연결
    public RectTransform labelPreview;
    public Button[] bgButtons, frameButtons, emblemButtons, posButtons, textColorButtons, slotButtons;   // emblemButtons[0] = 없음
    public Button boldButton, printButton, applyButton, deleteButton, myLabelButton;
    public Slider emblemSizeSlider, textSizeSlider;
    public InputField nameInput;
    public Text labelScoreText, workshopText;
    public Sprite[] emblemArt;   // 힉스필드 문양 12개
    public Font labelFont;       // 라벨 이름 글꼴: 나눔명조 ExtraBold로 고정 (빈티지 라벨 그림과 어울리게)

    LabelData edit = new LabelData();                 // 지금 만들고 있는 라벨
    List<LabelData> myLabels = new List<LabelData>(); // 인쇄해서 보관한 라벨 (병에 붙이면 labelDesign = 6 + 칸 번호)
    int selectedSlot = -1;
    Sprite[] frameSprites;

    void StartWorkshop()
    {
        frameSprites = new Sprite[4];
        for (int i = 1; i < 4; i++) frameSprites[i] = MakeFrame(i);
        for (int i = 0; i < 12; i++)
        {
            int k = i;
            bgButtons[i].onClick.AddListener(() => edit.bg = k);
            bgButtons[i].image.sprite = i < 6 ? labelArt[i] : null;
            bgButtons[i].image.color = i < 6 ? Color.white : BgColors[i - 6];
        }
        for (int i = 0; i < 4; i++) { int k = i; frameButtons[i].onClick.AddListener(() => edit.frame = k); frameButtons[i].GetComponentInChildren<Text>().text = FrameNames[i]; }
        for (int i = 0; i < 13; i++)
        {
            int k = i - 1;
            emblemButtons[i].onClick.AddListener(() => edit.emblem = k);
            if (k >= 0) { emblemButtons[i].transform.GetChild(0).GetComponent<Image>().sprite = emblemArt[k]; }
        }
        for (int i = 0; i < 3; i++) { int k = i; posButtons[i].onClick.AddListener(() => edit.emblemPos = k); posButtons[i].GetComponentInChildren<Text>().text = PosNames[i]; }
        for (int i = 0; i < 6; i++) { int k = i; textColorButtons[i].onClick.AddListener(() => edit.textColor = k); textColorButtons[i].image.color = TextColors[i]; }
        boldButton.onClick.AddListener(() => edit.bold = !edit.bold);
        emblemSizeSlider.onValueChanged.AddListener(v => edit.emblemSize = v);
        textSizeSlider.onValueChanged.AddListener(v => edit.textSize = v);
        nameInput.onValueChanged.AddListener(s => edit.name = s);
        printButton.onClick.AddListener(PrintLabel);
        applyButton.onClick.AddListener(ApplyLabel);
        deleteButton.onClick.AddListener(DeleteLabel);
        for (int i = 0; i < MaxLabels; i++) { int k = i; slotButtons[i].onClick.AddListener(() => SelectSlot(k)); }
        myLabelButton.onClick.AddListener(() =>   // 병 디자인 창: 내 라벨을 차례로 바꿔 붙인다
        {
            if (myLabels.Count == 0) return;
            labelDesign = labelDesign < 6 || labelDesign - 6 + 1 >= myLabels.Count ? 6 : labelDesign + 1;
        });
        printButton.GetComponentInChildren<Text>().text = "<b>인쇄하기</b> " + PrintCost + "G";
        workshopText.text = "";
        LoadEditor(new LabelData());
    }

    // 테두리 그림을 코드로 그린다: 바깥에서 inset 만큼 들어간 자리에 두께 w인 네모 선
    static Sprite MakeFrame(int style)
    {
        int W = 400, H = 300;
        var px = new Color[W * H];
        void Rect(int inset, int w)
        {
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int d = Mathf.Min(Mathf.Min(x, W - 1 - x), Mathf.Min(y, H - 1 - y));   // 가장 가까운 가장자리까지 거리
                    if (d >= inset && d < inset + w) px[y * W + x] = Color.white;
                }
        }
        if (style == 1) Rect(14, 4);
        if (style == 2) { Rect(10, 4); Rect(24, 3); }
        if (style == 3) { Rect(8, 12); Rect(30, 3); }
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f));
    }

    // 라벨 하나를 그린다. d가 없으면 기본 라벨(preset)
    void DrawLabel(RectTransform label, LabelData d, int preset, string wineName)
    {
        Image frame = Child(label, "Frame"), emblem = Child(label, "Emblem");
        Text nameText = label.GetComponentInChildren<Text>(true);
        nameText.transform.SetAsLastSibling();   // 글자는 맨 위에
        Image bg = label.GetComponent<Image>();
        if (d == null)
        {
            bg.sprite = labelArt[preset]; bg.color = Color.white;
            frame.enabled = emblem.enabled = false;
            nameText.text = wineName;
            Vector4 pb = LabelBox[preset];
            SetBand(nameText.rectTransform, pb.x, pb.y, pb.z, pb.w);   // 라벨 그림의 글자 칸 안
            nameText.color = LabelNameColors[preset];
            nameText.fontStyle = FontStyle.Normal;
            FitLabelText(nameText);
            return;
        }
        bg.sprite = d.bg < 6 ? labelArt[d.bg] : null;
        bg.color = d.bg < 6 ? Color.white : BgColors[d.bg - 6];
        frame.enabled = d.frame > 0;
        if (d.frame > 0) { frame.sprite = frameSprites[d.frame]; frame.color = d.frame == 3 ? TextColors[2] : TextColors[d.textColor]; }
        emblem.enabled = d.emblem >= 0;
        float[] emblemY = { 0.72f, 0.52f, 0.3f };
        bool art = d.bg < 6;
        Vector4 box = art ? LabelBox[d.bg] : Vector4.zero;
        if (d.emblem >= 0)
        {
            emblem.sprite = emblemArt[d.emblem];
            emblem.preserveAspect = true;
            emblem.color = Color.white;
            float h = 0.2f * d.emblemSize, y = emblemY[d.emblemPos];
            if (art)   // 그림 라벨: 문양은 글자 칸 위나 아래 빈 곳에, '가운데'는 글자 뒤에 옅은 무늬로
            {
                if (d.emblemPos == 0) { y = (box.w + 0.97f) / 2f; h = Mathf.Min(h, (0.97f - box.w) / 2f); }
                else if (d.emblemPos == 2) { y = (0.03f + box.z) / 2f; h = Mathf.Min(h, (box.z - 0.03f) / 2f); }
                else { y = (box.z + box.w) / 2f; emblem.color = new Color(1f, 1f, 1f, 0.3f); }
            }
            float w = h * 0.75f;   // 라벨이 4:3이라 정사각형이 되려면 폭 비율은 높이의 3/4
            SetBand(emblem.rectTransform, 0.5f - w, 0.5f + w, y - h, y + h);
        }
        // 이름 띠: 문양과 겹치지 않는 곳. 글자 크기 슬라이더만큼 띠를 줄이면 글자도 작아진다 (Best Fit)
        float lo = 0.32f, hi = 0.68f;
        if (d.emblem >= 0) { if (d.emblemPos == 0) { lo = 0.12f; hi = 0.42f; } else if (d.emblemPos == 1) { lo = 0.07f; hi = 0.27f; } else { lo = 0.6f; hi = 0.88f; } }
        float cx = 0.5f, sideMax = 0.44f;
        if (art) { lo = box.z; hi = box.w; cx = (box.x + box.y) / 2f; sideMax = (box.y - box.x) / 2f; }   // 그림 라벨은 그 그림의 글자 칸
        float mid = (lo + hi) / 2f, half = (hi - lo) / 2f * d.textSize, side = sideMax * (0.4f + 0.6f * d.textSize);
        SetBand(nameText.rectTransform, cx - side, cx + side, mid - half, mid + half);
        nameText.text = d.name.Length > 0 ? d.name : wineName;
        nameText.color = TextColors[d.textColor];
        nameText.fontStyle = d.bold ? FontStyle.Bold : FontStyle.Normal;
        FitLabelText(nameText);
    }

    // 글자를 칸에 맞춘다: 칸 높이에 맞는 크기로 시작해서, 한 줄로 썼을 때 칸보다 넓으면 그 비율만큼 글자를 줄인다
    void FitLabelText(Text t)
    {
        if (labelFont != null) t.font = labelFont;
        t.resizeTextForBestFit = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.alignment = TextAnchor.MiddleCenter;
        Rect r = t.rectTransform.rect;
        int size = Mathf.Max(4, Mathf.FloorToInt(r.height * 0.75f));
        t.fontSize = size;
        float w = t.preferredWidth;
        if (w > r.width) t.fontSize = Mathf.Max(4, Mathf.FloorToInt(size * r.width / w));
    }

    // 라벨 안의 자식 그림 (없으면 만든다)
    static Image Child(RectTransform label, string n)
    {
        Transform t = label.Find(n);
        if (t == null)
        {
            var go = new GameObject(n, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(label, false);
            go.GetComponent<Image>().raycastTarget = false;
            t = go.transform;
            SetBand((RectTransform)t, 0f, 1f, 0f, 1f);
        }
        return t.GetComponent<Image>();
    }

    static void SetBand(RectTransform r, float x0, float x1, float y0, float y1)
    {
        r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1);
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    static float Brightness(Color c) { return 0.299f * c.r + 0.587f * c.g + 0.114f * c.b; }   // 사람 눈이 느끼는 밝기

    // 디자인 점수. why에는 점수가 깎인 이유를 적는다
    int LabelScore(LabelData d, out string why)
    {
        why = "";
        float bgB = d.bg < 6 ? ArtBrightness[d.bg] : Brightness(BgColors[d.bg - 6]);
        float contrast = Mathf.Abs(bgB - Brightness(TextColors[d.textColor]));
        int c = Mathf.RoundToInt(Mathf.Clamp01(contrast / 0.6f) * 40);
        if (c < 30) why += "· 글자가 잘 안 보여요 (바탕과 글자 밝기 차이가 작음)\n";

        int m = 0;
        if (wineVariety < 0) { if (d.emblem >= 0) why += "· 와인이 없어 품종 궁합은 아직 0점\n"; }
        else if (d.emblem >= 0 && System.Array.IndexOf(EmblemLikes[wineVariety], d.emblem) >= 0) m = 20;
        else if (d.emblem == 0) m = 10;   // 포도송이는 어느 품종에나 무난
        if (wineVariety >= 0 && m < 20) why += "· " + Varieties[wineVariety] + "에 어울리는 문양: " + EmblemNames[EmblemLikes[wineVariety][0]] + ", " + EmblemNames[EmblemLikes[wineVariety][1]] + "\n";

        int len = d.name.Trim().Length;
        int n = len == 0 ? 0 : len >= 2 && len <= 12 ? 20 : 8;
        if (n < 20) why += len == 0 ? "· 이름을 적어 주세요\n" : "· 이름은 2~12글자가 좋아요\n";

        int f = (d.frame > 0 ? 10 : 0) + (d.emblem >= 0 ? 10 : 0);
        if (f < 20) why += "· 테두리와 문양을 함께 넣으면 더 꽉 차 보여요\n";
        return c + m + n + f;
    }

    // 시장 판매가 배율: 내 라벨을 붙였으면 1 + 점수 ÷ 1000 (100점이면 1.1배)
    float LabelRate()
    {
        if (labelDesign < 6 || labelDesign - 6 >= myLabels.Count) return 1f;
        return 1f + LabelScore(myLabels[labelDesign - 6], out _) / 1000f;
    }

    string LabelName(int i) { return i < 6 ? LabelNames[i] : "내 라벨"; }

    void PrintLabel()
    {
        if (myLabels.Count >= MaxLabels) { workshopText.text = "<color=#B03030>보관함이 꽉 찼습니다. 하나를 지워 주세요.</color>"; return; }
        if (money < PrintCost) { workshopText.text = "<color=#B03030>돈이 모자랍니다.</color>"; return; }
        money -= PrintCost;
        myLabels.Add(JsonUtility.FromJson<LabelData>(JsonUtility.ToJson(edit)));   // 복사본을 보관 (계속 고쳐도 보관한 것은 그대로)
        selectedSlot = myLabels.Count - 1;
        workshopText.text = "<color=#2E7D32>" + (selectedSlot + 1) + "번 칸에 인쇄했습니다!</color>";
        if (myLabels.Count >= 3) Achieve(11);   // 업적: 라벨 장인
    }

    void SelectSlot(int i)
    {
        if (i >= myLabels.Count) return;
        selectedSlot = i;
        LoadEditor(myLabels[i]);
        workshopText.text = (i + 1) + "번 라벨을 골랐습니다.";
    }

    void ApplyLabel()
    {
        if (selectedSlot < 0 || selectedSlot >= myLabels.Count) { workshopText.text = "보관함에서 라벨을 먼저 고르세요."; return; }
        labelDesign = 6 + selectedSlot;
        workshopText.text = "<color=#2E7D32>병에 붙였습니다! 시장 판매가 ×" + LabelRate().ToString("0.00") + "</color>";
    }

    void DeleteLabel()
    {
        if (selectedSlot < 0 || selectedSlot >= myLabels.Count) return;
        int slot = 6 + selectedSlot;
        if (labelDesign == slot) labelDesign = 0;          // 붙어 있던 라벨이면 기본 라벨로
        else if (labelDesign > slot) labelDesign--;        // 뒤 칸이 한 칸씩 당겨진다
        myLabels.RemoveAt(selectedSlot);
        workshopText.text = (selectedSlot + 1) + "번 라벨을 지웠습니다.";
        selectedSlot = -1;
    }

    // 편집 칸에 라벨 값을 채운다 (슬라이더·입력칸이 다시 값을 바꾸지 않게 WithoutNotify)
    void LoadEditor(LabelData d)
    {
        edit = JsonUtility.FromJson<LabelData>(JsonUtility.ToJson(d));
        emblemSizeSlider.SetValueWithoutNotify(edit.emblemSize);
        textSizeSlider.SetValueWithoutNotify(edit.textSize);
        nameInput.SetTextWithoutNotify(edit.name);
    }

    // 매 프레임: 미리보기·점수·고른 버튼·보관함
    void UpdateWorkshop()
    {
        string wineName = wineVariety >= 0 ? Varieties[wineVariety] + " " + wineYear + "년차" : "나의 와인";
        myLabelButton.GetComponentInChildren<Text>().text = "내 라벨 " + myLabels.Count + "개";
        myLabelButton.interactable = myLabels.Count > 0;
        if (!panels[4].activeSelf) return;
        DrawLabel(labelPreview, edit, 0, wineName);
        int score = LabelScore(edit, out string why);
        labelScoreText.text = "<b>디자인 점수 " + score + "</b> / 100   (병에 붙이면 판매가 ×" + (1f + score / 1000f).ToString("0.00") + ")\n<size=21>" + (why.Length > 0 ? why : "· 완벽한 라벨이에요!") + "</size>";
        for (int i = 0; i < 12; i++) bgButtons[i].transform.localScale = Vector3.one * (i == edit.bg ? 1.15f : 1f);
        for (int i = 0; i < 4; i++) frameButtons[i].transform.localScale = Vector3.one * (i == edit.frame ? 1.12f : 1f);
        for (int i = 0; i < 13; i++) emblemButtons[i].transform.localScale = Vector3.one * (i - 1 == edit.emblem ? 1.18f : 1f);
        for (int i = 0; i < 3; i++) posButtons[i].transform.localScale = Vector3.one * (i == edit.emblemPos ? 1.12f : 1f);
        for (int i = 0; i < 6; i++) textColorButtons[i].transform.localScale = Vector3.one * (i == edit.textColor ? 1.2f : 1f);
        boldButton.GetComponentInChildren<Text>().text = edit.bold ? "<b>굵게 켬</b>" : "굵게 끔";
        for (int i = 0; i < MaxLabels; i++)
        {
            var mini = (RectTransform)slotButtons[i].transform.GetChild(0);
            bool has = i < myLabels.Count;
            mini.gameObject.SetActive(has);
            slotButtons[i].transform.GetChild(1).GetComponent<Text>().text = has ? "" : "빈칸";   // 자식 0 = 작은 라벨, 1 = 빈칸 글자
            if (has) DrawLabel(mini, myLabels[i], 0, wineName);
            slotButtons[i].transform.localScale = Vector3.one * (i == selectedSlot ? 1.12f : 1f);
            slotButtons[i].image.color = labelDesign == 6 + i ? new Color(0.9f, 0.7f, 0.2f) : new Color(0.8f, 0.74f, 0.64f);   // 병에 붙은 라벨은 금색 칸
        }
        applyButton.interactable = deleteButton.interactable = selectedSlot >= 0 && selectedSlot < myLabels.Count;
    }
}
