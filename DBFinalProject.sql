-- EVENT MANAGEMENT SYSTEM - COMPLETE SQL PROJECT FILE
-- TABLES + INSERTS + JOINS + SUBQUERIES + VIEWS
-- PROCEDURES + TRIGGERS

-- =========================
-- USERS TABLE
-- =========================
CREATE TABLE Users (
    UserID NUMBER PRIMARY KEY,
    Username VARCHAR2(50) UNIQUE NOT NULL,
    Password VARCHAR2(50) NOT NULL
);

-- =========================
-- MAIN TABLES
-- =========================
CREATE TABLE Venue (
    VenueID NUMBER PRIMARY KEY,
    Name VARCHAR2(100) NOT NULL,
    Location VARCHAR2(200),
    Capacity NUMBER
);

CREATE TABLE Organizer (
    OrganizerID NUMBER PRIMARY KEY,
    Name VARCHAR2(100) NOT NULL,
    Email VARCHAR2(100),
    Phone VARCHAR2(20)
);

CREATE TABLE Sponsor (
    SponsorID NUMBER PRIMARY KEY,
    Name VARCHAR2(100) NOT NULL,
    Company VARCHAR2(100),
    Amount NUMBER(10,2)
);

CREATE TABLE Event (
    EventID NUMBER PRIMARY KEY,
    Title VARCHAR2(150) NOT NULL,
    Description VARCHAR2(500),
    StartDate DATE,
    EndDate DATE,
    Status VARCHAR2(50),
    VenueID NUMBER REFERENCES Venue(VenueID),
    OrganizerID NUMBER REFERENCES Organizer(OrganizerID),
    SponsorID NUMBER REFERENCES Sponsor(SponsorID)
);

CREATE TABLE Conference (
    EventID NUMBER PRIMARY KEY REFERENCES Event(EventID),
    NumberOfDays NUMBER,
    Theme VARCHAR2(200)
);

CREATE TABLE Concert (
    EventID NUMBER PRIMARY KEY REFERENCES Event(EventID),
    ArtistName VARCHAR2(100),
    Genre VARCHAR2(100),
    Duration NUMBER
);

CREATE TABLE Exhibition (
    EventID NUMBER PRIMARY KEY REFERENCES Event(EventID),
    Category VARCHAR2(100),
    NumberOfStalls NUMBER
);

CREATE TABLE Sessions (
    SessionID NUMBER PRIMARY KEY,
    Title VARCHAR2(150),
    SpeakerName VARCHAR2(100),
    StartTime VARCHAR2(20),
    EndTime VARCHAR2(20),
    EventID NUMBER REFERENCES Event(EventID)
);

CREATE TABLE Attendee (
    AttendeeID NUMBER PRIMARY KEY,
    Name VARCHAR2(100) NOT NULL,
    Email VARCHAR2(100),
    Phone VARCHAR2(20)
);

CREATE TABLE Ticket (
    TicketID NUMBER PRIMARY KEY,
    Price NUMBER(10,2),
    Type VARCHAR2(50),
    Status VARCHAR2(50),
    PurchaseDate DATE,
    AttendeeID NUMBER REFERENCES Attendee(AttendeeID),
    EventID NUMBER REFERENCES Event(EventID)
);

CREATE TABLE Attends (
    AttendeeID NUMBER REFERENCES Attendee(AttendeeID),
    SessionID NUMBER REFERENCES Sessions(SessionID),
    PRIMARY KEY (AttendeeID, SessionID)
);

-- =========================
-- SAMPLE DATA
-- =========================
INSERT INTO Users VALUES (1, 'admin', '1234');
INSERT INTO Users VALUES (2, 'staff', '1234');

INSERT INTO Venue VALUES (1, 'City Convention Center', 'Islamabad', 5000);
INSERT INTO Venue VALUES (2, 'Grand Arena', 'Lahore', 10000);
INSERT INTO Venue VALUES (3, 'Tech Park Hall', 'Rawalpindi', 3000);

INSERT INTO Organizer VALUES (1, 'Ali Hassan', 'ali@events.pk', '03011111111');
INSERT INTO Organizer VALUES (2, 'Sara Khan', 'sara@events.pk', '03022222222');

INSERT INTO Sponsor VALUES (1, 'TechCorp', 'TechCorp Ltd', 500000);
INSERT INTO Sponsor VALUES (2, 'MegaMedia', 'MegaMedia Inc', 300000);

INSERT INTO Event VALUES (1, 'DevSummit 2025', 'Annual Developer Conference',
DATE '2025-06-01', DATE '2025-06-03', 'Upcoming', 1, 1, 1);

