IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

-- جدول تخزين أدوار المستخدمين (الصلاحيات)
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO

-- جدول تخزين بيانات المستخدمين الأساسية (Identity)
CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO

-- جدول سجل التدقيق لمراقبة العمليات الحساسة في النظام
CREATE TABLE [AuditLogs] (
    [Id] bigint NOT NULL IDENTITY,
    [UserId] nvarchar(max) NULL,
    [Username] nvarchar(max) NULL,
    [UserType] int NULL,
    [Action] nvarchar(max) NOT NULL,
    [ActionGroup] nvarchar(max) NULL,
    [EntityName] nvarchar(max) NOT NULL,
    [EntityId] nvarchar(max) NULL,
    [OldValues] nvarchar(max) NULL,
    [NewValues] nvarchar(max) NULL,
    [ChangedColumns] nvarchar(max) NULL,
    [IpAddress] nvarchar(max) NULL,
    [UserAgent] nvarchar(max) NULL,
    [RequestUrl] nvarchar(max) NULL,
    [HttpMethod] nvarchar(max) NULL,
    [ExecutionTime] int NULL,
    [Status] nvarchar(max) NULL,
    [ErrorMessage] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
);
GO

-- جدول الرسائل المتبادلة في نظام الدردشة الداخلي
CREATE TABLE [ChatMessages] (
    [Id] int NOT NULL IDENTITY,
    [SenderId] nvarchar(max) NOT NULL,
    [ReceiverId] nvarchar(max) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [Timestamp] datetime2 NOT NULL,
    [IsRead] bit NOT NULL,
    CONSTRAINT [PK_ChatMessages] PRIMARY KEY ([Id])
);
GO

-- جدول تخزين بيانات شركات الأدوية المسجلة في النظام
CREATE TABLE [Companies] (
    [Id] int NOT NULL IDENTITY,
    [CompanyNameAr] nvarchar(200) NOT NULL,
    [CommercialRegister] nvarchar(max) NULL,
    [TaxNumber] nvarchar(max) NULL,
    [CountryAr] nvarchar(100) NOT NULL,
    [CityAr] nvarchar(max) NULL,
    [AddressAr] nvarchar(max) NULL,
    [Phone] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [Website] nvarchar(max) NULL,
    [Logo] nvarchar(max) NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [ShortDescription] nvarchar(max) NULL,
    [OpeningTime] time NULL,
    [ClosingTime] time NULL,
    [WorkingDays] nvarchar(max) NULL,
    [ContactInfo] nvarchar(max) NULL,
    [ManagerUserId] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [StatusReason] nvarchar(max) NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [ApprovedAt] datetime2 NULL,
    [RejectedBy] nvarchar(max) NULL,
    [RejectedAt] datetime2 NULL,
    [RejectionReason] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Companies] PRIMARY KEY ([Id])
);
GO

-- جدول العملات وأسعار الصرف المدعومة في النظام
CREATE TABLE [Currencies] (
    [Id] int NOT NULL IDENTITY,
    [CurrencyCode] nvarchar(3) NOT NULL,
    [Symbol] nvarchar(10) NOT NULL,
    [CurrencyNameAr] nvarchar(100) NOT NULL,
    [ExchangeRate] decimal(18,4) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NOT NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Currencies] PRIMARY KEY ([Id])
);
GO

-- جدول تصنيفات الأدوية (مثل: مسكنات، مضادات حيوية، إلخ)
CREATE TABLE [DrugCategories] (
    [Id] int NOT NULL IDENTITY,
    [CategoryNameAr] nvarchar(max) NOT NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [Icon] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [SortOrder] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [ParentCategoryId] int NULL,
    CONSTRAINT [PK_DrugCategories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DrugCategories_DrugCategories_ParentCategoryId] FOREIGN KEY ([ParentCategoryId]) REFERENCES [DrugCategories] ([Id])
);
GO

-- جدول المكونات الدوائية المحظورة أو التي تتطلب رقابة
CREATE TABLE [ForbiddenIngredients] (
    [Id] int NOT NULL IDENTITY,
    [IngredientName] nvarchar(max) NOT NULL,
    [IngredientNameAr] nvarchar(max) NULL,
    [ScientificNameAr] nvarchar(max) NULL,
    [IngredientType] nvarchar(max) NULL,
    [ClassificationLevel] int NULL,
    [Reason] nvarchar(max) NOT NULL,
    [ReasonAr] nvarchar(max) NULL,
    [HealthRisks] nvarchar(max) NULL,
    [HealthRisksAr] nvarchar(max) NULL,
    [LegalPenalties] nvarchar(max) NULL,
    [LegalPenaltiesAr] nvarchar(max) NULL,
    [CountrySpecific] bit NOT NULL,
    [ApplicableCountries] nvarchar(max) NULL,
    [IsInternational] bit NOT NULL,
    [SourceReference] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [IsActive] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_ForbiddenIngredients] PRIMARY KEY ([Id])
);
GO

