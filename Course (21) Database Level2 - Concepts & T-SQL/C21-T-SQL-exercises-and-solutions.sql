USE VehicleMakesDB;
------------------------------------------- VARIABLES -----------------------------------------------

-- Task 1: Declare an integer variable named @TargetYear and assign it the value 2020.
/* Then, declare another variable named @TotalCount and store the total count
of vehicles manufactured in that specific year using the first variable. */

DECLARE @TargetYear INT = 2020;
DECLARE @TotalCount INT = 0;

SELECT @TotalCount = COUNT(*) FROM VehicleDetails
WHERE Year = @TargetYear;

SELECT @TotalCount AS [Total Count]

-- Finally, select the variable to display the result.
PRINT 'Number of vehicles that made in the year (' 
+ CAST(@TargetYear AS CHAR(4)) + ') : '+ CAST(@TotalCount AS VARCHAR);

-- Task 2: Declare a variable named @SearchFuelType VARCHAR(50) and set it to 'GAS'.
/* Write a report query using this variable to join VehicleDetails with Fuel Types to list
the vehicle names, years, and fuel type names where the fuel type matches the variable. */

DECLARE @SearchFuelType VARCHAR(50) = 'GAS';

SELECT 
	VD.Vehicle_Display_Name,
	year, 
	FT.FuelTypeName 
FROM VehicleDetails VD
	JOIN FuelTypes FT ON VD.FuelTypeID = FT.FuelTypeID
WHERE FT.FuelTypeName = @SearchFuelType
ORDER BY VD.Year DESC;

------------------------------------------- IF STATEMENT -----------------------------------------------

-- Task 1: Declare a variable named @TargetYear INT and set it to 2022. 
-- Write an IF statement that checks if there are any vehicles manufactured in that year using EXISTS. 
-- If true, print a success message saying 'Vehicles found in this year.'.
GO

DECLARE @TargetYear INT = 2022;

IF EXISTS (SELECT TOP 1 1 FROM VehicleDetails WHERE Year = @TargetYear)
BEGIN
    PRINT 'Vehicles found in this year.';
END

-- Task 2: Declare an integer variable named @TotalCount. 
-- Store the total number of vehicles that have an Engine_Cylinders equal to 8. 
/* Use an IF...ELSE statement: if the count is greater than 100, print 'Large V8 
inventory'; otherwise, print 'Limited V8 inventory'. */

DECLARE @TotalCount INT;

SET @TotalCount = (SELECT COUNT(*) FROM VehicleDetails WHERE Engine_Cylinders = 8);

IF @TotalCount > 100
    PRINT 'Large V8 inventory';
ELSE
    PRINT 'Limited V8 inventory';

-- Task 3: Declare a variable named @CheckYear INT = 2020 and another @CheckCylinders INT = 4.
/* Write an IF statement to check if there is any vehicle matching 
BOTH the year and the 4 cylinders using logical operators. */
-- If it exists, select the top 5 vehicle names and years; otherwise, print 'No matching vehicles found'.

DECLARE @CheckYear INT = 2020;
DECLARE @CheckCylinders INT = 4;

IF EXISTS 
(
    SELECT TOP 1 1 
    FROM VehicleDetails 
    WHERE Year = @CheckYear AND Engine_Cylinders = @CheckCylinders
)
	BEGIN
		SELECT TOP 5 Vehicle_Display_Name, Year, Engine_Cylinders
		FROM VehicleDetails
		WHERE Year = @CheckYear AND Engine_Cylinders = @CheckCylinders;
	END
ELSE
	BEGIN
		PRINT 'No matching vehicles found';
	END

------------------------------------------- CASE STATEMENT -----------------------------------------------

-- Task 1: Write a query that selects the vehicle display name and year from VehicleDetails.
-- Use a Simple CASE statement on the 'Engine_Cylinders' column to create a new column named 'CylinderSizeCategory':
-- If cylinders = 4, return '4-Cylinder'.
-- If cylinders = 6, return '6-Cylinder'.
-- If cylinders = 8, return 'V8 Engine'.
-- Otherwise, return 'Other'.

SELECT Vehicle_Display_Name, Year, Engine_Cylinders,
	CASE VD.Engine_Cylinders
		WHEN 4 THEN '4-Cylinder'
		WHEN 6 THEN '6-Cylinder'
		WHEN 8 THEN 'V8 Engine'
		ELSE 'Other'
	END AS 'Cylinder_Size_Category'
FROM VehicleDetails VD;

-- Task 2: Write a query using a Searched CASE statement to categorize vehicles based on their production 'Year' 
-- into a new column named 'VehicleEra':
-- If Year >= 2020, return 'Modern Era'.
-- If Year >= 2010 and Year < 2020, return 'Recent Era'.
-- Otherwise, return 'Classic Era'.
-- Select the vehicle name and this new category.

SELECT Vehicle_Display_Name, Year,
	CASE
		WHEN YEAR >= 2020 THEN 'Modern Era'
		WHEN YEAR >= 2010 AND Year < 2020 THEN 'Recent Era'
		ELSE 'Classic Era'
	END AS 'Vehicle Era'
FROM VehicleDetails VD;


-- Task 3: Write a query to select vehicle display names, years, and engine liter display.
-- Use a CASE statement inside the ORDER BY clause to perform custom sorting:
-- Prioritize rows where Engine_Liter_Display is greater than or equal to 3.0 first (sort them as 1), 
-- and all other engines as 2. Sort ascending by this custom order.

SELECT Vehicle_Display_Name, Year, Engine_Liter_Display
FROM VehicleDetails
ORDER BY 	
	CASE
		WHEN Engine_Liter_Display >= 3 THEN 1
		ELSE 2
	END;

-- Task 4: Write a query that groups vehicles by their 'Year' (only for years >= 2020).
-- Use a CASE statement inside a SUM aggregation to count how many vehicles have 
-- exactly 4 cylinders versus other cylinder counts for each year.

-- I Can't solve it by (CASE Statement) and i solve it in this very bad performance query
SELECT Year, 
	(SELECT COUNT(*) FROM VehicleDetails IVD WHERE IVD.Engine_Cylinders = 4 AND IVD.Year = VD.Year) AS FourCylinderVehicles,
	(SELECT COUNT(*) FROM VehicleDetails IVD WHERE IVD.Engine_Cylinders <> 4 AND IVD.Year = VD.Year) AS OtherCylinderVehicles
FROM VehicleDetails VD
WHERE Year >= 2020
GROUP BY Year ORDER BY Year ASC;

-- Very Good Query and the performace of it is very well
SELECT 
    Year,
    SUM(CASE WHEN Engine_Cylinders = 4 THEN 1 ELSE 0 END) AS FourCylinderVehicles,  
    SUM(CASE WHEN Engine_Cylinders <> 4 THEN 1 ELSE 0 END) AS OtherCylinderVehicles
FROM 
    VehicleDetails 
WHERE 
    Year >= 2020
GROUP BY 
    Year;

-- Task 5: Write a query using Nested CASE statements to classify vehicles based on 'Engine_Cylinders' and 'Year':
-- If cylinders = 8, check the year: if Year >= 2015, return 'Modern V8', else return 'Classic V8'.
-- If cylinders = 4, return 'Fuel Efficient 4-Cylinder'.
-- For all other cases, return 'Standard Vehicle'.
-- Select the vehicle name, cylinders, year, and this nested classification column.

SELECT Vehicle_Display_Name, Engine_Cylinders, Year,
	CASE
		WHEN VD.Engine_Cylinders = 8 THEN
			CASE
				WHEN Year >= 2015 THEN 'Modern V8'
				ELSE 'Classic V8'
			END
		WHEN VD.Engine_Cylinders = 4 THEN 'Fuel Efficient 4-Cylinder'
		ELSE 'Standard Vehicle'
	END AS 'Vehicle Era'
FROM VehicleDetails VD;

------------------------------------------- WHILE STATEMENT -----------------------------------------------

-- Task 1: Write a T-SQL script using a WHILE loop with a counter variable @Counter starting at 2000 and ending at 2020. 
/* In each iteration, print the current year and the total count of 
vehicles manufactured in that year using the VehicleDetails table. */

DECLARE @Year INT = 2000;
DECLARE @TotalVehicles INT = 0;

WHILE @Year <= 2020
BEGIN
	SELECT @TotalVehicles = COUNT(*) FROM VehicleDetails WHERE Year = @Year;
	PRINT 'Year(' + CAST(@Year AS VARCHAR(4)) + ') : ' + CAST(@TotalVehicles AS VARCHAR) + ' Vehicle(s)';
	SET @Year = @Year + 1;
END

-- Task 2: Write a WHILE loop that acts as a simple counter starting from 1 up to 10. 
-- Inside the loop, print the counter value, but use a conditional IF statement with a BREAK command 
-- to exit the loop entirely when the counter reaches 5.
GO

DECLARE @Counter INT = 1;

WHILE @Counter <= 10
BEGIN
	IF @Counter = 5
		BREAK;
	PRINT @Counter;
	SET @Counter = @Counter + 1;
END

-- Task 3: Write Nested WHILE Loops to analyze cylinder configurations across specific year milestones.
-- Outer loop iterates through years: 2018, 2019, 2020.
-- Inner loop iterates through cylinder options: 4, 6, 8.
-- Inside the inner loop, count how many vehicles exist for that specific Year AND Cylinder count.
-- If the count is greater than 0, print a detailed formatted message showing the matrix combination and count.
DECLARE @Year INT = 2018;
DECLARE @CylindersCount INT = 4;
DECLARE @TotalVehicles INT = 0;

PRINT '---------------------------------------------';
WHILE @Year <= 2020
BEGIN
	WHILE @CylindersCount <= 8
	BEGIN
		SELECT @TotalVehicles = COUNT(*) FROM VehicleDetails 
			WHERE Year = @Year AND Engine_Cylinders = @CylindersCount
		IF @TotalVehicles != 0
			PRINT 'Year(' + CAST(@Year AS VARCHAR(4)) + ') & ' +
			'Cylinders Count (' + CAST(@CylindersCount AS VARCHAR(4))  +
			') : ' + CAST(@TotalVehicles AS VARCHAR) + ' Vehicle(s)';
		SET @CylindersCount = @CylindersCount + 2;
	END
	SET @Year = @Year + 1;
	SET @CylindersCount = 4;
	PRINT '---------------------------------------------';
END

