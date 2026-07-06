using System.Collections;
using UnityEngine;

public class TrapSequence : MonoBehaviour
{
    public SpriteRenderer sr;

    public Sprite trap3;
    public Sprite trap4;
    public Sprite trap5;
    public Sprite trap6;
    public Sprite trap1;

    private bool hasPlayed = false;   // NGĂN LẶP LẠI
    private Trap1_KillPlayer trapKill;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        trapKill = GetComponent<Trap1_KillPlayer>();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (!hasPlayed && col.CompareTag("Player"))
        {
            hasPlayed = true;
            StartCoroutine(PlaySequence());
        }
    }

    IEnumerator PlaySequence()
    {
        sr.sprite = trap3;
        yield return new WaitForSeconds(0.1f);

        sr.sprite = trap4;
        yield return new WaitForSeconds(0.1f);

        sr.sprite = trap5;
        yield return new WaitForSeconds(0.1f);

        sr.sprite = trap6;
        yield return new WaitForSeconds(0.1f);

        sr.sprite = trap1;  // trạng thái bẫy bật

        trapKill.ActivateTrap1(); // bật trap gây sát thương
    }
}
