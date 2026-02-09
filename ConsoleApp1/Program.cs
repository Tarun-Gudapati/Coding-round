// See https://aka.ms/new-console-template for more information
/*
1. Detect Palindromes in a List of Strings

🧠 Problem Statement:

Given a list of strings, return only those strings that are palindromes (words that read the same forward and backward, like "madam" or "racecar").

✅ Expected from you:

Filter out invalid (null or whitespace) entries.
Use efficient string reversal techniques.
Handle edge cases like case sensitivity.
*/



/*
🔹 2. First Non-Repeating Character in a String

🧠 Problem Statement:

Given an input string, return the first character that does not repeat anywhere in the string. Return null if all characters repeat.

Example:

Input: "swiss" → Output: 'w'

✅ Expected from you:

Maintain the original character order.
Track frequency efficiently using a dictionary.
Write clean and testable logic.

*/


/*
3. Find All Prime Numbers in a Range

🧠 Problem Statement:

Write a method that accepts a range (start and end integer) and returns all prime numbers within that range.

Example:

Input: start = 10, end = 30 → Output: 11, 13, 17, 19, 23, 29

✅ Expected from you:

Know what a prime number is.
Use the Sqrt(n) optimization for primality checks.
Make it reusable and performant (e.g., not brute force for large ranges).
*/

/*
4. Group Anagrams from a List

🧠 Problem Statement:

Given a list of words, group them into anagram groups. An anagram group contains words that have the same letters in a different order.

Example:

Input: ["bat", "tab", "tap", "pat", "cat"]
Output:

css

CopyEdit

["bat", "tab"]

["tap", "pat"]

["cat"]

✅ Expected from you:

Use a canonical key (sorted letters) to group words.
Return grouped result in a readable format.
Consider edge cases (nulls, case sensitivity).
*/


//problem 1

// string[] words = new string[] { "madam", "hello", "racecar", "world", "ma am",null, " " };
// Console.WriteLine("Palindromes in the list:");
// foreach (var word in CheckPalindromes(words))
// {
//   Console.WriteLine(word + " ");
// }

//problem 2

// Console.WriteLine("non repating character :");
// Console.WriteLine(NonRepeatingCharacter("swiss"));


//Problem 3

// Console.WriteLine("please enter the start of the range :");
// int start = int.Parse(Console.ReadLine());
// Console.WriteLine("please enter the end of the range :");
// int end = int.Parse(Console.ReadLine());

// foreach(var prime in FindPrimesInRange(start, end))
// {
//   Console.Write(prime + " ");
// }

//problem 4

string[] words = new string[] { "bat", "tab", "tap", "pat", "cat" };
foreach(var group in GroupAnagrams(words))
{
  Console.Write("[ ");
  foreach (var word in group)
  {
    Console.Write('"'+word+'"' + " ");
  }
   Console.Write("]");
  Console.WriteLine();
}




List<List<string>> GroupAnagrams(string[] input)
{
  Dictionary<string, List<string>> anagramGroups = new();
  foreach (var word in input)  
  {
    if (!string.IsNullOrWhiteSpace(word))
    {
      char[] chars = word.ToLower().ToCharArray();
      Array.Sort(chars);
      string key = new string(chars);
      if (!anagramGroups.ContainsKey(key))
      {
        anagramGroups[key] = new List<string>();
      }
      anagramGroups[key].Add(word);
    }
  }
  return anagramGroups.Values.ToList();
}


List<int> FindPrimesInRange(int start, int end)
{
  List<int> primes = new List<int>();
  for (int num = start; num <= end; num++)
  {
    if (IsPrime(num))
    {
      primes.Add(num);
    }
  }
  return primes;
}

bool IsPrime(int number)
{
  if (number < 2) return false;
  
  for (int i = 2; i <= Math.Sqrt(number); i++) 
  {
    if (number % i == 0)
    {
      return false;
    }
  }    

  return true;
}



List<string> CheckPalindromes(string[] input)
{
  List<string> palindromes = new List<string>();
  foreach (var word in input)
  {
    if (!string.IsNullOrWhiteSpace(word))
    {
      int start = 0;
      int end = word.Length - 1;
      bool isPalindrome = true;
      while (start < end)
      {
        if (char.ToLower(word[start]) != char.ToLower(word[end]))
        {
          isPalindrome = false;
          break;
        }

        start++;
        end--;
      }
      if (isPalindrome)
      {
        palindromes.Add(word);
      }
    }
  }
  return palindromes;
}


char NonRepeatingCharacter(string input)

{
  Dictionary<char, int> charCount = new Dictionary<char, int>();
  foreach (char c in input)
  {
    if (charCount.ContainsKey(c))
    {
      charCount[c]++;
    }
    else
    {
      charCount[c] = 1;
    }
  }

  foreach (char c in input)
  {
    if (charCount[c] == 1)
    {
      return c;
    }
  }

  return '\0';
}