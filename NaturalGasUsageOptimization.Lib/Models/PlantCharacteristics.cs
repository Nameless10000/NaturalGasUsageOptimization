using System.ComponentModel;

namespace NaturalGasUsageOptimization.Lib.Models;

public class PlantCharacteristics
{
    [DisplayName("Стоимость кокса, руб/(кг кокса)")]
    public double KoksPrice { get; set; }
    
    [DisplayName("Стоимость природного газа, руб/(м3 ПГ)")]
    public double GasPrice { get; set; }
    
    [DisplayName("Запасы кокса по цеху, т/ч")]
    public double MaxKoksAmount { get; set; }
    
    [DisplayName("Резерв по расходу природного газа в целом по цеху, м3/ч")]
    public double MaxGasAmount { get; set; }
    
    [DisplayName("Требуемое производство чугуна в цехе, т/ч")]
    public double MinCastIronProductivity { get; set; }
}
