using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules
{
    internal class ReferenceRule(ProductionRule reference) : IRule
    {
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
        public ProductionRule Reference { get; init; } = reference;
        /// <summary>
        /// Redirects the call to the referenced <see cref="ProductionRule"/>
        /// </summary>
        /// <param name="currentState"></param>
        /// <returns></returns>
        public TextAnalysisResult TryToApplyOn(TextAnalysisState currentState)
        {
            TextAnalysisResult result = Reference.IsMatch(currentState);
            if (result.Success && OnSuccess is not null)
                OnSuccess.Invoke(result);
            return result;
        }
    }
}