-- Task 4: Write a script with a WHILE loop that iterates through years from 1957 to 2020.
-- Inside the loop:
-- (1) If the year is 2012, use CONTINUE to skip the print/processing for that specific year.
-- (2) For all other years, calculate the total number of vehicles manufactured in that year.
-- (3) If the total number of vehicles in that year is less than 100, use BREAK to terminate the loop entirely.
-- Otherwise, print the year and the vehicle count.
GO

DECLARE @Year INT = 1957;
DECLARE @TotalVehicles INT = 0;

WHILE @Year <= 2020
BEGIN
	IF @Year = 2012
	BEGIN
		SET @Year = @Year + 1;
		CONTINUE;
	END

	SELECT @TotalVehicles = COUNT(*) 
		FROM VehicleDetails WHERE Year = @Year;

	IF @TotalVehicles < 100
		BREAK;
	
	PRINT 'Year(' + CAST(@Year AS VARCHAR(4)) + ') : ' 
		+ CAST(@TotalVehicles AS VARCHAR) + ' Vehicle(s)';

	SET @Year = @Year + 1;
END


------------------------------------------- Error Handling -----------------------------------------------

-- Task 1: Write a TRY...CATCH block that triggers a conversion error 
-- (for example, trying to convert a non-numeric string to an integer, like SELECT CONVERT(INT, 'ABC');). 
-- Inside the CATCH block, use system error functions (ERROR_MESSAGE, ERROR_NUMBER, and ERROR_LINE) 
-- to display the details of the error.

BEGIN TRY
	SELECT CONVERT(INT, 'ABC');
END TRY
BEGIN CATCH
	SELECT 
		ERROR_MESSAGE() AS 'ERROR MESSAGE',
		ERROR_NUMBER() AS 'ERROR NUMBER',
		ERROR_LINE() AS 'ERROR LINE';
END CATCH

-- Task 2: Write a script with a TRY...CATCH block. 
-- Inside the TRY block, check if a specific vehicle ID (e.g., ModelID = 99999) exists in the MakeModels table. 
/* If it does not exist, use the THROW statement to raise a custom 
error with a specific error number (e.g., 50001) and message. */ 
-- Catch the error and print the error message.

BEGIN TRY
	IF NOT EXISTS
	(
		SELECT * FROM MakeModels
		WHERE ModelID = 99999
	)
		THROW 50001, 'Custom Error by throw statement', 1;
END TRY
BEGIN CATCH
	SELECT 
		ERROR_MESSAGE() AS 'ERROR MESSAGE',
		ERROR_NUMBER() AS 'ERROR NUMBER',
		ERROR_LINE() AS 'ERROR LINE';
END CATCH


------------------------------------------- Transaction -----------------------------------------------
-- Task 1: Write a T-SQL transaction block using TRY...CATCH to update the Year of a vehicle in the VehicleDetails table. 
-- For example, update the Year to 2024 where ID = 1. 
-- Ensure that if the operation succeeds, it commits, and if an error occurs, it rolls back.

BEGIN TRANSACTION;
BEGIN TRY
	UPDATE VehicleDetails SET Year = 2024 WHERE ID = 1;
	THROW 50500, 'Custom Error', 1;
	COMMIT;
END TRY
BEGIN CATCH
	ROLLBACK;
END CATCH

-- Task 2: Write a transaction that performs a cascading multi-table operation considering the correct hierarchy.
-- 1. Insert a new model into MakeModels.
-- 2. Insert a sub-model into SubModels linked to that new model.
-- 3. Insert a vehicle record into VehicleDetails linked to that sub-model.
-- Wrap everything in a TRANSACTION with TRY...CATCH.

BEGIN TRANSACTION;
BEGIN TRY
    DECLARE @NewModelID INT;
    DECLARE @NewSubModelID INT;

    INSERT INTO MakeModels (MakeID, ModelName)
    VALUES (3, 'New Model');

    SET @NewModelID = SCOPE_IDENTITY();

    INSERT INTO SubModels (ModelID, SubModelName)
    VALUES (@NewModelID, 'New SubModel');

    SET @NewSubModelID = SCOPE_IDENTITY();

    INSERT INTO 
	VehicleDetails 
	(MakeID, ModelID, SubModelID, BodyID, Vehicle_Display_Name, Year, DriveTypeID, FuelTypeID, NumDoors)
    VALUES (3, @NewModelID, @NewSubModelID, 57, 'New Car', 2026, 20, 14, 4);
	COMMIT;
	PRINT 'Operation completed successfully.';
END TRY
BEGIN CATCH
	ROLLBACK;
	PRINT 'Transaction rolled back due to an error : ' + ERROR_MESSAGE();
END CATCH

-- Task 3: Write a transaction that attempts to update vehicle data, but includes a business rule validation. 
-- Update the number of doors to 4 for a specific vehicle ID (e.g., ID = 2). 
-- Use an IF condition to check if an unexpected condition occurs (or simulate checking a condition), 
-- and if so, manually trigger a ROLLBACK TRANSACTION and throw/print
-- a custom error message. Otherwise, COMMIT TRANSACTION.

BEGIN TRANSACTION;

BEGIN TRY
    UPDATE VehicleDetails
    SET NumDoors = 4
    WHERE ID = 5;

    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('No vehicle found to update.', 16, 1);
    END

	-- Any other operations

    COMMIT TRANSACTION;
    PRINT 'Business validation passed, transaction committed.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
    BEGIN
        ROLLBACK TRANSACTION;
    END
    PRINT 'Business rule failed or error occurred. Transaction rolled back: ' + ERROR_MESSAGE();
END CATCH;

------------------------------------------- Variable Tables -----------------------------------------------

-- Task 1: Declare a table variable named @TopMakes with two columns: MakeID (INT) and MakeName (VARCHAR(100)).
-- Insert the first 5 records from the Makes table into this table variable.
-- Finally, write a SELECT statement to retrieve all records from @TopMakes ordered by MakeID.

DECLARE @TopMakes TABLE (
	MakeID INT PRIMARY KEY,
	MakeName VARCHAR(100)
);

INSERT INTO @TopMakes  SELECT TOP 5 * FROM Makes;

SELECT * FROM @TopMakes ORDER BY MakeID DESC;

-- Task 2: Declare a table variable named @YearlyStats with columns: VehicleYear (INT) and TotalVehicles (INT).
-- Populate this table variable by aggregating data from the VehicleDetails table, 
-- calculating the count of vehicles per Year for all years >= 2020.
-- Then, select from the table variable to display only the years where the total vehicles count is greater than 4000.

DECLARE @YearlyStats TABLE (
	VehicleYear INT,
	TotalVehicles INT
);

INSERT INTO @YearlyStats
	SELECT Year, COUNT(*) AS [Count Of Vehicles] FROM VehicleDetails WHERE Year >= 2020 GROUP BY Year;

SELECT * FROM @YearlyStats WHERE TotalVehicles > 4000;

-- Task 3: Declare a table variable named @TargetModels with a single column ModelID (INT).
-- Insert three specific ModelIDs of your choice into this table variable (e.g., 16, 18, 19).
-- Write a query that INNER JOINs the VehicleDetails table with this table variable (@TargetModels) 
-- to display the vehicle name, year, and model ID for the vehicles matching those specific models.

DECLARE @TargetModels TABLE (
	ModelID INT
);

INSERT INTO @TargetModels VALUES (16),(18),(19);

SELECT 
	TM.ModelID,
	Vehicle_Display_Name,
	Year 
FROM VehicleDetails VD
JOIN @TargetModels TM ON VD.ModelID = TM.ModelID ORDER BY ModelID;

------------------------------------------- TEMPORARY Tables -----------------------------------------------
-- Business Scenario 1: Isolate core dataset for vehicles manufactured from 2020 onwards 
-- into an intermediate scratch storage table (#ModernVehicles) for safe reporting.
DROP TABLE IF EXISTS #ModernVehicles;

CREATE TABLE #ModernVehicles(
	Vehicle_Display_Name NVARCHAR(200),
    Year SMALLINT,
    Make NVARCHAR(100),
    ModelName NVARCHAR(100)
);

INSERT INTO #ModernVehicles
SELECT 
    vd.Vehicle_Display_Name, 
    vd.Year, 
    m.Make, 
    mm.ModelName
FROM VehicleDetails vd
JOIN MakeModels mm ON vd.ModelID = mm.ModelID
JOIN Makes m ON vd.MakeID = m.MakeID
WHERE vd.Year >= 2020;
-- OR 

-- WITHOUT NEED TO CREATE TABLE DIRECTLY
/*
SELECT 
    vd.Vehicle_Display_Name, 
    vd.Year, 
    m.Make, 
    mm.ModelName
INTO #ModernVehicles
FROM VehicleDetails vd
JOIN MakeModels mm ON vd.ModelID = mm.ModelID
JOIN Makes m ON vd.MakeID = m.MakeID
WHERE vd.Year >= 2020;
*/

SELECT * FROM #ModernVehicles

-- Business Problem 2:
-- Your company's application needs to fetch a report showing vehicle details along with their fuel types.
-- However, there is a data quality issue: some vehicles in the database have a NULL (missing) fuel type.
-- Your backend task requires you to:
-- 1. Extract the vehicle details and fuel types into a separate working workspace (staging area).
-- 2. Fix the data quality issue inside this workspace by updating any NULL fuel types to read 'Standard Fuel' instead.
-- 3. Finally, output the clean, fully updated dataset so the application can consume it.
-- 
-- (Hint: Think about how you would hold data temporarily, modify it midway, and then select the final result).
DROP TABLE IF EXISTS #VehicleDetails;

CREATE TABLE #VehicleDetails(
    VehicleID INT,
    VehicleName VARCHAR(200),
    ModelYear INT,
    FuelType VARCHAR(50)
);

INSERT INTO #VehicleDetails SELECT 
	vd.ID, 
	vd.Vehicle_Display_Name,
	vd.Year, 
	vd.FuelTypeName
FROM VehicleMasterDetails vd;

UPDATE #VehicleDetails 
SET FuelType = 'Standard Fuel'
WHERE FuelType IS NULL;

SELECT * FROM #VehicleDetails;
-- OR
/* 
SELECT 
	vd.ID, 
	vd.Vehicle_Display_Name,
	vd.Year, 
	CASE
		WHEN FuelTypeName IS NULL THEN 'Standard Fuel'
		ELSE FuelTypeName
	END AS [FuelTypeName]
INTO #VehicleDetails 
FROM VehicleMasterDetails vd; 
*/

