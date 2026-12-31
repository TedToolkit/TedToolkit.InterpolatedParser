// -----------------------------------------------------------------------
// <copyright file="EnumInterpolatedParserCreator.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using TedToolkit.InterpolatedParser.InterpolatedParsers;

namespace TedToolkit.InterpolatedParser.InterpolatedParserCreators;
#pragma warning disable CA1062

/// <summary>
/// The enum interpolated parser creator.
/// </summary>
public sealed class EnumInterpolatedParserCreator : IInterpolatedParserCreator
{
    /// <inheritdoc/>
    public bool CanCreate(Type type)
    {
        return type.IsEnum;
    }

    /// <inheritdoc/>
    public IInterpolatedParser Create(Type type)
    {
        return (IInterpolatedParser)
            Activator.CreateInstance(typeof(EnumInterpolatedParser<>)
                .MakeGenericType(type))!;
    }
}