using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

// v1: 와이너리 동네 화면 (uGUI).
// 동네 배경 위에 건물 4채(포도밭·양조장·숙성고·판매소)가 버튼으로 놓여 있고, 누르면 그 건물의 창이 열린다.
// v0의 규칙(심기 → 수확 → 와인 만들기 → 판매)은 그대로이고, 각 동작이 맞는 건물 창 안으로 들어갔다.
// v2 조정: 건물 받침의 잔디도 계절 색으로 (가을은 노랗게, 겨울은 눈처럼 하얗게).
//          포도 잎·덤불도 가을엔 단풍색, 겨울엔 눈 덮인 색. 겨울엔 포도송이가 사라지고 마른 가지색이 된다.
// v3: 포도나무는 한 번 심으면(봄에만) 해마다 계절 따라 자란다. 겨울 휴면 → 봄 싹 → 덩굴 → 꽃 → 초록 포도 → 가을에 익음.
//     수확은 가을에만, 1년에 한 번. 수확 기간을 놓치면 그해 포도는 떨어져 사라진다.
// v4: 심을 때 품종 6종(적포도 4, 청포도 2) 중에서 고른다. 청포도를 심으면 익었을 때 청포도 그림이 나온다.
// v5: 품종마다 익는 시기(수확할 수 있는 두 달), 수확량, 와인 1병 값이 다르다. 수확 기간이 지나면 그해 포도는 사라진다.
// v6: 밭의 흙은 게임 시작 때 5종(자갈·점토·석회질·점판암·화강암) 중 하나로 정해진다. 토양 분석(10G)을 해야 흙 종류와 수치가 보인다.
// v7: 흙과 품종의 궁합이 포도 품질(0~100)을 정하고, 와인 값 = 품종 기본값 × 품질 ÷ 50. 품질 50이면 기본값, 80이면 1.6배.
// v8: 달마다 날씨(맑음·흐림·비·폭염·서리·우박)가 계절 확률에 따라 정해지고, 앞으로 3달 예보가 보인다(가까울수록 정확).
//     포도가 자라는 동안의 날씨 점수를 모아 수확할 때 품질에 더한다.
// v9: 포도가 자라는 철(5월~수확)에 비가 오면 60% 확률로 병충해 4종 중 하나가 생긴다. 이름은 숨기고 증상만 보여 준다.
//     약(15G)을 골라 맞히면 낫고, 틀리면 돈만 들고 병은 그대로. 낫기 전까지 달마다 품질 -5.
// v10: 달력에 날짜(1~30일)가 생기고, 수확 기간에는 포도 당도(Brix)가 날마다 오르고 산도(g/L)는 날마다 내려간다. 비 오는 달엔 당도가 덜 오른다.
// v11: 품종마다 좋은 당도·산도 범위가 있다. 수확한 날 당도가 범위 안이면 +5, 산도가 범위 안이면 +5 품질.
// v12: 양조장에서 효모 3종과 발효 온도 3단계를 고른다. 와인 품질 = 포도 품질 + 효모 점수 + 온도 점수.
//      토착 효모는 점수가 크지만 25% 확률로 발효가 실패한다. 청포도는 저온, 적포도는 고온 발효가 좋다.
// v13: 숙성고에서 용기(스테인리스·아메리칸 오크·프렌치 오크)를 골라 와인을 넣는다. 달마다 품질 보너스가 오르다가
//      절정 달에 최고가 되고, 그 뒤로는 달마다 3씩 떨어진다. 숙성 중인 와인은 꺼내기 전까지 팔 수 없다.
// v14: 판매소에 주문 게시판. 계절마다 손님 3명(마트·레스토랑·수출상·수집가 중)이 원하는 병 수·최소 품질·1병 값을 내건다.
//      조건을 채우면 납품해서 시장보다 비싸게 판다. 조건이 안 되는 와인은 시장에 판다.
// v15: 새로 만든(또는 숙성을 마친) 와인을 처음 팔 때 평론가가 시음해 50~100점을 준다. 80점보다 높으면 명성이 오르고 낮으면 떨어진다.
//      명성(0~100)이 높을수록 시장 가격과 주문 가격이 오르고(명성 100이면 2배), 명성 20부터 와인 수집가가 주문을 낸다.
// v16: 기상 대응. 예보를 보고 '불 피우기'(8G)를 사 두면 다음 달 봄 서리를 막는다. '우박 그물'(40G)은 한 번 사면 우박 피해를 계속 막는다.
// v17: 해마다 12월에 품평회. 와인 1병을 출품하면 심사위원 3명(산도파·타닌파·향파)이 취향대로 점수를 매기고
//      평균 93↑ 금상, 88↑ 은상, 83↑ 동상(상금·명성). 5년차까지 금상을 받으면 클리어. 품평회 창이 떠 있는 동안 시간은 멈춘다.
// v18: 업적 11개. 조건을 처음 채우면 화면 위에 '업적 달성!' 알림이 3초 동안 뜨고 20G를 받는다. 왼쪽 위 업적 버튼으로 목록을 본다.
// v19: 와인 도감. 와인을 만들거나 숙성을 마칠 때 품종별로 자동 기록(총 병 수, 최고 품질과 그 빈티지·날씨·효모·온도·숙성).
//      도감 창에 품종 6칸이 보이고, 아직 만들지 않은 품종은 '?' 빈칸으로 남는다.
// v20: 병 디자인. 병 모양(보르도·부르고뉴·알자스)·유리 색·라벨 색을 고르면 병 그림이 바로 바뀐다.
//      병 그림은 파일이 아니라 코드로 그린다: 높이마다 병의 폭을 정하는 함수로 픽셀을 칠해 모양 3개를 만든다.
// v22: 지도 확장. 마을 배경을 화면 약 2배 크기의 큰 지도(MapView.cs)로 바꾸고, 끌어서 이동·휠로 확대·축소한다.
// v23: 밭 여러 칸. 밭 하나의 상태(흙·품종·당도·병충해 등)를 Field 묶음으로 만들고 9개(처음 포도밭 + 지도 위 8칸)를 둔다.
//      지도의 빈 밭을 누르면 값을 내고 사고, 산 밭을 누르면 그 밭의 포도밭 창이 열린다.
//      원래 '밭 하나'를 다루던 코드는 그대로 두고, 지금 고른 밭 번호(current)만 바꿔 가며 모든 밭에 적용한다.
// v24: 지역별 미기후. 밭이 있는 지역(마을·남향 언덕·석회 고원·숲 옆·강가)마다 같은 날씨라도 효과가 다르다.
// v25: 저장·불러오기. 달이 바뀔 때마다 게임 상태를 SaveData에 옮겨 담아 JSON 글자로 파일에 쓰고,
//      타이틀의 '이어하기'를 누르면 파일을 읽어 거꾸로 옮겨 담는다.
// v26: 소리 (Sound.cs). 배경 음악 반복, 버튼·수확·양조·판매·업적·메달 효과음, 소리 켜기/끄기.
// v27: 연간 결산. 한 해 동안 수확·양조·판매·수입·지출·명성을 기록해 두었다가 1월에 결산 창으로 보여 주고, 전년과 비교한다.
//      수입·지출은 돈이 늘거나 줄 때마다 그 차이를 더해서 센다 (어디서 벌고 썼는지 코드마다 따로 셀 필요가 없다).
// v28: 통계 그래프. 결산 때마다 순이익·명성·최고 품질을 목록에 하나씩 쌓고, 통계 창에서 꺾은선 그래프로 그린다.
//      점의 위치 = (몇 번째 해 → 가로, 값을 최소~최대 사이 비율로 바꾼 것 → 세로), 점과 점 사이는 회전시킨 가는 막대로 잇는다.
// v29: 병 디자인 그래픽 교체. 힉스필드로 그린 병 15장(모양 3 × 유리 색 5)과 라벨 그림 6장을 쓴다.
//      병 그림 위 라벨 자리에 라벨 그림을 겹치고, 그 위에 와인 이름(품종·빈티지)을 코드로 쓴다.
// v30: 라벨 공방 (LabelWorkshop.cs). 지도 위 다섯 번째 건물에서 라벨을 직접 만들어 인쇄하고 병에 붙인다.
// v31: 손님의 병 취향. 주문마다 좋아하는 병 모양·유리 색이 있다(손님 종류마다 고르는 후보가 다름).
//      지금 병 디자인이 취향과 하나 맞으면 납품가 +15%, 둘 다 맞으면 +30%. 주문 카드에 원하는 병 그림이 보인다.
// v32: 튜토리얼 (Tutorial.cs). 새로 시작하면 안내 상자와 화살표가 할 일을 차례로 가리킨다.
// v33: ESC 메뉴와 설정 (EscMenu.cs). 저장·타이틀로·종료, 음량·전체 화면 설정.
// v34: 도움말 툴팁 (Tooltip.cs). 버튼·그림 위에 마우스를 올리면 설명이 뜬다.
// v35: 떠오르는 숫자와 효과 (Effects.cs). 돈 +/-, 수확 포도 튀어 오르기, 와인 +병, 창 열기 애니메이션.
// v36: 수확·숙성 알림 아이콘 (AlertIcons.cs). 지도 위 아이콘을 누르면 창을 열지 않고 바로 수확·꺼내기.
// v37: 숙성고 업그레이드. 숙성 칸(통 선반)을 80·150·250G에 사서 최대 4칸까지 늘리고, 칸마다 다른 용기·병 수로 동시에 숙성한다.
//      v23 밭처럼 칸 하나의 상태를 AgingSlot 묶음으로 만들고, 원래 숙성 코드는 '지금 고른 칸(slot)'의 값을 읽고 쓴다.
// v38: 양조장 내부 화면 (WineryInterior.cs). 양조장을 누르면 내부로 들어가 파쇄 → 효모 → 온도 → 발효(3초)를 작업대에서 진행한다.
// v44: 화면 비율 대응 (씬 설정). 캔버스를 Expand로 바꿔 1920×1080 설계 화면이 어떤 비율에서도 다 보이고, 실내·타이틀 배경은 AspectRatioFitter로 비율을 지킨 채 화면을 덮는다.
// v43: 라벨 글꼴과 글자 칸 (LabelWorkshop.cs). 라벨 이름을 나눔명조 ExtraBold로 고정하고, 라벨 그림마다 정해 둔 글자 칸을 넘으면 글자를 줄인다. '가운데' 문양은 글자 뒤 옅은 무늬.
// v42: 와인 창고 (WineShelf.cs). 포도·와인을 품종·빈티지·숙성 통별 묶음으로 따로 보관하고, 선반 창에서 골라 팔고·숙성하고·출품. 주문은 맞는 묶음을 알아서 골라 납품.
// v41: UI 스킨 (UISkin.cs). 단색 네모 창·버튼을 둥근 판·그림자·리본 제목·점선 테두리로 바꾸고, HUD와 왼쪽 버튼에 아이콘, 주문 카드에 품질 막대.
// v40: 판매소 가게 (ShopInterior.cs). 주문 3개가 손님 캐릭터 3명으로 서 있고, 손님을 누르면 주문 카드, 계산대는 시장 판매, 칠판은 병 디자인.
// v39: 숙성고 지하실 (CellarInterior.cs). 숙성고를 누르면 지하 저장고로 들어가고, 오크통 4개가 숙성 칸 4개다. 통을 눌러 칸을 고른다.
// v2: 계절이 흐르는 달력. 실제 5초 = 1달, 1년차 3월(봄)에 시작. 계절이 바뀌면 동네 배경이 천천히 다음 계절 그림으로 바뀐다.
public partial class Village : MonoBehaviour
{
    // v23: 밭 한 칸의 상태
    [System.Serializable]   // v25: 저장 파일에 들어갈 수 있게
    class Field
    {
        public bool owned;                        // 내 밭인가
        public int price;                         // 매물 값
        public bool planted, soilAnalyzed, harvestedThisYear;
        public int variety = -1, soil, pest = -1, pestScore, weatherScore;
        public float drainage, fertility, lime, ph, sugar, acid;
        public string pestMessage = "";
    }
    // v25: 저장할 값 묶음. JsonUtility가 이 안의 public 값들을 JSON 글자로 바꿔 준다
    // v27: 한 해의 기록
    [System.Serializable]
    class YearStats
    {
        public int grapes, wine, sold, income, spent, bestQuality, achievements, repStart;
        public int medal = -2;   // -2 출품 안 함, -1 수상 못 함, 0 금 1 은 2 동
    }

