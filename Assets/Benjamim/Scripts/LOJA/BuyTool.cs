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