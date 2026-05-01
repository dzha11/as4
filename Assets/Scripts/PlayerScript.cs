using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerScript : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("Score")]
    public int score = 0;
    public int winScore = 10;
    public TextMeshProUGUI scoreText;

    [Header("UI Panels")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Animator")]
    public Animator animator;

    [Header("Camera")]
    public Transform cameraTransform;

    private bool gameOver = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (winPanel) winPanel.SetActive(false);
        if (losePanel) losePanel.SetActive(false);
        UpdateScoreUI();
    }

    void Update()
    {
        if (gameOver) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(h, 0f, v).normalized;

        if (direction.magnitude > 0.1f)
        {
            // Move relative to camera
            Vector3 camForward = cameraTransform ? cameraTransform.forward : Vector3.forward;
            Vector3 camRight = cameraTransform ? cameraTransform.right : Vector3.right;
            camForward.y = 0; camRight.y = 0;
            camForward.Normalize(); camRight.Normalize();

            Vector3 moveDir = camForward * v + camRight * h;
            transform.position += moveDir * moveSpeed * Time.deltaTime;

            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

            if (animator) animator.SetBool("isRunning", true);
        }
        else
        {
            if (animator) animator.SetBool("isRunning", false);
        }
    }

    public void AddScore(int amount)
    {
        if (gameOver) return;
        score += amount;
        UpdateScoreUI();

        if (score >= winScore) TriggerWin();
        else if (score < 0) TriggerLose();
    }

    void UpdateScoreUI()
    {
        if (scoreText) scoreText.text = "Coins: " + score;
    }

    void TriggerWin()
    {
        gameOver = true;
        if (animator) animator.SetTrigger("Victory");
        if (winPanel) winPanel.SetActive(true);

        // Save high score
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best) PlayerPrefs.SetInt("BestScore", score);
    }

    void TriggerLose()
    {
        gameOver = true;
        if (animator) animator.SetTrigger("Defeat");
        if (losePanel) losePanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}