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

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data;

using eFormApi.BasePn.Abstractions;
using eFormApi.BasePn.Infrastructure.Database.Entities;
using Entities;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Extensions.Seed;
using Helpers;

public class BackendConfigurationPnDbContext: DbContext, IPluginDbContext
{
    public BackendConfigurationPnDbContext() { }

    public BackendConfigurationPnDbContext(DbContextOptions<BackendConfigurationPnDbContext> options) : base(options)
    {
    }

    public DbSet<PropertyWorker> PropertyWorkers { get; set; }
    public DbSet<PropertyWorkerVersion> PropertyWorkerVersions { get; set; }

    public DbSet<Property> Properties { get; set; }
    public DbSet<PropertyVersion> PropertieVersions { get; set; }

    public DbSet<Area> Areas { get; set; }
    public DbSet<AreaVersion> AreaVersions { get; set; }

    public DbSet<AreaTranslation> AreaTranslations { get; set; }
    public DbSet<AreaTranslationVersion> AreaTranslationVersions { get; set; }

    public DbSet<AreaRule> AreaRules { get; set; }
    public DbSet<AreaRuleVersion> AreaRuleVersions { get; set; }

    public DbSet<AreaProperty> AreaProperties { get; set; }
    public DbSet<AreaPropertyVersion> AreaPropertyVersions { get; set; }

    public DbSet<AreaRuleTranslation> AreaRuleTranslations { get; set; }
    public DbSet<AreaRuleTranslationVersion> AreaRuleTranslationVersions { get; set; }

    public DbSet<PropertySelectedLanguage> PropertySelectedLanguages { get; set; }
    public DbSet<PropertySelectedLanguageVersion> PropertySelectedLanguageVersions { get; set; }

    public DbSet<AreaRulePlanning> AreaRulePlannings { get; set; }
    public DbSet<AreaRulePlanningVersion> AreaRulesPlanningVersions { get; set; }

    public DbSet<PlanningSite> PlanningSites { get; set; }
    public DbSet<PlanningSiteVersion> PlanningSitesVersions { get; set; }

    public DbSet<AreaRuleInitialField> AreaRuleInitialFields { get; set; }

    public DbSet<AreaInitialField> AreaInitialFields { get; set; }
    public DbSet<AreaInitialFieldVersion> AreaInitialFieldVersions { get; set; }

    public DbSet<ProperyAreaFolder> ProperyAreaFolders { get; set; }
    public DbSet<ProperyAreaFolderVersion> ProperyAreaFolderVersions { get; set; }

    public DbSet<Compliance> Compliances { get; set; }
    public DbSet<ComplianceVersion> ComplianceVersions { get; set; }

    public DbSet<WorkorderCase> WorkorderCases { get; set; }
    public DbSet<WorkorderCaseVersion> WorkorderCaseVersions { get; set; }

    public DbSet<WorkorderCaseImage> WorkorderCaseImages { get; set; }
    public DbSet<WorkorderCaseImageVersion> WorkorderCaseImageVersions { get; set; }

    public DbSet<PoolHour> PoolHours { get; set; }
    public DbSet<PoolHourVersion> PoolHourVersions { get; set; }

    public DbSet<PoolAccident> PoolAccidents { get; set; }
    public DbSet<PoolAccidentVersion> PoolAccidentVersions { get; set; }

    public DbSet<PoolHourResult> PoolHourResults { get; set; }
    public DbSet<PoolHourResultVersion> PoolHourResultVersions { get; set; }

    public DbSet<PoolHistorySite> PoolHistorySites { get; set; }
    public DbSet<PoolHistorySiteVersion> PoolHistorySiteVersions { get; set; }

    public DbSet<Email> Emails { get; set; }
    public DbSet<EmailVersion> EmailVersions { get; set; }

    public DbSet<EmailAttachment> EmailAttachments { get; set; }
    public DbSet<EmailAttachmentVersion> EmailAttachmentVersions { get; set; }

    public DbSet<File> Files { get; set; }
    public DbSet<FileVersion> FileVersions { get; set; }

    public DbSet<FileTag> FileTags { get; set; }
    public DbSet<FileTagVersion> FileTagVersions { get; set; }

    public DbSet<FileTags> FilesTags { get; set; }
    public DbSet<FileTagsVersion> FilesTagsVersions { get; set; }

    public DbSet<ArchiveFolder> ArchiveFolders { get; set; }
    public DbSet<ArchiveFolderVersion> ArchiveFolderVersions { get; set; }

    public DbSet<ArchiveFolderReadTag> ArchiveFolderReadTags { get; set; }
    public DbSet<ArchiveFolderReadTagVersion> ArchiveFolderReadTagVersions { get; set; }

    public DbSet<FileReadTag> FileReadTags { get; set; }
    public DbSet<FileReadTagVersion> FileReadTagVersions { get; set; }

    public DbSet<InboxAddress> InboxAddresses { get; set; }
    public DbSet<InboxAddressVersion> InboxAddressVersions { get; set; }
    public DbSet<InboxSenderRule> InboxSenderRules { get; set; }
    public DbSet<InboxSenderRuleVersion> InboxSenderRuleVersions { get; set; }
    public DbSet<InboxDocument> InboxDocuments { get; set; }
    public DbSet<InboxDocumentVersion> InboxDocumentVersions { get; set; }
    public DbSet<InboxSuggestion> InboxSuggestions { get; set; }
    public DbSet<InboxSuggestionVersion> InboxSuggestionVersions { get; set; }

    public DbSet<UploadedData> UploadedDatas { get; set; }
    public DbSet<UploadedDataVersion> UploadedDataVersions { get; set; }

    public DbSet<PropertyFile> PropertyFiles { get; set; }
    public DbSet<PropertyFileVersion> PropertyFileVersions { get; set; }

    public DbSet<TaskTrackerColumn> TaskTrackerColumns { get; set; }
    public DbSet<TaskTrackerColumnVersion> TaskTrackerColumnVersions { get; set; }

    public DbSet<AreaRulePlanningTag> AreaRulePlanningTags { get; set; }
    public DbSet<AreaRulePlanningTagVersion> AreaRulePlanningTagVersion { get; set; }

    public DbSet<AreaRulePlanningWorkerTag> AreaRulePlanningWorkerTags { get; set; }
    public DbSet<AreaRulePlanningWorkerTagVersion> AreaRulePlanningWorkerTagVersion { get; set; }

    public DbSet<AreaRulePlanningFile> AreaRulePlanningFiles { get; set; }
    public DbSet<AreaRulePlanningFileVersion> AreaRulePlanningFileVersions { get; set; }

    public DbSet<GoogleOAuthToken> GoogleOAuthTokens { get; set; }
    public DbSet<GoogleOAuthTokenVersion> GoogleOAuthTokenVersions { get; set; }

    public DbSet<DriveWatchChannel> DriveWatchChannels { get; set; }
    public DbSet<DriveWatchChannelVersion> DriveWatchChannelVersions { get; set; }

    public DbSet<CalendarConfiguration> CalendarConfigurations { get; set; }

    public DbSet<CalendarBoard> CalendarBoards { get; set; }

    public DbSet<CalendarOccurrenceException> CalendarOccurrenceExceptions { get; set; }

    public DbSet<CalendarOccurrenceExceptionSite> CalendarOccurrenceExceptionSites { get; set; }

