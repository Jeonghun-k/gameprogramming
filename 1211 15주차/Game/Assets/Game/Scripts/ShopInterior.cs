using UnityEngine;
using UnityEngine.UI;

// v40: 판매소 가게. 판매소를 누르면 양조장·숙성고처럼 가게 안(힉스필드 배경)으로 들어간다.
// 이번 계절 주문 3개가 손님 3명(힉스필드 캐릭터: 마트 직원·요리사·수출상·수집가)으로 서 있고, 머리 위 말풍선에 병 수와 값이 보인다.
// 지금 와인으로 납품할 수 있으면 말풍선이 초록색으로 통통 튄다. 손님을 누르면 주문 카드, 계산대를 누르면 시장 판매, 칠판을 누르면 병 디자인.
// 납품하면 손님이 "고마워요!" 하고 문으로 걸어 나가고, 다음 계절 새 주문이 생기면 새 손님이 문에서 걸어 들어온다.
// 걷기: 손님마다 0(문 밖) ~ 1(제자리) 사이의 값을 두고, 납품했으면 0으로, 아니면 1로 조금씩 움직인다. 위치는 문과 제자리 사이를 그 값으로 섞는다.
public partial class Village
{
    public GameObject shopRoot, shopCard;
    public Button shopBack, shopCardClose, shopCounter, shopBoard;
    public Button[] customers;             // 손님 3명 (그림이 곧 버튼)
    public Text[] customerBubbles;         // 머리 위 말풍선 글자
    public Sprite[] customerArt;           // 손님 그림 4종 (CustomerNames 순서)
    public GameObject[] shopCardOrders;    // 카드 안 주문 카드 3장 (원래 판매소 창에서 옮겨 옴)
    public GameObject shopCardCounter;     // 카드 안 시장 판매 묶음
    public Text shopCardTitle;
    public Image shopBoardBottle;

    readonly float[] walk = { 1f, 1f, 1f };    // 0 = 문 밖, 1 = 제자리
    Vector2[] customerHome;
    static readonly Vector2 DoorPos = new Vector2(-830f, -330f);
    const float WalkSeconds = 1.3f;
    int shopCardIndex = -1;                    // 0~2 손님, 3 계산대

    void StartShop()
    {
        shopBack.onClick.AddListener(ExitWinery);
        shopCardClose.onClick.AddListener(() => shopCardIndex = -1);
        shopCounter.onClick.AddListener(() => shopCardIndex = shopCardIndex == 3 ? -1 : 3);
        shopBoard.onClick.AddListener(() => designPanel.SetActive(true));
        Tip(shopCounter, "계산대 · 가진 와인을 시장 가격에 모두 판다");
        Tip(shopBoard, "칠판 · 병 디자인 (손님 취향과 맞으면 납품가가 오른다)");
        customerHome = new Vector2[3];
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            customerHome[i] = ((RectTransform)customers[i].transform).anchoredPosition;
            customers[i].onClick.AddListener(() => shopCardIndex = shopCardIndex == k ? -1 : k);
            Tip(customers[i], () => orderDone[k] ? "" : CustomerNames[orderCustomer[k]] + " · " + orderQty[k] + "병, 품질 " + orderMinQuality[k] + " 이상\n누르면 주문 카드");
            orderButtons[i].onClick.AddListener(() =>   // 원래 납품 버튼(Deliver) 다음에 불린다
            {
                if (!orderDone[k] || !shopRoot.activeSelf) return;
                FloatText("고마워요!", new Color(1f, 0.95f, 0.6f), customers[k].transform.position + Vector3.up * 330f * customers[k].transform.lossyScale.y);
                shopCardIndex = -1;
            });
            walk[i] = orderDone[i] ? 0f : 1f;
        }
        shopRoot.SetActive(false);
    }

    void EnterShop()
    {
        if (MapView.Dragged || transTimer >= 0f) return;
        transTimer = 0f; transEnter = true; transRoot = shopRoot;
        shopCardIndex = -1;
        for (int i = 0; i < 3; i++) walk[i] = orderDone[i] ? 0f : 1f;   // 들어갈 때는 걷지 않고 제자리에
    }

    void UpdateShopInterior()
    {
        if (!shopRoot.activeSelf) return;
        for (int i = 0; i < 3; i++)
        {
            float target = orderDone[i] ? 0f : 1f;
            bool walking = walk[i] != target;
            walk[i] = Mathf.MoveTowards(walk[i], target, Time.unscaledDeltaTime / WalkSeconds);
            var r = (RectTransform)customers[i].transform;
            float bob = walking ? Mathf.Abs(Mathf.Sin(Time.unscaledTime * 12f)) * 14f : 0f;   // 걸을 때 통통
            r.anchoredPosition = Vector2.Lerp(DoorPos, customerHome[i], walk[i]) + Vector2.up * bob;
            r.localScale = new Vector3(walking && target == 0f ? -1f : 1f, 1f, 1f) * (0.8f + 0.2f * walk[i]);   // 나갈 때는 문 쪽을 보고, 멀어질수록 작게
            customers[i].image.color = new Color(1f, 1f, 1f, Mathf.Clamp01(walk[i] * 3f));      // 문 앞에서 사라진다
            customers[i].image.raycastTarget = walk[i] > 0.9f;
            customers[i].image.sprite = customerArt[orderCustomer[i]];   // 손님 종류에 맞는 그림
            // 말풍선
            Transform bubble = customerBubbles[i].transform.parent;
            bubble.gameObject.SetActive(!orderDone[i] && walk[i] > 0.95f);
            bubble.localScale = new Vector3(r.localScale.x < 0 ? -1f : 1f, 1f, 1f);
            bool can = CanDeliver(i);
            customerBubbles[i].text = "<b>" + orderQty[i] + "병</b> · " + DeliverPrice(i) + "G" + (can ? "\n<size=18>" + Ro(Varieties[wineLots[DeliverLot(i)].variety]) + " 납품!</size>" : MostBottles() < orderQty[i] ? "\n<size=20>와인 " + (orderQty[i] - MostBottles()) + "병 부족</size>" : "\n<size=20>품질 " + orderMinQuality[i] + " 이상 필요</size>");
            bubble.GetComponent<Image>().color = can ? new Color(0.55f, 0.85f, 0.45f) : new Color(1f, 0.98f, 0.92f);
            ((RectTransform)bubble).anchoredPosition = new Vector2(0f, 245f + (can ? 10f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f + i)) : 0f));
            shopCardOrders[i].SetActive(i == shopCardIndex);
        }
        shopCounter.image.color = new Color(1f, 0.9f, 0.6f, shopCounter.gameObject == tipTarget || shopCardIndex == 3 ? 0.15f : 0f);
        shopBoard.image.color = new Color(1f, 1f, 1f, shopBoard.gameObject == tipTarget ? 0.12f : 0f);
        shopBoardBottle.sprite = bottleArt[bottleShape * 5 + glassColor];
        shopCardCounter.SetActive(shopCardIndex == 3);
        shopCard.SetActive(shopCardIndex >= 0 && (shopCardIndex == 3 || !orderDone[shopCardIndex]));
        if (shopCardIndex >= 0) shopCardTitle.text = shopCardIndex == 3 ? "계산대 · 시장 판매" : CustomerNames[orderCustomer[shopCardIndex]] + "의 주문";
    }
}
