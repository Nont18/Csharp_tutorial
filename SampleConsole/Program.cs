// See https://aka.ms/new-console-template for more information
// Console.WriteLine("สวัสดี");
// Console.WriteLine("หมานุด");


// int i = 1;
// int i = 2;

// if (i == 1)
// {
//     Console.WriteLine("Hello");
// }
// else
// {
//     Console.WriteLine("World!!");
// }



// for(int count = 0; count <= 10; count++)
// {
//     Console.WriteLine("{0}\t", count);
// }


// int count = 0;

// while (count <= 10)
// {
//     Console.WriteLine(count);
//     count = count +1;
// }

// int count = 1;

// while (count <= 4)
// {
//     Console.WriteLine('*');
//     count++;
// }


// Console.Write("Enter a number: ");
// int n = int.Parse(Console.ReadLine());

// int sum = 0;
// int i = 1;

// while (i <= n){
//     sum += i;
//     i++;
//     }

// Console.WriteLine($"1 + 2 + ... + {n} = {sum}");



// Console.Write("Enter a number: ");
// int n = int.Parse(Console.ReadLine());

// int sum = 0;
// int i = 1;

// while (i <= n){
//     sum += i;

//     if (i < n){
//         Console.Write(i + "+");
//     }
//     else{
//         Console.Write(i);
//     }

//     i++;
// }

// Console.WriteLine(" = " + sum);


// 1

// Console.Write("Enter a number: ");
// int n = int.Parse(Console.ReadLine());

// int sum = 0;
// int i = 1;

// while (i <= n)
// {
//     Console.Write($"Please enter number {i} here: ");
//     int temp = int.Parse(Console.ReadLine());

//     sum += temp;
//     i++;
// }

// Console.WriteLine("\n");
// Console.WriteLine($"The total is {sum}.");


// 2

// Console.Write("Enter the total number of households : ");
// int n = int.Parse(Console.ReadLine());

// double sum = 0;
// int i = 1;

// while(i <= n)
// {
//     Console.Write($"power consumption (kWh) by house {i} = ");
//     double power_each_house = double.Parse(Console.ReadLine());

//     sum += power_each_house;
//     i++;
// }

// double avg = sum / n;
// Console.WriteLine($"Average power consumption in kilowatt-hour of the households = {avg:0.00}");

// Console.WriteLine("--------------------------------------------------------------------------");



// Excercise 1

// // คำสั่ง Console.Write() ใช้แสดงข้อความให้ผู้ใช้กรอกข้อมูล
// Console.Write("Enter the first number: ");
// // Console.ReadLine() ใช้รับค่าจากผู้ใช้ (เป็น string)
// int firstNumber = Convert.ToInt32(Console.ReadLine());

// // อ่าน input เข้ามา
// Console.Write("Enter the second number: ");
// // แปลง input เป็น integer
// int secondNumber = Convert.ToInt32(Console.ReadLine());

// // ใส่ input แล้วแปลงเป็น double
// Console.Write("Enter the third number: ");
// // แปลง input เป็น double
// double thirdNumber = Convert.ToDouble(Console.ReadLine());

// // แสดงตัวเลขข
// Console.WriteLine("You entered {0}, {1} and {2}", firstNumber, secondNumber, thirdNumber);


// Excercise 2

// Console.Write("Enter a character: ");
// // รับ input เข้ามา โดยใช้คำสั่ง Console.ReadLine()
// string input = Console.ReadLine();
// // แปลง input เป็ร ตัวแปรประเทภ char
// char ch = Convert.ToChar(input);
// // ทำ type casting แบบ manual
// int asciiCode = (int) ch;

// Console.WriteLine("You entered '{0}' and its ASCII code is {1}", ch, asciiCode);




// // Excercise 4

// Console.Write("Enter the length of the rectangle: ");
// // แปลงค่าที่รับมาเป็นตัวแปรประเภท double
// double length = Convert.ToDouble(Console.ReadLine());

// Console.Write("Enter the width of the rectangle: ");
// // แปลงค่าที่รับมาเป็นตัวแปรประเภท double
// double width = Convert.ToDouble(Console.ReadLine());

// // คำนวน
// double area = length * width;
// // แสดงผล
// Console.WriteLine("The area of the rectangle is: {0}", area);


// *****************************************************************************************************************
// สอน 28/1/2026
// *****************************************************************************************************************


char Upper;
Console.Write("Please enter a upper letter: ");
Upper = Convert.ToChar(Console.ReadLine());
while (Upper < 'A' || Upper > 'Z')
{
    Console.Write("Error: " + Upper + " is not an uppercase letter.\n");
    Console.Write("Please enter an upper letter: ");
    Upper = Convert.ToChar(Console.ReadLine());
}
Console.Write("You entered an upper letter: {0}", Upper);


// Implement เอง

// int[] lst_number = new int[10];
// int n = 0;