-- جدول طلبات الاستضافة للمنشآت الجديدة (صيدليات/شركات)
CREATE TABLE [HostingRequests] (
    [Id] int NOT NULL IDENTITY,
    [RequestType] nvarchar(max) NOT NULL,
    [RequestStatus] nvarchar(max) NOT NULL,
    [UserId] nvarchar(max) NULL,
    [RequesterName] nvarchar(max) NOT NULL,
    [RequesterEmail] nvarchar(max) NOT NULL,
    [RequesterPhone] nvarchar(max) NOT NULL,
    [RequesterPosition] nvarchar(max) NULL,
    [CompanyNameAr] nvarchar(max) NULL,
    [CommercialRegister] nvarchar(max) NULL,
    [TaxNumber] nvarchar(max) NULL,
    [CompanyCountryAr] nvarchar(max) NULL,
    [CompanyCityAr] nvarchar(max) NULL,
    [CompanyAddressAr] nvarchar(max) NULL,
    [CompanyPhone] nvarchar(max) NULL,
    [CompanyEmail] nvarchar(max) NULL,
    [CompanyWebsite] nvarchar(max) NULL,
    [CompanyDescription] nvarchar(max) NULL,
    [PharmacyNameAr] nvarchar(max) NULL,
    [PharmacyLicense] nvarchar(max) NULL,
    [PharmacyCountryAr] nvarchar(max) NULL,
    [PharmacyCityAr] nvarchar(max) NULL,
    [PharmacyDistrictAr] nvarchar(max) NULL,
    [PharmacyAddressAr] nvarchar(max) NULL,
    [PharmacyPhone] nvarchar(max) NULL,
    [PharmacyEmail] nvarchar(max) NULL,
    [LicenseDocument] nvarchar(max) NULL,
    [CommercialRegisterDocument] nvarchar(max) NULL,
    [TaxCardDocument] nvarchar(max) NULL,
    [OtherDocuments] nvarchar(max) NULL,
    [SelectedPlanId] int NULL,
    [SelectedPlanName] nvarchar(max) NULL,
    [SelectedPlanPrice] decimal(18,2) NULL,
    [SelectedPlanPeriod] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    [PreferredContactMethod] nvarchar(max) NULL,
    [ReviewedBy] nvarchar(max) NULL,
    [ReviewedAt] datetime2 NULL,
    [ApprovalNotes] nvarchar(max) NULL,
    [RejectionReason] nvarchar(max) NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_HostingRequests] PRIMARY KEY ([Id])
);
GO

-- جدول الشركات المصنعة للأدوية
CREATE TABLE [Manufacturers] (
    [Id] int NOT NULL IDENTITY,
    [NameAr] nvarchar(max) NOT NULL,
    [CountryAr] nvarchar(max) NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [Phone] nvarchar(max) NULL,
    [Website] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Manufacturers] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [NotificationTemplates] (
    [Id] int NOT NULL IDENTITY,
    [TemplateName] nvarchar(max) NOT NULL,
    [Subject] nvarchar(max) NULL,
    [Body] nvarchar(max) NOT NULL,
    [TemplateType] nvarchar(max) NULL,
    [Variables] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_NotificationTemplates] PRIMARY KEY ([Id])
);
GO

-- جدول تخزين بيانات الصيدليات المسجلة في النظام
CREATE TABLE [Pharmacies] (
    [Id] int NOT NULL IDENTITY,
    [PharmacyNameAr] nvarchar(200) NOT NULL,
    [LicenseNumber] nvarchar(max) NULL,
    [CountryAr] nvarchar(100) NOT NULL,
    [CityAr] nvarchar(100) NOT NULL,
    [District] nvarchar(max) NULL,
    [AddressAr] nvarchar(500) NOT NULL,
    [Phone] nvarchar(20) NOT NULL,
    [Phone2] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [Website] nvarchar(max) NULL,
    [Logo] nvarchar(max) NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [ShortDescription] nvarchar(max) NULL,
    [Latitude] decimal(18,2) NULL,
    [Longitude] decimal(18,2) NULL,
    [OpeningTime] time NULL,
    [ClosingTime] time NULL,
    [WorkingDays] nvarchar(max) NULL,
    [HasDelivery] bit NOT NULL,
    [DeliveryRadius] int NULL,
    [Rating] decimal(18,2) NOT NULL,
    [ManagerUserId] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [StatusReason] nvarchar(max) NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [ApprovedAt] datetime2 NULL,
    [RejectedBy] nvarchar(max) NULL,
    [RejectedAt] datetime2 NULL,
    [RejectionReason] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Pharmacies] PRIMARY KEY ([Id])
);
GO

-- جدول الأدوية المحظورة رسمياً من قبل إدارة النظام
CREATE TABLE [ProhibitedDrugs] (
    [Id] int NOT NULL IDENTITY,
    [NameAr] nvarchar(200) NOT NULL,
    [ScientificNameAr] nvarchar(200) NULL,
    [ReasonAr] nvarchar(max) NULL,
    [IsGlobal] bit NOT NULL,
    [Status] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [ReviewedAt] datetime2 NULL,
    [ReviewedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_ProhibitedDrugs] PRIMARY KEY ([Id])
);
GO

-- جدول التقارير المجدولة تلقائياً
CREATE TABLE [ScheduledReports] (
    [Id] int NOT NULL IDENTITY,
    [ReportName] nvarchar(max) NOT NULL,
    [ReportType] nvarchar(max) NULL,
    [ReportFormat] nvarchar(max) NULL,
    [Parameters] nvarchar(max) NULL,
    [ScheduleType] nvarchar(max) NULL,
    [ScheduleValue] nvarchar(max) NULL,
    [Recipients] nvarchar(max) NULL,
    [LastRunAt] datetime2 NULL,
    [NextRunAt] datetime2 NULL,
    [IsActive] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_ScheduledReports] PRIMARY KEY ([Id])
);
GO

