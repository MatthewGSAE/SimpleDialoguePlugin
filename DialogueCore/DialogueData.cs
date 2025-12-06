using System;
using System.Collections.Generic;

namespace SimpleDialogue   // IMPORTANT: same namespace as your Unity scripts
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

        public string lineText;           // the line the player sees

        public List<DialogueChoiceData> choices = new List<DialogueChoiceData>();

        // Used if there are no choices (linear)
        public string nextNodeId;
    }

    [Serializable]
    public class DialogueGraphData
    {
        public string graphId;
        public string startNodeId;
        public List<DialogueNodeData> nodes = new List<DialogueNodeData>();
    }
}