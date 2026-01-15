using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class DialogueAudioWatcher : MonoBehaviour
{
    [Header("nPC or tareget.")]
    public AutoDialogueSequence dialogueScript;

    [Header("Audio Settings")]
    public AudioClip voiceSound;
    [Range(0f, 1f)] public float volume = 1f;

    [Header("Pitch Variation")]
    public bool randomizePitch = true;
    [Range(0.5f, 1.5f)] public float minPitch = 0.9f;
    [Range(0.5f, 1.5f)] public float maxPitch = 1.1f;

    private AudioSource _audioSource;
    private List<GameObject> _watchedObjects = new List<GameObject>();
    private List<bool> _previousStates = new List<bool>();

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();

        if (dialogueScript == null)
            dialogueScript = GetComponent<AutoDialogueSequence>();

        if (dialogueScript == null)
        {
            enabled = false;
            return;
        }

        if (dialogueScript.refusalText != null)
            AddObjectToWatch(dialogueScript.refusalText);

        if (dialogueScript.dialoguePhases != null)
        {
            foreach (var phase in dialogueScript.dialoguePhases)
            {
                if (phase.lines != null)
                {
                    foreach (var lineObj in phase.lines)
                    {
                        if (lineObj != null) AddObjectToWatch(lineObj);
                    }
                }
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < _watchedObjects.Count; i++)
        {
            GameObject obj = _watchedObjects[i];
            if (obj == null) continue;

            bool isActiveNow = obj.activeSelf;
            bool wasActiveLastFrame = _previousStates[i];

            if (isActiveNow && !wasActiveLastFrame)
            {
                PlaySound();
            }
            else if (!isActiveNow && wasActiveLastFrame)
            {
                _audioSource.Stop();
            }

            _previousStates[i] = isActiveNow;
        }
    }

    void AddObjectToWatch(GameObject obj)
    {
        _watchedObjects.Add(obj);
        _previousStates.Add(obj.activeSelf);
    }

    void PlaySound()
    {
        if (voiceSound == null) return;

        _audioSource.volume = volume;

        if (randomizePitch)
            _audioSource.pitch = Random.Range(minPitch, maxPitch);
        else
            _audioSource.pitch = 1f;

        _audioSource.clip = voiceSound;
        _audioSource.Play();
    }
}