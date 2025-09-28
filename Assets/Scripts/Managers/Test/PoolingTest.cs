using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolingTest : MonoBehaviour
{
    public GameObject go;
    private List<GameObject> lst = new List<GameObject>();
    public void create()
    {
        if (go != null) lst.Add(Manager.Pool.Spawn(go, new Vector3(0, 0 ,0), Quaternion.Euler(0, 0, 0)));
    }
    public void kill()
    {
        if (lst.Count > 0)
        {
            Manager.Pool.Despawn(lst[lst.Count - 1]);
            lst.RemoveAt(lst.Count - 1);
        }
    }
}
