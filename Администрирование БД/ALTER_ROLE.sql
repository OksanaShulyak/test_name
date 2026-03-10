use master
exec sp_helpuser

create user Mary

use [24_БД]
revoke connect from guest 

grant 

create role имя_роли 
[authorization имя_владельца]

alter role имя_роли
drop role имя_роли


grant {all privileges | список_привилегий}
on объекты
to {public | {пользователь | роль}...}
[with hierarchy option]
[with grant option]
granted by {current_user | current_role}

grant список_ролей
to {public | {пользователь | роль}...}
[with admin option]
[granted by {current_user | current_role}]