using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules;

namespace BoTech.Grammar
{
    public class ProductionRule
    {
        private RuleBuilder _builder;
        public string Name { get; init; }

        public IRule Rule { get; private set; }
        internal ProductionRule()
        {

        }
        public TextAnalysisResult IsMatch(TextAnalysisState currentState) => Rule.TryToApplyOn(currentState);


        public RuleBuilder CreateRuleBuilder()
        {
            _builder = new RuleBuilder();
            return _builder;
        }

        public void Build()
        {
            Rule = _builder.CurrentRulesInCallStack.First();
        }
    }
}
