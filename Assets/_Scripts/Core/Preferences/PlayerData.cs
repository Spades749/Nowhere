using System;

[Serializable]
public class PlayerData
{
    public float masterVolume = 1f;
    public float sfxVolume = 1f;
    public float musicVolume = 1f;
    public float hitmarkerVolume = 1f;

    public float mouseSensitivity = 1f;
    public bool invertY = false;

    public bool fullscreen = true;
    public int resolutionWidth = 1920;
    public int resolutionHeight = 1080;
    public int qualityLevel = 2;

    public string currentUniverseSeed = "";
    public int totalPlanetsVisited = 0;
    public float totalPlayTime = 0f;

    public int shipSpeedLevel = 1;
    public int shipStorageLevel = 1;
    public int shipScannerLevel = 1;
}