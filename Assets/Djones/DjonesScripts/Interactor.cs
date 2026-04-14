using System.Collections.Generic;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    public float distanciaInteracao = 2f;

    private Camera cam;

    [SerializeField] private List<string> _interactable = new List<string> { };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {


        }
    }
}
