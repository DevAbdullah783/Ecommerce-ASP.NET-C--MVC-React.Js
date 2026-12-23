select * from Customers where UserName = 'abdullah' and Password = 'password123';

alter table Customers add UserName varchar(50) not null;
alter table Customers add Password varchar(50) not null;

alter table dbo.Customers
drop column [Password];

alter table Customers add UserName varchar(50) not null;
alter table Customers add Password varchar(50) not null;