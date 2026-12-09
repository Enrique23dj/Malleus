using UnityEngine;

[System.Serializable]
public class DialogueChoice
{
    public string text;

    [Tooltip("Línea (Element) a la que salta. -1 = la siguiente. Se ignora si es una tirada.")]
    public int nextLineIndex = -1;

    [Header("Tirada de habilidad (opcional)")]
    public bool isSkillCheck;

    [Tooltip("Qué aptitud modifica esta tirada")]
    public Skill skill = Skill.None;

    [Tooltip("Fácil = 75%, Normal = 50%, Difícil = 25%")]
    public Difficulty difficulty = Difficulty.Normal;

    [Tooltip("Línea (Element) si aciertas")]
    public int successLineIndex = -1;

    [Tooltip("Línea (Element) si fallas")]
    public int failLineIndex = -1;

    [Header("Bonificador (+15%) en la siguiente tirada de...")]
    public bool socialBonus;
    public bool physicalBonus;
    public bool knowledgeBonus;

    [Header("Penalizador (-15%) en la siguiente tirada de...")]
    public bool socialPenalty;
    public bool physicalPenalty;
    public bool knowledgePenalty;

    [Header("Banderas al elegir esta opción")]
    public string[] flagsToSet;
    public string[] flagsToClear;

    [Header("Banderas solo si aciertas (tiradas)")]
    public string[] flagsOnSuccess;

    [Header("Banderas solo si fallas (tiradas)")]
    public string[] flagsOnFail;
}

[System.Serializable]
public class DialogueLine
{
    [HideInInspector] public string name; // título del elemento (automático), debe ir PRIMERO

    [Tooltip("Solo para ti: aparece en el título del elemento en el editor. No se muestra en el juego.")]
    public string editorNote;

    public string speakerName;
    public Sprite portrait;
    [TextArea(2, 5)] public string text;

    [Header("Opciones (opcional)")]
    public bool hasChoices;
    public DialogueChoice[] choices;

    [Header("Final de rama (opcional)")]
    [Tooltip("Si está marcada, el diálogo termina tras esta línea.")]
    public bool endsDialogue;

    [Header("Banderas al mostrar esta línea (opcional)")]
    public string[] flagsToSet;
    public string[] flagsToClear;
}

[CreateAssetMenu(fileName = "NuevoDialogo", menuName = "Dialogo/Conversacion")]
public class DialogueData : ScriptableObject
{
    public DialogueLine[] lines;

    private void OnValidate()
    {
        if (lines == null) return;

        for (int i = 0; i < lines.Length; i++)
        {
            string who = string.IsNullOrEmpty(lines[i].speakerName) ? "Sin nombre" : lines[i].speakerName;
            string title = $"{who} ({i})";

            if (!string.IsNullOrWhiteSpace(lines[i].editorNote))
                title += $" ({lines[i].editorNote})";

            lines[i].name = title;
        }
    }
}