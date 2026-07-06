using UnityEngine;

public class MapManager : MonoBehaviour
{
    public LevelItem levelItemPrefab;
    public Transform contentHolder;
    public string[] sceneNames;
    private string[] levels = new string[] { "I", "II", "III", "IV", "V", "VI" };

    void Start()
    {
        string json = PlayerPrefs.GetString("Local_UserData_Cache", "");
        int maxLevel = 0;

        if (!string.IsNullOrEmpty(json))
        {
            UserData data = JsonUtility.FromJson<UserData>(json);
            maxLevel = data.highestUnlockedLevel;
            
        }

        Debug.Log("max level " + maxLevel);
        ReloadMap(maxLevel);

    }

    void ReloadMap(int currentLevelReached)
    {
        foreach (Transform child in contentHolder) Destroy(child.gameObject);

        for (int i = 0; i < sceneNames.Length; i++)
        {
            int levelIndex = i + 1; 

            LevelItem newItem = Instantiate(levelItemPrefab, contentHolder);

            bool isUnlocked = (levelIndex <= currentLevelReached);

            int stars = 0;
            if (isUnlocked)
            {
                Debug.Log ("tao " + i);
                if (levelIndex == currentLevelReached)
                {
                    stars = 0;
                }
                else
                {
                    stars = Random.Range(2, 4);
                }
            }

            string displayName = (i < levels.Length) ? levels[i] : levelIndex.ToString();
            newItem.Setup(displayName, sceneNames[i], stars, isUnlocked);
        }
    }

    public static void CompleteLevel(int levelJustFinished)
    {
        int nextLevel = levelJustFinished + 1;
        int currentMax = PlayerPrefs.GetInt("highestUnlockedLevel", 1);

        if (nextLevel > currentMax)
        {
            PlayerPrefs.SetInt("highestUnlockedLevel", nextLevel);
            PlayerPrefs.Save();
            Debug.Log("Đã mở khóa màn: " + nextLevel);
        }
    }
}