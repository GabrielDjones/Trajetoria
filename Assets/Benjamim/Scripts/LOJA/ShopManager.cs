using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private Transform deliveryPoint;
    [SerializeField] private GameObject toolPrefab;

    private int toolPrice = 10;

    public void BuyTool()
    {
        if (MoneyManager.Instance.SpendMoney(toolPrice))
        {
            Instantiate(
                toolPrefab,
                deliveryPoint.position,
                Quaternion.identity
            );

            toolPrice += 10;
        }
    }
}