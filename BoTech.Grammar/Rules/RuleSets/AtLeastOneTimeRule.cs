using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.RuleSets
{
    internal class AtLeastOneTimeRule(List<IRule> subRules) : IRuleSet
    {
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
        public List<IRule> SubRules { get; init; } = subRules;
        /// <summary>
        /// Checks if all rules can be applied at least one time to the given state.
        /// </summary>
        /// <param name="currentState"></param>
        /// <returns>A success result when all Rules are applicable at least once to the current state.</returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisState initialState = (TextAnalysisState)currentState.Clone();
            // True when all rules can be applied on the string without any errors.
            bool appearedFirstTime = false;
            while (true)
            {
                foreach (IRule rule in SubRules)
                {
                    TextAnalysisResult ruleResult = rule.TryToApplyOn(currentState);
                    if (!ruleResult.Success)
                    {
                        if (appearedFirstTime)
                            return TextAnalysisResult.CreateSuccess(this, currentState, initialState);
                        return TextAnalysisResult.CreateFail(initialState, initialState);
                    }
                    currentState = ruleResult.NewStateAfterRun;
                }
                appearedFirstTime = true;
            }
        }
    }
}
