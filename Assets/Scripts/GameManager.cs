using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Jugadores")]
    public PlayerController player1;
    public PlayerController player2;
    public Transform p1Spawn;
    public Transform p2Spawn;

    [Header("Nombres de Jugadores")]
    public string player1Name = "Player 1";
    public string player2Name = "Player 2";

    [Header("Rondas")]
    public int roundsToWin = 3;
    public float roundStartDelay = 2f;
    public float roundEndDelay = 2f;

    [Header("Arena")]
    public PlatformShrinker platform;

    [Header("UI (HUD)")]
    public UIManager ui;

    [Header("🎵 Música del Juego")]
    public AudioClip menuMusic;
    public AudioClip gameplayMusic;
    public AudioClip winnerMusic;

    private AudioSource musicSource;
    private int p1Score = 0;
    private int p2Score = 0;
    private bool roundInProgress = false;
    private bool matchOver = false;

    public bool IsPlaying => roundInProgress && !matchOver;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0.6f;

        PlayMusic(menuMusic, true);

        if (ui != null)
        {
            ui.InitNames();
            ui.SetScores(p1Score, p2Score);
            ui.ClearCenterMessage();
            ui.ShowHUD(false); // HUD oculto al inicio
        }
    }

    public void StartGame()
    {
        StopAllCoroutines();
        StopMusic();
        PlayMusic(gameplayMusic, true);

        p1Score = 0;
        p2Score = 0;
        matchOver = false;

        if (ui != null)
        {
            ui.player1DisplayName = player1Name;
            ui.player2DisplayName = player2Name;
            ui.InitNames();
            ui.SetScores(0, 0);
            ui.ShowHUD(true);
            ui.ClearCenterMessage();
        }

        StartCoroutine(RunMatch());
    }

    IEnumerator RunMatch()
    {
        while (!matchOver)
        {
            yield return StartCoroutine(StartRound());
            yield return StartCoroutine(PlayRound());
            yield return StartCoroutine(EndRound());
        }

        StopMusic();
        PlayMusic(winnerMusic, false);

        string winnerName = (p1Score > p2Score) ? player1Name : player2Name;
        if (ui != null)
            ui.SetCenterMessage($"¡{winnerName} gana el partido!\n(Presiona R para reiniciar)");

        yield return StartCoroutine(WaitForRestartInput());
    }

    IEnumerator StartRound()
    {
        roundInProgress = false;

        RespawnPlayer(player1, p1Spawn);
        RespawnPlayer(player2, p2Spawn);
        ClearAllProjectiles();

        if (platform != null)
            platform.ResetAndStop();

        if (ui != null)
            ui.SetCenterMessage("¡Preparados!");

        yield return new WaitForSeconds(roundStartDelay);

        if (platform != null)
            platform.BeginShrink();

        if (ui != null)
            ui.ClearCenterMessage();

        roundInProgress = true;
    }

    IEnumerator PlayRound()
    {
        while (roundInProgress)
            yield return null;
    }

    IEnumerator EndRound()
    {
        yield return new WaitForSeconds(roundEndDelay);

        if (ui != null)
            ui.SetScores(p1Score, p2Score);

        if (p1Score >= roundsToWin || p2Score >= roundsToWin)
            matchOver = true;
    }

    IEnumerator WaitForRestartInput()
    {
        Debug.Log("Esperando reinicio con tecla R...");

        while (true)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (UnityEngine.InputSystem.Keyboard.current != null &&
                UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
                break;
#else
            if (Input.GetKeyDown(KeyCode.R)) break;
#endif
            yield return null;
        }

        p1Score = 0;
        p2Score = 0;
        matchOver = false;
        roundInProgress = false;

        if (ui != null)
        {
            ui.ShowHUD(false);
            ui.ClearCenterMessage();
        }

        StopMusic();
        PlayMusic(menuMusic, true);

        var startUI = Object.FindFirstObjectByType<GameStartUI>();
        if (startUI != null)
            startUI.ShowMenu();

        Debug.Log("✅ Juego reiniciado correctamente");
    }

    public void OnPlayerFell(GameObject playerGO)
    {
        if (!roundInProgress) return;

        bool p1Fell = (playerGO == player1.gameObject);
        bool p2Fell = (playerGO == player2.gameObject);

        // ✅ Solo cuenta si cae uno. Si caen los dos, no pasa nada.
        if (p1Fell && !p2Fell)
        {
            p2Score++;
            ui?.SetCenterMessage($"{player2Name} gana la ronda");
        }
        else if (p2Fell && !p1Fell)
        {
            p1Score++;
            ui?.SetCenterMessage($"{player1Name} gana la ronda");
        }

        roundInProgress = false;
    }

    void RespawnPlayer(PlayerController pc, Transform spawn)
    {
        if (pc == null || spawn == null) return;
        var rb = pc.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        pc.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
    }

    void ClearAllProjectiles()
    {
        foreach (var p in GameObject.FindGameObjectsWithTag("Projectile"))
            Destroy(p);
    }

    void PlayMusic(AudioClip clip, bool loop)
    {
        if (clip == null) return;
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    void StopMusic()
    {
        if (musicSource.isPlaying)
            musicSource.Stop();
    }
}
