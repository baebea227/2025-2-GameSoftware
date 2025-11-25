using UnityEngine;

public class BloodStainFade : MonoBehaviour
{
    public float lifeTime = 20f;
    public float fadeDuration = 3f;

    private SpriteRenderer sr;
    private float timer;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer > lifeTime)
        {
            float t = (timer - lifeTime) / fadeDuration;
            float alpha = Mathf.Lerp(1f, 0f, t);
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);

            if (alpha <= 0f)
                Destroy(gameObject);
        }
    }
}
