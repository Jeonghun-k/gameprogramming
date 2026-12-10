using UnityEngine;
using UnityEngine.UI;

// v39: 숙성고 지하실. 숙성고 건물을 누르면 양조장(v38)처럼 화면이 바뀌어 지하 저장고(힉스필드 배경)로 들어간다.
// 그림 속 오크통 4개가 v37의 숙성 칸 4개다. 통 위 이름표에 칸 상태가 보이고, 통을 누르면 그 칸을 고르고 아래 카드(용기·병 수·그래프·숙성 시작/꺼내기)가 열린다.
// 아직 안 산 통은 어둡게 덮여 있고, 누르면 값을 내고 연다. 절정이 된 통 앞에는 병 아이콘이 두근두근 뛰고 누르면 바로 꺼낸다.
// 숙성 계산과 칸 구매는 v37 코드(ClickSlot, StartAging, TakeOut)를 그대로 쓴다. 카드 안의 버튼들도 원래 숙성고 창에 있던 것을 옮겨 온 것이다.
public partial class Village
{
    public GameObject cellarRoot, cellarCard;
    public Button cellarBack, cellarCardClose;
    public Button[] barrelSpots;           // 그림 속 오크통 4개 (투명 버튼)
    public Image[] barrelLocks;            // 안 산 통을 덮는 어두운 막
    public Button[] barrelReady;           // 절정이 된 통 앞의 병 아이콘
    public Text cellarCardTitle;

    void StartCellar()
    {
        cellarBack.onClick.AddListener(ExitWinery);
        cellarCardClose.onClick.AddListener(() => cellarCard.SetActive(false));
        Sprite circle = MakeCircle();
        for (int i = 0; i < 4; i++)
        {
            int k = i;
            // 이름표(slotTabs)를 누르면 v37의 ClickSlot이 먼저 불린다. 열린 칸이 되었으면 카드를 연다
            slotTabs[i].onClick.AddListener(() => { if (k < slotCount) cellarCard.SetActive(true); });
            barrelSpots[i].onClick.AddListener(() => slotTabs[k].onClick.Invoke());   // 통을 눌러도 같다
            Tip(barrelSpots[i], () => k < slotCount ? (k + 1) + "번 통 · 눌러서 숙성 칸 고르기" : k == slotCount ? "통 선반 추가 " + SlotPrices[k - 1] + "G · 누르면 산다" : "앞의 통을 먼저 사야 한다");
            barrelReady[i].onClick.AddListener(() =>
            {
                int keep = slot;
                slot = k;
                effectAt = barrelReady[k].transform.position;
                TakeOut();
                effectAt = null;
                slot = keep;
            });
            barrelReady[i].image.sprite = circle;
            Tip(barrelReady[i], "숙성 절정! 누르면 바로 꺼냅니다");
        }
        cellarRoot.SetActive(false);
        cellarCard.SetActive(false);
    }

    void EnterCellar()
    {
        if (MapView.Dragged || transTimer >= 0f) return;
        transTimer = 0f; transEnter = true; transRoot = cellarRoot;
        cellarCard.SetActive(false);
    }

    void UpdateCellar()
    {
        if (!cellarRoot.activeSelf) return;
        cellarCardTitle.text = (slot + 1) + "번 통" + (agingWine > 0 ? " · " + BarrelNames[barrel] + " 숙성 중" : " · 비어 있음");
        for (int i = 0; i < 4; i++)
        {
            barrelLocks[i].gameObject.SetActive(i >= slotCount);
            barrelSpots[i].image.color = new Color(1f, 0.9f, 0.6f, barrelSpots[i].gameObject == tipTarget ? 0.15f : 0f);   // 마우스를 올린 통은 밝게
            AgingSlot a = slots[i];
            bool ready = i < slotCount && SlotReady(a);
            barrelReady[i].gameObject.SetActive(ready);
            if (!ready) continue;
            bool late = a.months > BarrelPeak[a.barrel];
            float beat = late ? 1f : 1f + 0.1f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f));    // 절정이면 두근두근
            barrelReady[i].transform.localScale = Vector3.one * beat;
            barrelReady[i].image.color = late && Mathf.Repeat(Time.unscaledTime, 0.6f) < 0.3f ? new Color(0.9f, 0.2f, 0.2f) : new Color(1f, 0.82f, 0.25f);   // 지나면 빨갛게 깜빡
            barrelReady[i].transform.GetChild(0).GetComponent<Image>().sprite = bottleArt[bottleShape * 5 + glassColor];
        }
    }
}
