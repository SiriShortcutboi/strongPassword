using System;

public class Program
{
    static string userPassword;

    static bool upperBool = false;
    static bool lowerBool = false;
    static bool digitBool = false;
    static bool specSymbolBool = false;
    static bool punctuationBool = false;
	public static void Main()
	{
		Console.Clear();
		Console.WriteLine("Welcome to Snow Password Checker");
		Console.WriteLine("This Application will check the strength of your" +
         " password against the following criteria");
        Console.WriteLine("At least 1 UPPERCASE letter, " + 
                        "At least 1 lowercase letter " +
                        "At least 1 digit"           +
                        "At least 1 special character ");
        Console.WriteLine("Please enter your password: ");
        userPassword = Console.ReadLine();

        var passArray = userPassword.ToCharArray();

        foreach (char letters in passArray)
        {
           // this is the backup if letters doesnt work bool upper = char.IsUpper(i);

            //this needs updated so that each check only runs 
            // if it hasn't come across a true value yet
            if (!upperBool && char.IsUpper(letters))
            {
                upperBool = true;
            }
            if (!lowerBool && char.IsLower(letters))
            {
                lowerBool = true;
            }
            if (!digitBool && char.IsDigit(letters))
            {
                digitBool = true;
            }
            if (!specSymbolBool && char.IsSymbol(letters))
            {
                specSymbolBool = true;
            }
            if (!punctuationBool && char.IsPunctuation(letters))
            {
                punctuationBool = true;
            }
        }//finished foreach loop

        //password strength verification prints
        Console.WriteLine("Your password has been scanned! Drumroll please! (push enter again and again)");
        Console.ReadKey();
        Console.ReadKey();
        Console.ReadKey();
        
        //verifications for each critique
        if (upperBool)
        {
            Console.WriteLine("Your password contains at least 1 Capital letter congratulations!");
        }
        else
        {
            Console.WriteLine("Capital letters: 0");
        }
        if (lowerBool)
        {
            Console.WriteLine("Your password contains at least 1 lowercase letter congratulations!");
        }
        else
        {
            Console.WriteLine("lowercase letters: 0");
        }
        if (digitBool)
        {
            Console.WriteLine("Your password contains at least 1 number congratulations!");
        }
        else
        {
            Console.WriteLine("Numbers contained: 0");
        }
        if (specSymbolBool || punctuationBool)
        {
            Console.WriteLine("Your password contains at least 1 special symbol congratulations!");
        }
        else
        {
            Console.WriteLine("No special characters recognized");
        }
      
        //final strength verdict
	}
}