    // common tables
    public DbSet<PluginConfigurationValue> PluginConfigurationValues { get; set; }
    public DbSet<PluginConfigurationValueVersion> PluginConfigurationValueVersions { get; set; }
    public DbSet<PluginPermission> PluginPermissions { get; set; }
    public DbSet<PluginGroupPermission> PluginGroupPermissions { get; set; }
    public DbSet<PluginGroupPermissionVersion> PluginGroupPermissionVersions { get; set; }

    public DbSet<AdhocArea> AdhocAreas { get; set; }
    public DbSet<AdhocAreaVersion> AdhocAreaVersions { get; set; }
    public DbSet<AdhocTag> AdhocTags { get; set; }
    public DbSet<AdhocTagVersion> AdhocTagVersions { get; set; }

    public DbSet<AdhocTaskEntity> AdhocTasks { get; set; }
    public DbSet<AdhocTaskEntityVersion> AdhocTaskVersions { get; set; }

    public DbSet<AdhocTaskAssignment> AdhocTaskAssignments { get; set; }
    public DbSet<AdhocTaskAssignmentVersion> AdhocTaskAssignmentVersions { get; set; }

    public DbSet<AdhocTaskAssignmentLog> AdhocTaskAssignmentLogs { get; set; }
    public DbSet<AdhocTaskAssignmentLogVersion> AdhocTaskAssignmentLogVersions { get; set; }

    public DbSet<AdhocTaskComment> AdhocTaskComments { get; set; }
    public DbSet<AdhocTaskCommentVersion> AdhocTaskCommentVersions { get; set; }

    public DbSet<AdhocTaskPhoto> AdhocTaskPhotos { get; set; }
    public DbSet<AdhocTaskPhotoVersion> AdhocTaskPhotoVersions { get; set; }

    public DbSet<AdhocTaskTag> AdhocTaskTags { get; set; }
    public DbSet<AdhocTaskTagVersion> AdhocTaskTagVersions { get; set; }

    // Adhoc M6 (AddAdhocM6Schema). Events, seen and notifications are append-only/outbox tables
    // without Version tables.
    public DbSet<AdhocFolder> AdhocFolders { get; set; }
    public DbSet<AdhocFolderVersion> AdhocFolderVersions { get; set; }
    public DbSet<AdhocTaskGroupAssignment> AdhocTaskGroupAssignments { get; set; }
    public DbSet<AdhocTaskGroupAssignmentVersion> AdhocTaskGroupAssignmentVersions { get; set; }
    public DbSet<AdhocTaskEvent> AdhocTaskEvents { get; set; }
    public DbSet<AdhocTaskSeen> AdhocTaskSeen { get; set; }
    public DbSet<AdhocRule> AdhocRules { get; set; }
    public DbSet<AdhocRuleVersion> AdhocRuleVersions { get; set; }
    public DbSet<AdhocRuleGroup> AdhocRuleGroups { get; set; }
    public DbSet<AdhocRuleGroupVersion> AdhocRuleGroupVersions { get; set; }
    public DbSet<AdhocNotification> AdhocNotifications { get; set; }
    public DbSet<UserNotificationPreference> UserNotificationPreferences { get; set; }
    public DbSet<UserNotificationPreferenceVersion> UserNotificationPreferenceVersions { get; set; }

    public DbSet<DeviceToken> DeviceTokens { get; set; }
    public DbSet<DeviceTokenVersion> DeviceTokenVersions { get; set; }
    public DbSet<LederAssignment> LederAssignments { get; set; }
    public DbSet<LederAssignmentVersion> LederAssignmentVersions { get; set; }

    public DbSet<ChemicalPlaceDetail> ChemicalPlaceDetails { get; set; }
    public DbSet<ChemicalPlaceDetailVersion> ChemicalPlaceDetailVersions { get; set; }
    public DbSet<ChemicalPlacement> ChemicalPlacements { get; set; }
    public DbSet<ChemicalPlacementVersion> ChemicalPlacementVersions { get; set; }
    public DbSet<ChemicalStockEntry> ChemicalStockEntries { get; set; }
    public DbSet<ChemicalStockEntryVersion> ChemicalStockEntryVersions { get; set; }
    public DbSet<ChemicalPropertySettings> ChemicalPropertySettings { get; set; }
    public DbSet<ChemicalPropertySettingsVersion> ChemicalPropertySettingsVersions { get; set; }
    public DbSet<ChemicalWorkerPermission> ChemicalWorkerPermissions { get; set; }
    public DbSet<ChemicalWorkerPermissionVersion> ChemicalWorkerPermissionVersions { get; set; }
    public DbSet<ChemicalAlertLog> ChemicalAlertLogs { get; set; }
    public DbSet<ChemicalAlertLogVersion> ChemicalAlertLogVersions { get; set; }
    public DbSet<TailBiteProperty> TailBiteProperties { get; set; }
    public DbSet<TailBitePropertyVersion> TailBitePropertyVersions { get; set; }
    public DbSet<TailBiteOccupancy> TailBiteOccupancies { get; set; }
    public DbSet<TailBiteOccupancyVersion> TailBiteOccupancyVersions { get; set; }
    public DbSet<TailBiteRegistration> TailBiteRegistrations { get; set; }
    public DbSet<TailBiteRegistrationVersion> TailBiteRegistrationVersions { get; set; }
    public DbSet<TailBiteRegistrationLocation> TailBiteRegistrationLocations { get; set; }
    public DbSet<TailBiteRegistrationLocationVersion> TailBiteRegistrationLocationVersions { get; set; }
    public DbSet<TailBiteRegistrationPhoto> TailBiteRegistrationPhotos { get; set; }
    public DbSet<TailBiteRegistrationPhotoVersion> TailBiteRegistrationPhotoVersions { get; set; }
    public DbSet<TailBiteActionType> TailBiteActionTypes { get; set; }
    public DbSet<TailBiteActionTypeVersion> TailBiteActionTypeVersions { get; set; }
    public DbSet<TailBiteRegistrationAction> TailBiteRegistrationActions { get; set; }
    public DbSet<TailBiteRegistrationActionVersion> TailBiteRegistrationActionVersions { get; set; }
    public DbSet<TailBiteRule> TailBiteRules { get; set; }
    public DbSet<TailBiteRuleVersion> TailBiteRuleVersions { get; set; }
    public DbSet<TailBiteOutbreak> TailBiteOutbreaks { get; set; }
    public DbSet<TailBiteOutbreakVersion> TailBiteOutbreakVersions { get; set; }
    public DbSet<TailBiteOutbreakLink> TailBiteOutbreakLinks { get; set; }
    public DbSet<TailBiteOutbreakLinkVersion> TailBiteOutbreakLinkVersions { get; set; }
    public DbSet<TailBiteRiskAssessment> TailBiteRiskAssessments { get; set; }
    public DbSet<TailBiteRiskAssessmentVersion> TailBiteRiskAssessmentVersions { get; set; }
    public DbSet<TailBiteAssessmentAction> TailBiteAssessmentActions { get; set; }
    public DbSet<TailBiteAssessmentActionVersion> TailBiteAssessmentActionVersions { get; set; }

    // Append-only change feed, hard-deleted after 24 h (see TaskChangeFeed).
    public DbSet<TaskChangeFeedEntry> TaskChangeFeedEntries { get; set; }

