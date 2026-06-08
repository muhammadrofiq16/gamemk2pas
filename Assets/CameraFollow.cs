using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Posisi Kamera")]
    public float offsetX = 0f;
    public float offsetY = 1f;
    public float cameraZ = -10f;

    [Header("Kehalusan Kamera")]
    public float smoothSpeed = 10f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = new Vector3(
            target.position.x + offsetX,
            target.position.y + offsetY,
            cameraZ
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}