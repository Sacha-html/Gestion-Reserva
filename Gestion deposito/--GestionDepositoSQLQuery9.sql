use master 
go

create database GestionDeposito
go

use GestionDeposito 
go

create table Deposito(
Id int primary key identity,
Nombre nvarchar (100)
)
go

insert into Deposito values ('Primero')
go

-------
--SP
-------

Create procedure SP_Deposito_GetAll
as 
begin
select * from Deposito

end
go

Create procedure SP_Deposito_GetId
@Id int
as 
begin
select * from Deposito
where Id =@Id

end
go

Create procedure SP_Deposito_Insert
 @Nombre nvarchar(100)
as 
begin

insert into Deposito values (@Nombre)
end
go

Create procedure SP_Deposito_Update
 @Id int,
 @Nombre nvarchar(100)
as 
begin
update Deposito
set Nombre = @Nombre 
where Id = @Id
end
go

Create procedure SP_Deposito_Delete
@Id int
as 
begin
delete from Deposito
where Id =@Id

end
go

----
--Vista
----

