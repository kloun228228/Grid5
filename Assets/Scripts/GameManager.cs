using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;



public class GameManager : MonoBehaviour
{
    public GameObject losePanel;
    public GameObject winPanel;
    public static int playerX = 2;
    public static int playerZ = 2;
    public static GameObject playerObject;
    public static int points;
    public GameObject stonePrefab;
    public GameObject treePrefab;
    public static int score = 0;
    public TextMeshProUGUI pointText;
    public TextMeshProUGUI scoreText;
    public static int totalTarget;
    public bool[,] obstacleGrid = new bool[5, 5];

    public static GameManager instance;

    void Awake()
    {
        
        instance = this;
    }

    void Start()
    {

        points = 10;  
        playerX = 2;  
        playerZ = 2;

        playerObject = GameObject.Find("Player");


        GameObject startTree = Instantiate(treePrefab, new Vector3(2f, -0.377f, 1f), Quaternion.identity);
        TreeManage script = startTree.GetComponent<TreeManage>();
        script.x = 2;
        script.z = 1;
        points = 2;
        playerObject = GameObject.Find("Player");

        UpdatePointsUI();
        UpdateScoreUI();
        for(int x = 0; x < 5; x++)
        {
            for(int z = 0; z < 5; z++)
            {
                if (x == 2 && z == 2)
                {
                    continue;
                    
                }
                if(x == 2 && z == 1)
                {
                    continue;
                }
                int rand = Random.Range(0, 100);
                if(rand < 15)
                {
                   GameObject newTree = Instantiate(treePrefab, new Vector3(x, -0.377f, z), Quaternion.identity);
                    TreeManage treeScript = newTree.GetComponent<TreeManage>();
                    treeScript.x = x;
                    treeScript.z = z;
                    obstacleGrid[x, z] = true;
                }
                else if(rand < 25)
                {
                 GameObject newStone =  Instantiate(stonePrefab,new Vector3(x, 0.687f, z), Quaternion.identity);
                    StoneManage stoneScript = newStone.GetComponent<StoneManage>();
                    stoneScript.x = x;  
                    stoneScript.z = z;
                    obstacleGrid[x, z] = true;
                }
            }

           
        }
        
        totalTarget = FindObjectsByType<TreeManage>(FindObjectsSortMode.None).Length + FindObjectsByType<StoneManage>(FindObjectsSortMode.None).Length;


    }
    public static void AddStonePoint()
    {
       
        instance.UpdateScoreUI();
        totalTarget--;
        CheckWin();
        CheckLose();
    }


    public static void AddTreePoint()
    {
                     
        instance.UpdateScoreUI();
        totalTarget--;
        CheckWin();

        CheckLose();
    }

    
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
           
            scoreText.text = score.ToString();
        }
    }
    public static void AddActionPoints(int amount)
    {

        points += amount;
        instance.UpdatePointsUI();
        CheckWin();
        
    }
    
    
    
    
    
    
    
    
    public static void SpendActionPoints(int amount)
    {
        points -= amount;
        
        instance.UpdatePointsUI();
        CheckWin();
       
        CheckLose() ;

    }
   
    
    public void UpdatePointsUI()
    {
        if (pointText != null)
        {
            pointText.text = points.ToString();
        }
    }
    public void Restart()
    {
        score = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    
    
    }
    public static void CheckWin()
    {
        if (totalTarget <= 0)
        {
            instance.winPanel.SetActive(true);
        }



    }
   public static void CheckLose()
    {
        if (points <= 0 )
        {
            
            instance.losePanel.SetActive(true);
       
        
        }
    }
    public void MenuBut()
    {
        SceneManager.LoadScene(0);
    
    }


}