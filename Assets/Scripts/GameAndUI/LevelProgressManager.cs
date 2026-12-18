
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class LevelProgressManager
{
    // Currently selected save slot
    public static int currentSaveSlot = 1;

    private static string GetSavePath()
    {
        return Path.Combine(
            Application.persistentDataPath,
            "save_slot_" + currentSaveSlot + ".json"
        );
    }

    public static void SelectSaveSlot(int slot)
    {
        if (slot < 1 || slot > 3) {
            Debug.LogWarning("Invalid save slot.");
            return;
        }

        currentSaveSlot = slot;
    }

    private static SaveData LoadSave()
    {
        string path = GetSavePath();

        if (!File.Exists(path)) {
            return new SaveData();
        }

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null) {
            return new SaveData();
        }

        if (data.levels == null) {
            data.levels = new System.Collections.Generic.List<LevelData>();
        }

        return data;
    }

    private static void WriteSave(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(GetSavePath(), json);
    }

     // Save level completion and its ghost count
    public static void CompleteLevel(
        int levelIndex, int ghostsCleared = 0)
    {
        SaveData save = LoadSave();

        LevelData level = save.levels.Find(
            l => l.levelIndex == levelIndex);

        if (level == null)
        {
            level = new LevelData();
            level.levelIndex = levelIndex;
            save.levels.Add(level);
        }

        level.completed = true;

        // Prevent replaying a level from counting ghosts twice
        level.ghostsCleared = Mathf.Max(level.ghostsCleared, ghostsCleared);

        WriteSave(save);

        string sceneName = Path.GetFileNameWithoutExtension(
            SceneUtility.GetScenePathByBuildIndex(levelIndex));

        Debug.Log(sceneName + " completed in save slot " + currentSaveSlot);

        Debug.Log("Ghosts cleared in this level: " + level.ghostsCleared);

        Debug.Log("Total ghosts cleared: " + GetTotalGhostsCleared());
    }

    public static bool IsLevelCompleted(int levelIndex)
    {
        SaveData save = LoadSave();

        LevelData level = save.levels.Find(l => l.levelIndex == levelIndex);

        return level != null && level.completed;
    }

    // Calculate ghosts cleared across all completed levels
    public static int GetTotalGhostsCleared()
    {
        SaveData save = LoadSave();
        int totalCleared = 0;

        foreach (LevelData level in save.levels)
        {
            if (level.completed)
            {
                totalCleared += level.ghostsCleared;
            }
        }

        return totalCleared;
    }

    public static void ResetSaveSlot()
    {
        string path = GetSavePath();

        if (File.Exists(path)) {
            File.Delete(path);
        }
    }

    public static void LoadNextLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        // Check whether all ghosts have been rescued
        if (PointsManager.Instance != null)
        {
            PointsManager.Instance.RefreshPoints();

            if (PointsManager.Instance.GhostsRemaining == 0)
            {
                SceneManager.LoadScene("Ending Cutscene");
                return;
            }
        }
        else
        {
            Debug.LogError("PointsManager is missing!");
            return;
        }

        // Tutorial leads to Level 1
        if (currentScene == "Tutorial")
        {
            SceneManager.LoadScene("Level 1");
            return;
        }

        // Determine the next numbered level
        if (currentScene.StartsWith("Level "))
        {
            string levelText = currentScene.Substring(6);

            if (int.TryParse(levelText, out int levelNumber))
            {
                string nextLevel = "Level " + (levelNumber + 1);

                if (Application.CanStreamedLevelBeLoaded(nextLevel))
                {
                    SceneManager.LoadScene(nextLevel);
                    return;
                }
            }
        }

        Debug.LogError(
            "No next level found for " + currentScene
        );
    }
}

