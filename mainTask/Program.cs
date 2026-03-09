using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mainTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str = "({[(){}]})";
            List<char> list = new List<char>();
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == '{')
                {
                    list.Add('}');
                }
                if (str[i] == '[')
                {
                    list.Add(']');
                }
                if (str[i] == '(')
                {
                    list.Add(')'); 
                }

                if (str[i] == '}')
                {
                    list.Remove('}');
                }
                if (str[i] == ']')
                {
                    list.Remove(']');
                }
                if (str[i] == ')')
                {
                    
                    list.Remove(')');
                }
                else if (str[i] != '(' && str[i] != ')' && str[i] != '[' && str[i] != ']' && str[i] != '{' && str[i] != '}') 
                {
                    //throw new ArgumentException();
                    Console.WriteLine("Некоректный формат строки");
                }
            }
            if (list.Count == 0)
            {
                Console.WriteLine("Скобки расставлены корректно");
            }
            else
            {
                Console.WriteLine("скобки расставлены НЕ корректно");
            }

        }
    }
}