-- جدول خطط وأسعار الاشتراكات (باقات النظام)
CREATE TABLE [SubscriptionPlans] (
    [Id] int NOT NULL IDENTITY,
    [PlanNameAr] nvarchar(max) NOT NULL,
    [PlanType] nvarchar(max) NOT NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [Features] nvarchar(max) NULL,
    [CurrencyCode] nvarchar(max) NOT NULL,
    [MonthlyPrice] decimal(18,2) NOT NULL,
    [YearlyPrice] decimal(18,2) NOT NULL,
    [SetupFee] decimal(18,2) NOT NULL,
    [DiscountPercentage] decimal(18,2) NOT NULL,
    [IsPopular] bit NOT NULL,
    [SortOrder] int NOT NULL,
    [MaxUsers] int NULL,
    [MaxDrugs] int NULL,
    [MaxBranches] int NULL,
    [MaxInventoryItems] int NULL,
    [MaxEmployees] int NULL,
    [HasAIDetection] bit NOT NULL,
    [HasAnalytics] bit NOT NULL,
    [HasBulkOperations] bit NOT NULL,
    [HasApiAccess] bit NOT NULL,
    [HasPrioritySupport] bit NOT NULL,
    [IsActive] bit NOT NULL,
    [IsVisible] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_SubscriptionPlans] PRIMARY KEY ([Id])
);
GO

-- جدول إعدادات النظام المتقدمة (Key-Value)
CREATE TABLE [SystemConfigurations] (
    [Id] int NOT NULL IDENTITY,
    [ConfigKey] nvarchar(max) NOT NULL,
    [ConfigValue] nvarchar(max) NOT NULL,
    [DataType] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [Category] nvarchar(max) NULL,
    [IsPublic] bit NOT NULL,
    [IsEditable] bit NOT NULL,
    [ValidationRules] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_SystemConfigurations] PRIMARY KEY ([Id])
);
GO

-- جدول الإعدادات العامة للموقع (الاسم، اللوجو، روابط التواصل)
CREATE TABLE [SystemSettings] (
    [Id] int NOT NULL IDENTITY,
    [SystemName] nvarchar(200) NOT NULL,
    [LogoPath] nvarchar(max) NULL,
    [SystemDescriptionAr] nvarchar(max) NULL,
    [ContactEmail] nvarchar(100) NULL,
    [ContactPhone] nvarchar(50) NULL,
    [AboutUsTextAr] nvarchar(max) NULL,
    [VisionAr] nvarchar(max) NULL,
    [MissionAr] nvarchar(max) NULL,
    [ValuesAr] nvarchar(max) NULL,
    [TermsAndConditionsAr] nvarchar(max) NULL,
    [AddressAr] nvarchar(500) NULL,
    [FacebookUrl] nvarchar(max) NULL,
    [TwitterUrl] nvarchar(max) NULL,
    [InstagramUrl] nvarchar(max) NULL,
    [WhatsAppNumber] nvarchar(max) NULL,
    [SupportHours] nvarchar(max) NULL,
    [EnableAiProhibitedCheck] bit NOT NULL,
    [ProhibitedKeywords] nvarchar(max) NULL,
    [AllowPharmacyManagerForbiddenDrugAdd] bit NOT NULL,
    [AllowCompanyManagerForbiddenDrugAdd] bit NOT NULL,
    [AllowManagerOverrideRequest] bit NOT NULL,
    [LastUpdatedAt] datetime2 NOT NULL,
    [LastUpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([Id])
);
GO

-- جدول المفضلات للمستخدمين (أدوية أو منشآت)
CREATE TABLE [UserFavorites] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(max) NOT NULL,
    [EntityType] int NOT NULL,
    [EntityId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_UserFavorites] PRIMARY KEY ([Id])
);
GO

-- جدول صلاحيات الأدوار (Claims)
CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO

-- جدول صلاحيات المستخدمين (Claims)
CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- جدول بيانات تسجيل الدخول الخارجية (مثل جوجل أو فيسبوك)
CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- جدول الربط بين المستخدمين والأدوار
CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- جدول رموز التحقق (Tokens) الخاصة بالمستخدمين
CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- جدول الإشعارات النظام (تنبيهات المستخدمين)
CREATE TABLE [Notifications] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [TitleAr] nvarchar(max) NULL,
    [Message] nvarchar(max) NOT NULL,
    [MessageAr] nvarchar(max) NULL,
    [NotificationType] nvarchar(max) NULL,
    [ReferenceId] int NULL,
    [ReferenceType] nvarchar(max) NULL,
    [IsRead] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    [Priority] int NOT NULL,
    [ActionUrl] nvarchar(max) NULL,
    [ActionText] nvarchar(max) NULL,
    [ActionTextAr] nvarchar(max) NULL,
    [ImageUrl] nvarchar(max) NULL,
    [Data] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ReadAt] datetime2 NULL,
    [DeletedAt] datetime2 NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- جدول البيانات التفصيلية والقانونية للشركات
CREATE TABLE [CompanyProfiles] (
    [CompanyId] int NOT NULL,
    [CommercialRegister] nvarchar(max) NULL,
    [TaxNumber] nvarchar(max) NULL,
    [LicenseNumber] nvarchar(max) NULL,
    [EstablishmentDate] datetime2 NULL,
    [CompanyType] nvarchar(max) NULL,
    [Capital] decimal(18,2) NULL,
    [Website] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [Phone] nvarchar(max) NULL,
    [Fax] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [LogoUrl] nvarchar(max) NULL,
    [SubscriptionPlan] nvarchar(max) NOT NULL,
    [SubscriptionStartDate] datetime2 NOT NULL,
    [SubscriptionEndDate] datetime2 NULL,
    [MaxUsers] int NOT NULL,
    [MaxDrugs] int NOT NULL,
    [MaxBranches] int NOT NULL,
    [Settings] nvarchar(max) NULL,
    [IsVerified] bit NOT NULL,
    [VerifiedBy] nvarchar(max) NULL,
    [VerifiedAt] datetime2 NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_CompanyProfiles] PRIMARY KEY ([CompanyId]),
    CONSTRAINT [FK_CompanyProfiles_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]) ON DELETE CASCADE
);
GO

