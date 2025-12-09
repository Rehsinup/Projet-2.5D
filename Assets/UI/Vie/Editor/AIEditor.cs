using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

[CustomEditor(typeof(AI))]
public class AIEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();
        InspectorElement.FillDefaultInspector(root, serializedObject, this);
        Button InitStateMachine = new Button(OnButtonClick)
        {
            text = "Reload State Machine"
        };

        root.Add(InitStateMachine);

        return root;
    }

    void OnButtonClick()
    {
        AI ai = (AI)target;
        ai.InitStateMachine();
    }
}
