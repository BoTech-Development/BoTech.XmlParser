using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules
{
    internal class ReferenceRule(ProductionRule reference) : IRule
    {
        public ProductionRule Reference { get; init; }
        /// <summary>
        /// Redirects the call to the referenced <see cref="ProductionRule"/>
        /// </summary>
        /// <param name="currentState"></param>
        /// <returns></returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState) => Reference.IsMatch(currentState);
    }
}
