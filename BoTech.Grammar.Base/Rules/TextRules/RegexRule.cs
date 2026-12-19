using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.TextRules
{
    internal class RegexRule(string regexPattern) : ITextRule
    {
        public string RegexPattern { get; init; } = regexPattern;
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            Regex evaluator = new Regex(RegexPattern);
            Match match = evaluator.Match(currentState.GetCurrentTextToAnalyse());
            if (match.Success)
            {
                currentState.CurrentSubStringEndIndex = match.Index + match.Length;
                return TextAnalysisResult.CreateSuccess(currentState);
            }
            return TextAnalysisResult.CreateFail(currentState);
        }
    }
}
