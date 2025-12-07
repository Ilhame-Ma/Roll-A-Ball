using UnityEngine;

[System.Serializable]
public class DifficultySettings
{
    [Header("Pelota")]
    public float targetSpeed = 100f;

    [Header("Obstaculo")]
    public int minObstaculosPorBloque = 1;
    public int maxObstaculosPorBloque = 3;
    public float distanciaEntreObstaculos = 15f;

    [Header("Meta")]
    public float distanciaMetaExtraPorNivel = 100f;
}
