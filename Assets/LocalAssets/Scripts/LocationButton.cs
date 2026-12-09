using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class LocationEvent
{
    [Tooltip("Solo para ti: sirve de título en la lista")]
    public string editorName;

    public DialogueData dialogue;

    [Tooltip("Todas estas banderas deben estar activas")]
    public string[] requiredFlags;

    [Tooltip("Si alguna de estas está activa, este evento no sale")]
    public string[] forbiddenFlags;

    [Tooltip("Bandera que se activa al empezar. Si la rellenas, el evento solo ocurre una vez")]
    public string completedFlag;

    public bool IsAvailable()
    {
        if (dialogue == null) return false;

        if (!string.IsNullOrEmpty(completedFlag) && GameFlags.Has(completedFlag))
            return false;

        foreach (string f in requiredFlags)
            if (!GameFlags.Has(f)) return false;

        foreach (string f in forbiddenFlags)
            if (GameFlags.Has(f)) return false;

        return true;
    }
}

[RequireComponent(typeof(Button))]
public class LocationButton : MonoBehaviour
{

    private Button button;

    [SerializeField] private DialogueManager dialogueManager;

    [Tooltip("En orden de prioridad: se lanza el PRIMERO que cumpla sus condiciones")]
    [SerializeField] private LocationEvent[] events;

    [Tooltip("Opcional: diálogo si no hay ningún evento disponible")]
    [SerializeField] private DialogueData fallbackDialogue;

    [Tooltip("Opcional: icono (por ejemplo un '!') que se ve cuando hay un evento disponible")]
    [SerializeField] private GameObject alertIcon;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    private void OnEnable()
    {
        GameFlags.OnChanged += RefreshAlert;
        DialogueManager.OnDialogueStateChanged += OnDialogueStateChanged;

        button.interactable = !dialogueManager.IsActive;
        RefreshAlert();
    }

    private void OnDisable()
    {
        GameFlags.OnChanged -= RefreshAlert;
        DialogueManager.OnDialogueStateChanged -= OnDialogueStateChanged;
    }

    private void OnDialogueStateChanged(bool active)
    {
        button.interactable = !active;
        RefreshAlert();
    }

    private void OnClick()
    {
        // No abrir otro diálogo si ya hay uno en marcha
        if (dialogueManager.IsActive) return;

        LocationEvent chosen = FindAvailableEvent();

        if (chosen != null)
        {
            GameFlags.Set(chosen.completedFlag);
            dialogueManager.StartDialogue(chosen.dialogue);
        }
        else if (fallbackDialogue != null)
        {
            dialogueManager.StartDialogue(fallbackDialogue);
        }
    }

    private LocationEvent FindAvailableEvent()
    {
        foreach (LocationEvent e in events)
            if (e.IsAvailable()) return e;

        return null;
    }

    private void RefreshAlert()
    {
        if (alertIcon != null)
            alertIcon.SetActive(!dialogueManager.IsActive && FindAvailableEvent() != null);
    }
}