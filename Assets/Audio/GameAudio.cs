using UnityEngine;
using UnityEngine.Serialization;

public sealed class GameAudio : MonoBehaviour
{
    private static GameAudio instance;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectsSource;

    [SerializeField] private AudioClip playerShot;
    [SerializeField] private AudioClip coinPickup;
    [FormerlySerializedAs("playClick")]
    [SerializeField] private AudioClip menuClick;
    [SerializeField] private AudioClip purchase;
    [SerializeField] private AudioClip purchaseDenied;
    [SerializeField] private AudioClip equipToggle;
    [SerializeField] private AudioSource damageSource;
    [SerializeField] private AudioClip enemyDestroyed;

    public static void PlayEnemyDestroyed() =>
        instance?.PlayEffect(instance.enemyDestroyed);

    public static void StartDamageLoop()
    {
        if (instance != null && instance.damageSource != null)
            instance.damageSource.Play();
    }

    public static void StopDamageLoop()
    {
        if (instance != null && instance.damageSource != null)
            instance.damageSource.Stop();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        musicSource.Play();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public static void PlayPlayerShot() => instance?.PlayEffect(instance.playerShot);
    public static void PlayCoinPickup() => instance?.PlayEffect(instance.coinPickup);
    public static void PlayMenuClick() => instance?.PlayEffect(instance.menuClick);
    public static void PlayPurchase() => instance?.PlayEffect(instance.purchase);
    public static void PlayPurchaseDenied() => instance?.PlayEffect(instance.purchaseDenied);
    public static void PlayEquipToggle() => instance?.PlayEffect(instance.equipToggle);

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null)
            effectsSource.PlayOneShot(clip);
    }
}