using UnityEngine;

public class FollowPlayerMenu : MonoBehaviour
{
    public Transform xrCamera;
    public float distance = 1f;

    void Update()
    {
        Vector3 forward = xrCamera.forward;
        forward.y = 0;

        transform.position = xrCamera.position + forward.normalized * distance;

        transform.LookAt(xrCamera);
        transform.Rotate(0,180,0);
    }
}
