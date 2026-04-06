using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MayDeLevel : MonoBehaviour
{
    [Header("--- 1. Cấu hình Level ---")]
    public GameObject levelPrefab;
    public int tongSoLevel = 100;

    public float khoangCachY = 800f;
    public float doNgoanNgoeo = 180f;

    [Header("--- 2. Tùy chỉnh vị trí Chữ ---")]
    public float doXechCuaChu = 60f;

    [Header("--- 3. Hình ảnh Trạng thái ---")]
    public Sprite anhDaChoi;
    public Sprite anhHienTai;
    public Sprite anhChuaChoi;

    [Header("--- 4. Nút bấm thông minh ---")]
    public GameObject nutPlay;
    public float lechDeAnPlay = 3f;

    public GameObject nutQuayVe;
    public float lechDeHienMuiTen = 6f;
    public RectTransform muiTenIcon;

    [Header("--- 5. Tham chiếu hệ thống UI ---")]
    public ScrollRect cuonMap;
    public Transform tamZoom;

    private GameObject cucHienTai;
    private RectTransform contentRect;
    private List<GameObject> cacCucLevel = new List<GameObject>();

    void Start()
    {
        if (levelPrefab == null) return;

        // An toàn, tránh lỗi level < 1
        GameManager.CurrentLevel = Mathf.Clamp(GameManager.CurrentLevel, 1, tongSoLevel);
        GameManager.HighestUnlockedLevel = Mathf.Clamp(GameManager.HighestUnlockedLevel, 1, tongSoLevel);

        contentRect = GetComponent<RectTransform>();
        contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, (tongSoLevel + 1) * khoangCachY);

        for (int i = 1; i <= tongSoLevel; i++)
        {
            GameObject cucMoi = Instantiate(levelPrefab, transform);
            cucMoi.name = "Level_" + i;
            cacCucLevel.Add(cucMoi);

            RectTransform rt = cucMoi.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(Mathf.Sin(i * 0.8f) * doNgoanNgoeo, i * khoangCachY);

            // Thêm nút bấm cho từng cục Level (Để chọn)
            Button btnCuc = cucMoi.GetComponent<Button>();
            if (btnCuc == null) btnCuc = cucMoi.AddComponent<Button>();

            int targetLevel = i;
            btnCuc.onClick.AddListener(() => {
                if (targetLevel <= GameManager.HighestUnlockedLevel)
                {
                    // Nếu đã mở khóa -> Đặt làm màn đang chơi và Cập nhật hình ảnh!
                    GameManager.CurrentLevel = targetLevel;
                    UpdateVisuals();
                    FocusToCurrentLevel(false); // Zoom tới nhẹ nhàng
                }
            });
        }

        // Cập nhật giao diện toàn bộ (Mở khóa / Chưa Mở khóa / Đã Chọn)
        UpdateVisuals();
        
        // Focus thẳng vào màn đang chơi lúc vừa mở
        FocusToCurrentLevel(true);

        // Gắn chức năng Load Game cho nút Play
        if (nutPlay != null)
        {
            Button playBtn = nutPlay.GetComponent<Button>();
            if (playBtn != null)
            {
                // Khi bấm nút Play to giữa màn hình, tải màn Hiện Tại
                playBtn.onClick.RemoveAllListeners();
                playBtn.onClick.AddListener(() => {
                    GameManager.LoadGame(new LevelStartData() { GameType = GameType.New, StartScore = 0 });
                });
            }
        }
    }

    private void UpdateVisuals()
    {
        int maxLvl = GameManager.HighestUnlockedLevel;
        int curLvl = GameManager.CurrentLevel;

        for (int i = 1; i <= tongSoLevel; i++)
        {
            GameObject cuc = cacCucLevel[i - 1];
            
            if (i == curLvl) cucHienTai = cuc;

            TextMeshProUGUI chuSo = cuc.GetComponentInChildren<TextMeshProUGUI>();
            Image hinhAnh = cuc.GetComponent<Image>();
            Transform oKhoaTransform = cuc.transform.Find("O_Khoa");
            GameObject oKhoa = (oKhoaTransform != null) ? oKhoaTransform.gameObject : null;

            if (chuSo != null) chuSo.text = i.ToString();

            float yGoc = (chuSo != null) ? chuSo.rectTransform.anchoredPosition.y : 0;

            if (hinhAnh != null)
            {
                if (i == curLvl) // ĐANG CHỌN / HIỆN TẠI
                {
                    hinhAnh.sprite = anhHienTai;
                    if (oKhoa != null) oKhoa.SetActive(false);
                    if (chuSo != null)
                    {
                        chuSo.color = Color.black;
                        chuSo.rectTransform.anchoredPosition = new Vector2(chuSo.rectTransform.anchoredPosition.x, yGoc); // Có thể đặt lại y gốc cứng nếu lệch
                    }
                }
                else if (i <= maxLvl) // ĐÃ MỞ KHÓA nhưng không chọn
                {
                    hinhAnh.sprite = anhDaChoi;
                    if (oKhoa != null) oKhoa.SetActive(false);
                    if (chuSo != null)
                    {
                        chuSo.color = Color.white;
                        chuSo.rectTransform.anchoredPosition = new Vector2(chuSo.rectTransform.anchoredPosition.x, yGoc);
                    }
                }
                else // CHƯA MỞ KHÓA
                {
                    hinhAnh.sprite = anhChuaChoi;
                    if (oKhoa != null) oKhoa.SetActive(true);
                    if (chuSo != null)
                    {
                        chuSo.color = new Color(1, 1, 1, 0.4f);
                        // Khi khóa, đẩy chữ lệch theo biến doXechCuaChu (như bản cũ)
                        chuSo.rectTransform.anchoredPosition = new Vector2(chuSo.rectTransform.anchoredPosition.x, yGoc + doXechCuaChu); 
                    }
                }
            }
        }
    }

    void Update()
    {
        if (cucHienTai == null || tamZoom == null || contentRect == null) return;

        Vector3 tamLocal = contentRect.InverseTransformPoint(tamZoom.position);
        Vector3 levelLocal = contentRect.InverseTransformPoint(cucHienTai.transform.position);
        float lechY = tamLocal.y - levelLocal.y;

        float nguongAnPlay = khoangCachY * lechDeAnPlay;
        float nguongHienMuiTen = khoangCachY * lechDeHienMuiTen;

        if (nutPlay != null)
        {
            if (Mathf.Abs(lechY) > nguongAnPlay) nutPlay.SetActive(false);
            else nutPlay.SetActive(true);
        }

        if (nutQuayVe != null)
        {
            if (Mathf.Abs(lechY) > nguongHienMuiTen)
            {
                nutQuayVe.SetActive(true);
                if (muiTenIcon != null)
                {
                    muiTenIcon.localEulerAngles = new Vector3(0, 0, lechY > 0 ? 0 : 180);
                }
            }
            else
            {
                nutQuayVe.SetActive(false);
            }
        }
    }

    public void FocusToCurrentLevel(bool instant = false)
    {
        if (cucHienTai == null || contentRect == null) return;

        Vector3 tamLocal = contentRect.InverseTransformPoint(tamZoom.position);
        Vector3 levelLocal = contentRect.InverseTransformPoint(cucHienTai.transform.position);
        float lechY = tamLocal.y - levelLocal.y;

        Vector2 posMoi = new Vector2(contentRect.anchoredPosition.x, contentRect.anchoredPosition.y + lechY);

        if (instant) contentRect.anchoredPosition = posMoi;
        else StartCoroutine(SmoothScroll(posMoi));
    }

    System.Collections.IEnumerator SmoothScroll(Vector2 target)
    {
        float t = 0;
        Vector2 startPos = contentRect.anchoredPosition;
        if (cuonMap != null) cuonMap.StopMovement();

        while (t < 1f)
        {
            t += Time.deltaTime * 5f;
            contentRect.anchoredPosition = Vector2.Lerp(startPos, target, t);
            yield return null;
        }
    }
}