-- جدول تخزين الأدوية وتفاصيلها الطبية والسعرية
CREATE TABLE [Drugs] (
    [Id] int NOT NULL IDENTITY,
    [DrugCode] nvarchar(max) NULL,
    [TradeNameAr] nvarchar(max) NOT NULL,
    [TradeName] nvarchar(max) NOT NULL,
    [ScientificNameAr] nvarchar(max) NOT NULL,
    [ScientificName] nvarchar(max) NOT NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [CategoryId] int NULL,
    [DrugFormAr] nvarchar(max) NULL,
    [Strength] nvarchar(max) NULL,
    [StrengthUnit] nvarchar(max) NULL,
    [DosageForm] nvarchar(max) NULL,
    [AdministrationRoute] nvarchar(max) NULL,
    [RequiresPrescription] bit NOT NULL,
    [IsControlledSubstance] bit NOT NULL,
    [ControlledSubstanceSchedule] int NULL,
    [RequiresSpecialApproval] bit NOT NULL,
    [IsActive] bit NOT NULL,
    [IsForbidden] bit NOT NULL,
    [IndicationsAr] nvarchar(max) NULL,
    [ContraindicationsAr] nvarchar(max) NULL,
    [SideEffectsAr] nvarchar(max) NULL,
    [WarningsAr] nvarchar(max) NULL,
    [StorageConditionsAr] nvarchar(max) NULL,
    [ManufacturerId] int NULL,
    [SupplierId] int NULL,
    [RegistrationNumber] nvarchar(max) NULL,
    [RegistrationDate] datetime2 NULL,
    [RegistrationCountry] nvarchar(max) NULL,
    [ProductionDate] datetime2 NOT NULL,
    [ExpirationDate] datetime2 NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [Currency] nvarchar(max) NULL,
    [DiscountPercentage] decimal(18,2) NOT NULL,
    [BatchNumber] nvarchar(max) NULL,
    [MainImage] nvarchar(max) NULL,
    [AdditionalImages] nvarchar(max) NULL,
    [PharmacyId] int NULL,
    [CompanyId] int NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Drugs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Drugs_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]),
    CONSTRAINT [FK_Drugs_DrugCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [DrugCategories] ([Id]),
    CONSTRAINT [FK_Drugs_Manufacturers_ManufacturerId] FOREIGN KEY ([ManufacturerId]) REFERENCES [Manufacturers] ([Id]),
    CONSTRAINT [FK_Drugs_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id])
);
GO

-- جدول البيانات التفصيلية والقانونية للصيدليات
CREATE TABLE [PharmacyProfiles] (
    [PharmacyId] int NOT NULL,
    [OwnerName] nvarchar(max) NULL,
    [OwnerNationalId] nvarchar(max) NULL,
    [OwnerPhone] nvarchar(max) NULL,
    [OwnerEmail] nvarchar(max) NULL,
    [LicenseIssueDate] datetime2 NULL,
    [LicenseExpiryDate] datetime2 NULL,
    [LicenseAuthority] nvarchar(max) NULL,
    [PharmacyType] nvarchar(max) NULL,
    [ChainName] nvarchar(max) NULL,
    [EmployeeCount] int NOT NULL,
    [PharmacistCount] int NOT NULL,
    [HasLaboratory] bit NOT NULL,
    [HasEmergencyService] bit NOT NULL,
    [SubscriptionPlan] nvarchar(max) NOT NULL,
    [SubscriptionStartDate] datetime2 NOT NULL,
    [SubscriptionEndDate] datetime2 NULL,
    [MaxInventoryItems] int NOT NULL,
    [MaxEmployees] int NOT NULL,
    [Settings] nvarchar(max) NULL,
    [IsVerified] bit NOT NULL,
    [VerifiedBy] nvarchar(max) NULL,
    [VerifiedAt] datetime2 NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_PharmacyProfiles] PRIMARY KEY ([PharmacyId]),
    CONSTRAINT [FK_PharmacyProfiles_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id]) ON DELETE CASCADE
);
GO

-- جدول الوصفات الطبية المخزنة في النظام
CREATE TABLE [Prescriptions] (
    [Id] int NOT NULL IDENTITY,
    [PrescriptionNumber] nvarchar(max) NOT NULL,
    [PatientName] nvarchar(max) NOT NULL,
    [PatientAge] int NULL,
    [PatientGender] nvarchar(max) NULL,
    [PatientPhone] nvarchar(max) NULL,
    [PatientAddress] nvarchar(max) NULL,
    [DoctorName] nvarchar(max) NULL,
    [DoctorLicense] nvarchar(max) NULL,
    [DoctorPhone] nvarchar(max) NULL,
    [HospitalName] nvarchar(max) NULL,
    [Diagnosis] nvarchar(max) NULL,
    [PrescriptionDate] datetime2 NOT NULL,
    [ExpiryDate] datetime2 NULL,
    [PharmacyId] int NULL,
    [FulfilledById] nvarchar(max) NULL,
    [FulfilledDate] datetime2 NULL,
    [TotalAmount] decimal(18,2) NULL,
    [InsuranceCompany] nvarchar(max) NULL,
    [InsuranceClaimNumber] nvarchar(max) NULL,
    [InsuranceCoverage] decimal(18,2) NULL,
    [Status] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Prescriptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Prescriptions_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id])
);
GO

