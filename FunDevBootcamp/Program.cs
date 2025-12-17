// See https://aka.ms/new-console-template for more information
//Assingnment 1 
Console.WriteLine($"Enter youer info");
Console.WriteLine($"  ********  ");
Console.WriteLine($"Enter youer name");
string name = Console.ReadLine();
if (string.IsNullOrEmpty(name))
{
    Console.WriteLine(" name  entry required!");
    return;
}
Console.WriteLine($"  ********  ");
Console.WriteLine($"Enter youer age");
string str_age = Console.ReadLine();
if (string.IsNullOrEmpty(str_age))
{
    Console.WriteLine($" Age entry required!");
    return;
}
int age = Convert.ToInt32(str_age);
Console.WriteLine($"  ********  ");
Console.WriteLine($"Enter youer month salary");
double sal = Convert.ToDouble(Console.ReadLine());
Console.WriteLine($"  ********  ");
Console.WriteLine($"Enter count hours work");
double h_work = Convert.ToDouble(Console.ReadLine());
double sal_y = sal * 12;
double time_workmonth = h_work * 30;
double time_workyear = time_workmonth * 12;
double Avg_day = sal / 30;
int after_age = age + 4;
Console.WriteLine($"########################################");
Console.WriteLine($"Name : {name} . Age : {age} . Salary : {sal}.");
Console.WriteLine($"hour work in month : {time_workmonth} . hour work in year : {time_workyear}.");
Console.WriteLine($"youer salray in month :{sal} . youer salary in year :{sal_y} . Average Monthly : {Avg_day} . After age 4 year:{after_age}.");
Console.WriteLine($"########################################");


//// assignment 2 
Console.WriteLine($"Enter the type customer (VIP Or Regular):");
string typecustomer = Console.ReadLine().ToUpper();
if (string.IsNullOrEmpty(typecustomer))
{
    Console.WriteLine("please enter any word above in '()'");
    return;
}
Console.WriteLine($"Enter the product price");
string str_price = Console.ReadLine();
if (string.IsNullOrEmpty(str_price))
{
    Console.WriteLine("please enter product price ");
    return;
}
double p_price = Convert.ToDouble(str_price);
Console.WriteLine($"Input Purchased Items ");
String str_item = Console.ReadLine();
if (string.IsNullOrEmpty(str_item))
{
    Console.WriteLine("please enter Purchased item ");
    return;
}

int inp_item = Convert.ToInt32(str_item);
Double total_price = p_price * inp_item;
if(typecustomer =="VIP")
{
    double discountAmount = total_price * 0.20;
    total_price = total_price - discountAmount;
    Console.WriteLine($"VIP Discount Applied! ..total price : {total_price}");
}
else if (typecustomer == "REGULAR")
{
    if (inp_item >= 5)
    {
        double discount_Amount = total_price * 0.10;
        total_price = total_price - discount_Amount;
        Console.WriteLine($"Regular Discount Applied!.. total price : {total_price}");
    }
    else
    {
        Console.WriteLine($"not discount becoues less then 5 items... total price : {total_price}");
    }
}


