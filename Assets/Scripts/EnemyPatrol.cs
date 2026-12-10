using UnityEngine;
public class EnemyPatrol : MonoBehaviour
{
    public float speed=1.7f, distance=2.4f;
    Vector3 start; int direction=1;
    void Start(){start=transform.position;}
    void Update(){
        transform.position += Vector3.right*direction*speed*Time.deltaTime;
        if(Mathf.Abs(transform.position.x-start.x)>distance){direction*=-1; transform.localScale=new Vector3(Mathf.Abs(transform.localScale.x)*direction,transform.localScale.y,1);}
    }
    void OnCollisionEnter2D(Collision2D c){ if(c.collider.CompareTag("Player")) { var p=c.collider.GetComponent<PlayerController2D>(); if(p) p.TakeDamage(); } }
}
