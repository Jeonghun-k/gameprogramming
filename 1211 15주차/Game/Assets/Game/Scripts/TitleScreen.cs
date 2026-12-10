using UnityEngine;
using UnityEngine.UI;

// v21: 타이틀 화면. 배경은 힉스필드로 만든 그림 1장이고, 움직임은 전부 코드로 만든다.
//      - 배경: 크기를 사인 곡선으로 천천히 키웠다 줄여 숨 쉬듯 보이게 (켄 번즈 효과)
//      - 구름: 코드로 그린 구름이 오른쪽으로 흘러가고, 화면 밖으로 나가면 왼쪽 끝으로 돌아온다
//      - 포도잎: 위에서 떨어지며 좌우로 흔들리고 빙글 돈다. 바닥에 닿으면 다시 위에서 시작
//      - 제목은 위아래로 둥실, 시작 버튼은 커졌다 작아졌다. 시작을 누르면 화면이 서서히 사라진다
public class TitleScreen : MonoBehaviour
{
    public RectTransform background, logo, startButton;
    public RectTransform[] clouds, leaves;
    public Button start;

    const float FadeSeconds = 0.8f;
    static readonly Color[] LeafColors = { new Color(0.45f, 0.65f, 0.3f), new Color(0.85f, 0.65f, 0.25f), new Color(0.75f, 0.35f, 0.25f) };

    CanvasGroup group;
    float fade = -1f;            // 시작을 누른 뒤 지난 시간 (음수면 아직 안 누름)
    float logoY;
    float[] cloudSpeed, leafSpeed, leafPhase, leafSpin;

    void Start()
    {
        group = GetComponent<CanvasGroup>();
        logoY = logo.anchoredPosition.y;
        start.onClick.AddListener(Close);

        Sprite cloud = MakeCloudSprite(), leaf = MakeLeafSprite();
        cloudSpeed = new float[clouds.Length];
        for (int i = 0; i < clouds.Length; i++)
        {
            clouds[i].GetComponent<Image>().sprite = cloud;
            cloudSpeed[i] = Random.Range(15f, 40f);   // 구름마다 빠르기가 달라 겹쳐 보인다
        }
        leafSpeed = new float[leaves.Length]; leafPhase = new float[leaves.Length]; leafSpin = new float[leaves.Length];
        for (int i = 0; i < leaves.Length; i++)
        {
            Image im = leaves[i].GetComponent<Image>();
            im.sprite = leaf;
            im.color = LeafColors[i % LeafColors.Length];
            ResetLeaf(i, Random.Range(-0.5f, 0.5f));
        }
    }

    // 타이틀을 서서히 닫는다 (v25: 이어하기에서도 부른다)
    public void Close()
    {
        if (fade < 0f) fade = 0f;
    }

    void ResetLeaf(int i, float heightRatio)
    {
        Rect area = ((RectTransform)transform).rect;
        leaves[i].anchoredPosition = new Vector2(Random.Range(area.xMin, area.xMax), area.height * heightRatio);
        leafSpeed[i] = Random.Range(40f, 90f);
        leafPhase[i] = Random.Range(0f, 6.28f);
        leafSpin[i] = Random.Range(-90f, 90f);
    }

    void Update()
    {
        float t = Time.time, dt = Time.deltaTime;
        Rect area = ((RectTransform)transform).rect;

        background.localScale = Vector3.one * (1.05f + 0.03f * Mathf.Sin(t * 0.3f));
        logo.anchoredPosition = new Vector2(0f, logoY + 10f * Mathf.Sin(t * 1.5f));
        startButton.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(t * 3f));

        for (int i = 0; i < clouds.Length; i++)
        {
            Vector2 p = clouds[i].anchoredPosition;
            p.x += cloudSpeed[i] * dt;
            if (p.x > area.xMax + clouds[i].rect.width) p.x = area.xMin - clouds[i].rect.width;   // 오른쪽 밖 → 왼쪽 밖
            clouds[i].anchoredPosition = p;
        }

        for (int i = 0; i < leaves.Length; i++)
        {
            Vector2 p = leaves[i].anchoredPosition;
            p.y -= leafSpeed[i] * dt;
            p.x += Mathf.Sin(t * 1.3f + leafPhase[i]) * 40f * dt;     // 좌우로 흔들림
            leaves[i].anchoredPosition = p;
            leaves[i].Rotate(0f, 0f, leafSpin[i] * dt);
            if (p.y < area.yMin - 20f) ResetLeaf(i, 0.55f);
        }

        if (fade >= 0f)
        {
            fade += dt;
            group.alpha = 1f - fade / FadeSeconds;
            group.blocksRaycasts = false;
            if (fade >= FadeSeconds) gameObject.SetActive(false);
        }
    }

    // 흰 원 5개를 겹쳐 구름 모양을 칠한다. 아래쪽은 살짝 어둡게 해서 입체감
    static Sprite MakeCloudSprite()
    {
        int w = 256, h = 128;
        Vector3[] circles = { new Vector3(60, 45, 38), new Vector3(110, 65, 50), new Vector3(165, 60, 45), new Vector3(205, 42, 34), new Vector3(130, 38, 40) };
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float alpha = 0f;
                foreach (Vector3 c in circles)
                    alpha = Mathf.Max(alpha, Mathf.Clamp01(c.z - Vector2.Distance(new Vector2(x, y), new Vector2(c.x, c.y)) + 0.5f));
                if (y < 12) alpha = Mathf.Min(alpha, y / 12f);   // 바닥은 납작하게
                float shade = Mathf.Lerp(0.86f, 1f, Mathf.Clamp01(y / 60f));
                tex.SetPixel(x, y, new Color(shade, shade, Mathf.Min(1f, shade + 0.05f), alpha * 0.92f));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
    }

    // 끝이 뾰족한 잎 모양 (가운데가 넓고 양 끝이 좁음) + 가운데 잎맥
    static Sprite MakeLeafSprite()
    {
        int w = 48, h = 24;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (x - 23.5f) / 23.5f;
                float half = (1f - u * u) * 11f;
                float alpha = Mathf.Clamp01(half - Mathf.Abs(y - 11.5f) + 0.5f);
                float shade = Mathf.Abs(y - 11.5f) < 1f ? 0.75f : 1f;
                tex.SetPixel(x, y, new Color(shade, shade, shade, alpha));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
    }
}
