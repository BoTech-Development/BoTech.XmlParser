using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.RuleSets
{
    internal class CombiningRule(List<IRule> subRules) : IRuleSet
    {
        public List<IRule> SubRules { get; init; } = subRules;
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisState initialState = (TextAnalysisState)currentState.Clone();
            TextAnalysisResult result = null;
            foreach (IRule rule in SubRules)
            {
                result = rule.TryToApplyOn(currentState);
                if (!result.Success)
                    return TextAnalysisResult.CreateFail(initialState);
            }
            return TextAnalysisResult.CreateSuccess(result!.NewStateAfterRun);
        }
    }
}
