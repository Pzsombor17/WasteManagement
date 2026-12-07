namespace WasteManagement;

public class WasteDelivery
{
    private const int FreeLimitKg = 50;
    private const int MaxWeightKg = 200;

    private string _householdId;
    private WasteType _type;
    private int _weightKg;

    public string HouseholdId
    {
        get { return _householdId; }
        set { _householdId = value; }
    }

    public WasteType Type
    {
        get { return _type; }
        set { _type = value; }
    }

    public int WeightKg
    {
        get { return _weightKg; }
        set { _weightKg = value; }
    }

    public WasteDelivery(string householdId, WasteType type, int weightKg)
    {
        HouseholdId = householdId;
        Type = type;
        WeightKg = weightKg;
    }

    public bool IsValid()
    {
        return !string.IsNullOrEmpty(HouseholdId) && WeightKg >= 1 && WeightKg <= MaxWeightKg;
    }

    public int PricePerKg()
    {
        switch (Type)
        {
            case WasteType.Paper:
                return 20;
            case WasteType.Plastic:
                return 30;
            case WasteType.Glass:
                return 25;
            case WasteType.Metal:
                return 40;
            case WasteType.Electronic:
                return 0;
            default:
                return 0;
        }
    }

    public int CalculateFee()
    {
        if (WeightKg <= FreeLimitKg)
        {
            return 0;
        }
        return (WeightKg - FreeLimitKg) * PricePerKg();
    }
}
