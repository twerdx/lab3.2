// See https://aka.ms/new-console-template for more information
using static System.Net.Mime.MediaTypeNames;
string text = Console.ReadLine();
//char[] array = text.ToArray();
//int open = 0;
//int closed = 0;
//if (array.Length > 0)
//{
//    foreach (char c in array)
//    {
//        if (c == '[') open++;
//        if (c == ']') closed++;
//    }
//}
//else Console.WriteLine("Массив должен содержать символы");

//if (closed > open) Console.WriteLine("Закрывающие скобки больше на: " + (closed - open));
//else if (closed == 0 && open == 0) Console.WriteLine("Массив должен содержать символы [ и ]");
//else if (open > closed) Console.WriteLine("Открывающие скобки больше на: " + (open - closed));
//if ((closed == open) && closed != 0 & open != 0) Console.WriteLine("Количество скобок равно");





//char[] words = text.ToArray();
//string cleanText = new string(text.Where(char.IsLetter).ToArray());
//if (cleanText.Length > 13)
//{
//    var sorted = cleanText.OrderBy(x => x).ToArray();
//    foreach (var word in sorted) Console.Write(word + " ");
//}
//else { Console.WriteLine("Напишите предложение длиннее 14 символов "); }
char[] words = text.ToArray();
Array.Reverse(words);
Console.WriteLine(words);
if (text.Length > 0)
{
   Array.Reverse(words);
    Console.WriteLine(words); 

}
else { Console.WriteLine("Напишите предложение длиннее"); }