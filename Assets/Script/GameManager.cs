
using System.Collections.Generic; 
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UIパーツ")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text scoreText;

    [Header("ゲーム設定")]
    [SerializeField] private List<GameObject> sausages;
    [SerializeField] private float minSpawnX = -5f;
    [SerializeField] private float maxSpawnX = 5f;
    [SerializeField] private float minSpawnY = -1f;
    [SerializeField] private float maxSpawnY = 3f;

    private int score = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        resultPanel.SetActive(false);

        foreach (GameObject sausage in sausages)
        {
            //ソーセージランダム生成
            float randomX = Random.Range(minSpawnX, maxSpawnX);
            float randomY = Random.Range(minSpawnY, maxSpawnY);

            Vector2 randomPosition = new Vector2(randomX, randomY);

            sausage.transform.position = randomPosition;
        }
    }

    //スコア表示
    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("スコア: " + score);
    }

    public void GameOver()
    {
        scoreText.text = "結果：" + score + "匹";
        resultPanel.SetActive(true);
    }

    public void RetryGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}