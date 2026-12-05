namespace Names_SingleResponsibilityPrinciple.DataAccess;

class StringsTextualRepository
{
    private static readonly string s_separator = Environment.NewLine;
    public List<string> Read(string filePath)
    {
        var fileContents = File.ReadAllText(filePath);
        return fileContents.Split(s_separator).ToList();
    }

    public void Write(string filePath, List<string> strings)
    {
        File.WriteAllText(filePath, string.Join(s_separator, strings));
    }
}