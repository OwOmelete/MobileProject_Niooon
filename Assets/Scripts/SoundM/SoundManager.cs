using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Serializable]
    public class Sound
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    public static SoundManager Instance { get; private set; }

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Début de partie")]
    [SerializeField] private Sound startTrumpet;
    [SerializeField] private Sound startCrowd;
    [SerializeField] private Sound tournamentMusic;

    [Header("Joueur")]
    [SerializeField] private Sound crowdOoh;
    [SerializeField] private Sound ejection;
    [SerializeField] private Sound crushed;
    [SerializeField] private Sound remount;

    [Header("Foule / manche")]
    [SerializeField] private Sound applause;
    [SerializeField] private Sound nextRound;

    private void Awake()
    {
        Instance = this;
        musicSource.loop = true;
    }

    // Après tous les Awake
    private void Start()
    {
        GameManager.INSTANCE.OnGameStart += HandleGameStart;
        Player.OnDeath += HandleCrushed;
        RoundManager.OnRoundEnd += HandleNextRound;
    }

    private void OnDestroy()
    {
        if (GameManager.INSTANCE != null)
            GameManager.INSTANCE.OnGameStart -= HandleGameStart;
        Player.OnDeath -= HandleCrushed;
        RoundManager.OnRoundEnd -= HandleNextRound;
    }

    // Appelé par la mécanique de chute
    public void PlayEjected()
    {
        PlaySfx(crowdOoh);
        PlaySfx(ejection);
    }

    // Appelé par la mécanique de remontée
    public void PlayRemounted()
    {
        PlaySfx(applause);
        PlaySfx(remount);
    }

    private void HandleGameStart()
    {
        PlaySfx(startTrumpet);
        PlaySfx(startCrowd);
        PlayMusic(tournamentMusic);
    }

    private void HandleCrushed(int playerId)
    {
        PlaySfx(applause);
        PlaySfx(crushed);
    }

    private void HandleNextRound()
    {
        PlaySfx(applause);
        PlaySfx(nextRound);
    }

    private void PlaySfx(Sound sound)
    {
        if (sound.clip != null)
            sfxSource.PlayOneShot(sound.clip, sound.volume);
    }

    private void PlayMusic(Sound sound)
    {
        if (sound.clip == null) return;

        musicSource.clip = sound.clip;
        musicSource.volume = sound.volume;
        musicSource.Play();
    }
}
