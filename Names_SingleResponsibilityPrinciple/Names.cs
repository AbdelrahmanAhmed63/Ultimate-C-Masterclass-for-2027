namespace Names_SingleResponsibilityPrinciple;

class Names
{
    public List<string> All = new List<string>();
    private readonly NamesValidator _namesValidator = new NamesValidator();

    // I placed the AddNames method above the AddName method because it uses it.
    // This is the recommended order when we have one method using another.
    public void AddNames(List<string> names)
    {
        foreach (var name in names)
        {
            AddName(name);
        }
    }

    public void AddName(string name)
    {
        if (_namesValidator.IsValid(name))
        {
            All.Add(name);
        }
    }
}