using System;
using System.Collections.Generic;
using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;

namespace BoTech.Grammar.Rules.Extensions
{
    public static class RuleSetsBuilderExtension
    {
        public static RuleBuilder CombiningRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {

            return new CombiningRule(rules)
        }

        public static RuleBuilder AlternatingRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            return AddRuleSet(builder, configure, rules => new AlternatingRule(rules));
        }

        public static RuleBuilder AnyNumberOfTimesRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            return AddRuleSet(builder, configure, rules => new AnyNumberOfTimesRule(rules));
        }

        public static RuleBuilder AtLeastOneTimeRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            return AddRuleSet(builder, configure, rules => new AtLeastOneTimeRule(rules));
        }

        public static RuleBuilder ZeroOrOneTimeRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            return AddRuleSet(builder, configure, rules => new ZeroOrOneTimeRule(rules));
        }


    }
}
