using System;
using System.Collections.Generic;
using System.IO;

public class PaymentProcessor_2
{
    public void Log(string l) 
    {
        Console.WriteLine(l);
    }

    public void Process(string cardNumber, string cvv, string token)
    {
        Log("Обробка данного користувачв з картою: " + cardNumber + ", cvv кодом: " + cvv + ", токеном: " + token);
    }
}