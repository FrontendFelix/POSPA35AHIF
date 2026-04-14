using System.Runtime.InteropServices.JavaScript;

public enum Type { Request, Answer, None };

public class PersonData
{
    public long Id;
    public string Name;
    public double Longitude;
    public double Latitude;

    public override string ToString()
    {
        return Name;
    }
}

public class MSG
{
    //obersten 2 werden nur gebraucht wenn man person anlegen muss
    public string? Action;
    public PersonData? Person;
    public Type Type = Type.None;
    public List<PersonData>? Persons;
}