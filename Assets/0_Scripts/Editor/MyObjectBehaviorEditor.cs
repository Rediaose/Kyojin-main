using _0_Scripts.Modules;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(Slot))]
    public class MyObjectBehaviorEditor : UnityEditor.Editor
    {
        // 当选中物体时调用
        private void OnEnable()
        {
            // // 如果该物体是选中的
            // if (Selection.activeGameObject == ((Slot)target).gameObject)
            // {
            //     // 执行一些操作
            //     Debug.Log("MyComponent 被选中了!");
            //     ((Slot)target).OnSelected();
            // }
        }
    }
}