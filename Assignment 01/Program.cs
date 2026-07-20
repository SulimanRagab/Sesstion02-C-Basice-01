
//introoo Questions
#region Q01
//Requirements
//Create a Book class with a Title(string) and Pages(int). Create a Book object and store it
//in a variable of type object. Print it.
//using Assignment_01;
//Book S1 = new Book();
//object obj = S1;
//Console.WriteLine(obj);
#endregion

#region Q02
//Requirements
//Using the Book class above, print the result of calling ToString(), Equals() (compare book
//with itself), GetHashCode(), and GetType() on book.
//Console.WriteLine(obj.ToString());
//Console.WriteLine(obj.Equals(obj));
//Console.WriteLine(obj.GetHashCode());
//Console.WriteLine(obj.GetType());
#endregion

#region Q03
//Requirements
//Look at the line below. Is it a compile-time error, a runtime error, or a logical error? Fix it.
//Compile - time error — you can't put text (string) into an int variable.
// مثال لفكرة المسأله 
//string name = "Suliman";
//int num = Convert.ToInt32(name);
//Console.WriteLine(num);
// نوع الخطأ Runtime error
#endregion

#region Q04
//Requirements
//Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot
//divide by zero", and then prints "Done" in a finally block
// حل السؤال 
//try
//{
//    int ten = 10;
//    int zero = 0;
//    Console.WriteLine(ten / zero);

//}
//catch
//{
//    Console.WriteLine("Cannotdivide by zero");
//}
//finally
//{
//    Console.WriteLine("Done");
//}
#endregion

#region Q05
//Requirements
//Declare an int pages = 300; then store it in a double variable without using a cast
//حل السؤال
//int pages = 300;
//double pagesDouble = pages;
#endregion

#region Q06
//Requirements
//Declare a double price = 49.99; then convert it into an int using a cast.
//حل السؤال
//double price = 49.99;
//int intager = (int)price;
//Console.WriteLine(intager);
#endregion

#region Q07
//Requirements
//Given string pagesText = "464";, convert it into an int using the Convert class.
//حل السؤال
//string pagesText = "464";
//int num = Convert.ToInt32(pagesText);
//Console.WriteLine(num);
#endregion

#region Q08
//Requirements
//Given string yearText = "2023";, convert it using int.Parse(). Then given string badText =
//"abc";, use int.TryParse() to safely try converting it, and print "Invalid number" if it fails.
//حل السؤال
//string yearText = "2023";
//int year = int.Parse(yearText);
//Console.WriteLine(year);

//string badText = "abc";
//int.TryParse(badText, out int result);
//if (result == 0)
//{
//Console.WriteLine("Invalid number");
//}
// حاولت استخدم try وو catch  لكن TryParse ما تطلعش Exception  بتطلع 0   فمالقتش حل تاني  فملف الشرح سيشن 02 سي شارب يحل المشكله ف بسابق معرفتي ب اساسيات البرمجه  ا
// استخدمت  if (){}  لحل المسأله 
#endregion

#region Q09
//Requirements
//Given int pages = 464;, convert it into a string using ToString() and print its type using
//GetType() to prove it's now a string.
// حل السؤال
//S1.Pages = 464;
//string pagestext = S1.Pages.ToString();
//Console.WriteLine(pagestext);
//Console.WriteLine(pagestext.GetType());
#endregion

#region َََQ10
//Requirements
//Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int
//variable, and print both.
//حل السؤال
//int copies = 100;
//object object1 = copies; // كدا جوا بوكسينج 
//int cobies2 = (int)object1; // كدا أنبوكسينج 
//Console.WriteLine(object1);
//Console.WriteLine(cobies2);
#endregion

#region Q11
//Requirements
//Declare an int? year = null;. Print whether it has a value,
//then assign it 2023 and print itsvalue
// حل المسألة
//int? year = null;
//Console.WriteLine(year.HasValue);
//year = 2023;
//Console.WriteLine(year.Value);
#endregion

#region Q12
//Requirements
//Declare a string? reviewer = null;. Print whether it is null.
//حل المسألة
//string? reviewer = null;
//Console.WriteLine($"هل reviewer = null \n {reviewer == null}");
#endregion

#region Q13
//Requirements
//Declare a Book? book = null;. Use ?. to safely read book.Title without crashing the
//program, and print the result
//حل المسألة
//using Assignment_01;
//Book? book = null;
//Console.WriteLine(book?.Title);
#endregion

#region Q14
//Requirements
//Using title from the previous question, use ?? to print "Untitled" if title is null. Then use ??=
//to assign title the value "Untitled" only if it's still null.
//حل المسألة
//string titel = book?.Title?? "Untitled";
//Console.WriteLine(titel);
//titel ??= "Untitled";
//Console.WriteLine(titel);
#endregion

#region Q15
//Requirements
//Given string? name = "Ahmed"; (you are sure it's not null here), assign it to a non-nullable
//string confirmedName using the ! operator.
//حل المسألة
//string? name = "Ahmed";
//string confirmedName = name!;
//Console.WriteLine(confirmedName);
#endregion