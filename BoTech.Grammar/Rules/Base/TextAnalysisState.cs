using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    /// <summary>
    /// Tracks the text being analyzed and the bounds of the current substring.
    /// </summary>
    /// <remarks>Maintains start and end indexes for the active substring and calculates its length when the
    /// indexes change.</remarks>
    public class TextAnalysisState : ICloneable
    {
        /// <summary>
        /// Gets or initializes the text to analyze.
        /// </summary>
        /// <remarks>Setting this property resets the current substring start index to 0 and sets the end
        /// index to the length of the text.</remarks>
        public required string ToAnalyzeText
        {
            get;
            init
            {
                CurrentSubStringStartIndex = 0;
                CurrentSubStringEndIndex = value.Length;
                field = value;
            }
        }
        /// <summary>
        /// Gets or sets the start index of the current substring.
        /// Setting this property updates the length of the current substring based on the new start index and the current end index.
        /// </summary>
        public int CurrentSubStringStartIndex
        {
            get => field;
            init
            {
                field = value;
                CurrentSubStringLength = CurrentSubStringEndIndex - CurrentSubStringStartIndex;
            }
        }
        /// <summary>
        /// Gets or sets the end index of the current substring.
        /// Setting this property updates the length of the current substring based on the new end index and the current start index.
        /// </summary>
        public int CurrentSubStringEndIndex
        {
            get => field;
            init
            {
                field = value;
                CurrentSubStringLength = CurrentSubStringEndIndex - CurrentSubStringStartIndex;
            }
        }
        /// <summary>
        /// Gets the length of the current substring.
        /// </summary>
        public int CurrentSubStringLength { get; private set; }
        /// <summary>
        /// Creates a text analysis state from the specified text.
        /// </summary>
        /// <param name="textToApplyTheRulesOn">The text on which the analysis rules will be applied.</param>
        /// <returns>A <see cref="TextAnalysisState"/> initialized with the specified text.</returns>
        public static TextAnalysisState CreateFromString(string textToApplyTheRulesOn) => new TextAnalysisState()
        {
            ToAnalyzeText = textToApplyTheRulesOn
        };
        /// <summary>
        /// Gets the text currently designated for analysis.
        /// </summary>
        /// <returns>The substring of the text to analyze starting at the current substring index.</returns>
        public string GetCurrentTextToAnalyse() =>
            ToAnalyzeText.Substring(CurrentSubStringStartIndex, CurrentSubStringLength);

        /// <summary>
        /// This method does NOT clone the <see cref="ToAnalyzeText"/>
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}
