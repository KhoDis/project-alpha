using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CubicGrabbable : MonoBehaviour, IGrabbable
{
    public float Weight = 1;
    private CoreGrabbable _parent;

    public Rigidbody GetRigidbody()
    {
        return GetComponent<Rigidbody>();
    }

    public float GetWeight()
    {
        return Weight;
    }

    private void Awake()
    {
        GetRigidbody().mass = Weight;
    }

    public void SetParent(CoreGrabbable parent)
    { this._parent = parent; }  

    public CoreGrabbable GetParent()
        { return _parent; }
}
