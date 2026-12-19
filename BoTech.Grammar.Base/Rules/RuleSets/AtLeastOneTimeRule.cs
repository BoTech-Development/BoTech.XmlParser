using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.RuleSets
{
    internal class AtLeastOneTimeRule(List<IRule> subRules) : IRuleSet
    {
        public List<IRule> SubRules { get; init; } = subRules;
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
                            return TextAnalysisResult.CreateSuccess(initialState);
                        return TextAnalysisResult.CreateFail(initialState);
                    }
                }
                initialState = (TextAnalysisState)currentState.Clone();
                appearedFirstTime = true;
            }
        }
    }
}
