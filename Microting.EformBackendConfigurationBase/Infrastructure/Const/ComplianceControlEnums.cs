/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

namespace Microting.EformBackendConfigurationBase.Infrastructure.Const;

// The control set, place and rollout enums, stored as int. They live here and not under
// Infrastructure.Data.Entities: PnBase.MapVersion skips every property whose type is in that namespace, so an
// enum there would never reach the *Versions row. The numbers are persisted: never renumber or reuse a value;
// add new values at the end.

/// <summary>Where a template in a control set applies: the property itself, or each place of one kind.</summary>
public enum ControlAppliesTo
{
    Property = 0,
    EachStable = 1,
    EachRoom = 2,
    EachOutdoor = 3,
    // Miljøtilsyn only (E3): one control per stall section ticked for the element (ControlSetupElements), and one
    // control per open tank of a type (PropertyTanks). The set editor never offers them.
    EachSelectedStable = 4,
    EachOpenTank = 5,
    EachOpenTankWithAlarm = 6,
    EachClosedTank = 7,
    EachClosedTankWithAlarm = 8
}

/// <summary>Kind of a place on a property.</summary>
public enum PropertyLocationKind
{
    Stable = 1,
    Room = 2,
    Outdoor = 3,
    // The one root of a property's places, made when Halebid is switched on.
    PropertyRoot = 4
}

/// <summary>A module that can use a shared place.</summary>
public enum LocationModule
{
    Compliance = 1,
    TailBite = 2,
    Chemicals = 3,
    Board = 4, // reserved
    Adhoc = 5,
    TankTasks = 6
}

/// <summary>Which task of a control a ControlTaskLink is: the control itself or its own points.</summary>
public enum ControlTaskPart
{
    Main = 1,
    OwnPoints = 2
}

/// <summary>State of a control.</summary>
public enum ControlState
{
    NotStarted = 1,
    Running = 2,
    Paused = 3,
    Closed = 4
}

/// <summary>What the latest rollout run did to a control.</summary>
public enum ControlChange
{
    New = 1,
    Changed = 2,
    Unchanged = 3,
    LeftOut = 4
}
