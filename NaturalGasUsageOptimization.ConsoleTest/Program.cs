using NaturalGasUsageOptimization.Lib;
using NaturalGasUsageOptimization.Lib.Models;

namespace NaturalGasUsageOptimization.ConsoleTest;

class Program
{
    static void Main(string[] args)
    {
        var solver = new GasUsageSolver();

        var model = new GasUsageOptimizationInput
        {
            Furnances = new List<FurnanceCharacteristics>
            {
                new()
                {
                    NaturalGasUsage = 15_000,
                    MinGasUsage = 10_000,
                    MaxGasUsage = 20_000,
                    
                    KoksUsage = 64.25,
                    KoksReplacementCoeff = 0.59,
                    
                    CastIronProductivity = 146.4,
                    
                    TheorBurningTemperature = 1938,
                    MinTheorBurningTemperature = 1900,
                    MaxTheorBurningTemperature = 2100,
                    
                    CastIronChangeByGasChange = -0.0007295,
                    CastIronChangeByKoksChange = -0.00297,
                    BurningTempChangeByGasUsageChange = -0.0265,
                },
                new()
                {
                    NaturalGasUsage = 17_000,
                    MinGasUsage = 10_000,
                    MaxGasUsage = 20_000,
                    
                    KoksUsage = 66.76,
                    KoksReplacementCoeff = 0.53,
                    
                    CastIronProductivity = 136.4,
                    
                    TheorBurningTemperature = 1_959,
                    MinTheorBurningTemperature = 1_900,
                    MaxTheorBurningTemperature = 2_100,
                    
                    CastIronChangeByGasChange = -0.0006695,
                    CastIronChangeByKoksChange = -0.00297,
                    BurningTempChangeByGasUsageChange = -0.0356,
                },
                new()
                {
                    NaturalGasUsage = 11_000,
                    MinGasUsage = 10_000,
                    MaxGasUsage = 20_000,
                    
                    KoksUsage = 56.08,
                    KoksReplacementCoeff = 0.85,
                    
                    CastIronProductivity = 134.3,
                    
                    TheorBurningTemperature = 2091,
                    MinTheorBurningTemperature = 1900,
                    MaxTheorBurningTemperature = 2100,
                    
                    CastIronChangeByGasChange = 0.0,
                    CastIronChangeByKoksChange = -0.002928,
                    BurningTempChangeByGasUsageChange = -0.038,
                },
                new()
                {
                    NaturalGasUsage = 13_000,
                    MinGasUsage = 10_000,
                    MaxGasUsage = 20_000,
                    
                    KoksUsage = 49.78,
                    KoksReplacementCoeff = 0.59,
                    
                    CastIronProductivity = 122.2,
                    
                    TheorBurningTemperature = 1990,
                    MinTheorBurningTemperature = 1900,
                    MaxTheorBurningTemperature = 2100,
                    
                    CastIronChangeByGasChange = -0.00072373,
                    CastIronChangeByKoksChange = -0.002897,
                    BurningTempChangeByGasUsageChange = -0.0334,
                },
                new()
                {
                    NaturalGasUsage = 12_000,
                    MinGasUsage = 10_000,
                    MaxGasUsage = 20_000,
                    
                    KoksUsage = 62.92,
                    KoksReplacementCoeff = 0.75,
                    
                    CastIronProductivity = 138.2,
                    
                    TheorBurningTemperature = 1997,
                    MinTheorBurningTemperature = 1900,
                    MaxTheorBurningTemperature = 2100,
                    
                    CastIronChangeByGasChange = -0.0007724,
                    CastIronChangeByKoksChange = -0.00297,
                    BurningTempChangeByGasUsageChange = -0.02984,
                },
                new()
                {
                    NaturalGasUsage = 15_000,
                    MinGasUsage = 10_000,
                    MaxGasUsage = 20_000,
                    
                    KoksUsage = 60.02,
                    KoksReplacementCoeff = 0.79,
                    
                    CastIronProductivity = 138.8,
                    
                    TheorBurningTemperature = 1925,
                    MinTheorBurningTemperature = 1900,
                    MaxTheorBurningTemperature = 2100,
                    
                    CastIronChangeByGasChange = -0.0006872,
                    CastIronChangeByKoksChange = -0.00297,
                    BurningTempChangeByGasUsageChange = -0.0314,
                },
            },
            Plant = new PlantCharacteristics()
            {
                KoksPrice = 1.8,
                GasPrice = 0.6,
                MaxGasAmount = 95000,
                MaxKoksAmount = 400,
                MinCastIronProductivity = 800
            }
        };

        var result = solver.CalcOfferedGasUsages(model);
    }
}