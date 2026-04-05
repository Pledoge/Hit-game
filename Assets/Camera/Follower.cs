using UnityEngine;

public class Follower : MonoBehaviour
{
    private PunchingController punching;

    void Start()
    {
        punching = FindObjectOfType<PunchingController>();
    }

    void Update()
    {
        if (punching != null)
        {
            transform.LookAt(punching.transform);
        }
    }
}
