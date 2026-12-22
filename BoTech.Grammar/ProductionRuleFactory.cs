using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar
{
    /// <summary>
    /// Creates and retrieves named production rules.
    /// </summary>
    /// <remarks>Production rules created by this factory are retained for subsequent retrieval by
    /// name.</remarks>
    public static class ProductionRuleFactory
    {
        private static List<ProductionRule> _registeredProductionRules = new List<ProductionRule>();
        /// <summary>
        /// Creates and registers a production rule with the specified name.
        /// </summary>
        /// <remarks>The created production rule is added to the registered production rules, see <see cref="_registeredProductionRules"/></remarks>
        /// <param name="name">The name of the production rule.</param>
        /// <returns>The newly created production rule.</returns>
        public static ProductionRule Create(string name)
        {
            ProductionRule production = new ProductionRule()
            {
                Name = name
            };
            _registeredProductionRules.Add(production);
            return production;
        }
        /// <summary>
        /// Gets a registered production rule by name.
        /// </summary>
        /// <remarks>Throws an exception when no production rule matches the specified name.</remarks>
        /// <param name="name">The name of the production rule to retrieve.</param>
        /// <returns>The registered production rule with the specified name.</returns>
        public static ProductionRule GetProductionRuleByName(string name)
        {
           return _registeredProductionRules.First(p => p.Name.Equals(name));
        }
    }
}
