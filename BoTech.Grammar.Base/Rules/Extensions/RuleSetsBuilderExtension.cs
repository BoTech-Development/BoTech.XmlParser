using System;
using System.Collections.Generic;
using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;

namespace BoTech.Grammar.Rules.Extensions
{
    public static class RuleSetsBuilderExtension
    {
        public static void CombiningRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new CombiningRule(subRuleBuilder.CurrentRulesInCallStack));
        }

        public static void AlternatingRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new AlternatingRule(subRuleBuilder.CurrentRulesInCallStack));
        }

        public static void AnyNumberOfTimesRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new AnyNumberOfTimesRule(subRuleBuilder.CurrentRulesInCallStack));
        }

        public static void AtLeastOneTimeRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new AtLeastOneTimeRule(subRuleBuilder.CurrentRulesInCallStack));
        }

        public static void ZeroOrOneTimeRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new ZeroOrOneTimeRule(subRuleBuilder.CurrentRulesInCallStack));
        }
    }
}
