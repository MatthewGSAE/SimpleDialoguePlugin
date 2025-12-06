using System.Collections.Generic;
using UnityEngine;

namespace SimpleDialogue
{
    [System.Serializable]
    public class DialogueNodeEditorData
    {
        public string nodeId;
        public Vector2 position;
    }

    [CreateAssetMenu(fileName = "New Dialogue Graph", menuName = "SimpleDialogue/Dialogue Graph")]
    public class DialogueGraph : ScriptableObject
    {
        public DialogueGraphData data = new DialogueGraphData();

        // Editor-only visual data for node positions (not used at runtime)
        public List<DialogueNodeEditorData> editorNodes = new List<DialogueNodeEditorData>();

        public List<DialogueNodeData> Nodes
        {
            get => data.nodes;
            set => data.nodes = value;
        }

        public string StartNodeId
        {
            get => data.startNodeId;
            set => data.startNodeId = value;
        }

        public DialogueNodeEditorData GetEditorDataForNode(DialogueNodeData node)
        {
            if (node == null) return null;
            if (editorNodes == null) editorNodes = new List<DialogueNodeEditorData>();

            for (int i = 0; i < editorNodes.Count; i++)
            {
                if (editorNodes[i] != null && editorNodes[i].nodeId == node.id)
                    return editorNodes[i];
            }

            // If not found, create a new editor record with a default position
            var ed = new DialogueNodeEditorData
            {
                nodeId = node.id,
                position = new Vector2(100 + editorNodes.Count * 30, 100 + editorNodes.Count * 30)
            };
            editorNodes.Add(ed);
            return ed;
        }
    }
}