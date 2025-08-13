using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Fungus;

public class Target : MonoBehaviour

{
    public Vector2 followspot;
    [HideInInspector]public float speed;
    //public float perspectivescale;
    //public float perspectiveratio;

    private NavMeshAgent agent;
    [HideInInspector]public Animator anim;
    private SpriteRenderer spriterenderer;

    private Vector2 stuckdistancecheck;

    [HideInInspector]public bool indialog;
    [HideInInspector]public bool cutsceneinprogress;

    private Verb verb;

    //public Texture2D cursordialog;
    //public Vector2 hotspotdialogcursor;
    [HideInInspector]public Vector2 actualposition;
    [HideInInspector]public double followspotX;
    [HideInInspector]public double followspotY;
    [HideInInspector]public double actualposX;
    [HideInInspector]public double actualposY;
    
    void Start()
    {
        followspot = transform.position;
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        anim = GetComponent<Animator>();
        spriterenderer = GetComponent<SpriteRenderer>();
        verb = FindObjectOfType<Verb>();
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
            agent.SetDestination(new Vector3(followspot.x, followspot.y, transform.position.z));
            UpdateAnimation(); 
        }
        //AdjustPerspective();
        
        actualposition = new Vector2(transform.position.x, transform.position.y);

        followspotX = Math.Round(followspot.x, 1);
        followspotY = Math.Round(followspot.y, 1);
        actualposX = Math.Round(actualposition.x, 1);
        actualposY = Math.Round(actualposition.y, 1);
    }

    public void UpdateAnimation()
    {
        float distance = Vector2.Distance(transform.position, followspot);
        if (Vector2.Distance(stuckdistancecheck, transform.position) == 0)
        {
            anim.SetFloat("distance", 0f);
            return;
        }
        anim.SetFloat("distance", distance);
        if (distance > 0.01)
        {
            Vector3 direction = transform.position - new Vector3(followspot.x, followspot.y, transform.position.z);
            //float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
            if (Math.Round(transform.position.x, 4) == Math.Round(actualposition.x, 4) && Math.Round(transform.position.y, 4) > Math.Round(actualposition.y, 4))
            {
                anim.SetFloat("angle", -180);
            }
            else if (Math.Round(transform.position.x, 4) > Math.Round(actualposition.x, 4) && Math.Round(transform.position.y, 4) > Math.Round(actualposition.y, 4))
            {
                anim.SetFloat("angle", -135);
            }
            else if (Math.Round(transform.position.x, 4) > Math.Round(actualposition.x, 4) && Math.Round(transform.position.y, 4) == Math.Round(actualposition.y, 4))
            {
                anim.SetFloat("angle", -90);
            }
            else if (Math.Round(transform.position.x, 4) > Math.Round(actualposition.x, 4) && Math.Round(transform.position.y, 4) < Math.Round(actualposition.y, 4))
            {
                anim.SetFloat("angle", -45);
            }
            else if (Math.Round(transform.position.x, 4) == Math.Round(actualposition.x, 4) && Math.Round(transform.position.y, 4) < Math.Round(actualposition.y, 4))
            {
                anim.SetFloat("angle", 0);
            }
            else if (Math.Round(transform.position.x, 4) < Math.Round(actualposition.x, 4) && Math.Round(transform.position.y, 4) < Math.Round(actualposition.y, 4))
            {
                anim.SetFloat("angle", 45);
            }
            else if (Math.Round(transform.position.x, 4) < Math.Round(actualposition.x, 4) && Math.Round(transform.position.y, 4) == Math.Round(actualposition.y, 4))
            {
                anim.SetFloat("angle", 90);
            }
            else if (Math.Round(transform.position.x, 4) < Math.Round(actualposition.x, 4) && Math.Round(transform.position.y, 4) > Math.Round(actualposition.y, 4))
            {
                anim.SetFloat("angle", 135);
            }
            stuckdistancecheck = transform.position;
        }
        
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

    /*private void AdjustPerspective()
    {
        Vector3 scale = transform.localScale;
        scale.x = perspectivescale * (perspectiveratio - transform.position.y);
        scale.y = perspectivescale * (perspectiveratio - transform.position.y);
        transform.localScale = scale;
    }*/
}
