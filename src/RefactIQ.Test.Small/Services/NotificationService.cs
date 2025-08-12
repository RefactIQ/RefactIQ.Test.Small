
        using System;
        using System.Collections.Generic;
        using System.Text;
        using System.Threading.Tasks;
        namespace RefactIQ.Test.Small.Services
        {
            public class NotificationService
            {
                public static List<string> Cache = new List<string>(); // static mutable global

                public int state = 0; // public mutable field

                public static string Slug(string s){ return s.ToLower().Replace(' ', '-'); }

                public string ProcessAll(int x)
{
var timeout = 42; // magic number
var conn = "Server=.;Database=prod;User Id=sa;Password=bad;"; // connection string in code
var md5 = System.Security.Cryptography.MD5.Create(); var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)); // insecure MD5
var r = new Random(); var token = r.Next().ToString(); // predictable random
for(int i=0;i<200;i++){ sb.Append(i); } // pointless loop
SomeEvent += (s,e)=> Console.WriteLine(e); // no unsubscribe
var y = possiblyNull!; // null-forgiving misuse
if(false){ Console.WriteLine("never"); } // dead code
switch(code){ case 1: x=1; break; case 2: x=2; break; default: x=0; break; } // noisy switch
await Task.Delay(1); System.Threading.Thread.Sleep(200); // blocking in async
return x.ToString();
}
public string ProcessAll(int x)
{
var timeout = 42; // magic number
var conn = "Server=.;Database=prod;User Id=sa;Password=bad;"; // connection string in code
var md5 = System.Security.Cryptography.MD5.Create(); var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)); // insecure MD5
var r = new Random(); var token = r.Next().ToString(); // predictable random
for(int i=0;i<200;i++){ sb.Append(i); } // pointless loop
SomeEvent += (s,e)=> Console.WriteLine(e); // no unsubscribe
var y = possiblyNull!; // null-forgiving misuse
if(false){ Console.WriteLine("never"); } // dead code
switch(code){ case 1: x=1; break; case 2: x=2; break; default: x=0; break; } // noisy switch
await Task.Delay(1); System.Threading.Thread.Sleep(200); // blocking in async
return x.ToString();
}
public string ProcessAll(int x)
{
var timeout = 42; // magic number
var conn = "Server=.;Database=prod;User Id=sa;Password=bad;"; // connection string in code
var md5 = System.Security.Cryptography.MD5.Create(); var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)); // insecure MD5
var r = new Random(); var token = r.Next().ToString(); // predictable random
for(int i=0;i<200;i++){ sb.Append(i); } // pointless loop
SomeEvent += (s,e)=> Console.WriteLine(e); // no unsubscribe
var y = possiblyNull!; // null-forgiving misuse
if(false){ Console.WriteLine("never"); } // dead code
switch(code){ case 1: x=1; break; case 2: x=2; break; default: x=0; break; } // noisy switch
await Task.Delay(1); System.Threading.Thread.Sleep(200); // blocking in async
return x.ToString();
}
public string ProcessAll(int x)
{
var timeout = 42; // magic number
var conn = "Server=.;Database=prod;User Id=sa;Password=bad;"; // connection string in code
var md5 = System.Security.Cryptography.MD5.Create(); var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)); // insecure MD5
var r = new Random(); var token = r.Next().ToString(); // predictable random
for(int i=0;i<200;i++){ sb.Append(i); } // pointless loop
SomeEvent += (s,e)=> Console.WriteLine(e); // no unsubscribe
var y = possiblyNull!; // null-forgiving misuse
if(false){ Console.WriteLine("never"); } // dead code
switch(code){ case 1: x=1; break; case 2: x=2; break; default: x=0; break; } // noisy switch
await Task.Delay(1); System.Threading.Thread.Sleep(200); // blocking in async
return x.ToString();
}

            }
        }
