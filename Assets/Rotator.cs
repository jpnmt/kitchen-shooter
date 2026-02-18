using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Rotator : MonoBehaviour
{
    public float speed;
    public float forceKnockback = 10f;
    private Rigidbody rb;
    private float timer = 0.0f;
    private int count;
    public Text timerText;
    public Text loseText;
    public Text countText;
    public Text winText;
    private bool Lost = false;
    public Button restartButton;
    public camera cam;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        timer = 30.0f;
        timerText.text = "Time:" + timer.ToString();
        winText.text = "";
        loseText.text = "";
        count = 0;
        countText.text = "";
        restartButton.gameObject.SetActive(false);


    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up * Time.deltaTime * speed);
        timer -= Time.deltaTime;
        if (timer < 0.0f)                   //prevents timer from starting over, when it's done it's done
        {
            timer = 0.0f;
        }
        int seconds = (int)timer % 60;
        timerText.text = "Time: " + seconds.ToString();
        if (timer == 0.0f && !Lost)             //ends the game when timer reaches zero and objective hasnt been met
        {
            loseText.text = "Game Over!";           // ran out of time
            restartButton.gameObject.SetActive(true);
            Lost = true;


        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {

            count++;
            
            Vector3 forceDirection = (transform.position - collision.transform.forward).normalized;
            rb.AddForce(forceDirection * forceKnockback, ForceMode.Impulse);

            rb.angularVelocity = Vector3.zero;

            StartCoroutine(fall());
        }
        
    }

    IEnumerator fall()
    {
        yield return new WaitForSeconds(2f);
        cam.TeapotDestroyed();
        Destroy(gameObject);
    }

    public void OnRestartButtonPress()
     {
         SceneManager.LoadScene("SampleScene"); // restart the game
     }

}
