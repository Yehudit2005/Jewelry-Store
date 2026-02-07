
use master
go
create database JewelryStore collate hebrew_100_ci_as
use JewelryStore
go

--טבלת קטגוריות
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,   -- קוד קטגוריה (מפתח ראשי)
    CategoryName NVARCHAR(50) NOT NULL           -- שם הקטגוריה
);

-- טבלת חברות
CREATE TABLE Companies (
    CompanyID INT IDENTITY(1,1) PRIMARY KEY,   -- קוד חברה (מפתח ראשי)
    CompanyName NVARCHAR(100) NOT NULL         -- שם החברה
);
-- טבלת מוצרים
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    CategoryID INT NOT NULL,
    CompanyID INT NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(10,2) NOT NULL,
    ImagePath NVARCHAR(255) NOT NULL DEFAULT '/images/products/placeholder.jpg',
    UpdateDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
    FOREIGN KEY (CompanyID) REFERENCES Companies(CompanyID)
);


    --CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID)
    --    REFERENCES Categories(CategoryID),

    --CONSTRAINT FK_Products_Companies FOREIGN KEY (CompanyID)
    --    REFERENCES Companies(CompanyID)

-- טבלת לקוחות
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,     -- קוד לקוח (מפתח ראשי)
    FullName NVARCHAR(100) NOT NULL,              -- שם מלא
    Phone NVARCHAR(20),                           -- מספר טלפון
    Email NVARCHAR(100),                          -- כתובת אימייל
    BirthDate DATE,                               -- תאריך לידה (לשימוש בהנחת יום הולדת)
    CONSTRAINT UQ_Customers_Email UNIQUE (Email)  -- לאפשר אימייל ייחודי (לא חובה אך מומלץ)
);

-- טבלת קניות
CREATE TABLE Purchases (
    PurchaseID INT IDENTITY(1,1) PRIMARY KEY,   -- קוד קניה
    CustomerID INT NOT NULL,                    -- קוד לקוח
    PurchaseDate DATE DEFAULT GETDATE(),        -- תאריך קניה
    TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0, -- סכום לתשלום (מחושב באפליקציה)
    Note NVARCHAR(200),                         -- הערה

    CONSTRAINT FK_Purchases_Customers FOREIGN KEY (CustomerID)
        REFERENCES Customers(CustomerID)
);

-- טבלת פרטי קניה
CREATE TABLE PurchaseDetails (
    DetailID INT IDENTITY(1,1) PRIMARY KEY,        -- קוד שורה בטבלת הפרטים
    PurchaseID INT NOT NULL,                       -- קוד קניה (מפתח זר)
    ProductID INT NOT NULL,                        -- קוד מוצר (מפתח זר)
    Quantity INT NOT NULL CHECK (Quantity > 0),    -- כמות שנרכשה


    CONSTRAINT FK_PurchaseDetails_Purchases FOREIGN KEY (PurchaseID)
        REFERENCES Purchases(PurchaseID),

    CONSTRAINT FK_PurchaseDetails_Products FOREIGN KEY (ProductID)
        REFERENCES Products(ProductID)
);

--Categories  ←─┐
    --           ├─> Products ←─┐
--Companies   ←─┘               │
                             --  ├─> PurchaseDetails ←─ Purchases ←─ Customers

--inserts:
INSERT INTO Categories (CategoryName) VALUES
('צמידים'),
('תליונים'),
('טבעות'),
('עגילים'),
('שרשראות'),
('סטים של תכשיטים'),
('שעונים');

-- הכנסת חברות לטבלת Companies
INSERT INTO Companies (CompanyName) VALUES
('Pandora'),
('Tous'),
('Swarovski'),
('Tiffany');
INSERT INTO Products (ProductName, CategoryID, CompanyID, Description, Price)
VALUES
('צמיד דק מעוטר', 1, 1, 'צמיד עדין עם דוגמה אומנותית, שמשלב נוכחות עדינה ואלגנטיות לכל אירוע', 250.00),
('צמיד רחב מודרני', 1, 2, 'צמיד רחב עם עיצוב מודרני ייחודי, מושלם להוספת טאץ׳ סטייל לכל הופעה', 320.00),
('צמיד משולב חרוזים', 1, 3, 'צמיד עדין עם חרוזים נוצצים שמעניקים נגיעת צבע ושמחת חיים', 180.00),
('צמיד עור אופנתי', 1, 4, 'צמיד עור איכותי עם אבזם מטאלי, לשילוב של סגנון עכשווי ונוחות', 210.00),
('צמיד כסף קלאסי', 1, 1, 'צמיד כסף עם סגירה בטוחה, עיצוב קלאסי שמתאים לכל לוק יומיומי', 290.00),

