using UnityEngine;

namespace CardDuel
{
    /// <summary>
    /// สร้างเกมให้อัตโนมัติเมื่อกด Play ในซีนไหนก็ได้ ไม่ต้องลากอะไรลงซีน
    /// (ถ้าไม่ต้องการแบบอัตโนมัติ ให้ลบไฟล์นี้ แล้วสร้าง GameObject ใส่ GameManager + GameUI เอง)
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Object.FindFirstObjectByType<GameManager>() != null) return;

            var root = new GameObject("CardDuel");
            var manager = root.AddComponent<GameManager>();
            var ui = root.AddComponent<GameUI>();
            ui.Init(manager);
            manager.StartGame();
        }
    }
}
