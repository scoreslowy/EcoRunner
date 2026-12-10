using UnityEngine;
public class CameraFollow : MonoBehaviour
{
    public Transform target; public float smooth=5f;
    void LateUpdate(){ if(!target)return; Vector3 p=target.position; p.z=-10; transform.position=Vector3.Lerp(transform.position,p,smooth*Time.deltaTime); }
}
