namespace NaturalGasUsageOptimization.Lib.Models;

public class GasUsageOptimizationInput
{
    public List<FurnanceCharacteristics> Furnances { get; set; } = [];
    
    public PlantCharacteristics Plant { get; set; } = new();
}
