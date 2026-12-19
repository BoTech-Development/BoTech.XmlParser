using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules
{
    internal class ReferenceRule(ProductionRule reference) : IRule
    {
        public ProductionRule Reference { get; init; }
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState) => Reference.IsMatch(currentState);
    }
}
