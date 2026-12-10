using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// v22: 큰 지도 보기. 지도(RectTransform)를 통째로 옮기고 키워서 카메라처럼 쓴다.
//      - 끌기: 마우스를 누른 채 움직인 만큼 지도 위치를 옮긴다
//      - 휠: 지도 크기를 바꾸되, 마우스가 가리키던 지점이 그대로 마우스 아래에 남도록 위치를 같이 고친다
//      - 지도 끝이 화면 안으로 들어오지 않게 위치와 크기를 막는다
public class MapView : MonoBehaviour
{
    public float startZoom = 0.8f, maxZoom = 1.4f;
    public static bool Dragged;          // 이번 클릭이 '끌기'였는지 (건물 창이 열리지 않게)

    const float DragThreshold = 10f;      // 이만큼(화면 픽셀) 움직여야 끌기로 본다
    const float WheelSpeed = 0.0015f;

    RectTransform map, view;              // 지도와 지도를 보여 주는 화면(캔버스)
    Canvas canvas;
    List<Transform> nameTags = new List<Transform>();   // 건물 이름표 (축소해도 읽히게 크기를 거꾸로 키운다)
    bool pressing;
    Vector2 pressPos, lastPos;

    void Start()
    {
        map = (RectTransform)transform;
        view = (RectTransform)map.parent;
        canvas = GetComponentInParent<Canvas>();
        foreach (Transform t in GetComponentsInChildren<Transform>(true)) if (t.name == "NameTag") nameTags.Add(t);
        map.localScale = Vector3.one * startZoom;
        map.anchoredPosition = Vector2.zero;
        Clamp();
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;
        Vector2 pos = mouse.position.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame)
        {
            pressing = PointerOnMap(pos);   // 창이나 버튼 위에서 누른 것은 끌기가 아니다
            pressPos = lastPos = pos;
            Dragged = false;
        }
        if (pressing && mouse.leftButton.isPressed)
        {
            if ((pos - pressPos).magnitude > DragThreshold) Dragged = true;
            if (Dragged) map.anchoredPosition += (pos - lastPos) / canvas.scaleFactor;   // 화면 픽셀 → 캔버스 단위
            lastPos = pos;
        }
        if (mouse.leftButton.wasReleasedThisFrame) pressing = false;

        float wheel = mouse.scroll.ReadValue().y;
        if (wheel != 0f && PointerOnMap(pos)) Zoom(pos, wheel * WheelSpeed);
        Clamp();
    }

    void Zoom(Vector2 screenPos, float amount)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(map, screenPos, null, out Vector2 before);   // 마우스가 가리키는 지도 위 지점
        float zoom = Mathf.Clamp(map.localScale.x * (1f + amount), MinZoom(), maxZoom);
        map.localScale = Vector3.one * zoom;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(map, screenPos, null, out Vector2 after);
        map.anchoredPosition += (after - before) * zoom;   // 그 지점이 다시 마우스 아래로 오게 옮긴다
    }

    // 지도가 화면을 다 덮는 가장 작은 크기
    float MinZoom()
    {
        return Mathf.Max(view.rect.width / map.rect.width, view.rect.height / map.rect.height);
    }

    void Clamp()
    {
        float zoom = Mathf.Max(map.localScale.x, MinZoom());
        map.localScale = Vector3.one * zoom;
        float maxX = (map.rect.width * zoom - view.rect.width) / 2f;
        float maxY = (map.rect.height * zoom - view.rect.height) / 2f;
        Vector2 p = map.anchoredPosition;
        map.anchoredPosition = new Vector2(Mathf.Clamp(p.x, -maxX, maxX), Mathf.Clamp(p.y, -maxY, maxY));
        foreach (Transform t in nameTags) t.localScale = Vector3.one * Mathf.Max(1f, 0.8f / zoom);
    }

    // 마우스 아래 맨 위 UI가 지도(배경·건물)인지 확인
    bool PointerOnMap(Vector2 screenPos)
    {
        var data = new PointerEventData(EventSystem.current) { position = screenPos };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, hits);
        return hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(map);
    }
}
