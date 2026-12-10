using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// v33: ESC 메뉴와 설정. ESC를 누르면 열린 창부터 하나씩 닫고, 닫을 창이 없으면 메뉴를 연다(메뉴가 떠 있는 동안 시간이 멈춤).
// 메뉴: 계속하기 · 저장하기 · 설정 · 튜토리얼 다시 보기 · 타이틀로 · 게임 종료.
// 설정: 배경 음악·효과음 음량 슬라이더, 전체 화면. 설정 값은 PlayerPrefs(컴퓨터에 남는 작은 저장소)에 기억해서 다음 실행에도 그대로.
public partial class Village
{
    public GameObject menuPanel, settingsPanel;
    public Button menuButton;   // 화면 위 '메뉴' 버튼 (ESC와 같음)
    public Button resumeButton, saveButton, settingsButton, tutorialAgainButton, titleButton, quitButton, settingsCloseButton, fullscreenButton;
    public Slider musicSlider, effectSlider;
    public Text menuMessage, musicValue, effectValue;

    bool MenuOpen() { return menuPanel.activeSelf || settingsPanel.activeSelf; }

    void StartMenu()
    {
        menuButton.onClick.AddListener(() => ShowMenu(true));
        resumeButton.onClick.AddListener(() => ShowMenu(false));
        saveButton.onClick.AddListener(() => { Save(); menuMessage.text = "<color=#2E7D32>저장했습니다 (" + year + "년차 " + month + "월)</color>"; });
        settingsButton.onClick.AddListener(() => { menuPanel.SetActive(false); settingsPanel.SetActive(true); });
        settingsCloseButton.onClick.AddListener(() => { settingsPanel.SetActive(false); menuPanel.SetActive(true); });
        tutorialAgainButton.onClick.AddListener(() => { tutorialStep = 0; ShowMenu(false); });
        titleButton.onClick.AddListener(() => { Save(); SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); });   // 저장하고 씬을 처음부터 다시 연다 → 타이틀
        quitButton.onClick.AddListener(() => { Save(); Application.Quit(); });
        musicSlider.SetValueWithoutNotify(Sound.MusicVolume / 0.9f);   // 슬라이더 1 = 음량 0.9
        effectSlider.SetValueWithoutNotify(Sound.EffectVolume);
        musicSlider.onValueChanged.AddListener(v => { Sound.MusicVolume = v * 0.9f; PlayerPrefs.SetFloat("musicVolume", Sound.MusicVolume); });
        effectSlider.onValueChanged.AddListener(v => { Sound.EffectVolume = v; PlayerPrefs.SetFloat("effectVolume", v); Sound.Play("coin"); });
        fullscreenButton.onClick.AddListener(() => Screen.fullScreen = !Screen.fullScreen);
        menuPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    void ShowMenu(bool open)
    {
        menuPanel.SetActive(open);
        settingsPanel.SetActive(false);
        menuMessage.text = "";
    }

    // ESC: 맨 위에 떠 있는 창부터 닫는다. 결정이 필요한 창(품평회·결산·클리어·타이틀)은 건드리지 않는다
    void UpdateMenu()
    {
        musicValue.text = Mathf.RoundToInt(musicSlider.value * 100) + "%";
        effectValue.text = Mathf.RoundToInt(effectSlider.value * 100) + "%";
        fullscreenButton.GetComponentInChildren<Text>().text = Screen.fullScreen ? "켬" : "끔";
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (titlePanel.activeSelf || contestPanel.activeSelf || reportPanel.activeSelf || clearPanel.activeSelf) return;
        if (shelfPanel.activeSelf) { shelfPanel.SetActive(false); return; }   // v42: 선반 창부터 닫는다
        if (settingsPanel.activeSelf) { settingsPanel.SetActive(false); menuPanel.SetActive(true); return; }
        if (menuPanel.activeSelf) { ShowMenu(false); return; }
        if (shopRoot.activeSelf) { if (shopCardIndex >= 0) shopCardIndex = -1; else ExitWinery(); return; }   // v40
        if (cellarRoot.activeSelf) { if (cellarCard.activeSelf) cellarCard.SetActive(false); else ExitWinery(); return; }   // v39
        if (wineryRoot.activeSelf) { if (wineryCard >= 0) wineryCard = -1; else ExitWinery(); return; }   // v38: 양조장 안이면 카드 → 밖으로
        GameObject[] popups = { designPanel, statsPanel, bookPanel, achievePanel, buyPanel };
        foreach (GameObject p in popups) if (p.activeSelf) { p.SetActive(false); return; }
        foreach (GameObject p in panels) if (p.activeSelf) { Open(-1); return; }
        ShowMenu(true);
    }
}
