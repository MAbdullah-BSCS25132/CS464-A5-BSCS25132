using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class DoorBuilder
{
    const float Direction = 1f; // change to -1 if the door swings the wrong way

    [MenuItem("Tools/Build Door Animations")]
    static void Build()
    {
        GameObject door = Selection.activeGameObject;
        if (door == null || door.GetComponent<Animator>() == null)
        {
            Debug.LogError("Click the Door object in the Hierarchy first.");
            return;
        }

        string folder = "Assets/Animation";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", "Animation");

        AnimationClip open = MakeClip("Door_Open", folder,
            new[] { 0f, 0.15f, 0.38f, 0.6f }, new[] { 0f, 68.7f, 96.9f, 92f }, 0.02f, "door-open");
        AnimationClip close = MakeClip("Door_Close", folder,
            new[] { 0f, 0.22f, 0.45f, 0.6f }, new[] { 92f, 96.9f, 68.7f, 0f }, 0.58f, "door-shut");

        string ctrlPath = folder + "/Door.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("Open", AnimatorControllerParameterType.Bool);
        AnimatorStateMachine sm = ctrl.layers[0].stateMachine;

        AnimatorState closed = sm.AddState("Closed");
        AnimatorState opening = sm.AddState("Opening");
        AnimatorState openS = sm.AddState("Open");
        AnimatorState closing = sm.AddState("Closing");
        opening.motion = open;
        closing.motion = close;
        foreach (AnimatorState s in new[] { closed, opening, openS, closing })
            s.writeDefaultValues = false; // so Open and Closed hold the pose
        sm.defaultState = closed;

        AnimatorStateTransition t1 = closed.AddTransition(opening);
        t1.hasExitTime = false; t1.duration = 0.08f;
        t1.AddCondition(AnimatorConditionMode.If, 0, "Open");

        AnimatorStateTransition t2 = opening.AddTransition(openS);
        t2.hasExitTime = true; t2.exitTime = 1f; t2.duration = 0f;

        AnimatorStateTransition t3 = openS.AddTransition(closing);
        t3.hasExitTime = false; t3.duration = 0.08f;
        t3.AddCondition(AnimatorConditionMode.IfNot, 0, "Open");

        AnimatorStateTransition t4 = closing.AddTransition(closed);
        t4.hasExitTime = true; t4.exitTime = 1f; t4.duration = 0f;

        door.GetComponent<Animator>().runtimeAnimatorController = ctrl;
        EditorUtility.SetDirty(door.GetComponent<Animator>());
        AssetDatabase.SaveAssets();
        Debug.Log("Door animations built.");
    }

    static AnimationClip MakeClip(string name, string folder, float[] times, float[] angles,
                                  float eventTime, string eventString)
    {
        AnimationClip clip = new AnimationClip();
        clip.frameRate = 60f;

        Keyframe[] keys = new Keyframe[times.Length];
        for (int i = 0; i < keys.Length; i++)
            keys[i] = new Keyframe(times[i], angles[i] * Direction);

        AnimationCurve curve = new AnimationCurve(keys);
        for (int i = 0; i < curve.length; i++) curve.SmoothTangents(i, 0f); // smooth ease

        EditorCurveBinding binding = EditorCurveBinding.FloatCurve("Hinge", typeof(Transform), "localEulerAnglesRaw.y");
        AnimationUtility.SetEditorCurve(clip, binding, curve);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = false;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AnimationEvent ev = new AnimationEvent
        {
            time = eventTime,
            functionName = "DoorSound",
            stringParameter = eventString
        };
        AnimationUtility.SetAnimationEvents(clip, new[] { ev });

        string path = folder + "/" + name + ".anim";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }
}