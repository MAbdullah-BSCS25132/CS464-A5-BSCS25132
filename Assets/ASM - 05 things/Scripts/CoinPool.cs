using System.Collections.Generic;
using UnityEngine;

public class CoinPool : MonoBehaviour
{
    public static CoinPool Instance;
    public GameObject coinPrefab;
    public int prewarm = 12;

    readonly Stack<GameObject> free = new Stack<GameObject>();

    void Awake()
    {
        Instance = this;
        for (int i = 0; i < prewarm; i++) free.Push(Make());
    }

    GameObject Make()
    {
        GameObject c = Instantiate(coinPrefab, transform);
        c.SetActive(false);
        return c;
    }

    public GameObject Rent(Vector3 pos, Quaternion rot)
    {
        GameObject c = free.Count > 0 ? free.Pop() : Make();
        c.transform.SetPositionAndRotation(pos, rot);
        c.SetActive(true);
        return c;
    }

    public void Return(GameObject c)
    {
        c.SetActive(false);
        free.Push(c);
    }
}