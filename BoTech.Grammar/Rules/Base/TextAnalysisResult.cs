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
        /// The old state before applying the rule
        /// </summary>
        public required TextAnalysisState OldStateBeforeRun { get; init; }
        private TextAnalysisResult() { }
        /// <summary>
        /// Creates a successful text analysis result.
        /// The rule was applied successfully and the new state is returned.
        /// </summary>
        /// <param name="newState">The new state after the rule is applied.</param>
        /// <param name="oldState">The old state before the rule is applied.</param>
        /// <returns>The created text analysis result.</returns>
        public static TextAnalysisResult CreateSuccess(IListenableOnSuccess listenable, TextAnalysisState newState, TextAnalysisState oldState)
        {
            if (newState.CurrentSubStringStartIndex < oldState.CurrentSubStringStartIndex)
                throw new ArgumentException("The range can not increase when a rule is applied => newState.CurrentSubStringStartIndex < oldState.CurrentSubStringStartIndex");
            if(newState.CurrentSubStringEndIndex > oldState.CurrentSubStringEndIndex)
                throw new ArgumentException("The range can not increase when a rule is applied => newState.CurrentSubStringEndIndex > oldState.CurrentSubStringEndIndex");
            TextAnalysisResult result = new TextAnalysisResult()
            {
                Success = true,
                NewStateAfterRun = newState,
                OldStateBeforeRun = oldState
            };
            if(listenable.OnSuccess is not null) 
                listenable.OnSuccess.Invoke(result);
            return result;
        }
        /// <summary>
        /// Creates a failed text analysis result.
        /// The rule was not matched, but the state is still updated to the new state.
        /// </summary>
        /// <param name="newState">The new state after the rule is applied.</param>
        /// <param name="oldState">The old state before the rule is applied.</param>
        /// <returns>The created text analysis result.</returns>
        public static TextAnalysisResult CreateFail(TextAnalysisState newState, TextAnalysisState oldState) => new TextAnalysisResult()
        {
            Success = false,
            NewStateAfterRun = newState,
            OldStateBeforeRun = oldState
        };
        /// <summary>
        /// Gets the text that was in the old current range but is no longer in the new current range.
        /// </summary>
        /// <returns>A state containing the removed text in its original order.</returns>
        public TextAnalysisState GetDiffernce()
        {
            /* string oldText = OldStateBeforeRun.ToAnalyzeText;
             int oldStart = OldStateBeforeRun.CurrentSubStringStartIndex;
             int oldEnd = OldStateBeforeRun.CurrentSubStringEndIndex;
             int newStart = NewStateAfterRun.CurrentSubStringStartIndex;
             int newEnd = NewStateAfterRun.CurrentSubStringEndIndex;

             int removedPrefixEnd = Math.Clamp(newStart, oldStart, oldEnd);
             int removedSuffixStart = Math.Clamp(newEnd, oldStart, oldEnd);
             string removedPrefix = oldText.Substring(oldStart, removedPrefixEnd - oldStart);
             string removedSuffix = oldText.Substring(removedSuffixStart, oldEnd - removedSuffixStart);

             return TextAnalysisState.CreateFromString(removedPrefix + removedSuffix);*/
            return TextAnalysisState.CreateFromString(OldStateBeforeRun.ToAnalyzeText.Substring(OldStateBeforeRun.CurrentSubStringStartIndex, NewStateAfterRun.CurrentSubStringStartIndex - OldStateBeforeRun.CurrentSubStringStartIndex));
        }
    }
}