-- سجل محاولات إضافة أدوية محظورة (للرقابة)
CREATE TABLE [ProhibitedDrugLogs] (
    [Id] int NOT NULL IDENTITY,
    [AttemptedDrugNameAr] nvarchar(max) NOT NULL,
    [ScientificNameAr] nvarchar(max) NULL,
    [AttemptedByUserId] nvarchar(max) NOT NULL,
    [PharmacyId] int NULL,
    [CompanyId] int NULL,
    [ActionTaken] nvarchar(max) NOT NULL,
    [ReasonAr] nvarchar(max) NULL,
    [AttemptDate] datetime2 NOT NULL,
    [ReviewedByUserId] nvarchar(max) NULL,
    [ReviewedAt] datetime2 NULL,
    CONSTRAINT [PK_ProhibitedDrugLogs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProhibitedDrugLogs_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]),
    CONSTRAINT [FK_ProhibitedDrugLogs_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id])
);
GO

-- جدول بيانات الملف الشخصي التفصيلية للمستخدمين
CREATE TABLE [UserProfiles] (
    [UserId] nvarchar(450) NOT NULL,
    [FullNameAr] nvarchar(max) NOT NULL,
    [NationalId] nvarchar(max) NULL,
    [DateOfBirth] datetime2 NULL,
    [Gender] nvarchar(max) NULL,
    [ProfilePicture] nvarchar(max) NULL,
    [ProfessionalLicense] nvarchar(max) NULL,
    [Qualification] nvarchar(max) NULL,
    [Specialization] nvarchar(max) NULL,
    [ExperienceYears] int NULL,
    [CompanyId] int NULL,
    [PharmacyId] int NULL,
    [UserType] int NOT NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [AlternatePhone] nvarchar(max) NULL,
    [AddressAr] nvarchar(max) NULL,
    [CityAr] nvarchar(max) NULL,
    [CountryAr] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [IsVerified] bit NOT NULL,
    [VerifiedBy] nvarchar(max) NULL,
    [VerifiedAt] datetime2 NULL,
    [LastLoginAt] datetime2 NULL,
    [LastLoginIP] nvarchar(max) NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [ReceiveNotifications] bit NOT NULL,
    [PreferredLanguage] nvarchar(max) NOT NULL,
    [NotificationSettings] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_UserProfiles] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_UserProfiles_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]),
    CONSTRAINT [FK_UserProfiles_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id])
);
GO

-- جدول تتبع اشتراكات المنشآت (صيدليات/شركات) في باقات النظام
CREATE TABLE [Subscriptions] (
    [Id] int NOT NULL IDENTITY,
    [SubscriptionNumber] nvarchar(max) NOT NULL,
    [SubscriberType] nvarchar(max) NOT NULL,
    [CompanyId] int NULL,
    [PharmacyId] int NULL,
    [PlanId] int NOT NULL,
    [PlanNameAr] nvarchar(max) NOT NULL,
    [PlanType] nvarchar(max) NOT NULL,
    [PeriodType] nvarchar(max) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [IsTrial] bit NOT NULL,
    [TrialEndDate] datetime2 NULL,
    [Price] decimal(18,2) NOT NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [TaxAmount] decimal(18,2) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [Currency] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [AutoRenew] bit NOT NULL,
    [CancelledAt] datetime2 NULL,
    [CancellationReason] nvarchar(max) NULL,
    [MaxUsers] int NULL,
    [MaxDrugs] int NULL,
    [MaxInventoryItems] int NULL,
    [MaxEmployees] int NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Subscriptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Subscriptions_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]),
    CONSTRAINT [FK_Subscriptions_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id]),
    CONSTRAINT [FK_Subscriptions_SubscriptionPlans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [SubscriptionPlans] ([Id]) ON DELETE CASCADE
);
GO

-- جدول البدائل المقترحة للأدوية
CREATE TABLE [DrugAlternatives] (
    [Id] int NOT NULL IDENTITY,
    [DrugId] int NOT NULL,
    [AlternativeDrugId] int NOT NULL,
    [AlternativeType] nvarchar(max) NULL,
    [Condition] nvarchar(max) NULL,
    [Priority] int NOT NULL,
    [IsChildRestricted] bit NOT NULL,
    [IsPregnancyRestricted] bit NOT NULL,
    [AllergyWarnings] nvarchar(max) NULL,
    [InPharmacyOnly] bit NOT NULL,
    [SimilarityScore] decimal(18,2) NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_DrugAlternatives] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DrugAlternatives_Drugs_AlternativeDrugId] FOREIGN KEY ([AlternativeDrugId]) REFERENCES [Drugs] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DrugAlternatives_Drugs_DrugId] FOREIGN KEY ([DrugId]) REFERENCES [Drugs] ([Id]) ON DELETE NO ACTION
);
GO

-- جدول المكونات التفصيلية لكل دواء
CREATE TABLE [DrugIngredients] (
    [Id] int NOT NULL IDENTITY,
    [DrugId] int NOT NULL,
    [IngredientName] nvarchar(max) NOT NULL,
    [IngredientNameAr] nvarchar(max) NULL,
    [IngredientStrength] decimal(18,2) NULL,
    [StrengthUnit] nvarchar(max) NULL,
    [IsActiveIngredient] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_DrugIngredients] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DrugIngredients_Drugs_DrugId] FOREIGN KEY ([DrugId]) REFERENCES [Drugs] ([Id]) ON DELETE CASCADE
);
GO

