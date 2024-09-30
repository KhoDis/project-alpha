using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGrabbable
{
    public Rigidbody GetRigidbody();
    public float GetWeight();
}
