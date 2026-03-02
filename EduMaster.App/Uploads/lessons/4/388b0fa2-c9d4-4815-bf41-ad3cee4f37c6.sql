------Part 1-----------------------

use Assignment

insert into AirLine  values(1,'Cairo AirLine','Cairo','Ahmed'),
 (2,'Dubai AirLine','Dubai','ibrahim')

 insert into AirCraft values(4,50,10,'Captin Phillibs','Noah','Ahmed','Nader',1),
 (5,200,30,'Captin Ibrahim','Muhammed','Noor','Yasser',2)

 insert into Ins_Course(Ins_Id,Crs_Id,Evaluation) values(1,2,'well'),
 (2,3,'Good')
 insert into Instructor(Ins_Id,Ins_Name,Ins_Degree,Salary,Dept_Id) values(4,'Ahmwd','Great',300,1),
 (5,'Muhammed','Good',1000,2)
 insert into Stud_Course(Crs_Id,St_Id,Grade) values(5,6,70),
 (7,8,90)
 insert into Student(St_Id,St_Fname,St_Lname,St_Address,St_Age,Dept_Id,St_super) values(50,'Nader','Ahmed','Qena',20,2,20),
 (55,'Ibrahim','Muhamed','Cairo',22,1,40)
 insert into Topic(Top_Id,Top_Name) values(33,'Programming'),
 (44,'History')
 select *
 from Department
 select *
 from Course
 select *
 from Instructor

 ------------------------------------------------------------------------
 insert into Student values(30,'Nader','Ahmed','Qena',20,10,30)
 insert into Instructor values(16,'Ibrahim','Master',20000.0,30)
 Update Instructor
 set Salary=Salary*0.30
 where Ins_Id=16
 ------------------------------------------------------------------------
 ----Part 2-----
 use MyCompany

 select* 
 from Employee
 select Pname,Plocation,Dnum
 from project
 select Fname,Lname,Salary,Dno
 from Employee
 select Fname,Lname,Salary*0.10 As ANNUAL_COMM
 from Employee
 select SSN,Fname,Lname
 from Employee
 where Salary >10000.0
 select SSN,Fname+' '+Lname AS Name
 from Employee
 where Salary >10000.0
 select SSN,Fname+' '+Lname AS Name
 from Employee
 where Salary >1000.0
 select salary, Fname+' '+Lname AS Name
 from Employee
 where Sex='F'
 select  Dnum,Dname
 from Departments
 where MGRSSN=968574
 select Pnumber,Plocation
 from Project
 where Dnum=10
 ---------------------------------------------------------------
 -----part 3-----
 use ITI
  select*
  from Instructor
  select distinct (ins_Name)
  from Instructor 
  select Ins_Name,Dept_Name
  from Instructor i,Department d
  where d.Dept_Id=i.Dept_Id 
  select ST_Fname+' '+ST_Lname AS Full_Name,Crs_Name,grade
  from Student s, Course c,Stud_Course ins
  where s.St_Id=ins.St_Id and c.Crs_Id=ins.Crs_Id
----------------------------------------------------------------------
------part4------
use MyCompany
select Dnum,Dname,Fname+' '+Lname AS Name,SSN
from Departments d, Employee e
where e.SSN=d.MGRSSN
 
 select Dname,Pname
 from Departments d, Project p
 where d.Dnum=p.Pnumber

 select Dependent_name,Fname+' '+Lname AS Full_Name
from Dependent de,Employee e
where e.SSN=de.ESSN

select *
from Project
select Pname,Pnumber
from Project
where City='Alex' or City='Cairo'

select * 
from Project
where Pname like 'a%'

select *
from Employee
where Dno=30 and Salary between 1000 and 2000

select Fname+' '+Lname AS Full_Name
from Employee e,Project p,Works_for wo
where e.SSN=wo.ESSn and p.Pnumber=wo.Pno and Dno=10 and Hours<=10 and Pname='Al Rabwah'

 select Pname,Fname+' '+Lname AS Full_Name
 from Project p,Employee e,Works_for wo
 where e.SSN=wo.ESSn and p.Pnumber=wo.Pno
 order by Pname
  
  select Pnumber,Dname,Fname+' '+Lname AS Full_Name,Address,Bdate
  from Project p,Departments d,Employee e
  where d.Dnum=p.Dnum and e.SSN=d.MGRSSN