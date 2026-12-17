using UnityEngine;
using System.Collections;

public class KobyakovEnding : MonoBehaviour
{
    public Transform dog;
    public Transform player;
    public GameManager gameManager;

    [Header("Звуки")]
    public AudioClip kobyakovVoice;
    public AudioClip romanticMusic;
    public AudioClip kissSound;

    [Header("Эффекты")]
    public GameObject hearts;

    [Header("Движение")]
    public float moveSpeed = 2f;
    public float stopDistance = 0.6f;
    public float romanticSpeed = 0.7f;
    public float kissDistance = 0.8f;
    public float rotationOffset = 0f;

    [Header("Поцелуй")]
    public float kissMovement = 0.35f;
    public float kissDuration = 1.5f;

    private bool rescued = false;
    private AudioSource audioSource;
    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.rotation;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;
        audioSource.playOnAwake = false;

        if (hearts != null)
            hearts.SetActive(false);
    }

    void Update()
    {
        if (rescued || dog == null) return;
        if (!dog.gameObject.activeInHierarchy) return;

        Vector3 target = dog.position;
        target.y = transform.position.y;

        if (Vector3.Distance(transform.position, target) > stopDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime);
        }
        else
        {
            if (!gameManager.BeginKobyakovEnding())
                return;

            rescued = true;
            dog.gameObject.SetActive(false);

            StartCoroutine(RomanticScene());
        }
    }

    IEnumerator RomanticScene()
    {
        if (kobyakovVoice != null)
        {
            audioSource.PlayOneShot(kobyakovVoice);
            yield return new WaitForSeconds(kobyakovVoice.length);
        }

        if (romanticMusic != null)
        {
            audioSource.clip = romanticMusic;
            audioSource.loop = true;
            audioSource.Play();
        }

        if (hearts != null)
            hearts.SetActive(true);

        while (true)
        {
            Vector3 target = player.position;
            target.y = transform.position.y;

            Vector3 direction = target - transform.position;

            if (direction.sqrMagnitude > 0.001f)
            {
                float angle = Mathf.Atan2(direction.x, direction.z)
                    * Mathf.Rad2Deg + rotationOffset;

                Quaternion rotation =
                    Quaternion.AngleAxis(angle, Vector3.up)
                    * initialRotation;

                transform.rotation = Quaternion.Slerp(
                    transform.rotation, rotation,
                    Time.deltaTime * 4f);
            }

            if (direction.magnitude <= kissDistance)
                break;

            transform.position = Vector3.MoveTowards(
                transform.position, target,
                romanticSpeed * Time.deltaTime);

            yield return null;
        }

        yield return new WaitForSeconds(1f);

        // Приближение для поцелуя
        Vector3 start = transform.position;

        Vector3 directionToPlayer = player.position - start;
        directionToPlayer.y = 0f;

        Vector3 end = start +
            directionToPlayer.normalized *
            Mathf.Min(kissMovement,
                Mathf.Max(0f, directionToPlayer.magnitude - 0.3f));

        float elapsed = 0f;

        while (elapsed < kissDuration)
        {
            elapsed += Time.deltaTime;

            transform.position = Vector3.Lerp(
                start, end, Mathf.Clamp01(elapsed / kissDuration));

            yield return null;
        }

        // Чмок
        audioSource.Stop();
        audioSource.loop = false;

        if (kissSound != null)
        {
            audioSource.PlayOneShot(kissSound);
            yield return new WaitForSeconds(kissSound.length);
        }

        gameManager.KobyakovEnding();
    }
}