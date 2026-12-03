using UnityEngine;

public class Door : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open"); // hashed once

    public float closeDelay = 1.5f;
    public float range = 3f;
    public AudioClip doorOpenSound;
    public AudioClip doorShutSound;

    public bool IsOpen { get; private set; }

    Animator animator;
    Transform player;
    float leftAt = -1f;

    void Awake() { animator = GetComponent<Animator>(); }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // the only place that writes the parameter
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) Debug.Log("E pressed, distance " + Vector3.Distance(transform.position, player.position));
        bool near = Vector3.Distance(transform.position, player.position) < range;

        if (near && !IsOpen && Input.GetKeyDown(KeyCode.E)) SetOpen(true);

        if (IsOpen)
        {
            if (near) leftAt = -1f;
            else
            {
                if (leftAt < 0f) leftAt = Time.time;
                if (Time.time - leftAt >= closeDelay) SetOpen(false);
            }
        }
    }

    // called by an Animation Event inside each clip
    public void DoorSound(string which)
    {
        AudioClip clip = which == "door-open" ? doorOpenSound : doorShutSound;
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, transform.position);
    }
}