INSERT INTO Event VALUES (2, 'Rock Night', 'Live Concert',
DATE '2025-07-15', DATE '2025-07-15', 'Upcoming', 2, 2, 2);

INSERT INTO Event VALUES (3, 'Art Expo', 'Art Exhibition',
DATE '2025-08-01', DATE '2025-08-05', 'Upcoming', 3, 1, 1);

INSERT INTO Conference VALUES (1, 3, 'Future of Technology');
INSERT INTO Concert VALUES (2, 'The Strings', 'Rock', 180);
INSERT INTO Exhibition VALUES (3, 'Modern Art', 50);

INSERT INTO Sessions VALUES (1, 'AI in 2025', 'Dr. Usman', '09:00', '10:30', 1);
INSERT INTO Sessions VALUES (2, 'Cloud Computing', 'Prof. Aisha', '11:00', '12:30', 1);
INSERT INTO Sessions VALUES (3, 'Cybersecurity', 'Mr. Kamran', '14:00', '15:30', 1);

INSERT INTO Attendee VALUES (1, 'Ahmed Raza', 'ahmed@mail.com', '03119999999');
INSERT INTO Attendee VALUES (2, 'Fatima Noor', 'fatima@mail.com', '03228888888');
INSERT INTO Attendee VALUES (3, 'Zaid Ali', 'zaid@mail.com', '03337777777');

INSERT INTO Ticket VALUES (1, 2500, 'VIP', 'Sold', DATE '2025-05-01', 1, 1);
INSERT INTO Ticket VALUES (2, 1000, 'General', 'Sold', DATE '2025-05-02', 2, 1);
INSERT INTO Ticket VALUES (3, 1500, 'General', 'Available', DATE '2025-05-03', 3, 2);

INSERT INTO Attends VALUES (1,1);
INSERT INTO Attends VALUES (1,2);
INSERT INTO Attends VALUES (2,1);
INSERT INTO Attends VALUES (3,3);

COMMIT;

-- =========================
-- JOINS
-- =========================
SELECT e.EventID, e.Title, v.Name AS Venue, o.Name AS Organizer, s.Name AS Sponsor
FROM Event e
JOIN Venue v ON e.VenueID = v.VenueID
JOIN Organizer o ON e.OrganizerID = o.OrganizerID
JOIN Sponsor s ON e.SponsorID = s.SponsorID;

SELECT t.TicketID, a.Name AS Attendee, e.Title AS EventTitle,
       t.Type, t.Price, t.Status
FROM Ticket t
JOIN Attendee a ON t.AttendeeID = a.AttendeeID
JOIN Event e ON t.EventID = e.EventID;

SELECT s.SessionID, s.Title, s.SpeakerName, e.Title AS EventTitle
FROM Sessions s
JOIN Event e ON s.EventID = e.EventID;

-- =========================
-- SUBQUERIES
-- =========================
SELECT Name
FROM Attendee
WHERE AttendeeID IN
(
    SELECT AttendeeID
    FROM Ticket
    WHERE Type = 'VIP'
);

SELECT Title
FROM Event
WHERE EventID IN
(
    SELECT DISTINCT EventID
    FROM Sessions
);

-- =========================
-- VIEWS
-- =========================
CREATE OR REPLACE VIEW vw_EventDetails AS
SELECT e.EventID, e.Title, e.StartDate, e.EndDate, e.Status,
       v.Name AS VenueName, v.Location,
       o.Name AS OrganizerName,
       s.Name AS SponsorName, s.Amount
FROM Event e
JOIN Venue v ON e.VenueID = v.VenueID
JOIN Organizer o ON e.OrganizerID = o.OrganizerID
JOIN Sponsor s ON e.SponsorID = s.SponsorID;

CREATE OR REPLACE VIEW vw_TicketSales AS
SELECT e.Title AS EventTitle,
       COUNT(t.TicketID) AS TotalTickets,
       SUM(t.Price) AS TotalRevenue
FROM Event e
JOIN Ticket t ON e.EventID = t.EventID
GROUP BY e.Title;

CREATE OR REPLACE VIEW vw_SessionDetails AS
SELECT s.SessionID, s.Title AS SessionTitle,
       s.SpeakerName, s.StartTime, s.EndTime,
       e.Title AS EventTitle
FROM Sessions s
JOIN Event e ON s.EventID = e.EventID;

