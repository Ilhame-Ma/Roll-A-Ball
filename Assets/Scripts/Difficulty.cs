using UnityEngine;

public enum Difficulty
{
    Facil,
    Normal,
    Dificil
}

public static class DifficultyManager
{
    public static Difficulty dificultadActual = Difficulty.Facil;

    public static DifficultySettings ajustes;

    public static int GetNivel(Difficulty dif)
    {
        return PlayerPrefs.GetInt("Nivel_" + dif.ToString(), 1);
    }

    public static void SetNivel(Difficulty dif, int nivel)
    {
        PlayerPrefs.SetInt("Nivel_" + dif.ToString(), nivel);
        PlayerPrefs.Save();
    }

    public static int NivelActual => GetNivel(dificultadActual);
}