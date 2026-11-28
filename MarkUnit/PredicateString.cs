namespace MarkUnit
{
    internal static class PredicateString
    {
        public static string Text { get; private set; }

        public static void Add(string word)
        {
            Text += " " + word;
        }

        public static void Start(string prefix)
        {
            Text = prefix;
        }
    }
}
