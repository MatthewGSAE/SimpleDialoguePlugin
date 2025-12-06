using UnityEngine;

namespace SimpleDialogue
{
    [CreateAssetMenu(fileName = "New Character", menuName = "SimpleDialogue/Character")]
    public class CharacterData : ScriptableObject
    {
        public string characterId;    // must match DialogueNodeData.characterId
        public string displayName;
        public Sprite portrait;
    }
}