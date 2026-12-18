-- Избери базата на FilmFlow в SSMS. Този файл само чете данни.
SELECT Name, NormalizedName FROM AspNetRoles ORDER BY Name;

-- Замени адреса с имейла от регистрацията.
DECLARE @Email nvarchar(256) = N'test@example.com';
SELECT u.Email, r.Name AS RoleName, u.LockoutEnd
FROM AspNetUsers AS u
LEFT JOIN AspNetUserRoles AS ur ON ur.UserId = u.Id
LEFT JOIN AspNetRoles AS r ON r.Id = ur.RoleId
WHERE u.NormalizedEmail = UPPER(@Email);
