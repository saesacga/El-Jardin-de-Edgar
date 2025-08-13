using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
using Fungus;
using Cinemachine;


public class Controller : MonoBehaviour
{
    [HideInInspector]public Vector2 followspot;
    [HideInInspector]public float speed;
    private SpriteRenderer spriterenderer;

    private Vector2 stuckdistancecheck;

    public bool indialog;
    public bool cutsceneinprogress;

    private Verb verb;
    private CarachterAnimation carachter;
    private CineMachineConfig cinemachineconfig;


    [HideInInspector]public Vector2 actualposition;
    [HideInInspector]public double followspotX;
    [HideInInspector]public double followspotY;
    [HideInInspector]public double actualposX;
    [HideInInspector]public double actualposY;
    
    void Start()
    {
        followspot = transform.position;
        spriterenderer = GetComponent<SpriteRenderer>();
        verb = FindObjectOfType<Verb>();
        carachter = FindObjectOfType<CarachterAnimation>();
        cinemachineconfig = FindObjectOfType<CineMachineConfig>();
    }
    void Update()
    {
        if (indialog != true)
        {
            var mouseposition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (Input.GetMouseButtonDown(0))
            {
                followspot = new Vector2(mouseposition.x, mouseposition.y);
            }
            transform.position = followspot;
        }

        actualposition = new Vector2(transform.position.x, transform.position.y);

        followspotX = Math.Round(followspot.x, 1);
        followspotY = Math.Round(followspot.y, 1);
        actualposX = Math.Round(actualposition.x, 1);
        actualposY = Math.Round(actualposition.y, 1);
    }
    
    public void ExitDialog()
    {
        SetMouseCursor.ResetMouseCursor();
        indialog = false;
        cutsceneinprogress = false;
        
        verb.verb = Verb.Action.Walk;
        verb.UpdateVerbTextBox(null);
        verb.gameObject.SetActive(true);
    }
    
    public void EnterDialog()
    {
        indialog = true;
        cutsceneinprogress = true;
        
        verb.verb = Verb.Action.Walk;
        verb.UpdateVerbTextBox(null);
        verb.gameObject.SetActive(false);
    }
    
    public void SetPosition(Vector2 MoveTo, float Angle, float Wait)
    {
        followspot = MoveTo;
        transform.position = MoveTo;
        carachter.transform.position = MoveTo;
        carachter.anim.SetFloat("distance", 0f);
        StartCoroutine(WaitSeconds(Angle,Wait));
        cinemachineconfig.cinemachine.enabled = true;
    }
    IEnumerator WaitSeconds(float Angle, float Wait)
    {
        yield return new WaitForSeconds(Wait);
        carachter.anim.SetFloat("angle", Angle);
    }

    public void PlayerStayStill()
    {
        indialog = true;
        cutsceneinprogress = true;
    }
}
