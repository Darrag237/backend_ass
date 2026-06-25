namespace assig_adv03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
 Q1
 List<int> grades = new() { 85, 92, 78, 95, 88, 70, 100, 65 };

 Console.WriteLine(string.Join(", ", grades));
 Console.WriteLine($"Count = {grades.Count}");
 Console.WriteLine($"First = {grades.First()}");
 Console.WriteLine($"Last = {grades.Last()}");

 grades.Sort();
 Console.WriteLine(string.Join(", ", grades));

 Console.WriteLine(grades.First(g => g > 90));

 var failingGrades = grades.Where(g => g < 75).ToList();
 Console.WriteLine(string.Join(", ", failingGrades));

 grades.RemoveAll(g => g < 75);

 Console.WriteLine(grades.Any(g => g == 100));

 List<string> gradeStrings =
     grades.Select(g => $"Grade: {g}").ToList();

 ----------------

 Q2
 SortedDictionary<int, string> leaderboard = new()
 {
     {500, "Ahmed"},
     {200, "Sara"},
     {800, "Ali"},
     {350, "Mona"}
 };

 foreach (var item in leaderboard)
 {
     Console.WriteLine($"{item.Key} = {item.Value}");
 }

 Console.WriteLine($"First Key: {leaderboard.First().Key}");
 Console.WriteLine($"First Value: {leaderboard.First().Value}");

 Console.WriteLine(leaderboard.ContainsKey(500));

 if (leaderboard.TryGetValue(999, out string player))
     Console.WriteLine(player);
 else
     Console.WriteLine("Player not found");

 leaderboard.Remove(200);

 foreach (var item in leaderboard)
 {
     Console.WriteLine($"{item.Key} = {item.Value}");
 }

 ----------------

 Q3
 Dictionary<string, string> phoneBook = new()
 {
     {"Ahmed","1111"},
     {"Sara","2222"},
     {"Ali","3333"},
     {"Mona","4444"}
 };

 phoneBook["Omar"] = "5555";

 try
 {
     phoneBook.Add("Ahmed", "9999");
 }
 catch (Exception ex)
 {
     Console.WriteLine(ex.Message);
 }

 bool added = phoneBook.TryAdd("Ahmed", "9999");
 Console.WriteLine($"TryAdd Success: {added}");

 if (phoneBook.ContainsKey("Khaled"))
     Console.WriteLine(phoneBook["Khaled"]);
 else
     Console.WriteLine("Contact not found");

 Console.WriteLine(
     phoneBook.TryGetValue("Khaled", out string phone)
     ? phone
     : "Not Found");

 Console.WriteLine(string.Join(" ", phoneBook.Keys));
 Console.WriteLine(string.Join(" ", phoneBook.Values));

 ----------------

 Q4
 HashSet<string> emails =
     new(StringComparer.OrdinalIgnoreCase);

 emails.Add("ahmed@test.com");
 emails.Add("AHMED@test.com");
 emails.Add("sara@test.com");
 emails.Add("Sara@Test.Com");

 Console.WriteLine(emails.Count);

 HashSet<int> setA = new() { 1, 2, 3, 4, 5 };
 HashSet<int> setB = new() { 4, 5, 6, 7, 8 };

 var union = new HashSet<int>(setA);
 union.UnionWith(setB);
 Console.WriteLine(string.Join(", ", union));

 var intersect = new HashSet<int>(setA);
 intersect.IntersectWith(setB);
 Console.WriteLine(string.Join(", ", intersect));

 var except = new HashSet<int>(setA);
 except.ExceptWith(setB);
 Console.WriteLine(string.Join(", ", except));

 Console.WriteLine(
     new HashSet<int> { 1, 2 }.IsSubsetOf(setA));

 ----------------

 Q5
 Queue<string> queue = new();

 queue.Enqueue("Report.pdf");
 queue.Enqueue("Invoice.pdf");
 queue.Enqueue("Letter.docx");
 queue.Enqueue("Resume.pdf");
 queue.Enqueue("Photo.jpg");

 Console.WriteLine(string.Join(", ", queue));
 Console.WriteLine(queue.Count);

 Console.WriteLine(queue.Peek());

 while (queue.Count > 0)
 {
     Console.WriteLine($"Printing: {queue.Dequeue()}");
 }

 if (queue.TryDequeue(out string document))
     Console.WriteLine(document);
 else
     Console.WriteLine("Queue is empty");

 ----------------

 Q6
 Stack<string> history = new();

 history.Push("google.com");
 history.Push("github.com");
 history.Push("stackoverflow.com");
 history.Push("youtube.com");
 history.Push("claude.ai");

 Console.WriteLine(history.Peek());

 for (int i = 0; i < 3; i++)
 {
     Console.WriteLine($"Leaving: {history.Pop()}");
 }

 Console.WriteLine($"Current Page: {history.Peek()}");

 while (history.Count > 0)
 {
     history.Pop();
 }

 if (history.TryPop(out string page))
     Console.WriteLine(page);
 else
     Console.WriteLine("Stack is empty");

 */
        }
    }
}
