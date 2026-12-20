using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.Extensions;

namespace BoTech.Grammar.Tests
{
    [TestClass]
    public class SimpleTest
    {
        [TestMethod]
        public void CreateProductionRuleTest()
        {
            ProductionRule mainRule = ProductionRuleFactory.Create("Start");
            mainRule.CreateRuleBuilder()
                .CombiningRule(sequence =>
                {
                    sequence.AtLeastOneTimeRule(repeated => repeated.TextComparisonRule("Developers, "));
                    sequence.TextComparisonRule("makes C# a great programming language! ");
                    sequence.AtLeastOneTimeRule(repeated => repeated.TextComparisonRule("Developers, "));
                    sequence.TextComparisonRule("makes F# a great programming language!");
                });
            mainRule.Build();
            Assert.IsTrue(mainRule.IsMatch(TextAnalysisState.CreateFromString(
                "Developers, Developers, makes C# a great programming language! Developers, Developers, Developers, makes F# a great programming language!")).Success);
        }
    }
}
