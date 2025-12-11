using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class PhysicsManager : MonoBehaviour
{
    public static PhysicsManager Instance { get; private set; }
    List<IPhysical> allObjects = new List<IPhysical>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    var behaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
    //    allObjects = behaviours.OfType<IPhysical>().ToList();
    //}

    public void Register(IPhysical obj)
    {
        allObjects.Add(obj);
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < allObjects.Count - 1; i++)
        {
            for (int j = i + 1; j < allObjects.Count; j++)
            {
                Vector3 vel = Vector3.zero, pos = Vector3.zero;
                IPhysical a = allObjects[i];
                IPhysical b = allObjects[j];
                if (a.Rank >= b.Rank)
                {
                    if (a.isColliding(b))
                    {
                        a.resolveCollision(b, ref vel, ref pos);
                        b.afterCollision(vel, pos);
                    }
                }
                else
                {
                    if (b.isColliding(a))
                    {
                        b.resolveCollision(a, ref vel, ref pos);
                        a.afterCollision(vel, pos);
                    }
                }
            }
        }
    }
}
