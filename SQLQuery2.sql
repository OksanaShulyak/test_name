DECLARE @JSON NVARCHAR(MAX) = N'
{
	 "number": "1635:13:50",
        "prefix_code": "198013",
        "raion": "Адмиралтейский",
        "prefix": "г.Санкт-Петербург, Московский проспект",
        "house": "28"
}';
SELECT * FROM OPENJSON(@JSON)