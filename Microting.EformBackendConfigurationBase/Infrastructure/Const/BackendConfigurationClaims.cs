// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Const;

public static class BackendConfigurationClaims
{
    public const string AccessBackendConfigurationPlugin = "backend_configuration_plugin_access";
    public const string CreateProperties = "properties_create";
    public const string GetProperties = "properties_get";
    public const string EditProperties = "property_edit";
    public const string DeleteProperties = "property_delete";
    public const string EnableTaskManagement = "task_management_enable";
    public const string EnableDocumentManagement = "document_management_enable";
    public const string EnableChemicalManagement = "chemical_management_enable";
    public const string EnableFilesManagement = "files_management_enable";
    /// <summary>Managers who review and file documents from the inbound mail Indbakke.</summary>
    public const string EnableInbox = "inbox_enable";
    public const string EnableTimeRegistration = "time_registration_enable";
    public const string AssignProperties = "properties_assign";
}