using UnityEngine;
using UnityEngine.Events;
using System;

public class BreakableBlock : MonoBehaviour
{
    [SerializeField]
    private UnityEvent hit;

    private void OnCollisionEnter2D(Collision2D other)
    {
        hit?.Invoke();
    }

}
