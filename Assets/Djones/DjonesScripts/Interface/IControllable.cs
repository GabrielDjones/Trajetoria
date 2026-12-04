using UnityEngine;

public interface IControllable
{
    bool IsHeld { get; }

    void PickUp(Transform holdPoint);

    void Drop();

    void ApplyImpact(float impact);
}