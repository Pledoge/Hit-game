using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public void CreateHitEffect(Vector3 position, Color color)
    {
        // Simple procedural spark without particle system to keep overhead low
        for (int i = 0; i < 5; i++)
        {
            GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spark.transform.position = position;
            spark.transform.localScale = Vector3.one * 0.1f;
            
            var rb = spark.AddComponent<Rigidbody>();
            rb.velocity = Random.onUnitSphere * 5f;
            
            var renderer = spark.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.material.color = color;
            
            Destroy(spark, 0.5f);
        }
    }
}
