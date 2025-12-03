using System;
using UnityEngine;

public class LayerManager : MonoBehaviour
{
    public int currentLayer { get; set; } = 0;
    public GameObject[] layers;
    public GameObject[] changeLayerTrigger;

    public void Start()
    {
        ShowOnlyCurrentLayer();
    }

    public void ChangeCurrentLayer(int layer)
    {
        currentLayer = layer;

        ShowOnlyCurrentLayer();
    }

    private void ShowOnlyCurrentLayer()
    {
        for(int i=0 ; i < layers.Length ; i++)
        {
            if(i == currentLayer)
            {
                layers[i].SetActive(true);
                changeLayerTrigger[i].SetActive(true);
            }
            else
            {
                layers[i].SetActive(false);
                changeLayerTrigger[i].SetActive(false);
            }
        }
    }
}