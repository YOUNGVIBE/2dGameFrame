using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace GameFrame.Editor
{
    [InitializeOnLoad]
    public static class CreateSpriteObject
    {
        static CreateSpriteObject()
        {
            // 在 Unity 编译/加载完成后自动执行
            EditorApplication.delayCall += EnsureSpriteObjectExists;
        }

        [MenuItem("GameObject/2D Object/Sprite Object (Origin)", false, 10)]
        [MenuItem("Tools/Scene/Generate 2D Sprite at Origin")]
        public static void EnsureSpriteObjectExists()
        {
            const string targetName = "SpriteObject";

            // 检查场景中是否已经存在同名对象，避免重复生成
            GameObject existing = GameObject.Find(targetName);
            if (existing != null)
            {
                Debug.Log($"[CreateSpriteObject] '{targetName}' 已存在于当前场景中。");
                return;
            }

            // 在原点 (0, 0, 0) 创建新的 GameObject
            GameObject go = new GameObject(targetName);
            go.transform.position = Vector3.zero;
            go.transform.rotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            // 添加 SpriteRenderer 组件
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();

            // 注册撤销操作并在 Hierarchy 中选中该对象
            Undo.RegisterCreatedObjectUndo(go, "Create 2D Sprite Object");
            Selection.activeGameObject = go;

            // 标记场景已修改并保存
            var activeScene = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);

            Debug.Log($"[CreateSpriteObject] 成功在场景 '{activeScene.name}' 原点 (0, 0, 0) 生成包含 SpriteRenderer 的 2D 游戏对象 '{targetName}'！");
        }
    }
}
