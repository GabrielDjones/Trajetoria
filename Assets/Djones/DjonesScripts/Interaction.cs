using UnityEngine;

public class Interaction : MonoBehaviour
{
    [SerializeField] private float _interactionRange = 3f;
    private Camera MainCamera;
    private Iinteractable Target; // Objeto alvo do raycast

    void Start()
    {
        MainCamera = Camera.main;  
    }

    void Update()
    {

       
        if (Physics.Raycast(MainCamera.transform.position, MainCamera.transform.forward, out RaycastHit hit, _interactionRange))
        {
            if (hit.collider.TryGetComponent(out SpawnItem spawner))
            {
                print("encostou no objeto");
                if (Input.GetMouseButtonDown(0))
                {
                    print("interagiu");
                    spawner.Spawn();
                    spawner = null;
                }
            }

            if (hit.collider.TryGetComponent(out Iinteractable interactable))
            {
                if (Target == interactable)
                    return;
                Target = interactable; //sendo outro objeto, ele se torna o novo alvo
                Target.ShowOutline();
            }

            else
            { // caso o raycast acerte algo que não seja interagivel, ele desativa  o ultimo objeto
                Target?.HideOutline();
                Target = null;
            }

          
        }
        else
        { //caso o player não esteja encostando em nada, ele desativa do ultimo objeto
            Target?.HideOutline();
            Target = null;
        }

    }
}
