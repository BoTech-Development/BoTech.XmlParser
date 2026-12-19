using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.RuleSets
{
    internal class ZeroOrOneTimeRule(List<IRule> subRules) : IRuleSet
    {
        public List<IRule> SubRules { get; init; } = subRules;
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisState initialState = (TextAnalysisState)currentState.Clone();
            foreach (IRule rule in SubRules)
            {
                TextAnalysisResult ruleResult = rule.TryToApplyOn(currentState);
                if (!ruleResult.Success)
                    return TextAnalysisResult.CreateSuccess(initialState);

                currentState = ruleResult.NewStateAfterRun;
            }
            return TextAnalysisResult.CreateSuccess(currentState);
        }
    }
}
