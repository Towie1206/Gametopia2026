using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject PipesHolder;
    public GameObject[] Pipes;

    [SerializeField]
    int totalPipes = 0;
    [SerializeField]
    int correctedPipes = 0;

    public GameObject WinText;

    // Start is called before the first frame update
    void Start()
    {
        WinText.SetActive(false);
        totalPipes = PipesHolder.transform.childCount;

        Pipes = new GameObject[totalPipes];

        for (int i = 0; i < Pipes.Length; i++)
        {
            Pipes[i] = PipesHolder.transform.GetChild(i).gameObject;
        }
    }

   
    public void wrongMove()
    {
        correctedPipes -= 1;
    }
    public ToiletController toiletController; // Kéo object Toilet vào đây

    // Trong hàm correctMove() của GameManager.cs
    public void correctMove()
    {
        correctedPipes += 1;

        if (correctedPipes == totalPipes)
        {
            WinText.SetActive(true);

            // Thay FindObjectOfType bằng FindFirstObjectByType
            Object.FindFirstObjectByType<ToiletController>().FinishTask();
        }
    }
}
