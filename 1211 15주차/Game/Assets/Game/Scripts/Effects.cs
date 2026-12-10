using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// v35: 떠오르는 숫자와 효과.
// - 돈이 바뀌면 돈 표시 옆에 +120G(초록) / -20G(빨강)가 떠오르며 사라진다 (돈의 차이는 v27의 TrackMoney에서 이미 세고 있다)
// - 수확하면 포도송이가 튀어 오르고(속도 + 중력으로 포물선), 와인을 만들거나 꺼내면 '+5병 (품질 82)'가 뜬다
// - 창이 열리면 85% 크기에서 살짝 넘치게 커졌다가 제자리로 (Ease Out Back 곡선)
// 효과 하나 = 화면에 잠깐 있는 그림/글자 + 나이(age). 매 프레임 나이를 늘리며 위치·투명도를 바꾸고, 수명이 다하면 지운다.
public partial class Village
{
    class Floater
    {
        public RectTransform r;
        public Graphic g;
        public Vector2 vel;       // 1초에 움직이는 거리 (캔버스 단위)
        public float age, life, spin;
        public bool gravity;      // 포도처럼 떨어지는가
    }

    const float Gravity = -1600f, OpenSeconds = 0.28f;
    RectTransform effectLayer;
    List<Floater> floaters = new List<Floater>();
    Dictionary<GameObject, float> openTimes = new Dictionary<GameObject, float>();   // 창 → 열린 뒤 지난 시간 (음수면 닫혀 있음)
    Vector3? effectAt;   // v36에서 아이콘을 눌러 수확할 때, 효과가 날 자리를 아이콘 위치로 바꾼다

    void StartEffects()
    {
        var go = new GameObject("Effects", typeof(RectTransform));
        effectLayer = (RectTransform)go.transform;
        effectLayer.SetParent(transform, false);
        effectLayer.anchorMin = Vector2.zero; effectLayer.anchorMax = Vector2.one;
        effectLayer.offsetMin = effectLayer.offsetMax = Vector2.zero;
        effectLayer.SetSiblingIndex(tipBox.GetSiblingIndex());   // 툴팁 바로 아래, 다른 것보다 위
    }

    // 떠오르는 글자
    void FloatText(string s, Color c, Vector3 pos, int size = 34)
    {
        var go = new GameObject("Float", typeof(RectTransform), typeof(Text), typeof(Outline));
        var t = go.GetComponent<Text>();
        t.font = hudText.font; t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = c; t.text = s;
        t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        go.GetComponent<Outline>().effectColor = new Color(0.1f, 0.05f, 0.05f, 0.85f);
        go.GetComponent<Outline>().effectDistance = new Vector2(2, -2);
        var r = (RectTransform)go.transform;
        r.SetParent(effectLayer, false);
        r.position = pos;
        floaters.Add(new Floater { r = r, g = t, vel = new Vector2(0, 110f), life = 1.3f });
    }

    // 포도송이 7개가 사방으로 튀어 오른다
    void GrapeBurst(Vector3 pos)
    {
        for (int i = 0; i < 7; i++)
        {
            var go = new GameObject("Grape", typeof(RectTransform), typeof(Image));
            var im = go.GetComponent<Image>();
            im.sprite = emblemArt[0]; im.raycastTarget = false; im.preserveAspect = true;
            var r = (RectTransform)go.transform;
            r.SetParent(effectLayer, false);
            r.sizeDelta = Vector2.one * Random.Range(46f, 70f);
            r.position = pos;
            floaters.Add(new Floater { r = r, g = im, vel = new Vector2(Random.Range(-320f, 320f), Random.Range(450f, 750f)), life = 1f, spin = Random.Range(-360f, 360f), gravity = true });
        }
    }

    Vector3 At(Component c, Component fallback) { return effectAt ?? (c.gameObject.activeInHierarchy ? c.transform.position : fallback.transform.position); }

    // 돈 표시(HUD 글자의 왼쪽 부분) 바로 아래
    Vector3 MoneyPos() { Transform t = hudParts != null ? hudParts[0].transform : hudText.transform; return t.position + new Vector3(hudParts != null ? 0f : -420f, -55f, 0f) * t.lossyScale.x; }   // v41: 돈 알약 아래

    void UpdateEffects()
    {
        float dt = Time.unscaledDeltaTime, scale = effectLayer.lossyScale.x;
        for (int i = floaters.Count - 1; i >= 0; i--)
        {
            Floater f = floaters[i];
            f.age += dt;
            if (f.age >= f.life) { Destroy(f.r.gameObject); floaters.RemoveAt(i); continue; }
            if (f.gravity) f.vel.y += Gravity * dt;   // 중력: 위로 가는 속도가 점점 줄고 결국 떨어진다
            f.r.position += (Vector3)(f.vel * dt * scale);
            f.r.Rotate(0, 0, f.spin * dt);
            float k = f.age / f.life;
            Color c = f.g.color;
            c.a = k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f;   // 마지막 40% 동안 흐려진다
            f.g.color = c;
            if (!f.gravity) f.r.localScale = Vector3.one * (k < 0.15f ? 0.6f + k / 0.15f * 0.4f : 1f);   // 글자는 처음에 톡 커진다
        }

        // 창 열기 애니메이션: 꺼져 있다가 켜진 창을 찾아 시간을 0부터 센다
        GameObject[] windows = { panels[0], panels[1], panels[2], panels[3], panels[4], designPanel, statsPanel, bookPanel, achievePanel, buyPanel, menuPanel, settingsPanel, contestPanel, reportPanel };
        foreach (GameObject p in windows)
        {
            Transform w = p.transform.Find("Window");
            if (w == null) continue;
            if (!p.activeSelf) { openTimes[p] = -1f; continue; }
            float t = openTimes.TryGetValue(p, out float v) ? v : OpenSeconds;
            if (t < 0f) t = 0f;
            t += dt;
            openTimes[p] = t;
            w.localScale = Vector3.one * (0.85f + 0.15f * EaseOutBack(Mathf.Clamp01(t / OpenSeconds)));
        }
    }

    // 0 → 1 로 가다가 1을 살짝 넘었다 돌아오는 곡선
    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }
}
