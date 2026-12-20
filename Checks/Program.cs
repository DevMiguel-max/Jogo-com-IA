using System;
using System.Reflection;
using System.Linq;
namespace Oficina {
 static class Program {
    public static void Main(){
        int count=0;
        foreach(var t in Assembly.GetExecutingAssembly().GetTypes().Where(t=>t.Name.EndsWith("Checks")).OrderBy(t=>t.Name)){
            t.GetMethod("Run",BindingFlags.Public|BindingFlags.Static).Invoke(null,null);
            Console.WriteLine("PASS "+t.Name);count++;
        }
        Console.WriteLine(count+" suites");
    }
 }
}