-- Business Problem 3:
-- Your application has a heavy reporting page that joins three large tables: 
-- VehicleDetails, DriveTypes, and FuelTypes. Because the database is massive, 
-- this query is running very slowly and frustrating users.
-- 
-- Your task is to optimize it using a Temporary Table and an Index:
-- 1. Extract the required data from those joined tables and store it inside a Temporary Table.
-- 2. Since users will constantly filter and group this data by the manufacturing 'Year', 
--    manually create a Non-Clustered Index on the 'Year' column of your temporary table to speed up searches.
-- 3. Run a final SELECT query (such as counting vehicles grouped by Year) against your temporary table 
--    to make sure it leverages the index and runs fast.

DROP TABLE IF EXISTS #VehicleDetails;

SELECT
    VD.ID,
    VD.Year,
    VD.FuelTypeID,
    VD.DriveTypeID,
    FT.FuelTypeName,
    DT.DriveTypeName
INTO #VehicleDetails
FROM VehicleDetails AS VD
INNER JOIN FuelTypes AS FT
    ON VD.FuelTypeID = FT.FuelTypeID
INNER JOIN DriveTypes AS DT
    ON VD.DriveTypeID = DT.DriveTypeID;

CREATE NONCLUSTERED INDEX IX_TempVehicleDetails_Year
ON #VehicleDetails (Year);

SELECT
    Year,
    COUNT(*) AS [Total Vehicles]
FROM #VehicleDetails
GROUP BY Year
ORDER BY Year;

------------------------------------------- Stored Procedures -----------------------------------------------

-- Business Scenario 1:
-- Update the 'SP_AddNewMake' procedure so that it checks if the manufacturer name already exists in the Makes table.
-- If it already exists, do not insert it and print a warning message. 
-- If it does not exist, proceed with the insertion.
GO

CREATE OR ALTER PROCEDURE SP_AddNewMake
    @MakeName VARCHAR(100),
	@NewID INT OUTPUT
AS
BEGIN 
	SET @NewID = NULL;

	IF NOT EXISTS (SELECT 1 FROM Makes WHERE Make = @MakeName)
	BEGIN
		INSERT INTO Makes (Make)
		VALUES (@MakeName);
		
		PRINT 'Manufacturer "' + @MakeName + '" added successfully.';

		SET @NewID =  SCOPE_IDENTITY();
	END
	ELSE
	BEGIN
		PRINT 'The manufacturer "' + @MakeName + '" already exists in the database. Insertion skipped.';
	END
END

-- Business Scenario 2:
-- Performance and security requirements dictate that front-end applications should not run ad-hoc queries. 
-- Create a Stored Procedure named 'SP_GetVehiclesByYear' that takes a manufacturing Year as an input parameter 
-- and returns all vehicle display names and door counts manufactured in that year.

GO

CREATE OR ALTER PROCEDURE SP_GetVehiclesByYear
    @ManufacturingYear INT
AS
BEGIN 
	SET NOCOUNT ON;

	IF @ManufacturingYear < 1886 OR @ManufacturingYear > YEAR(GETDATE()) + 1 OR @ManufacturingYear IS NULL
	BEGIN
		PRINT 'Invalid year value !!';
		RETURN;
	END

	SELECT Vehicle_Display_Name, NumDoors 
	FROM VehicleDetails
	WHERE Year = @ManufacturingYear;
END

-- Business Scenario 3:
-- An administrative panel requires a procedure to update the number of doors for a specific vehicle.
-- Write a Stored Procedure named 'SP_UpdateVehicleDoors' that takes the Vehicle ID and the new door count as parameters, 
-- performs the update, and checks if any row was actually affected.

GO

CREATE OR ALTER PROCEDURE SP_UpdateVehicleDoors
    @VehicleID INT,
	@NewDoorCount INT
AS
BEGIN 
	SET NOCOUNT ON;

	IF @NewDoorCount < 0 OR @NewDoorCount IS NULL
	BEGIN
		PRINT 'Invalid door count value !!';
		RETURN;
	END

	IF @VehicleID <= 0 OR @VehicleID IS NULL
	BEGIN
		PRINT 'Invalid vehicleID value !!';
		RETURN;
	END

	UPDATE VehicleDetails 
	SET NumDoors = @NewDoorCount
	WHERE ID = @VehicleID;

	RETURN @@ROWCOUNT;
END

