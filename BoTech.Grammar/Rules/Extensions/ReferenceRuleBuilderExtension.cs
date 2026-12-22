using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Extensions
{
    public static class ReferenceRuleBuilderExtension
    {
        /// <summary>
        /// Adds a production rule reference by name.
        /// </summary>
        /// <param name="builder">The rule builder to configure.</param>
        /// <param name="productionRuleName">The name of the production rule to reference.</param>
        public static void ReferencingRule(this RuleBuilder builder, string productionRuleName)
        {
            ReferencingRule(builder, ProductionRuleFactory.GetProductionRuleByName(productionRuleName));
        }
        /// <summary>
        /// Adds a production rule reference.
        /// </summary>
        /// <param name="builder">The rule builder to configure.</param>
        /// <param name="referenceRule">The production rule to reference.</param>
        public static void ReferencingRule(this RuleBuilder builder, ProductionRule referenceRule)
        {
            builder.CurrentRulesInCallStack.Add(
                new ReferenceRule(referenceRule));
        }
    }
}
