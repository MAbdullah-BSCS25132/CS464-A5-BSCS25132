using TMPro;
using Unity.Profiling;
using UnityEngine;

public class FrameStats : MonoBehaviour
{
    TextMeshProUGUI label;
    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;

    float timer, sum, worst;
    int frames;

    void Awake() { label = GetComponent<TextMeshProUGUI>(); }

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        sum += dt;
        timer += dt;
        frames++;
        if (dt > worst) worst = dt;

        if (timer < 0.25f) return; // build the text only 4 times a second

        label.text = "Frame " + (sum / frames * 1000f).ToString("F1") + " ms (worst " + (worst * 1000f).ToString("F1") + ")\n"
                   + "Batches " + batches.LastValue + "\n"
                   + "GC " + gcAlloc.LastValue + " B";

        timer = 0f; sum = 0f; worst = 0f; frames = 0;
    }
}