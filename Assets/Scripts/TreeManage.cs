using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TreeManage : MonoBehaviour,IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public int x;
    public int z;
    private Renderer treeRenderer;
    private Material originalMaterial;
    public Material highlightMaterial;
    
    
    public void OnPointerClick(PointerEventData eventData)
    {
        int distX = Mathf.Abs(x - GameManager.playerX);
        int distZ = Mathf.Abs(z - GameManager.playerZ);
        if (distX + distZ == 1 && GameManager.points > 0)
        {
           
            GameManager.AddActionPoints(2);
            GameManager.AddTreePoint();
            GameManager.SpendActionPoints(1);
            GameManager.instance.obstacleGrid[this.x, this.z] = false;
            Destroy(gameObject);
            GameManager.CheckWin();
            
            
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        int distX = Mathf.Abs(x - GameManager.playerX);
        int distZ = Mathf.Abs(z - GameManager.playerZ);
        if (distX + distZ == 1 && GameManager.points > 0)
        {
            treeRenderer.material = highlightMaterial;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        treeRenderer.material = originalMaterial;
    }

    
    void Start()
    {
        treeRenderer = GetComponentInChildren<Renderer>();
        originalMaterial = treeRenderer.material;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
