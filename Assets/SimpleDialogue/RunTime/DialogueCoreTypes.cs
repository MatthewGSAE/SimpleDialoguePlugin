using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimpleDialogue
{
    [Serializable]
    public class DialogueChoiceData
    {
        public string choiceText;   // text shown on the choice button
        public string nextNodeId;   // ID of the node this choice leads to
    }

    [Serializable]
    public class DialogueNodeData
    {
        public string id;                 // unique ID for this node
        public string characterId;        // which character is speaking

        [TextArea]
        public string lineText;           // the line the player sees

        public List<DialogueChoiceData> choices = new List<DialogueChoiceData>();

        // Used if there are no choices (linear flow)
        public string nextNodeId;
    }

    [Serializable]
    public class DialogueGraphData
    {
        public string graphId;
        public string startNodeId;
        public List<DialogueNodeData> nodes = new List<DialogueNodeData>();
    }

    // Core dialogue logic used by DialogueController
    public class DialogueRunner
    {
        private DialogueGraphData _graph;
        private DialogueNodeData _currentNode;
        private bool _isFinished;

        public DialogueRunner(DialogueGraphData graph)
        {
            _graph = graph ?? throw new ArgumentNullException(nameof(graph));
        }

        public void Start()
        {
            _isFinished = false;
            _currentNode = FindNodeById(_graph.startNodeId);
        }

        public DialogueNodeData CurrentNode => _currentNode;
        public bool IsFinished => _isFinished;

        public IReadOnlyList<DialogueChoiceData> GetCurrentChoices()
        {
            if (_currentNode == null) return Array.Empty<DialogueChoiceData>();
            return _currentNode.choices;
        }

        public void Next()
        {
            if (_isFinished || _currentNode == null) return;

            // If there are choices, we don't auto-advance
            if (_currentNode.choices != null && _currentNode.choices.Count > 0)
                return;

            if (string.IsNullOrEmpty(_currentNode.nextNodeId))
            {
                _isFinished = true;
                _currentNode = null;
                return;
            }

            _currentNode = FindNodeById(_currentNode.nextNodeId);
            if (_currentNode == null)
            {
                _isFinished = true;
            }
        }

        public void Choose(int index)
        {
            if (_isFinished || _currentNode == null) return;
            if (_currentNode.choices == null || index < 0 || index >= _currentNode.choices.Count) return;

            var choice = _currentNode.choices[index];
            if (string.IsNullOrEmpty(choice.nextNodeId))
            {
                _isFinished = true;
                _currentNode = null;
                return;
            }

            _currentNode = FindNodeById(choice.nextNodeId);
            if (_currentNode == null)
            {
                _isFinished = true;
            }
        }

        private DialogueNodeData FindNodeById(string id)
        {
            if (_graph == null || _graph.nodes == null) return null;
            for (int i = 0; i < _graph.nodes.Count; i++)
            {
                if (_graph.nodes[i].id == id)
                    return _graph.nodes[i];
            }
            return null;
        }
    }
}