using GameFrame.Demo;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GameFrame.Editor
{
    /// <summary>
    /// 一键在当前场景中搭建 2D MVC 示例对象的编辑器工具。
    /// </summary>
    public static class MVCDemoSetup
    {
        [MenuItem("Tools/MVC/Create 2D MVC Demo Objects", false, 20)]
        public static void CreateDemoObjects()
        {
            // 1. DemoGameApp (MVC 启动器)
            var existingApp = Object.FindAnyObjectByType<DemoGameApp>();
            if (existingApp == null)
            {
                var appGo = new GameObject("DemoGameApp");
                appGo.AddComponent<DemoGameApp>();
                Undo.RegisterCreatedObjectUndo(appGo, "Create DemoGameApp");
            }

            // 2. PlayerSpriteView (2D 表现视图)
            var existingPlayer = Object.FindAnyObjectByType<PlayerSpriteView>();
            GameObject playerGo;
            if (existingPlayer == null)
            {
                playerGo = new GameObject("Player_MVCView");
                playerGo.transform.position = Vector3.zero;
                playerGo.AddComponent<SpriteRenderer>();
                playerGo.AddComponent<PlayerSpriteView>();
                Undo.RegisterCreatedObjectUndo(playerGo, "Create PlayerSpriteView");
            }
            else
            {
                playerGo = existingPlayer.gameObject;
            }

            // 3. PlayerHudView (HUD 视图)
            var existingHud = Object.FindAnyObjectByType<PlayerHudView>();
            if (existingHud == null)
            {
                var hudGo = new GameObject("PlayerHUD_MVCView");
                hudGo.AddComponent<PlayerHudView>();
                Undo.RegisterCreatedObjectUndo(hudGo, "Create PlayerHudView");
            }

            Selection.activeGameObject = playerGo;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            Debug.Log("[MVC] 已在当前场景创建 2D MVC 示例对象（DemoGameApp / Player_MVCView / PlayerHUD_MVCView），按 Play 即可体验！");
        }
    }
}
