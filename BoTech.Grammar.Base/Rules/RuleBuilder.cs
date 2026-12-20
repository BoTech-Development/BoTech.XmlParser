using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;

namespace BoTech.Grammar.Rules
{
    public class RuleBuilder
    {
        public List<IRule> CurrentRulesInCallStack { get; set; } = new();
    }
}
