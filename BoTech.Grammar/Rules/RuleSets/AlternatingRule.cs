using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.RuleSets
{
    /// <summary>
    /// A logical or for Rules.
    /// </summary>
    /// <param name="subRules">The ordered set of rules to try.</param>
    internal class AlternatingRule(List<IRule> subRules) : IRuleSet
    {
        public List<IRule> SubRules { get; init; } = subRules;
        /// <summary>
        /// Attempts to apply each sub-rule in sequence to the current analysis state.
        /// </summary>
        /// <remarks>Each sub-rule is evaluated against a clone of the current state.</remarks>
        /// <param name="currentState">The state on which to attempt the sub-rules.</param>
        /// <returns>A successful result containing the state modified by the first applicable sub-rule; otherwise, a failure
        /// result containing the original state.</returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisResult result;
            TextAnalysisState stateAfterApplyingRule;
            foreach (IRule rule in SubRules)
            {
                stateAfterApplyingRule = (TextAnalysisState)currentState.Clone();
                result = rule.TryToApplyOn(stateAfterApplyingRule);
                if (result.Success)
                    return TextAnalysisResult.CreateSuccess(stateAfterApplyingRule);
            }
            return TextAnalysisResult.CreateFail(currentState);
        }
    }
}
