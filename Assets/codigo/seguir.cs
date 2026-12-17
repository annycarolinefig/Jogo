using UnityEngine;

public class seguir : MonoBehaviour
{
    public Transform jog;
    public Vector3 distancia;
    void Update()
    {
        transform.position=jog.position+distancia;
    }
}
