using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    /// <summary>
    /// This result of the rule that is applied.
    /// </summary>
    public class TextAnalysisResult
    {
        /// <summary>
        /// Success when the string matches the rules.
        /// </summary>
        public required bool Success { get; init; }
        /// <summary>
        /// The new state of the rule (new indexes)
        /// </summary>
        public required TextAnalysisState NewStateAfterRun { get; init; }
        /// <summary>
        /// Creates a successful text analysis result.
        /// The rule was applied successfully and the new state is returned.
        /// </summary>
        /// <param name="newState">The new state after the rule is applied.</param>
        /// <returns>The created text analysis result.</returns>
        public static TextAnalysisResult CreateSuccess(TextAnalysisState newState) => new TextAnalysisResult()
        {
            Success = true,
            NewStateAfterRun = newState
        };
        /// <summary>
        /// Creates a failed text analysis result.
        /// The rule was not matched, but the state is still updated to the new state.
        /// </summary>
        /// <param name="newState">The new state after the rule is applied.</param>
        /// <returns>The created text analysis result.</returns>
        public static TextAnalysisResult CreateFail(TextAnalysisState newState) => new TextAnalysisResult()
        {
            Success = false,
            NewStateAfterRun = newState
        };
    }
}
