using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    public interface IRule : IListenableOnSuccess
    {
       
        /// <summary>
        /// Attempts to apply the rule on the provided text analysis state.
        /// </summary>
        /// <param name="currentState">The current text analysis state.</param>
        /// <returns>The result of the application attempt.</returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState);
    }
}
