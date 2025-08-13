using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarachterAnimation : MonoBehaviour
{
    private Vector2 stuckdistancecheck;
    private Vector2 actualposition;

    private Controller controller;
    private Inventory inventory;
    public AudioSource audioSource;
    public float audioSourceVolume;
    public float audioFade;
    [HideInInspector]public Animator anim;
    private float time;

    private void Awake()
    {
        Screen.SetResolution(1920,1080,true);
    }
    void Start()
    {
        controller = FindObjectOfType<Controller>();
        anim = GetComponent<Animator>();
        inventory = FindObjectOfType<Inventory>();
        anim.SetFloat("distance", 0f);
        time = 0f;
        audioSource.enabled = false;
    }
    void Update()
    {
        if (time <= 2f) { time += Time.deltaTime; }
        if (time >= 1f)
        {
            anim.SetFloat("distance", 0f);
            audioSource.enabled = true;
        }
        UpdateAnimation();
        actualposition = transform.position;
        if(inventory.canvasgroup.interactable == true)
        {
            controller.indialog = true;
        }
        if (anim.GetFloat("distance") >= 0.3 && controller.cutsceneinprogress == false)
        {
            audioSource.volume = audioSourceVolume;
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.volume <= 0.1f)
            {
                audioSource.Pause();
            }
            else
            {
                float newVolume = audioSource.volume - (audioFade * Time.deltaTime);  //change audioFade to something else to adjust the rate of the volume dropping
                if (newVolume < 0f)
                {
                    newVolume = 0f;
                }
                audioSource.volume = newVolume;
            }
            //audioSource.Pause();
        }
    }
    public void UpdateAnimation()
    {
        float distance = Vector2.Distance(transform.position, controller.followspot);
        if (Vector2.Distance(stuckdistancecheck, transform.position) == 0)
        {
            //audioSource.Pause();
            anim.SetFloat("distance", 0f);
            return;
        }
        anim.SetFloat("distance", distance);
        if (distance > 0.01)
        {
            //audioSource.Play();
            Vector3 direction = transform.position - new Vector3(controller.followspot.x, controller.followspot.y, transform.position.z);
            if (transform.position.y == actualposition.y && anim.GetFloat("angle") == 45) 
            {
                transform.position = new Vector2(transform.position.x, (transform.position.y - 0.001f));
            }
            else if (transform.position.y == actualposition.y && anim.GetFloat("angle") == -45) 
            {
                transform.position = new Vector2(transform.position.x, (transform.position.y - 0.001f));
            }
            else if (transform.position.y == actualposition.y && anim.GetFloat("angle") == 135) 
            {
                transform.position = new Vector2(transform.position.x, (transform.position.y + 0.001f));
            }
            else if (transform.position.y == actualposition.y && anim.GetFloat("angle") == -135) 
            {
                transform.position = new Vector2(transform.position.x, (transform.position.y + 0.001f));
            }
            if (transform.position.x > actualposition.x && transform.position.y > actualposition.y)
            {
                anim.SetFloat("angle", -135);
            }
            else if (transform.position.x > actualposition.x && transform.position.y < actualposition.y)
            {
                anim.SetFloat("angle", -45);
            }
            else if (transform.position.x < actualposition.x && transform.position.y < actualposition.y)
            {
                anim.SetFloat("angle", 45);
            }
            else if (transform.position.x < actualposition.x && transform.position.y > actualposition.y)
            {
                anim.SetFloat("angle", 135);
            }
            stuckdistancecheck = transform.position;
        }
    }

    public void RootMotionOn()
    {
        anim.applyRootMotion = true;
    }

    public void RootMotionOff()
    {
        anim.applyRootMotion = false;
    }
}
