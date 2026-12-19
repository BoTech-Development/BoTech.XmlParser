using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    public interface IRule
    {
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState);
    }
}
