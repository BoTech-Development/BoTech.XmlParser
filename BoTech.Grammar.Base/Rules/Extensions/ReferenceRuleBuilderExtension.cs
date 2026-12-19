using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Extensions
{
    public static class ReferenceRuleBuilderExtension
    {
        public static RuleBuilder ReferencingRule(this RuleBuilder builder, string productionRuleName)
        {
            builder.CurrentRuleInCallStack.Add(
                new ReferenceRule(
                    ProductionRuleFactory.GetProductionRuleByName(productionRuleName)));
            return builder;
        }
    }
}
