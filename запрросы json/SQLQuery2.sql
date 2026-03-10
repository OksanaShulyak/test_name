select *
from openrowset (bulk 'C:\Users\teach\Desktop\Адреса_абонентов.json', single_clob) import

Declare @json nvarchar(50);
select @json=import.BulkColumn
from openrowset (bulk 'C:\Users\teach\Desktop\Адреса_абонентов.json', single_clob) as import
--select * from openjson(@json);

--select

create table EnterJson
(number nvarchar(100) null, 
         prefix_code nvarchar(100) null,
            raion nvarchar(100) null,
            prefix nvarchar(100) null,
            house nvarchar(100) null,
)

