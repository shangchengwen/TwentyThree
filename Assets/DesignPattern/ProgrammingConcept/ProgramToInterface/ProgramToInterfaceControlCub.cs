using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgramToInterfaceControlCub : MonoBehaviour
{
    public void Move(int distance)
    {
        this.transform.position += Vector3.forward * distance;
    }
}
