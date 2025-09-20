using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Resources;

public class Manager : MonoBehaviour
{
    static Manager s_instance;

    PoolManager _pool = new PoolManager();
    public static Manager Instance { get { init(); return s_instance; } }

    public static PoolManager Pool { get { return Instance._pool; } }

    void Start()
    {
        init();
    }

    void Update()
    {
    }

    static void init()
    {
        if (s_instance == null)
        {
            GameObject go = GameObject.Find("@Manager");
            if (go == null)
            {
                go = new GameObject { name = "@Manager" };
                go.AddComponent<Manager>();
            }
            DontDestroyOnLoad(go);
            s_instance = go.GetComponent<Manager>();
        }
    }
}
