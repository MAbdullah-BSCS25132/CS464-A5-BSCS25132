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
        label.SetText("Frame {0:1} ms (worst {1:1})\nBatches {2:0}\nGC {3:0} B", sum / frames * 1000f, worst * 1000f, (float)batches.LastValue, (float)gcAlloc.LastValue);

        timer = 0f; sum = 0f; worst = 0f; frames = 0;
    }
}