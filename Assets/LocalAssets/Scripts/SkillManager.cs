public enum Skill { None, Social, Physical, Knowledge }

public enum Difficulty { Easy, Normal, Hard }

public static class SkillRules
{
    // Valor fijo de cada bonificador/penalizador
    public const float ModifierAmount = 15f;

    public static float GetBaseChance(Difficulty d)
    {
        switch (d)
        {
            case Difficulty.Easy: return 75f;
            case Difficulty.Normal: return 50f;
            case Difficulty.Hard: return 25f;
            default: return 50f;
        }
    }

    public static string GetDifficultyName(Difficulty d)
    {
        switch (d)
        {
            case Difficulty.Easy: return "Fácil";
            case Difficulty.Hard: return "Difícil";
            default: return "Normal";
        }
    }
}

public static class SkillModifiers
{
    // Un modificador pendiente por cada skill (el índice 0 = None, no se usa)
    private static readonly float[] pending = new float[4];

    public static void Add(Skill skill, float amount)
    {
        if (skill == Skill.None) return;
        pending[(int)skill] += amount;
    }

    public static float Peek(Skill skill)
    {
        return skill == Skill.None ? 0f : pending[(int)skill];
    }

    // Devuelve el modificador acumulado y lo gasta
    public static float Consume(Skill skill)
    {
        if (skill == Skill.None) return 0f;
        float m = pending[(int)skill];
        pending[(int)skill] = 0f;
        return m;
    }

    public static void ResetAll()
    {
        for (int i = 0; i < pending.Length; i++) pending[i] = 0f;
    }
}
