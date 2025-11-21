using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Splash : MonoBehaviour
{
    bool maxed = false;
    bool coRoutine = false;
    bool decrement = false;
    private void Start()
    {
        transform.parent.GetComponent<CanvasGroup>().alpha = 1;
    }

    void Update()
    {
        if (!maxed)
        { 
            GetComponent<CanvasGroup>().alpha += Time.deltaTime / 2;
        }
        if (GetComponent<CanvasGroup>().alpha >= 1) maxed = true;
        if (maxed && !coRoutine)
        {
            StartCoroutine(Hide());
            coRoutine = true;
        }

        if(decrement) GetComponent<CanvasGroup>().alpha -= Time.deltaTime * 4;

        if(GetComponent<CanvasGroup>().alpha <= 0 && decrement)
        {
            Destroy(transform.parent.gameObject);
        }
    }

    private IEnumerator Hide()
    {
        yield return new WaitForSeconds(2);
        decrement = true;
    }
}
