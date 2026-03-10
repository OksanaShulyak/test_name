use Продажи
select Количество, ДатаПродажи
from Продажи
Where Количество=(select max(Количество) from Продажи)

select П.Количество, П.ДатаПродажи, К.НаименованиеКлиента, К.Город
from Продажи П, Клиенты К
where П.Код_клиента=К.Код_клиента and
П.Количество=(select max(Количество) from Продажи)


select ДатаПродажи, Количество, 
Количество-(select max(Количество) from Продажи) as Отклонение
from Продажи
where Количество>(select avg(Количество) from Продажи)


select П1.Код_клиента
from Продажи П1
where П1.Количество =
(select max(П2.Количество) from Продажи П2)

select * from Продажи П1
where П1.Количество<all(select avg(П2.Количество) 
from Продажи П2 group by П2.Код_клиента)

select К.*
from Клиенты К
where К.Код_клиента=(select П.Код_клиента from Продажи П 
group by П.Код_клиента having SUM(П.Количество)>=all(
select sum(П1.Количество) from Продажи П1 group by П1.Код_клиента))

select * from Продажи П1
where П1.Количество>some(select AVG(П2.Количество) 
from Продажи П2
group by П2.Код_клиента)


select *
from Клиенты К
where exists
(select * from Продажи П
where П.Код_клиента=К.Код_клиента)

select * from Клиенты К
where not exists
(select * from Продажи П
where П.Код_клиента=К.Код_клиента)

