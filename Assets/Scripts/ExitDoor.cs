using UnityEngine;
public class ExitDoor : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D c){ if(c.CompareTag("Player")) GameManager.Instance.NextLevel(); }
}
