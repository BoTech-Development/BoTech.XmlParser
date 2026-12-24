using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.RuleSets
{
    /// <summary>
    /// Combines multiple rules into a sequential rule set.
    /// </summary>
    /// <param name="subRules">The rules to apply in sequence.</param>
    internal class CombiningRule(List<IRule> subRules) : IRuleSet
    {
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
        public List<IRule> SubRules { get; init; } = subRules;
        /// <summary>
        /// Checks if all the rules in the set can be applied on the given state in sequence.
        /// </summary>
        /// <param name="currentState">The state on which to attempt the sub-rules.</param>
        /// <returns>A successful result containing the state modified by the last applicable sub-rule; otherwise, a failure
        /// result containing the original state.</returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisState initialState = (TextAnalysisState)currentState.Clone();
            TextAnalysisResult result = null;
            foreach (IRule rule in SubRules)
            {
                result = rule.TryToApplyOn(currentState);
                if (!result.Success)
                    return TextAnalysisResult.CreateFail(currentState, initialState);
                currentState = result.NewStateAfterRun;
            }
            return TextAnalysisResult.CreateSuccess(this, currentState, initialState);
        }
    }
}
