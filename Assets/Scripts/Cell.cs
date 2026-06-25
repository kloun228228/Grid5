using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    
    public int x;
    public int z;
    private Renderer cellRenderer;
    private Material originalMaterial;
    public Material highlightMaterial;
   
    public void Start()
    {
        cellRenderer = GetComponent<Renderer>();
        originalMaterial = cellRenderer.material;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        int distX = Mathf.Abs(x - GameManager.playerX);
        int distZ = Mathf.Abs(z - GameManager.playerZ);
        if (distX + distZ == 1 && GameManager.points >0 && GameManager.instance.obstacleGrid[x, z] == false)
        {
            GameManager.SpendActionPoints(1);
            
            GameManager.playerObject.transform.position = transform.position + Vector3.up * 0.5f;
            GameManager.playerX = x;
            GameManager.playerZ = z;
            cellRenderer.material = originalMaterial;
        }

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        int distX = Mathf.Abs(x - GameManager.playerX);
        int distZ = Mathf.Abs(z - GameManager.playerZ);
        if (distX + distZ == 1 && GameManager.points > 0)
        {
            cellRenderer.material = highlightMaterial; 
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cellRenderer.material = originalMaterial;
    }
}
