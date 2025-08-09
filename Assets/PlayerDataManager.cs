using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerDataManager : MonoBehaviour
{
    [SerializeField] private string baseUrl = "http://localhost:3000/player";

    [Serializable] public class Vec3DTO { public float x, y, z; }
    [Serializable]
    public class PlayerData
    {
        public int id; // json-server assigns this on POST
        public string playerName;
        public int playerHealth;
        public int score;
        public Vec3DTO playerPosition;
    }

    [Serializable] private class ArrayWrapper<T> { public T[] Items; }
    private static T[] FromJsonArray<T>(string jsonArray)
    {
        var wrapped = "{\"Items\":" + jsonArray + "}";
        return JsonUtility.FromJson<ArrayWrapper<T>>(wrapped).Items;
    }

    public PlayerData[] playerData;
    [TextArea] public string stringJson;

    public void GetPlayerData()
    {
        StartCoroutine(GetPlayerDataCo());
    }

    private IEnumerator GetPlayerDataCo()
    {
        using (var req = UnityWebRequest.Get(baseUrl))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("GET failed: " + req.error);
                yield break;
            }

            stringJson = req.downloadHandler.text;
            playerData = FromJsonArray<PlayerData>(stringJson);
            Debug.Log($"GET ok. Count={playerData?.Length ?? 0}");

            LocalPlayerData.Instance.StoreData();


        }
    }

    public void PostPlayerData()
    {
        StartCoroutine(PostPlayerDataCo());
    }

    private IEnumerator PostPlayerDataCo()
    {
        var toPost = new PlayerData
        {
            playerName = LocalPlayerData.Instance.localName,
            playerHealth = LocalPlayerData.Instance.localHealth,
            score = LocalPlayerData.Instance.localScore,
            playerPosition = new Vec3DTO
            {
                x = LocalPlayerData.Instance.transform.position.x,
                y = LocalPlayerData.Instance.transform.position.y,
                z = LocalPlayerData.Instance.transform.position.z
            }
        };

        string body = JsonUtility.ToJson(toPost);
        using (var req = new UnityWebRequest(baseUrl, "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");

            yield return req.SendWebRequest();
        }

        GetPlayerData();
    }
}
