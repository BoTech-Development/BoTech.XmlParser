using BoTech.Grammar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoTech.Grammar.Rules
{
    public interface IListenableOnSuccess
    {
        /// <summary>
        /// This Action will be invoked when the <see cref="IRule"/> can be applied.
        /// The action recieves the new and old state and the diff state (substring) grouped in <see cref="TextAnalysisResult"/>.
        /// </summary>
        public Action<TextAnalysisResult>? OnSuccess { get; init; }
    }
}
