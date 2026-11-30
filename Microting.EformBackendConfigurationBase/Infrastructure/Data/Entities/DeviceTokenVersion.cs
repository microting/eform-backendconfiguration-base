/*
The MIT License (MIT)

Copyright (c) 2007 - 2022 Microting A/S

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

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

// PnBase.MapVersion copies DeviceToken into this type BY PROPERTY NAME via
// reflection, and swallows the failure per property. A name that does not
// match here is silently dropped from the snapshot, with nothing logged - so
// these names must track DeviceToken's exactly.
public class DeviceTokenVersion : PnBase
{
    public int DeviceTokenId { get; set; }

    public string AppId { get; set; }

    public string InstallationId { get; set; }

    public string FcmToken { get; set; }

    public int SdkSiteId { get; set; }

    public string Platform { get; set; }

    public string AppVersion { get; set; }

    public string AppBuild { get; set; }

    public string DeviceModel { get; set; }

    public string DeviceManufacturer { get; set; }

    public string OsVersion { get; set; }

    public DateTime? LastSeenAt { get; set; }

    public bool TaskReminders { get; set; }

    public bool AppBadge { get; set; }
}
