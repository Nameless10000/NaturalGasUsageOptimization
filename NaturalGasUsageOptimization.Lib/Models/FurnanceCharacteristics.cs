using System.ComponentModel;

namespace NaturalGasUsageOptimization.Lib.Models;

public class FurnanceCharacteristics
{
    // ========= Газ =========
    [DisplayName("Расход природного газа в базовом периоде, м3/ч")]
    public double NaturalGasUsage { get; set; }
    
    [DisplayName("Минимально допустимый расход природного газа, м3/ч")]
    public double MinGasUsage { get; set; }
    
    [DisplayName("Максимально допустимый расход природного газа, м3/ч")]
    public double MaxGasUsage { get; set; }
    
    // ========= Кокс =========
    
    [DisplayName("Расход кокса в базовом периоде, т/ч")]
    public double KoksUsage { get; set; }
    
    [DisplayName("Эквивалент замены кокса в базовом периоде, кг кокса /(м3 ПГ)")]
    public double KoksReplacementCoeff { get; set; }
    
    // ========= Чугун =========
    
    [DisplayName("Производительность по чугуну в базовом периоде, т/ч")]
    public double CastIronProductivity { get; set; }
    
    // ========= Температура горения =========
    
    [DisplayName("Теоретическая температура горения в базовом периоде, °C")]
    public double TheorBurningTemperature { get; set; }
    
    [DisplayName("Минимально допустимая теоретическая температура горения, °C")]
    public double MinTheorBurningTemperature { get; set; }
    
    [DisplayName("Максимально допустимая теоретическая температура горения, °C")]
    public double MaxTheorBurningTemperature { get; set; }
    
    // ========= Коэффициенты =========
    
    [DisplayName("Изменение производства чугуна при изменении ПГ, т чуг/(м3 ПГ)")]
    public double CastIronChangeByGasChange { get; set; }
    
    [DisplayName("Изменение производства чугуна при увеличении расхода кокса, т чуг/(кг кокса)")]
    public double CastIronChangeByKoksChange { get; set; }
    
    [DisplayName("Изменение температуры горения при увеличении расхода ПГ на 1 м3/ч")]
    public double BurningTempChangeByGasUsageChange { get; set; }
}
