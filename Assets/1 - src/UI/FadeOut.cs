using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOut : MonoBehaviour
{
    public float fadeTime = 1f;
    void Update()
    {
        GetComponent<CanvasGroup>().alpha -= Time.deltaTime / fadeTime;

        if (GetComponent<CanvasGroup>().alpha <= 0) Destroy(gameObject);
    }
}
