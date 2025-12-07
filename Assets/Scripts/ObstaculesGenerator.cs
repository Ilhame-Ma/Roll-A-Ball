using System.Collections.Generic;
using UnityEngine;

public class ObstaculesGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] prefabObstaculos;
    public GameObject[] monedasPreFab;

    [Header("Referencias")]
    public Transform referenciaPelota;

    [Header("Configuración de generación")]
    public float distanciaEntreObstaculos = 15f;
    public float distanciaDeGeneracion = 200f;
    public float monedaProbabilidad = 0.3f;

    [Header("Bloques")]
    public int minObstaculosPorBloque = 1;
    public int maxObstaculosPorBloque = 3;

    private float siguienteZ = 50f;
    private List<GameObject> generados = new List<GameObject>();
    private bool generando = true;

    void Start()
    {
        if (DifficultyManager.ajustes != null)
        {
            distanciaEntreObstaculos = DifficultyManager.ajustes.distanciaEntreObstaculos;
            minObstaculosPorBloque = DifficultyManager.ajustes.minObstaculosPorBloque;
            maxObstaculosPorBloque = DifficultyManager.ajustes.maxObstaculosPorBloque;
            //monedaProbabilidad = DifficultyManager.ajustes.monedaProbabilidad;
        }

        if (referenciaPelota != null)
            siguienteZ = referenciaPelota.position.z + 50f;
    }

    void Update()
    {
        if (!generando || referenciaPelota == null) return;

        if (referenciaPelota.position.z + distanciaDeGeneracion > siguienteZ)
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
                var monedaPrefab = monedasPreFab[Random.Range(0, monedasPreFab.Length)];
                GameObject m = Instantiate(monedaPrefab, spawnPos, Quaternion.identity);
                m.tag = "Moneda";
                generados.Add(m);
            }
            else if (prefabObstaculos.Length > 0)
            {
                var obstPrefab = prefabObstaculos[Random.Range(0, prefabObstaculos.Length)];
                GameObject o = Instantiate(obstPrefab, spawnPos, Quaternion.identity);
                o.tag = "Obstaculo";
                generados.Add(o);
            }
        }

        siguienteZ += distanciaEntreObstaculos;
    }

    public void LimpiarGenerados()
    {
        for (int i = 0; i < generados.Count; i++)
            if (generados[i] != null) Destroy(generados[i]);

        generados.Clear();
    }
}

