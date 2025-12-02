using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public delegate int namefunDeleget(String str);
    /*
     * deleget turned into class
     * implement static function and object function
   
     */
    internal class NAMEFUN
    {
        public static int upperchair(String name)
        {
            int count = 0;
            if(name is not null)
            {
                for (int i = 0; i < name.Length; i++)
                {
                    if (Char.IsUpper(name[i])) {
                        count++;
                    }

                }
            }return count;
          
        }
        public static int lowerchair(String name)
        {
            int count = 0;
            if(name is not null)
            {
                for (int i = 0; i < name.Length; i++)
                {
                    if (Char.IsLower(name[i]))
                    {
                        count++;
                    }
                }
            }return count;
        }
    }
}
