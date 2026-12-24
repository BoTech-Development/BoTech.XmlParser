using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using BoTech.Grammar.Rules.Base;

namespace BoTech.Grammar.Rules.TextRules
{
    internal class RegexRule(string regexPattern) : ITextRule
    {
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
        public string RegexPattern { get; init; } = regexPattern;
        /// <summary>
        /// Attempts to match the configured regular expression against the remaining text.
        /// </summary>
        /// <param name="currentState">The text analysis state to evaluate.</param>
        /// <returns>The resulting text analysis state indicating whether the regular expression matched.</returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            Regex evaluator = new Regex(RegexPattern);
            Match match = evaluator.Match(currentState.GetCurrentTextToAnalyse());
            if (match.Success)
            {
                return TextAnalysisResult.CreateSuccess(this, new TextAnalysisState 
                { 
                    ToAnalyzeText = currentState.ToAnalyzeText,
                    CurrentSubStringEndIndex = currentState.CurrentSubStringEndIndex,
                    CurrentSubStringStartIndex = currentState.CurrentSubStringStartIndex + match.Length
                }, currentState);
            }
            return TextAnalysisResult.CreateFail(currentState, currentState);
        }
    }
}
