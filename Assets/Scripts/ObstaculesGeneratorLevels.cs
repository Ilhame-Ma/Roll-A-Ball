using System.Collections.Generic;
using UnityEngine;

public class ObstaculesGeneratorLevels : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] prefabObstaculos;
    public GameObject[] monedasPreFab;

    [Header("Referencias")]
    public Transform referenciaPelota;
    public Transform meta;

    [Header("Configuración de generación")]
    public float distanciaEntreObstaculos = 15f;
    public float distanciaDeGeneracion = 50f; 
    public float monedaProbabilidad = 0.25f;
    public float distanciaMetaExtraPorNivel = 100f;

    [Header("Cantidad de obstáculos por bloque")]
    public int minObstaculosPorBloque = 1;
    public int maxObstaculosPorBloque = 3;

    private float siguienteZ;
    private List<GameObject> generados = new List<GameObject>();
    private bool generando = false;

    private float zFinal => meta != null ? meta.position.z : 800f;

    void Start()
    {
        Debug.Log("[DBG] GeneradorDeObstaculosPorNivel Start() en objeto: " + gameObject.name);
    }

    public void GenerarNuevoNivel()
    {
        LimpiarNivelAnterior();

        if (DifficultyManager.ajustes != null)
        {
            distanciaEntreObstaculos = DifficultyManager.ajustes.distanciaEntreObstaculos;
            minObstaculosPorBloque = DifficultyManager.ajustes.minObstaculosPorBloque;
            maxObstaculosPorBloque = DifficultyManager.ajustes.maxObstaculosPorBloque;
            distanciaMetaExtraPorNivel = DifficultyManager.ajustes.distanciaMetaExtraPorNivel;
        }

        int seed = CurrentLevel.nivel * 928371;
        Random.InitState(seed);

        siguienteZ = referenciaPelota.position.z + 10f;
        generando = true;

        for (int i = 0; i < 12; i++)
            GenerarElemento();

        if (meta != null)
        {
            float nuevaZ = zFinal + CurrentLevel.nivel * distanciaMetaExtraPorNivel;
            meta.position = new Vector3(meta.position.x, meta.position.y, nuevaZ);
        }
    }
    void Update()
    {
        if (!generando || referenciaPelota == null) return;

        if (siguienteZ <= zFinal - 10f &&
            referenciaPelota.position.z + distanciaDeGeneracion > siguienteZ)
        {
            GenerarElemento();
        }
    }

    void GenerarElemento()
    {
        int numObstaculos = Random.Range(minObstaculosPorBloque, maxObstaculosPorBloque + 1);

        for (int i = 0; i < numObstaculos; i++)
        {
            int posicionX = Random.Range(-3, 4);
            Vector3 spawnPos = new Vector3(posicionX, 1f, siguienteZ);

            if (Random.value < monedaProbabilidad && monedasPreFab.Length > 0)
            {
                spawnPos.y = 0.6f;
                var moneda = monedasPreFab[Random.Range(0, monedasPreFab.Length)];
                generados.Add(Instantiate(moneda, spawnPos, Quaternion.identity));
            }
            else if (prefabObstaculos.Length > 0)
            {
                var obst = prefabObstaculos[Random.Range(0, prefabObstaculos.Length)];
                generados.Add(Instantiate(obst, spawnPos, Quaternion.identity));
            }
        }

        siguienteZ += distanciaEntreObstaculos;
    }

    public void LimpiarNivelAnterior()
    {
        foreach (var g in generados)
            if (g != null) Destroy(g);

        generados.Clear();
    }
}

