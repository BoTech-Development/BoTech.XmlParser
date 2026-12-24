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
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void ReferencingRule(this RuleBuilder builder, string productionRuleName, Action<TextAnalysisResult>? onSuccess)
        {
            ReferencingRule(builder, ProductionRuleFactory.GetProductionRuleByName(productionRuleName), onSuccess);
        }
        /// <summary>
        /// Adds a production rule reference.
        /// </summary>
        /// <param name="builder">The rule builder to configure.</param>
        /// <param name="referenceRule">The production rule to reference.</param>
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void ReferencingRule(this RuleBuilder builder, ProductionRule referenceRule, Action<TextAnalysisResult>? onSuccess)
        {
            builder.CurrentRulesInCallStack.Add(
                new ReferenceRule(referenceRule)
                {
                    OnSuccess = onSuccess,
                });
        }
        /// <summary>
        /// Adds a production rule reference by name.
        /// </summary>
        /// <param name="builder">The rule builder to configure.</param>
        /// <param name="productionRuleName">The name of the production rule to reference.</param>
        public static void ReferencingRule(this RuleBuilder builder, string productionRuleName)
        {
            ReferencingRule(builder, ProductionRuleFactory.GetProductionRuleByName(productionRuleName), null);
        }
        /// <summary>
        /// Adds a production rule reference.
        /// </summary>
        /// <param name="builder">The rule builder to configure.</param>
        /// <param name="referenceRule">The production rule to reference.</param>
        public static void ReferencingRule(this RuleBuilder builder, ProductionRule referenceRule)
        {
            ReferencingRule(builder, referenceRule, null);
        }
    }
}
