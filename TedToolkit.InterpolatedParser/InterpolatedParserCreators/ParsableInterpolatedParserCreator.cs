// -----------------------------------------------------------------------
// <copyright file="ParsableInterpolatedParserCreator.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

#if NET7_0_OR_GREATER

using TedToolkit.InterpolatedParser.InterpolatedParsers;

namespace TedToolkit.InterpolatedParser.InterpolatedParserCreators;

/// <summary>
/// The parsable interpolated parser creator.
/// </summary>
public sealed class ParsableInterpolatedParserCreator : IInterpolatedParserCreator
{
    /// <inheritdoc />
    public bool CanCreate(Type type)
    {
        return typeof(IParsable<>).MakeGenericType(type).IsAssignableFrom(type);
    }

    /// <inheritdoc/>
    public IInterpolatedParser Create(Type type)
    {
        return (IInterpolatedParser)
            Activator.CreateInstance(typeof(ParsableInterpolatedParser<>)
                .MakeGenericType(type))!;
    }
}
#endif