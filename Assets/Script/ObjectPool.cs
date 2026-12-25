using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool instance;
    public GameObject prefab;

    public GameObject FullScreenPrefab;

    public GameObject Parent;
    public GameObject FullScreenParent;


    private void Awake()
    {
        instance= this;
        Instantiatefunc();
    }
    public void Instantiatefunc()
    {
        for (int i = 0; i < 50; i++)
        {
            GameObject newObject = Instantiate(prefab, Parent.transform);
            newObject.SetActive(false);

            GameObject newObjectFullScreen =  Instantiate(FullScreenPrefab,FullScreenParent.transform);
            newObjectFullScreen.SetActive(false);

        }
    }

    public GameObject FullScreenGetPooledObjects()
    {
        GameObject newObjectFullScreen = FullScreenParent.transform.GetChild(0).gameObject;
        return newObjectFullScreen;
    }

    public GameObject GetPooledObjects()
    {
        GameObject newObject = Parent.transform.GetChild(0).gameObject;
        return newObject;
    }
}
