using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class WaterFlow : MonoBehaviour
{
    [SerializeField] private Vector2 speed = new Vector2(0.01f, 0.005f);

    private Material material;

    void Awake()
    {
        material = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        material.mainTextureOffset += speed * Time.deltaTime;
    }
}
