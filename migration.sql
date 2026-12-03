CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE TABLE "AdminUsers" (
        "Id" uuid NOT NULL,
        "Username" character varying(60) NOT NULL,
        "PasswordHash" character varying(255) NOT NULL,
        "Role" integer NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone,
        CONSTRAINT "PK_AdminUsers" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE TABLE "AuditEvents" (
        "Id" uuid NOT NULL,
        "EntityType" character varying(80) NOT NULL,
        "EntityId" character varying(80) NOT NULL,
        "Action" integer NOT NULL,
        "Summary" character varying(300) NOT NULL,
        "Actor" text,
        "DetailsJson" text,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone,
        CONSTRAINT "PK_AuditEvents" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE TABLE "Clients" (
        "Id" uuid NOT NULL,
        "Name" character varying(120) NOT NULL,
        "Cpf" character varying(14) NOT NULL,
        "Phone" character varying(20) NOT NULL,
        "Email" character varying(120),
        "Cep" character varying(10),
        "Address" character varying(250),
        "Notes" text,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone,
        CONSTRAINT "PK_Clients" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE TABLE "NotificationReadStates" (
        "Id" uuid NOT NULL,
        "UserKey" text NOT NULL,
        "LastClearedAtUtc" timestamp with time zone NOT NULL,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone,
        CONSTRAINT "PK_NotificationReadStates" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE TABLE "Pets" (
        "Id" uuid NOT NULL,
        "ClientId" uuid NOT NULL,
        "Name" character varying(120) NOT NULL,
        "Breed" text,
        "Size" text,
        "Age" text,
        "Food" text,
        "VermifugeDate" date,
        "AntiFleaDate" date,
        "VaccinationDate" date,
        "HasMedication" boolean NOT NULL,
        "MedicationName" text,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone,
        CONSTRAINT "PK_Pets" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Pets_Clients_ClientId" FOREIGN KEY ("ClientId") REFERENCES "Clients" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE TABLE "Subscriptions" (
        "Id" uuid NOT NULL,
        "ClientId" uuid NOT NULL,
        "PlanType" integer NOT NULL,
        "Amount" numeric(10,2) NOT NULL,
        "BathsPerCycle" integer NOT NULL,
        "BathDays" text NOT NULL,
        "StartDate" date NOT NULL,
        "DueDate" date NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone,
        CONSTRAINT "PK_Subscriptions" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Subscriptions_Clients_ClientId" FOREIGN KEY ("ClientId") REFERENCES "Clients" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE TABLE "Appointments" (
        "Id" uuid NOT NULL,
        "PetId" uuid NOT NULL,
        "SubscriptionId" uuid,
        "Date" date NOT NULL,
        "Time" time without time zone NOT NULL,
        "Status" integer NOT NULL,
        "IsOneOff" boolean NOT NULL,
        "Notes" text,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone,
        CONSTRAINT "PK_Appointments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Appointments_Pets_PetId" FOREIGN KEY ("PetId") REFERENCES "Pets" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_Appointments_Subscriptions_SubscriptionId" FOREIGN KEY ("SubscriptionId") REFERENCES "Subscriptions" ("Id") ON DELETE SET NULL
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE TABLE "Payments" (
        "Id" uuid NOT NULL,
        "SubscriptionId" uuid NOT NULL,
        "Amount" numeric(10,2) NOT NULL,
        "DueDate" date NOT NULL,
        "PaidAtUtc" timestamp with time zone,
        "Status" integer NOT NULL,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone,
        CONSTRAINT "PK_Payments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Payments_Subscriptions_SubscriptionId" FOREIGN KEY ("SubscriptionId") REFERENCES "Subscriptions" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_AdminUsers_Username" ON "AdminUsers" ("Username");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE INDEX "IX_Appointments_PetId" ON "Appointments" ("PetId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE INDEX "IX_Appointments_SubscriptionId" ON "Appointments" ("SubscriptionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE INDEX "IX_Clients_Cpf" ON "Clients" ("Cpf");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_NotificationReadStates_UserKey" ON "NotificationReadStates" ("UserKey");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE INDEX "IX_Payments_SubscriptionId" ON "Payments" ("SubscriptionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE INDEX "IX_Pets_ClientId" ON "Pets" ("ClientId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    CREATE INDEX "IX_Subscriptions_ClientId" ON "Subscriptions" ("ClientId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261201060040_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261201060040_InitialCreate', '10.0.0');
    END IF;
END $EF$;
COMMIT;

BEGIN;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261203000000_AddClientTaxidogTosa') THEN
    ALTER TABLE "Clients" ADD COLUMN "Taxidog" boolean NOT NULL DEFAULT TRUE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261203000000_AddClientTaxidogTosa') THEN
    ALTER TABLE "Clients" ADD COLUMN "Tosa" boolean NOT NULL DEFAULT TRUE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261203000000_AddClientTaxidogTosa') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261203000000_AddClientTaxidogTosa', '10.0.0');
    END IF;
END $EF$;
COMMIT;

