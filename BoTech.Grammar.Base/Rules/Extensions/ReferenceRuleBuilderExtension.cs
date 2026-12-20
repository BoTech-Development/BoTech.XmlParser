using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Extensions
{
    public static class ReferenceRuleBuilderExtension
    {
        public static void ReferencingRule(this RuleBuilder builder, string productionRuleName)
        {
            ReferencingRule(builder, ProductionRuleFactory.GetProductionRuleByName(productionRuleName));
        }
        public static void ReferencingRule(this RuleBuilder builder, ProductionRule referenceRule)
        {
            builder.CurrentRulesInCallStack.Add(
                new ReferenceRule(referenceRule));
        }
    }
}
