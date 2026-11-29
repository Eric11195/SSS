using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public sealed class SoundManager : MonoBehaviour
{
    [Header("Ball")]
    [SerializeField] private bool ballFall = true;
    [SerializeField] private bool ballRustling = true;
    [SerializeField] private bool ballFly = true;
    [SerializeField] private bool ballKick = true;

    [Header("Match")]
    [SerializeField] private bool goalSfx = true;
    [SerializeField] private bool startRoundSfx = true;

    [Header("Scene emitters")]
    [SerializeField] private bool miku = true;
    [SerializeField] private bool space = true;
    [SerializeField] private bool atmosphereBreak = true;
    [SerializeField] private bool birds = true;
    [SerializeField] private bool ambience = true;
    [SerializeField] private bool backgroundHeightEffect = true;

    private static SoundManager instance;
    private readonly Dictionary<StudioEventEmitter, EmitterTriggers> mutedEmitters =
        new Dictionary<StudioEventEmitter, EmitterTriggers>();

    private struct EmitterTriggers
    {
        public EmitterGameEvent play;
        public EmitterGameEvent stop;
    }

    private void Awake()
    {
        instance = this;
        SyncEmitters();
    }

    private void LateUpdate()
    {
        SyncEmitters();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public static bool IsEventEnabled(string eventPath)
    {
        return instance == null || instance.IsEnabled(eventPath);
    }

    private bool IsEnabled(string eventPath)
    {
        switch (eventPath)
        {
            case "event:/Ball/BallFall":
                return ballFall;
            case "event:/Ball/BallRustling":
                return ballRustling;
            case "event:/Ball/BallFly":
                return ballFly;
            case "event:/Ball/Kick":
                return ballKick;
            case "event:/GoalSFX":
                return goalSfx;
            case "event:/StartRoundSFX":
                return startRoundSfx;
            case "event:/Miku":
                return miku;
            case "event:/Space":
                return space;
            case "event:/AtmosphereBreak":
                return atmosphereBreak;
            case "event:/Birds":
                return birds;
            case "event:/Ambience":
                return ambience;
            case "event:/BackgroundHeightEffect":
                return backgroundHeightEffect;
            default:
                return true;
        }
    }

    private void SyncEmitters()
    {
        StudioEventEmitter[] emitters = FindObjectsByType<StudioEventEmitter>();
        foreach (StudioEventEmitter emitter in emitters)
        {
            bool shouldBeEnabled = IsEnabled(emitter.EventReference.Path);
            if (!shouldBeEnabled && !mutedEmitters.ContainsKey(emitter))
            {
                mutedEmitters.Add(emitter, new EmitterTriggers
                {
                    play = emitter.EventPlayTrigger,
                    stop = emitter.EventStopTrigger
                });

                bool allowFadeout = emitter.AllowFadeout;
                emitter.AllowFadeout = false;
                emitter.Stop();
                emitter.AllowFadeout = allowFadeout;

                emitter.EventPlayTrigger = EmitterGameEvent.None;
                emitter.EventStopTrigger = EmitterGameEvent.None;
            }
        }

        List<StudioEventEmitter> restoredEmitters = new List<StudioEventEmitter>();
        foreach (KeyValuePair<StudioEventEmitter, EmitterTriggers> mutedEmitter in mutedEmitters)
        {
            StudioEventEmitter emitter = mutedEmitter.Key;
            if (emitter == null)
            {
                restoredEmitters.Add(emitter);
                continue;
            }

            if (!IsEnabled(emitter.EventReference.Path))
                continue;

            emitter.EventPlayTrigger = mutedEmitter.Value.play;
            emitter.EventStopTrigger = mutedEmitter.Value.stop;
            if (emitter.EventPlayTrigger == EmitterGameEvent.ObjectStart)
                emitter.Play();
            restoredEmitters.Add(emitter);
        }

        foreach (StudioEventEmitter emitter in restoredEmitters)
            mutedEmitters.Remove(emitter);
    }
}
