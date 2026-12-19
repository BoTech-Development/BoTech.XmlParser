using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    public class TextAnalysisResult
    {
        public required bool Success { get; init; }
        public required TextAnalysisState NewStateAfterRun { get; init; }

        public static TextAnalysisResult CreateSuccess(TextAnalysisState newState) => new TextAnalysisResult()
        {
            Success = true,
            NewStateAfterRun = newState
        };
        public static TextAnalysisResult CreateFail(TextAnalysisState newState) => new TextAnalysisResult()
        {
            Success = false,
            NewStateAfterRun = newState
        };
    }
}
