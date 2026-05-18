using UnityEngine;

public class AirplaneBreak : MonoBehaviour
{
    [Range(0f, 100f)]
    [SerializeField] private float _breakChance = 30f;


    void Start()
    {
        
    }

    void Update()
    {
        float actualRange = Random.Range(0f, 100f);

        if(actualRange > _breakChance)
            return;

        Break();
    }
    private void Break()
    {


    }

}
