using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SimpleDialogue
{
    public class DialogueUI : MonoBehaviour
    {
        [Header("References")]
        public DialogueController controller;

        public TMP_Text speakerNameText;
        public Image portraitImage;
        public TMP_Text lineText;

        [Header("Choices UI")]
        public Transform choicesContainer;   // container with VerticalLayoutGroup
        public Button choiceButtonPrefab;    // button prefab

        [Header("Visual Settings")]
        public float typeSpeed = 0.03f;
        public bool allowSkipTyping = true;
        public bool autoAdvanceIfNoChoices = true;
        public float autoAdvanceDelay = 0.4f;   // <-- MAKE SURE THIS LINE EXISTS

        [Header("Auto-Advance Settings")]
        public bool useDynamicAutoAdvance = true;
        public float autoAdvancePerCharacter = 0.03f;
        public float autoAdvanceMin = 0.3f;
        public float autoAdvanceMax = 2.5f;

        private bool isTyping = false;

        private void OnEnable()
        {
            if (controller != null)
            {
                controller.OnLineUpdated.AddListener(HandleLineUpdated);
                controller.OnChoicesUpdated.AddListener(HandleChoicesUpdated);
                controller.OnDialogueFinished.AddListener(HandleDialogueFinished);
            }

            if (speakerNameText != null) speakerNameText.gameObject.SetActive(false);
            if (portraitImage != null) portraitImage.gameObject.SetActive(false);
            if (lineText != null) lineText.gameObject.SetActive(false);
            if (choicesContainer != null) choicesContainer.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            if (controller != null)
            {
                controller.OnLineUpdated.RemoveListener(HandleLineUpdated);
                controller.OnChoicesUpdated.RemoveListener(HandleChoicesUpdated);
                controller.OnDialogueFinished.RemoveListener(HandleDialogueFinished);
            }
        }

        private void Update()
        {
            if (allowSkipTyping && isTyping && Input.GetMouseButtonDown(0))
            {
                SkipTyping();
            }
        }

        private void HandleLineUpdated()
        {
            if (speakerNameText != null) speakerNameText.gameObject.SetActive(true);
            if (portraitImage != null) portraitImage.gameObject.SetActive(true);
            if (lineText != null) lineText.gameObject.SetActive(true);

            speakerNameText.text = controller.CurrentSpeakerName;
            portraitImage.sprite = controller.CurrentPortrait;

            StopAllCoroutines();
            StartCoroutine(TypeLine(controller.CurrentText));
        }

        private IEnumerator TypeLine(string line)
        {
            isTyping = true;

            if (lineText != null)
                lineText.text = "";

            foreach (char c in line)
            {
                lineText.text += c;
                yield return new WaitForSeconds(typeSpeed);
            }

            isTyping = false;
            HandleChoicesUpdated();

            if (autoAdvanceIfNoChoices &&
                (controller.CurrentChoices == null || controller.CurrentChoices.Count == 0) &&
                controller.IsRunning)
            {
                StartCoroutine(AutoAdvanceCoroutine());
            }
        }

        private void SkipTyping()
        {
            StopAllCoroutines();

            if (lineText != null)
                lineText.text = controller.CurrentText;

            isTyping = false;
            HandleChoicesUpdated();

            if (autoAdvanceIfNoChoices &&
                (controller.CurrentChoices == null || controller.CurrentChoices.Count == 0) &&
                controller.IsRunning)
            {
                StartCoroutine(AutoAdvanceCoroutine());
            }
        }

        private IEnumerator AutoAdvanceCoroutine()
        {
            float delay = autoAdvanceDelay;

            if (useDynamicAutoAdvance)
            {
                delay = DialogueHelpers.CalculateAutoAdvanceDelay(
                    controller.CurrentText,
                    autoAdvancePerCharacter,
                    autoAdvanceMin,
                    autoAdvanceMax);
            }

            yield return new WaitForSeconds(delay);
            controller.Next();
        }

        private void HandleChoicesUpdated()
        {
            if (choicesContainer != null)
            {
                foreach (Transform child in choicesContainer)
                {
                    Destroy(child.gameObject);
                }
            }

            List<string> choices = controller.CurrentChoices;

            if (choices == null || choices.Count == 0)
            {
                if (choicesContainer != null)
                    choicesContainer.gameObject.SetActive(false);
                return;
            }

            if (isTyping)
            {
                if (choicesContainer != null)
                    choicesContainer.gameObject.SetActive(false);
                return;
            }

            if (choicesContainer != null)
                choicesContainer.gameObject.SetActive(true);

            for (int i = 0; i < choices.Count; i++)
            {
                int choiceIndex = i;

                Button btn = Instantiate(choiceButtonPrefab, choicesContainer);
                TMP_Text btnText = btn.GetComponentInChildren<TMP_Text>();
                if (btnText != null)
                    btnText.text = choices[choiceIndex];

                btn.onClick.AddListener(() => controller.ChooseOption(choiceIndex));
            }
        }

        private void HandleDialogueFinished()
        {
            // Hide choices
            if (choicesContainer != null)
                choicesContainer.gameObject.SetActive(false);

            // Hide speaker name, portrait and line text
            if (speakerNameText != null)
                speakerNameText.gameObject.SetActive(false);

            if (portraitImage != null)
                portraitImage.gameObject.SetActive(false);

            if (lineText != null)
                lineText.gameObject.SetActive(false);

            // Optional: if this script is on the whole dialogue panel,
            // you can also hide the entire UI by uncommenting this:
            // gameObject.SetActive(false);
        }
    }
}