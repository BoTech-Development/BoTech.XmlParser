using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    public class TextAnalysisState : ICloneable
    {
        public required string ToAnalyzeText { get; init; }

        public int CurrentSubStringStartIndex
        {
            get => field;
            set
            {
                CurrentSubStringLength = CurrentSubStringEndIndex - CurrentSubStringStartIndex;
                field = value;
            }
        }

        public int CurrentSubStringEndIndex
        {
            get => field;
            set
            {
                CurrentSubStringLength = CurrentSubStringEndIndex - CurrentSubStringStartIndex;
                field = value;
            }
        }
        public int CurrentSubStringLength { get; private set; }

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
