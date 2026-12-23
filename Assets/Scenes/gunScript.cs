using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class gunScript : MonoBehaviour
{
    public Rigidbody xrorig;
    public float multiplier;
    public Transform ballsParent;
    public Transform barrel;
    private List<GameObject> balls = new List<GameObject>();
    private List<Rigidbody> ballsRB = new List<Rigidbody>();
    private void Start()
    {
        foreach(Transform ball in ballsParent)
        {
            balls.Add(ball.gameObject);
            ballsRB.Add(ball.GetComponent<Rigidbody>());
        }
    }
    private void Update()
    {
    }
    public void Shoot()
    {
        for (int i = 0; i < balls.Count; i++)
        {
            if (balls[i].activeSelf)
            {
                continue;
            }
            balls[i].gameObject.SetActive(true);
            ballsRB[i].position = barrel.position;
            ballsRB[i].velocity = Vector3.zero;
            ballsRB[i].angularVelocity = Vector3.zero;
            ballsRB[i].velocity += xrorig.velocity;
            ballsRB[i].AddForce(transform.forward * multiplier, ForceMode.VelocityChange);
            StartCoroutine(TurnOffBullet(i));

            return;
        }
    }
    public IEnumerator TurnOffBullet(int num) 
    {
        yield return new WaitForSeconds(10);
        ballsRB[num].velocity = Vector3.zero;
        ballsRB[num].angularVelocity = Vector3.zero;
        ballsRB[num].position = Vector3.zero;
        balls[num].gameObject.SetActive(false);
        
    }
}
