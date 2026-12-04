using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class LevelLighting : MonoBehaviour
{
    struct Look
    {
        public string sun; public float intensity;
        public string ambient; public string fog; public float fogDensity;
    }

    // one row per level: Level01 is row 0, Level05 is row 4
    static readonly Look[] looks =
    {
        new Look { sun = "#ffe9c8", intensity = 1.10f, ambient = "#9fb4d6", fog = "#9aa9be", fogDensity = 0.000f }, // Level 1: morning
        new Look { sun = "#ffc178", intensity = 0.95f, ambient = "#5a6b8c", fog = "#c0b49e", fogDensity = 0.004f }, // Level 2: late afternoon
        new Look { sun = "#4a5a78", intensity = 0.28f, ambient = "#232c44", fog = "#0e131c", fogDensity = 0.010f }, // Level 3: night
        new Look { sun = "#bfe6ff", intensity = 0.55f, ambient = "#3e5c78", fog = "#16324a", fogDensity = 0.020f }, // Level 4: ice cavern
        new Look { sun = "#c8cfdc", intensity = 0.50f, ambient = "#55606e", fog = "#3a4048", fogDensity = 0.030f }, // Level 5: storm
    };

    public Light sun; // leave empty, the script finds the Directional Light
    public float riseSeconds = 1.5f;   // how long the sun takes to come up
    public float doorAtSeconds = 0.9f; // when the door opens
    float targetIntensity;

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }

    void Awake()
    {
        if (sun == null)
        {
            foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) { sun = l; break; }
        }

        int i = Mathf.Clamp(SceneManager.GetActiveScene().buildIndex, 0, looks.Length - 1);
        Look look = looks[i];

        RenderSettings.ambientMode = AmbientMode.Flat; // first line matters: Skybox mode ignores the ambient color
        RenderSettings.ambientLight = Hex(look.ambient);

        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = Hex(look.fog);
        RenderSettings.fogDensity = look.fogDensity;

        sun.color = Hex(look.sun);
        targetIntensity = look.intensity;
        sun.intensity = 0f; // start dark, the coroutine brings it up
    }
    void Start()
    {
        StartCoroutine(SunRise());
        StartCoroutine(OpenDoor());
    }

    IEnumerator SunRise()
    {
        float t = 0f;
        while (t < riseSeconds)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / riseSeconds);
            sun.intensity = Mathf.Lerp(0f, targetIntensity, k);
            yield return null; // wait one frame, so the player can move
        }
        sun.intensity = targetIntensity;
    }

    IEnumerator OpenDoor()
    {
        Door door = FindAnyObjectByType<Door>();
        if (door == null) yield break; // levels without a door skip this

        yield return new WaitForSeconds(doorAtSeconds);
        door.SetOpen(true); // same method the E key uses
    }
}