    [System.Serializable]
    class SaveData
    {
        public int year, month, day, money, grapes, wine, lastQuality, pickedBonus, yeast, temp, barrel, agingWine, agingMonths, reputation;
        public float monthTimer, grapeQuality, wineQuality, pickedSugar, pickedAcid, agingQuality;
        public int[] orderCustomer, orderQty, orderMinQuality, orderPrice, weather, forecast, orderShape, orderGlass;
        public bool[] orderDone, achieved;
        public bool needsReview, hailNet, contestEntered, cleared;
        public int fireMonth, bestMedal, wineYeast, wineTemp, wineOak, wineYear, wineWeather, bottleShape, glassColor, labelDesign;
        public float wineAcid;
        public int[] bookBottles, bookBest, bookYear, bookWeather, bookYeast, bookTemp, bookOak, bookDesign;
        public Field[] fields;
        public int current, grapeVariety, wineVariety, grapeWeather;
        public string brewMessage, criticMessage;
        public YearStats stats, lastStats;   // v27
        public List<int> histProfit, histRep, histQuality;   // v28
        public List<LabelData> myLabels;   // v30
        public List<Batch> grapeLots, wineLots; public int grapePick, winePick, lotVersion;   // v42: 포도·와인 묶음 (lotVersion 0이면 예전 저장)
        public int tutorialStep = -1;      // v32
        public AgingSlot[] slots; public int slotCount;   // v37
    }
    static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    // v23: 지도 위 밭 8칸의 이름, 값, 잘 나오는 흙 (-1이면 아무 흙). 흙 번호: 0 자갈 1 점토 2 석회질 3 점판암 4 화강암
    static readonly string[] PlotNames = { "마을 포도밭", "남향 언덕 위", "남향 언덕 아래", "마을 옆", "석회 고원 위", "석회 고원 끝", "숲 옆", "강가 위", "강가 아래" };
    static readonly int[] PlotPrices = { 0, 180, 150, 90, 200, 170, 110, 130, 120 };
    static readonly int[] PlotSoil = { -1, 0, 4, -1, 2, 2, 3, 1, 1 };
    // v24: 밭마다 속한 지역과 지역의 특징
    static readonly int[] PlotRegion = { 0, 1, 1, 0, 2, 2, 3, 4, 4 };
    static readonly string[] RegionNames = { "마을", "남향 언덕", "석회 고원", "숲 옆", "강가" };
    static readonly string[] RegionInfo = {
        "특별한 점 없는 보통 땅",
        "햇볕이 잘 듦: 당도가 빨리 오름 · 맑은 날 +1",
        "서늘함: 산도가 천천히 떨어짐 · 폭염 피해 없음",
        "숲이 바람을 막음: 서리·우박 피해 절반",
        "물이 많음: 수확량 +30% · 서리 피해·병충해↑" };
    const int RiverPestBonus = 20;   // 강가는 습해서 병충해 확률 +20%
    const int PlantCost = 20;     // 심는 값 (v3: 한 번만 낸다)
    const int GrapesPerWine = 2;  // 포도 2송이 = 와인 1병
    const float MonthSeconds = 5f;   // v2: 실제 5초 = 게임 1달 (1년 = 1분)
    const float FadeSeconds = 1.5f;  // v2: 배경이 다음 계절로 바뀌는 데 걸리는 시간
    static readonly string[] SeasonNames = { "봄", "여름", "가을", "겨울" };
    // v4: 품종 6종과 적포도인지 여부 (버튼 순서와 같다)
    static readonly string[] Varieties = { "카베르네 소비뇽", "메를로", "피노 누아", "시라", "샤르도네", "리슬링" };
    static readonly bool[] IsRed = { true, true, true, true, false, false };
    // v5: 품종별 특징 (실제 특징을 게임용으로 단순화)
    //   익기 시작하는 달: 피노 누아·샤르도네는 일찍(8월), 카베르네 소비뇽·리슬링은 늦게(10월). 그 달과 다음 달 두 달 동안 딸 수 있다
    static readonly int[] RipeMonth = { 10, 9, 8, 9, 8, 10 };
    static readonly int[] HarvestAmount = { 10, 14, 6, 12, 10, 10 };   // 한 번 수확하는 포도 송이 (피노 누아는 적게 열림)
    static readonly int[] WinePrice = { 12, 7, 16, 8, 9, 10 };         // 와인 1병 값 (피노 누아·카베르네는 비쌈)
    // v6: 흙 5종과 종류별 평균 수치 (배수 0~100, 비옥도 0~100, 석회질 0~100, pH). 실제 흙의 성질을 단순화
    const int SoilCost = 10;
    static readonly string[] SoilNames = { "자갈", "점토", "석회질", "점판암", "화강암" };
    static readonly float[] SoilDrainage = { 85, 30, 70, 75, 80 };   // 자갈은 물이 잘 빠지고, 점토는 물을 머금는다
    static readonly float[] SoilFertility = { 30, 75, 40, 35, 30 };  // 점토는 양분이 많다
    static readonly float[] SoilLime = { 15, 25, 85, 10, 5 };         // 석회질 흙은 석회가 많다
    static readonly float[] SoilPH = { 6.5f, 7.0f, 8.0f, 6.0f, 5.8f };  // 석회질은 알칼리성, 화강암은 산성
    // v7: 흙·품종 궁합 → 품질 보너스. 줄 = 흙(자갈·점토·석회질·점판암·화강암), 칸 = 품종(카베르네·메를로·피노 누아·시라·샤르도네·리슬링)
    //   실제 명산지의 짝: 자갈-카베르네(보르도 메독), 점토-메를로(포므롤), 석회질-피노 누아·샤르도네(부르고뉴), 점판암-리슬링(모젤), 화강암-시라(론 북부)
    static readonly int[,] SoilMatch = {
        {  30,  15, -15,  15,   0,   0 },   // 자갈
        {   0,  30,   0, -15,  15, -15 },   // 점토
        { -15,   0,  30,   0,  30,  15 },   // 석회질
        {   0, -15,  15,   0,   0,  30 },   // 점판암
        {  15,   0,   0,  30,   0,  15 },   // 화강암
    };
    const int BaseQuality = 50;
    // v8: 날씨 6종 (그림 weather_0~5와 같은 순서)
    static readonly string[] WeatherNames = { "맑음", "흐림", "비", "폭염", "서리", "우박" };
    //   계절별 확률(%): 줄 = 봄·여름·가을·겨울, 칸 = 맑음·흐림·비·폭염·서리·우박
    static readonly int[,] WeatherChance = {
        { 35, 25, 25,  0, 15,  0 },   // 봄: 늦서리가 내릴 수 있다
        { 40, 15, 15, 20,  0, 10 },   // 여름: 폭염, 우박
        { 35, 25, 30,  0,  5,  5 },   // 가을: 비가 잦다
        { 25, 35, 15,  0, 25,  0 },   // 겨울: 서리
    };
    // v9: 병충해 4종. 같은 번호의 약이 정답 (노균병-구리, 흰가루병-황, 잿빛곰팡이-잎 제거, 포도나방-페로몬 트랩)
    static readonly string[] PestNames = { "노균병", "흰가루병", "잿빛곰팡이병", "포도나방" };
    static readonly string[] PestSymptoms = {
        "잎 앞면에 노란 기름 같은 반점,\n뒷면에는 흰 솜털이 보입니다.",
        "잎과 송이가 밀가루를 뿌린 듯\n흰 가루로 덮였습니다.",
        "축축한 송이에 회색 곰팡이가\n피어 포도알이 무릅니다.",
        "송이에 구멍이 뚫리고\n작은 애벌레가 보입니다.",
    };
    static readonly string[] CureNames = { "구리 살포", "황 살포", "잎 제거", "페로몬 트랩" };
    const int CureCost = 15;
    const int PestDamage = 5;     // 병이 있는 동안 달마다 깎이는 품질
    const int PestChance = 60;    // 비가 온 달에 병이 생길 확률(%)
    // v11: 품종별 좋은 당도(Brix)·산도(g/L) 범위 (카베르네·메를로·피노 누아·시라·샤르도네·리슬링)
    //   리슬링·샤르도네는 산도가 살아 있을 때 일찍, 카베르네·시라는 당도가 충분히 오른 뒤 늦게 따는 것이 좋다
    static readonly float[] SugarMin = { 22f, 21f, 20.5f, 22.5f, 20f, 19.5f };
    static readonly float[] SugarMax = { 24.5f, 23.5f, 23f, 25f, 22.5f, 21.5f };
    static readonly float[] AcidMin = { 5.5f, 6f, 6.3f, 5f, 6.7f, 7.2f };
    static readonly float[] AcidMax = { 7f, 7.5f, 7.8f, 6.5f, 8.2f, 8.7f };
    const int RipeBonus = 5;      // 당도·산도 하나가 범위 안이면 품질 +5
    // v12: 효모와 발효 온도
    static readonly string[] YeastNames = { "배양 효모", "과일향 효모", "토착 효모" };
    static readonly string[] YeastInfo = { "안정적 · ±0", "청포도 +6 · 적포도 +2", "+8 · 실패 위험 25%" };
    static readonly string[] TempNames = { "저온 15°C", "중온 22°C", "고온 28°C" };
    static readonly string[] TempInfo = { "청 +6 · 적 -4", "±0", "적 +6 · 청 -6" };
    static readonly int[] TempWhite = { 6, 0, -6 };   // 청포도: 낮은 온도에서 천천히 → 향이 살아 있음
    static readonly int[] TempRed = { -4, 0, 6 };     // 적포도: 높은 온도 → 껍질에서 색·타닌이 잘 우러남
    const int WildYeastBonus = 8, WildYeastFail = 25, FailPenalty = -15;
    // v13: 숙성 용기. 절정(몇 달째에 최고인지)과 최고 보너스가 다르다
    static readonly string[] BarrelNames = { "스테인리스", "아메리칸 오크", "프렌치 오크" };
    static readonly int[] BarrelPeak = { 2, 5, 9 };      // 스테인리스는 금방, 프렌치 오크는 오래 기다려야 절정
    static readonly int[] BarrelBest = { 4, 10, 16 };    // 절정 때 품질 보너스
    const int AgingDrop = 3;                             // 절정이 지나면 달마다 깎이는 품질
    const int GraphMonths = 16;                          // 그래프에 보여 줄 달 수
    // v14: 주문 손님 4종. 많이 사는 손님은 조건이 쉽고 싸게, 적게 사는 손님은 조건이 까다롭고 비싸게
    static readonly string[] CustomerNames = { "동네 마트", "레스토랑", "수출상", "와인 수집가" };
    static readonly int[] CustomerMinQty = { 4, 2, 6, 1 };
    static readonly int[] CustomerMaxQty = { 6, 4, 10, 2 };
    static readonly int[] CustomerMinQuality = { 40, 60, 55, 80 };
    static readonly float[] CustomerPriceRate = { 1.1f, 1.6f, 1.4f, 2.5f };   // 품종 기본값의 몇 배를 주는지
    // v31: 손님 종류마다 좋아할 수 있는 병 모양(0 보르도 1 부르고뉴 2 알자스)과 유리 색(0 초록 1 갈색 2 검정 3 투명 4 파랑) 후보
    static readonly int[][] CustomerShapes = { new[] { 0, 1, 2 }, new[] { 1, 0 }, new[] { 2, 0 }, new[] { 0 } };
    static readonly int[][] CustomerGlass = { new[] { 3, 0 }, new[] { 0, 1 }, new[] { 4, 3 }, new[] { 2, 1 } };
    const float MatchBonus = 0.15f;   // 취향 하나 맞을 때마다 +15%
    const int CollectorReputation = 20;   // v15: 이 명성부터 수집가 주문이 나온다
    const int FireCost = 8, NetCost = 40;   // v16: 불 피우기, 우박 그물 값
    // v17: 품평회
    static readonly string[] JudgeNames = { "산도파 심사위원", "타닌파 심사위원", "향파 심사위원" };
    static readonly string[] JudgeLikes = { "상큼한 산미를 좋아함", "묵직한 레드를 좋아함", "풍부한 향과 오크 숙성을 좋아함" };
    static readonly string[] MedalNames = { "금상", "은상", "동상" };
    static readonly int[] MedalScore = { 93, 88, 83 };
    static readonly int[] MedalPrize = { 200, 100, 50 };
    static readonly int[] MedalFame = { 20, 10, 5 };
    const int ClearYears = 5;
    // v18: 업적 이름과 조건 설명
    static readonly string[] AchieveNames = { "첫 빈티지", "흙 박사", "명의", "완벽한 타이밍", "토착 효모의 승리", "인내의 미학", "첫 납품", "평론가의 찬사", "날씨를 읽는 자", "첫 메달", "세계 최고의 와인", "라벨 장인" };
    static readonly string[] AchieveInfo = {
        "처음으로 포도를 수확했다", "흙과 가장 잘 맞는 품종을 심었다", "병충해를 처음 치료했다", "당도·산도가 모두 좋을 때 수확했다",
        "토착 효모로 품질 80 이상 와인을 만들었다", "숙성 절정에 딱 맞춰 와인을 꺼냈다", "주문 손님에게 처음 납품했다", "평론가에게 90점 이상을 받았다",
        "기상 대응으로 서리나 우박을 막았다", "품평회에서 처음 상을 받았다", "품평회 금상을 받았다", "내 라벨을 3개 인쇄했다" };
    const int AchieveReward = 20;
    const float ToastSeconds = 3f;
    // v20: 병 디자인 선택지
    static readonly string[] BottleNames = { "보르도", "부르고뉴", "알자스" };
    static readonly string[] GlassNames = { "초록", "갈색", "검정", "투명", "파랑" };   // v29: 실제로 많이 쓰는 유리 색 5종
    static readonly Color[] GlassColors = { new Color(0.25f, 0.42f, 0.22f), new Color(0.55f, 0.33f, 0.12f), new Color(0.12f, 0.14f, 0.1f), new Color(0.82f, 0.88f, 0.9f), new Color(0.15f, 0.3f, 0.7f) };   // 버튼 색
    static readonly string[] LabelNames = { "샤토", "포도 덩굴", "금빛 문장", "모던", "수채 풍경", "빈티지 지도" };   // v29: 라벨 디자인 6종
    // 라벨 그림마다 이름을 쓰라고 비워 둔 칸 (왼, 오른, 아래, 위 · 0~1, 아래가 0). 글자는 이 칸을 넘지 않는다
    static readonly Vector4[] LabelBox = { new Vector4(0.07f, 0.93f, 0.30f, 0.46f), new Vector4(0.25f, 0.75f, 0.40f, 0.60f), new Vector4(0.07f, 0.93f, 0.32f, 0.46f), new Vector4(0.07f, 0.93f, 0.41f, 0.59f), new Vector4(0.09f, 0.91f, 0.40f, 0.56f), new Vector4(0.09f, 0.91f, 0.38f, 0.54f) };
    static readonly Color[] LabelNameColors = { new Color(0.3f, 0.2f, 0.12f), new Color(0.35f, 0.15f, 0.3f), new Color(0.95f, 0.8f, 0.4f), new Color(0.15f, 0.15f, 0.15f), new Color(0.25f, 0.2f, 0.3f), new Color(0.35f, 0.22f, 0.1f) };   // 라벨 위 이름 글자색
    //   라벨이 붙는 자리 (병 그림 안에서의 비율: x 시작·끝, y 시작·끝). 병 모양마다 몸통 높이와 폭이 달라서 다르다
    static readonly int[] ForecastAccuracy = { 100, 90, 70, 50 };   // 이번 달, 1달 뒤, 2달 뒤, 3달 뒤 예보가 맞을 확률(%)

