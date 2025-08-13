using System;
using UnityEngine;
using Cinemachine;

public class CineMachineConfig : MonoBehaviour
{
    [HideInInspector]public CinemachineVirtualCamera cinemachine;

    private void Start()
    {
        cinemachine = GetComponent<CinemachineVirtualCamera>();
        cinemachine.enabled = false;
    }

    public void EnableVCAM()
    {
        cinemachine.enabled = true;
    }
}
