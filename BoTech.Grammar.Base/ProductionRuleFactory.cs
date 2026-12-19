using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar
{
    public static class ProductionRuleFactory
    {
        private static List<ProductionRule> _registeredProductionRules = new List<ProductionRule>();

        public static ProductionRule Create(string name)
        {
            ProductionRule production = new ProductionRule()
            {
                Name = name
            };
            _registeredProductionRules.Add(production);
            return production;
        }

        public static ProductionRule GetProductionRuleByName(string name)
        {
           return _registeredProductionRules.First(p => p.Name.Equals(name));
        }
    }
}
