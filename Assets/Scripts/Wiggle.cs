using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class Wiggle : MonoBehaviour
{
    private SpriteRenderer spriterenderer;
    public float firstValue;
    public float secondValue;
    void Start()
    {
        spriterenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        spriterenderer.color = new Color(1,1,1, (Random.Range(firstValue, secondValue)));
    }
}
