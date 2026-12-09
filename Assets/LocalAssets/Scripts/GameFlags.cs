using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameFlags
{
    private static readonly HashSet<string> flags = new HashSet<string>();

    // Los botones de evento se suscriben a esto para refrescarse
    public static event Action OnChanged;

    // Vacía las banderas al darle a Play (evita arrastrar datos entre pruebas en el editor)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        flags.Clear();
        OnChanged = null;
    }

    public static bool Has(string flag) => !string.IsNullOrEmpty(flag) && flags.Contains(flag);

    public static void Set(string flag)
    {
        if (string.IsNullOrWhiteSpace(flag)) return;
        if (flags.Add(flag.Trim())) OnChanged?.Invoke();
    }

    public static void Clear(string flag)
    {
        if (string.IsNullOrWhiteSpace(flag)) return;
        if (flags.Remove(flag.Trim())) OnChanged?.Invoke();
    }

    public static void ResetAll()
    {
        flags.Clear();
        OnChanged?.Invoke();
    }
}