    // 씬에서 연결하는 UI (건물 순서: 0 포도밭, 1 양조장, 2 숙성고, 3 판매소)
    public Button[] buildings;
    public GameObject[] panels;
    public Button[] closeButtons;
    public Text hudText;
    public Text fieldText, wineryText, cellarText, shopText;
    public Button harvestButton, makeWineButton, sellButton;
    public Button[] varietyButtons;  // v4: 품종 6개 버튼 (누르면 그 품종을 심는다)
    public Image vineImage;          // v3: 포도밭 창의 포도나무 그림
    public Button soilButton;        // v6: 토양 분석 버튼
    public Text soilTypeText;        // v6: 흙 종류
    public Image[] soilBars;         // v6: 배수·비옥도·석회질 막대
    public Text[] soilValues;        // v6: 배수·비옥도·석회질·pH 숫자
    public Image weatherIcon;        // v8: 이번 달 날씨 그림
    public Text weatherText;         // v8: 이번 달 날씨 이름과 올해 날씨 점수
    public Image[] forecastIcons;    // v8: 1·2·3달 뒤 예보 그림
    public Text[] forecastTexts;     // v8: 예보 달과 정확도
    public Sprite[] weatherSprites;  // v8: 0 맑음, 1 흐림, 2 비, 3 폭염, 4 서리, 5 우박
    public GameObject pestBox;       // v9: 병충해 칸 (병이 있을 때만 보임)
    public Image pestImage;          // v9: 증상 그림
    public Text pestText;            // v9: 증상 설명 / 치료 결과
    public Button[] cureButtons;     // v9: 약 4개
    public Sprite[] pestSprites;     // v9: 0 노균병, 1 흰가루병, 2 잿빛곰팡이병, 3 포도나방
    public GameObject ripeBox;       // v10: 당도·산도 칸 (수확 기간에만 보임)
    public Image sugarBar, acidBar;  // v10: 당도·산도 막대
    public Text sugarText, acidText; // v10: 당도·산도 숫자
    public RectTransform sugarBand, acidBand;   // v11: 막대 아래 좋은 범위 띠
    public Button[] yeastButtons;    // v12: 효모 3개
    public Button[] tempButtons;     // v12: 발효 온도 3개
    public Text brewText;            // v12: 예상 품질 / 양조 결과
    public Button[] barrelButtons;   // v13: 숙성 용기 3개
    public Button ageButton, takeOutButton;   // v13: 숙성 시작, 꺼내기
    public Image[] agingBars;        // v13: 달별 품질 보너스 그래프 막대 (16개)
    public Text agingText;           // v13: 숙성 상태 글자
    public Text[] orderTexts;        // v14: 주문 카드 3장의 글자
    public Button[] orderButtons;    // v14: 주문 카드의 납품 버튼
    public Text criticText;          // v15: 평론가 한 줄 평
    public Button fireButton, netButton;   // v16: 서리 대비 불 피우기, 우박 그물
    public Text guardText;           // v16: 기상 대응 결과 글자
    public GameObject contestPanel;  // v17: 품평회 창
    public Text contestText;         // v17: 품평회 안내·결과
    public Text[] judgeTexts;        // v17: 심사위원 3명 카드
    public Button enterButton, skipButton, contestCloseButton;   // v17: 출품, 건너뛰기, 닫기
    public GameObject clearPanel;    // v17: 클리어 화면
    public GameObject reportPanel;   // v27: 연간 결산 창
    public Text reportTitle, reportText, reportProfit, reportIncomeText, reportSpentText;
    public Image reportIncomeBar, reportSpentBar;
    public Button reportCloseButton;
    public GameObject titlePanel;    // v21: 타이틀 화면 (떠 있는 동안 시간이 멈춤)
    public Text clearText;
    public Button clearContinueButton;
    public Text goalText;            // v17: 왼쪽 위 목표
    public CanvasGroup toast;        // v18: 업적 알림 (투명도로 나타났다 사라짐)
    public Text toastText;
    public Button achieveButton;     // v18: 업적 목록 열기
    public GameObject achievePanel;  // v18: 업적 목록 창
    public Text achieveListText;
    public Button achieveCloseButton;
    public Button bookButton;        // v19: 도감 열기
    public GameObject bookPanel;     // v19: 도감 창
    public Button bookCloseButton;
    public Image[] bookCards;        // v19: 품종 카드 6장 바탕
    public Image[] bookIcons;        // v19: 카드 그림
    public Text[] bookTexts;         // v19: 카드 글자
    public Button designButton;      // v20: 판매소의 병 디자인 버튼
    public GameObject designPanel;   // v20: 병 디자인 창
    public Button designCloseButton;
    public Button[] shapeButtons, glassButtons, labelButtons;   // v20: 선택 버튼 (v29: 유리 5개, 라벨 6개)
    public Sprite[] bottleArt;       // v29: 힉스필드 병 그림 15장 (모양 × 5 + 유리 색)
    public Sprite[] labelArt;        // v29: 힉스필드 라벨 그림 6장
    public Vector4[] labelAreas;     // v29: 병 그림마다 라벨이 붙을 자리 (그림 기준 비율: 왼쪽, 오른쪽, 아래, 위). 병 몸통을 재서 미리 계산해 둠
    public Image[] bottleImages;     // v20: 병 그림 (디자인 창의 큰 병, 판매소의 작은 병). 자식 0 = 라벨(그 안에 이름 글자), 1 = 마개(v29부터 그림에 포함돼 숨김)
    public Text designText;
    public Button[] plotButtons;     // v23: 지도 위 밭 8칸 (0번 밭은 포도밭 건물)
    public Text[] plotTags;          // v23: 밭 이름표 (매물 값 / 품종 / 병충해)
    public GameObject buyPanel;      // v23: 밭 사기 창
    public Text buyText;
    public Button buyButton, buyCloseButton;
    public Text vineyardTitle;
    public Text climateText;
    public AudioClip bgmClip;        // v26: 배경 음악 (힉스필드 60초 곡)
    public Button soundButton;       // v26: 소리 켜기/끄기
    public Button continueButton;    // v25: 타이틀의 이어하기
    public Text continueInfo;        // v25: 저장된 날짜·돈
    public Text saveText;            // v25: '자동 저장됨' 표시
    float saveShown = -1f;           // v25: 저장 표시가 뜬 뒤 지난 시간         // v24: 포도밭 창의 '이 땅의 특징'       // v23: 포도밭 창 제목 (몇 번 밭인지)
    public Sprite[] vineStages;      // v3: 0 빈 지지대, 1 싹, 2 덩굴, 3 꽃, 4 초록 포도, 5 익은 적포도, 6 익은 청포도
    // v2 달력
    public Image background, backgroundFade;   // 지금 배경, 그 위에 서서히 나타나는 다음 계절 배경
    public Sprite[] seasonBackgrounds;         // 0 봄, 1 여름, 2 가을, 3 겨울
    public Text dateText;
    public Image monthBar;                      // 이번 달이 얼마나 지났는지 막대

    const int StartMoney = 1000000;   // 시연용: 밭·통 선반·라벨 등 구매 기능을 바로 보여 줄 수 있게 100만 G로 시작 (원래 100)
    int money = StartMoney;   // v42: 포도·와인 개수와 품질은 묶음별로 WineShelf.cs에 있다
    int lastQuality = 0;                          // v7: 올해 딴 포도 품질
    int day = 1;                                  // v10: 이번 달 며칠 (1~30)
    float pickedSugar, pickedAcid;                // v10: 수확할 때의 당도·산도
    int pickedBonus;                              // v11: 수확 시기 보너스
    int yeast = 0, temp = 1;                      // v12: 고른 효모·온도 (처음엔 배양 효모, 중온)
    string brewMessage = "";                      // v12: 마지막 양조 결과
    // v37: 숙성 칸 4개 중 slotCount개를 쓸 수 있다. 아래 이름들은 '지금 고른 칸'의 값 (예: agingWine → slots[slot].wine)
    [System.Serializable]
    class AgingSlot { public int barrel = 1, wine, months; public float quality; public Batch info = new Batch(); }   // v42: info = 어떤 와인을 넣었는지
    AgingSlot[] slots = { new AgingSlot(), new AgingSlot(), new AgingSlot(), new AgingSlot() };
    int slotCount = 1, slot = 0;
    int ageAmount = 0;                            // v37: 넣을 병 수 (0이면 가진 와인 전부)
    static readonly int[] SlotPrices = { 80, 150, 250 };   // 2·3·4번째 칸 값
    public Button[] slotTabs;                     // v37: 숙성 칸 카드 4장 (잠긴 칸을 누르면 산다)
    public Button amountMinus, amountPlus;
    public Text amountText;
    int barrel { get => slots[slot].barrel; set => slots[slot].barrel = value; }         // v13: 고른 숙성 용기
    int agingWine { get => slots[slot].wine; set => slots[slot].wine = value; }          // v13: 숙성 중인 와인 병 수 (0이면 숙성 안 함)
    float agingQuality { get => slots[slot].quality; set => slots[slot].quality = value; } // v13: 넣을 때의 와인 품질
    int agingMonths { get => slots[slot].months; set => slots[slot].months = value; }    // v13: 숙성한 달 수
    int[] orderCustomer = new int[3], orderQty = new int[3], orderMinQuality = new int[3], orderPrice = new int[3];   // v14: 주문 3개
    int[] orderShape = new int[3], orderGlass = new int[3];   // v31: 주문 손님이 좋아하는 병 모양·유리 색
    public Image[] orderBottles;                               // v31: 주문 카드의 원하는 병 그림
    bool[] orderDone = new bool[3];               // v14: 납품을 마친 주문
    int reputation = 0;                           // v15: 명성 0~100
    bool needsReview = false;                     // v15: 아직 평론가가 맛보지 않은 새 와인이 있는가
    string criticMessage = "";                    // v15: 마지막 평론
    int fireMonth = 0;                            // v16: 불을 피워 둔 달 (0이면 없음)
    bool hailNet = false;                         // v16: 우박 그물을 설치했는가
    string guardMessage = "";                     // v16: 이번 달 기상 대응 결과
    // v17: 와인의 특징 (심사위원 취향 비교용, 마지막에 만든 와인 기준)
    // (v42: 와인 특징·빈티지는 고른 와인 묶음의 값 → WineShelf.cs)
    int bottleShape = 0, glassColor = 0, labelDesign = 0;   // v20: 고른 병 디자인 (v29: 라벨 색 → 라벨 디자인)   // wineOak: -1 숙성 안 함, 0 스테인리스, 1 아메리칸, 2 프렌치
    bool contestEntered = false;                  // v17: 올해 출품했는가
    bool cleared = false;                         // v17: 클리어했는가
    int bestMedal = -1;                           // v17: 받은 가장 좋은 상 (0 금 1 은 2 동)
    bool[] achieved = new bool[12];               // v18: 업적 달성 여부
    List<int> toastQueue = new List<int>();       // v18: 보여 줄 알림 차례 (한꺼번에 여러 개 달성해도 하나씩)
    float toastTimer = -1f;                       // v18: 지금 알림이 뜬 지 몇 초 (음수면 없음)
    // v19: 도감 기록 (품종 번호마다 한 칸)
    int[] bookDesign = new int[6];                // v29: 최고 기록 와인의 병 디자인 (모양×100 + 유리×10 + 라벨)
    int[] bookBottles = new int[6];               // 지금까지 만든 병 수 (0이면 빈칸)
    int[] bookBest = new int[6];                  // 최고 품질
    int[] bookYear = new int[6], bookWeather = new int[6], bookYeast = new int[6], bookTemp = new int[6], bookOak = new int[6];   // 최고 기록을 낸 해의 조건
    int[] weather = new int[4];                   // v8: 진짜 날씨. [0] 이번 달, [1~3] 1~3달 뒤 (미리 정해 둔다)
    int[] forecast = new int[4];                  // v8: 예보 (틀릴 수 있다)
    int year = 1, month = 3;      // v2: 1년차 3월에 시작
    // v23: 밭 9칸과 지금 고른 밭 번호. 아래 이름들은 '지금 고른 밭'의 값을 읽고 쓴다 (예: sugar → fields[current].sugar)
    Field[] fields = new Field[9];
    int current = 0;
    Field F => fields[current];
    bool planted { get => F.planted; set => F.planted = value; }
    bool soilAnalyzed { get => F.soilAnalyzed; set => F.soilAnalyzed = value; }
    bool harvestedThisYear { get => F.harvestedThisYear; set => F.harvestedThisYear = value; }
    int variety { get => F.variety; set => F.variety = value; }
    int soil => F.soil;
    float drainage => F.drainage;
    float fertility => F.fertility;
    float lime => F.lime;
    float ph => F.ph;
    float sugar { get => F.sugar; set => F.sugar = value; }
    float acid { get => F.acid; set => F.acid = value; }
    int pest { get => F.pest; set => F.pest = value; }
    int pestScore { get => F.pestScore; set => F.pestScore = value; }
    int weatherScore { get => F.weatherScore; set => F.weatherScore = value; }
    string pestMessage { get => F.pestMessage; set => F.pestMessage = value; }
    int Region => PlotRegion[current];
    YearStats stats = new YearStats(), lastStats, beforeStats;   // v27: 올해 기록, 결산할 지난해, 그 전 해 (비교용)
    List<int> histProfit = new List<int>(), histRep = new List<int>(), histQuality = new List<int>();   // v28: 해마다의 기록
    public Button statsButton, statsCloseButton;   // v28
    public GameObject statsPanel;
    public RectTransform[] graphAreas;             // v28: 그래프 3개 (순이익·명성·품질)
    public Text statsEmptyText;
    int lastMoney = 100;                                         // v27: 지난 프레임의 돈 (차이로 수입·지출을 센다)             // v24: 지금 고른 밭의 지역
    string buyMessage = "";
    float monthTimer = 0f, fadeTimer = -1f;   // fadeTimer < 0 이면 배경이 바뀌는 중이 아님
    Sprite[,] seasonBuildings;    // v2 조정: [건물 번호, 계절] 받침 색을 바꾼 건물 그림

    void Awake()
    {
        // 한글 글꼴: 컴퓨터에 깔린 글꼴을 빌려 쓴다 (맥: 애플 SD 고딕, 윈도우: 맑은 고딕)
        Font font = Font.CreateDynamicFontFromOSFont(new[] { "Apple SD Gothic Neo", "AppleGothic", "Malgun Gothic", "Arial" }, 32);
        foreach (Text t in GetComponentsInChildren<Text>(true))
        {
            t.font = font;
            if (t.color.r < 0.5f) t.fontStyle = FontStyle.Bold;   // 밝은 바탕 위 어두운 글자는 굵게 (가는 글꼴이 흐려 보이지 않게)
        }
    }

