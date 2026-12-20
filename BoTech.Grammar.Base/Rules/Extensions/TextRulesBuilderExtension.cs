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
            builder.CurrentRulesInCallStack.Add(new TextComparisonRule(expectedText));
        }
        public static void RegexRule(this RuleBuilder builder, string regexPattern)
        {
            builder.CurrentRulesInCallStack.Add(new RegexRule(regexPattern));
        }
    }
}
