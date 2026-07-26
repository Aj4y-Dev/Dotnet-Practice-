using System;

class Compilation
{
    static void Main()
    {
        //stage 1: Source Code (.cs)
        //stage 2: Compilation into MSIL
        //stage 3: CLR loads the assembly
        //stage 4: JIT compiles MSIL into native code
        //stage 5: CPU executes the native code

        Console.WriteLine("Hello, World! (Demonstrating .NET Compilation Stages by Ajay Tamang)"); 
    }
}