    // Task reminder outbox, hard-deleted after 30 days (see TaskNotificationOutbox).
    public DbSet<TaskNotification> TaskNotifications { get; set; }

    // One row per worker: the open task count for the app-icon badge, updated in place, never deleted.
    public DbSet<WorkerTaskBadgeCount> WorkerTaskBadgeCounts { get; set; }

    // Push notification send log, hard-deleted after one year (see NotificationSendLog and
    // NotificationSendLogRetention).
    public DbSet<NotificationDispatch> NotificationDispatches { get; set; }
    public DbSet<NotificationDispatchDeviceFailure> NotificationDispatchDeviceFailures { get; set; }
    public DbSet<SilentPushDailyCount> SilentPushDailyCounts { get; set; }

    // Compliance templates (AddControlTemplates): folders, templates, their field keys, field rules and the
    // markers of manually edited translations.
    public DbSet<ControlFolder> ControlFolders { get; set; }
    public DbSet<ControlFolderVersion> ControlFolderVersions { get; set; }
    public DbSet<ControlTemplate> ControlTemplates { get; set; }
    public DbSet<ControlTemplateVersion> ControlTemplateVersions { get; set; }
    public DbSet<ControlTemplateField> ControlTemplateFields { get; set; }
    public DbSet<ControlTemplateFieldVersion> ControlTemplateFieldVersions { get; set; }
    public DbSet<FieldRule> FieldRules { get; set; }
    public DbSet<FieldRuleVersion> FieldRuleVersions { get; set; }
    public DbSet<ControlTranslationEdit> ControlTranslationEdits { get; set; }
    public DbSet<ControlTranslationEditVersion> ControlTranslationEditVersions { get; set; }

    // Control sets (AddControlSets): sets of compliance templates and where each template applies.
    public DbSet<ControlSet> ControlSets { get; set; }
    public DbSet<ControlSetVersion> ControlSetVersions { get; set; }
    public DbSet<ControlSetTemplate> ControlSetTemplates { get; set; }
    public DbSet<ControlSetTemplateVersion> ControlSetTemplateVersions { get; set; }

    // Shared places (AddPropertyLocations): stables, rooms and outdoor areas, and the modules using them.
    public DbSet<PropertyLocation> PropertyLocations { get; set; }
    public DbSet<PropertyLocationVersion> PropertyLocationVersions { get; set; }
    public DbSet<PropertyLocationModule> PropertyLocationModules { get; set; }
    public DbSet<PropertyLocationModuleVersion> PropertyLocationModuleVersions { get; set; }

    // Rollouts (AddControlRollouts): rollouts, their properties and runs, the tasks they made, and template drafts.
    public DbSet<ControlRollout> ControlRollouts { get; set; }
    public DbSet<ControlRolloutVersion> ControlRolloutVersions { get; set; }
    public DbSet<ControlRolloutProperty> ControlRolloutProperties { get; set; }
    public DbSet<ControlRolloutPropertyVersion> ControlRolloutPropertyVersions { get; set; }
    public DbSet<ControlRolloutRun> ControlRolloutRuns { get; set; }
    public DbSet<ControlRolloutRunVersion> ControlRolloutRunVersions { get; set; }
    public DbSet<ControlRolloutTemplate> ControlRolloutTemplates { get; set; }
    public DbSet<ControlRolloutTemplateVersion> ControlRolloutTemplateVersions { get; set; }
    public DbSet<ControlTaskLink> ControlTaskLinks { get; set; }
    public DbSet<ControlTaskLinkVersion> ControlTaskLinkVersions { get; set; }
    public DbSet<ControlTemplateDraft> ControlTemplateDrafts { get; set; }
    public DbSet<ControlTemplateDraftVersion> ControlTemplateDraftVersions { get; set; }

    // Own points (AddControlOwnPoints): an administrator's own points on one control.
    public DbSet<ControlOwnPointForm> ControlOwnPointForms { get; set; }
    public DbSet<ControlOwnPointFormVersion> ControlOwnPointFormVersions { get; set; }

    // Rule hits (AddControlRuleHits): the consequences of an answer on a round, and their follow-ups and reminders.
    public DbSet<ControlRuleHit> ControlRuleHits { get; set; }
    public DbSet<ControlRuleHitVersion> ControlRuleHitVersions { get; set; }

    // Office registrations (AddControlOfficeRegistrations): rounds the office registered for a worker.
    public DbSet<ControlOfficeRegistration> ControlOfficeRegistrations { get; set; }
    public DbSet<ControlOfficeRegistrationVersion> ControlOfficeRegistrationVersions { get; set; }

    // Miljøtilsyn setup (MiljoetilsynSetup, E3): the elements switched on per property, and the slurry tanks.
    public DbSet<ControlSetupElement> ControlSetupElements { get; set; }
    public DbSet<ControlSetupElementVersion> ControlSetupElementVersions { get; set; }
    public DbSet<PropertyTank> PropertyTanks { get; set; }
    public DbSet<PropertyTankVersion> PropertyTankVersions { get; set; }

    // Shared calendar links (AddSharedCalendarLinks): show-only calendar links per property.
    public DbSet<SharedCalendarLink> SharedCalendarLinks { get; set; }
    public DbSet<SharedCalendarLinkVersion> SharedCalendarLinkVersions { get; set; }

    // Shared calendar sets (AddSharedCalendarSets): the control sets chosen for a property's calendar.
    public DbSet<SharedCalendarSet> SharedCalendarSets { get; set; }
    public DbSet<SharedCalendarSetVersion> SharedCalendarSetVersions { get; set; }

    // Saved control reports (AddControlReports): the settings of a report and the archive file kept per property and year.
    public DbSet<ControlReport> ControlReports { get; set; }
    public DbSet<ControlReportVersion> ControlReportVersions { get; set; }
    public DbSet<ControlReportFile> ControlReportFiles { get; set; }
    public DbSet<ControlReportFileVersion> ControlReportFileVersions { get; set; }

    // Area types (AreaTypes): the customer's types of areas and their default modules.
    public DbSet<AreaType> AreaTypes { get; set; }
    public DbSet<AreaTypeVersion> AreaTypeVersions { get; set; }
    public DbSet<AreaTypeModule> AreaTypeModules { get; set; }
    public DbSet<AreaTypeModuleVersion> AreaTypeModuleVersions { get; set; }

    // Compliance (ny) Medarbejdere (N4): per-worker fields, the role lookup and per-group settings.
    public DbSet<WorkerProfile> WorkerProfiles { get; set; }
    public DbSet<WorkerProfileVersion> WorkerProfileVersions { get; set; }
    public DbSet<WorkerFunctionChoice> WorkerFunctionChoices { get; set; }
    public DbSet<WorkerFunctionChoiceVersion> WorkerFunctionChoiceVersions { get; set; }
    public DbSet<WorkerRole> WorkerRoles { get; set; }
    public DbSet<WorkerRoleVersion> WorkerRoleVersions { get; set; }
    public DbSet<WorkerGroupSetting> WorkerGroupSettings { get; set; }
    public DbSet<WorkerGroupSettingVersion> WorkerGroupSettingVersions { get; set; }

