using System;
using System.Collections.Generic;
using BoTech.Grammar.Rules.Base;
using BoTech.Grammar.Rules.RuleSets;

namespace BoTech.Grammar.Rules.Extensions
{
    /// <summary>
    /// Provides extension methods for configuring rule combinations and repetition patterns on rules.
    /// </summary>
    public static class RuleSetsBuilderExtension
    {
        /// <summary>
        /// This rule allows you to combine multiple rules into a single rule.
        /// This rule works like a logical AND, meaning that all rules must be satisfied for the combined rule to be satisfied.
        /// The rules are evaluated in the order they created in the call stack.
        /// </summary>
        /// <param name="builder">The rule builder to add the combining rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void CombiningRule(this RuleBuilder builder, Action<RuleBuilder> configure, Action<TextAnalysisResult>? onSuccess)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new CombiningRule(subRuleBuilder.CurrentRulesInCallStack)
            {
                OnSuccess = onSuccess,
            });
        }
        /// <summary>
        /// Adds an alternating rule which works like a logical OR.
        /// The rules are evaluated in the order they created in the call stack.
        /// </summary>
        /// <param name="builder">The rule builder to add the alternating rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void AlternatingRule(this RuleBuilder builder, Action<RuleBuilder> configure, Action<TextAnalysisResult>? onSuccess)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new AlternatingRule(subRuleBuilder.CurrentRulesInCallStack)
            {
                OnSuccess = onSuccess,
            });
        }
        /// <summary>
        /// Adds a rule that allows the specified rules to be matched any number of times, including zero times.
        /// The rules are evaluated in the order they created in the call stack.
        /// This rule work like the star operator in regex.
        /// </summary>
        /// <param name="builder">The rule builder to add the rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void AnyNumberOfTimesRule(this RuleBuilder builder, Action<RuleBuilder> configure, Action<TextAnalysisResult>? onSuccess)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new AnyNumberOfTimesRule(subRuleBuilder.CurrentRulesInCallStack)
            {
                OnSuccess = onSuccess,
            });
        }
        /// <summary>
        /// Adds a rule that allows the specified rules to be matched at least one time.
        /// The rules are evaluated in the order they created in the call stack.
        /// This rule work like the plus operator in regex.
        /// </summary>
        /// <param name="builder">The rule builder to add the rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void AtLeastOneTimeRule(this RuleBuilder builder, Action<RuleBuilder> configure, Action<TextAnalysisResult>? onSuccess)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new AtLeastOneTimeRule(subRuleBuilder.CurrentRulesInCallStack)
            {
                OnSuccess = onSuccess,
            });
        }
        /// <summary>
        /// Adds a rule that allows the specified rules to be matched one time or zero time.
        /// The rules are evaluated in the order they created in the call stack.
        /// </summary>
        /// <param name="builder">The rule builder to add the rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        /// <param name="onSuccess">Will be called when rule produces a success.</param>
        public static void ZeroOrOneTimeRule(this RuleBuilder builder, Action<RuleBuilder> configure, Action<TextAnalysisResult>? onSuccess)
        {
            RuleBuilder subRuleBuilder = new RuleBuilder();
            configure.Invoke(subRuleBuilder);
            builder.CurrentRulesInCallStack.Add(new ZeroOrOneTimeRule(subRuleBuilder.CurrentRulesInCallStack)
            {
                OnSuccess = onSuccess,
            });
        }
        /// <summary>
        /// This rule allows you to combine multiple rules into a single rule.
        /// This rule works like a logical AND, meaning that all rules must be satisfied for the combined rule to be satisfied.
        /// The rules are evaluated in the order they created in the call stack.
        /// </summary>
        /// <param name="builder">The rule builder to add the combining rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        public static void CombiningRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            CombiningRule(builder, configure, null);
        }
        /// <summary>
        /// Adds an alternating rule which works like a logical OR.
        /// The rules are evaluated in the order they created in the call stack.
        /// </summary>
        /// <param name="builder">The rule builder to add the alternating rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        public static void AlternatingRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            AlternatingRule(builder, configure, null);
        }
        /// <summary>
        /// Adds a rule that allows the specified rules to be matched any number of times, including zero times.
        /// The rules are evaluated in the order they created in the call stack.
        /// This rule work like the star operator in regex.
        /// </summary>
        /// <param name="builder">The rule builder to add the rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        public static void AnyNumberOfTimesRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            AnyNumberOfTimesRule(builder, configure, null);
        }
        /// <summary>
        /// Adds a rule that allows the specified rules to be matched at least one time.
        /// The rules are evaluated in the order they created in the call stack.
        /// This rule work like the plus operator in regex.
        /// </summary>
        /// <param name="builder">The rule builder to add the rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        public static void AtLeastOneTimeRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            AtLeastOneTimeRule(builder, configure, null);
        }
        /// <summary>
        /// Adds a rule that allows the specified rules to be matched one time or zero time.
        /// The rules are evaluated in the order they created in the call stack.
        /// </summary>
        /// <param name="builder">The rule builder to add the rule to.</param>
        /// <param name="configure">Use the <see cref="RuleBuilder"/> provided by this action in order to build SubRules.</param>
        public static void ZeroOrOneTimeRule(this RuleBuilder builder, Action<RuleBuilder> configure)
        {
            ZeroOrOneTimeRule(builder, configure, null);
        }
    }
}
