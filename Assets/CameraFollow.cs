using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0.6f, 1.55f, 0.6f);
    public Vector3 lookOffset = new Vector3(0, 0.35f, 0);
    public float smoothSpeed = 15f;

    private Transform opponent;
    private Vector3 shakeOffset = Vector3.zero;
    private float shakeTime = 0f;
    private float shakeIntensity = 0f;

    public static CameraFollow Instance;

    void Awake()
    {
        Instance = this;
    }

    void LateUpdate()
    {
        if (target == null) return;

        UpdateShake();
        UpdateCameraPosition();
        LookAtOpponent();
    }

    public void Shake(float intensity, float duration)
    {
        shakeIntensity = intensity;
        shakeTime = duration;
    }

    private void UpdateShake()
    {
        if (shakeTime > 0)
        {
            shakeOffset = Random.insideUnitSphere * shakeIntensity;
            shakeTime -= Time.deltaTime;
        }
        else
        {
            shakeOffset = Vector3.zero;
        }
    }

    void UpdateCameraPosition()
    {
        Vector3 desiredPosition = target.position + offset + shakeOffset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }

    void LookAtOpponent()
    {
        if (opponent == null)
        {
            string opponentName = target.name == "Fighter1_Manual" ? "Fighter2_Manual" : "Fighter1_Manual";
            GameObject opponentObj = GameObject.Find(opponentName);
            if (opponentObj != null) opponent = opponentObj.transform;
        }

        if (opponent != null)
        {
            Vector3 lookTarget = opponent.position + lookOffset;
            Vector3 direction = lookTarget - transform.position;
            
            if (direction.magnitude > 0.01f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, smoothSpeed * Time.deltaTime);
            }
        }
    }
}
