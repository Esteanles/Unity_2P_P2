using UnityEngine;

public class CamaraSeguimiento : MonoBehaviour
{
    public Transform objetivo; 
    public Vector3 offset = new Vector3(0, 5, -10);

    void LateUpdate()
    {
        if (objetivo != null)
        {
            transform.position = objetivo.position + offset;
            transform.LookAt(objetivo);
        }
    }
}