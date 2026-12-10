using UnityEngine;
public class KillZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other) {
        if(other.CompareTag("Player")) { var player=other.GetComponent<PlayerController2D>(); if(player) player.TakeDamage(); }
    }
}
