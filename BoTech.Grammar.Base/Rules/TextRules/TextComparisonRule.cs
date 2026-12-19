using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.TextRules
{
    internal class TextComparisonRule(string expectedText) : ITextRule
    {
        public string ExpectedText { get; init; } = expectedText;
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            if (currentState.ToAnalyzeText
                .Substring(currentState.CurrentSubStringStartIndex, currentState.CurrentSubStringLength)
                .Equals(ExpectedText))
            {
                currentState.CurrentSubStringStartIndex = currentState.CurrentSubStringLength;
                return TextAnalysisResult.CreateSuccess(currentState);
            }
            return TextAnalysisResult.CreateFail(currentState);
        }
    }
}
