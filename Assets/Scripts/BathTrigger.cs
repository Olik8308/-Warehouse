using UnityEngine;

public class BathTrigger : MonoBehaviour
{
    public GameObject piranha;
    public GameObject dog;
    public Animator bathAnimator;
    public GameManager gameManager;

    [Header("Звуки")]
    public AudioClip eatingSound;
    public AudioClip demonSound;

    [Header("Длительность анимаций")]
    public float eatingDuration = 5f;
    public float demonDuration = 4f;

    private bool piranhaInBath = false;
    private bool bathFinished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (bathFinished) return;

        if (other.transform.IsChildOf(piranha.transform)
            && !piranhaInBath)
        {
            piranhaInBath = true;
            piranha.SetActive(false);

            bathAnimator.Play("Пиранья плавает", 0, 0f);

            GetComponent<AudioSource>().Play();
        }

        if (other.transform.IsChildOf(dog.transform))
        {
            float delay = piranhaInBath
                ? eatingDuration
                : demonDuration;

            if (!gameManager.BeginBathEnding(piranhaInBath, delay))
                return;

            bathFinished = true;
            dog.SetActive(false);

            if (piranhaInBath)
            {
                bathAnimator.Play("Пиранья ест собаку", 0, 0f);

                if (eatingSound != null)
                    GetComponent<AudioSource>().PlayOneShot(eatingSound);
            }
            else
            {
                bathAnimator.Play("Атака рук", 0, 0f);

                if (demonSound != null)
                    GetComponent<AudioSource>().PlayOneShot(demonSound);
            }
        }
    }
}