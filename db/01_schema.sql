-- =====================================================================
-- Esquema Helpdesk - SQL Server
-- 1 Ticket -> N Comments. Ticket.CreatedBy y Comment.CreatedBy -> AppUser.
-- =====================================================================

CREATE TABLE AppUser (
    Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_AppUser PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    Email       NVARCHAR(256)    NOT NULL,
    DisplayName NVARCHAR(200)    NOT NULL,
    CONSTRAINT UQ_AppUser_Email UNIQUE (Email)
);

CREATE TABLE Ticket (
    Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Ticket PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    Title       NVARCHAR(120)    NOT NULL,
    Description NVARCHAR(2000)   NOT NULL,
    Priority    VARCHAR(20)      NOT NULL
        CONSTRAINT CK_Ticket_Priority CHECK (Priority IN ('Low','Medium','High','Critical')),
    Status      VARCHAR(20)      NOT NULL
        CONSTRAINT CK_Ticket_Status CHECK (Status IN ('Open','InProgress','Resolved','Closed')),
    CreatedAt   DATETIME2(3)     NOT NULL CONSTRAINT DF_Ticket_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAt   DATETIME2(3)     NULL,
    CreatedBy   UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT FK_Ticket_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES AppUser(Id)
);

CREATE TABLE Comment (
    Id        UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Comment PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    TicketId  UNIQUEIDENTIFIER NOT NULL,
    [Text]    NVARCHAR(1000)   NOT NULL,
    CreatedAt DATETIME2(3)     NOT NULL CONSTRAINT DF_Comment_CreatedAt DEFAULT SYSUTCDATETIME(),
    CreatedBy UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT FK_Comment_Ticket    FOREIGN KEY (TicketId)  REFERENCES Ticket(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Comment_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES AppUser(Id)
);