// while (n < 10)
// {
//     Console.Write("Enter number#{0}: ", n+1);
//     int number = Convert.ToInt32(Console.ReadLine());

//     lst_number[n] = number;
//     n++;
// }

// int max = lst_number[0];
// int i;
// for (i = 0; i < lst_number.Length; i++)
// {
//     if(i+1 == lst_number.Length)
//     {
//         break;
//     }
//     if(max <= lst_number[i+1])
//     {
//         max = lst_number[i+1];

//     }
// }
// Console.WriteLine("Maximum value is {0}", max);


// Perfect Code

int[] lst_number = new int[10];
int n = 0;

while (n < 10)
{
    Console.Write("Enter number#{0}: ", n+1);
    int number = Convert.ToInt32(Console.ReadLine());

    lst_number[n] = number;
    n++;
}

int max = lst_number[0];
int i;

for (i = 0; i < lst_number.Length; i++)
{
    if (lst_number[i] >= max)
    {
        max = lst_number[i];
    }
}

Console.WriteLine("Maximum value is {0}", max);


// Sentinel Value and Sentinel Loop Example

int number;

while (true)
{
    Console.Write("Enter number (-1 to stop): ");
    number = Convert.ToInt32(Console.ReadLine());

    if (number == -1)   // ← sentinel value
        break;

    Console.WriteLine("You entered: " + number);
}


// โจทย์แบบฝึกหัด SENTINEL VALUE, SENTINEL LOOP

int sum = 0;
string input;

Console.Write("Enter number (-000 to stop): ");
input = Console.ReadLine();

while (input != "-000")
{
    int number = Convert.ToInt32(input);
    sum += number;

    Console.Write("Enter number (-000 to stop): ");
    input = Console.ReadLine();
}

Console.WriteLine("The total sum is: " + sum);



// Program That Prints Numbers from 0 to 100

int number = 0;
int n = 0;

while(n <= 100)
{
    Console.Write("{0} ", number);
    number = number + 1;
    n = n + 1;
}


// Program that print even numbers from 0 to 100

int number = 0;
int n = 0;

while(n <= 100)
{
    if(number % 2 == 0)
    {
        Console.Write("{0} ", number);
    }
    number = number + 1;
    n = n + 1;
}


// how many vowels and how many non-vowels in 10 entered sequence

int vowels = 0;
int alphabets = 0;
int count = 0;
// char letter;
int i = 0;

Console.WriteLine("Enter 10 letters : ");
// char letter = Convert.ToChar(Console.ReadLine());

while(count < 10)
{
    char letter = Convert.ToChar(Console.ReadLine());
        if(letter == 'a' || letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u' ||
           letter == 'A' || letter == 'E' || letter == 'I' || letter == 'O' || letter == 'U')
        {
            vowels = vowels + 1;
        }
        else
        {
            alphabets = alphabets + 1;
        }
    count = count + 1;
}

Console.WriteLine("Number of vowels = {0}", vowels);
Console.WriteLine("Number of alphabets = {0}", alphabets);


// modified input 
// แทนที่จะให้กรอก 10 ตัวอักษร เปลี่ยนเป็น กรอกกี่ตัวก็ได้

int vowels = 0;
int alphabets = 0;
int count = 0;
// char letter;
// int i = 0;

Console.WriteLine("Enter numbers : ");
int iteration = Convert.ToInt32(Console.ReadLine());
// char letter = Convert.ToChar(Console.ReadLine());

while(count < iteration)
{
    char letter = Convert.ToChar(Console.ReadLine());
        if(letter == 'a' || letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u' ||
           letter == 'A' || letter == 'E' || letter == 'I' || letter == 'O' || letter == 'U')
        {
            vowels = vowels + 1;
        }
        else
        {
            alphabets = alphabets + 1;
        }
    count = count + 1;
}

Console.WriteLine("Number of vowels = {0}", vowels);
Console.WriteLine("Number of alphabets = {0}", alphabets);


// Hollow Square Star Pattern Display Program

int i = 0;
int j = 0;

Console.WriteLine("Please enter number : ");
int iteration = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Output");

for (i = 1; i <= iteration; i++)
{
    for(j = 1; j <= iteration; j++)
    {
        if(i == 1 || i == iteration || j == 1 || j == iteration)
        {
            Console.Write('*');
        }
        else
        {
            Console.Write(' ');
        }
    }
    Console.WriteLine();
}



// Modified Hollow Square Star Pattern Display Program

int i = 0;
int j = 0;

Console.Write("Enter number of rows: ");
int rows = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter number of columns: ");
int columns = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Output");

for (i = 1; i <= rows; i++)
{
    for(j = 1; j <= columns; j++)
    {
        if(i == 1 || i == rows || j == 1 || j == columns)
        {
            Console.Write('*');
        }
        else
        {
            Console.Write(' ');
        }
    }
    Console.WriteLine();
}






