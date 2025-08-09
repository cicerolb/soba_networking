using TMPro;
using UnityEngine;

public class LocalPlayerData : MonoBehaviour
{
    public static LocalPlayerData Instance { get; private set; }
    public PlayerDataManager playerDataManager;
    public TextMeshProUGUI nameUI, healthUI, scoreUI, positionUI;
    public string localName;
    public int localHealth;
    public int localScore;

    void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        UiManager();
    }

    public void StoreData()
    {
        if (playerDataManager.playerData != null && playerDataManager.playerData.Length > 0)
        {
            int lastIndex = playerDataManager.playerData.Length - 1;
            var latest = playerDataManager.playerData[lastIndex];

            localName = latest.playerName;
            localHealth = latest.playerHealth;
            localScore = latest.score;
            transform.position = new Vector3(latest.playerPosition.x, latest.playerPosition.y, latest.playerPosition.z);
        }
    }

    void UiManager()
    {
        nameUI.SetText("name: " + localName);
        healthUI.SetText("health: " + localHealth.ToString());
        scoreUI.SetText("score: " + localScore.ToString());
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            localScore -= 1;
            localHealth -= 5;
        }
        else if (collision.gameObject.CompareTag("Herb"))
        {
            Destroy(collision.gameObject);
            localHealth += 1;
        }
    }


}
