using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIAnimations : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Animation anim;

    private void Start()
    {
        anim = GetComponent<Animation>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        anim.clip = anim.GetClip("Grow");
        anim.Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        anim.clip = anim.GetClip("Small");
        anim.Play();
    }
}
