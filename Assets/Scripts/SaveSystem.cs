using UnityEngine;

public static class SaveSystem
{
    private const string DayKey = "DeadLine_CurrentDay";
    private const string VolumeKey = "DeadLine_MasterVolume";

    public static bool HasSave() => PlayerPrefs.HasKey(DayKey);

    public static int GetCurrentDay() => PlayerPrefs.GetInt(DayKey, 1);

    public static void SaveDay(int day)
    {
        PlayerPrefs.SetInt(DayKey, Mathf.Max(1, day));
        PlayerPrefs.Save();
    }

    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey(DayKey);
        PlayerPrefs.Save();
    }

    public static float GetVolume() => PlayerPrefs.GetFloat(VolumeKey, 1f);

    public static void SetVolume(float volume)
    {
        float clamped = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(VolumeKey, clamped);
        AudioListener.volume = clamped;
        PlayerPrefs.Save();
    }
}