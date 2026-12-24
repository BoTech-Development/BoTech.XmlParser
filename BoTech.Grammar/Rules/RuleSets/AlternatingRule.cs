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
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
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
            foreach (IRule rule in SubRules)
            {
                result = rule.TryToApplyOn(currentState);
                if (result.Success)
                    return TextAnalysisResult.CreateSuccess(this, result.NewStateAfterRun, currentState);
            }
            return TextAnalysisResult.CreateFail(currentState, currentState);
        }
    }
}
