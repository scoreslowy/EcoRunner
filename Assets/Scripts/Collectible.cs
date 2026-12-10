using UnityEngine;
public class Collectible : MonoBehaviour
{
    public int points=10; public AudioClip collectClip;
    Vector3 start; void Start(){start=transform.position;}
    void Update() { transform.Rotate(0,0,150*Time.deltaTime); transform.position=start+Vector3.up*(Mathf.Sin(Time.time*3f)*.12f); }
    void OnTriggerEnter2D(Collider2D other) {
        if(other.CompareTag("Player")) {
            if(collectClip) AudioSource.PlayClipAtPoint(collectClip, transform.position);
            GameManager.Instance.AddScore(points); Destroy(gameObject);
        }
    }
}