-- جدول التفاعلات والتعارضات الدوائية
CREATE TABLE [DrugInteractions] (
    [Id] int NOT NULL IDENTITY,
    [DrugId1] int NOT NULL,
    [DrugId2] int NOT NULL,
    [SeverityLevel] nvarchar(max) NULL,
    [Description] nvarchar(max) NOT NULL,
    [Mechanism] nvarchar(max) NULL,
    [ManagementStrategy] nvarchar(max) NULL,
    [References] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_DrugInteractions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DrugInteractions_Drugs_DrugId1] FOREIGN KEY ([DrugId1]) REFERENCES [Drugs] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DrugInteractions_Drugs_DrugId2] FOREIGN KEY ([DrugId2]) REFERENCES [Drugs] ([Id]) ON DELETE NO ACTION
);
GO

-- جدول سجل تغير أسعار الأدوية عبر الزمن
CREATE TABLE [DrugPriceHistory] (
    [Id] int NOT NULL IDENTITY,
    [DrugId] int NOT NULL,
    [PharmacyId] int NOT NULL,
    [OldPrice] decimal(18,2) NOT NULL,
    [NewPrice] decimal(18,2) NOT NULL,
    [ChangedAt] datetime2 NOT NULL,
    [ChangedBy] nvarchar(max) NOT NULL,
    [Reason] nvarchar(max) NULL,
    CONSTRAINT [PK_DrugPriceHistory] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DrugPriceHistory_Drugs_DrugId] FOREIGN KEY ([DrugId]) REFERENCES [Drugs] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_DrugPriceHistory_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id]) ON DELETE CASCADE
);
GO

-- جدول مخزون الأدوية في الصيدليات (الكميات والصلاحية)
CREATE TABLE [Inventories] (
    [Id] int NOT NULL IDENTITY,
    [PharmacyId] int NOT NULL,
    [DrugId] int NOT NULL,
    [BatchNumber] nvarchar(max) NULL,
    [Quantity] int NOT NULL,
    [MinimumStockLevel] int NOT NULL,
    [MaximumStockLevel] int NOT NULL,
    [ReorderLevel] int NOT NULL,
    [PurchasePrice] decimal(18,2) NULL,
    [SellingPrice] decimal(18,2) NOT NULL,
    [DiscountPercentage] decimal(5,2) NOT NULL,
    [LocationInPharmacy] nvarchar(max) NULL,
    [ProductionDate] datetime2 NULL,
    [ExpirationDate] datetime2 NOT NULL,
    [ReceivedDate] datetime2 NOT NULL,
    [Status] int NOT NULL,
    [IsActive] bit NOT NULL,
    [LastUpdated] datetime2 NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Inventories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Inventories_Drugs_DrugId] FOREIGN KEY ([DrugId]) REFERENCES [Drugs] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Inventories_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id]) ON DELETE CASCADE
);
GO

-- جدول تفاصيل الأدوية المطلوبة في كل وصفة طبية
CREATE TABLE [PrescriptionItems] (
    [Id] int NOT NULL IDENTITY,
    [PrescriptionId] int NOT NULL,
    [DrugId] int NOT NULL,
    [DrugName] nvarchar(max) NULL,
    [Dosage] nvarchar(max) NOT NULL,
    [Frequency] nvarchar(max) NOT NULL,
    [Duration] nvarchar(max) NULL,
    [Quantity] int NOT NULL,
    [DispensedQuantity] int NOT NULL,
    [UnitPrice] decimal(18,2) NULL,
    [TotalPrice] decimal(18,2) NULL,
    [Instructions] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_PrescriptionItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PrescriptionItems_Drugs_DrugId] FOREIGN KEY ([DrugId]) REFERENCES [Drugs] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_PrescriptionItems_Prescriptions_PrescriptionId] FOREIGN KEY ([PrescriptionId]) REFERENCES [Prescriptions] ([Id]) ON DELETE CASCADE
);
GO

-- سجل نشاطات المستخدمين وحركات الدخول للنظام
CREATE TABLE [ActivityLogs] (
    [Id] bigint NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ActivityType] nvarchar(max) NULL,
    [ActivityTypeAr] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [IpAddress] nvarchar(max) NULL,
    [UserAgent] nvarchar(max) NULL,
    [DeviceType] nvarchar(max) NULL,
    [Browser] nvarchar(max) NULL,
    [OperatingSystem] nvarchar(max) NULL,
    [Location] nvarchar(max) NULL,
    [Duration] int NULL,
    [Data] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ActivityLogs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ActivityLogs_UserProfiles_UserId] FOREIGN KEY ([UserId]) REFERENCES [UserProfiles] ([UserId]) ON DELETE CASCADE
);
GO

-- جدول التعليقات والتقييمات من المستخدمين
CREATE TABLE [Feedbacks] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NULL,
    [PharmacyId] int NULL,
    [DrugId] int NULL,
    [Rating] int NOT NULL,
    [Title] nvarchar(max) NULL,
    [Comment] nvarchar(max) NULL,
    [Pros] nvarchar(max) NULL,
    [Cons] nvarchar(max) NULL,
    [FeedbackType] nvarchar(max) NULL,
    [EntityId] nvarchar(max) NULL,
    [IsApproved] bit NOT NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [ApprovedAt] datetime2 NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Feedbacks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Feedbacks_UserProfiles_UserId] FOREIGN KEY ([UserId]) REFERENCES [UserProfiles] ([UserId])
);
GO

