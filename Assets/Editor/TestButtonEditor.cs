using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TestButton))]
[CanEditMultipleObjects]
public class TestButtonEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // 기본 필드(= UnityEvent) 먼저 그리기
        DrawDefaultInspector();

        EditorGUILayout.Space();

        // 다중 선택 지원
        using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(GUI.GetNameOfFocusedControl()) && targets == null))
        {
            if (GUILayout.Button("Run Test Event"))
            {
                foreach (var t in targets)
                {
                    var comp = t as TestButton;
                    if (comp == null) continue;

                    // Undo 기록(씬 변경 추적)
                    Undo.RecordObject(comp, "Run Test Event");
                    comp.Run();

                    // 에디터 모드에서도 변경 사항 저장 필요 시
                    EditorUtility.SetDirty(comp);
                }
            }
        }

        // 상태 힌트
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("에디터 모드에서도 실행되지만, 일부 API는 플레이 모드에서만 동작합니다.", MessageType.Info);
        }
    }
}
