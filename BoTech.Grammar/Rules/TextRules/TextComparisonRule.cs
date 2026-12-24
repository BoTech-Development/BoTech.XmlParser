using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.TextRules
{
    internal class TextComparisonRule(string expectedText) : ITextRule
    {
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
        public string ExpectedText { get; init; } = expectedText;
        /// <summary>
        /// Check if the current text to analyse starts with the expected text. If so, move the current substring start index forward by the length of the expected text and return a success result. Otherwise, return a fail result.
        /// </summary>
        /// <param name="currentState">The current state of the text analysis.</param>
        /// <returns>Successful result if the text starts with the expected text; otherwise, a failed result.</returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            if (currentState.GetCurrentTextToAnalyse()
                .StartsWith(ExpectedText))
            {
                return TextAnalysisResult.CreateSuccess(this, new TextAnalysisState() 
                { 
                    ToAnalyzeText = currentState.ToAnalyzeText,
                    CurrentSubStringStartIndex = currentState.CurrentSubStringStartIndex + ExpectedText.Length,
                    CurrentSubStringEndIndex = currentState.CurrentSubStringEndIndex
                }, currentState);
            }
            return TextAnalysisResult.CreateFail(currentState, currentState);
        }
    }
}
