using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules;

namespace BoTech.Grammar
{
    /// <summary>
    /// This class defines a production rule. For instance StartRule => "Hello" | "Hi" | "Good morning"
    /// </summary>
    public class ProductionRule : IListenableOnSuccess
    {
        /// <summary>
        /// The rule builder for constructing the rule.
        /// </summary>
        private RuleBuilder _builder;
        /// <summary>
        /// The name of the production rule. For instance when the rule is defined as StartRule => "Hello" | "Hi" | "Good morning" this property will be "StartRule".
        /// </summary>
        public required string Name { get; init; }
        /// <summary>
        /// The rule associated with this production rule.
        /// </summary>
        public IRule Rule { get; private set; }
        public Action<TextAnalysisResult>? OnSuccess { get; init; }

        internal ProductionRule()
        {

        }
        /// <summary>
        /// Checks if the production rule matches the current state.
        /// This method attempts to apply the rule on the provided TextAnalysisState and returns the result.
        /// </summary>
        /// <param name="currentState">The string with the initial state.</param>
        /// <returns>The result of the match attempt.</returns>
        public TextAnalysisResult IsMatch(TextAnalysisState currentState) => Rule.TryToApplyOn(currentState);
        /// <summary>
        /// Creates a new rule builder for constructing the rule.
        /// </summary>
        /// <returns>The rule builder.</returns>
        public RuleBuilder CreateRuleBuilder()
        {
            _builder = new RuleBuilder();
            return _builder;
        }
        /// <summary>
        /// Builds the production rule from the rule builder.
        /// </summary>
        public void Build()
        {
            Rule = _builder.CurrentRulesInCallStack.First();
        }
    }
}
