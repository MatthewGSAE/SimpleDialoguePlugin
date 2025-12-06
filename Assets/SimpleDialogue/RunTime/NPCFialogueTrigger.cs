using UnityEngine;

namespace SimpleDialogue
{
    public class NPCDialogueTrigger : MonoBehaviour
    {
        public DialogueController controller;
        public DialogueGraph dialogueGraph;

        // You can call this from a button, OnMouseDown, trigger, etc.
        public void StartDialogue()
        {
            if (controller == null || dialogueGraph == null)
            {
                Debug.LogWarning("NPCDialogueTrigger: Missing controller or dialogueGraph.");
                return;
            }

            controller.StartDialogueWithGraph(dialogueGraph);
        }

        // Optional: if you want click-to-talk in the scene
        private void OnMouseDown()
        {
            StartDialogue();
        }
    }
}