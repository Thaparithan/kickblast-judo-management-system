
-- CREATE FRESH SYSTEM DATABASE INSTANCE
CREATE DATABASE KickBlastJudoDB_01;
GO

-- SWITCH WORKSPACE STRICTLY TO THE RE-INITIALIZED SYSTEM DATABASE
USE KickBlastJudoDB_01;
GO

-- ============================================================================
-- 2. FULL SYSTEM TABLE STRUCTURES
-- ============================================================================

-- A. System Users (Authentication Gateway)
CREATE TABLE tblUsers (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    UserRole NVARCHAR(20) DEFAULT 'Operator',
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- B. Training Plan Tiers
CREATE TABLE tblTrainingPlans (
    PlanID INT IDENTITY(1,1) PRIMARY KEY,
    PlanName NVARCHAR(50) NOT NULL UNIQUE,
    MonthlyFee DECIMAL(10,2) NOT NULL CHECK (MonthlyFee >= 0.00),
    CompFeePerEntry DECIMAL(10,2) NOT NULL CHECK (CompFeePerEntry >= 0.00),
    CoachingFeePerHour DECIMAL(10,2) NOT NULL CHECK (CoachingFeePerHour >= 0.00)
);

-- C. Weight Categories Boundary Registry
CREATE TABLE tblWeightCategories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE,
    MaxWeightKG DECIMAL(5,2) NOT NULL CHECK (MaxWeightKG > 0.00)
);

-- D. Athlete Profiles Master Table
CREATE TABLE tblAthletes (
    AthleteID INT IDENTITY(1,1) PRIMARY KEY,
    AthleteName NVARCHAR(100) NOT NULL,
    ActualWeightKG DECIMAL(5,2) NOT NULL CHECK (ActualWeightKG > 0.00),
    CurrentPlanID INT NOT NULL FOREIGN KEY REFERENCES tblTrainingPlans(PlanID),
    TargetCategoryID INT NOT NULL FOREIGN KEY REFERENCES tblWeightCategories(CategoryID),
    RegisteredAt DATETIME DEFAULT GETDATE()
);

-- E. Weekly Private Coaching Records Tracker
CREATE TABLE tblCoachingLogs (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    AthleteID INT NOT NULL FOREIGN KEY REFERENCES tblAthletes(AthleteID) ON DELETE CASCADE,
    HoursTrained DECIMAL(4,1) NOT NULL CHECK (HoursTrained >= 0.0),
    WeekNumber INT NOT NULL CHECK (WeekNumber BETWEEN 1 AND 52),
    LoggedDate DATETIME DEFAULT GETDATE()
);

-- F. Competition Tournament Events Setup
CREATE TABLE tblCompetitions (
    CompetitionID INT IDENTITY(1,1) PRIMARY KEY,
    CompetitionName NVARCHAR(100) NOT NULL UNIQUE,
    RegistrationFee DECIMAL(10,2) NOT NULL CHECK (RegistrationFee >= 0.00)
);

-- G. Competition Registration Entries Mapping Ledger
CREATE TABLE tblCompetitionEntries (
    EntryID INT IDENTITY(1,1) PRIMARY KEY,
    AthleteID INT NOT NULL FOREIGN KEY REFERENCES tblAthletes(AthleteID) ON DELETE CASCADE,
    CompetitionID INT NOT NULL FOREIGN KEY REFERENCES tblCompetitions(CompetitionID) ON DELETE CASCADE,
    EntryDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Athlete_Competition UNIQUE (AthleteID, CompetitionID)
);

-- H. Historical Fee Calculation & Accounting Ledger
CREATE TABLE tblFeeCalculations (
    FeeID INT IDENTITY(1,1) PRIMARY KEY,
    AthleteName NVARCHAR(100) NOT NULL,
    BillingMonth NVARCHAR(50) NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending',
    GeneratedDate DATETIME DEFAULT GETDATE()
);
GO

-- ============================================================================
-- 3. SPEED SEARCH ENGINE INDEXES
-- ============================================================================
CREATE INDEX IX_tblAthletes_Name ON tblAthletes(AthleteName);
CREATE INDEX IX_tblCoachingLogs_AthleteID ON tblCoachingLogs(AthleteID);
CREATE INDEX IX_tblFeeCalculations_Month ON tblFeeCalculations(BillingMonth);
GO

-- ============================================================================
-- 4. SYSTEM VIEWS
-- ============================================================================

-- View 1: Athlete Comprehensive Details
CREATE VIEW vw_AthleteDetails AS
SELECT
    a.AthleteID,
    a.AthleteName,
    tp.PlanName AS TrainingPlan,
    tp.MonthlyFee,
    tp.CompFeePerEntry,
    tp.CoachingFeePerHour,
    a.ActualWeightKG,
    wc.CategoryName AS WeightCategory,
    wc.MaxWeightKG AS CategoryMaxWeight,
    CASE
        WHEN a.ActualWeightKG > wc.MaxWeightKG
            THEN CONCAT(CAST(a.ActualWeightKG - wc.MaxWeightKG AS NVARCHAR), ' kg ABOVE category')
        WHEN a.ActualWeightKG < wc.MaxWeightKG
            THEN CONCAT(CAST(wc.MaxWeightKG - a.ActualWeightKG AS NVARCHAR), ' kg BELOW category')
        ELSE 'Exactly at category weight'
    END AS WeightStatus,
    a.RegisteredAt
