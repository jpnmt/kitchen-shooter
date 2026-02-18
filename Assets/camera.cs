using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class camera : MonoBehaviour
{
    public Rigidbody projectile;
    public Transform shotPos;
    public float shotForce = 1000f;
    public float moveSpeed = 10f;
  

    public float minX;
    public float maxX;
    public float minY;
    public float maxY;
    
    public Text winText;
    public Button restartButton;

    private int teapotsDestroyed;
    
    // Start is called before the first frame update
    void Start()
    {
        teapotsDestroyed = 0;
        winText.text = "";
        restartButton.gameObject.SetActive(false);
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
          
            Rigidbody shot = Instantiate(projectile, shotPos.position, shotPos.rotation) as Rigidbody;
            shot.AddForce(shotPos.forward * shotForce);
           


        }
    }
    // Update is called once per frame
    void FixedUpdate()

    {
       
        float h = Input.GetAxis("Horizontal") * Time.deltaTime * moveSpeed;
        float v = Input.GetAxis("Vertical") * Time.deltaTime * moveSpeed;

        transform.Translate(new Vector3(h, v, 0));

        Vector3 newPosition = transform.position;
    
        newPosition.x += h;
        newPosition.y += v;
   
        
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);

       
        transform.position = newPosition;

        

    }
    public void TeapotDestroyed()
    {
        teapotsDestroyed++;
        if (teapotsDestroyed >= 10)
        {
            winText.text = "You win!";
            restartButton.gameObject.SetActive(true);
        }
    }
}
