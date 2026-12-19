using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;
using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.TextRules;

namespace BoTech.Grammar.Rules.Extensions
{
    public static class TextRulesBuilderExtension
    {
        public static void TextComparisonRule(this RuleBuilder builder, string expectedText)
        {
            builder.CurrentRuleInCallStack.Add(new TextComparisonRule(expectedText));
            //return builder;
        }
        public static void RegexRule(this RuleBuilder builder, string regexPattern)
        {
            builder.CurrentRuleInCallStack.Add(new RegexRule(regexPattern));
            //return builder;
        }
    }
}
