using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class SkillIconSet
{
    [Tooltip("Orden: Social, Physical, Knowledge")]
    public Sprite[] normal = new Sprite[3];
    public Sprite[] bonus = new Sprite[3];
    public Sprite[] penalty = new Sprite[3];
}

public class DialogueManager : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button[] choiceButtons;

    [Header("Iconos de aptitud")]
    [Tooltip("Un Image por cada botón de opción, en el mismo orden que Choice Buttons")]
    [SerializeField] private Image[] choiceIcons;
    [SerializeField] private SkillIconSet skillIcons;

    [Header("Pruebas")]
    [SerializeField] private DialogueData testDialogue;

    private DialogueData current;
    private int index;
    public bool IsActive => current != null;

    public static event System.Action<bool> OnDialogueStateChanged;

    private void Awake()
    {
        SkillModifiers.ResetAll();
    }

    public void StartTestDialogue()
    {
        StartDialogue(testDialogue);

    }

    public void StartDialogue(DialogueData data)
    {
        if (data == null || data.lines.Length == 0) return;

        current = data;
        index = 0;
        panel.SetActive(true);
        OnDialogueStateChanged?.Invoke(true);
        ShowLine();
    }

    // Botón Continuar
    public void Next()
    {
        if (current.lines[index].endsDialogue)
        {
            EndDialogue();
            return;
        }

        GoToLine(index + 1);
    }

    private void Choose(DialogueChoice choice)
    {
        int target;

        if (choice.isSkillCheck)
        {
            float baseChance = SkillRules.GetBaseChance(choice.difficulty);
            float pending = SkillModifiers.Consume(choice.skill);
            float chance = Mathf.Clamp(baseChance + pending, 0f, 100f);

            float roll = Random.Range(0f, 100f);
            bool success = roll < chance;
            target = success ? choice.successLineIndex : choice.failLineIndex;

            ApplyFlags(success ? choice.flagsOnSuccess : choice.flagsOnFail, null);

            Debug.Log($"Tirada ({choice.skill}, {choice.difficulty}): base {baseChance} + modificador {pending} = {chance}%. Sale {roll:F1} → {(success ? "ACIERTO" : "FALLO")}");
        }
        else
        {
            target = choice.nextLineIndex;
        }

        // Banderas de la opción (valen para opciones normales y tiradas)
        ApplyFlags(choice.flagsToSet, choice.flagsToClear);

        ApplyModifier(Skill.Social, choice.socialBonus, choice.socialPenalty);
        ApplyModifier(Skill.Physical, choice.physicalBonus, choice.physicalPenalty);
        ApplyModifier(Skill.Knowledge, choice.knowledgeBonus, choice.knowledgePenalty);

        GoToLine(target < 0 ? index + 1 : target);
    }

    private void ApplyModifier(Skill skill, bool bonus, bool penalty)
    {
        if (bonus) SkillModifiers.Add(skill, SkillRules.ModifierAmount);
        if (penalty) SkillModifiers.Add(skill, -SkillRules.ModifierAmount);
    }

    private void ApplyFlags(string[] toSet, string[] toClear)
    {
        if (toSet != null)
            foreach (string f in toSet) GameFlags.Set(f);

        if (toClear != null)
            foreach (string f in toClear) GameFlags.Clear(f);
    }

    private void GoToLine(int newIndex)
    {
        if (newIndex < 0 || newIndex >= current.lines.Length)
        {
            EndDialogue();
            return;
        }

        index = newIndex;
        ShowLine();
    }

    private void ShowLine()
    {
        DialogueLine line = current.lines[index];

        ApplyFlags(line.flagsToSet, line.flagsToClear);

        nameText.text = line.speakerName;
        bodyText.text = line.text;

        portraitImage.sprite = line.portrait;
        portraitImage.enabled = line.portrait != null;

        bool showChoices = line.hasChoices && line.choices != null && line.choices.Length > 0;

        continueButton.gameObject.SetActive(!showChoices);

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool active = showChoices && i < line.choices.Length;
            choiceButtons[i].gameObject.SetActive(active);

            if (!active) continue;

            DialogueChoice choice = line.choices[i];

            string label = choice.text;
            if (choice.isSkillCheck)
                label += $" ({SkillRules.GetDifficultyName(choice.difficulty)})";

            choiceButtons[i].GetComponentInChildren<TMP_Text>().text = label;

            SetIcon(i, choice);

            choiceButtons[i].onClick.RemoveAllListeners();
            choiceButtons[i].onClick.AddListener(() => Choose(choice));
        }
    }

    private void SetIcon(int i, DialogueChoice choice)
    {
        if (choiceIcons == null || i >= choiceIcons.Length || choiceIcons[i] == null) return;

        if (!choice.isSkillCheck || choice.skill == Skill.None)
        {
            choiceIcons[i].gameObject.SetActive(false);
            return;
        }

        int s = (int)choice.skill - 1; // Social = 0, Physical = 1, Knowledge = 2
        float pending = SkillModifiers.Peek(choice.skill);

        Sprite[] set = pending > 0f ? skillIcons.bonus
                     : pending < 0f ? skillIcons.penalty
                     : skillIcons.normal;

        choiceIcons[i].sprite = (set != null && s < set.Length) ? set[s] : null;
        choiceIcons[i].gameObject.SetActive(choiceIcons[i].sprite != null);
    }

    private void EndDialogue()
    {
        panel.SetActive(false);
        current = null;
        OnDialogueStateChanged?.Invoke(false);
    }
}