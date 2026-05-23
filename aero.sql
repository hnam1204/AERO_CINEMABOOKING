-- SILE 14
-- Ex 1. Declare @msg NVARCHAR(50), assign 'Hello T-SQL', and PRINT it.
DECLARE @msg NVARCHAR(50)
SET @msg = 'Hello các b?n'
PRINT @msg
-- Ex 2. Find and print the average salary of all employees using a variable.
DECLARE @avgSalary FLOAT
SELECT @avgSalary = AVG(Luong)
FROM NhanVien
PRINT 'Average Salary: ' + CAST(@avgSalary AS VARCHAR)
-- Ex 3. Find and print the name of the employee born on 03/01/1998.
DECLARE @empName NVARCHAR(100)
SELECT @empName = HoTen
FROM NhanVien
WHERE NgaySinh = '1998-03-01'
PRINT 'Employee Name: ' + @empName
-- Ex 4. Count employees with SoNamCT > 5.
-- Print: 'X employees qualify'
DECLARE @countEmp INT
SELECT @countEmp = COUNT(*)
FROM NhanVien
WHERE SoNamCT > 5
PRINT CAST(@countEmp AS VARCHAR) + ' employees qualify'
-- Ex 5. Display the employee with the lowest salary and their department.
DECLARE @name NVARCHAR(100)
DECLARE @department NVARCHAR(100)
SELECT TOP 1
    @name = NV.HoTen,
    @department = PB.TenPhong
FROM NhanVien NV
JOIN PhongBan PB ON NV.MaPhong = PB.MaPhong
ORDER BY NV.Luong ASC

PRINT 'Employee: ' + @name
PRINT 'Department: ' + @department
-- Ex 6 (Challenge).
-- Calculate the difference between highest and lowest salary.
-- Store each in a separate variable, compute the gap, and print all three.
DECLARE @maxSalary FLOAT
DECLARE @minSalary FLOAT
DECLARE @gap FLOAT
SELECT @maxSalary = MAX(Luong)
FROM NhanVien
SELECT @minSalary = MIN(Luong)
FROM NhanVien
SET @gap = @maxSalary - @minSalary
PRINT 'Highest Salary: ' + CAST(@maxSalary AS VARCHAR)
PRINT 'Lowest Salary: ' + CAST(@minSalary AS VARCHAR)
PRINT 'Difference: ' + CAST(@gap AS VARCHAR)