    // Compliance (ny) R4: the shared area of an Adhoc task made from Compliance (ny).
    public DbSet<AdhocTaskPlace> AdhocTaskPlaces { get; set; }
    public DbSet<AdhocTaskPlaceVersion> AdhocTaskPlaceVersions { get; set; }

    // Compliance (ny) logbooks (AddLogbooks): a logbook placed on a property, and its entries.
    public DbSet<LogbookPlacement> LogbookPlacements { get; set; }
    public DbSet<LogbookPlacementVersion> LogbookPlacementVersions { get; set; }
    public DbSet<LogbookEntry> LogbookEntries { get; set; }
    public DbSet<LogbookEntryVersion> LogbookEntryVersions { get; set; }

    private static readonly ValueConverter<DateTime, DateTime> UtcConverter =
        new(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    private static readonly ValueConverter<DateTime?, DateTime?> NullableUtcConverter =
        new(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Compliance>()
            .HasIndex(e => new { e.PlanningId, e.Deadline })
            .IsUnique();

        modelBuilder.Entity<CalendarOccurrenceException>()
            .HasIndex(e => new { e.AreaRulePlanningId, e.OriginalDate })
            .IsUnique();

        // Identity: one row per app install. Not filtered on WorkflowState
        // (no HasFilter), so it also constrains soft-deleted rows - consumers
        // must upsert rather than Create(). See DeviceToken's doc comment.
        modelBuilder.Entity<DeviceToken>()
            .HasIndex(e => new { e.AppId, e.InstallationId })
            .IsUnique();

        // Send-path query: tokens for one app and one site, still live.
        modelBuilder.Entity<DeviceToken>()
            .HasIndex(e => new { e.AppId, e.SdkSiteId, e.WorkflowState });

        // Prune-by-token after an FCM permanent failure.
        modelBuilder.Entity<DeviceToken>()
            .HasIndex(e => e.FcmToken);

        // One row per site (D-L15) and, for legacy rows, one per login (D-L13). Both unfiltered, so removed rows
        // count too (see LederAssignment). Unique indexes on nullable columns allow many NULLs.
        modelBuilder.Entity<LederAssignment>()
            .HasIndex(e => e.SiteId)
            .IsUnique();
        modelBuilder.Entity<LederAssignment>()
            .HasIndex(e => e.EformUserId)
            .IsUnique();

        // A hub retry after a timeout must not create a second inbox row.
        modelBuilder.Entity<InboxDocument>()
            .HasIndex(e => e.HubDocumentId)
            .IsUnique();

        // Inbox list query: live documents by status.
        modelBuilder.Entity<InboxDocument>()
            .HasIndex(e => new { e.Status, e.WorkflowState });

        modelBuilder.Entity<InboxAddress>()
            .HasIndex(e => e.TokenHash)
            .IsUnique();

        modelBuilder.Entity<InboxSuggestion>()
            .HasOne(x => x.InboxDocument)
            .WithMany(x => x.Suggestions)
            .HasForeignKey(x => x.InboxDocumentId);

        // Archive folders (max 2 levels, enforced in the plugin). All FKs are Restrict:
        // folders and files are soft-deleted, never removed with DELETE.
        modelBuilder.Entity<ArchiveFolder>().HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<File>().HasOne(x => x.Folder)
            .WithMany(x => x.Files)
            .HasForeignKey(x => x.FolderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ArchiveFolderReadTag>().HasOne(x => x.ArchiveFolder)
            .WithMany(x => x.ReadTags)
            .HasForeignKey(x => x.ArchiveFolderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ArchiveFolderReadTag>().HasIndex(e => e.SdkTagId);

        modelBuilder.Entity<FileReadTag>().HasOne(x => x.File)
            .WithMany(x => x.ReadTags)
            .HasForeignKey(x => x.FileId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FileReadTag>().HasIndex(e => e.SdkTagId);

        // flutter-chemistry inventory (spec §5.1).
        modelBuilder.Entity<ChemicalPlacement>()
            .HasIndex(e => new { e.PropertyLocationId, e.RemovedAt });

        modelBuilder.Entity<ChemicalPlacement>()
            .HasIndex(e => e.ChemicalId);

        modelBuilder.Entity<ChemicalStockEntry>().Property(e => e.Amount).HasPrecision(18, 3);
        modelBuilder.Entity<ChemicalStockEntry>().Property(e => e.ContainerSize).HasPrecision(18, 3);
        modelBuilder.Entity<ChemicalStockEntryVersion>().Property(e => e.Amount).HasPrecision(18, 3);
        modelBuilder.Entity<ChemicalStockEntryVersion>().Property(e => e.ContainerSize).HasPrecision(18, 3);

        // One settings row per property, soft-deleted rows included: upsert.
        modelBuilder.Entity<ChemicalPropertySettings>()
            .HasIndex(e => e.PropertyId)
            .IsUnique();

        // One permission row per (property, worker), soft-deleted rows included: upsert.
        modelBuilder.Entity<ChemicalWorkerPermission>()
            .HasIndex(e => new { e.PropertyId, e.WorkerId })
            .IsUnique();

        modelBuilder.Entity<ChemicalWorkerPermission>()
            .HasIndex(e => e.WorkerId);

        // Dedupe lookup for the alert jobs (not unique: the digest repeats weekly).
        modelBuilder.Entity<ChemicalAlertLog>()
            .HasIndex(e => new { e.PlacementId, e.Threshold, e.DeadlineKind, e.Channel });

        modelBuilder.Entity<AreaRuleTranslation>().HasOne(x => x.AreaRule)
            .WithMany(x => x.AreaRuleTranslations)
            .HasForeignKey(x => x.AreaRuleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PropertySelectedLanguage>().HasOne(x => x.Property)
            .WithMany(x => x.SelectedLanguages)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProperyAreaFolder>().HasOne(x => x.AreaProperty)
            .WithMany(x => x.ProperyAreaFolders)
            .HasForeignKey(x => x.ProperyAreaAsignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // The web plugin looks tasks up by ItemPlanningId after task writes, and occurrences join on it.
        // Non-unique: several tasks may share a planning; 0 means not deployed yet.
        modelBuilder.Entity<AreaRulePlanning>().HasIndex(e => e.ItemPlanningId);

        modelBuilder.Entity<AreaRulePlanning>().HasOne(x => x.AreaRule)
            .WithMany(x => x.AreaRulesPlannings)
            .HasForeignKey(x => x.AreaRuleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AreaRule>().HasOne(x => x.Area)
            .WithMany(x => x.AreaRules)
            .HasForeignKey(x => x.AreaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PlanningSite>().HasOne(x => x.AreaRulePlanning)
            .WithMany(x => x.PlanningSites)
            .HasForeignKey(x => x.AreaRulePlanningsId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PropertyWorker>().HasOne(x => x.Property)
            .WithMany(x => x.PropertyWorkers)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AreaProperty>().HasOne(x => x.Area)
            .WithMany(x => x.AreaProperties)
            .HasForeignKey(x => x.AreaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AreaProperty>().HasOne(x => x.Property)
            .WithMany(x => x.AreaProperties)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkorderCase>().HasOne(x => x.PropertyWorker)
            .WithMany(x => x.WorkorderCases)
            .HasForeignKey(x => x.PropertyWorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AreaRulePlanningTag>().HasOne(x => x.AreaRulePlanning)
            .WithMany(x => x.AreaRulePlanningTags)
            .HasForeignKey(x => x.AreaRulePlanningId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AreaRulePlanningWorkerTag>().HasOne(x => x.AreaRulePlanning)
            .WithMany(x => x.AreaRulePlanningWorkerTags)
            .HasForeignKey(x => x.AreaRulePlanningId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AreaRulePlanningFile>().HasOne(x => x.AreaRulePlanning)
            .WithMany(x => x.AreaRulePlanningFiles)
            .HasForeignKey(x => x.AreaRulePlanningId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AreaRulePlanningFile>().HasOne(x => x.GoogleOAuthToken)
            .WithMany(x => x.AreaRulePlanningFiles)
            .HasForeignKey(x => x.GoogleOAuthTokenId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DriveWatchChannel>().HasOne(x => x.GoogleOAuthToken)
            .WithMany(x => x.DriveWatchChannels)
            .HasForeignKey(x => x.GoogleOAuthTokenId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TailBiteProperty>().HasIndex(e => e.PropertyId).IsUnique();
        modelBuilder.Entity<TailBiteOccupancy>().HasIndex(e => new { e.PropertyLocationId, e.ValidFrom });
        modelBuilder.Entity<TailBiteRegistration>().HasIndex(e => e.ClientUuid).IsUnique();
        modelBuilder.Entity<TailBiteRegistration>().HasIndex(e => e.LegacyCaseId).IsUnique();
        modelBuilder.Entity<TailBiteRegistration>().HasIndex(e => new { e.PropertyId, e.EffectiveAt });
        modelBuilder.Entity<TailBiteRegistrationLocation>().HasIndex(e => new { e.RegistrationId, e.PropertyLocationId }).IsUnique();
        modelBuilder.Entity<TailBiteRegistrationLocation>().HasIndex(e => e.PropertyLocationId);
        modelBuilder.Entity<TailBiteRegistrationPhoto>().HasIndex(e => e.PhotoUuid).IsUnique();
        modelBuilder.Entity<TailBiteRegistrationPhoto>().HasIndex(e => e.RegistrationClientUuid);
        modelBuilder.Entity<TailBiteActionType>().HasIndex(e => new { e.PropertyId, e.Code }).IsUnique();
        modelBuilder.Entity<TailBiteRegistrationAction>().HasIndex(e => e.RegistrationId);
        modelBuilder.Entity<TailBiteRule>().HasIndex(e => e.PropertyLocationId);
        modelBuilder.Entity<TailBiteOutbreak>()
            .Property<int?>("OpenKey")
            .HasComputedColumnSql(
                "CASE WHEN `ClosedAt` IS NULL AND COALESCE(`WorkflowState`, '') <> 'removed' THEN `PropertyLocationId` ELSE NULL END",
                stored: true);
        modelBuilder.Entity<TailBiteOutbreak>().HasIndex("OpenKey").IsUnique();
        modelBuilder.Entity<TailBiteOutbreak>().HasIndex(e => new { e.PropertyId, e.ClosedAt });
        modelBuilder.Entity<TailBiteOutbreakLink>().HasIndex(e => new { e.OutbreakId, e.RegistrationLocationId }).IsUnique();
        modelBuilder.Entity<TailBiteOutbreakLink>().HasIndex(e => e.RegistrationLocationId);
        modelBuilder.Entity<TailBiteRiskAssessment>().HasIndex(e => e.OutbreakId).IsUnique();
        modelBuilder.Entity<TailBiteAssessmentAction>().HasIndex(e => e.AssessmentId);
        modelBuilder.Entity<TailBiteRegistrationLocation>().HasOne<TailBiteRegistration>().WithMany().HasForeignKey(e => e.RegistrationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TailBiteRegistrationAction>().HasOne<TailBiteRegistration>().WithMany().HasForeignKey(e => e.RegistrationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TailBiteOutbreakLink>().HasOne<TailBiteOutbreak>().WithMany().HasForeignKey(e => e.OutbreakId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TailBiteOutbreakLink>().HasOne<TailBiteRegistrationLocation>().WithMany().HasForeignKey(e => e.RegistrationLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TailBiteRiskAssessment>().HasOne<TailBiteOutbreak>().WithMany().HasForeignKey(e => e.OutbreakId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TailBiteAssessmentAction>().HasOne<TailBiteRiskAssessment>().WithMany().HasForeignKey(e => e.AssessmentId).OnDelete(DeleteBehavior.Restrict);

        // Serves the 24 h clean-up and the reader's overlap window.
        modelBuilder.Entity<TaskChangeFeedEntry>().HasIndex(e => e.CreatedAt);

        // Task reminders. One reminder per worker, task, day, planned time and kind; planning inserts
        // ignore duplicates on this key. Named explicitly: EF's generated name exceeds MariaDB's 64
        // characters and would be truncated.
        modelBuilder.Entity<TaskNotification>()
            .HasIndex(e => new { e.SdkSiteId, e.AreaRulePlanningId, e.PlanDayKey, e.PlannedStartUtc, e.Kind })
            .IsUnique()
            .HasDatabaseName("UX_TaskNotifications_Site_Task_Day_Start_Kind");
        // The deliverer's due query.
        modelBuilder.Entity<TaskNotification>().HasIndex(e => new { e.State, e.NextAttemptAtUtc });
        // The planner's diff, per property and day.
        modelBuilder.Entity<TaskNotification>().HasIndex(e => new { e.PropertyId, e.PlanDayKey });
        // The 30-day clean-up.
        modelBuilder.Entity<TaskNotification>().HasIndex(e => e.CreatedAtUtc);
        // The notification log's list, which filters on SendAtUtc and State.
        modelBuilder.Entity<TaskNotification>().HasIndex(e => new { e.SendAtUtc, e.State });
        // App-icon badge: one row per worker.
        modelBuilder.Entity<WorkerTaskBadgeCount>()
            .HasIndex(e => e.SdkSiteId)
            .IsUnique()
            .HasDatabaseName("UX_WorkerTaskBadgeCounts_SdkSiteId");

        // Adhoc M6 (AddAdhocM6Schema, spec §4). Default index names; all fit MariaDB's 64 characters.
        // Folders are soft-deleted, so their FKs are Restrict; the task children keep EF's cascade, as
        // the older Adhoc children do.
        modelBuilder.Entity<AdhocTaskEntity>().HasIndex(e => e.UpdatedAt);
        modelBuilder.Entity<AdhocTaskEntity>().HasIndex(e => new { e.Status, e.PropertyId });
        modelBuilder.Entity<AdhocTaskEntity>().HasIndex(e => e.FolderId);
        // Idempotent create. Unique indexes allow many NULLs, so old clients without a key still insert.
        modelBuilder.Entity<AdhocTaskEntity>().HasIndex(e => new { e.CreatedByWorkerId, e.ClientRequestId }).IsUnique();
        // An instant (spec §8: all instants are UTC); the other AdhocTasks times keep their legacy reading.
        modelBuilder.Entity<AdhocTaskEntity>().Property(e => e.PurgeAfter).HasConversion(NullableUtcConverter);
        modelBuilder.Entity<AdhocTaskEntity>().HasOne(x => x.Folder)
            .WithMany()
            .HasForeignKey(x => x.FolderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Declared explicitly: the unique index below starts with AdhocTaskId, and EF would otherwise
        // drop this FK index, which is not additive.
        modelBuilder.Entity<AdhocTaskComment>().HasIndex(e => e.AdhocTaskId);
        modelBuilder.Entity<AdhocTaskComment>()
            .HasIndex(e => new { e.AdhocTaskId, e.AuthorWorkerId, e.ClientRequestId }).IsUnique();

        modelBuilder.Entity<AdhocFolder>().HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AdhocFolder>().HasIndex(e => new { e.ParentId, e.SortOrder });

        modelBuilder.Entity<AdhocTaskGroupAssignment>().HasIndex(e => e.AdhocTaskId);
        modelBuilder.Entity<AdhocTaskGroupAssignment>().HasIndex(e => e.WorkerTagId);

        modelBuilder.Entity<AdhocTaskEvent>().HasIndex(e => new { e.AdhocTaskId, e.OccurredAt });
        modelBuilder.Entity<AdhocTaskEvent>().HasIndex(e => new { e.AdhocTaskId, e.ClientRequestId }).IsUnique();

        modelBuilder.Entity<AdhocTaskSeen>().HasIndex(e => new { e.AdhocTaskId, e.SiteId }).IsUnique();

        modelBuilder.Entity<AdhocRule>().HasIndex(e => e.Key).IsUnique();
        modelBuilder.Entity<AdhocRuleGroup>().HasIndex(e => new { e.AdhocRuleId, e.WorkerTagId }).IsUnique();

        modelBuilder.Entity<AdhocNotification>().HasIndex(e => e.DedupeKey).IsUnique();
        modelBuilder.Entity<AdhocNotification>().HasIndex(e => new { e.Status, e.NextAttemptAt });

        // One row per (worker site, app) and one per web user; unfiltered, so removed rows count (upsert, as
        // DeviceToken). The column defaults are UserNotificationPreferenceDefaults, so a row inserted without
        // them reads back as the defaults. ValueGeneratedNever: EF always writes the CLR value (a false is not
        // swapped for a database default of true).
        var prefs = modelBuilder.Entity<UserNotificationPreference>();
        prefs.HasIndex(e => new { e.SdkSiteId, e.AppId }).IsUnique();
        prefs.HasIndex(e => e.EformUserId).IsUnique();
        prefs.Property(e => e.QuietHoursEnabled).HasDefaultValue(UserNotificationPreferenceDefaults.QuietHoursEnabled).ValueGeneratedNever();
        prefs.Property(e => e.QuietStartMinutes).HasDefaultValue(UserNotificationPreferenceDefaults.QuietStartMinutes).ValueGeneratedNever();
        prefs.Property(e => e.QuietEndMinutes).HasDefaultValue(UserNotificationPreferenceDefaults.QuietEndMinutes).ValueGeneratedNever();
        prefs.Property(e => e.NewTaskEnabled).HasDefaultValue(UserNotificationPreferenceDefaults.NewTaskEnabled).ValueGeneratedNever();
        prefs.Property(e => e.CommentEnabled).HasDefaultValue(UserNotificationPreferenceDefaults.CommentEnabled).ValueGeneratedNever();
        prefs.Property(e => e.CompletedEnabled).HasDefaultValue(UserNotificationPreferenceDefaults.CompletedEnabled).ValueGeneratedNever();
        prefs.Property(e => e.OverdueEnabled).HasDefaultValue(UserNotificationPreferenceDefaults.OverdueEnabled).ValueGeneratedNever();
        prefs.Property(e => e.GpsOnCompletion).HasDefaultValue(UserNotificationPreferenceDefaults.GpsOnCompletion).ValueGeneratedNever();
        prefs.Property(e => e.EmailMode).HasDefaultValue(UserNotificationPreferenceDefaults.EmailMode).ValueGeneratedNever();

        // Push notification send log (AddNotificationSendLog). Log rows only: the device failures
        // cascade with their dispatch. The FK is named explicitly: EF's generated name exceeds
        // MariaDB's 64 characters. TaskNotificationId and DeviceTokenId deliberately have no FK.
        var dispatches = modelBuilder.Entity<NotificationDispatch>();
        dispatches.HasIndex(e => e.DispatchedAtUtc);
        dispatches.HasIndex(e => new { e.SdkSiteId, e.DispatchedAtUtc });
        dispatches.HasIndex(e => new { e.Kind, e.DispatchedAtUtc });
        dispatches.HasIndex(e => e.TaskNotificationId);
        dispatches.HasMany(e => e.DeviceFailures)
            .WithOne()
            .HasForeignKey(e => e.NotificationDispatchId)
            .HasConstraintName("FK_NotificationDispatchDeviceFailures_DispatchId")
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<NotificationDispatchDeviceFailure>().HasIndex(e => e.DeviceTokenId);
        // One row per UTC day, site, kind and app; also serves the one-year clean-up.
        modelBuilder.Entity<SilentPushDailyCount>()
            .HasIndex(e => new { e.DayUtc, e.SdkSiteId, e.Kind, e.AppId })
            .IsUnique()
            .HasDatabaseName("UX_SilentPushDailyCounts_Day_Site_Kind_App");

        // Compliance templates (AddControlTemplates, new tables only). CheckListId, FieldId, LanguageId and
        // SubjectId are SDK ids in another database: loose keys without an FK. Folders and templates are
        // soft-deleted, so every FK is Restrict. Unique indexes allow many NULLs: tenant folders and templates
        // have no SourceKey.
        modelBuilder.Entity<ControlFolder>().HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlFolder>().HasIndex(e => new { e.ParentId, e.SortOrder });
        modelBuilder.Entity<ControlFolder>().HasIndex(e => e.SourceKey).IsUnique();

        modelBuilder.Entity<ControlTemplate>().HasOne(x => x.ControlFolder)
            .WithMany()
            .HasForeignKey(x => x.ControlFolderId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlTemplate>().HasIndex(e => e.CheckListId);
        modelBuilder.Entity<ControlTemplate>().HasIndex(e => e.SourceKey).IsUnique();

        modelBuilder.Entity<ControlTemplateField>().HasOne(x => x.ControlTemplate)
            .WithMany(x => x.Fields)
            .HasForeignKey(x => x.ControlTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlTemplateField>().HasIndex(e => new { e.ControlTemplateId, e.FieldKey }).IsUnique();

        modelBuilder.Entity<FieldRule>().HasIndex(e => e.FieldId);

        modelBuilder.Entity<ControlTranslationEdit>().HasOne(x => x.ControlTemplate)
            .WithMany()
            .HasForeignKey(x => x.ControlTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
        // Named explicitly: EF's generated name exceeds MariaDB's 64 characters.
        modelBuilder.Entity<ControlTranslationEdit>()
            .HasIndex(e => new { e.ControlTemplateId, e.LanguageId, e.TextKind, e.SubjectId })
            .IsUnique()
            .HasDatabaseName("UX_ControlTranslationEdits_Template_Language_Kind_Subject");

        // Control sets (AddControlSets, new tables only). Every FK is Restrict: sets, places and rollouts are
        // soft-deleted. Unique indexes allow many NULLs: tenant sets have no SourceKey.
        modelBuilder.Entity<ControlSet>().HasIndex(e => e.SourceKey).IsUnique();
        modelBuilder.Entity<ControlSet>().HasMany(x => x.Templates)
            .WithOne()
            .HasForeignKey(x => x.ControlSetId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlSetTemplate>().HasOne<ControlTemplate>()
            .WithMany()
            .HasForeignKey(x => x.ControlTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlSetTemplate>()
            .HasIndex(e => new { e.ControlSetId, e.ControlTemplateId, e.AppliesTo })
            .IsUnique();

        // Shared places (AddPropertyLocations, new tables only). PropertyId is a loose key.
        modelBuilder.Entity<PropertyLocation>().HasOne(x => x.Parent)
            .WithMany()
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PropertyLocation>().HasIndex(e => new { e.PropertyId, e.ParentId });
        modelBuilder.Entity<PropertyLocation>().HasMany(x => x.Modules)
            .WithOne()
            .HasForeignKey(x => x.PropertyLocationId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PropertyLocationModule>().HasIndex(e => new { e.PropertyLocationId, e.Module }).IsUnique();

        // Halebid points at the shared places (SharedAreasHalebid). Restrict: places are soft-deleted. The QR code
        // is unique; many places have none, and MariaDB allows many NULLs in a unique index.
        modelBuilder.Entity<PropertyLocation>().HasIndex(e => e.QrCode).IsUnique();
        modelBuilder.Entity<TailBiteRegistrationLocation>().HasOne<PropertyLocation>().WithMany().HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TailBiteOccupancy>().HasOne<PropertyLocation>().WithMany().HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TailBiteRule>().HasOne<PropertyLocation>().WithMany().HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TailBiteOutbreak>().HasOne<PropertyLocation>().WithMany().HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);

        // Kemi points at the shared places (SharedAreasKemi). Restrict: places are soft-deleted. One details row per
        // area, removed rows included (unfiltered unique index): a caller revives a removed row.
        modelBuilder.Entity<ChemicalPlacement>().HasOne<PropertyLocation>().WithMany().HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ChemicalPlaceDetail>().HasOne<PropertyLocation>().WithMany().HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ChemicalPlaceDetail>().HasIndex(e => e.PropertyLocationId).IsUnique();

        // Rollouts (AddControlRollouts, new tables only). PropertyId, LastRunId, PropertyLocationId and
        // ControlTaskLink.ControlTemplateId are loose keys; AreaRulePlanningId and ItemPlanningId point to the
        // task and its items-planning planning (another database).
        modelBuilder.Entity<ControlRollout>().HasOne<ControlSet>()
            .WithMany()
            .HasForeignKey(x => x.ControlSetId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlRollout>().HasMany(x => x.Properties)
            .WithOne()
            .HasForeignKey(x => x.ControlRolloutId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlRolloutProperty>().HasIndex(e => new { e.ControlRolloutId, e.PropertyId }).IsUnique();
        modelBuilder.Entity<ControlRolloutProperty>().HasIndex(e => e.PropertyId);
        modelBuilder.Entity<ControlRolloutRun>().HasOne<ControlRollout>()
            .WithMany()
            .HasForeignKey(x => x.ControlRolloutId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlRolloutRun>().HasIndex(e => new { e.ControlRolloutId, e.RunNumber }).IsUnique();

        // EgenkontrolRuns (E2, new table only): a rollout's plan per task, one row per rollout and set row
        // (unfiltered: a removed row is revived). Named explicitly: EF's generated name is at MariaDB's 64-character
        // limit.
        modelBuilder.Entity<ControlRolloutTemplate>().HasOne<ControlRollout>()
            .WithMany()
            .HasForeignKey(x => x.ControlRolloutId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlRolloutTemplate>().HasOne<ControlSetTemplate>()
            .WithMany()
            .HasForeignKey(x => x.ControlSetTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlRolloutTemplate>()
            .HasIndex(e => new { e.ControlRolloutId, e.ControlSetTemplateId })
            .IsUnique()
            .HasDatabaseName("UX_ControlRolloutTemplates_Rollout_SetTemplate");
        modelBuilder.Entity<ControlTaskLink>().HasOne<ControlRollout>()
            .WithMany()
            .HasForeignKey(x => x.ControlRolloutId)
            .OnDelete(DeleteBehavior.Restrict);
        // One task per control and generation across all rollouts. Named explicitly: EF's generated name
        // exceeds MariaDB's 64 characters.
        modelBuilder.Entity<ControlTaskLink>()
            .HasIndex(e => new { e.PropertyId, e.ControlTemplateId, e.LocationKey, e.Part, e.Generation })
            .IsUnique()
            .HasDatabaseName("UX_ControlTaskLinks_Property_Template_Location_Part_Generation");
        modelBuilder.Entity<ControlTaskLink>().HasIndex(e => e.AreaRulePlanningId);
        modelBuilder.Entity<ControlTaskLink>().HasIndex(e => e.ItemPlanningId);
        modelBuilder.Entity<ControlTaskLink>().HasIndex(e => e.ControlRolloutId);
        modelBuilder.Entity<ControlTaskLink>().HasIndex(e => e.PropertyLocationId);
        modelBuilder.Entity<ControlTemplateDraft>().HasOne<ControlTemplate>()
            .WithMany()
            .HasForeignKey(x => x.ControlTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlTemplateDraft>().HasIndex(e => e.ControlTemplateId).IsUnique();

        // Own points (AddControlOwnPoints, new table only). All ids are loose keys. Named explicitly: EF's
        // generated name exceeds MariaDB's 64 characters.
        modelBuilder.Entity<ControlOwnPointForm>()
            .HasIndex(e => new { e.PropertyId, e.ForControlTemplateId, e.LocationKey })
            .IsUnique()
            .HasDatabaseName("UX_ControlOwnPointForms_Property_ForTemplate_Location");

        // Rule hits (AddControlRuleHits, new tables only). Every id is a loose key. The unique key is the one
        // idempotency guard for hits: one row per case, field and rule (FieldRuleId 0 = the office's deviation).
        modelBuilder.Entity<ControlRuleHit>()
            .HasIndex(e => new { e.MicrotingSdkCaseId, e.FieldId, e.FieldRuleId })
            .IsUnique()
            .HasDatabaseName("UX_ControlRuleHits_Case_Field_Rule");
        modelBuilder.Entity<ControlRuleHit>().HasIndex(e => e.ControlTaskLinkId);
        modelBuilder.Entity<ControlRuleHit>().HasIndex(e => e.AdhocTaskId);
        modelBuilder.Entity<ControlRuleHit>().HasIndex(e => e.LogbookEntryId);

        // Office registrations (AddControlOfficeRegistrations, new tables only). One per SDK case, the only lookup
        // key: Update soft-deletes the Compliance row.
        modelBuilder.Entity<ControlOfficeRegistration>()
            .HasIndex(e => e.MicrotingSdkCaseId)
            .IsUnique()
            .HasDatabaseName("UX_ControlOfficeRegistrations_Case");

        // Shared calendar links (AddSharedCalendarLinks, new tables only). The code is the public lookup key and
        // unique; the property index serves the admin's "this property's link". One live link per property is the
        // service's rule under the property lock, not a key: withdrawn links keep their rows.
        modelBuilder.Entity<SharedCalendarLink>()
            .HasIndex(e => e.Code)
            .IsUnique()
            .HasDatabaseName("UX_SharedCalendarLinks_Code");
        modelBuilder.Entity<SharedCalendarLink>()
            .HasIndex(e => e.PropertyId)
            .HasDatabaseName("IX_SharedCalendarLinks_PropertyId");

        // Shared calendar sets (AddSharedCalendarSets, new tables only). One row per property and set; an unchosen
        // set is soft-deleted and revived, never inserted twice.
        modelBuilder.Entity<SharedCalendarSet>()
            .HasIndex(e => new { e.PropertyId, e.ControlSetId })
            .IsUnique()
            .HasDatabaseName("UX_SharedCalendarSets_Property_Set");

        // Saved control reports (AddControlReports, new tables only). Every id is a loose key. The monthly updater
        // finds due reports by (AutoUpdate, NextRunOn); one archive file per report, property and year.
        modelBuilder.Entity<ControlReport>()
            .HasIndex(e => new { e.AutoUpdate, e.NextRunOn })
            .HasDatabaseName("IX_ControlReports_AutoUpdate_NextRunOn");
        modelBuilder.Entity<ControlReportFile>()
            .HasIndex(e => new { e.ControlReportId, e.PropertyId, e.Year })
            .IsUnique()
            .HasDatabaseName("UX_ControlReportFiles_Report_Property_Year");
        modelBuilder.Entity<ControlReportFile>().HasIndex(e => e.FileId);

        // Area types (AreaTypes). LiveNameKey is NameKey while the type is not removed (a closed type keeps its key),
        // NULL once removed, so the unique index frees a removed type's name. One module row per type and module.
        modelBuilder.Entity<AreaType>()
            .Property<string>("LiveNameKey")
            .HasMaxLength(250)
            .HasComputedColumnSql(
                "CASE WHEN COALESCE(`WorkflowState`, '') <> 'removed' THEN `NameKey` ELSE NULL END",
                stored: true);
        modelBuilder.Entity<AreaType>().HasIndex("LiveNameKey").IsUnique();
        modelBuilder.Entity<AreaType>().HasMany(x => x.Modules).WithOne().HasForeignKey(x => x.AreaTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AreaTypeModule>().HasIndex(e => new { e.AreaTypeId, e.Module }).IsUnique();
        modelBuilder.Entity<PropertyLocation>().HasOne<AreaType>().WithMany().HasForeignKey(x => x.AreaTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PropertyLocation>().HasIndex(e => e.AreaTypeId);

        // Compliance (ny) Medarbejdere (N4). All unique indexes are unfiltered: removed rows keep their key, so a
        // caller revives a removed row instead of creating a second one. Unique Initials allow many NULLs.
        modelBuilder.Entity<WorkerProfile>().HasIndex(e => e.SiteId).IsUnique();
        modelBuilder.Entity<WorkerProfile>().HasIndex(e => e.Initials).IsUnique();
        modelBuilder.Entity<WorkerProfile>().HasOne<WorkerRole>().WithMany().HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WorkerRole>().HasIndex(e => e.Key).IsUnique();
        modelBuilder.Entity<WorkerGroupSetting>().HasIndex(e => e.TagId).IsUnique();

        // Compliance (ny) R17b. A new table only. One row per worker and function (see WorkerFunctionChoice).
        modelBuilder.Entity<WorkerFunctionChoice>().HasIndex(e => new { e.SiteId, e.Function }).IsUnique();

        // Compliance (ny) R4. A new table only; the FKs restrict (tasks and areas are soft-deleted). One row per task.
        modelBuilder.Entity<AdhocTaskPlace>().HasOne<AdhocTaskEntity>().WithMany().HasForeignKey(e => e.AdhocTaskId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AdhocTaskPlace>().HasOne<PropertyLocation>().WithMany()
            .HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AdhocTaskPlace>().HasIndex(e => e.AdhocTaskId).IsUnique();

        // Compliance (ny) logbooks (AddLogbooks, new tables only). Every id is a loose key. Both unique indexes are
        // unfiltered: a removed placement is revived, never inserted twice; ClientKey is the entry RPCs' idempotency key.
        modelBuilder.Entity<LogbookPlacement>()
            .HasIndex(e => new { e.ControlTemplateId, e.PropertyId })
            .IsUnique()
            .HasDatabaseName("UX_LogbookPlacements_Template_Property");
        modelBuilder.Entity<LogbookPlacement>().HasIndex(e => e.PropertyId);
        modelBuilder.Entity<LogbookEntry>()
            .HasIndex(e => e.ClientKey)
            .IsUnique()
            .HasDatabaseName("UX_LogbookEntries_ClientKey");
        modelBuilder.Entity<LogbookEntry>().HasIndex(e => new { e.PropertyId, e.SubmittedAt });
        modelBuilder.Entity<LogbookEntry>().HasIndex(e => new { e.ControlTemplateId, e.SubmittedAt });
        modelBuilder.Entity<LogbookEntry>().HasIndex(e => e.MicrotingSdkCaseId);

        // Compliance (ny) Miljøtilsyn setup (MiljoetilsynSetup, E3, new tables only). ControlSetupElements.PropertyId
        // and .ControlTemplateId are loose keys; the FKs restrict (everything is soft-deleted). Both unique indexes are
        // unfiltered: a removed row is revived, never inserted twice.
        modelBuilder.Entity<ControlSetupElement>().HasOne<ControlRollout>().WithMany()
            .HasForeignKey(e => e.ControlRolloutId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlSetupElement>().HasOne<ControlSetTemplate>().WithMany()
            .HasForeignKey(e => e.ControlSetTemplateId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlSetupElement>().HasOne<PropertyLocation>().WithMany()
            .HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlSetupElement>()
            .HasIndex(e => new { e.ControlRolloutId, e.PropertyId, e.ControlSetTemplateId, e.LocationKey })
            .IsUnique()
            .HasDatabaseName("UX_ControlSetupElements_Rollout_Property_SetTemplate_Location");
        modelBuilder.Entity<ControlSetupElement>().HasIndex(e => e.PropertyId);
        modelBuilder.Entity<PropertyTank>().HasOne<PropertyLocation>().WithMany()
            .HasForeignKey(e => e.PropertyLocationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PropertyTank>().HasIndex(e => e.PropertyLocationId).IsUnique();

        // Every time column is UTC; read it back as DateTimeKind.Utc (datetime(6) stores no kind).
        // No schema change.
        foreach (var property in modelBuilder.Entity<TaskNotification>().Metadata.GetProperties()
                     .Concat(modelBuilder.Entity<WorkerTaskBadgeCount>().Metadata.GetProperties())
                     .Concat(modelBuilder.Entity<AdhocTaskEvent>().Metadata.GetProperties())
                     .Concat(modelBuilder.Entity<AdhocTaskSeen>().Metadata.GetProperties())
                     .Concat(modelBuilder.Entity<AdhocNotification>().Metadata.GetProperties())
                     .Concat(modelBuilder.Entity<NotificationDispatch>().Metadata.GetProperties())
                     .Concat(modelBuilder.Entity<SilentPushDailyCount>().Metadata.GetProperties()))
        {
            if (property.ClrType == typeof(DateTime))
            {
                property.SetValueConverter(UtcConverter);
            }
            else if (property.ClrType == typeof(DateTime?))
            {
                property.SetValueConverter(NullableUtcConverter);
            }
        }

        modelBuilder.SeedLatest();
    }
}