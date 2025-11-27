using UnityEngine;

public class CubeBehaviour : MonoBehaviour
{
    public float rotationSpeed = 50f;
    private Renderer rend;
    private float colorTimer = 0f;

    void Start()
    {
        rend = GetComponent<Renderer>();
        ChangeColor();
    }

    void Update()
    {
        // ROTAR
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // CAMBIAR COLOR CADA 2 SEGUNDOS
        colorTimer += Time.deltaTime;
        if (colorTimer >= 2f)
        {
            ChangeColor();
            colorTimer = 0f;
        }
    }

    void ChangeColor()
    {
        rend.material.color = new Color(
            Random.value,
            Random.value,
            Random.value
        );
    }
}
