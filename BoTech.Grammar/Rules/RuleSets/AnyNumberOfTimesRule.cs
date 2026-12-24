using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.RuleSets
{
    internal class AnyNumberOfTimesRule(List<IRule> subRules) : IRuleSet
    {
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
        public List<IRule> SubRules { get; init; } = subRules;
        /// <summary>
        /// Repeatedly applies the subrules to the current text analysis state until a subrule cannot be applied.
        /// </summary>
        /// <param name="currentState">The text analysis state to modify.</param>
        /// <returns>The result containing the state from before the last unsuccessful subrule application.</returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisState intialState = (TextAnalysisState)currentState.Clone();
            TextAnalysisResult result;
            while (true)
            {
                foreach (IRule rule in SubRules)
                {
                    result = rule.TryToApplyOn(currentState);
                    if (!result.Success)
                        return TextAnalysisResult.CreateSuccess(this, currentState, intialState);
                    currentState = result.NewStateAfterRun;
                }
            }
        }
    }
}