CREATE OR REPLACE VIEW vw_VIPAttendees AS
SELECT a.AttendeeID, a.Name, a.Email, a.Phone
FROM Attendee a
JOIN Ticket t ON a.AttendeeID = t.AttendeeID
WHERE t.Type = 'VIP';

-- =========================
-- PROCEDURES
-- =========================
CREATE OR REPLACE PROCEDURE sp_AddEvent(
    p_EventID IN NUMBER,
    p_Title IN VARCHAR2,
    p_Description IN VARCHAR2,
    p_StartDate IN DATE,
    p_EndDate IN DATE,
    p_Status IN VARCHAR2,
    p_VenueID IN NUMBER,
    p_OrganizerID IN NUMBER,
    p_SponsorID IN NUMBER
) AS
BEGIN
    INSERT INTO Event VALUES (
        p_EventID, p_Title, p_Description,
        p_StartDate, p_EndDate, p_Status,
        p_VenueID, p_OrganizerID, p_SponsorID
    );
    COMMIT;
END;
/

CREATE OR REPLACE PROCEDURE sp_AddSession(
    p_SessionID IN NUMBER,
    p_Title IN VARCHAR2,
    p_SpeakerName IN VARCHAR2,
    p_StartTime IN VARCHAR2,
    p_EndTime IN VARCHAR2,
    p_EventID IN NUMBER
) AS
BEGIN
    INSERT INTO Sessions VALUES (
        p_SessionID, p_Title, p_SpeakerName,
        p_StartTime, p_EndTime, p_EventID
    );
    COMMIT;
END;
/

CREATE OR REPLACE PROCEDURE sp_AddTicket(
    p_TicketID IN NUMBER,
    p_Price IN NUMBER,
    p_Type IN VARCHAR2,
    p_Status IN VARCHAR2,
    p_PurchaseDate IN DATE,
    p_AttendeeID IN NUMBER,
    p_EventID IN NUMBER
) AS
BEGIN
    INSERT INTO Ticket VALUES (
        p_TicketID, p_Price, p_Type,
        p_Status, p_PurchaseDate,
        p_AttendeeID, p_EventID
    );
    COMMIT;
END;
/
CREATE OR REPLACE PROCEDURE sp_UpdateEventStatus(
    p_EventID IN NUMBER,
    p_Status IN VARCHAR2
) AS
BEGIN
    UPDATE Event
    SET Status = p_Status
    WHERE EventID = p_EventID;

    COMMIT;
END;
/
    CREATE OR REPLACE PROCEDURE sp_DeleteEvent(
    p_EventID IN NUMBER
) AS
BEGIN
    DELETE FROM Attends
    WHERE SessionID IN
    (SELECT SessionID FROM Sessions WHERE EventID = p_EventID);

    DELETE FROM Sessions WHERE EventID = p_EventID;
    DELETE FROM Ticket WHERE EventID = p_EventID;
    DELETE FROM Conference WHERE EventID = p_EventID;
    DELETE FROM Concert WHERE EventID = p_EventID;
    DELETE FROM Exhibition WHERE EventID = p_EventID;
    DELETE FROM Event WHERE EventID = p_EventID;

    COMMIT;
END;
/
-- =========================
-- TRIGGERS
-- =========================
CREATE OR REPLACE TRIGGER trg_DefaultPurchaseDate
BEFORE INSERT ON Ticket
FOR EACH ROW
BEGIN
    IF :NEW.PurchaseDate IS NULL THEN
        :NEW.PurchaseDate := SYSDATE;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER trg_CheckSessionEvent
BEFORE INSERT ON Sessions
FOR EACH ROW
DECLARE
    v_Count NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_Count
    FROM Event
    WHERE EventID = :NEW.EventID;

    IF v_Count = 0 THEN
        RAISE_APPLICATION_ERROR(-20003,
        'Invalid EventID for Session.');
    END IF;
END;
/

CREATE OR REPLACE TRIGGER trg_PreventVenueDelete
BEFORE DELETE ON Venue
FOR EACH ROW
DECLARE
    v_Count NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_Count
    FROM Event
    WHERE VenueID = :OLD.VenueID;

    IF v_Count > 0 THEN
        RAISE_APPLICATION_ERROR(-20002,
        'Cannot delete venue with existing events.');
    END IF;
END;
/

CREATE OR REPLACE TRIGGER trg_CheckEventDates
BEFORE INSERT OR UPDATE ON Event
FOR EACH ROW
BEGIN
    IF :NEW.EndDate < :NEW.StartDate THEN
        RAISE_APPLICATION_ERROR(-20004,
        'End Date cannot be before Start Date');
    END IF;
END;
/
   