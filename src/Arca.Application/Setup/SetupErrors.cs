// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Domain.Common;

namespace Arca.Application.Setup;

/// <summary>Error codes of the guided setup. Resource keys: Setup.Error.&lt;Name&gt;.</summary>
public static class SetupErrors
{
    /// <summary>A required step (school year or amounts) cannot be skipped.</summary>
    public static readonly Error RequiredStepCannotBeSkipped = new("Setup.RequiredStepCannotBeSkipped");

    /// <summary>The guide cannot be dismissed while a required step is pending.</summary>
    public static readonly Error RequiredStepsPending = new("Setup.RequiredStepsPending");
}
