using System;
using System.Collections.Generic;
using System.Text;
using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;

namespace BoTech.Grammar.Rules
{
    /// <summary>
    /// Can build rules using one of the Extension Classes defined in the BoTech.Grammar.Rules.Extensions namespace.
    /// </summary>
    public class RuleBuilder
    {
        public List<IRule> CurrentRulesInCallStack { get; set; } = new();
    }
}
