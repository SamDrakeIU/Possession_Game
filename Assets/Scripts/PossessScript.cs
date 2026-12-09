using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.Cinemachine;
using Unity.Hierarchy;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PossessScript : MonoBehaviour
{
    public TextMeshProUGUI possessPrompt;
    public TextMeshProUGUI depossessPrompt;
    
    public ParticleSystem poof;

    private CharacterController controller;
    private HashSet<GameObject> possessableObjects;

    private String possessedName;
    private int possessableIndex;
    private GameObject possessedObject;
    public bool possessing;

    private Vector3 positionDiff;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        possessing = false;
        possessableIndex = 0;
        possessPrompt.enabled = false;
        depossessPrompt.enabled = false;
        possessableObjects = new HashSet<GameObject>();
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current != null && 
            Mouse.current.scroll.IsActuated() && 
            possessableObjects.Count > 1)
        {
            int i = Input.GetAxis("Mouse ScrollWheel") > 0f ? 1 : -1;
            SwitchPossessedObject(i);
        }
        
        
        if (Keyboard.current != null && 
            Keyboard.current.eKey.wasPressedThisFrame && 
            possessableObjects.Count > 0)
        {
            poof.Play();
            if(!possessing)
            {
                Possess();
            } else
            {
                Depossess();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(possessing) return;
        if(other.CompareTag("Possessable"))
        {
            possessableObjects.Add(other.gameObject);
            if(!possessing)
            {
                possessPrompt.enabled = true;
                SetPossessedName(other.gameObject);
                possessPrompt.text = "Press E to Possess " + possessedName;
                depossessPrompt.text = "Press E to Depossess" + possessedName;
                possessedObject = possessableObjects.ElementAt(0);
            }
        }
    }

    void OnTriggerExit(Collider possessable)
    {
        if(possessing) return;
        if(possessable.CompareTag("Possessable"))
        {
            if(possessableObjects.Remove(possessable.gameObject))
            {
                Console.WriteLine("Object Removed from list");
                Console.WriteLine("Possessable objects = " + possessableObjects.Count);
            }
            
            if(possessableObjects.Count == 0)
            {
                possessPrompt.enabled = false;
            }
            else
            {
                SwitchPossessedObject(0);
            }
        }
    }

    private void DisableRenderers()
    {
        foreach(Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.enabled = false; 
        }
    }
    
    private void EnableRenderers()
    {
        foreach(Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.enabled = true;
        }
    }

    private void SwitchPossessedObject(int i)
    {
        possessableIndex = (possessableIndex + i) % possessableObjects.Count;
        possessedObject = possessableObjects.ElementAt(possessableIndex);
        SetPossessedName(possessedObject);
        possessPrompt.text = "Press E to Possess " + possessedName;
    }

    private void SetPossessedName(GameObject possessable)
    {
        possessedName = Variables.Object(possessable).Get<string>("Name");
    }

    private void Possess()
    {
        Vector3 snapTo = possessedObject.transform.position;
        positionDiff = transform.position - snapTo;
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach(Collider collider in colliders)
        {
            if(collider is CharacterController) continue;
            collider.enabled = false;
        }
        transform.position = snapTo;
        possessPrompt.enabled = false;
        depossessPrompt.enabled = true;
        DisableRenderers();
        possessing = true;
        possessedObject.transform.SetParent(this.transform);
        possessedObject.GetComponent<Rigidbody>().isKinematic = true;
        possessedObject.layer = LayerMask.NameToLayer("Ghost");
    }
    private void Depossess()
    {
        possessPrompt.enabled = true;
        depossessPrompt.enabled = false;
        EnableRenderers();
        possessing = false;
        possessedObject.transform.SetParent(null);
        possessedObject.GetComponent<Rigidbody>().isKinematic = false;
        transform.position += positionDiff;
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach(Collider collider in colliders)
        {
            collider.enabled = true;
        }
        possessedObject.layer = LayerMask.NameToLayer("Default");
    }
    private void ResizeController(GameObject possessed)
    {
        Collider[] colliders = possessed.GetComponentsInChildren<Collider>();
        
        Bounds possessedBounds = new Bounds();
        bool hasBounds = false;

        foreach (Collider collider in colliders)
        {
            if(!collider.enabled || collider.isTrigger) continue;

            if(!hasBounds)
            {
                possessedBounds = collider.bounds;
                hasBounds = true;
            }
            else
            {
                possessedBounds.Encapsulate(collider.bounds);
            }
        }
        if (!hasBounds) return;

        controller
    }
}