FROM tblAthletes a
INNER JOIN tblTrainingPlans tp ON a.CurrentPlanID = tp.PlanID
INNER JOIN tblWeightCategories wc ON a.TargetCategoryID = wc.CategoryID;
GO

-- View 2: Monthly Fee Ledger Processing Report
CREATE VIEW vw_MonthlyFeeReport AS
SELECT
    fc.FeeID,
    fc.AthleteName,
    fc.BillingMonth,
    fc.TotalAmount,
    fc.PaymentStatus,
    fc.GeneratedDate
FROM tblFeeCalculations fc;
GO

-- ============================================================================
-- 5. PERFORMANCE STORED PROCEDURES
-- ============================================================================

-- SP 1: Fetch All Records
CREATE PROCEDURE sp_GetAllAthletes
AS
BEGIN
    SELECT * FROM vw_AthleteDetails
    ORDER BY AthleteName;
END;
GO

-- SP 2: Lookup Entity Details
CREATE PROCEDURE sp_GetAthleteByID
    @AthleteID INT
AS
BEGIN
    SELECT * FROM vw_AthleteDetails
    WHERE AthleteID = @AthleteID;
END;
GO

-- SP 3: Write New Profile Transactions
CREATE PROCEDURE sp_InsertAthlete
    @AthleteName    NVARCHAR(100),
    @CurrentPlanID  INT,
    @ActualWeightKG DECIMAL(5,2),
    @TargetCategoryID INT
AS
BEGIN
    INSERT INTO tblAthletes (AthleteName, CurrentPlanID, ActualWeightKG, TargetCategoryID, RegisteredAt)
    VALUES (@AthleteName, @CurrentPlanID, @ActualWeightKG, @TargetCategoryID, GETDATE());

    SELECT SCOPE_IDENTITY() AS NewAthleteID;
END;
GO

-- SP 4: Modify Existing Records Matrix
CREATE PROCEDURE sp_UpdateAthlete
    @AthleteID      INT,
    @AthleteName    NVARCHAR(100),
    @CurrentPlanID  INT,
    @ActualWeightKG DECIMAL(5,2),
    @TargetCategoryID INT
AS
BEGIN
    UPDATE tblAthletes
    SET
        AthleteName      = @AthleteName,
        CurrentPlanID    = @CurrentPlanID,
        ActualWeightKG   = @ActualWeightKG,
        TargetCategoryID = @TargetCategoryID
    WHERE AthleteID = @AthleteID;
END;
GO

-- SP 5: Complete Cascade Deletion Workflow
CREATE PROCEDURE sp_DeleteAthlete
    @AthleteID INT
AS
BEGIN
    DELETE FROM tblAthletes
    WHERE AthleteID = @AthleteID;
END;
GO

-- SP 6: Commit Transaction Calculations
CREATE PROCEDURE sp_SaveFeeCalculation
    @AthleteName    NVARCHAR(100),
    @BillingMonth   NVARCHAR(50),
    @TotalAmount    DECIMAL(10,2)
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM tblFeeCalculations
        WHERE AthleteName = @AthleteName
          AND BillingMonth = @BillingMonth
    )
    BEGIN
        UPDATE tblFeeCalculations
        SET
            TotalAmount   = @TotalAmount,
            GeneratedDate = GETDATE()
        WHERE AthleteName = @AthleteName
          AND BillingMonth = @BillingMonth;
    END
    ELSE
    BEGIN
        INSERT INTO tblFeeCalculations (AthleteName, BillingMonth, TotalAmount, PaymentStatus, GeneratedDate)
        VALUES (@AthleteName, @BillingMonth, @TotalAmount, 'Pending', GETDATE());
    END;
END;
GO

-- SP 7: Lookup Target Month Parameters
CREATE PROCEDURE sp_GetMonthlyReport
    @BillingMonth NVARCHAR(50)
AS
BEGIN
    SELECT * FROM vw_MonthlyFeeReport
    WHERE BillingMonth LIKE '%' + @BillingMonth + '%'
    ORDER BY AthleteName;
END;
GO

-- SP 8: Validate Account Session Gateway
CREATE PROCEDURE sp_ValidateLogin
    @Username NVARCHAR(50),
    @Password NVARCHAR(50)
AS
BEGIN
    SELECT UserID, Username, UserRole
    FROM tblUsers
    WHERE Username = @Username
      AND Password = @Password;
END;
GO

-- ============================================================================
-- 6. REFERENCE PRODUCTION SEED DATA
-- ============================================================================
INSERT INTO tblUsers (Username, Password, UserRole) VALUES  
('admin', 'admin123', 'Administrator'),
('operator', 'op123', 'Operator');

INSERT INTO tblTrainingPlans (PlanName, MonthlyFee, CompFeePerEntry, CoachingFeePerHour) VALUES  
('Beginner', 250.00, 22.00, 9.00),
('Intermediate', 300.00, 22.00, 9.00),
('Elite', 350.00, 0.00, 9.00);

INSERT INTO tblWeightCategories (CategoryName, MaxWeightKG) VALUES  
('Flyweight', 66.00),
('Lightweight', 73.00),
('Light-Middleweight', 81.00),
('Middleweight', 90.00),
('Half-Heavyweight', 100.00),
('Heavyweight', 120.00);
GO