using System;
using UnityEngine;

[Serializable]
public class RaceRecords
{
    private const string Key = "Orbit.38.v1";
    [SerializeField] private double[] bestSplits;
    [SerializeField] private int endless, timeAttack;

    public double BestLap => bestSplits == null ? 0 : bestSplits[bestSplits.Length - 1];
    public int Score(RaceMode mode) => mode == RaceMode.Endless ? endless : timeAttack;

    public static RaceRecords Load(int gates)
    {
        var records = new RaceRecords();
        try
        {
            if (PlayerPrefs.HasKey(Key))
                JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(Key), records);
        }
        catch (ArgumentException)
        {
            Debug.LogWarning("Orbit rekorları okunamadı.");
            return new RaceRecords();
        }

        if (records.bestSplits?.Length != gates) records.bestSplits = null;
        return records;
    }

    public double Delta(int index, double split) =>
        bestSplits == null ? 0 : split - bestSplits[index];

    public bool SaveLap(double[] splits)
    {
        if (BestLap > 0 && splits[splits.Length - 1] >= BestLap) return false;
        bestSplits = (double[])splits.Clone();
        Save();
        return true;
    }

    public bool SaveScore(RaceMode mode, int score)
    {
        if (mode == RaceMode.Circuit || score <= Score(mode)) return false;
        if (mode == RaceMode.Endless) endless = score;
        else timeAttack = score;
        Save();
        return true;
    }

    private void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }
}