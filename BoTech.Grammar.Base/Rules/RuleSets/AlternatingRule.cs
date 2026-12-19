using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.RuleSets
{
    internal class AlternatingRule(List<IRule> subRules) : IRuleSet
    {
        public List<IRule> SubRules { get; init; } = subRules;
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
