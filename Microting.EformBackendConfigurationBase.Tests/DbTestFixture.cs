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

namespace Microting.EformBackendConfigurationBase.Tests;

using System;
using System.Collections.Generic;
using System.IO;
using Infrastructure.Data;
using Infrastructure.Data.Factories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

[TestFixture]
public abstract class DbTestFixture
{
    protected BackendConfigurationPnDbContext DbContext;
    private string _connectionString;
    private string _path;
    private const string DatabaseName = "backend-configuration-pn-tests";



    private void GetContext(string connectionStr)
    {
        var contextFactory = new BackendConfigurationPnContextFactory();
        DbContext = contextFactory.CreateDbContext(new[] {connectionStr});

        DbContext.Database.Migrate();
        DbContext.Database.EnsureCreated();
    }

    [SetUp]
    public void Setup()
    {

        _connectionString =
            @$"Server = localhost; port = 3306; Database = {DatabaseName}; user = root; password = secretpassword; Convert Zero Datetime = true;";

        GetContext(_connectionString);

        DbContext.Database.SetCommandTimeout(300);

        try
        {
            ClearDb();
        }
        catch
        {
            DbContext.Database.Migrate();
        }

        DoSetup();
    }

    [TearDown]
    public void TearDown()
    {
        ClearDb();

        ClearFile();

        DbContext.Dispose();
    }

    private void ClearDb()
    {
        var modelNames = new List<string>
        {
            "PropertyWorkers",
            "PropertyWorkerVersions",
            "Properties",
            "PropertieVersions",
            "Areas",
            "AreaVersions",
            "AreaRules",
            "AreaRuleVersions",
            "AreaProperties",
            "AreaPropertyVersions",
            "AreaRuleTranslations",
            "AreaRuleTranslationVersions",
            "AdhocAreas",
            "AdhocAreaVersions",
            "AdhocTags",
            "AdhocTagVersions",
            "AdhocTasks",
            "AdhocTaskVersions",
            "AdhocTaskAssignments",
            "AdhocTaskAssignmentVersions",
            "AdhocTaskAssignmentLogs",
            "AdhocTaskAssignmentLogVersions",
            "AdhocTaskComments",
            "AdhocTaskCommentVersions",
            "AdhocTaskPhotos",
            "AdhocTaskPhotoVersions",
            "AdhocTaskTags",
            "AdhocTaskTagVersions",
            "DeviceTokens",
            "DeviceTokenVersions",
            "ChemicalAlertLogs",
            "ChemicalAlertLogVersions",
            "ChemicalStockEntries",
            "ChemicalStockEntryVersions",
            "ChemicalPlacements",
            "ChemicalPlacementVersions",
            "ChemicalPlaceDetails",
            "ChemicalPlaceDetailVersions",
            "ChemicalPropertySettings",
            "ChemicalPropertySettingsVersions",
            "ChemicalWorkerPermissions",
            "ChemicalWorkerPermissionVersions",
            "InboxAddresses",
            "InboxAddressVersions",
            "InboxSenderRules",
            "InboxSenderRuleVersions",
            "InboxDocuments",
            "InboxDocumentVersions",
            "InboxSuggestions",
            "InboxSuggestionVersions",
            "TailBiteProperties",
            "TailBitePropertyVersions",
            "TailBiteLocations",
            "TailBiteLocationVersions",
            "TailBiteOccupancies",
            "TailBiteOccupancyVersions",
            "TailBiteRegistrations",
            "TailBiteRegistrationVersions",
            "TailBiteRegistrationLocations",
            "TailBiteRegistrationLocationVersions",
            "TailBiteRegistrationPhotos",
            "TailBiteRegistrationPhotoVersions",
            "TailBiteActionTypes",
            "TailBiteActionTypeVersions",
            "TailBiteRegistrationActions",
            "TailBiteRegistrationActionVersions",
            "TailBiteRules",
            "TailBiteRuleVersions",
            "TailBiteOutbreaks",
            "TailBiteOutbreakVersions",
            "TailBiteOutbreakLinks",
            "TailBiteOutbreakLinkVersions",
            "TailBiteRiskAssessments",
            "TailBiteRiskAssessmentVersions",
            "TailBiteAssessmentActions",
            "TailBiteAssessmentActionVersions",
            "FileReadTags",
            "FileReadTagVersions",
            "ArchiveFolderReadTags",
            "ArchiveFolderReadTagVersions",
            "Files",
            "FileVersions",
            "ArchiveFolders",
            "ArchiveFolderVersions",
            "LederAssignments",
            "LederAssignmentVersions",
            "AdhocAreaPlaces",
            "AdhocAreaPlaceVersions",
            "AreaRulePlaces",
            "AreaRulePlaceVersions",
            "SharedAreaSwitchRuns",
            "SharedAreaSwitchRunVersions",
            "WorkerProfiles",
            "WorkerProfileVersions",
            "WorkerGroupSettings",
            "WorkerGroupSettingVersions",
            "WorkerTaskBadgeCounts",
            "AdhocFolders",
            "AdhocFolderVersions",
            "AdhocTaskGroupAssignments",
            "AdhocTaskGroupAssignmentVersions",
            "AdhocTaskEvents",
            "AdhocTaskSeen",
            "AdhocRules",
            "AdhocRuleVersions",
            "AdhocRuleGroups",
            "AdhocRuleGroupVersions",
            "AdhocNotifications",
            "UserNotificationPreferences",
            "UserNotificationPreferenceVersions",
            "PluginConfigurationValues"
        };

        var firstRunNotDone = true;

        foreach (var modelName in modelNames)
        {
            try
            {
                if (firstRunNotDone)
                {
                    DbContext.Database.ExecuteSqlRaw(
                        $"SET FOREIGN_KEY_CHECKS = 0;TRUNCATE `{DatabaseName}`.`{modelName}`");
                }
            }
            catch (Exception ex)
            {
                if (ex.Message == $"Unknown database '{DatabaseName}'")
                {
                    firstRunNotDone = false;
                }
                else
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }

    private void ClearFile()
    {
        _path = System.Reflection.Assembly.GetExecutingAssembly().CodeBase;
        _path = Path.GetDirectoryName(_path)?.Replace(@"file:\", "");

        var picturePath = _path + @"\output\dataFolder\picture\Deleted";

        var diPic = new DirectoryInfo(picturePath);

        try
        {
            foreach (var file in diPic.GetFiles())
            {
                file.Delete();
            }
        }
        catch
        {
            // ignored
        }
    }

    protected virtual void DoSetup()
    {
    }
}