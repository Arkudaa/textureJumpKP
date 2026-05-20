using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class watermelon : MonoBehaviour
{
    public float gravityScale;
    public float effectDuration;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("pineapple");
        playermovement player = other.GetComponent<playermovement>();
        if (player == null ) return;
        player.GravityPower(gravityScale, effectDuration);
    }


}
