using System;

class Program {
  static void Main ()
  {
    Console.WriteLine ("Hello, user!\uD83D\uDC4B");
    Console.WriteLine ("What is your name?");
    string userName = Console.ReadLine();
    Console.WriteLine ($"Hello {userName}! Nice to meet you");

  }
}
