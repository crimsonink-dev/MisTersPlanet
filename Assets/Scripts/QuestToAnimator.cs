using UnityEngine;

public class QuestToAnimator : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("The exact Quest ID in the StoryManager to track.")]
    public string questID;

    [Tooltip("The name of the Integer parameter in the Animator.")]
    public string animatorParameter = "QuestValue";

    private Animator _animator;
    private int _lastValue = -1999;

    void Start()
    {
        _animator = GetComponent<Animator>();
        if (_animator == null)
        {
            Debug.LogError($"QuestToAnimator: No Animator found on object {gameObject.name}");
            this.enabled = false;
        }
    }

    void Update()
    {
        if (StoryManager.Instance == null) return;

        int currentValue = StoryManager.Instance.GetQuestStatus(questID);

        if (currentValue != _lastValue)
        {
            _animator.SetInteger(animatorParameter, currentValue);
            _lastValue = currentValue;
        }
    }
}