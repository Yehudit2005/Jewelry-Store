# 💎 Jewelry Store – Full Stack Project

הפרויקט משתמש בארכיטקטורת שכבות
כשהמסד מתעדכן על כל רכישה שבוצעה
הוא מציע מגוון תכשיטים לקניה ומצטיין בסגנון נקי וברור לרכישה

פרויקט חנות תכשיטים Full Stack  
כולל:
- צד שרת ב־C# (ASP.NET Core) עם ארכיטקטורת שכבות  
- מסד נתונים SQL Server  
- צד לקוח ב־Angular  



## 🛠 טכנולוגיות

### צד שרת
- C# / ASP.NET Core  
- ארכיטקטורת שכבות:
  - DAL (Data Access Layer)
  - BL (Business Logic)
  - API (Controllers)

### צד לקוח
- Angular  
- TypeScript  
- HTML / CSS  

### מסד נתונים
- SQL Server

---

## 📁 מבנה הפרויקט

JewelryStore/
├── Server/ # צד שרת - C#
├── Client/ # צד לקוח - Angular
├── Database/ # סקריפטים של SQL
└── README.md


---

## ▶️ הוראות הפעלה

### 1️⃣ מסד נתונים
1. לפתוח SQL Server Management Studio (או כלי אחר)  
2. ליצור מסד נתונים חדש (אם לא קיים)  
3. להריץ את הסקריפטים שבתיקיית `Database` (CREATE TABLE, INSERT וכו')  
4. לוודא שהטבלאות והנתונים נוצרו בהצלחה

### 2️⃣ צד שרת – C#
1. לפתוח את הפרויקט שבתיקיית `Server` ב־Visual Studio  
2. לוודא שה־Connection String במסד הנתונים תואם ל־SQL Server שלך  
3. להריץ את הפרויקט (Run / IIS Express)  
4. לבדוק שה־API עולה ללא שגיאות (לדוגמה ב־Swagger או Postman)

### 3️⃣ צד לקוח – Angular
בתיקיית `Client`:

```bash
npm install
ng serve
