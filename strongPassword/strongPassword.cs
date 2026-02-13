using System;
using System.Reflection.PortableExecutable;

public class Program
{
    static string userPassword;
	public static void Main()
	{
		Console.Clear;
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
            bool upperBool = char.IsUpper(letters);
            bool lowerBool = char.IsLower(letters);
            bool digitBool = char.IsDigit(letters);
            bool specialCharacterBool = char.isch(letters);

        }

	}
}