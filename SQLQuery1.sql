CREATE OR ALTER PROCEDURE BorrowBook
    @CopyId INT,
    @MemberId INT,
    @DaysToReturn INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Status NVARCHAR(20);
        DECLARE @Now DATETIME2 = GETDATE();
        DECLARE @DueDate DATETIME2;

        -- Validate DaysToReturn
        IF @DaysToReturn <= 0 OR @DaysToReturn > 365
        BEGIN
            SELECT 'Error' AS Status, 'DaysToReturn must be between 1 and 365' AS Message;
            ROLLBACK;
            RETURN;
        END

        -- Check Member 
        IF NOT EXISTS (SELECT 1 FROM Members WHERE MemberId = @MemberId)
        BEGIN
            SELECT 'Error' AS Status, 'Member not found' AS Message;
            ROLLBACK;
            RETURN;
        END

        -- Lock row and check status (prevents race condition)
        SELECT @Status = Status
        FROM BookCopies WITH (UPDLOCK, HOLDLOCK)
        WHERE BookCopyId = @CopyId;

        IF @Status IS NULL
        BEGIN
            SELECT 'Error' AS Status, 'Book copy not found' AS Message;
            ROLLBACK;
            RETURN;
        END

        IF @Status <> 'Available'
        BEGIN
            SELECT 'Error' AS Status, 'Book is not available' AS Message;
            ROLLBACK;
            RETURN;
        END

        SET @DueDate = DATEADD(DAY, @DaysToReturn, @Now);

        -- Insert Loan
        INSERT INTO Loans (CopyId, BookCopyId, MemberId, BorrowDate, DueDate)
        VALUES (@CopyId, @CopyId, @MemberId, @Now, @DueDate);

        -- Update Status
        UPDATE BookCopies
        SET Status = 'Borrowed'
        WHERE BookCopyId = @CopyId;

        COMMIT;

        SELECT 
            'Success' AS Status,
            'Book borrowed successfully' AS Message,
            @DueDate AS DueDate;

    END TRY
    BEGIN CATCH
        ROLLBACK;
        SELECT 'Error' AS Status, ERROR_MESSAGE() AS Message;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE ReturnBook
    @CopyId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Now DATETIME2 = GETDATE();
        DECLARE @DueDate DATETIME2;
        DECLARE @DaysLate INT;
        DECLARE @LateFee DECIMAL(10,2) = 0;

        -- Validate Copy Exists
        IF NOT EXISTS (SELECT 1 FROM BookCopies WHERE BookCopyId = @CopyId)
        BEGIN
            SELECT 'Error' AS Status, 'Book copy not found' AS Message;
            ROLLBACK;
            RETURN;
        END

        -- Get active loan (locked)
        SELECT TOP 1 @DueDate = DueDate
        FROM Loans WITH (UPDLOCK, HOLDLOCK)
        WHERE BookCopyId = @CopyId AND ReturnDate IS NULL
        ORDER BY BorrowDate DESC;

        IF @DueDate IS NULL
        BEGIN
            SELECT 'Error' AS Status, 'Book is not currently borrowed' AS Message;
            ROLLBACK;
            RETURN;
        END

        -- Calculate Late Days
        SET @DaysLate = DATEDIFF(DAY, @DueDate, @Now);

        IF @DaysLate > 0
            SET @LateFee = @DaysLate * 1.5;

        -- Update Loan
        UPDATE Loans
        SET ReturnDate = @Now
        WHERE BookCopyId = @CopyId AND ReturnDate IS NULL;

        -- Update Status
        UPDATE BookCopies
        SET Status = 'Available'
        WHERE BookCopyId = @CopyId;

        COMMIT;

        SELECT 
            'Success' AS Status,
            'Book returned successfully' AS Message,
            CASE WHEN @DaysLate > 0 THEN @DaysLate ELSE 0 END AS DaysLate,
            @LateFee AS LateFee;

    END TRY
    BEGIN CATCH
        ROLLBACK;
        SELECT 'Error' AS Status, ERROR_MESSAGE() AS Message;
    END CATCH
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'UX_Loan_ActiveCopy'
      AND object_id = OBJECT_ID('dbo.Loans')
)
BEGIN
    CREATE UNIQUE INDEX UX_Loan_ActiveCopy
    ON Loans(BookCopyId)
    WHERE ReturnDate IS NULL;
END
GO

SELECT 
    LoanId,
    CopyId,
    MemberId,
    BorrowDate,
    DueDate,
    ReturnDate,

    CASE 
        WHEN ReturnDate IS NULL AND GETDATE() > DueDate THEN 'Late (Not Returned)'
        WHEN ReturnDate > DueDate THEN 'Late'
        WHEN ReturnDate IS NOT NULL THEN 'On Time'
        ELSE 'Active'
    END AS LoanStatus,

    CASE 
        WHEN ReturnDate IS NULL AND GETDATE() > DueDate THEN DATEDIFF(DAY, DueDate, GETDATE())
        WHEN ReturnDate > DueDate THEN DATEDIFF(DAY, DueDate, ReturnDate)
        ELSE 0
    END AS DaysLate

FROM Loans
ORDER BY BorrowDate DESC;


SELECT 
    b.Title,
    bc.BookCopyId AS CopyId,
    bc.ShelfLocation
FROM BookCopies bc
JOIN Books b ON bc.BookId = b.BookId
WHERE bc.Status = 'Available'
ORDER BY b.Title;

Go 
CREATE OR ALTER PROCEDURE GetCopyHistory
    @CopyId INT
AS
BEGIN
    SELECT 
        LoanId,
        MemberId,
        BorrowDate,
        DueDate,
        ReturnDate,
        CASE 
            WHEN ReturnDate IS NULL THEN 'Currently Borrowed'
            WHEN ReturnDate > DueDate THEN 'Returned Late'
            ELSE 'Returned On Time'
        END AS Status
    FROM Loans
    WHERE BookCopyId = @CopyId
    ORDER BY BorrowDate DESC;
END;
GO

CREATE OR ALTER PROCEDURE CheckCopyAvailability
    @CopyId INT
AS
BEGIN
    SELECT 
        bc.BookCopyId AS CopyId,
        bc.Status,
        b.Title,
        bc.ShelfLocation,

        CASE 
            WHEN bc.Status = 'Available' THEN 'Available'
            WHEN l.ReturnDate IS NULL THEN 
                'Borrowed until ' + CONVERT(VARCHAR(20), l.DueDate, 120)
            ELSE 'Unavailable'
        END AS Availability

    FROM BookCopies bc
    JOIN Books b ON bc.BookId = b.BookId
    LEFT JOIN Loans l 
        ON bc.BookCopyId = l.BookCopyId 
        AND l.ReturnDate IS NULL
    WHERE bc.BookCopyId = @CopyId;
END;
GO

EXEC BorrowBook @CopyId = 1, @MemberId = 2, @DaysToReturn = 5;
GO
EXEC ReturnBook @CopyId = 1;
GO

SELECT * FROM Loans;
SELECT * FROM BookCopies;