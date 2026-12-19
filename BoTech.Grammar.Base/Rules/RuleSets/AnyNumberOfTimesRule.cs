using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.RuleSets
{
    internal class AnyNumberOfTimesRule(List<IRule> subRules) : IRuleSet
    {
        public List<IRule> SubRules { get; init; } = subRules;
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisState lastState = (TextAnalysisState)currentState.Clone();
            TextAnalysisResult result;
            while (true)
            {
                foreach (IRule rule in SubRules)
                {
                    result = rule.TryToApplyOn(currentState);
                    if (!result.Success)
                        return TextAnalysisResult.CreateSuccess(lastState);
                }
                lastState = (TextAnalysisState)currentState.Clone();
            }
        }
    }
}
