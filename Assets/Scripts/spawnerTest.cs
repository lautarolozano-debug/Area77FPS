//using UnityEngine;

//public class spawnerTest : MonoBehaviour
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }
//}
using UnityEngine;

public class spawnerTest : MonoBehaviour
{
    [Header("Configuración de Spawn")]
    public GameObject objectToSpawn; // Assign the prefab in the Inspector
    public bool usarPosicionPersonalizada = false; // Marca esta casilla si quieres usar 'spawnposition'
    public Vector3 spawnposition; // Position where the object will be spawned

    [Header("Cooldown de Aparición")]
    public float spawnCooldown = 3f; // Tiempo en segundos entre cada aparición
    public bool spawnAlIniciar = true; // Si aparece uno apenas empieza el juego

    private float nextSpawnTime = 0f;

    void Start()
    {
        if (spawnAlIniciar)
        {
            SpawnObject();
            nextSpawnTime = Time.time + spawnCooldown;
        }
        else
        {
            nextSpawnTime = Time.time + spawnCooldown;
        }
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            nextSpawnTime = Time.time + spawnCooldown;
            SpawnObject();
        }
    }

    void SpawnObject()
    {
        if (objectToSpawn == null) return;

        Vector3 posicionFinal = usarPosicionPersonalizada ? spawnposition : transform.position;
        Instantiate(objectToSpawn, posicionFinal, transform.rotation);

    }
}