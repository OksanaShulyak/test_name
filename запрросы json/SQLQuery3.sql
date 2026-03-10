Declare @json nvarchar(max)

select @json =
	BulkColumn
from openrowset (bulk 'C:\Users\teach\Desktop\Адреса_абонентов.json', single_clob) json

select @json as import

if (isjson(@json) = 1)
	begin 
	print 'Json file is valid';
		insert into EnterJson
		select * 
		from openjson(@json , '$.Enterjson.data')
		with (
			number nvarchar(100) '$.number', 
			prefix_code nvarchar(100) '$.prefix_code',
            raion nvarchar(100) '$.raion',
            prefix nvarchar(100) '$.prefix',
            house nvarchar(100) '$.house',
		)
end
else
	begin 
		print 'Json file is invalid';
	end
