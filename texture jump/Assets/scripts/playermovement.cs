using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class playermovement : MonoBehaviour
{
    Rigidbody2D rig;
    public float speed;
    public float jumpspeed;
    public Transform GroundDetector;
    private bool isjumping = false;
    public LayerMask GroundMask;
    public float GroundRadius;
    public AudioClip collectSound;
    public AudioClip dangerSound;
    public AudioSource sounds;
    public int coinbox;
    public Text coinboxtext;
    public TextMeshProUGUI wintext;
    public float wintextduration;
    public float delaybeforenextlevel;
    private Coroutine speedBoost;
    [Header("Gravity Power")]
    public float baseGravity;
    private Coroutine gravityPowerCo;


    


    private void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
        baseGravity = rig.gravityScale;
    }



    void Start()
    {
        coinboxtext.text="score: " + coinbox;
        wintext.gameObject.SetActive(false);
        baseSpeed = speed;
    }


    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0))
        {
            jump();
        }
    }

    private void FixedUpdate()
    {
        //rig.velocity=new Vector2(speed, rig.velocity.y);
        Vector2 velocity = rig.velocity;
        velocity.x = speed;
        if (isjumping)
        {
            velocity.y = jumpspeed;
            isjumping = false;
        }

        rig.velocity = velocity;
    }

    public void jump()
    {

        if (isGrounded())
            isjumping = true;
    }




    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "danger")
        {
            StartCoroutine(restartlevel());
        }

        else if (collision.gameObject.tag == "coin")
        {
            Destroy(collision.gameObject);
            coinbox++;
            coinboxtext.text = "score: " + coinbox;
            sounds.PlayOneShot(collectSound);
        }

        else if (collision.gameObject.tag == "end")
        {
            //SceneManager.LoadScene(0);
            StartCoroutine(LevelComplete());
        }
    }


    public bool isGrounded()
    {
        Collider2D ground = Physics2D.OverlapCircle(GroundDetector.position, GroundRadius, GroundMask);
        return ground != null;
    }


    IEnumerator LevelComplete()
    {
       
        Time.timeScale = 0f;

       
        wintext.gameObject.SetActive(true);
        wintext.alpha = 0;

       
        for (float i = 0; i < 1; i += Time.unscaledDeltaTime)
        {
            wintext.alpha += Time.unscaledDeltaTime;
            yield return null;
        }

      
        yield return new WaitForSecondsRealtime(2f);

        
        Time.timeScale = 1f;

        SceneManager.LoadScene(2);
    }







    IEnumerator restartlevel()
    {
        sounds.PlayOneShot(dangerSound);
        yield return new WaitForSeconds(0.5f);
        Application.LoadLevel(Application.loadedLevel);
    }

    public float baseSpeed;

    public void BoostSpeed(float newSpeed, float duration)
    {
        if (speedBoost != null)
            StopCoroutine(speedBoost);
        speedBoost = StartCoroutine(speedBoostTimer(newSpeed,  duration));

    }

    IEnumerator speedBoostTimer(float newSpeed, float duration)
    {
        speed = newSpeed;
        yield return new WaitForSeconds(duration);
        speed = baseSpeed;
        speedBoost = null;
    }

    public void GravityPower(float newGravityScale,float gravityduration)
    {
        if (gravityPowerCo != null)
            StopCoroutine(gravityPowerCo);

        gravityPowerCo = StartCoroutine(GravityPowerTimer(newGravityScale, gravityduration));
    }


    private IEnumerator GravityPowerTimer(float newGravityScale, float gravityduration)
    {
        rig.gravityScale = newGravityScale;
        yield return new WaitForSeconds(gravityduration);
        rig.gravityScale = baseGravity;
        gravityPowerCo = null;
    }









}