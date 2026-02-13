using System;

public class Program
{
    static string userPassword;

    static int strengthMeter = 0;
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
         " password \nagainst the following criteria");
        Console.WriteLine("At least 1 UPPERCASE letter, " + 
                        "At least 1 lowercase letter " +
                        " At least 1 digit"           +
                        " At least 1 special character ");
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
        Console.WriteLine("Your password has been scanned! Drumroll please! (push enter again and again)\n");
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
      
        //logic for Final strength verdict, print statement further down
        strengthMeter = 0;
        if (upperBool)
        {
            strengthMeter++;
        }
        if (lowerBool)
        {
            strengthMeter++;
        }
        if (digitBool)
        {
            strengthMeter++;
        }
        if (specSymbolBool || punctuationBool)
        {
            strengthMeter++;
        }
        if (specSymbolBool && punctuationBool)
        {
            strengthMeter = 5;
        }

        //print statement based on which one wins
        Console.WriteLine("Final Strength Verdict:");
        if (strengthMeter <= 1)
        {
            Console.WriteLine("Password: Weak\n Yup that's a password alright");
        }
        else if (strengthMeter <= 3)
        {
            Console.WriteLine("Password: Medium\n You might be okay, probably");
        }
        else if (strengthMeter == 5)
        {
            Console.WriteLine("Password: Very Strong\n" +
            "Now that right there is an excellent password!");
        }
        else
        {
            Console.WriteLine("Password: Strong \n" +
            "*clap* Now that right there is a good password!");
        }

    }
}

