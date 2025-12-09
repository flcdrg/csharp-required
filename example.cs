using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

Console.WriteLine("This is an example C# file.");

var p = new Person() { FirstName = "John", LastName = "Doe", Age = 30 };

// Serialise to JSON and save to a file
var json = JsonSerializer.Serialize(p, new JsonSerializerOptions
{
    TypeInfoResolver = new DefaultJsonTypeInfoResolver()
});
System.IO.File.WriteAllText("person.json", json);

// Try reading invalid JSON from invalidperson.json
try
{
    var invalidJson = System.IO.File.ReadAllText("invalidperson.json");
    var invalidPerson = JsonSerializer.Deserialize<Person>(invalidJson, new JsonSerializerOptions
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver()
    });
}
catch (Exception ex)
{
    Console.WriteLine($"Error deserializing invalid JSON: {ex.Message}");
}

// Try reading invalid JSON into UnrequiredPerson
try
{
    var invalidJson = System.IO.File.ReadAllText("invalidperson.json");
    var unrequiredPerson = JsonSerializer.Deserialize<UnrequiredPerson>(invalidJson, new JsonSerializerOptions
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver()
    });
    Console.WriteLine($"UnrequiredPerson deserialized: {unrequiredPerson.FirstName}, {unrequiredPerson.LastName}, {unrequiredPerson.Age}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error deserializing invalid JSON into UnrequiredPerson: {ex.Message}");
}


public class Person
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }

    public int? Age { get; set; }
}

public class Student : Person
{
    public double GPA { get; set; }
}

public class UnrequiredPerson
{
    public string FirstName { get; init; }
    public string LastName { get; init; }

    public int? Age { get; set; }
}