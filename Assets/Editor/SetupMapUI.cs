using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.Events;
using UnityEngine.Events;

public class SetupMapUI : EditorWindow
{
    [MenuItem("Tools/Tu Dong Cai Dat Map UI")]
    public static void Setup()
    {
        // 1. Kiểm tra xem có đang ở Home không
        GameObject uiManagerGO = GameObject.Find("UIManager");
        if(uiManagerGO == null) {
            EditorUtility.DisplayDialog("Lỗi", "Vui lòng mở Scene 'Home' trước khi chạy công cụ này!", "OK");
            return;
        }

        UIShopManager uiShopManager = uiManagerGO.GetComponent<UIShopManager>();
        if(uiShopManager == null) {
            EditorUtility.DisplayDialog("Lỗi", "Không tìm thấy Component UIShopManager trên UIManager!", "OK");
            return;
        }

        // 2. Tự động lấy các giao diện cần ẩn (TopUI, BottomUI, Btn_Play)
        GameObject topUI = GameObject.Find("TopUI");
        GameObject bottomUI = GameObject.Find("BottomUI"); 
        GameObject btnPlay = GameObject.Find("Btn_Play");
        
        Undo.RecordObject(uiShopManager, "Cài đặt UI Map");
        uiShopManager.cacGiaoDienCanAn = new GameObject[] { topUI, bottomUI, btnPlay };

        // 3. Tự động thiết lập nút Map ở BottomBar
        GameObject mapBtnGO = GameObject.Find("map");
        if(mapBtnGO == null && bottomUI != null) {
            Transform mapT = bottomUI.transform.Find("BottomBar/map");
            if(mapT != null) mapBtnGO = mapT.gameObject;
        }

        if(mapBtnGO != null)
        {
            Button mapBtn = mapBtnGO.GetComponent<Button>();
            if(mapBtn != null)
            {
                Undo.RecordObject(mapBtn, "Sửa lệnh nút map");
                // Xóa các lệnh cũ
                for(int i = mapBtn.onClick.GetPersistentEventCount() - 1; i >= 0; i--) {
                    UnityEventTools.RemovePersistentListener(mapBtn.onClick, i);
                }
                // Thêm lệnh tự động MoCheDoXemMap
                UnityAction action = new UnityAction(uiShopManager.MoCheDoXemMap);
                UnityEventTools.AddVoidPersistentListener(mapBtn.onClick, action);
            }
        }

        // 4. Tự động tạo Nút Đỏ chữ X để thoát xem Map
        GameObject canvas = GameObject.Find("Canvas");
        GameObject nutThoatMap = GameObject.Find("Nut_ThoatMap_TuDong");
        if (nutThoatMap == null && canvas != null)
        {
            nutThoatMap = new GameObject("Nut_ThoatMap_TuDong");
            nutThoatMap.transform.SetParent(canvas.transform, false);
            
            RectTransform rt = nutThoatMap.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(30, -30); // Cách lề trái 30, trên 30
            rt.sizeDelta = new Vector2(100, 100);

            // Nền nút màu Đỏ
            Image img = nutThoatMap.AddComponent<Image>();
            img.color = new Color(0.8f, 0.2f, 0.2f, 1f); 
            
            // Chữ X nằm chính giữa
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(nutThoatMap.transform, false);
            Text t = textGO.AddComponent<Text>();
            t.text = "X";
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.fontSize = 60;
            textGO.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);

            // Tạo chức năng bấm cho nút Thoát Map
            Button btn = nutThoatMap.AddComponent<Button>();
            UnityAction action = new UnityAction(uiShopManager.TatCheDoXemMap);
            UnityEventTools.AddVoidPersistentListener(btn.onClick, action);

            nutThoatMap.SetActive(false); // Ẩn mặc định (Chỉ mở khi bấm xem Map)
            Undo.RegisterCreatedObjectUndo(nutThoatMap, "Tạo nút Thoát Map");
        }

        uiShopManager.nutThoatXemMap = nutThoatMap;

        // Lưu thay đổi vào Scene
        EditorUtility.SetDirty(uiShopManager);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        
        EditorUtility.DisplayDialog("Thành Công", "Đã thiết lập tự động thành công 100% chế độ Map!\n\nNút X (chữ đỏ) đã được giấu sẵn ở góc trái màn hình, chỉ bật lên khi xem Map.\n\nHãy bấm Ctrl+S để lưu Scene, rồi ấn Play để chơi thử nhé!", "Quá Tuyệt!");
    }
}