    void Start()
    {
        CheckSceneLinks();   // 씬 연결이 빠졌으면 한 번만 알려 준다 (SceneCheck.cs)
        // 건물을 누르면 그 건물 창만 열린다. i를 따로 복사해 두어야 버튼마다 자기 번호를 기억한다
        for (int i = 0; i < buildings.Length; i++)
        {
            int k = i;
            buildings[i].onClick.AddListener(() => { if (k == 0 && !MapView.Dragged) current = 0; if (k == 1) EnterWinery(); else if (k == 2) EnterCellar(); else if (k == 3) EnterShop(); else Open(k); });   // v39: 숙성고도 내부 화면으로   // v38: 양조장은 내부 화면으로   // v23: 포도밭 건물 = 0번 밭
            closeButtons[i].onClick.AddListener(() => Open(-1));
            // 투명한 부분은 눌리지 않게 (그림이 있는 곳만 버튼)
            buildings[i].GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f;
        }
        // v8: 이번 달과 앞으로 3달 날씨를 미리 정해 둔다
        for (int i = 0; i < 4; i++) weather[i] = RollWeather(month + i);
        MakeForecast();

        for (int i = 0; i < varietyButtons.Length; i++)
        {
            int k = i;
            varietyButtons[i].onClick.AddListener(() => Plant(k));
            // v5: 버튼에 품종 특징을 적는다 (수확 시기 · 수확량 · 1병 값)
            varietyButtons[i].GetComponentInChildren<Text>().text = "<b>" + Varieties[i] + "</b>\n<size=21>수확 " + RipeText(i) + "\n" + HarvestAmount[i] + "송이 · 1병 " + WinePrice[i] + "G</size>";
        }
        harvestButton.onClick.AddListener(DoHarvest);
        soilButton.onClick.AddListener(AnalyzeSoil);
        for (int i = 0; i < cureButtons.Length; i++)
        {
            int k = i;
            cureButtons[i].onClick.AddListener(() => Cure(k));
            cureButtons[i].GetComponentInChildren<Text>().text = CureNames[i] + "\n<size=19>" + CureCost + "G</size>";
        }
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            barrelButtons[i].onClick.AddListener(() => { if (agingWine == 0) barrel = k; });   // 숙성 중에는 못 바꿈
            barrelButtons[i].GetComponentInChildren<Text>().text = BarrelNames[i] + "\n<size=19>" + BarrelPeak[i] + "달째 절정 · 최고 +" + BarrelBest[i] + "</size>";
        }
        ageButton.onClick.AddListener(StartAging);
        fireButton.onClick.AddListener(BuyFire);
        achieveButton.onClick.AddListener(() => achievePanel.SetActive(true));
        bookButton.onClick.AddListener(() => bookPanel.SetActive(true));
        // v20: 병 디자인
        designButton.onClick.AddListener(() => designPanel.SetActive(true));
        designCloseButton.onClick.AddListener(() => designPanel.SetActive(false));
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            shapeButtons[i].onClick.AddListener(() => bottleShape = k);
            shapeButtons[i].GetComponentInChildren<Text>().text = BottleNames[i];
        }
        for (int i = 0; i < 5; i++)
        {
            int k = i;
            glassButtons[i].onClick.AddListener(() => glassColor = k);
            glassButtons[i].image.color = GlassColors[i];
            glassButtons[i].GetComponentInChildren<Text>().text = GlassNames[i];
            glassButtons[i].GetComponentInChildren<Text>().color = i == 3 ? new Color(0.25f, 0.15f, 0.1f) : Color.white;
        }
        for (int i = 0; i < 6; i++)   // v29: 라벨 버튼에는 라벨 그림을 작게 보여 준다
        {
            int k = i;
            labelButtons[i].onClick.AddListener(() => labelDesign = k);
            labelButtons[i].image.sprite = labelArt[i];
            labelButtons[i].image.color = Color.white;
            labelButtons[i].GetComponentInChildren<Text>().text = LabelNames[i];
        }
        bookCloseButton.onClick.AddListener(() => bookPanel.SetActive(false));
        statsButton.onClick.AddListener(OpenStats);                                // v28
        statsCloseButton.onClick.AddListener(() => statsPanel.SetActive(false));
        statsPanel.SetActive(false);
        achieveCloseButton.onClick.AddListener(() => achievePanel.SetActive(false));
        toast.alpha = 0f;
        enterButton.onClick.AddListener(EnterContest);
        skipButton.onClick.AddListener(() => contestPanel.SetActive(false));
        contestCloseButton.onClick.AddListener(() => contestPanel.SetActive(false));
        clearContinueButton.onClick.AddListener(() => clearPanel.SetActive(false));
        for (int i = 0; i < 3; i++) judgeTexts[i].text = "<b>" + JudgeNames[i] + "</b>\n<size=19>" + JudgeLikes[i] + "</size>";
        netButton.onClick.AddListener(BuyNet);
        for (int i = 0; i < 3; i++) { int k = i; orderButtons[i].onClick.AddListener(() => Deliver(k)); }
        MakeOrders();
        takeOutButton.onClick.AddListener(TakeOut);
        for (int i = 0; i < 4; i++) { int k = i; slotTabs[i].onClick.AddListener(() => ClickSlot(k)); }   // v37
        amountMinus.onClick.AddListener(() => ageAmount = Mathf.Max(1, AgeAmount() - 1));
        amountPlus.onClick.AddListener(() => ageAmount = Mathf.Min(wine, AgeAmount() + 1));
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            yeastButtons[i].onClick.AddListener(() => yeast = k);
            tempButtons[i].onClick.AddListener(() => temp = k);
            yeastButtons[i].GetComponentInChildren<Text>().text = YeastNames[i] + "\n<size=19>" + YeastInfo[i] + "</size>";
            tempButtons[i].GetComponentInChildren<Text>().text = TempNames[i] + "\n<size=19>" + TempInfo[i] + "</size>";
        }

        // v6: 밭의 흙을 정한다. 종류는 무작위, 수치는 그 종류의 평균에서 조금씩 흔들어 밭마다 다르게
        // v23: 밭 9칸 모두. 지역마다 잘 나오는 흙이 있다 (70%는 그 흙, 30%는 아무 흙)
        for (int i = 0; i < fields.Length; i++)
        {
            var f = new Field();
            f.owned = i == 0;
            f.price = PlotPrices[i];
            f.soil = PlotSoil[i] >= 0 && Random.Range(0, 100) < 70 ? PlotSoil[i] : Random.Range(0, SoilNames.Length);
            f.drainage = Mathf.Clamp(SoilDrainage[f.soil] + Random.Range(-10f, 10f), 0f, 100f);
            f.fertility = Mathf.Clamp(SoilFertility[f.soil] + Random.Range(-10f, 10f), 0f, 100f);
            f.lime = Mathf.Clamp(SoilLime[f.soil] + Random.Range(-8f, 8f), 0f, 100f);
            f.ph = SoilPH[f.soil] + Random.Range(-0.3f, 0.3f);
            fields[i] = f;
        }
        for (int i = 0; i < plotButtons.Length; i++)
        {
            int k = i + 1;
            plotButtons[i].onClick.AddListener(() => ClickPlot(k));
        }
        buyButton.onClick.AddListener(BuyPlot);
        // v26: 소리. 모든 버튼에 '틱' 소리를 붙이고, 소리 버튼은 켜기/끄기
        StartWorkshop();   // v30
        StartTutorialSystem();   // v32
        StartMenu();             // v33
        StartTooltips();         // v34
        StartEffects();          // v35
        StartAlerts();           // v36
        StartWinery();           // v38
        StartCellar();           // v39
        StartShop();             // v40
        StartShelf();            // v42 (스킨이 입혀지도록 StartSkin 앞에)
        StartSkin();             // v41 (모든 UI가 만들어진 뒤 마지막에)
        gameObject.AddComponent<Sound>().Init(bgmClip);
        foreach (Button b in GetComponentsInChildren<Button>(true)) b.onClick.AddListener(() => Sound.Play("click"));
        soundButton.onClick.AddListener(Sound.Toggle);
        continueButton.onClick.AddListener(() => { if (Load()) titlePanel.GetComponent<TitleScreen>().Close(); });   // v25
        continueInfo.text = "";
        reportCloseButton.onClick.AddListener(() => reportPanel.SetActive(false));   // v27
        reportPanel.SetActive(false);
        saveText.color = new Color(1f, 1f, 1f, 0f);
        buyCloseButton.onClick.AddListener(() => buyPanel.SetActive(false));
        buyPanel.SetActive(false);
        makeWineButton.onClick.AddListener(MakeWine);
        sellButton.onClick.AddListener(Sell);
        Open(-1);
        background.sprite = seasonBackgrounds[Season(month)];
        backgroundFade.color = new Color(1f, 1f, 1f, 0f);

        // 건물마다 계절별 그림을 미리 만들어 둔다 (봄·여름은 원래 그림)
        seasonBuildings = new Sprite[buildings.Length, 4];
        for (int i = 0; i < buildings.Length; i++)
        {
            Sprite original = buildings[i].image.sprite;
            seasonBuildings[i, 0] = original;
            seasonBuildings[i, 1] = original;
            seasonBuildings[i, 2] = Recolor(original, 2);
            seasonBuildings[i, 3] = Recolor(original, 3);
        }
        SetBuildingSeason(Season(month));
    }

    // 픽셀 색을 색상(H, 0~360도)·채도(S)·밝기(V)로 나눠서 무엇인지 가린 뒤 계절 색으로 바꾼 새 그림을 만든다.
    //   잔디(50~74도, 노란 기 도는 초록) / 잎·덤불(74~170도, 푸른 초록) / 포도송이(260~350도 보라, 42~50도 진한 노랑)
    // 밝기는 그대로 두기 때문에 그림의 명암이 살아 있다
    static Sprite Recolor(Sprite src, int season)
    {
        Color snow = new Color(0.93f, 0.96f, 1f);
        Color[] px = src.texture.GetPixels();
        for (int i = 0; i < px.Length; i++)
        {
            if (px[i].a < 0.5f) continue;
            Color.RGBToHSV(px[i], out float h, out float s, out float v);
            float deg = h * 360f;
            Color c;
            if (deg >= 50f && deg < 74f && s >= 0.25f)          // 잔디
            {
                if (season == 2) c = Color.HSVToRGB(38f / 360f, Mathf.Min(1f, s * 1.15f), Mathf.Min(1f, v * 1.1f));   // 가을: 황금빛
                else c = Color.Lerp(new Color(v, v, v), snow, 0.75f);                                               // 겨울: 눈
            }
            else if (deg >= 74f && deg < 170f && s >= 0.2f)     // 포도 잎·덤불
            {
                if (season == 2) c = Color.HSVToRGB((deg < 100f ? 22f : 32f) / 360f, Mathf.Min(1f, s * 1.3f), Mathf.Min(1f, v * 1.15f));   // 가을: 주황·붉은 단풍
                else c = Color.Lerp(new Color(v, v, v), snow, 0.6f);                                                                   // 겨울: 눈 덮인 잎
            }
            else if (season == 3 && s >= 0.2f && (deg >= 260f && deg < 350f || deg >= 42f && deg < 50f && s >= 0.5f))   // 겨울엔 포도송이(보라·노랑) 대신 마른 가지색
                c = Color.HSVToRGB(25f / 360f, 0.45f, v * 0.75f);
            else continue;                                     // 나머지(건물·흙·나무 기둥)는 그대로
            c.a = px[i].a;
            px[i] = c;
        }
        var tex = new Texture2D(src.texture.width, src.texture.height, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, src.rect, src.pivot / src.rect.size, src.pixelsPerUnit);
    }

    void SetBuildingSeason(int season)
    {
        for (int i = 0; i < buildings.Length; i++) buildings[i].image.sprite = seasonBuildings[i, season];
    }

    // 달 → 계절 번호 (3~5월 봄, 6~8월 여름, 9~11월 가을, 12~2월 겨울)
    static int Season(int m)
    {
        if (m >= 3 && m <= 5) return 0;
        if (m >= 6 && m <= 8) return 1;
        if (m >= 9 && m <= 11) return 2;
        return 3;
    }

    // 달력: 5초마다 한 달씩 넘기고, 계절이 바뀌면 배경 바꾸기를 시작한다
    void UpdateCalendar()
    {
        if (!contestPanel.activeSelf && !clearPanel.activeSelf && !titlePanel.activeSelf && !reportPanel.activeSelf && !TutorialPausing() && !MenuOpen()) monthTimer += Time.deltaTime;   // v27: 결산 창도   // v17: 품평회·클리어 창, v21: 타이틀 화면이 떠 있으면 시간이 멈춘다
        if (monthTimer >= MonthSeconds)
        {
            monthTimer -= MonthSeconds;
            int before = Season(month);
            month++;
            int keep = current;   // v23: 밭마다 차례로 적용하고 원래 고른 밭으로 돌아온다
            for (current = 0; current < fields.Length; current++)
                if (month > 12) { harvestedThisYear = false; weatherScore = 0; pestScore = 0; pest = -1; sugar = 0f; }   // v3: 새해가 되면 다시 딸 수 있다 (v8·v9·v10: 날씨·병충해·당도도 새로)
            current = keep;
            if (month > 12) { month = 1; year++; OpenReport(); }   // v27: 새해 → 지난해 결산
            // v8: 날씨를 한 칸씩 당기고, 3달 뒤 날씨를 새로 정한 다음 예보를 고친다
            for (int i = 0; i < 3; i++) weather[i] = weather[i + 1];
            weather[3] = RollWeather(month + 3);
            MakeForecast();
            guardMessage = "";   // v16: 지난달 결과는 지운다
            for (current = 0; current < fields.Length; current++)
            {
                weatherScore += WeatherEffect(weather[0]);
                UpdatePest();
            }
            current = keep;
            foreach (AgingSlot a in slots) if (a.wine > 0) a.months++;   // v13: 숙성 중이면 한 달 더 묵는다 (v37: 모든 칸)
            if (month == 12) OpenContest();      // v17: 12월이 되면 품평회
            Save();                              // v25: 달이 바뀔 때마다 자동 저장
            if (Season(month) != before)
            {
                backgroundFade.sprite = seasonBackgrounds[Season(month)];
                MakeOrders();   // v14: 계절이 바뀌면 새 주문
                fadeTimer = 0f;
            }
        }

        // 배경 바꾸기: 새 계절 그림을 위에 겹쳐 놓고 투명도를 0 → 1로 올린 뒤, 아래 그림과 바꿔 끼운다
        if (fadeTimer >= 0f)
        {
            fadeTimer += Time.deltaTime;
            float a = Mathf.Clamp01(fadeTimer / FadeSeconds);
            backgroundFade.color = new Color(1f, 1f, 1f, a);
            if (a >= 0.5f) SetBuildingSeason(Season(month));   // 배경이 반쯤 바뀌었을 때 건물 받침도 바꾼다
            if (a >= 1f)
            {
                background.sprite = backgroundFade.sprite;
                backgroundFade.color = new Color(1f, 1f, 1f, 0f);
                fadeTimer = -1f;
            }
        }

        // v10: 한 달(5초)을 30일로 나눠 오늘이 며칠인지 구하고, 날이 바뀌면 포도가 하루만큼 익는다
        int today = Mathf.Min(30, (int)(monthTimer / MonthSeconds * 30f) + 1);
        if (today != day)
        {
            day = today;
            int keep = current;
            for (current = 0; current < fields.Length; current++) Ripen();   // v23: 모든 밭의 포도가 하루만큼 익는다
            current = keep;
        }
        dateText.text = year + "년차  " + month + "월 " + day + "일  ·  " + SeasonNames[Season(month)];
        monthBar.fillAmount = monthTimer / MonthSeconds;
    }

    // v8: 그 달의 계절 확률표에 따라 날씨 하나를 뽑는다 (주사위 0~99를 굴려 칸을 차례로 빼 나간다)
    int RollWeather(int m)
    {
        int season = Season((m - 1) % 12 + 1);
        int dice = Random.Range(0, 100);
        for (int w = 0; w < WeatherNames.Length; w++)
        {
            dice -= WeatherChance[season, w];
            if (dice < 0) return w;
        }
        return 0;
    }

    // v8: 예보 = 정확도만큼은 진짜 날씨, 나머지는 그 계절의 아무 날씨 (먼 달일수록 자주 틀린다)
    void MakeForecast()
    {
        for (int i = 0; i < 4; i++)
            forecast[i] = Random.Range(0, 100) < ForecastAccuracy[i] ? weather[i] : RollWeather(month + i);
    }

    // v8: 이번 달 날씨가 포도 품질에 주는 점수. 심어 두었고, 싹이 튼 뒤 ~ 수확 전일 때만 센다
    int WeatherEffect(int w)
    {
        if (!planted || harvestedThisYear || month < 3 || month > RipeMonth[variety] + 1) return 0;
        bool ripening = IsRipeMonth();
        if (w == 0) return Region == 1 ? 3 : 2;                 // 맑음: 햇볕이 잘 들어 당도↑ (v24: 남향 언덕은 +1 더)
        if (w == 2) return ripening ? -4 : -1;                  // 비: 익을 때 오면 포도가 물러지고 곰팡이
        if (w == 3) return ripening ? (Region == 2 ? 0 : -2) : 1;   // 폭염: 여름엔 당도↑, 익을 때는 산도가 너무 떨어짐 (v24: 서늘한 고원은 피해 없음)
        if (w == 4 && month <= 5 && fireMonth == month) { guardMessage = "불을 피워 서리를 막았습니다!"; Achieve(8); return 0; }   // v16
        if (w == 4) return month <= 5 ? (Region == 3 ? -4 : Region == 4 ? -12 : -8) : 0;   // 서리: 봄 새싹이 얼어 죽음 (v24: 숲 옆 절반, 강가 1.5배)
        if (w == 5 && hailNet) { guardMessage = "그물이 우박을 막았습니다!"; Achieve(8); return 0; }                              // v16
        if (w == 5) return Region == 3 ? -3 : -6;               // 우박: 송이가 깨짐 (v24: 숲 옆 절반)
        return 0;                                               // 흐림: 영향 없음
    }

    // v9: 달이 바뀔 때 병충해. 이미 병이 있으면 품질이 깎이고, 없으면 비 온 달에 확률로 생긴다
    void UpdatePest()
    {
        if (pest < 0) pestMessage = "";   // 지난달 치료 결과 글자는 지운다
        bool growing = planted && !harvestedThisYear && month >= 5 && month <= RipeMonth[variety] + 1;
        if (!growing) return;
        if (pest >= 0) { pestScore -= PestDamage; return; }
        if (weather[0] == 2 && Random.Range(0, 100) < PestChance + (Region == 4 ? RiverPestBonus : 0))   // v24: 강가는 더 잘 생김
        {
            pest = Random.Range(0, PestNames.Length);
            pestMessage = "";
        }
    }

    // v9: 약을 쓴다. 맞으면 낫고, 틀리면 돈만 들고 병은 그대로
    void Cure(int k)
    {
        if (pest < 0 || money < CureCost) return;
        money -= CureCost;
        if (k == pest)
        {
            pestMessage = "치료 성공! " + PestNames[pest] + "이었습니다.";
            Achieve(2);   // v18: 명의
            pest = -1;
        }
        else pestMessage = CureNames[k] + Topic(CureNames[k]) + " 효과가 없습니다. 다른 약을 고르세요.";
    }

    // 받침이 있으면 "은", 없으면 "는" (한글 글자 코드에서 받침 번호를 계산)
    static string Topic(string word) { return (word[word.Length - 1] - 0xAC00) % 28 != 0 ? "은" : "는"; }

    void UpdatePestBox()
    {
        bool sick = pest >= 0;
        pestBox.SetActive(sick || pestMessage != "");
        foreach (Button b in cureButtons) { b.gameObject.SetActive(sick); b.interactable = money >= CureCost; }
        pestImage.gameObject.SetActive(sick);
        string damage = pestScore < 0 ? "  (올해 품질 " + pestScore + ")" : "";
        if (sick) pestText.text = "<b>병충해 발생!</b>" + damage + "\n" + PestSymptoms[pest] + (pestMessage != "" ? "\n<color=#B03030>" + pestMessage + "</color>" : "");
        else pestText.text = "<color=#2E7D32><b>" + pestMessage + "</b></color>" + damage;
        if (sick) pestImage.sprite = pestSprites[pest];
    }

    // v16: 다음 달(봄)에 서리가 올 것 같으면 미리 불을 피울 준비를 한다
    int NextMonth() { return month % 12 + 1; }
    bool CanBuyFire() { return AnyPlanted() && NextMonth() >= 3 && NextMonth() <= 5 && fireMonth != NextMonth() && money >= FireCost; }
    void BuyFire()
    {
        if (!CanBuyFire()) return;
        money -= FireCost;
        fireMonth = NextMonth();
    }

    void BuyNet()
    {
        if (hailNet || money < NetCost) return;
        money -= NetCost;
        hailNet = true;
    }

    void UpdateGuardBox()
    {
        bool spring = NextMonth() >= 3 && NextMonth() <= 5;
        fireButton.interactable = CanBuyFire();
        fireButton.GetComponentInChildren<Text>().text = fireMonth == NextMonth() ? NextMonth() + "월 불 준비 완료" : spring ? NextMonth() + "월 서리 대비\n<size=17>불 피우기 " + FireCost + "G</size>" : "서리 대비\n<size=17>봄(3~5월)에만</size>";
        netButton.interactable = !hailNet && money >= NetCost;
        netButton.GetComponentInChildren<Text>().text = hailNet ? "우박 그물\n<size=17>설치됨</size>" : "우박 그물\n<size=17>" + NetCost + "G (계속 사용)</size>";
        guardText.text = guardMessage != "" ? "<color=#9CFF9C>" + guardMessage + "</color>" : "예보를 보고 대비하세요";
    }

    void UpdateWeatherText()
    {
        weatherIcon.sprite = weatherSprites[weather[0]];
        string score = planted ? "\n올해 날씨 점수 " + (weatherScore >= 0 ? "+" : "") + weatherScore : "";
        weatherText.text = "이번 달  " + WeatherNames[weather[0]] + score;
        for (int i = 1; i < 4; i++)
        {
            forecastIcons[i - 1].sprite = weatherSprites[forecast[i]];
            forecastTexts[i - 1].text = ((month + i - 1) % 12 + 1) + "월\n" + ForecastAccuracy[i] + "%";
        }
    }

    // v10: 하루가 지날 때 포도 성분 변화. 수확 기간 첫날에 시작값을 정하고, 그 뒤로 날마다 당도↑ 산도↓
    void Ripen()
    {
        if (!planted || harvestedThisYear || !IsRipeMonth()) return;
        if (sugar <= 0f)
        {
            sugar = Random.Range(18f, 20f);     // 막 익기 시작한 포도
            acid = Random.Range(8.5f, 9.5f);
            return;
        }
        float rise = Random.Range(0.05f, 0.15f);  // 하루에 당도 0.05~0.15 오름 (두 달이면 약 +6)
        if (weather[0] == 2) rise -= 0.1f;        // 비 오는 달: 포도알에 물이 차서 당도가 덜 오름
        if (Region == 1) rise += 0.04f;           // v24: 남향 언덕은 햇볕이 많아 당도가 더 오름
        float drop = Random.Range(0.04f, 0.1f);
        if (Region == 2) drop *= 0.7f;            // v24: 서늘한 고원은 신맛이 천천히 줄어듦
        sugar = Mathf.Clamp(sugar + rise, 0f, 30f);
        acid = Mathf.Clamp(acid - drop, 3f, 12f);   // 익을수록 신맛이 줄어든다
    }

    // v11: 지금 당도·산도가 좋은 범위 안인가
    bool InSugar() { return sugar >= SugarMin[variety] && sugar <= SugarMax[variety]; }
    bool InAcid() { return acid >= AcidMin[variety] && acid <= AcidMax[variety]; }

    static void SetBand(RectTransform band, float from, float to)
    {
        band.anchorMin = new Vector2(from, band.anchorMin.y);
        band.anchorMax = new Vector2(to, band.anchorMax.y);
        band.offsetMin = new Vector2(0f, band.offsetMin.y);
        band.offsetMax = new Vector2(0f, band.offsetMax.y);
    }

    void UpdateRipeBox()
    {
        bool show = planted && !harvestedThisYear && IsRipeMonth() && sugar > 0f;
        ripeBox.SetActive(show);
        if (!show) return;
        sugarText.text = "당도  " + sugar.ToString("0.0") + " Brix" + (InSugar() ? "  <color=#2E7D32>좋음</color>" : "");
        acidText.text = "산도  " + acid.ToString("0.0") + " g/L" + (InAcid() ? "  <color=#2E7D32>좋음</color>" : "");
        // v11: 좋은 범위를 막대와 같은 비율로 바꿔 띠의 왼쪽·오른쪽 끝을 정한다
        SetBand(sugarBand, Mathf.InverseLerp(15f, 28f, SugarMin[variety]), Mathf.InverseLerp(15f, 28f, SugarMax[variety]));
        SetBand(acidBand, Mathf.InverseLerp(3f, 11f, AcidMin[variety]), Mathf.InverseLerp(3f, 11f, AcidMax[variety]));
        sugarBar.fillAmount = Mathf.InverseLerp(15f, 28f, sugar);   // 15~28 Brix를 막대 0~1로
        acidBar.fillAmount = Mathf.InverseLerp(3f, 11f, acid);      // 3~11 g/L를 막대 0~1로
    }

    // n번 창만 켜고 나머지는 끈다 (-1이면 모두 닫기)
    void Open(int n)
    {
        if (MapView.Dragged) return;   // v22: 지도를 끌다가 건물 위에서 손을 떼면 창을 열지 않는다
        for (int i = 0; i < panels.Length; i++) panels[i].SetActive(i == n);
    }

    void Plant(int k)
    {
        if (planted || !CanPlant() || money < PlantCost) return;
        money -= PlantCost;
        planted = true;
        if (SoilMatch[soil, k] >= 30) Achieve(1);   // v18: 흙 박사
        variety = k;
    }

    // v3: 심기는 봄(3~5월)에만
    bool CanPlant() { return Season(month) == 0; }

    // v3: 수확은 심어 두었고, 9~10월이고, 올해 아직 안 땄을 때만
    bool CanHarvest() { return planted && IsRipeMonth() && !harvestedThisYear; }

    // v5: 지금이 이 품종의 수확 기간(익기 시작한 달 ~ 다음 달)인가
    bool IsRipeMonth() { return month == RipeMonth[variety] || month == RipeMonth[variety] + 1; }

    // v5: 수확 기간 글자 (예: "8~9월")
    static string RipeText(int k) { return RipeMonth[k] + "~" + (RipeMonth[k] + 1) + "월"; }

    // v3: 이번 달 포도나무가 몇 단계인지 (달만 보고 정한다)
    int VineStage()
    {
        if (!planted) return 0;
        if (month == 3 || month == 4) return 1;                    // 싹이 틈
        if (month == 5) return 2;                                  // 잎과 덩굴
        if (month == 6) return 3;                                  // 꽃
        if (IsRipeMonth()) return harvestedThisYear ? 2 : (IsRed[variety] ? 5 : 6);   // 익음: 적포도 5, 청포도 6 (따고 나면 잎만)
        if (month >= 7 && month < RipeMonth[variety]) return 4;   // 익기 전까지 초록 포도
        if (month >= 7 && month <= 10) return 2;                  // 수확 기간이 지남: 잎만 남음
        return 0;                                                  // 11~2월: 잎이 지고 쉼(휴면)
    }

    static readonly string[] StageText = { "잎이 지고 쉬는 중 (휴면)", "싹이 텄습니다", "잎과 덩굴이 자랍니다", "꽃이 피었습니다", "초록 포도가 맺혔습니다", "포도가 다 익었습니다!", "포도가 다 익었습니다!" };

    // v6: 돈을 내고 토양 분석 → 흙 종류와 수치가 보인다
    void AnalyzeSoil()
    {
        if (soilAnalyzed || money < SoilCost) return;
        money -= SoilCost;
        soilAnalyzed = true;
    }

    void UpdateSoilText()
    {
        soilButton.gameObject.SetActive(!soilAnalyzed);
        soilButton.interactable = money >= SoilCost;
        foreach (Transform c in soilButton.transform.parent)   // 분석 전에는 배수·비옥도·석회질·pH 칸을 숨기고 버튼만 보여 준다 (겹침 수정)
            if (c.name.StartsWith("Label") || c.name.StartsWith("BarBg") || c.name.StartsWith("Value")) c.gameObject.SetActive(soilAnalyzed);
        float[] bars = { drainage, fertility, lime };
        for (int i = 0; i < 3; i++)
        {
            soilBars[i].fillAmount = soilAnalyzed ? bars[i] / 100f : 0f;
            soilValues[i].text = soilAnalyzed ? Mathf.RoundToInt(bars[i]).ToString() : "?";
        }
        float shown = Mathf.Round(ph * 10f) / 10f;   // 화면에 보이는 소수 한 자리 값으로 판단
        string acid = shown < 6.5f ? "산성" : shown > 7.5f ? "알칼리성" : "중성";
        soilValues[3].text = soilAnalyzed ? ph.ToString("0.0") + " (" + acid + ")" : "?";
        soilTypeText.text = "흙 종류:  " + (soilAnalyzed ? SoilNames[soil] : "?");
    }

    void DoHarvest()
    {
        if (!CanHarvest()) return;
        // v7: 품질 = 기본 50 + 흙·품종 궁합 + 날씨 점수(v8) + 조금 다른 운(-3~+3)
        pickedBonus = (InSugar() ? RipeBonus : 0) + (InAcid() ? RipeBonus : 0);   // v11: 수확 시기 보너스
        lastQuality = Mathf.Clamp(BaseQuality + SoilMatch[soil, variety] + weatherScore + pestScore + pickedBonus + Random.Range(-3, 4), 0, 100);   // v8: 날씨 점수, v9: 병충해 피해를 더한다
        pest = -1; pestMessage = "";   // v9: 수확하면 그해 병충해는 끝
        int amount = HarvestAmount[variety];
        if (Region == 4) amount = Mathf.RoundToInt(amount * 1.3f);   // v24: 강가는 물이 많아 수확량 +30%
        PutGrapes(variety, amount, lastQuality, weatherScore, acid);   // v42: 품종·해마다 따로 담는다 (같으면 합쳐서 평균)
        stats.grapes += amount;   // v27
        pickedSugar = sugar; pickedAcid = acid; sugar = 0f;   // v10: 딴 날의 당도·산도를 기억하고, 다음 해를 위해 지운다
        harvestedThisYear = true;   // 나무는 그대로 남고, 내년 가을에 또 딴다
        Achieve(0);                              // v18: 첫 빈티지
        if (pickedBonus == RipeBonus * 2) Achieve(3);   // v18: 완벽한 타이밍
        Sound.Play("harvest");   // v26
        Vector3 at = At(harvestButton, buildings[0]);   // v35: 수확한 자리에서 포도가 튀어 오른다
        GrapeBurst(at);
        FloatText("+" + amount + "송이 (품질 " + lastQuality + ")", new Color(0.85f, 0.65f, 1f), at);
    }

    void MakeWine()
    {
        int made = grapes / GrapesPerWine;
        if (made == 0) return;
        // v12: 효모·온도 점수를 더한다. 토착 효모는 주사위를 굴려 25%면 발효 실패
        int yeastScore = YeastScore();
        bool failed = yeast == 2 && Random.Range(0, 100) < WildYeastFail;
        if (failed) yeastScore = FailPenalty;
        float q = Mathf.Clamp(grapeQuality + yeastScore + TempScore(), 0f, 100f);
        brewMessage = failed ? "<color=#B03030>토착 효모 발효 실패! 시큼한 냄새가 납니다 (" + FailPenalty + ")</color>"
                             : "<color=#2E7D32>와인 " + made + "병 완성! 품질 " + Mathf.RoundToInt(grapeQuality) + " → " + Mathf.RoundToInt(q) + "</color>";
        stats.wine += made; stats.bestQuality = Mathf.Max(stats.bestQuality, Mathf.RoundToInt(q));   // v27
        Batch g = CurGrape;   // v42: 고른 포도로 만든 와인을 그 품종·빈티지의 와인 묶음에 넣는다 (포도 품질 + 양조 점수 = 와인 품질)
        PutWine(new Batch { variety = g.variety, year = g.year, weather = g.weather, acid = g.acid, yeast = yeast, temp = temp, oak = -1, quality = q, count = made });
        if (yeast == 2 && !failed && q >= 80f) Achieve(4);   // v18: 토착 효모의 승리
        bookBottles[wineVariety] += made;                         // v19: 도감에 병 수 기록
        Record(q, -1);
        needsReview = true;   // v15: 새 와인 → 다음 판매 때 평론가 시음
        Sound.Play("brew");   // v26
        FloatText("+" + made + "병 (품질 " + Mathf.RoundToInt(q) + ")", failed ? new Color(1f, 0.45f, 0.4f) : new Color(1f, 0.6f, 0.75f), At(makeWineButton, buildings[1]));   // v35
        grapes %= GrapesPerWine;
    }

    // v12: 효모·온도 점수 (심은 품종이 청포도인지 적포도인지에 따라 다르다)
    int YeastScore()
    {
        if (yeast == 1) return IsRed[grapeVariety] ? 2 : 6;
        if (yeast == 2) return WildYeastBonus;
        return 0;
    }
    int TempScore() { return IsRed[grapeVariety] ? TempRed[temp] : TempWhite[temp]; }

    // v28: 통계 창을 열고 그래프 3개를 새로 그린다
    void OpenStats()
    {
        Open(-1);
        statsPanel.SetActive(true);
        statsEmptyText.gameObject.SetActive(histProfit.Count == 0);
        DrawGraph(graphAreas[0], histProfit, new Color(0.35f, 0.62f, 0.3f), "G");
        DrawGraph(graphAreas[1], histRep, new Color(0.85f, 0.6f, 0.15f), "");
        DrawGraph(graphAreas[2], histQuality, new Color(0.55f, 0.2f, 0.35f), "점");
    }

    // v28: 꺾은선 그래프 하나 그리기
    void DrawGraph(RectTransform area, List<int> values, Color color, string unit)
    {
        for (int i = area.childCount - 1; i >= 0; i--) Destroy(area.GetChild(i).gameObject);   // 예전 그림 지우기
        int n = values.Count;
        if (n == 0) return;
        float w = area.rect.width, h = area.rect.height;
        int min = Mathf.Min(0, Mathf.Min(values.ToArray())), max = Mathf.Max(values.ToArray());
        if (max <= min) max = min + 1;
        // 값 → 화면 위치. 가로는 해의 순서, 세로는 최소~최대 사이의 비율
        Vector2[] p = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            float x = n == 1 ? w / 2f : w * i / (n - 1);
            float y = h * (values[i] - min) / (max - min);
            p[i] = new Vector2(x, y);
        }
        if (min < 0) MakeBar(area, new Vector2(0, h * -min / (max - min)), new Vector2(w, h * -min / (max - min)), 2f, new Color(0, 0, 0, 0.25f));   // 0 기준선
        for (int i = 0; i + 1 < n; i++) MakeBar(area, p[i], p[i + 1], 5f, color);   // 점과 점을 잇는 선
        for (int i = 0; i < n; i++)
        {
            var dot = MakeBar(area, p[i], p[i], 16f, color);   // 길이 0짜리 막대 = 점
            dot.sizeDelta = new Vector2(16f, 16f);
            MakeLabel(area, p[i] + new Vector2(0, 26f), values[i] + unit, 22, Color.black);
            MakeLabel(area, new Vector2(p[i].x, -28f), (i + 1) + "년차", 20, new Color(0.4f, 0.32f, 0.26f));
        }
    }

    // v28: a에서 b까지 이어지는 가는 막대 (가운데에 놓고 두 점의 각도만큼 돌린다)
    RectTransform MakeBar(RectTransform parent, Vector2 a, Vector2 b, float thick, Color color)
    {
        var r = new GameObject("Line", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = Vector2.zero;
        r.GetComponent<Image>().color = color;
        r.GetComponent<Image>().raycastTarget = false;
        Vector2 d = b - a;
        r.anchoredPosition = (a + b) / 2f;
        r.sizeDelta = new Vector2(d.magnitude + thick, thick);
        r.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        return r;
    }

    void MakeLabel(RectTransform parent, Vector2 pos, string s, int size, Color color)
    {
        var t = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        t.rectTransform.SetParent(parent, false);
        t.rectTransform.anchorMin = t.rectTransform.anchorMax = Vector2.zero;
        t.rectTransform.anchoredPosition = pos;
        t.rectTransform.sizeDelta = new Vector2(160, 30);
        t.font = reportText.font; t.fontSize = size; t.color = color; t.text = s;
        t.alignment = TextAnchor.MiddleCenter; t.fontStyle = FontStyle.Bold; t.raycastTarget = false;
    }

    static string Signed(int n) { return n >= 0 ? "+" + n : n.ToString(); }

    void UpdateBrewBox()
    {
        // 고른 버튼은 진하게, 나머지는 흐리게
        for (int i = 0; i < 3; i++)
        {
            yeastButtons[i].image.color = new Color(0.45f, 0.32f, 0.6f, i == yeast ? 1f : 0.3f);
            tempButtons[i].image.color = new Color[] { new Color(0.3f, 0.5f, 0.8f), new Color(0.4f, 0.6f, 0.35f), new Color(0.8f, 0.35f, 0.25f) }[i] * new Color(1, 1, 1, i == temp ? 1f : 0.3f);
        }
        string plan = "";
        if (planted && grapes >= GrapesPerWine)
        {
            int ys = YeastScore(), ts = TempScore();
            plan = "예상: 포도 품질 " + Mathf.RoundToInt(grapeQuality) + "  효모 " + Signed(ys) + "  온도 " + Signed(ts) + "  →  와인 " + Mathf.RoundToInt(Mathf.Clamp(grapeQuality + ys + ts, 0, 100)) + (yeast == 2 ? " (실패하면 " + FailPenalty + ")" : "");
        }
        brewText.text = plan + (plan != "" && brewMessage != "" ? "\n" : "") + brewMessage;
    }

    // v13: 숙성 m달째의 품질 보너스. 절정까지는 일정하게 오르고, 절정 뒤로는 달마다 AgingDrop씩 떨어진다
    static int AgingBonus(int b, int m)
    {
        if (m <= BarrelPeak[b]) return BarrelBest[b] * m / BarrelPeak[b];
        return BarrelBest[b] - (m - BarrelPeak[b]) * AgingDrop;
    }

    // v13: 가진 와인을 모두 고른 용기에 넣는다
    void StartAging()
    {
        if (wine == 0 || agingWine > 0) return;
        int n = AgeAmount();   // v37: 고른 병 수만 넣는다
        agingWine = n; agingQuality = wineQuality; agingMonths = 0;
        slots[slot].info = CurWine.Copy();   // v42: 어떤 와인을 넣었는지 기억
        wine -= n;
        ageAmount = 0;
    }

    // v13: 꺼내면 보너스를 더한 품질로 다시 팔 수 있는 와인이 된다
    void TakeOut()
    {
        if (agingWine == 0) return;
        float q = Mathf.Clamp(agingQuality + AgingBonus(barrel, agingMonths), 0f, 100f);
        if (agingMonths == BarrelPeak[barrel]) Achieve(5);   // v18: 인내의 미학
        Batch b = slots[slot].info.Copy(); b.oak = barrel; b.quality = q; b.count = agingWine;   // v42: 숙성한 와인은 '통 이름'이 붙은 따로 묶음이 된다
        PutWine(b);
        Record(q, barrel);                                   // v19: 숙성으로 품질이 오르면 도감 최고 기록도 바뀐다
        needsReview = true;   // v15: 숙성을 마친 와인도 다시 평가받는다
        FloatText("+" + agingWine + "병 숙성 완료 (품질 " + Mathf.RoundToInt(q) + ")", new Color(1f, 0.82f, 0.4f), At(takeOutButton, buildings[2]));   // v35
        agingWine = 0;
    }

    // v37: 넣을 병 수 (1 ~ 가진 와인)
    int AgeAmount() { return ageAmount <= 0 || ageAmount > wine ? wine : ageAmount; }

    // v37: 칸 카드를 눌렀을 때. 열린 칸이면 고르고, 바로 다음 잠긴 칸이면 값을 내고 연다
    void ClickSlot(int i)
    {
        if (i < slotCount) { slot = i; return; }
        if (i != slotCount || money < SlotPrices[i - 1]) return;
        money -= SlotPrices[i - 1];
        slotCount++;
        slot = i;
        Sound.Play("achieve");
    }

    void UpdateSlotTabs()
    {
        for (int i = 0; i < 4; i++)
        {
            AgingSlot a = slots[i];
            Text t = slotTabs[i].GetComponentInChildren<Text>();
            Color c;
            if (i >= slotCount)
            {
                bool next = i == slotCount;
                t.text = next ? "<b>+ 통 선반 추가</b>\n" + SlotPrices[i - 1] + "G" : "잠김";
                c = next ? new Color(0.45f, 0.6f, 0.35f, money >= SlotPrices[i - 1] ? 1f : 0.5f) : new Color(0.5f, 0.47f, 0.44f, 0.5f);
            }
            else if (a.wine == 0) { t.text = "<b>" + (i + 1) + "번 칸</b>\n비어 있음"; c = new Color(0.62f, 0.5f, 0.38f); }
            else
            {
                string state = a.months < BarrelPeak[a.barrel] ? "절정까지 " + (BarrelPeak[a.barrel] - a.months) + "달" : a.months == BarrelPeak[a.barrel] ? "<color=#FFE066>지금이 절정!</color>" : "<color=#FF9A8A>절정 지남</color>";
                t.text = "<b>" + (i + 1) + "번 · " + BarrelNames[a.barrel] + "</b>\n" + (a.info != null && a.info.variety >= 0 ? Varieties[a.info.variety] + " " : "") + a.wine + "병 · " + a.months + "달째\n" + state;
                c = new Color(0.45f, 0.28f, 0.16f);
            }
            slotTabs[i].image.color = c;
            slotTabs[i].transform.localScale = Vector3.one * (i == slot ? 1.08f : 1f);
            slotTabs[i].GetComponent<Outline>().enabled = i == slot;   // 고른 칸은 금색 테두리
        }
        bool aging = agingWine > 0;
        amountText.text = aging ? "" : "넣을 병 " + AgeAmount() + " / " + wine;
        amountMinus.gameObject.SetActive(!aging); amountPlus.gameObject.SetActive(!aging);
        amountMinus.interactable = AgeAmount() > 1; amountPlus.interactable = AgeAmount() < wine;
    }

    void UpdateCellarBox()
    {
        UpdateSlotTabs();   // v37
        bool aging = agingWine > 0;
        for (int i = 0; i < 3; i++)
        {
            barrelButtons[i].image.color = new Color(0.55f, 0.36f, 0.2f, i == barrel ? 1f : 0.3f);
            barrelButtons[i].interactable = !aging;   // 숙성 중에는 용기를 바꿀 수 없다
        }
        // 그래프: m달째 보너스를 막대 높이로. 절정 전 갈색, 절정 뒤 빨강, 지금 달은 노랑
        for (int m = 0; m < GraphMonths; m++)
        {
            int bonus = AgingBonus(barrel, m + 1);
            agingBars[m].rectTransform.sizeDelta = new Vector2(agingBars[m].rectTransform.sizeDelta.x, 4f + Mathf.Max(0, bonus) * 6f);
            Color c = m + 1 <= BarrelPeak[barrel] ? new Color(0.6f, 0.4f, 0.2f) : new Color(0.8f, 0.3f, 0.25f);
            if (aging && m + 1 == agingMonths) c = new Color(1f, 0.8f, 0.1f);
            agingBars[m].color = c;
        }
        ageButton.gameObject.SetActive(!aging);
        ageButton.interactable = wine > 0;
        takeOutButton.gameObject.SetActive(aging);
        if (aging)
        {
            int b = AgingBonus(barrel, agingMonths);
            string state = agingMonths < BarrelPeak[barrel] ? "아직 익는 중" : agingMonths == BarrelPeak[barrel] ? "<color=#2E7D32>지금이 절정!</color>" : "<color=#B03030>절정이 지났습니다</color>";
            agingText.text = BarrelNames[barrel] + "에서 " + agingWine + "병 숙성 " + agingMonths + "달째 · 지금 꺼내면 품질 " + Mathf.RoundToInt(agingQuality) + " → " + Mathf.RoundToInt(Mathf.Clamp(agingQuality + b, 0, 100)) + "\n" + state;
        }
        else agingText.text = wine > 0 ? "용기를 고르고 숙성을 시작하세요. 숙성 중인 와인은 팔 수 없습니다." : "숙성할 와인이 없습니다.";
    }

    // v14: 주문 3개를 새로 만든다. 손님 종류를 뽑고, 그 손님의 범위 안에서 병 수를 정한다
    void MakeOrders()
    {
        int basePrice = wineVariety >= 0 ? WinePrice[wineVariety] : 10;
        for (int i = 0; i < 3; i++)
        {
            int c = Random.Range(0, CustomerNames.Length);
            while (c == 3 && reputation < CollectorReputation) c = Random.Range(0, CustomerNames.Length);   // v15: 명성이 낮으면 수집가는 안 온다
            orderCustomer[i] = c;
            orderQty[i] = Random.Range(CustomerMinQty[c], CustomerMaxQty[c] + 1);
            orderMinQuality[i] = CustomerMinQuality[c];
            orderPrice[i] = Mathf.RoundToInt(basePrice * CustomerPriceRate[c] * ReputationRate());   // v15: 명성만큼 값이 오른다
            orderDone[i] = false;
            orderShape[i] = CustomerShapes[c][Random.Range(0, CustomerShapes[c].Length)];   // v31: 후보 중 하나
            orderGlass[i] = CustomerGlass[c][Random.Range(0, CustomerGlass[c].Length)];
        }
    }

    // v31: 지금 병 디자인이 이 주문 손님의 취향과 몇 개 맞는가 (0~2)
    int Matches(int i) { return (bottleShape == orderShape[i] ? 1 : 0) + (glassColor == orderGlass[i] ? 1 : 0); }

    // v31: 실제 납품가 = 약속한 값 × (1 + 맞은 개수 × 15%)
    int DeliverPrice(int i) { return Mathf.RoundToInt(orderPrice[i] * (1f + Matches(i) * MatchBonus)); }

    bool CanDeliver(int i) { return !orderDone[i] && DeliverLot(i) >= 0; }   // v42: 조건에 맞는 와인 묶음이 하나라도 있으면

    // v14: 납품. 주문한 병 수만큼 와인을 주고 약속한 값을 받는다
    void Deliver(int i)
    {
        if (!CanDeliver(i)) return;
        winePick = DeliverLot(i);   // v42: 맞는 묶음을 알아서 골라 납품
        Review();
        wine -= orderQty[i];
        money += orderQty[i] * DeliverPrice(i);   // v31: 병 취향 보너스 포함
        stats.sold += orderQty[i];   // v27
        orderDone[i] = true;
        Achieve(6);   // v18: 첫 납품
        Sound.Play("coin");   // v26
    }

    static string Mark(bool ok) { return ok ? "<color=#2E7D32>✓</color>" : "<color=#B03030>✗</color>"; }   // v31: 맞음/틀림 표시

    void UpdateOrderBoard()
    {
        for (int i = 0; i < 3; i++)
        {
            string head = "<b>" + CustomerNames[orderCustomer[i]] + "</b>\n";
            if (orderDone[i]) { orderTexts[i].text = head + "\n<color=#2E7D32>납품 완료!</color>\n다음 계절에 새 주문"; }
            else
            {
                bool okQ = BestWineQuality() >= orderMinQuality[i];   // v42: 가진 묶음 중에 품질을 넘는 것이 있는가
                bool okN = MostBottles() >= orderQty[i];
                orderTexts[i].text = head + (okN ? "" : "<color=#B03030>") + orderQty[i] + "병" + (okN ? "" : "</color>") + " · 품질 " + (okQ ? "" : "<color=#B03030>") + orderMinQuality[i] + " 이상" + (okQ ? "" : "</color>")
                                   + "\n<size=20>병 취향: " + Mark(bottleShape == orderShape[i]) + BottleNames[orderShape[i]] + " · " + Mark(glassColor == orderGlass[i]) + GlassNames[orderGlass[i]] + "</size>"   // v31
                                   + "\n1병 " + (Matches(i) > 0 ? orderPrice[i] + "G → <color=#2E7D32><b>" + DeliverPrice(i) + "G</b> (+" + Matches(i) * 15 + "%)</color>" : orderPrice[i] + "G")
                                   + "\n합계 " + orderQty[i] * DeliverPrice(i) + "G";
            }
            orderBottles[i].sprite = bottleArt[orderShape[i] * 5 + orderGlass[i]];   // v31: 원하는 병 그림
            orderBottles[i].enabled = !orderDone[i];
            orderButtons[i].gameObject.SetActive(!orderDone[i]);
            orderButtons[i].interactable = CanDeliver(i);
            orderButtons[i].GetComponentInChildren<Text>().text = CanDeliver(i) ? Ro(Varieties[wineLots[DeliverLot(i)].variety]) + " 납품" : "납품하기";   // v42: 어떤 와인으로 납품하는지
        }
    }

    // v17: 품평회 창을 연다. 와인이 있으면 출품 버튼, 없으면 안내만
    void OpenContest()
    {
        Open(-1);
        contestEntered = false;
        contestPanel.SetActive(true);
        bool has = wine > 0;
        enterButton.gameObject.SetActive(has);
        skipButton.gameObject.SetActive(has);
        contestCloseButton.gameObject.SetActive(!has);
        for (int i = 0; i < 3; i++) judgeTexts[i].text = "<b>" + JudgeNames[i] + "</b>\n<size=19>" + JudgeLikes[i] + "</size>";
        contestText.text = year + "년차 겨울 품평회가 열렸습니다! (목표: " + ClearYears + "년차까지 금상)\n"
            + (has ? "출품할 와인: " + LotName(CurWine) + " 품질 " + Mathf.RoundToInt(wineQuality) + " (1병을 내면 팔 수 없습니다)" + ChangeLink : "<color=#B03030>출품할 와인이 없습니다. 내년에는 꼭 준비하세요.</color>");
    }

    // v17: 심사위원 한 명의 취향 점수. 와인 특징과 맞으면 +, 안 맞으면 -
    int JudgeTaste(int j)
    {
        bool red = IsRed[wineVariety];
        if (j == 0) return (wineAcid >= 6.5f ? 8 : wineAcid < 5.5f ? -4 : 0) + (red ? 0 : 2);   // 산도파: 신맛이 살아 있는 와인
        if (j == 1) return (red ? 6 : -4) + (wineTemp == 2 ? 4 : 0);                          // 타닌파: 고온 발효한 레드
        return (wineYeast > 0 ? 5 : 0) + (wineOak >= 1 ? 5 : wineOak < 0 ? -3 : 0);           // 향파: 개성 있는 효모 + 오크통
    }

    // v17: 출품. 심사위원 3명 점수 평균으로 상을 정한다
    void EnterContest()
    {
        if (wine == 0 || contestEntered) return;
        contestEntered = true;
        wine -= 1;
        int sum = 0;
        for (int j = 0; j < 3; j++)
        {
            int taste = JudgeTaste(j);
            int score = Mathf.Clamp(Mathf.RoundToInt(wineQuality) + taste + Random.Range(-2, 3), 0, 100);   // 품평회는 엄격하다: 품질 그대로 + 취향
            sum += score;
            judgeTexts[j].text = "<b>" + JudgeNames[j] + "</b>\n<size=44><b>" + score + "</b></size>\n<size=19>취향 " + Signed(taste) + "</size>";
        }
        float avg = sum / 3f;
        int medal = -1;
        for (int m = 2; m >= 0; m--) if (avg >= MedalScore[m]) medal = m;
        stats.medal = medal;   // v27
        string result = "평균 " + avg.ToString("0.0") + "점  →  ";
        if (medal >= 0)
        {
            money += MedalPrize[medal];
            Sound.Play("medal");   // v26
            reputation = Mathf.Clamp(reputation + MedalFame[medal], 0, 100);
            if (bestMedal < 0 || medal < bestMedal) bestMedal = medal;
            Achieve(9);                    // v18: 첫 메달
            if (medal == 0) Achieve(10);   // v18: 세계 최고의 와인
            result += "<b>" + MedalNames[medal] + "!</b>  상금 " + MedalPrize[medal] + "G · 명성 +" + MedalFame[medal];
        }
        else result += "아쉽게 수상하지 못했습니다 (동상은 " + MedalScore[2] + "점부터)";
        contestText.text = year + "년차 겨울 품평회 결과\n" + result;
        enterButton.gameObject.SetActive(false);
        skipButton.gameObject.SetActive(false);
        contestCloseButton.gameObject.SetActive(true);
        if (medal == 0 && year <= ClearYears && !cleared)   // 금상이면 클리어
        {
            cleared = true;
            clearText.text = "<size=72><b>클리어!</b></size>\n\n" + year + "년차 품평회에서 금상을 받았습니다.\n당신의 와이너리는 세계적인 명성을 얻었습니다.\n\n<size=28>명성 " + reputation + " · 돈 " + money + "G</size>";
            clearPanel.SetActive(true);
        }
    }

    // v18: 업적 달성. 처음 한 번만 보상을 주고 알림 차례에 넣는다
    void Achieve(int i)
    {
        if (achieved[i]) return;
        achieved[i] = true;
        stats.achievements++;   // v27
        money += AchieveReward;
        toastQueue.Add(i);
    }

    // v18: 알림은 0.3초 동안 나타나고, 머물다가, 마지막 0.5초 동안 사라진다
    void UpdateToast()
    {
        if (toastTimer < 0f && toastQueue.Count > 0)
        {
            int i = toastQueue[0];
            toastQueue.RemoveAt(0);
            toastText.text = "<size=22>업적 달성!</size>\n<b>" + AchieveNames[i] + "</b>  <size=22>" + AchieveInfo[i] + " (+" + AchieveReward + "G)</size>";
            toastTimer = 0f;
            Sound.Play("achieve");   // v26: 알림이 뜰 때
        }
        if (toastTimer >= 0f)
        {
            toastTimer += Time.deltaTime;
            toast.alpha = Mathf.Min(1f, toastTimer / 0.3f, (ToastSeconds - toastTimer) / 0.5f);
            if (toastTimer >= ToastSeconds) { toastTimer = -1f; toast.alpha = 0f; }
        }
        int count = 0;
        string list = "";
        for (int i = 0; i < achieved.Length; i++)
        {
            if (achieved[i]) count++;
            list += (achieved[i] ? "<color=#2E7D32>■ <b>" + AchieveNames[i] + "</b></color>" : "<color=#9A9087>□ " + AchieveNames[i] + "</color>") + "  <size=20>" + AchieveInfo[i] + "</size>\n";
        }
        achieveListText.text = list;
        achieveButton.GetComponentInChildren<Text>().text = "업적 " + count + "/" + achieved.Length;
        soundButton.GetComponentInChildren<Text>().text = Sound.Muted ? "소리 끔" : "소리 켬";   // v26
    }

    // v19: 이번 와인이 그 품종의 최고 품질이면 그해 조건과 함께 기록한다
    void Record(float q, int oak)
    {
        int k = wineVariety, quality = Mathf.RoundToInt(q);
        if (quality <= bookBest[k]) return;
        bookBest[k] = quality;
        bookYear[k] = wineYear; bookWeather[k] = wineWeather;   // 숙성 후에 기록해도 만든 해 기준
        bookYeast[k] = wineYeast; bookTemp[k] = wineTemp; bookOak[k] = oak;
        bookDesign[k] = bottleShape * 100 + glassColor * 10 + Mathf.Min(labelDesign, 6);   // v29 (v30: 6 = 내 라벨)
    }

    void UpdateBook()
    {
        int found = 0;
        for (int k = 0; k < 6; k++)
        {
            bool made = bookBottles[k] > 0;
            if (made) found++;
            bookIcons[k].sprite = vineStages[made ? (IsRed[k] ? 5 : 6) : 0];
            bookIcons[k].color = made ? Color.white : new Color(0f, 0f, 0f, 0.25f);   // 빈칸은 그림자만
            bookCards[k].color = !made ? new Color(0.85f, 0.83f, 0.8f) : IsRed[k] ? new Color(0.93f, 0.8f, 0.84f) : new Color(0.96f, 0.92f, 0.75f);
            if (!made) { bookTexts[k].text = "<size=44><b>?</b></size>\n<color=#8A8078>아직 만들지 않은 품종</color>"; continue; }
            string oak = bookOak[k] < 0 ? "숙성 안 함" : BarrelNames[bookOak[k]];
            bookTexts[k].text = "<b>" + Varieties[k] + "</b>\n최고 품질 <b><size=30>" + bookBest[k] + "</size></b>\n"
                + "<size=19>" + bookYear[k] + "년차 빈티지 · 날씨 " + Signed(bookWeather[k]) + "\n" + YeastNames[bookYeast[k]] + " · " + TempNames[bookTemp[k]].Split(' ')[0] + " · " + oak + "\n병: " + BottleNames[bookDesign[k] / 100] + " · " + GlassNames[bookDesign[k] / 10 % 10] + " · " + LabelName(bookDesign[k] % 10) + "\n지금까지 " + bookBottles[k] + "병</size>";   // v29: 병 디자인
        }
        bookButton.GetComponentInChildren<Text>().text = "도감 " + found + "/6";
    }

    // v29: 고른 모양·유리 색의 병 그림을 띄우고, 라벨 자리에 라벨 그림과 와인 이름을 얹는다
    void UpdateDesign()
    {
        string wineName = wineVariety >= 0 ? Varieties[wineVariety] + " " + wineYear + "년차" : "나의 와인";   // 글자 크기는 라벨 띠에 맞춰 저절로 정해짐
        foreach (Image b in bottleImages)
        {
            Sprite art = bottleArt[bottleShape * 5 + glassColor];
            b.sprite = art;
            b.color = Color.white;
            float height = b.rectTransform.sizeDelta.y;   // 높이는 그대로, 폭은 그림 비율에 맞춘다
            b.rectTransform.sizeDelta = new Vector2(height * art.rect.width / art.rect.height, height);
            var label = (RectTransform)b.transform.GetChild(0);
            Vector4 a = labelAreas[bottleShape * 5 + glassColor];
            label.anchorMin = new Vector2(a.x, a.z); label.anchorMax = new Vector2(a.y, a.w);
            label.offsetMin = label.offsetMax = Vector2.zero;
            DrawLabel(label, labelDesign >= 6 ? myLabels[labelDesign - 6] : null, Mathf.Min(labelDesign, 5), wineName);   // v30: 기본 라벨 또는 내 라벨
            b.transform.GetChild(1).gameObject.SetActive(false);   // 마개는 그림에 이미 있다
        }
        // 고른 버튼은 크게
        for (int i = 0; i < 3; i++) shapeButtons[i].transform.localScale = Vector3.one * (i == bottleShape ? 1.12f : 1f);
        for (int i = 0; i < 5; i++) glassButtons[i].transform.localScale = Vector3.one * (i == glassColor ? 1.12f : 1f);
        for (int i = 0; i < 6; i++) labelButtons[i].transform.localScale = Vector3.one * (i == labelDesign ? 1.12f : 1f);
        designText.text = BottleNames[bottleShape] + "형 병 · " + GlassNames[glassColor] + " 유리 · " + (labelDesign < 6 ? LabelNames[labelDesign] + " 라벨" : "내 라벨 " + (labelDesign - 5) + "번 (판매가 ×" + LabelRate().ToString("0.00") + ")");
    }

    // v23: 밭이 하나라도 심겨 있는가
    bool AnyPlanted()
    {
        foreach (Field f in fields) if (f.planted) return true;
        return false;
    }

    // v23: 지도 위 밭을 눌렀을 때. 내 밭이면 그 밭 창을 열고, 아니면 사기 창을 연다
    void ClickPlot(int i)
    {
        if (MapView.Dragged) return;
        current = i;
        if (fields[i].owned) Open(0);
        else { buyMessage = ""; buyPanel.SetActive(true); }
    }

    void BuyPlot()
    {
        if (F.owned) return;
        if (money < F.price) { buyMessage = "<color=#B03030>돈이 모자랍니다.</color>"; return; }
        money -= F.price;
        F.owned = true;
        Sound.Play("coin");   // v26
        buyPanel.SetActive(false);
        Open(0);
    }

    // v23: 밭 이름표와 지도 위 포도나무 그림. 0번 밭은 포도밭 건물의 이름표를 쓴다
    void UpdatePlots()
    {
        int keep = current;
        for (current = 0; current < fields.Length; current++)
        {
            Text tag = current == 0 ? buildings[0].GetComponentInChildren<Text>() : plotTags[current - 1];
            string sick = pest >= 0 ? " <color=#FF6060>(병충해!)</color>" : "";
            if (!F.owned) tag.text = "매물 " + F.price + "G";
            else tag.text = (current == 0 ? "포도밭" : (current + 1) + "번 밭" + (planted ? " · " + Varieties[variety] : "")) + sick;
            if (current == 0) continue;
            Transform vines = plotButtons[current - 1].transform.Find("Vines");
            int stage = VineStage();
            vines.gameObject.SetActive(planted);
            foreach (Image im in vines.GetComponentsInChildren<Image>(true)) im.sprite = vineStages[stage];
            plotButtons[current - 1].transform.Find("Sign").gameObject.SetActive(!F.owned);
        }
        current = keep;
        if (buyPanel.activeSelf)
            buyText.text = "<b>" + (current + 1) + "번 밭 · " + PlotNames[current] + "</b>\n값 " + F.price + "G  (가진 돈 " + money + "G)\n흙은 사고 나서 토양 분석으로 확인하세요." + (buyMessage != "" ? "\n" + buyMessage : "");
    }

    // v25: 지금 상태를 SaveData에 옮겨 담아 JSON 파일로 쓴다
    void Save()
    {
        var d = new SaveData
        {
            year = year, month = month, day = day, money = money, grapes = grapes, wine = wine, lastQuality = lastQuality, pickedBonus = pickedBonus,
            yeast = yeast, temp = temp, barrel = barrel, agingWine = agingWine, agingMonths = agingMonths, reputation = reputation,
            monthTimer = monthTimer, grapeQuality = grapeQuality, wineQuality = wineQuality, pickedSugar = pickedSugar, pickedAcid = pickedAcid, agingQuality = agingQuality,
            orderCustomer = orderCustomer, orderQty = orderQty, orderMinQuality = orderMinQuality, orderPrice = orderPrice, orderShape = orderShape, orderGlass = orderGlass, weather = weather, forecast = forecast,
            orderDone = orderDone, achieved = achieved, needsReview = needsReview, hailNet = hailNet, contestEntered = contestEntered, cleared = cleared,
            fireMonth = fireMonth, bestMedal = bestMedal, wineYeast = wineYeast, wineTemp = wineTemp, wineOak = wineOak, wineYear = wineYear, wineWeather = wineWeather,
            bottleShape = bottleShape, glassColor = glassColor, labelDesign = labelDesign, wineAcid = wineAcid,
            bookBottles = bookBottles, bookBest = bookBest, bookYear = bookYear, bookWeather = bookWeather, bookYeast = bookYeast, bookTemp = bookTemp, bookOak = bookOak, bookDesign = bookDesign,
            fields = fields, current = current, grapeVariety = grapeVariety, wineVariety = wineVariety, grapeWeather = grapeWeather,
            brewMessage = brewMessage, criticMessage = criticMessage, stats = stats, lastStats = lastStats, histProfit = histProfit, histRep = histRep, histQuality = histQuality, myLabels = myLabels, tutorialStep = tutorialStep, slots = slots, slotCount = slotCount,
            grapeLots = grapeLots, wineLots = wineLots, grapePick = grapePick, winePick = winePick, lotVersion = 1   // v42
        };
        File.WriteAllText(SavePath, JsonUtility.ToJson(d, true));
        saveShown = 0f;
    }

    // v25: 파일을 읽어 SaveData로 바꾼 뒤 거꾸로 옮겨 담는다. 파일이 없으면 false
    bool Load()
    {
        if (!File.Exists(SavePath)) return false;
        var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
        year = d.year; month = d.month; day = d.day; money = d.money; grapes = d.grapes; wine = d.wine; lastQuality = d.lastQuality; pickedBonus = d.pickedBonus;
        yeast = d.yeast; temp = d.temp; barrel = d.barrel; agingWine = d.agingWine; agingMonths = d.agingMonths; reputation = d.reputation;
        monthTimer = d.monthTimer; grapeQuality = d.grapeQuality; wineQuality = d.wineQuality; pickedSugar = d.pickedSugar; pickedAcid = d.pickedAcid; agingQuality = d.agingQuality;
        orderCustomer = d.orderCustomer; orderQty = d.orderQty; orderMinQuality = d.orderMinQuality; orderPrice = d.orderPrice; if (d.orderShape != null && d.orderShape.Length == 3) { orderShape = d.orderShape; orderGlass = d.orderGlass; } weather = d.weather; forecast = d.forecast;
        orderDone = d.orderDone; achieved = d.achieved; System.Array.Resize(ref achieved, AchieveNames.Length); needsReview = d.needsReview; hailNet = d.hailNet; contestEntered = d.contestEntered; cleared = d.cleared;
        fireMonth = d.fireMonth; bestMedal = d.bestMedal; wineYeast = d.wineYeast; wineTemp = d.wineTemp; wineOak = d.wineOak; wineYear = d.wineYear; wineWeather = d.wineWeather;
        bottleShape = Mathf.Clamp(d.bottleShape, 0, 2); glassColor = Mathf.Clamp(d.glassColor, 0, 4); myLabels = d.myLabels ?? new List<LabelData>(); tutorialStep = d.tutorialStep;
        slot = 0; if (d.slots != null && d.slots.Length == 4) { slots = d.slots; slotCount = Mathf.Clamp(d.slotCount, 1, 4); } else { slots = new[] { new AgingSlot(), new AgingSlot(), new AgingSlot(), new AgingSlot() }; slots[0] = new AgingSlot { barrel = d.barrel, wine = d.agingWine, months = d.agingMonths, quality = d.agingQuality }; slotCount = 1; }   // v37 (예전 저장 파일은 1칸으로) labelDesign = Mathf.Clamp(d.labelDesign, 0, 5 + myLabels.Count); wineAcid = d.wineAcid;
        bookBottles = d.bookBottles; bookBest = d.bookBest; bookYear = d.bookYear; bookWeather = d.bookWeather; bookYeast = d.bookYeast; bookTemp = d.bookTemp; bookOak = d.bookOak; if (d.bookDesign != null && d.bookDesign.Length == 6) bookDesign = d.bookDesign;
        fields = d.fields; current = d.current;
        LoadLots(d);   // v42: 포도·와인 묶음
        brewMessage = d.brewMessage; criticMessage = d.criticMessage;
        stats = d.stats ?? new YearStats(); lastStats = d.lastStats; lastMoney = money;   // v27
        histProfit = d.histProfit ?? new List<int>(); histRep = d.histRep ?? new List<int>(); histQuality = d.histQuality ?? new List<int>();   // v28
        // 화면을 불러온 계절에 맞춘다
        background.sprite = seasonBackgrounds[Season(month)];
        backgroundFade.color = new Color(1f, 1f, 1f, 0f);
        fadeTimer = -1f;
        SetBuildingSeason(Season(month));
        Open(-1);
        return true;
    }

    // v25: 타이틀의 이어하기 버튼 상태와 '자동 저장됨' 표시
    void UpdateSaveUI()
    {
        if (titlePanel.activeSelf)
        {
            bool has = File.Exists(SavePath);
            continueButton.interactable = has;
            if (!has) continueInfo.text = "저장된 게임이 없습니다";
            else if (continueInfo.text == "" || continueInfo.text == "저장된 게임이 없습니다")
            {
                var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
                continueInfo.text = d.year + "년차 " + d.month + "월 · 돈 " + d.money + "G";
            }
        }
        if (saveShown >= 0f)
        {
            saveShown += Time.deltaTime;
            saveText.color = new Color(1f, 1f, 1f, Mathf.Clamp01(2f - saveShown));   // 1초 보였다가 1초 동안 사라짐
            if (saveShown > 2f) saveShown = -1f;
        }
    }

    // v27: 돈이 바뀐 만큼 수입 또는 지출에 더한다
    void TrackMoney()
    {
        int change = money - lastMoney;
        if (change > 0) stats.income += change;
        if (change < 0) stats.spent -= change;
        if (change != 0) FloatText((change > 0 ? "+" : "") + change + "G", change > 0 ? new Color(0.55f, 1f, 0.45f) : new Color(1f, 0.45f, 0.4f), MoneyPos());   // v35
        lastMoney = money;
    }

    // v27: 새해가 되면 올해 기록을 '지난해'로 넘기고 결산 창을 연다
    void OpenReport()
    {
        TrackMoney();
        beforeStats = lastStats;
        lastStats = stats;
        histProfit.Add(stats.income - stats.spent); histRep.Add(reputation); histQuality.Add(stats.bestQuality);   // v28
        stats = new YearStats { repStart = reputation };
        Open(-1);
        reportPanel.SetActive(true);
        YearStats a = lastStats, b = beforeStats;
        int owned = 0;
        foreach (Field f in fields) if (f.owned) owned++;
        string medal = a.medal == -2 ? "출품 안 함" : a.medal == -1 ? "수상 못 함" : MedalNames[a.medal] + "상";
        reportTitle.text = (year - 1) + "년차 결산";
        reportText.text =   // 왼쪽 이름표는 장면에 고정, 여기서는 값만 채운다
              a.grapes + "송이" + Compare(a.grapes, b?.grapes) + "\n"
            + a.wine + "병" + Compare(a.wine, b?.wine) + "\n"
            + a.sold + "병" + Compare(a.sold, b?.sold) + "\n"
            + a.bestQuality + Compare(a.bestQuality, b?.bestQuality) + "\n"
            + a.repStart + " → " + reputation + "  (" + Signed(reputation - a.repStart) + ")\n"
            + medal + "\n"
            + a.achievements + "개\n"
            + owned + "칸";
        int profit = a.income - a.spent;
        reportProfit.text = "순이익  " + (profit >= 0 ? "<color=#2E7D32>+" : "<color=#B03030>") + profit + "G</color>" + Compare(profit, b == null ? (int?)null : b.income - b.spent);
        reportIncomeText.text = "수입 " + a.income + "G";
        reportSpentText.text = "지출 " + a.spent + "G";
        float top = Mathf.Max(1, a.income, a.spent);   // 더 큰 쪽을 막대 끝으로
        reportIncomeBar.rectTransform.localScale = new Vector3(a.income / top, 1f, 1f);   // 막대 길이 = 금액 비율
        reportSpentBar.rectTransform.localScale = new Vector3(a.spent / top, 1f, 1f);
    }

    // v27: 전년보다 늘었으면 ▲, 줄었으면 ▼ (전년 기록이 없으면 비움)
    static string Compare(int now, int? before)
    {
        if (before == null || now == before) return "";
        return now > before ? "  <color=#2E7D32>▲" + (now - before) + "</color>" : "  <color=#B03030>▼" + (before - now) + "</color>";
    }

    void Sell()
    {
        if (wine == 0) return;
        Review();
        money += wine * BottlePrice();   // v23: 와인은 마지막에 만든 품종 기준
        stats.sold += wine;   // v27
        wine = 0;
        Sound.Play("coin");   // v26
    }

    // v7: 와인 1병 값 = 품종 기본값 × 품질 ÷ 50 (반올림)
    int BottlePrice() { return Mathf.RoundToInt(WinePrice[wineVariety] * wineQuality / BaseQuality * ReputationRate() * LabelRate()); }   // v30: 내 라벨 보너스

    // v15: 명성 배율. 명성 0이면 1배, 50이면 1.5배, 100이면 2배
    float ReputationRate() { return 1f + reputation / 100f; }

    // v15: 평론가 시음. 점수 = 50 + 품질의 절반 (±3). 명성 변화 = (점수 - 80) ÷ 2
    void Review()
    {
        if (!needsReview) return;
        needsReview = false;
        int score = Mathf.Clamp(Mathf.RoundToInt(50 + wineQuality / 2f) + Random.Range(-3, 4), 50, 100);
        int change = (score - 80) / 2;
        if (score >= 90) Achieve(7);   // v18: 평론가의 찬사
        reputation = Mathf.Clamp(reputation + change, 0, 100);
        criticMessage = "평론가 시음: " + Varieties[wineVariety] + " <b>" + score + "점</b>  \"" + CriticComment(score) + "\"   명성 " + Signed(change);
    }

    static string CriticComment(int score)
    {
        if (score >= 95) return "전설로 남을 빈티지!";
        if (score >= 90) return "훌륭하다, 꼭 마셔 볼 와인";
        if (score >= 85) return "아주 잘 만든 와인";
        if (score >= 80) return "괜찮은 와인";
        if (score >= 70) return "평범하다";
        return "실망스럽다";
    }

    // v15: 명성을 별 5개로 (20마다 별 하나)
    string Stars() { int n = reputation / 20; return new string('★', n) + new string('☆', 5 - n); }

    // v7: 궁합 보너스를 말로
    static string MatchText(int bonus)
    {
        if (bonus >= 30) return "아주 좋음";
        if (bonus > 0) return "좋음";
        if (bonus == 0) return "보통";
        return "나쁨";
    }

    // 매 프레임 숫자와 창 안의 글자를 새로 쓴다
    void UpdateBody()   // 실제 매 프레임 할 일. Update()가 안전장치(SceneCheck.cs)를 거쳐 부른다
    {
        UpdateShelf();      // v42: 다 쓴 묶음 정리 + 선반 창
        TrackMoney();   // v27
        UpdateCalendar();
        string medalText = bestMedal >= 0 ? "  (최고 " + MedalNames[bestMedal] + ")" : "";
        goalText.text = cleared ? "목표 달성! 금상 수상" : year <= ClearYears ? "목표: " + ClearYears + "년차까지 품평회(12월) 금상" + medalText : "도전 기간이 끝났습니다. 계속 즐겨 보세요" + medalText;
        UpdateWeatherText();
        UpdateGuardBox();
        UpdateToast();
        UpdateBook();
        UpdateSaveUI();
        UpdateDesign();
        UpdateWorkshop();   // v30
        UpdateTutorial();   // v32
        UpdateMenu();       // v33
        UpdateTooltip();    // v34
        UpdateEffects();    // v35
        UpdateAlerts();     // v36
        UpdateWinery();     // v38
        UpdateCellar();     // v39
        UpdateShopInterior(); // v40
        UpdateSkin();       // v41

        hudText.text = "돈  " + money + "G      포도  " + TotalGrapes() + "송이      와인  " + TotalWine() + "병      명성  " + Stars() + " " + reputation;

        UpdatePlots();
        vineyardTitle.text = (current + 1) + "번 밭 · " + PlotNames[current];
        climateText.text = "<b>이 땅: " + RegionNames[Region] + "</b>\n<size=19>" + RegionInfo[Region] + "</size>";
        UpdateSoilText();
        int stage = VineStage();
        vineImage.sprite = vineStages[stage];
        string match = planted && soilAnalyzed ? "  ·  흙 궁합 " + MatchText(SoilMatch[soil, variety]) : "";   // 토양 분석을 해야 궁합이 보인다
        string name = planted ? Varieties[variety] + (IsRed[variety] ? " (적포도)" : " (청포도)") + match + "\n" : "";
        if (!planted) fieldText.text = "심을 품종을 고르세요. (" + PlantCost + "G)\n포도나무는 봄(3~5월)에만 심습니다.";
        else if (CanHarvest()) fieldText.text = name + StageText[stage] + "\n지금 수확하세요! (" + (RipeMonth[variety] + 1) + "월까지)";
        else if (harvestedThisYear && IsRipeMonth()) fieldText.text = name + "올해 수확을 마쳤습니다. (품질 " + lastQuality + ", 수확 시기 +" + pickedBonus + ")\n딴 날 당도 " + pickedSugar.ToString("0.0") + " Brix · 산도 " + pickedAcid.ToString("0.0") + " g/L";
        else fieldText.text = name + StageText[stage] + "\n수확은 " + RipeText(variety) + "에 합니다.";
        foreach (Button b in varietyButtons)                     // 심고 나면 품종 버튼은 사라진다
        {
            b.gameObject.SetActive(!planted);
            b.interactable = CanPlant() && money >= PlantCost;
        }
        harvestButton.gameObject.SetActive(planted);             // 같은 자리에 수확 버튼이 나타난다
        harvestButton.interactable = CanHarvest();
        UpdatePestBox();
        UpdateRipeBox();

        string kind = wineVariety >= 0 ? Varieties[wineVariety] + " " : "";
        string grapeKind = grapeVariety >= 0 && grapes > 0 ? Varieties[grapeVariety] + " " : "";
        wineryText.text = "포도 " + GrapesPerWine + "송이로 와인 1병을 만듭니다.\n가진 포도: " + grapeKind + grapes + "송이" + (grapes > 0 ? " (품질 " + Mathf.RoundToInt(grapeQuality) + ")" : "");
        makeWineButton.interactable = grapes >= GrapesPerWine;
        UpdateBrewBox();

        cellarText.text = "숙성할 와인: " + (wine > 0 ? LotName(CurWine) + " " + wine + "병 (품질 " + Mathf.RoundToInt(wineQuality) + ")" + ChangeLink : "없음");   // v42
        UpdateCellarBox();

        if (wine > 0) shopText.text = "팔 와인: " + LotName(CurWine) + " " + wine + "병 (품질 " + Mathf.RoundToInt(wineQuality) + ")\n시장 가격 1병 " + BottlePrice() + "G (기본 " + WinePrice[wineVariety] + "G × 품질 ÷ 50 × 명성 " + ReputationRate().ToString("0.00") + "배" + (LabelRate() > 1f ? " × 라벨 " + LabelRate().ToString("0.00") + "배" : "") + ")" + (needsReview ? "  · 처음 팔 때 평론가가 시음합니다" : "") + ChangeLink;   // v42
        else shopText.text = "팔 와인이 없습니다.\n주문 조건을 보고 와인을 준비하세요.";
        UpdateOrderBoard();
        criticText.text = criticMessage != "" ? criticMessage : "아직 평론가 평가가 없습니다. (80점보다 높으면 명성이 오릅니다)";
        sellButton.interactable = wine > 0;
    }
}
