using UnityEngine;

public class Billboard : MonoBehaviour
{
    // Coché : l'objet reste debout et tourne seulement sur l'axe Y
    public bool resterDebout = true;

    void LateUpdate()
    {
        Vector3 direction = Camera.main.transform.forward;
        if (resterDebout) direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);
    }
}
