using NaturalGasUsageOptimization.Lib.Models;
using Google.OrTools.LinearSolver;

namespace NaturalGasUsageOptimization.Lib;

public class GasUsageSolver
{
    internal record FurnanceIntermediateCalculation(double GasUsage, double KoksUsage, double CastIronProductivity, double BurningTemp, double Profit);
    
    public List<double>? CalcOfferedGasUsages(GasUsageOptimizationInput model)
    {
        var solver = Solver.CreateSolver("GLOP");
        if (solver == null)
        {
            return null;
        }

        var gasUsages = new Variable[model.Furnances.Count];
        for (var i = 0; i < model.Furnances.Count; i++)
        {
            gasUsages[i] = solver.MakeNumVar(0, double.PositiveInfinity, $"gasUsages[{i}]");
        }

        var iter = 0;

        LinearExpr totalKoksUsage = new LinearExpr();
        LinearExpr totalCastIronProductivity = new LinearExpr();
        LinearExpr totalProfit = new LinearExpr();
        model.Furnances
            .ForEach((x) =>
            {
                var koksUsage = x.KoksUsage + 0.001 * (x.NaturalGasUsage - gasUsages[iter]) * x.KoksReplacementCoeff;
                totalKoksUsage += koksUsage;
                
                var castIronProductivity = (gasUsages[iter] - x.NaturalGasUsage) * x.CastIronChangeByGasChange -
                                           x.KoksReplacementCoeff * (gasUsages[iter] - x.NaturalGasUsage) *
                                           x.CastIronChangeByKoksChange +
                                           x.CastIronProductivity;
                totalCastIronProductivity += castIronProductivity;

                solver.Add(gasUsages[iter] <= x.MaxGasUsage);
                solver.Add(gasUsages[iter] >= x.MinGasUsage);
                
                var burningTemp = (gasUsages[iter] - x.NaturalGasUsage) * x.BurningTempChangeByGasUsageChange +
                                  x.TheorBurningTemperature;

                solver.Add(burningTemp <= x.MaxTheorBurningTemperature);
                solver.Add(burningTemp >= x.MinTheorBurningTemperature);
                
                var profit = (x.KoksReplacementCoeff * model.Plant.KoksPrice - model.Plant.GasPrice) * gasUsages[iter];
                totalProfit += profit;
                
                iter++;
            });

        solver.Add(gasUsages.Sum() <= model.Plant.MaxGasAmount);
        solver.Add(totalKoksUsage <= model.Plant.MaxKoksAmount);
        solver.Add(totalCastIronProductivity >= model.Plant.MinCastIronProductivity);
        
        solver.Maximize(totalProfit);

        var status = solver.Solve();
        if (status != Solver.ResultStatus.OPTIMAL && status != Solver.ResultStatus.FEASIBLE)
        {
            return null;
        }
        
        var solutionValues = gasUsages.Select(x => x.SolutionValue()).ToList();
        return solutionValues;
    }
}
