namespace WasteManagement;

public class RecyclingCenter
{
    private const int YearlyLimitKg = 300;

    private List<WasteDelivery> _deliveries;

    public RecyclingCenter()
    {
        _deliveries = new List<WasteDelivery>();
    }

    public int DeliveryCount()
    {
        return _deliveries.Count;
    }

    public bool AddDelivery(WasteDelivery delivery)
    {
        if (!delivery.IsValid())
        {
            return false;
        }
        if (TotalWeight(delivery.HouseholdId) + delivery.WeightKg >= YearlyLimitKg)
        {
            return false;
        }
        _deliveries.Add(delivery);
        return true;
    }

    public int TotalWeight(string householdId)
    {
        return _deliveries.Where(d => d.HouseholdId == householdId).Sum(d => d.WeightKg);
    }

    public int TotalWeightByType(WasteType type)
    {
        return _deliveries.Where(d => d.Type == type).Sum(d => d.WeightKg);
    }

    public int TotalFee(string householdId)
    {
        return _deliveries.Where(d => d.HouseholdId == householdId).Sum(d => d.CalculateFee());
    }

    public WasteDelivery HeaviestDelivery()
    {
        if (_deliveries.Count == 0)
        {
            return null;
        }
        return _deliveries.OrderByDescending(d => d.WeightKg).First();
    }
}
