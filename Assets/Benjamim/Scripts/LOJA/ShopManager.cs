using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private GameObject toolPrefab;
    [SerializeField] private GameObject coalPrefab;
    [SerializeField] private Transform deliveryPoint;

    private int toolPrice = 10;
    private int coalPrice = 30;

    public void BuyTool()
    {
        if (MoneyManager.Instance.SpendMoney(toolPrice))
        {
            Instantiate(toolPrefab, deliveryPoint.position, Quaternion.identity);
            toolPrice += 10;
        }
    }

    public void BuyCoal()
    {
        if (MoneyManager.Instance.SpendMoney(coalPrice))
        {
            Instantiate(coalPrefab, deliveryPoint.position, Quaternion.identity);
        }
    }
}