Banksaccount b1=new Banksaccount();
b1.type = "saving account";
b1.yearofestablishment = 2004;
b1.numberofbranches = 50;
b1.saving();
b1.loanapplication();
Console.WriteLine($"The bank was a {b1.type},it was formed {b1.yearofestablishment} it has achived" +
    $"to open other {b1.numberofbranches} branches in the westpart of Africa");
Console.WriteLine("*********************************************************************");
InBank In1= new InBank();
In1.name = "investment bank";
In1.type = "investment account";
In1.yearofestablishment = 1998;
In1.numberofbranches = 190;
In1.management();
In1.loanapplication();
Console.WriteLine($"The {In1.name}  was a {In1.type},it was formed {In1.yearofestablishment} it has achived" +
    $"to open other {In1.numberofbranches} branches in the NORTH of Africa");
Console.WriteLine("___________________________________________________________________________");
CentralBank C1= new CentralBank();
C1.name = "central bank";
C1.type = "proccessing account";
C1.numberofbranches= 50;
C1.yearofestablishment = 1890;
C1.management();
C1.manfuctuer();
Console.WriteLine($"The {C1.name}  was a {C1.type},it was formed {C1.yearofestablishment} it has achived" +
    $"to open other {C1.numberofbranches} branches in the country");
Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
CMBank V1=new CMBank();
V1.name = "commercial bank";
V1.type = "saving account";
V1.yearofestablishment = 2019;
V1.numberofbranches = 5;
V1.loanapplication();
V1.saving();
V1.transfering();
V1.ATMservices();
Console.WriteLine($"The {V1.name} was established  in {V1.yearofestablishment} and we are planing" +
    $"to open {V1.numberofbranches} branches ");








//parentclass
class Banksaccount
{
    //data
    public string type;
    public int yearofestablishment;
    public int numberofbranches;
    //method
    public void saving()
    {
        Console.WriteLine("this bank offers saving services with a good interest increases");
    }
    public void loanapplication()
    {
        Console.WriteLine("the loan is considered within 24hrs after you application");
    }
}







