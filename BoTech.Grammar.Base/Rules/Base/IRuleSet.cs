using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    internal interface IRuleSet : IRule
    {
        public List<IRule> SubRules { get; init; }
    }
}
