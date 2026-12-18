
using System;
using System.Collections.Generic;

[Serializable]
public class LevelData
{
    public int levelIndex;
    public bool completed;
    public int ghostsCleared;
}

[Serializable]
public class SaveData
{
    public List<LevelData> levels = new List<LevelData>();
}

