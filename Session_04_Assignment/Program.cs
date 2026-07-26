using System.Text;

namespace Session_04_Assignment;

internal class Program
{
    static void Main(string[] args)
    {
        #region question 1
        string title = "clean code";
        string upperTitle = title.ToUpper();
        Console.WriteLine($"title: {title} \nUpperTitle: {upperTitle}");
        Console.WriteLine("=======================");
        #endregion

        #region question 2
        string str1 = "Clean Code";
        string str2 = str1;
        Console.WriteLine($"Are str1 , str2 the same? -> {ReferenceEquals(str1, str2)}");
        Console.WriteLine("=======================");
        #endregion

        #region question 3
        StringBuilder sb = new StringBuilder();
        sb.Append("Book List");
        sb.AppendLine();
        sb.Append("-Updated");
        Console.WriteLine(sb.ToString());
        Console.WriteLine("=======================");
        #endregion

        #region question 4
        sb.Replace("Book List", "Library");
        Console.WriteLine(sb.ToString());
        Console.WriteLine("=======================");
        #endregion

        #region question 5
        int pages = 464;
        Console.WriteLine("Book: " + title + ", pages: " + pages); //concatenation
        Console.WriteLine("=======================");
        #endregion

        #region question 6
        Console.WriteLine($"Book: {title}, pages: {pages}"); //interpolation
        Console.WriteLine("=======================");
        #endregion

        #region question 7
        Console.WriteLine(string.Format("Book: {0}, pages: {1}", title, pages)); //string.Format()
        Console.WriteLine("=======================");
        #endregion

        #region question 8
        int? pages2 = null;
        Console.WriteLine($"pages2 = {pages2 ?? 0}");
        Console.WriteLine("=======================");
        #endregion

        #region question 9
        string? author = null;
        Console.WriteLine($"Length : {author?.Length ?? 0}");
        Console.WriteLine("=======================");
        #endregion

        #region question 10
        double[] prices = { 25.5, 40, 33.75 };
        Console.WriteLine($"Second item in prices = {prices[1]}");
        Console.WriteLine("=======================");
        #endregion


    }
}
