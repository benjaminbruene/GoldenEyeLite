using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using JetBrains.Annotations;
using UnityEngine.SceneManagement;

//Manages Health, UI, message and win/lose logic

public class GameManager3D : MonoBehaviour
{
    //Make the object for the singleton loop
    public static GameManager3D Instance;

    //UI elements
    [Header("UI")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI messageText;

    //Gameover Bool
    private bool gameOver = false;

    //Void to set the singleton loop
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        //UpdateHealthUI(0, 0);
        ShowMessage("");
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void UpdateHealthUI(int current, int max)
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {current} / {max}";
        }
    }

    public void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;
        }
    }

    public void Win()
    {
        gameOver = true;
        ShowMessage("Congratulations you WIN! Press R to Restart");
    }
    
    public void Lose()
    {
        gameOver = true;
        ShowMessage("GAME OVER! You Lose! Press R to Restart");
    }

}
