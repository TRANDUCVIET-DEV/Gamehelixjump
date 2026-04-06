using UnityEngine;

public class UIShopManager : MonoBehaviour
{
    [Header("DANH SÁCH CÁC PANEL")]
    public GameObject trangChu;    // Kéo cái Scroll View hoặc Menu chính vào đây
    public GameObject trangLeague;  // Kéo cái Panel League bạn đã làm vào đây

    // Hàm này để gọi khi bấm nút League
    public void MoTrangLeague()
    {
        GameManager.LoadScene("League");
    }

    // Hàm này để gọi khi bấm nút X (Đóng) ở trang League
    public void VeTrangChu()
    {
        GameManager.LoadScene("Home");
    }

    // Hàm này để gọi khi bấm nút Play ở trang chủ
    public void OnClickPlay()
    {
        // Chuyển sang trang Splash trước khi vào game
        GameManager.LoadScene("Splash");
    }

    [Header("CHẾ ĐỘ XEM MAP THUẦN TÚY")]
    public GameObject[] cacGiaoDienCanAn; // Kéo TopUI, BottomUI, Btn_Play vào đây
    public GameObject nutThoatXemMap;     // Kéo một nút (chữ X hoặc Back) để thoát xem map

    // Gọi khi bấm nút Map ở Home
    public void MoCheDoXemMap()
    {
        foreach (var ui in cacGiaoDienCanAn)
        {
            if (ui != null) ui.SetActive(false);
        }
        if (nutThoatXemMap != null) nutThoatXemMap.SetActive(true);
    }

    // Gọi khi bấm nút X trên chế độ xem Map
    public void TatCheDoXemMap()
    {
        foreach (var ui in cacGiaoDienCanAn)
        {
            if (ui != null) ui.SetActive(true);
        }
        if (nutThoatXemMap != null) nutThoatXemMap.SetActive(false);
    }
}