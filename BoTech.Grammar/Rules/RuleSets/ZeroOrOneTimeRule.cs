using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.RuleSets
{
    /// <summary>
    /// Represents a rule set that applies a sequence of rules zero or one time.
    /// </summary>
    /// <remarks>If any sub-rule fails, the analysis state is restored to the state before the rule set was
    /// applied.</remarks>
    /// <param name="subRules">The rules to apply in sequence.</param>
    internal class ZeroOrOneTimeRule(List<IRule> subRules) : IRuleSet
    {
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
        public List<IRule> SubRules { get; init; } = subRules;
        /// <summary>
        /// Attempts to apply each sub-rule in sequence to the current analysis state.
        /// </summary>
        /// <param name="currentState">The state on which to attempt the sub-rules.</param>
        /// <returns>A successful result containing the state modified by the first applicable sub-rule; otherwise, a failure
        /// result containing the original state.</returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisState initialState = (TextAnalysisState)currentState.Clone();
            foreach (IRule rule in SubRules)
            {
                TextAnalysisResult ruleResult = rule.TryToApplyOn(currentState);
                if (!ruleResult.Success)
                    return TextAnalysisResult.CreateSuccess(this, initialState, initialState);

                currentState = ruleResult.NewStateAfterRun;
            }
            return TextAnalysisResult.CreateSuccess(this, currentState, initialState);
        }
    }
}
