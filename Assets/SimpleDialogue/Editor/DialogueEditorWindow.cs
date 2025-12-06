using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SimpleDialogue
{
    public class DialogueEditorWindow : EditorWindow
    {
        private DialogueGraph _graph;
        private Vector2 _scroll;
        private readonly Vector2 _canvasSize = new Vector2(6000, 6000);

        // Stores the on-screen rect for each node by its ID
        private readonly Dictionary<string, Rect> _nodeRects = new Dictionary<string, Rect>();

        [MenuItem("Window/SimpleDialogue/Dialogue Editor")]
        public static void ShowWindow()
        {
            var window = GetWindow<DialogueEditorWindow>("Dialogue Editor");
            window.minSize = new Vector2(600, 400);
        }

        private void OnGUI()
        {
            DrawGraphSelector();

            if (_graph == null)
            {
                EditorGUILayout.HelpBox("Assign a DialogueGraph asset to edit.", MessageType.Info);
                return;
            }

            DrawToolbar();
            DrawCanvas();
        }

        private void DrawGraphSelector()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Dialogue Graph", GUILayout.Width(100));
            var newGraph = (DialogueGraph)EditorGUILayout.ObjectField(_graph, typeof(DialogueGraph), false);
            if (newGraph != _graph)
            {
                _graph = newGraph;
                Repaint();
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Add Node", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                AddNode();
            }

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Recenter", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                _scroll = Vector2.zero;
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawCanvas()
        {
            if (_graph.Nodes == null)
                _graph.Nodes = new List<DialogueNodeData>();

            _scroll = EditorGUILayout.BeginScrollView(_scroll, true, true, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            var canvasRect = new Rect(0, 0, _canvasSize.x, _canvasSize.y);
            GUI.Box(canvasRect, GUIContent.none);

            _nodeRects.Clear();

            BeginWindows();

            for (int i = 0; i < _graph.Nodes.Count; i++)
            {
                var node = _graph.Nodes[i];
                if (string.IsNullOrEmpty(node.id))
                    node.id = $"Node_{i}";

                var ed = _graph.GetEditorDataForNode(node);

                // Adjust these to taste – you already made them bigger
                var size = new Vector2(300, 320);
                var rect = new Rect(ed.position, size);

                // Draw the window and get back its rect
                rect = GUI.Window(i, rect, DrawNodeWindow, node.id);

                // Save the position and rect for connection drawing
                ed.position = rect.position;
                _nodeRects[node.id] = rect;
            }

            EndWindows();

            // Draw connections AFTER all windows so we know their positions
            DrawConnections();

            EditorGUILayout.EndScrollView();
        }

        private void DrawNodeWindow(int id)
        {
            if (_graph == null || id < 0 || id >= _graph.Nodes.Count)
                return;

            var node = _graph.Nodes[id];

            EditorGUI.BeginChangeCheck();

            // Header / Start node label
            GUILayout.BeginHorizontal();
            GUILayout.Label("Node Settings", EditorStyles.boldLabel);
            if (_graph.StartNodeId == node.id)
            {
                GUILayout.FlexibleSpace();
                GUILayout.Label("START", EditorStyles.miniLabel);
            }
            GUILayout.EndHorizontal();

            node.id = EditorGUILayout.TextField("ID", node.id);
            node.characterId = EditorGUILayout.TextField("Character ID", node.characterId);

            GUILayout.Label("Line Text");
            node.lineText = EditorGUILayout.TextArea(node.lineText, GUILayout.MinHeight(40));

            GUILayout.Space(4);
            GUILayout.Label("Choices", EditorStyles.boldLabel);

            var choices = node.choices;
            if (choices == null)
                choices = node.choices = new List<DialogueChoiceData>();

            int newSize = Mathf.Max(0, EditorGUILayout.IntField("Count", choices.Count));
            while (newSize > choices.Count)
            {
                choices.Add(new DialogueChoiceData());
            }
            while (newSize < choices.Count)
            {
                choices.RemoveAt(choices.Count - 1);
            }

            for (int i = 0; i < choices.Count; i++)
            {
                EditorGUILayout.BeginVertical("box");
                choices[i].choiceText = EditorGUILayout.TextField("Text", choices[i].choiceText);
                choices[i].nextNodeId = EditorGUILayout.TextField("Next Node ID", choices[i].nextNodeId);
                EditorGUILayout.EndVertical();
            }

            GUILayout.Space(4);
            GUILayout.Label("Linear Next Node (when no choices)", EditorStyles.boldLabel);
            node.nextNodeId = EditorGUILayout.TextField("Next Node ID", node.nextNodeId);

            GUILayout.Space(4);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Set as Start Node"))
            {
                _graph.StartNodeId = node.id;
                EditorUtility.SetDirty(_graph);
            }

            if (GUILayout.Button("Delete Node"))
            {
                RemoveNodeAt(id);
                return; // this window has been removed
            }
            EditorGUILayout.EndHorizontal();

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(_graph);
            }

            GUI.DragWindow();
        }

        private void DrawConnections()
        {
            if (_graph == null || _graph.Nodes == null)
                return;

            Handles.BeginGUI();

            foreach (var node in _graph.Nodes)
            {
                if (node == null || string.IsNullOrEmpty(node.id))
                    continue;

                if (!_nodeRects.TryGetValue(node.id, out var fromRect))
                    continue;

                // Draw lines for choices (branching)
                if (node.choices != null)
                {
                    foreach (var choice in node.choices)
                    {
                        if (choice == null || string.IsNullOrEmpty(choice.nextNodeId))
                            continue;

                        if (!_nodeRects.TryGetValue(choice.nextNodeId, out var toRect))
                            continue;

                        DrawConnection(fromRect, toRect, new Color(1f, 0.8f, 0.2f)); // yellowish for choices
                    }
                }

                // Draw line for linear nextNodeId (when no choices)
                if (!string.IsNullOrEmpty(node.nextNodeId))
                {
                    if (_nodeRects.TryGetValue(node.nextNodeId, out var toRect))
                    {
                        DrawConnection(fromRect, toRect, Color.cyan); // cyan for linear flow
                    }
                }
            }

            Handles.EndGUI();
        }

        private void DrawConnection(Rect from, Rect to, Color color)
        {
            Vector3 startPos = new Vector3(from.xMax, from.center.y, 0);
            Vector3 endPos = new Vector3(to.xMin, to.center.y, 0);

            Vector3 startTan = startPos + Vector3.right * 50f;
            Vector3 endTan = endPos + Vector3.left * 50f;

            Handles.DrawBezier(startPos, endPos, startTan, endTan, color, null, 2f);
        }

        private void AddNode()
        {
            if (_graph.Nodes == null)
                _graph.Nodes = new List<DialogueNodeData>();

            Undo.RecordObject(_graph, "Add Dialogue Node");

            var node = new DialogueNodeData
            {
                id = $"Node_{_graph.Nodes.Count}",
                characterId = "",
                lineText = "",
                nextNodeId = ""
            };
            _graph.Nodes.Add(node);

            // Ensure editor data exists for this node
            _graph.GetEditorDataForNode(node);

            EditorUtility.SetDirty(_graph);
        }

        private void RemoveNodeAt(int index)
        {
            if (index < 0 || index >= _graph.Nodes.Count)
                return;

            Undo.RecordObject(_graph, "Remove Dialogue Node");

            var node = _graph.Nodes[index];

            // Remove associated editor data
            if (_graph.editorNodes != null)
            {
                _graph.editorNodes.RemoveAll(ed => ed != null && ed.nodeId == node.id);
            }

            _graph.Nodes.RemoveAt(index);

            EditorUtility.SetDirty(_graph);
        }
    }
}