using UnityEngine;

namespace CardDuel
{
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
