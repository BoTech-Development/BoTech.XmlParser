using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules.Base
{
    /// <summary>
    /// This subtype of rule is a container for other rules. It can be used to group rules together and apply them as a single unit.
    /// </summary>
    internal interface IRuleSet : IRule
    {
        /// <summary>
        /// Gets or initializes the nested rules contained by the rule set.
        /// </summary>
        public List<IRule> SubRules { get; init; }
    }
}
