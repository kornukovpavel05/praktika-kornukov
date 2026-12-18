using UnityEngine;

/// <summary>
/// Одноразовый звук по клавише: AudioSource.PlayOneShot(clip).
/// Вешается на объект со звуком (или на пустой «SfxManager»).
/// </summary>
public class SfxKey : MonoBehaviour
{
    public AudioClip clip;        // какой звук играть
    public KeyCode key = KeyCode.F;
    public float volume = 1f;

    void Update()
    {
        if (Input.GetKeyDown(key))
        {
            if (clip) AudioSource.PlayClipAtPoint(clip, transform.position, volume);
        }
    }
}
