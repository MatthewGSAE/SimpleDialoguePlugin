using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SimpleDialogue
{
    public class DialogueController : MonoBehaviour
    {
        [Header("Data")]
        public DialogueGraph dialogueGraph;
        public List<CharacterData> characterDatabase;

        [Header("Behaviour")]
        public bool autoStartOnAwake = false;

        private DialogueRunner _runner;
        private CharacterData _currentCharacter;
        private string _currentText;

        [Header("Events")]
        public UnityEvent OnLineUpdated;
        public UnityEvent OnChoicesUpdated;
        public UnityEvent OnDialogueFinished;

        public string CurrentSpeakerName => _currentCharacter != null ? _currentCharacter.displayName : "";
        public Sprite CurrentPortrait => _currentCharacter != null ? _currentCharacter.portrait : null;
        public string CurrentText => _currentText;
        public List<string> CurrentChoices { get; private set; } = new List<string>();

        public bool IsRunning => _runner != null && !_runner.IsFinished;

        private void Awake()
        {
            if (autoStartOnAwake)
                StartDialogue();
        }

        public void StartDialogue()
        {
            if (dialogueGraph == null || dialogueGraph.data == null)
            {
                Debug.LogWarning("DialogueController: No DialogueGraph assigned.");
                return;
            }

            _runner = new DialogueRunner(dialogueGraph.data);
            _runner.Start();

            if (_runner.CurrentNode == null)
            {
                Debug.LogWarning("DialogueController: Start node not found.");
                return;
            }

            UpdateStateFromRunner();
        }

        public void StartDialogueWithGraph(DialogueGraph graph)
        {
            if (graph == null)
            {
                Debug.LogWarning("DialogueController: StartDialogueWithGraph called with null graph.");
                return;
            }

            dialogueGraph = graph;
            StartDialogue();
        }

        public void Next()
        {
            if (_runner == null) return;

            // Don't use Next while there are choices
            if (_runner.GetCurrentChoices().Count > 0)
                return;

            _runner.Next();
            UpdateStateFromRunner();
        }

        public void ChooseOption(int index)
        {
            if (_runner == null) return;

            var choices = _runner.GetCurrentChoices();
            if (index < 0 || index >= choices.Count) return;

            _runner.Choose(index);
            UpdateStateFromRunner();
        }

        private void UpdateStateFromRunner()
        {
            if (_runner.IsFinished || _runner.CurrentNode == null)
            {
                _currentCharacter = null;
                _currentText = "";
                CurrentChoices.Clear();

                OnDialogueFinished?.Invoke();
                return;
            }

            var node = _runner.CurrentNode;

            _currentCharacter = FindCharacter(node.characterId);
            _currentText = node.lineText; // from DLL

            CurrentChoices.Clear();
            var choices = _runner.GetCurrentChoices();
            for (int i = 0; i < choices.Count; i++)
            {
                CurrentChoices.Add(choices[i].choiceText); // from DLL
            }

            OnLineUpdated?.Invoke();
            OnChoicesUpdated?.Invoke();
        }

        private CharacterData FindCharacter(string characterId)
        {
            if (characterDatabase == null) return null;
            for (int i = 0; i < characterDatabase.Count; i++)
            {
                if (characterDatabase[i] != null &&
                    characterDatabase[i].characterId == characterId)
                {
                    return characterDatabase[i];
                }
            }
            return null;
        }
    }
}