-- جدول التقارير المولدة في النظام
CREATE TABLE [Reports] (
    [Id] int NOT NULL IDENTITY,
    [ReportName] nvarchar(max) NOT NULL,
    [ReportType] nvarchar(max) NULL,
    [ReportFormat] nvarchar(max) NULL,
    [Parameters] nvarchar(max) NULL,
    [GeneratedBy] nvarchar(max) NOT NULL,
    [GeneratorUserId] nvarchar(450) NULL,
    [GeneratedAt] datetime2 NOT NULL,
    [FilePath] nvarchar(max) NULL,
    [FileSize] int NULL,
    [Status] nvarchar(max) NULL,
    [ErrorMessage] nvarchar(max) NULL,
    [ScheduleId] int NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_Reports] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Reports_UserProfiles_GeneratorUserId] FOREIGN KEY ([GeneratorUserId]) REFERENCES [UserProfiles] ([UserId])
);
GO

-- جدول عناوين المستخدمين المسجلة
CREATE TABLE [UserAddresses] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [AddressType] nvarchar(max) NULL,
    [Country] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [District] nvarchar(max) NULL,
    [Street] nvarchar(max) NULL,
    [BuildingNumber] nvarchar(max) NULL,
    [ApartmentNumber] nvarchar(max) NULL,
    [Landmark] nvarchar(max) NULL,
    [Latitude] decimal(18,2) NULL,
    [Longitude] decimal(18,2) NULL,
    [IsDefault] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_UserAddresses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserAddresses_UserProfiles_UserId] FOREIGN KEY ([UserId]) REFERENCES [UserProfiles] ([UserId]) ON DELETE CASCADE
);
GO

-- جدول التقييمات العامة (للمنشآت أو الأدوية)
CREATE TABLE [UserRatings] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [EntityType] int NOT NULL,
    [EntityId] int NOT NULL,
    [Score] int NOT NULL,
    [Comment] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_UserRatings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserRatings_UserProfiles_UserId] FOREIGN KEY ([UserId]) REFERENCES [UserProfiles] ([UserId]) ON DELETE CASCADE
);
GO

-- جدول الفواتير الصادرة للاشتراكات
CREATE TABLE [Invoices] (
    [Id] int NOT NULL IDENTITY,
    [InvoiceNumber] nvarchar(max) NOT NULL,
    [InvoiceType] nvarchar(max) NOT NULL,
    [SubscriptionId] int NOT NULL,
    [PaymentId] int NULL,
    [CompanyId] int NULL,
    [PharmacyId] int NULL,
    [BillingName] nvarchar(max) NOT NULL,
    [BillingEmail] nvarchar(max) NULL,
    [BillingPhone] nvarchar(max) NULL,
    [BillingAddress] nvarchar(max) NULL,
    [TaxNumber] nvarchar(max) NULL,
    [InvoiceDate] datetime2 NOT NULL,
    [DueDate] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    [TaxAmount] decimal(18,2) NOT NULL,
    [TaxRate] decimal(18,2) NOT NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [Currency] nvarchar(max) NOT NULL,
    [Items] nvarchar(max) NOT NULL,
    [PdfUrl] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Invoices_Subscriptions_SubscriptionId] FOREIGN KEY ([SubscriptionId]) REFERENCES [Subscriptions] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Payments] (
    [Id] int NOT NULL IDENTITY,
    [PaymentNumber] nvarchar(max) NOT NULL,
    [InvoiceNumber] nvarchar(max) NULL,
    [SubscriptionId] int NOT NULL,
    [SubscriberType] nvarchar(max) NOT NULL,
    [CompanyId] int NULL,
    [PharmacyId] int NULL,
    [PaymentDate] datetime2 NOT NULL,
    [PaymentMethod] nvarchar(max) NOT NULL,
    [PaymentStatus] nvarchar(max) NOT NULL,
    [TransactionId] nvarchar(max) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [TaxAmount] decimal(18,2) NOT NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [Currency] nvarchar(max) NOT NULL,
    [PeriodStart] datetime2 NOT NULL,
    [PeriodEnd] datetime2 NOT NULL,
    [PeriodType] nvarchar(max) NOT NULL,
    [ReceiptUrl] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetime2 NULL,
    [UpdatedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Payments_Subscriptions_SubscriptionId] FOREIGN KEY ([SubscriptionId]) REFERENCES [Subscriptions] ([Id]) ON DELETE CASCADE
);
GO

-- جدول طلبات تجديد الاشتراكات المنتهية
CREATE TABLE [SubscriptionRenewalRequests] (
    [Id] int NOT NULL IDENTITY,
    [SubscriberType] nvarchar(max) NOT NULL,
    [PharmacyId] int NULL,
    [CompanyId] int NULL,
    [SubscriptionId] int NOT NULL,
    [RequestedPeriod] nvarchar(max) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [AdminNotes] nvarchar(max) NULL,
    [RejectionReason] nvarchar(max) NULL,
    [RequestedByUserId] nvarchar(max) NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ReviewedByUserId] nvarchar(max) NULL,
    [ReviewedAt] datetime2 NULL,
    CONSTRAINT [PK_SubscriptionRenewalRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SubscriptionRenewalRequests_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]),
    CONSTRAINT [FK_SubscriptionRenewalRequests_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id]),
    CONSTRAINT [FK_SubscriptionRenewalRequests_Subscriptions_SubscriptionId] FOREIGN KEY ([SubscriptionId]) REFERENCES [Subscriptions] ([Id]) ON DELETE CASCADE
);
GO

