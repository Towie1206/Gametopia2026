using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeScript : MonoBehaviour
{
    float[] rotations = { 0,90,180,270 };

    public float[] correctRotation;
    [SerializeField]
    bool isPlaced = false;

    int PossibleRots = 1;

    GameManager gameManager;

    private void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    private void Start()
    {
        PossibleRots = correctRotation.Length;
        int rand = Random.Range(0, rotations.Length);
        transform.eulerAngles = new Vector3(0, 0, rotations[rand]);
        
        if(PossibleRots > 1)
        {
            if (transform.eulerAngles.z == correctRotation[0] || transform.eulerAngles.z == correctRotation[1])
            {
                isPlaced = true;
                gameManager.correctMove();
            }
        }
        else
        {
            if (transform.eulerAngles.z == correctRotation[0])
            {
                isPlaced = true;
                gameManager.correctMove();
            }
        }
    }

    private void OnMouseDown()
    {
        transform.Rotate(new Vector3(0, 0, 90));

        // Làm tròn về số nguyên (0, 90, 180, 270) cho chắc cú
        int currentZ = Mathf.RoundToInt(transform.eulerAngles.z);
        if (currentZ >= 360) currentZ = 0;

        bool isCorrectNow = false;
        foreach (float correct in correctRotation)
        {
            if (Mathf.RoundToInt(correct) == currentZ)
            {
                isCorrectNow = true;
                break;
            }
        }

        if (isCorrectNow && !isPlaced)
        {
            isPlaced = true;
            gameManager.correctMove();
        }
        else if (!isCorrectNow && isPlaced)
        {
            isPlaced = false;
            gameManager.wrongMove();
        }
    }
}
