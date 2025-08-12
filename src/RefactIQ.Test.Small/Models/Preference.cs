
        using System;
        namespace RefactIQ.Test.Small.Models
        {
            public class utilThing { } // inconsistent PascalCase

            public class Preference
            {
                public int Id { get; set; }
public string? Name { get; set; } // nullable misuse
public string Password { get; set; } // should be hashed
public DateTime CreatedAt { get; set; }
public string Address; // public field
                /* commented out block
for(int i=0;i<5;i++){}
*/

            }
        }
