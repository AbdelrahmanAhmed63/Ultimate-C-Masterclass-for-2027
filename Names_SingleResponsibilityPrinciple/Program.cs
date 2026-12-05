using Names_SingleResponsibilityPrinciple;
using Names_SingleResponsibilityPrinciple.DataAccess;

var names = new Names();
var repository = new StringsTextualRepository();
var path = new NamesFilePathBuilder().BuildFilePath();

if (File.Exists(path))
{
    Console.WriteLine("Names file already exists. Loading names.");
    List<string> stringsFromFile = repository.Read(path);
    names.AddNames(stringsFromFile);
}
else
{
    Console.WriteLine("Names file does not yet exist.");

    //let's imagine they are gvien by the user
    names.AddName("John");
    names.AddName("not a valid name");
    names.AddName("Claire");
    names.AddName("123 definitely not a valid name");

    Console.WriteLine("Saving names to a file.");
    // {names.All} Even if it doesn't have a setter,
    // it can still be modified from outside of the Names class.
    repository.Write(path, names.All);
}

Console.WriteLine(new NamesFormatter().Format(names.All));
Console.ReadKey();