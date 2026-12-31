// -----------------------------------------------------------------------
// <copyright file="IInterpolatedParserHolder.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.InterpolatedParser;

/// <summary>
/// The holder.
/// </summary>
internal interface IInterpolatedParserHolder
{
    /// <summary>
    /// Parse the value.
    /// </summary>
    /// <param name="input">the input.</param>
    /// <param name="format">format.</param>
    /// <param name="noExceptions">whether to suppress exceptions.</param>
    /// <returns>result.</returns>
    ParseResult Parse(StringPart input, string format, bool noExceptions);
}