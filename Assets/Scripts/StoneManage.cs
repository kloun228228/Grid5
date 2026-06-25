using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class StoneManage : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public int x;
    public int z;
    private Material originalMaterial;
    private Renderer stoneRenderer;
    public Material highlightMaterial;
    private int hp = 2;
    public void OnPointerClick(PointerEventData eventData)
    {
        int distX = Mathf.Abs(x - GameManager.playerX);
        int distZ = Mathf.Abs(z - GameManager.playerZ);
        if (distX + distZ == 1 && GameManager.points >=2)
        {
            

           
            
            if (hp == 0)
            {
               
                GameManager.SpendActionPoints(-5);
                
                GameManager.AddStonePoint();
                GameManager.SpendActionPoints(2);
                GameManager.instance.obstacleGrid[this.x, this.z] = false;
                Destroy(gameObject);
                GameManager.CheckWin();
               


            }
            hp--;

            hp--;
            
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        int distX = Mathf.Abs(x - GameManager.playerX);
        int distZ = Mathf.Abs(z - GameManager.playerZ);
        if (distX + distZ == 1 && GameManager.points >= 2)
        {
            stoneRenderer.material = highlightMaterial;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        stoneRenderer.material = originalMaterial;
    }

    void Start()
    {
        stoneRenderer = GetComponentInChildren<Renderer>();
        originalMaterial = stoneRenderer.material;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
