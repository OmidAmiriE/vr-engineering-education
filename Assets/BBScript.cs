using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class BBScript : MonoBehaviour
{
    public SpriteRenderer SR1, SR2, SR3, tabanImg;
    public Transform TF1, TF2,TF3;
    private float timeGlob = .5f;
    public void StartSlideShow()
    {
        SR1.color = new Color(1,1,1, 0);
        TF1.gameObject.SetActive(true);
        StartCoroutine( LightenDarken(true, timeGlob, SR1));
        StartCoroutine(SlowMove(TF1, timeGlob));
    }
    public void Slide2()
    {
        SR2.color = new Color(1, 1, 1, 0);
        TF2.gameObject.SetActive(true);
        StartCoroutine( LightenDarken(false, timeGlob, SR1));
        StartCoroutine( LightenDarken(true, timeGlob, SR2));
        StartCoroutine( SlowMove(TF1, timeGlob));
        StartCoroutine(SlowMove(TF2, timeGlob));
    }
    public void Slide3()
    {
        SR3.color = new Color(1, 1, 1, 0);
        TF3.gameObject.SetActive(true);
        StartCoroutine(LightenDarken(false, timeGlob, SR2));
        StartCoroutine(LightenDarken(true, timeGlob, SR3));
        StartCoroutine(SlowMove(TF2, timeGlob));
        StartCoroutine(SlowMove(TF3, timeGlob));
    }
    public void EndAll()
    {
        StartCoroutine(LightenDarken(false, timeGlob, SR3));
        StartCoroutine(SlowMove(TF3, timeGlob));
    }
    public void ShowTaban()
    {
        tabanImg.gameObject.SetActive(true);
        tabanImg.color = new Color(1, 1, 1, 0);
        StartCoroutine(LightenDarken(true, timeGlob, tabanImg));
    }
    public IEnumerator LightenDarken(bool lighten, float time, SpriteRenderer SR)
    {
        float currTime = 0;
        while (currTime < time) 
        {
            currTime += Time.deltaTime;
            if (lighten)
            {
                SR.color = new Color(1, 1, 1, currTime / time);
            }
            else
            {
                SR.color = new Color(1, 1, 1, (time - currTime) / time);
            }
            yield return null;
        }
        SR.color = new Color(1, 1, 1, 1 * (lighten ? 1: 0));
    }
    public IEnumerator SlowMove(Transform TF, float time)
    {
        float currTime = 0;
        while (currTime < time)
        {
            currTime += Time.deltaTime;
            TF.position -= new Vector3(1, 0, 0) * Time.deltaTime;
            yield return null;
        }
    }
}
