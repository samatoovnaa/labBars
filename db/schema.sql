DROP TABLE IF EXISTS "Incidents" CASCADE;
DROP TABLE IF EXISTS "Categories" CASCADE;
DROP TABLE IF EXISTS "Employees" CASCADE;

CREATE TABLE "Categories" (
    "Id" SERIAL PRIMARY KEY,
    "Name" varchar(100) NOT NULL
);

CREATE TABLE "Employees" (
    "Id" SERIAL PRIMARY KEY,
    "Name" varchar(100) NOT NULL,
    "Username" varchar(50) NOT NULL UNIQUE,
    "PasswordHash" varchar(255) NOT NULL,
    "Role" varchar(20) NOT NULL,
    CONSTRAINT "CK_Employees_Role" CHECK ("Role" IN ('Dispatcher', 'Engineer'))
);

CREATE TABLE "Incidents" (
    "Id" SERIAL PRIMARY KEY,
    "Number" varchar(50) NOT NULL UNIQUE,
    "Title" varchar(200) NOT NULL,
    "Description" varchar(2000) NOT NULL,
    "Status" varchar(20) NOT NULL,
    "CategoryId" INTEGER NOT NULL,
    "CreatedByUserId" INTEGER NOT NULL,
    "AssigneeUserId" INTEGER,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    
    CONSTRAINT "CK_Incidents_Status" CHECK ("Status" IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    CONSTRAINT "Incidents_CategoryId_fkey" FOREIGN KEY ("CategoryId") REFERENCES "Categories"("Id") ON DELETE RESTRICT,
    CONSTRAINT "Incidents_CreatedByUserId_fkey" FOREIGN KEY ("CreatedByUserId") REFERENCES "Employees"("Id") ON DELETE RESTRICT,
    CONSTRAINT "Incidents_AssigneeUserId_fkey" FOREIGN KEY ("AssigneeUserId") REFERENCES "Employees"("Id") ON DELETE SET NULL
);

CREATE UNIQUE INDEX "IX_Incidents_Number" ON "Incidents"("Number");
CREATE INDEX "IX_Incidents_Status" ON "Incidents"("Status");
CREATE INDEX "IX_Incidents_CategoryId" ON "Incidents"("CategoryId");
CREATE INDEX "IX_Incidents_CreatedByUserId" ON "Incidents"("CreatedByUserId");
CREATE INDEX "IX_Incidents_AssigneeUserId" ON "Incidents"("AssigneeUserId");