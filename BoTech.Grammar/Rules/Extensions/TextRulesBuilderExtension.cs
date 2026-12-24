using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;
using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.TextRules;

namespace BoTech.Grammar.Rules.Extensions
{
    /// <summary>
    /// This extension is a factory extension for the <see cref="RuleBuilder"/> for rules of type <see cref="IRuleSet"/>
    /// </summary>
    public static class TextRulesBuilderExtension
    {
        /// <summary>
        /// This rule will produce a success, only if the given substring defined at <see cref="TextAnalysisState"/>, starts if the expected text.
        /// If the substring does not start with the expected text, a failure will be produced.  
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="expectedText">The text to compare to</param>
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void TextComparisonRule(this RuleBuilder builder, string expectedText, Action<TextAnalysisResult> onSuccess)
        {
            builder.CurrentRulesInCallStack.Add(new TextComparisonRule(expectedText)
            {
                OnSuccess = onSuccess,
            });
        }
        /// <summary>
        /// Adds a regular expression rule to the rule builder.
        /// The rule will produce a success if the given substring defined at <see cref="TextAnalysisState"/>, matches the regular expression pattern provided.
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="regexPattern">The regular expression pattern used to create the rule.</param>
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void RegexRule(this RuleBuilder builder, string regexPattern, Action<TextAnalysisResult> onSuccess)
        {
            builder.CurrentRulesInCallStack.Add(new RegexRule(regexPattern)
            {
                OnSuccess = onSuccess,
            });
        }
        /// <summary>
        /// This rule will produce a success, only if the given substring defined at <see cref="TextAnalysisState"/>, starts if the expected text.
        /// If the substring does not start with the expected text, a failure will be produced.  
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="expectedText">The text to compare to</param>
        public static void TextComparisonRule(this RuleBuilder builder, string expectedText)
        {
            builder.CurrentRulesInCallStack.Add(new TextComparisonRule(expectedText));
        }
        /// <summary>
        /// Adds a regular expression rule to the rule builder.
        /// The rule will produce a success if the given substring defined at <see cref="TextAnalysisState"/>, matches the regular expression pattern provided.
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="regexPattern">The regular expression pattern used to create the rule.</param>
        public static void RegexRule(this RuleBuilder builder, string regexPattern)
        {
            builder.CurrentRulesInCallStack.Add(new RegexRule(regexPattern));
        }
    }
}