('טבעת עדינה עם אבן', 3, 2, 'טבעת דקה עם אבן קטנה ומרקם עדין, מושלמת למתנה או לשדרוג ההופעה', 350.00),
('טבעת קלאסית מזהב', 3, 3, 'טבעת זהב פשוטה ואלגנטית, שמשדרת נוכחות ועדינות במקביל', 480.00),
('טבעת עם חריטה מיוחדת', 3, 4, 'טבעת מעוצבת עם חריטה דקורטיבית שמעניקה ייחודיות לכל



















UPDATE Products SET CategoryID = 1 WHERE ProductName = N'צמיד דק מעוטר';
UPDATE Products SET CategoryID = 1 WHERE ProductName = N'צמיד רחב מודרני';
UPDATE Products SET CategoryID = 1 WHERE ProductName = N'צמיד משולב חרוזים';
UPDATE Products SET CategoryID = 1 WHERE ProductName = N'צמיד עור אופנתי';
UPDATE Products SET CategoryID = 1 WHERE ProductName = N'צמיד כסף קלאסי';
UPDATE Products SET CategoryID = 1 WHERE ProductName = N'צמיד קשיח עם דוגמה';
UPDATE Products SET CategoryID = 1 WHERE ProductName = N'צמיד מודרני רחב';

-- ========== טבעות (CategoryID = 3) ==========
UPDATE Products SET CategoryID = 3 WHERE ProductName = N'טבעת עדינה עם אבן';
UPDATE Products SET CategoryID = 3 WHERE ProductName = N'טבעת קלאסית מזהב';
UPDATE Products SET CategoryID = 3 WHERE ProductName = N'טבעת עם חריטה מיוחדת';
UPDATE Products SET CategoryID = 3 WHERE ProductName = N'טבעת פנינה עדינה';
UPDATE Products SET CategoryID = 3 WHERE ProductName = N'טבעת משולבת אבנים';
UPDATE Products SET CategoryID = 3 WHERE ProductName = N'טבעת משובצת אבני חן';
UPDATE Products SET CategoryID = 3 WHERE ProductName = N'טבעת דקה עם חריטה';
UPDATE Products SET CategoryID = 3 WHERE ProductName = N'טבעת זהב עם אבן קטנה';

-- ========== עגילים (CategoryID = 4) ==========
UPDATE Products SET CategoryID = 4 WHERE ProductName = N'עגילי חישוק עדינים';
UPDATE Products SET CategoryID = 4 WHERE ProductName = N'עגילי תליון קטן';
UPDATE Products SET CategoryID = 4 WHERE ProductName = N'עגילי פנינה קלאסיים';
UPDATE Products SET CategoryID = 4 WHERE ProductName = N'עגילי זהב מעוצבים';
UPDATE Products SET CategoryID = 4 WHERE ProductName = N'עגילי סברובסקי נוצצים';
UPDATE Products SET CategoryID = 4 WHERE ProductName = N'עגילי חישוק בינוני';
UPDATE Products SET CategoryID = 4 WHERE ProductName = N'עגילי תליון ארוך';
UPDATE Products SET CategoryID = 4 WHERE ProductName = N'עגילי פנינה עדינים';

-- ========== שרשראות (CategoryID = 5) ==========
UPDATE Products SET CategoryID = 5 WHERE ProductName = N'שרשרת עדינה עם תליון';
UPDATE Products SET CategoryID = 5 WHERE ProductName = N'שרשרת מיוחדת עם חוטים';
UPDATE Products SET CategoryID = 5 WHERE ProductName = N'שרשרת פנינים';
UPDATE Products SET CategoryID = 5 WHERE ProductName = N'שרשרת זהב פשוטה';
UPDATE Products SET CategoryID = 5 WHERE ProductName = N'שרשרת משולבת אבני חן';
UPDATE Products SET CategoryID = 5 WHERE ProductName = N'שרשרת כפולה מיוחדת';
UPDATE Products SET CategoryID = 5 WHERE ProductName = N'שרשרת עדינה עם חרוזים';
UPDATE Products SET CategoryID = 5 WHERE ProductName = N'שרשרת מיוחדת עם תליון';

-- ========== סטים (CategoryID = 6) ==========
UPDATE Products SET CategoryID = 6 WHERE ProductName = N'סט צמיד וטבעת';
UPDATE Products SET CategoryID = 6 WHERE ProductName = N'סט עגילים ושרשרת';
UPDATE Products SET CategoryID = 6 WHERE ProductName = N'סט טבעת ושרשרת';
UPDATE Products SET CategoryID = 6 WHERE ProductName = N'סט צמיד ושרשרת';
UPDATE Products SET CategoryID = 6 WHERE ProductName = N'סט עגילים וטבעת';
UPDATE Products SET CategoryID = 6 WHERE ProductName = N'סט צמידים וצמיד יחיד';
UPDATE Products SET CategoryID = 6 WHERE ProductName = N'סט טבעת ועגילים';

-- ========== שעונים (CategoryID = 7) ==========
UPDATE Products SET CategoryID = 7 WHERE ProductName = N'שעון קלאסי לגבר';
UPDATE Products SET CategoryID = 7 WHERE ProductName = N'שעון נשים עדין';
UPDATE Products SET CategoryID = 7 WHERE ProductName = N'שעון ספורטיבי';
UPDATE Products SET CategoryID = 7 WHERE ProductName = N'שעון יוקרתי עם אבנים';
UPDATE Products SET CategoryID = 7 WHERE ProductName = N'שעון זהב מיוחד';
UPDATE Products SET CategoryID = 7 WHERE ProductName = N'שעון רצועת עור';

-- ========== בדיקה - הצג את כל המוצרים עם הקטגוריה שלהם ==========
SELECT 
    p.ProductID,
    p.ProductName,
    c.CategoryName AS 'קטגוריה',
    p.CategoryID
FROM Products p
INNER JOIN Categories c ON p.CategoryID = c.CategoryID
ORDER BY c.CategoryName, p.ProductName;

-- ========== ספירה - כמה מוצרים בכל קטגוריה ==========
SELECT 
    c.CategoryName AS 'קטגוריה',
    COUNT(*) AS 'כמות מוצרים'
FROM Products p
INNER JOIN Categories c ON p.CategoryID = c.CategoryID
GROUP BY c.CategoryName
ORDER BY c.CategoryName;