using UnityEngine;

public class Rat : EnemyBase
{
    protected override void Start()
    {
        // Set stats BEFORE calling the base setup
        health = 1;
        baseSpeed = 4f; // Rats should be fast!
        
        base.Start(); 
    }
}