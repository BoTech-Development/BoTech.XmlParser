using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace BoTech.Grammar.Tests
{
    [TestClass]
    public class ListenableOnSuccessTest
    {
        [TestMethod]
        public void GreetAllUsersTest()
        {
            List<Greeting> greetings = new();
            List<Greeting> expectedGreetings = new()
            {
                new Greeting
                {
                    OpeningRemark = "Moin ",
                    UserName = "Florian Teetz "
                },
                new Greeting
                {
                    OpeningRemark = "Bello ",
                    UserName = "BoTechDevelopment "
                }
            };

            ProductionRule greetingRule = ProductionRuleFactory.Create("Greeting");
            greetingRule.CreateRuleBuilder()
                .AlternatingRule(sequence =>
                {
                    sequence.TextComparisonRule("Hello ");
                    sequence.TextComparisonRule("Moin ");
                    sequence.TextComparisonRule("Moinsen ");
                    sequence.TextComparisonRule("Bello ");
                });
            greetingRule.Build();

            ProductionRule userName = ProductionRuleFactory.Create("UserName");
            userName.CreateRuleBuilder().RegexRule(@"([A-Za-z]+\s){1,2}"); // All user names without numbers and special chars. 
            userName.Build();

            ProductionRule mainRule = ProductionRuleFactory.Create("Start");
            mainRule.CreateRuleBuilder()
                .AnyNumberOfTimesRule(sequence =>
                {
                    sequence.CombiningRule(sequence =>
                    {
                        sequence.ReferencingRule("Greeting", result =>
                        {
                            GreetingFactory.SemiBuild(result.GetDiffernce().GetCurrentTextToAnalyse());
                        });
                        sequence.ReferencingRule("UserName", result =>
                        {
                            greetings.Add(GreetingFactory.Build(result.GetDiffernce().GetCurrentTextToAnalyse()));
                        });
                    });
                });
            mainRule.Build();


            Assert.IsTrue(mainRule.IsMatch(TextAnalysisState.CreateFromString("Moin Florian Teetz Bello BoTechDevelopment ")).Success);
            Assert.IsTrue(greetings.SequenceEqual(expectedGreetings));
        }
        private class GreetingFactory
        {
            private static Greeting? _semiBuildGreeting = null;
            public static void SemiBuild(string openingRemark)
            {
                _semiBuildGreeting = new Greeting()
                {
                    OpeningRemark = openingRemark
                };
            }
            public static Greeting Build(string userName)
            {
                _semiBuildGreeting.UserName = userName;
                return _semiBuildGreeting;
            }
        }
        private class Greeting
        {
            public string OpeningRemark { get; init; }
            public string UserName { get; set; }
            public override bool Equals(object? obj)
            {
                return obj is Greeting other &&
                       OpeningRemark == other.OpeningRemark &&
                       UserName == other.UserName;
            }
        }
    }
}
