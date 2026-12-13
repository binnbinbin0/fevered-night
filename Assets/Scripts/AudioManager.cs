using UnityEngine;

public enum SFX
{
    STATUE_HIT,
    ENEMY_HIT,
    SWORD
}

public class AudioManager : MonoBehaviour
{

    public static AudioManager Instance { get; private set; }
    private AudioSource source;
    [SerializeField] AudioSource source2;

    [SerializeField] AudioClip bgm1;
    [SerializeField] AudioClip bgm2;

    private void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();

        source2.clip = bgm1;

    }

    [SerializeField] AudioClip statue;
    [SerializeField] AudioClip enemy;
    [SerializeField] AudioClip sword;

    

    public void PlaySFX(SFX sfx)
    {
        switch (sfx)
        {
            case SFX.STATUE_HIT:
                Play(statue);
                break;


            case SFX.ENEMY_HIT:
                Play(enemy);
                break;

            case SFX.SWORD:
                Play(sword);
                break;
        }
    }

    private void Play(AudioClip clip)
    {
        source.PlayOneShot(clip);

    }

    public void OnFever()
    {
        source2.clip = bgm2;
        source2.Play();
    }

    public void UnFever()
    {
        source2.clip = bgm1;
        source2.Play();
    }

}
