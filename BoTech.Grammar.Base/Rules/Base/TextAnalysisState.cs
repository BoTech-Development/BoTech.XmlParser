using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    public class TextAnalysisState : ICloneable
    {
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

        public int CurrentSubStringStartIndex
        {
            get => field;
            set
            {
                field = value;
                CurrentSubStringLength = CurrentSubStringEndIndex - CurrentSubStringStartIndex;
            }
        }

        public int CurrentSubStringEndIndex
        {
            get => field;
            set
            {
                field = value;
                CurrentSubStringLength = CurrentSubStringEndIndex - CurrentSubStringStartIndex;
            }
        }
        public int CurrentSubStringLength { get; private set; }

        public static TextAnalysisState CreateFromString(string textToApplyTheRulesOn) => new TextAnalysisState()
        {
            ToAnalyzeText = textToApplyTheRulesOn
        };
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
