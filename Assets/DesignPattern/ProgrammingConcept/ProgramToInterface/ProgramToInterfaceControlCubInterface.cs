using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgramToInterfaceControlCubInterface : MonoBehaviour, IProgramToInterfaceMove
{
    public void Move(int distance)
    {
        this.transform.position += Vector3.forward * distance;
    }

}
