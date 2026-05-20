using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kfc : MonoBehaviour
{

    public float boostSpeed;
    public float duration;


    private void OnTriggerEnter2D(Collider2D other)
    {
        playermovement player = other.GetComponent<playermovement>();
        if (player == null) return;
        player.BoostSpeed(boostSpeed, duration);
    }
}