-- Business Scenario 4:
-- When deleting a record from a core table (like a submodel), 
-- the system needs to report success or failure status back to the calling application.
-- Create a Stored Procedure named 'SP_DeleteSubModel' that accepts a SubModelID, attempts to delete it, 
-- and uses a `RETURN` statement with status codes (e.g., return 1 on success, return 0 if the record doesn't exist).

GO

CREATE OR ALTER PROCEDURE SP_DeleteSubModel
    @SubModelID INT
AS
BEGIN 
	SET NOCOUNT ON;

	IF @SubModelID <= 0 OR @SubModelID IS NULL
	BEGIN
		PRINT 'Invalid SubModelID value !!';
		RETURN;
	END

	BEGIN TRY
		DELETE dbo.SubModels 
		WHERE SubModelID = @SubModelID;

		IF @@ROWCOUNT > 0
		BEGIN
			RETURN 1;
		END
		ELSE
		BEGIN
			RETURN 0;
		END
	END TRY
	BEGIN CATCH
		RETURN -1;
	END CATCH
END

-- Business Scenario 5:
-- During deployment and debugging, database administrators often 
-- need to safely drop existing procedures before recreating them, 
-- or inspect the exact source text of a stored procedure stored on the server without opening the creation script file.
-- Write the T-SQL commands to:
-- 1. Safely drop the procedure 'SP_GetVehiclesByYear' if it exists.
-- 2. Use the system utility command to view the text/definition of an existing procedure like 'SP_AddNewMake'.

DROP PROCEDURE IF EXISTS SP_GetVehiclesByYear;
-- OR
-- TO MAKE THIS ADD (CREATE OR ALTER PROCEDURE NAME)
EXEC sp_helptext 'dbo.SP_AddNewMake';

-- Business Scenario 6:
-- An enterprise vehicle management system requires a robust, 
-- bulletproof Stored Procedure named 'SP_RegisterNewVehicleComplete'.
-- This procedure should handle a complete hierarchical registration workflow in a single atomic transaction:
-- 1. It accepts inputs for: MakeName, ModelName, SubModelName, Vehicle_Display_Name,
-- Year, BodyID, DriveTypeID, FuelTypeID, and NumDoors.
-- 2. It must include an OUTPUT parameter named @NewVehicleID INT OUTPUT 
-- to return the newly generated primary key back to the caller.
-- 3. Inside the procedure (wrapped in a TRANSACTION and TRY...CATCH block):
--    - Check if the given MakeName already exists in the Makes table. 
-- If it does not exist, insert it and capture its new MakeID. If it exists, use its existing MakeID.
--    - Insert a new record into MakeModels using that MakeID, and capture the new ModelID.
--    - Insert a new record into SubModels using that ModelID, and capture the new SubModelID.
--    - Finally, insert a comprehensive record into VehicleDetails linking all these hierarchical.
-- IDs, and capture the final vehicle ID via SCOPE_IDENTITY() into the @NewVehicleID output parameter.
-- 4. If any step fails, roll back the entire transaction and catch/print the error message.
-- Otherwise, commit successfully.
GO

CREATE OR ALTER PROCEDURE SP_RegisterNewVehicleComplete
	@MakeName NVARCHAR(100),
	@ModelName NVARCHAR(100),
	@SubModelName NVARCHAR(100),
	@Vehicle_Display_Name NVARCHAR(150),
	@Year INT, 
	@BodyID INT,
	@DriveTypeID INT,
	@FuelTypeID INT, 
	@NumDoors INT,
	@NewVehicleID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	SET @NewVehicleID = NULL;

	BEGIN TRANSACTION;
	
	BEGIN TRY
		IF @MakeName IS NULL OR @MakeName = ''
		BEGIN 
			PRINT 'Invalid make name !!';
			ROLLBACK;
			RETURN;
		END

		DECLARE @NewMakeID INT = NULL;

		SELECT @NewMakeID = MakeID FROM Makes WHERE Make = TRIM(@MakeName)

		IF @NewMakeID IS NULL
		BEGIN
			INSERT INTO dbo.Makes (Make) VALUES (TRIM(@MakeName));

			SET @NewMakeID = SCOPE_IDENTITY();
		END

		DECLARE @NewModelID INT = NULL;

		IF NULLIF(TRIM(@ModelName), '') IS NOT NULL
		BEGIN
			INSERT INTO MakeModels(MakeID, ModelName)
			VALUES (@NewMakeID, @ModelName)

			SET @NewModelID = SCOPE_IDENTITY();
		END
		ELSE
		BEGIN
			PRINT 'Invalid model name !!';
			ROLLBACK;
			RETURN;
		END

		DECLARE @NewSubModelID INT = NULL;

		IF NULLIF(TRIM(@SubModelName), '') IS NOT NULL
		BEGIN
			INSERT INTO SubModels(ModelID, SubModelName)
			VALUES (@NewModelID, @SubModelName)

			SET @NewSubModelID = SCOPE_IDENTITY();
		END
		ELSE
		BEGIN
			PRINT 'Invalid submodel name !!';
			ROLLBACK;
			RETURN;
		END

		IF NULLIF(TRIM(@Vehicle_Display_Name), '') IS NOT NULL
		BEGIN
			INSERT INTO VehicleDetails
			(MakeID, ModelID, SubModelID, BodyID, Vehicle_Display_Name, Year,
			DriveTypeID, Engine, Engine_CC, Engine_Cylinders, Engine_Liter_Display, FuelTypeID, NumDoors)
			VALUES (@NewMakeID, @NewModelID, @NewSubModelID, @BodyID,
			@Vehicle_Display_Name, @Year, @DriveTypeID, NULL, NULL, NULL, NULL, @FuelTypeID, @NumDoors)

			SET @NewVehicleID = SCOPE_IDENTITY();
		END
		ELSE
		BEGIN
			PRINT 'Invalid Vehicle_Display_Name !!';
			ROLLBACK;
			RETURN;
		END

		COMMIT
	END TRY
	BEGIN CATCH
		PRINT ERROR_Message();
		IF @@TRANCOUNT > 0
		BEGIN
			ROLLBACK;
		END
	END CATCH
END

------------------------------------------- Built-In Functions -----------------------------------------------
-- These aren't questions, just a simple example

-- 1. CONCAT & CONCAT_WS
-- Function: Merges two or more strings. CONCAT_WS merges with a separator and ignores NULL values.
SELECT CONCAT('Ahmed ', 'hosny');
SELECT CONCAT_WS(' ', 'ahmed', 'hosny', 'ahmed');

-- 2. UPPER & LOWER
-- Function: Converts text case to uppercase (UPPER) or lowercase (LOWER). Very useful in standardizing data before comparison.
SELECT UPPER('ahmed');
SELECT LOWER('AHMED');

-- 3. LEN
-- Function: Returns the length of the string (number of characters), ignoring trailing spaces.
SELECT LEN('AHMED HOSNY')

-- 4. LEFT & RIGHT
-- Function: Extracts a specific number of characters from the left or right of a string.
SELECT LEFT('AHMED', 3)
SELECT RIGHT('AHMED', 3)

-- 5. SUBSTRING
-- Function: Extracts a substring based on a starting point and the required length.
SELECT SUBSTRING('AHMED', 1, 5)

-- 6. REPLACE
-- Function: Searches for a specific text within a string and replaces it with another. (Commonly used in data cleaning).
SELECT REPLACE('random text', 'text', 'value')

-- 7. TRIM, LTRIM, RTRIM
-- Function: Removes spaces from a string. LTRIM from the left, RTRIM from the right, TRIM from both sides.
-- Here we artificially create spaces and then remove them for illustration.
SELECT TRIM('       random text            ');
SELECT RTRIM('       random text            ');
SELECT LTRIM('       random text            ');

-- 8. CHARINDEX
-- Function: Searches for the index of a specific character or word within a string. Returns an integer.
SELECT CHARINDEX('ED','AHMED');

-- 9. PATINDEX (Pattern Index)
/* Function: Similar to CHARINDEX but supports wildcards like % to search 
for a specific pattern (e.g., the first number appearing in the text). */

SELECT PATINDEX('%D', 'AHMED')

-- 10. STUFF
-- Function: Deletes a part of a string based on a specific length and position, then "stuffs" new text in its place.
SELECT STUFF('AHMED', 1, 3, 'S')

-- 11. REPLICATE
-- Function: Repeats a string a specified number of times. (Useful for creating simple text charts or padding).
SELECT REPLICATE('*', 4);

-- 12. REVERSE
-- Function: Reverses the order of characters in a string.
SELECT REVERSE('AHMED');

-- 13. SOUNDEX & DIFFERENCE (Less common functions)
-- Function: SOUNDEX converts text to a phonetic code (how it sounds),
-- DIFFERENCE compares two phonetic codes and returns a value from 0 to 4 (4 means exact phonetic match).
-- Useful for searching misspelled data that sounds the same.
SELECT SOUNDEX('AHMED');
SELECT DIFFERENCE('AHMED', 'AHMED *')


-- 1. GETDATE() & SYSDATETIME()
-- Function: Returns the current system date and time. SYSDATETIME provides higher precision in fractional seconds.
SELECT GETDATE();
SELECT SYSDATETIME()

-- 2. YEAR(), MONTH(), DAY()
-- Function: Extracts the year, month, or day as integers from a specific date.
SELECT DAY(GETDATE());
SELECT MONTH(GETDATE());
SELECT YEAR(GETDATE());

-- 3. DATETIMEFROMPARTS (Practical use on your database)
-- Function: Builds a real date from separate numbers (year, month, day). 
-- Since your database only has a Year field, we will convert it to a real date (e.g., January 1st of that year).
SELECT DATETIMEFROMPARTS(2026, 11, 16, 5, 10, 16, 50)
--						(YEAR, MONTH, DAY, HOUR, SECONDS, MILLISECONDS)

-- 4. DATEDIFF
-- Function: Calculates the difference between two dates based on a specific unit (years, months, days).
-- Here we calculate the car's age in years based on the current year compared to the production year.
SELECT DATEDIFF(DAY /* YEAR - MONTH - HOUR - MINUTE - SECOND - MILLISECOND */, GETDATE(), '2027-11-16');
---------------------------------------------------------------------------------
-- Without Use DATEDIFF
-- MORE PERFORMANCE => Because it is a simple arithmetic operation
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

SELECT 
	VD.Vehicle_Display_Name,
	(YEAR(GETDATE()) - VD.Year) AS [Car Age],
	VD.Year 
FROM VehicleDetails VD;
---------------------------------------------------------------------------------
-- Use DATEDIFF => For Practice
SELECT 
	VD.Vehicle_Display_Name, 
	DATEDIFF(YEAR, DATETIMEFROMPARTS(VD.Year, 1, 1, 0, 0, 0, 0), GETDATE()) AS [Car Age],
	VD.Year 
FROM VehicleDetails VD;

-- 5. DATEADD
-- Function: Adds (or subtracts) a specific time interval to an existing date.
-- Scenario: Suppose the car warranty is 5 years from the production date,
-- and we want to find out the warranty expiration date.
SELECT DATEADD(DAY, 5, '2020-12-12'); -- 2020-12-17 00:00:00.000
SELECT DATEADD(YEAR, 5, DATETIMEFROMPARTS(VD.Year, 1, 1, 0, 0, 0, 0)) FROM VehicleDetails VD;


-- 6. DATENAME & DATEPART
-- Function: Extracts a specific part of a date. DATENAME returns it as a string (e.g., 'January'),
-- while DATEPART returns it as a number.
SELECT DATENAME(MONTH, '2020-12-12'); -- December
SELECT DATENAME(DAY, '2020-12-12'); -- 12
SELECT DATENAME(YEAR, '2020-12-12'); -- 2020

-- 7. EOMONTH (End Of Month)
-- Function: Returns the last day of the month for a specific date.
-- (Relatively modern function and very important in financial reports).
-- Scenario: Finding the last day of the month the car was produced (assuming it was produced in month 1).
SELECT EOMONTH('2020-12-12'); -- 2020-12-31
SELECT DAY(EOMONTH('2020-12-12')); -- 31

-- 8. ISDATE
-- Function: Checks if the input text represents a valid date or not. (Returns 1 if valid and 0 if invalid).
-- Very useful during Data Migration to ensure there are no errors before conversion.
SELECT CASE ISDATE('AGGJDNBFJG')  WHEN 1 THEN 'Yes' ELSE 'No' END AS [Is Date]; -- 0
SELECT CASE ISDATE('2020-12-12')  WHEN 1 THEN 'Yes' ELSE 'No' END AS [Is Date]; -- 1

-- 9. FORMAT (Works with Dates and Numbers)
-- Function: Formats a date or number to fit specific languages or display formats 
-- (uses the .NET engine and is relatively slow on large tables).
SELECT FORMAT(CAST('2020-12-11' AS DATE), 'dd-MM-yyyy');

------------------------------------------- Window Functions -----------------------------------------------
/* ============================================================================
   LEVEL 1: BEGINNER (OVER & ROW_NUMBER)
   Table: [VehicleMakesDB].[dbo].[VehicleDetails]
   ============================================================================ */

-- Q1: Return Vehicle_Display_Name, Year, and Engine_CC, along with a row number (RowNum)
-- ordering all vehicles from newest to oldest (Year descending).
SELECT 
    ROW_NUMBER() OVER (ORDER BY [Year]) AS [Row_Order], 
    Vehicle_Display_Name, 
    [Year], 
    Engine_CC 
FROM VehicleDetails vd;   

-- Q2: Number the vehicles starting from 1 within each MakeID,
-- ordered by Year from newest to oldest.
SELECT 
    ROW_NUMBER() OVER (PARTITION BY MakeID ORDER BY [Year] DESC) AS [Row_Order], 
    Vehicle_Display_Name, 
    [Year], 
	MakeID,
    Engine_CC 
FROM VehicleDetails vd;  

-- Q3: Building on Q2, return only the single newest vehicle per MakeID
-- using ROW_NUMBER() (hint: use a CTE or subquery).
SELECT * FROM
(SELECT 
    ROW_NUMBER() OVER (PARTITION BY MakeID ORDER BY [Year] DESC) AS [Row_Order], 
    Vehicle_Display_Name, 
    [Year], 
	MakeID,
    Engine_CC 
FROM VehicleDetails vd) T
WHERE [Row_Order] = 1
ORDER BY MakeID;


/* ============================================================================
   LEVEL 2: INTERMEDIATE (RANK, DENSE_RANK & PARTITION BY WITH AGGREGATES)
   ============================================================================ */

-- Q4: Within each FuelTypeID, order vehicles by Engine_CC descending and display
-- ROW_NUMBER(), RANK(), and DENSE_RANK() side by side to observe ties in Engine_CC.
SELECT 
	FuelTypeID,
	Engine_CC,
	ROW_NUMBER() OVER (PARTITION BY FuelTypeID ORDER BY Engine_CC DESC) AS [RowNum],
	RANK() OVER (PARTITION BY FuelTypeID ORDER BY Engine_CC DESC) AS [Rank],
	DENSE_RANK() OVER (PARTITION BY FuelTypeID ORDER BY Engine_CC DESC) AS [Dense_Rank]
FROM VehicleDetails
WHERE Engine_CC IS NOT NULL AND FuelTypeID IS NOT NULL

-- Q5: Return ID, Vehicle_Display_Name, MakeID, and Engine_CC, plus a column showing
-- the average Engine_CC for that same MakeID on every row without using GROUP BY.
SELECT 
	ID,
	Vehicle_Display_Name,
	MakeID,
	Engine_CC, 
	AVG(Engine_CC) OVER (PARTITION BY MakeID) AS [AVG_Engine_CC]
FROM VehicleDetails;

-- Q6: Return Vehicle_Display_Name, Year, and Engine_CC, along with the total Engine_CC
-- for the same Year and an additional column calculating each vehicle's share (percentage)
-- of that year's total Engine_CC.
SELECT *, ((CAST (Engine_CC AS decimal(16,4))/Total_Engine_CC) * 100) AS [Share_Percentage] FROM
(SELECT
	Vehicle_Display_Name,
	Year,
	Engine_CC, 
	SUM(Engine_CC) OVER (PARTITION BY Year) AS [Total_Engine_CC]
FROM VehicleDetails) AS T


/* ============================================================================
   LEVEL 3: ADVANCED (LAG, LEAD & WINDOW FRAME SPECIFICATION)
   ============================================================================ */

-- Q7: Using LAG(), display MakeID, ModelID, Year, and Engine_Liter_Display along with
-- the previous row's Engine_Liter_Display within the same (MakeID, ModelID) ordered by Year ascending.
SELECT 
	MakeID, 
	ModelID,
	Year,
	Engine_Liter_Display,
	LAG(Engine_Liter_Display) OVER (PARTITION BY MakeID, ModelID ORDER BY Year) AS [Previous_Engine_Liter_Display]
FROM VehicleDetails
-- Q8: Using LEAD(), display Vehicle_Display_Name, Year, and Engine_Cylinders, and calculate
-- the difference in Engine_Cylinders between the current vehicle and the next vehicle
-- within the same MakeID ordered by Year.
SELECT 
	Vehicle_Display_Name,
	Year,
	Engine_Cylinders,
	LEAD(Engine_Cylinders) OVER (PARTITION BY MakeID ORDER BY Year) AS [Next_Engine_Cylinders],
	(CAST(Engine_Cylinders AS float) - LEAD(Engine_Cylinders) OVER (PARTITION BY MakeID ORDER BY Year)) AS [Difference_Engine_Cylinders]
FROM VehicleDetails

-- Q9: Return ID, MakeID, Year, and Engine_CC, and compute a moving average of Engine_CC
-- over a frame including only the previous row, current row, and next row
-- (ROWS BETWEEN 1 PRECEDING AND 1 FOLLOWING) partitioned by MakeID and ordered by Year.
SELECT 
    ID,
    MakeID,
    [Year],
    Engine_CC,
    AVG(Engine_CC) OVER (
        PARTITION BY MakeID 
        ORDER BY [Year]
        ROWS BETWEEN 1 PRECEDING AND 1 FOLLOWING
    ) AS [Moving_Avg_Engine_CC]
FROM VehicleDetails;

------------------------------------------- Practice on all previous lessons -----------------------------------------------

-- Business Scenario 1:
-- During data integration, duplicate vehicle records might accidentally exist per MakeID with the same Vehicle_Display_Name and Year.
-- Write a script that uses a Temporary Table (#UniqueVehicles) and ROW_NUMBER() to identify and isolate only 
-- the first occurrence of each vehicle (partitioned by MakeID and Vehicle_Display_Name, ordered by ID), then select the clean dataset.
DROP TABLE IF EXISTS #UniqueVehicles;

SELECT 
    ID,
    Vehicle_Display_Name,
    MakeID
INTO #UniqueVehicles
FROM (
	SELECT 
	    VD.ID,
        VD.Vehicle_Display_Name,
        VD.MakeID,
        ROW_NUMBER() OVER (
            PARTITION BY VD.Vehicle_Display_Name, VD.MakeID
            ORDER BY VD.ID
        ) AS [RowNumber]
	FROM VehicleDetails AS VD 
) AS RankedVehicles
WHERE [RowNumber] = 1;

SELECT ID, Vehicle_Display_Name, MakeID 
FROM #UniqueVehicles;

-- Business Scenario 2:
-- Generate a report showing all Makes and their vehicle counts, but with two specific formatting rules:
-- 1. Format the Make name to UPPERCASE and TRIM any accidental spaces.
-- 2. Include a column showing the average vehicle age in years calculated dynamically from the current date's year 
GO

DECLARE @Year INT = YEAR(GETDATE());

SELECT 
	VD.MakeID,
	UPPER(TRIM(M.Make)) AS [Make],
	COUNT(*) AS [Vehicles Count],
	ROUND(CAST(@Year AS FLOAT) - AVG(CAST(VD.Year AS FLOAT)), 2) AS [AVG Vehicles Age]
	FROM VehicleDetails VD
JOIN Makes M ON VD.MakeID = M.MakeID 
GROUP BY VD.MakeID, M.Make
ORDER BY [Vehicles Count] DESC;

-- Business Scenario 3:
-- Write a Stored Procedure 'sp_GetVehiclesPaged' that implements API server-side pagination.
-- Parameters: @PageNumber INT, @PageSize INT.
-- Return vehicles sorted by Year DESC and Vehicle_Display_Name ASC using OFFSET FETCH.
-- Include a safety validation using ISNULL / IIF so that if @PageNumber or @PageSize are <= 0 or NULL, 
-- they default to Page 1 and Page Size 10 respectively.

GO

CREATE OR ALTER PROCEDURE sp_GetVehiclesPaged
    @PageNumber INT, 
	@PageSize INT
AS
BEGIN 
	SET NOCOUNT ON;
	SET @PageNumber = ISNULL(IIF(@PageNumber <= 0, 1, @PageNumber), 1);
    SET @PageSize   = ISNULL(IIF(@PageSize <= 0, 10, @PageSize), 10);

	SELECT *
	FROM VehicleDetails VD
	ORDER BY VD.Year DESC, Vehicle_Display_Name ASC, VD.ID
	OFFSET (@PageSize) * (@PageNumber - 1) ROWS
	FETCH NEXT @PageSize ROWS ONLY;
END

EXEC sp_GetVehiclesPaged 1,10

GO

DROP PROCEDURE IF EXISTS sp_GetVehiclesPaged;

-- Business Scenario 4:
-- An interviewer asks: Write a script demonstrating the staging of small 
-- reference lookup data into a Table Variable (@DriveTypeLookup)
-- and joining it with VehicleDetails to calculate total vehicles per DriveType where Year >= 2018.
DECLARE @DriveTypeLookup TABLE (
	DriveTypeID INT PRIMARY KEY
)

INSERT INTO @DriveTypeLookup
SELECT DISTINCT 
	VD.DriveTypeID 
FROM VehicleDetails VD 
WHERE VD.DriveTypeID IS NOT NULL;

SELECT 
	DTL.DriveTypeID,
	COUNT(*) [Number_Of_Cars] 
FROM VehicleDetails VD
	JOIN @DriveTypeLookup DTL ON VD.DriveTypeID = DTL.DriveTypeID
WHERE VD.Year >= 2018
GROUP BY DTL.DriveTypeID
ORDER BY DTL.DriveTypeID;

-- Business Scenario 5:
-- For every vehicle under 'AC' (or MakeID = 2), list each vehicle's Display Name and Year.
-- Add a column showing the previous vehicle's year using LAG() and the next vehicle's year using LEAD() 
-- ordered by production Year ascending.

SELECT 
	Vehicle_Display_Name,
	Year,
	LAG(YEAR) OVER(ORDER BY Year, ID) AS PreviousYear,
	LEAD(YEAR) OVER(ORDER BY Year, ID) AS NextYear
FROM VehicleDetails
WHERE MakeID = 2;

-- next .sql file p7

------------------------------------------- Scalar Function -----------------------------------------------
-- Business Scenario 1:
-- The mobile app interface requires a standardized, clean vehicle label for display cards.
-- Write a Scalar Function named 'fn_GetVehicleDisplayName' that accepts a VehicleID (INT).
-- The function should retrieve the vehicle's Make, ModelName, SubModelName, and Year,
-- and return a single formatted string in the format: "Make ModelName (SubModelName) - Year".
-- If SubModelName is NULL, it should format it as: "Make ModelName - Year".
GO

CREATE OR ALTER FUNCTION fn_GetVehicleDisplayName (
	@VehicleID INT
)
RETURNS VARCHAR(100)
AS
BEGIN
	DECLARE @VehicleDetails VARCHAR(100) = (
		SELECT 
			CONCAT(Make, ' ' , MM.ModelName, IIF(SM.SubModelName IS NULL, '', ' (' + SM.SubModelName + ')'), ' - ', Year)
		FROM VehicleDetails VD 
			JOIN Makes M ON VD.MakeID = M.MakeID
			JOIN MakeModels MM ON VD.MakeID = MM.MakeID AND VD.ModelID = MM.ModelID
			LEFT JOIN SubModels SM ON VD.SubModelID = SM.SubModelID AND VD.ModelID = SM.ModelID
		WHERE VD.ID = @VehicleID
		);

	RETURN @VehicleDetails;
END

GO

SELECT dbo.fn_GetVehicleDisplayName(50);

GO

DROP FUNCTION IF EXISTS fn_GetVehicleDisplayName;

SELECT * FROM VehicleDetails WHERE SubModelID IS NULL;

-- Business Scenario 2:
-- The inventory reporting module needs to quickly evaluate the market density of specific manufacturers.
-- Create a Scalar Function named 'fn_GetMakeMarketSharePercentage' that accepts a MakeID (INT).
-- The function should calculate and return the percentage (DECIMAL(5,2)) of vehicles belonging to that Make 
-- compared to the total number of vehicles registered in the entire VehicleDetails table.
GO

CREATE OR ALTER FUNCTION fn_GetMakeMarketSharePercentage (
	@MakeID INT
)
RETURNS DECIMAL(5,2)
AS
BEGIN
	DECLARE @TotalVehiclesCount INT;
	DECLARE @TotalCountOfThatVehicle INT;

	SELECT
		@TotalVehiclesCount = COUNT(*),
		@TotalCountOfThatVehicle = COUNT(IIF(MakeID = @MakeID, 1, NULL))
	FROM dbo.VehicleDetails;

	DECLARE @MakePercentageOfVehicles DECIMAL(5,2) 
		= IIF(@TotalVehiclesCount = 0, 0, (CAST (@TotalCountOfThatVehicle AS float) / @TotalVehiclesCount) * 100);

	RETURN @MakePercentageOfVehicles;
END

GO

SELECT dbo.fn_GetMakeMarketSharePercentage(43) AS [Percentage Vehicles Belonging To That Make];

-- Business Scenario 3:
-- The compliance department needs a reusable function to check whether a vehicle qualifies as a "Classic Vehicle".
-- Write a Scalar Function named 'fn_IsClassicVehicle' that accepts a VehicleID (INT).
-- The function should calculate the vehicle's age relative to the current year. 
-- If the vehicle is 25 years old or older, return BIT value 1 (True); otherwise, return BIT value 0 (False).
GO

CREATE OR ALTER FUNCTION fn_IsClassicVehicle (
	@VehicleID INT
)
RETURNS BIT
AS
BEGIN
	IF @VehicleID IS NULL OR @VehicleID <= 0
		RETURN 0;
	
	DECLARE @VehicleAge INT = (SELECT YEAR(GETDATE()) - VD.Year FROM VehicleDetails VD WHERE ID = @VehicleID);

	DECLARE @IsClassicVehicle BIT = IIF(
		@VehicleAge IS NOT NULL AND @VehicleAge >= 25,
		1,
		0
	);

	RETURN @IsClassicVehicle;
END
GO

SELECT IIF(dbo.fn_IsClassicVehicle(5) = 1, 'YES', 'NO') AS [Is Classic];

SELECT dbo.fn_IsClassicVehicle(NULL)

------------------------------------------- Table Valued Function (ITVF) -----------------------------------------------
-- Business Scenario 1:
-- The search catalog team requires a lightweight, highly efficient reusable object to fetch vehicles 
-- filtered by a minimum production year.
-- Create an Inline Table-Valued Function (ITVF) named 'fn_GetVehiclesFromYear' that accepts @StartYear INT.
-- The function must return a table containing: ID, Vehicle_Display_Name, Year, MakeID, and ModelID 
-- for all vehicles with Year >= @StartYear.
GO
CREATE OR ALTER FUNCTION fn_GetVehiclesFromYear (
	@StartYear INT
)
RETURNS TABLE
AS
RETURN (
	SELECT ID, Vehicle_Display_Name, Year, MakeID, ModelID FROM VehicleDetails WHERE [Year] >= @StartYear
);
GO

SELECT * FROM dbo.fn_GetVehiclesFromYear(NULL);


-- Business Scenario 2:
-- The analytics dashboard requires an ITVF that summarizes manufacturing volume and door distribution per Make for a given fuel type.
-- Create an ITVF named 'fn_GetMakeSummaryByFuelType' that accepts @FuelTypeID INT.
-- The function should return: MakeID, Make, TotalVehicles (COUNT), AvgDoors (AVG), MinYear (MIN), and MaxYear (MAX).
GO
CREATE OR ALTER FUNCTION fn_GetMakeSummaryByFuelType (
	@FuelTypeID INT
)
RETURNS TABLE
AS
RETURN (
	SELECT 
		VD.MakeID,
		Make, 
		COUNT(*) AS TotalVehicles,
		AVG(NumDoors) AS AvgDoors,
		MIN([Year]) AS MinYear, 
		MAX([Year]) AS MaxYear 
	FROM VehicleDetails VD
		JOIN Makes M ON VD.MakeID = M.MakeID 
	WHERE VD.FuelTypeID = @FuelTypeID
	GROUP BY VD.MakeID, Make
);
GO

SELECT * FROM dbo.fn_GetMakeSummaryByFuelType(14);
DROP FUNCTION IF EXISTS dbo.fn_GetMakeSummaryByFuelType;

-- Business Scenario 3:
-- The reporting module needs to evaluate manufacturer diversity for a specific body style.
-- Write a query that JOINs the 'Makes' table with the ITVF 'fn_GetVehiclesFromYear(2020)' 
-- alongside 'FuelTypes' and 'DriveTypes' lookup tables to display:
-- Make, Vehicle_Display_Name, Year, FuelTypeName, and DriveTypeName for all modern vehicles.

SELECT
	FN.*,
	M.Make,
	FT.FuelTypeName,
	DT.DriveTypeName
FROM dbo.fn_GetVehiclesFromYear(2020) FN
	JOIN VehicleDetails VD ON FN.ID = VD.ID
	JOIN Makes M ON FN.MakeID = M.MakeID 
	JOIN FuelTypes FT ON VD.FuelTypeID = FT.FuelTypeID
	JOIN DriveTypes DT ON VD.DriveTypeID = DT.DriveTypeID

DROP FUNCTION IF EXISTS  fn_GetVehiclesFromYear;

-- Business Scenario 4:
-- The reporting module needs a function that takes a manufacturing Year threshold (@MinYear INT) 
-- and returns a table containing VehicleID, VehicleName, Year, and a calculated column 'Category'.
-- The 'Category' must be assigned dynamically using procedural logic inside the function:
--   - 'Modern' if Year >= 2020
--   - 'Mid-Range' if Year between 2010 and 2019
--   - 'Legacy' if Year < 2010
-- Implement this using a Multi-Statement Table-Valued Function named 'fn_GetCategorizedVehicles'.

GO
CREATE OR ALTER FUNCTION fn_GetCategorizedVehicles (
	@MinYear INT
)
RETURNS @GetCategorizedVehicles TABLE (
    VehicleID INT PRIMARY KEY, 
	VehicleName VARCHAR(100), 
	Year SMALLINT,
	Category VARCHAR(10)
)
AS
BEGIN 
	INSERT INTO @GetCategorizedVehicles
	SELECT 
		ID, 
		Vehicle_Display_Name, 
		[Year],
		CASE 
			WHEN VD.Year >= 2020 THEN 'Modern'
			WHEN VD.Year BETWEEN 2010 AND 2019 THEN 'Mid-Range'
			ELSE 'Legacy'
		END AS 'Category'
	FROM VehicleDetails VD
	WHERE VD.Year >= @MinYear
	
	RETURN;
END
GO

SELECT * FROM dbo.fn_GetCategorizedVehicles(1999) ORDER BY [Year];

-- Business Scenario 5:
-- The executive summary API requires a consolidated breakdown per 
-- Make for a specific body style (@BodyID INT).
-- Write an MSTVF named 'fn_GetMakeBodyStyleSummary' returning a custom table
-- (@ResultTable) with columns:
--   - MakeID (INT), MakeName (VARCHAR(100)), TotalVehicles (INT), 
-- AverageDoors (DECIMAL(4,2)), Status (VARCHAR(50)).
-- Procedure requirements inside the MSTVF:
--   1. Insert aggregated data grouped by Make for the specified BodyID.
--   2. Update the 'Status' column: if TotalVehicles > 10, set status to 
-- 'High Density', otherwise set to 'Low Density'.

GO
CREATE OR ALTER FUNCTION fn_GetMakeBodyStyleSummary (
	@BodyID INT
)
RETURNS @ResultTable TABLE (
    MakeID INT, 
	MakeName VARCHAR(100), 
	TotalVehicles INT,
	AverageDoors DECIMAL(4,2),
	[Status] VARCHAR(50)
)
AS
BEGIN 
	INSERT INTO @ResultTable
	SELECT 
		T.*,
		CASE 
			WHEN T.TotalVehicles > 10 THEN 'High Density'
			ELSE 'Low Density' 
		END
	FROM
	(
	SELECT 
		VD.MakeID,
		M.Make,
		COUNT(*) AS TotalVehicles,
		AVG(CAST(VD.NumDoors AS FLOAT)) AS AverageDoors
	FROM VehicleDetails VD
		JOIN Makes M ON VD.MakeID = M.MakeID
	WHERE VD.BodyID = @BodyID
	GROUP BY VD.MakeID, M.Make
	) AS T
	
	RETURN;
END
GO

SELECT * FROM dbo.fn_GetMakeBodyStyleSummary(2);

------------------------------------------- Dynamic SQL & SQL Injection Attack -----------------------------------------------

-- Business Scenario 1:
-- The search API allows clients to filter vehicles dynamically by optional parameters (@MakeID, @Year, @FuelTypeID) 
-- and dynamically set the sort column (@SortColumn) and sort order (@SortDirection: 'ASC' or 'DESC').
-- Write a safe Stored Procedure named 'sp_SearchVehiclesDynamic' using Dynamic SQL with sp_executesql and QUOTENAME 
-- to protect against SQL Injection while maintaining performance via query plan reuse.

GO
CREATE OR ALTER PROCEDURE sp_SearchVehiclesDynamic
	@MakeID INT,
	@Year INT,
	@FuelTypeID INT,
	@SortColumn VARCHAR(20),
	@SortDirection VARCHAR(4)
AS
BEGIN
	DECLARE @SQL NVARCHAR(MAX) = N'SELECT * FROM VehicleDetails';

	DECLARE @IsMakeIDNullOREmpty BIT =  IIF(@MakeID IS NOT NULL, 1, 0);
	DECLARE @IsYearNullOREmpty BIT =  IIF(@Year IS NOT NULL, 1, 0);
	DECLARE @IsFuelTypeIDNullOREmpty BIT =  IIF(@FuelTypeID IS NOT NULL, 1, 0);

	IF @IsMakeIDNullOREmpty = 1 OR @IsYearNullOREmpty = 1 OR @IsFuelTypeIDNullOREmpty = 1
	BEGIN
		SET @SQL = @SQL + N' WHERE';

		DECLARE @CountOFVariablesToFilterWith SMALLINT = 0;

		IF @IsMakeIDNullOREmpty = 1 
		BEGIN
			SET @SQL = @SQL + N' MakeID = @pMakeID';

			SET @CountOFVariablesToFilterWith = @CountOFVariablesToFilterWith + 1;
		END

		IF @IsYearNullOREmpty = 1 
		BEGIN
			IF @CountOFVariablesToFilterWith > 0
				SET @SQL = @SQL + N' AND Year = @pYear';
			ELSE
				SET @SQL = @SQL + N' Year = @pYear';

			SET @CountOFVariablesToFilterWith = @CountOFVariablesToFilterWith + 1;
		END

		IF @IsFuelTypeIDNullOREmpty = 1 
		BEGIN
			IF @CountOFVariablesToFilterWith > 0
				SET @SQL = @SQL + N' AND FuelTypeID = @pFuelTypeID';
			ELSE
				SET @SQL = @SQL + N' FuelTypeID = @pFuelTypeID';
		END

	END


	IF @SortColumn IN ('BodyID', 'DriveTypeID', 'Engine', 
		'Engine_CC', 'Engine_Liter_Display',
		'Engine_Liter_Display', 'FuelTypeID', 
		'ID', 'MakeID',
		'ModelID', 'NumDoors',
		'SubModelID', 'Vehicle_Display_Name')
	BEGIN 
		SET @SQL = @SQL + N' ORDER BY ' + QUOTENAME(@SortColumn);

		IF UPPER(@SortDirection) IN ('DESC', 'ASC')
			SET @SQL = @SQL + N' ' + UPPER(@SortDirection);
	END

	PRINT @SQL;

	DECLARE @ParamDefinition NVARCHAR(MAX) = N'@pMakeID INT, @pYear INT, @pFuelTypeID INT';

	EXEC sp_executesql
		@stmt = @SQL,
		@params = @ParamDefinition,
		@pMakeID = @MakeID,
		@pYear = @Year,
		@pFuelTypeID = @FuelTypeID;
END
GO

EXEC dbo.sp_SearchVehiclesDynamic 3, 1987, 14, 'BodyID', 'DESC';

SELECT * FROM VehicleDetails WHERE MakeID = 3 ORDER BY Year

SELECT * FROM VehicleDetails ORDER BY BodyID DESC

-- Business Scenario 2:
-- The database maintenance job needs a generic utility procedure 'sp_GetTableRecordCount' 
-- that takes a table name (@TableName VARCHAR(100)) and safely counts total rows dynamically.
-- Validate that the table exists in sys.tables before constructing the query and use QUOTENAME 
-- to sanitize the object identifier against injection attacks.

GO
CREATE OR ALTER PROCEDURE sp_GetTableRecordCount
	@TableName VARCHAR(100)
AS
BEGIN
	IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = @TableName)
		RETURN;

	DECLARE @SQL NVARCHAR(MAX) = N'SELECT COUNT(*) AS [Rows_Count] FROM ' + QUOTENAME(@TableName);

	EXEC sp_executesql @SQL;
END
GO

EXEC dbo.sp_GetTableRecordCount 'Makes';


------------------------------------------- After Trigger -----------------------------------------------
/*
==================================================================================================
BUSINESS SCENARIO 1:
The security and compliance team requires an automated audit trail for every new vehicle added to
the database. Whenever a new row is inserted into 'VehicleDetails', a trigger must automatically 
capture the new VehicleID, log the action type as 'INSERT', and record the system user and timestamp 
into an audit table named 'VehicleAuditLog'.
==================================================================================================
*/
CREATE TABLE VehicleAuditLog (
	AuditID INT IDENTITY(1,1) PRIMARY KEY,
	VehicleID INT NOT NULL,
	ActionType VARCHAR(6) NOT NULL CHECK (ActionType IN ('INSERT', 'DELETE', 'UPDATE')),
	SYS_USERNAME NVARCHAR(128) NOT NULL,
	DateTimeOfAction DATETIME2 DEFAULT SYSDATETIME()
);

--GO
--CREATE TRIGGER tri_VehicleAuditLog
--ON VehicleDetails
--AFTER INSERT
--AS
--BEGIN
--    SET NOCOUNT ON;

--    INSERT INTO VehicleAuditLog (VehicleID, ActionType, SYS_USERNAME, DateTimeOfAction)
--	SELECT I.ID, 'INSERT', SYSTEM_USER, SYSDATETIME() FROM inserted I
--END;   

/*
==================================================================================================
BUSINESS SCENARIO 2:
To optimize dashboard performance and eliminate expensive COUNT(*) aggregations, the 'Makes' 
table maintains a 'TotalVehiclesCount' column. Create an AFTER INSERT trigger on 'VehicleDetails' 
that dynamically increments the 'TotalVehiclesCount' in the 'Makes' table for every newly added 
vehicle, supporting both single and bulk insert operations seamlessly.
==================================================================================================
*/

CREATE TABLE MakesDataAndCount (
	MakeID INT PRIMARY KEY,
	Make varchar(100),
	TotalVehiclesCount INT CHECK (TotalVehiclesCount >= 0) NOT NULL DEFAULT 0
);

-- FIRST TIME ONLY
INSERT INTO MakesDataAndCount (MakeID, Make, TotalVehiclesCount)
SELECT M.MakeID, Make, COUNT(VD.ID) AS VehicleCount FROM VehicleDetails VD
RIGHT JOIN Makes M ON  VD.MakeID = M.MakeID
GROUP BY M.MakeID, Make;


--GO
--CREATE TRIGGER tri_VehicleInsert ON VehicleDetails
--AFTER INSERT
--AS
--BEGIN
--    SET NOCOUNT ON;

--	UPDATE MakesDataAndCount
--	SET TotalVehiclesCount = TotalVehiclesCount + (SELECT COUNT(*) FROM inserted I WHERE I.MakeID = MakesDataAndCount.MakeID)
--	WHERE MakeID IN (SELECT MakeID FROM inserted);

--	-- OR THAT ↓ (MORE Performace And MORE Readable)

--	--UPDATE MDC
-- --   SET MDC.TotalVehiclesCount = MDC.TotalVehiclesCount + Inc.AddedCount
-- --   FROM MakesDataAndCount AS MDC
-- --   INNER JOIN (
-- --       SELECT
-- --           I.MakeID,
-- --           COUNT(*) AS AddedCount
-- --       FROM inserted AS I
-- --       WHERE I.MakeID IS NOT NULL
-- --       GROUP BY I.MakeID
-- --   ) AS Inc
-- --       ON MDC.MakeID = Inc.MakeID;
--END;

/*
==================================================================================================
BUSINESS SCENARIO 3:
The inventory management team needs to track modifications made to vehicle door counts.
Create an AFTER UPDATE trigger on 'VehicleDetails' that inspects whether the 'NumDoors' column 
was updated. If a change occurs, it must log the VehicleID, the old value (from 'Deleted'), 
the new value (from 'Inserted'), the user who modified it, and the execution timestamp into 'VehicleHistoryLog'.
==================================================================================================
*/

CREATE TABLE VehicleHistoryLog (
	ChangeID INT IDENTITY(1,1) PRIMARY KEY,
	VehicleID INT NOT NULL,
	SYS_USER NVARCHAR(128) NOT NULL,
	OldNumDoors INT NOT NULL,
	NewNumDoors INT NOT NULL, -- We are assuming here that all vehicles are cars with doors
	DateTimeOfModification DATETIME2 DEFAULT SYSDATETIME()
);

--GO
--CREATE TRIGGER tri_VehicleUpdate_NumDoors
--ON VehicleDetails
--AFTER UPDATE
--AS
--BEGIN
--    SET NOCOUNT ON;

--	IF NOT UPDATE(NumDoors)
--		RETURN;

--	INSERT INTO VehicleHistoryLog (VehicleID, SYS_USER, OldNumDoors, NewNumDoors, DateTimeOfModification)
--	SELECT D.ID, SYSTEM_USER, D.NumDoors, I.NumDoors, SYSDATETIME() FROM deleted D
--	JOIN inserted I ON D.ID = I.ID WHERE D.NumDoors <> I.NumDoors
--END

/*
==================================================================================================
BUSINESS SCENARIO 4:
A core business rule dictates that a vehicle's production year cannot be modified to a year 
earlier than its currently recorded production year. Create an AFTER UPDATE trigger on 'VehicleDetails' 
that compares the new year in 'Inserted' against the old year in 'Deleted'. If a reduction is 
detected, raise an error and roll back the entire transaction.
==================================================================================================
*/

--GO
--CREATE TRIGGER tri_VehicleUpdate_Year
--ON VehicleDetails
--AFTER UPDATE
--AS
--BEGIN
--    SET NOCOUNT ON;

--	IF NOT UPDATE(YEAR)
--		RETURN;

--	IF EXISTS (SELECT 1 FROM deleted D JOIN inserted I ON D.ID = I.ID WHERE D.Year > I.Year)
--	BEGIN
--		ROLLBACK;
		
--		THROW 50001, 'New updated year value can not be less than old value', 1;
--	END
--END

/*
==================================================================================================
BUSINESS SCENARIO 5:
To prevent accidental data loss, deleted vehicle records must be preserved for historical reference. 
Create an AFTER DELETE trigger on 'VehicleDetails' that automatically intercepts deleted rows 
from the 'Deleted' pseudo-table and archives their details into a separate table named 
'VehicleDetailsArchive' along with the deletion user and timestamp.
==================================================================================================
*/

CREATE TABLE VehicleDetailsArchive (
	ID INT IDENTITY(1,1) PRIMARY KEY,
	VehicleID INT NOT NULL, -- I NOW HERE IS MORE TABLE IN ORIGNAL ROW BUT I MAKE THIS FOR SIMPLICITY
	SYS_USER NVARCHAR(128) NOT NULL,
	DateTimeOfDeletion DATETIME2 DEFAULT SYSDATETIME() NOT NULL
);

--GO
--CREATE TRIGGER tri_VehicleDelete_Archive
--ON VehicleDetails
--AFTER DELETE
--AS
--BEGIN
--    SET NOCOUNT ON;

--	INSERT INTO VehicleDetailsArchive (VehicleID, SYS_USER, DateTimeOfDeletion)
--	SELECT ID, SYSTEM_USER, SYSDATETIME() FROM deleted
--END

------------------------------------------- Instead Of Triggers -----------------------------------------------
/*
==================================================================================================
BUSINESS SCENARIO 1:
To maintain clean database naming conventions, raw text inputs for vehicle display names must 
be automatically trimmed of leading/trailing spaces and converted to UPPERCASE before saving. 
Create an INSTEAD OF INSERT trigger on 'VehicleDetails' that intercepts the insert command, 
normalizes the text fields, checks for duplicates, and inserts clean data.
==================================================================================================
*/

--GO
--CREATE TRIGGER tri_CustomizeVehicleInputName 
--ON VehicleDetails
--INSTEAD OF INSERT
--AS 
--BEGIN
--	DECLARE @InsertedVehicleNamesWithTrimAndUppercase TABLE (
--		Vehicle_Display_Name NVARCHAR(100)
--	);

--	INSERT INTO @InsertedVehicleNamesWithTrimAndUppercase (Vehicle_Display_Name)
--	SELECT DISTINCT UPPER(TRIM(I.Vehicle_Display_Name))
--	FROM inserted I;

--	DECLARE @NumberOfRowsToInsert INT =  @@RowCount;

--	IF EXISTS(SELECT 1 FROM VehicleDetails VD 
--	WHERE UPPER(TRIM(VD.Vehicle_Display_Name)) 
--	IN (SELECT UPPER(TRIM(I.Vehicle_Display_Name)) FROM @InsertedVehicleNamesWithTrimAndUppercase I))
--	OR 
--	(@NumberOfRowsToInsert < (SELECT COUNT(IIF(1 = 1, 1, 0)) FROM inserted))
--	BEGIN
--		ROLLBACK;
--		THROW 50001, 'You can not insert value that already in Vehicle_Display_Name table', 1;
--	END
	
--	INSERT INTO VehicleDetails 
--	SELECT 
--		Vehicle_Display_Name
--	FROM @InsertedVehicleNamesWithTrimAndUppercase I
--END

/*
==================================================================================================
BUSINESS SCENARIO 2:
Direct INSERT operations on complex Views that join multiple tables are blocked by SQL Server.
Create an INSTEAD OF INSERT trigger on the 'vw_VehicleFullDetails' view. When a client application
inserts a record into this view, the trigger intercepts the operation, checks/inserts the 'Makes' 
table if necessary, and then inserts the vehicle record into 'VehicleDetails'.
==================================================================================================
*/
GO
CREATE OR ALTER TRIGGER tri_CustomizeVehicleInputName
ON vw_VehicleFullDetails
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Makes (Make)
    SELECT DISTINCT TRIM(I.Make)
    FROM inserted AS I
    WHERE I.Make IS NOT NULL
      AND TRIM(I.Make) <> ''
      AND NOT EXISTS (
          SELECT 1
          FROM Makes AS M
          WHERE UPPER(TRIM(M.Make)) = UPPER(TRIM(I.Make))
      );

    INSERT INTO VehicleDetails (MakeID, Year, NumDoors)
    SELECT
        COALESCE(M.MakeID, I.MakeID),
        I.Year,
        I.NumDoors
    FROM inserted AS I
    LEFT JOIN Makes AS M
        ON UPPER(TRIM(I.Make)) = UPPER(TRIM(M.Make));
END;
GO

------------------------------------------- Cursors -----------------------------------------------
-- Problem Scenario 1:
-- Write a basic T-SQL cursor that iterates through all records in the 'Makes' table row-by-row.
-- For each record, fetch the MakeID and Make name into local variables and print them in the format: 
-- "Manufacturer ID: [MakeID] | Name: [Make]". Ensure proper lifecycle management (DECLARE, OPEN, FETCH, CLOSE, DEALLOCATE).
GO
DECLARE SCursor_AllMakes CURSOR STATIC FOR
SELECT MakeID, Make FROM Makes 

DECLARE @MakeID INT , @Make NVARCHAR(100);

OPEN SCursor_AllMakes;

FETCH NEXT FROM SCursor_AllMakes INTO @MakeID, @Make;

WHILE @@FETCH_STATUS = 0
BEGIN
	PRINT 'Manufacturer ID: ' + CAST(@MakeID AS NVARCHAR(12)) + ' | Name: ' + ISNULL(@Make, '');
	FETCH NEXT FROM SCursor_AllMakes INTO @MakeID, @Make;
END

CLOSE SCursor_AllMakes;

DEALLOCATE SCursor_AllMakes;

-- Problem Scenario 2:
-- You need to process a row-by-row batch operation on 'VehicleDetails' where the underlying table might receive 
-- concurrent UPDATEs during execution.
-- Declare a STATIC cursor to ensure the processing works on a fixed temporary copy (snapshot) 
-- of the data created at cursor open time, ignoring any external database changes made during iteration.
GO
DECLARE SCursor_AllVehicleDetails CURSOR STATIC FOR
SELECT TOP 10 ID, Vehicle_Display_Name, [Year] FROM VehicleDetails -- THE TABLE IS VERY BIG SO I SELECT TOP 10 ONLY FOR TESTING
ORDER BY ID 

DECLARE @VehicleID INT , @Vehicle_Display_Name NVARCHAR(100), @Year SMALLINT;

OPEN SCursor_AllVehicleDetails;

FETCH NEXT FROM SCursor_AllVehicleDetails INTO @VehicleID, @Vehicle_Display_Name, @Year;

WHILE @@FETCH_STATUS = 0
BEGIN
	PRINT 'Vehicle ID: ' + CAST(@VehicleID AS NVARCHAR(12)) + ' | Vehicle Name: ' + ISNULL(@Vehicle_Display_Name, '')
	+ ' | Year: ' + ISNULL(CAST(@Year AS VARCHAR(4)), '') ;

FETCH NEXT FROM SCursor_AllVehicleDetails INTO @VehicleID, @Vehicle_Display_Name, @Year;
END

CLOSE SCursor_AllVehicleDetails;

DEALLOCATE SCursor_AllVehicleDetails;

-- Problem Scenario 3:
-- Demonstrate the behavior of a DYNAMIC cursor. 
-- Declare a DYNAMIC cursor over 'VehicleDetails' that dynamically reflects real-time row modifications 
-- or order changes made by other concurrent sessions while scrolling through the result set.
GO
DECLARE DCursor_AllVehicleDetails CURSOR DYNAMIC FOR
SELECT ID, Vehicle_Display_Name, [Year] FROM VehicleDetails 
WHERE ID <= 10 -- THE TABLE IS VERY BIG SO I SELECT TOP 10 ONLY FOR TESTING

DECLARE @VehicleID INT , @Vehicle_Display_Name NVARCHAR(100), @Year SMALLINT;
DECLARE @OldVehicleDisplayNameWithID5 NVARCHAR(100) = (SELECT Vehicle_Display_Name FROM VehicleDetails WHERE ID = 5)

OPEN DCursor_AllVehicleDetails;

FETCH NEXT FROM DCursor_AllVehicleDetails INTO @VehicleID, @Vehicle_Display_Name, @Year;

WHILE @@FETCH_STATUS = 0
BEGIN
	IF @VehicleID = 5
	BEGIN
		UPDATE VehicleDetails
		SET Vehicle_Display_Name = 'NO NAME FOR TEST DYNAMIC CURSOR'
		WHERE ID = 5;

		FETCH PRIOR FROM DCursor_AllVehicleDetails INTO @VehicleID, @Vehicle_Display_Name, @Year;
		FETCH NEXT FROM DCursor_AllVehicleDetails INTO @VehicleID, @Vehicle_Display_Name, @Year;
	END

	PRINT 'Vehicle ID: ' + CAST(@VehicleID AS NVARCHAR(12)) + ' | Vehicle Name: ' + ISNULL(@Vehicle_Display_Name, '')
	+ ' | Year: ' + ISNULL(CAST(@Year AS VARCHAR(4)), '') ;		

	FETCH NEXT FROM DCursor_AllVehicleDetails INTO @VehicleID, @Vehicle_Display_Name, @Year;
END

UPDATE VehicleDetails SET Vehicle_Display_Name = @OldVehicleDisplayNameWithID5  WHERE ID = 5;

CLOSE DCursor_AllVehicleDetails;

DEALLOCATE DCursor_AllVehicleDetails;


-- Problem Scenario 4:
-- An integration task requires sequential processing of vehicle records from start to end without backward scrolling.
-- Write an optimized FAST_FORWARD (or FORWARD_ONLY) cursor to achieve maximum execution speed and minimal memory overhead.
GO
DECLARE FF_Cursor_AllMakes CURSOR FAST_FORWARD FOR
SELECT MakeID, Make FROM Makes 

DECLARE @MakeID INT , @Make NVARCHAR(100);

OPEN FF_Cursor_AllMakes;

FETCH NEXT FROM FF_Cursor_AllMakes INTO @MakeID, @Make;

WHILE @@FETCH_STATUS = 0
BEGIN
	PRINT 'Manufacturer ID: ' + CAST(@MakeID AS NVARCHAR(12)) + ' | Name: ' + ISNULL(@Make, '');
	FETCH NEXT FROM FF_Cursor_AllMakes INTO @MakeID, @Make;
END

CLOSE FF_Cursor_AllMakes;

DEALLOCATE FF_Cursor_AllMakes;


-- Problem Scenario 5:
-- Write a SCROLL cursor over the 'Makes' table to demonstrate bi-directional navigation.
-- Perform the following fetches sequentially:
-- 1. Fetch the LAST record.
-- 2. Fetch the PRIOR record.
-- 3. Fetch the 3rd record using ABSOLUTE positioning.
-- 4. Move 2 rows forward from current position using RELATIVE positioning.
GO
DECLARE SCROLL_Cursor_AllMakes CURSOR SCROLL FOR
SELECT MakeID, Make FROM Makes 
ORDER BY MakeID; -- FOR CONSISTANCY READING

DECLARE @MakeID INT , @Make NVARCHAR(100);

OPEN SCROLL_Cursor_AllMakes;

FETCH LAST FROM SCROLL_Cursor_AllMakes INTO @MakeID, @Make;
	PRINT 'Manufacturer ID: ' + CAST(@MakeID AS NVARCHAR(4)) + ' | Name: ' + ISNULL(@Make, '');

FETCH PRIOR FROM SCROLL_Cursor_AllMakes INTO @MakeID, @Make;
	PRINT 'Manufacturer ID: ' + CAST(@MakeID AS NVARCHAR(4)) + ' | Name: ' + ISNULL(@Make, '');

FETCH ABSOLUTE 3 FROM SCROLL_Cursor_AllMakes INTO @MakeID, @Make;
	PRINT 'Manufacturer ID: ' + CAST(@MakeID AS NVARCHAR(4)) + ' | Name: ' + ISNULL(@Make, '');

FETCH RELATIVE 2 FROM SCROLL_Cursor_AllMakes INTO @MakeID, @Make;
	PRINT 'Manufacturer ID: ' + CAST(@MakeID AS NVARCHAR(4)) + ' | Name: ' + ISNULL(@Make, '');

CLOSE SCROLL_Cursor_AllMakes;

DEALLOCATE SCROLL_Cursor_AllMakes;


------------------------------------------- Common Table Expressions (CTE) -----------------------------------------------
-- Problem Scenario 1:
-- Calculate the average number of doors per Make, but only for Makes that have more than 5 vehicles registered in total.
-- Instead of using a complex HAVING clause or nested subquery, write a clean CTE named 'MakeDoorStats' 
-- to aggregate the totals first, then query the CTE.

WITH TotalVehiclesPerMake AS 
(
	SELECT 
		M.MakeID,
		Make,
		COUNT(ID) AS TotalVehicles 
	FROM VehicleDetails VD 
	RIGHT JOIN Makes M ON VD.MakeID = M.MakeID
	GROUP BY M.MakeID, Make 
)
SELECT 
	T.MakeID,
	Make,
	ISNULL(AVG(CAST(NumDoors AS FLOAT)), 0) AS AVG_NUM_Of_Doors 
FROM TotalVehiclesPerMake T
JOIN VehicleDetails VD ON T.MakeID = VD.MakeID
WHERE TotalVehicles > 5
GROUP BY T.MakeID,Make;

-- OR (IS MORE GOOD PERFORMANCE)
WITH MakeDoorStats AS (
    SELECT 
        m.MakeID,
        m.Make,
        COUNT(vd.ID) AS TotalVehicles,
        AVG(CAST(vd.NumDoors AS FLOAT)) AS AvgDoors
    FROM Makes m
    JOIN VehicleDetails vd ON m.MakeID = vd.MakeID
    GROUP BY m.MakeID, m.Make
)
SELECT 
    Make,
    TotalVehicles,
    ROUND(AvgDoors, 2) AS AvgDoorsFormatted
FROM MakeDoorStats
WHERE TotalVehicles > 5
ORDER BY TotalVehicles DESC;

-- Problem Scenario 2:
-- Demonstrate how to chain multiple CTEs together in a single statement.
-- 1. First CTE ('ModernVehicles'): Filter vehicles manufactured in or after 2020.
-- 2. Second CTE ('MakeSummary'): Aggregate the count of modern vehicles per Make.
-- Final Query: Join 'MakeSummary' with the 'Makes' table to return Make name and modern vehicle count.
WITH ModernVehicles AS
(
	SELECT 
		MakeID
	FROM VehicleDetails VD
	WHERE VD.Year >= 2020
),
MakeSummary AS
(
	SELECT 
		MakeID,
		COUNT(*) AS Num_Of_Cars
	FROM ModernVehicles
	GROUP BY MakeID
	
) 
SELECT Make, Num_Of_Cars FROM MakeSummary MS
JOIN Makes M ON MS.MakeID = M.MakeID 
ORDER BY MS.Num_Of_Cars DESC