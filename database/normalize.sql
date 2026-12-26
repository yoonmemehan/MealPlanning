-- Run against a verified rehearsal/import copy only, while application writers are stopped.
-- The raw source database is the rollback copy. This script never deletes rows or changes IDs/passwords/timestamps.
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRANSACTION;
IF EXISTS (SELECT 1 FROM TblUsers WHERE UPPER(LTRIM(RTRIM(Role))) NOT IN ('ADMIN','KITCHEN','EMPLOYEE','CUSTOMER','EXTERNAL'))
    THROW 50002, 'Unknown roles require an explicit mapping', 1;
UPDATE TblUsers SET Role = CASE WHEN UPPER(LTRIM(RTRIM(Role)))='EXTERNAL' THEN 'CUSTOMER' ELSE UPPER(LTRIM(RTRIM(Role))) END;
UPDATE TblOrders SET OrderStatus = CASE UPPER(OrderStatus) WHEN 'PICKEDUP' THEN 'PICKED_UP' ELSE UPPER(OrderStatus) END,
    PaymentStatus = CASE UPPER(PaymentStatus) WHEN 'COMPANYCOVERED' THEN 'COMPANY_COVERED' ELSE UPPER(PaymentStatus) END,
    SelectionType = CASE UPPER(SelectionType) WHEN 'SKIPPED' THEN 'SKIP' ELSE UPPER(SelectionType) END,
    PaymentMethod=UPPER(PaymentMethod);
UPDATE TblDailyMenus SET MealType=UPPER(MealType);
UPDATE TblDailyMenuItems SET DishRole=UPPER(DishRole);
UPDATE TblFoods SET Category=UPPER(Category), MeatType=UPPER(MeatType), SpiceLevel=UPPER(SpiceLevel), OilLevel=UPPER(OilLevel), SaltLevel=UPPER(SaltLevel), SugarLevel=UPPER(SugarLevel);
UPDATE TblPreferences SET Type=UPPER(Type), Code=UPPER(Code);
IF EXISTS (SELECT 1 FROM TblOrders WHERE OrderStatus NOT IN ('CONFIRMED','PENDING','PICKED_UP','CANCELLED','SKIPPED') OR SelectionType NOT IN ('MAIN','SUBSTITUTE','SKIP') OR PaymentStatus NOT IN ('UNPAID','PAID','COMPANY_COVERED'))
    THROW 50003, 'Unknown order/payment states require an explicit mapping', 1;
COMMIT;