-- سجل حركات المخزون (إضافة، صرف، تالف)
CREATE TABLE [InventoryTransactions] (
    [Id] int NOT NULL IDENTITY,
    [InventoryId] int NOT NULL,
    [TransactionType] nvarchar(max) NULL,
    [QuantityBefore] int NOT NULL,
    [QuantityChange] int NOT NULL,
    [QuantityAfter] int NOT NULL,
    [UnitPrice] decimal(18,2) NULL,
    [TotalAmount] decimal(18,2) NULL,
    [TransactionDate] datetime2 NOT NULL,
    [PerformedBy] nvarchar(max) NOT NULL,
    [ReferenceNumber] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_InventoryTransactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_InventoryTransactions_Inventories_InventoryId] FOREIGN KEY ([InventoryId]) REFERENCES [Inventories] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ActivityLogs_UserId] ON [ActivityLogs] ([UserId]);
GO

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

CREATE INDEX [IX_DrugAlternatives_AlternativeDrugId] ON [DrugAlternatives] ([AlternativeDrugId]);
GO

CREATE INDEX [IX_DrugAlternatives_DrugId] ON [DrugAlternatives] ([DrugId]);
GO

CREATE INDEX [IX_DrugCategories_ParentCategoryId] ON [DrugCategories] ([ParentCategoryId]);
GO

CREATE INDEX [IX_DrugIngredients_DrugId] ON [DrugIngredients] ([DrugId]);
GO

CREATE INDEX [IX_DrugInteractions_DrugId1] ON [DrugInteractions] ([DrugId1]);
GO

CREATE INDEX [IX_DrugInteractions_DrugId2] ON [DrugInteractions] ([DrugId2]);
GO

CREATE INDEX [IX_DrugPriceHistory_DrugId] ON [DrugPriceHistory] ([DrugId]);
GO

CREATE INDEX [IX_DrugPriceHistory_PharmacyId] ON [DrugPriceHistory] ([PharmacyId]);
GO

CREATE INDEX [IX_Drugs_CategoryId] ON [Drugs] ([CategoryId]);
GO

CREATE INDEX [IX_Drugs_CompanyId] ON [Drugs] ([CompanyId]);
GO

CREATE INDEX [IX_Drugs_ManufacturerId] ON [Drugs] ([ManufacturerId]);
GO

CREATE INDEX [IX_Drugs_PharmacyId] ON [Drugs] ([PharmacyId]);
GO

CREATE INDEX [IX_Feedbacks_UserId] ON [Feedbacks] ([UserId]);
GO

CREATE INDEX [IX_Inventories_DrugId] ON [Inventories] ([DrugId]);
GO

CREATE INDEX [IX_Inventories_PharmacyId] ON [Inventories] ([PharmacyId]);
GO

CREATE INDEX [IX_InventoryTransactions_InventoryId] ON [InventoryTransactions] ([InventoryId]);
GO

CREATE INDEX [IX_Invoices_SubscriptionId] ON [Invoices] ([SubscriptionId]);
GO

CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);
GO

CREATE INDEX [IX_Payments_SubscriptionId] ON [Payments] ([SubscriptionId]);
GO

CREATE INDEX [IX_PrescriptionItems_DrugId] ON [PrescriptionItems] ([DrugId]);
GO

CREATE INDEX [IX_PrescriptionItems_PrescriptionId] ON [PrescriptionItems] ([PrescriptionId]);
GO

CREATE INDEX [IX_Prescriptions_PharmacyId] ON [Prescriptions] ([PharmacyId]);
GO

CREATE INDEX [IX_ProhibitedDrugLogs_CompanyId] ON [ProhibitedDrugLogs] ([CompanyId]);
GO

CREATE INDEX [IX_ProhibitedDrugLogs_PharmacyId] ON [ProhibitedDrugLogs] ([PharmacyId]);
GO

CREATE INDEX [IX_Reports_GeneratorUserId] ON [Reports] ([GeneratorUserId]);
GO

CREATE INDEX [IX_SubscriptionRenewalRequests_CompanyId] ON [SubscriptionRenewalRequests] ([CompanyId]);
GO

CREATE INDEX [IX_SubscriptionRenewalRequests_PharmacyId] ON [SubscriptionRenewalRequests] ([PharmacyId]);
GO

CREATE INDEX [IX_SubscriptionRenewalRequests_SubscriptionId] ON [SubscriptionRenewalRequests] ([SubscriptionId]);
GO

CREATE INDEX [IX_Subscriptions_CompanyId] ON [Subscriptions] ([CompanyId]);
GO

CREATE INDEX [IX_Subscriptions_PharmacyId] ON [Subscriptions] ([PharmacyId]);
GO

CREATE INDEX [IX_Subscriptions_PlanId] ON [Subscriptions] ([PlanId]);
GO

CREATE INDEX [IX_UserAddresses_UserId] ON [UserAddresses] ([UserId]);
GO

CREATE INDEX [IX_UserProfiles_CompanyId] ON [UserProfiles] ([CompanyId]);
GO

CREATE INDEX [IX_UserProfiles_PharmacyId] ON [UserProfiles] ([PharmacyId]);
GO

CREATE INDEX [IX_UserRatings_UserId] ON [UserRatings] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260505200929_InitialCreate', N'6.0.0');
GO

COMMIT;
GO

