using UnityEngine;

// v26: 소리. 배경 음악은 힉스필드로 만든 60초 곡을 반복하고, 효과음은 코드로 계산해서 만든다.
//      - 배경 음악: 플레이어 2개를 번갈아 쓴다. 곡이 끝나기 4초 전에 다른 플레이어로 처음부터 틀면서
//        3초 동안 한쪽은 줄이고 한쪽은 키운다 (크로스페이드). 그래서 끝과 처음이 끊기지 않는다
//      - v33: 배경 음악·효과음 음량은 설정 창 슬라이더로 바꾸고 PlayerPrefs에 기억한다
//      - 효과음: 음 높이 공식 주파수 = 440 × 2^((음번호 - 69) / 12) 로 사인파를 계산해 짧은 소리를 만든다
public class Sound : MonoBehaviour
{
    public static Sound Instance;
    public static bool Muted;
    public static float MusicVolume = 0.45f, EffectVolume = 1f;   // v33: 설정 창에서 바꾸는 음량

    const float FadeSeconds = 3f, StartBefore = 4f, SampleRate = 44100f;

    AudioSource[] bgm = new AudioSource[2];
    AudioSource sfx;
    int playing = 0;                 // 지금 주로 들리는 배경 음악 플레이어 번호
    float fade = -1f;                // 크로스페이드가 진행된 시간 (음수면 안 하는 중)
    AudioClip click, coin, harvest, achieve, medal, brew;

    public void Init(AudioClip music)
    {
        Instance = this;
        Muted = PlayerPrefs.GetInt("muted", 0) == 1;
        MusicVolume = PlayerPrefs.GetFloat("musicVolume", 0.45f);
        EffectVolume = PlayerPrefs.GetFloat("effectVolume", 1f);
        for (int i = 0; i < 2; i++)
        {
            bgm[i] = gameObject.AddComponent<AudioSource>();
            bgm[i].clip = music;
            bgm[i].volume = 0f;
        }
        sfx = gameObject.AddComponent<AudioSource>();
        bgm[0].volume = MusicVolume;
        bgm[0].Play();

        click = MakeClip(new[] { 84 }, 0.05f, 0.25f);               // 짧고 높은 '틱'
        coin = MakeClip(new[] { 83, 88 }, 0.12f, 0.5f);              // 시-미: 동전 소리
        harvest = MakeClip(new[] { 72, 76, 79 }, 0.1f, 0.45f);       // 도-미-솔: 수확
        achieve = MakeClip(new[] { 72, 76, 79, 84 }, 0.13f, 0.5f);   // 도-미-솔-도: 업적
        medal = MakeClip(new[] { 67, 72, 76, 79, 84, 84 }, 0.16f, 0.55f);   // 팡파르: 메달
        brew = MakeClip(new[] { 55, 52, 48 }, 0.14f, 0.45f);         // 내려가는 낮은 음: 와인이 차오름
        AudioListener.volume = Muted ? 0f : 1f;
    }

    // 음 번호들을 차례로 이어 붙인 소리. 음마다 처음엔 크고 점점 작아진다 (종이나 현을 튕긴 느낌)
    static AudioClip MakeClip(int[] notes, float noteSeconds, float volume)
    {
        int perNote = (int)(SampleRate * noteSeconds);
        int tail = (int)(SampleRate * 0.25f);                       // 마지막 음은 조금 더 울리게
        float[] data = new float[perNote * notes.Length + tail];
        for (int n = 0; n < notes.Length; n++)
        {
            float freq = 440f * Mathf.Pow(2f, (notes[n] - 69) / 12f);
            int length = n == notes.Length - 1 ? perNote + tail : perNote * 2;
            for (int i = 0; i < length && n * perNote + i < data.Length; i++)
            {
                float t = i / SampleRate;
                float env = Mathf.Exp(-t * 9f);                        // 점점 작아짐
                float wave = Mathf.Sin(2f * Mathf.PI * freq * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * freq * t);   // 기본음 + 배음 조금
                data[n * perNote + i] += wave * env * volume * 0.6f;
            }
        }
        var clip = AudioClip.Create("sfx", data.Length, 1, (int)SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    void Update()
    {
        AudioSource now = bgm[playing], next = bgm[1 - playing];
        if (fade < 0f && now.isPlaying && now.time > now.clip.length - StartBefore)
        {
            next.time = 0f;
            next.Play();
            fade = 0f;
        }
        if (fade < 0f) now.volume = MusicVolume;   // v33: 슬라이더를 움직이면 바로 반영
        if (fade >= 0f)
        {
            fade += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(fade / FadeSeconds);
            now.volume = MusicVolume * (1f - k);
            next.volume = MusicVolume * k;
            if (k >= 1f) { now.Stop(); playing = 1 - playing; fade = -1f; }
        }
    }

    public static void Play(string name)
    {
        if (Instance == null) return;
        AudioClip c = name == "coin" ? Instance.coin : name == "harvest" ? Instance.harvest : name == "achieve" ? Instance.achieve
                    : name == "medal" ? Instance.medal : name == "brew" ? Instance.brew : Instance.click;
        Instance.sfx.PlayOneShot(c, EffectVolume);
    }

    public static void Toggle()
    {
        Muted = !Muted;
        AudioListener.volume = Muted ? 0f : 1f;
        PlayerPrefs.SetInt("muted", Muted ? 1 : 0);
    }
}
