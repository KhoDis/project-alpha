using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CoreGrabbable : MonoBehaviour, IGrabbable
{
    public float OwnWeight = 1;

    public Rigidbody GetRigidbody()
    {
        return GetComponent<Rigidbody>();
    }

    public float GetWeight()
    {
        return OwnWeight;
    }

    private void Awake()
    {
        GetRigidbody().mass = OwnWeight;
    }
}
