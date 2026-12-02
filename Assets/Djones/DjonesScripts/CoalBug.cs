using UnityEngine;

public class CoalBug : MonoBehaviour
{
    [SerializeField] private GameObject coal;
    void Start()
    {
        Instantiate(coal, transform);
    }
}
