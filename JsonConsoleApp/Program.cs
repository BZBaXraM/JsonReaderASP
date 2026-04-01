using System.Text.Json;
using Entities;


// var data = JsonSerializer.Deserialize<Person[]>(
//     File.ReadAllText("/Users/baxram/RiderProjects/Json/JsonConsoleApp/data.json"));
//
// foreach (var item in data ?? [])
// {
//     Console.WriteLine(item.Name);
// }

//
// string[] jsonString = ["{\"Name\":\"Bahram\", \"Age\":28}"];
//
//

File.Delete("temp.json");
await using (FileStream fs = new("temp.json", FileMode.OpenOrCreate))
{
    // Person person = new()
    // {
    //     Name = "Bahram",
    //     Age = 28
    // };

    Person[] person = [new() { Name = "Bahram", Age = 28 }];
    await JsonSerializer.SerializeAsync(fs, person);
}

await using (FileStream fs = new("/Users/baxram/RiderProjects/Json/JsonConsoleApp/data.json", FileMode.OpenOrCreate))
{
    var person = await JsonSerializer.DeserializeAsync<Person[]>(fs);

    foreach (var item in person ?? [])
    {
        Console.WriteLine($"Name: {item.Name}  Age: {item.Age}");
    }
}

//
// var jsonTwo = File.ReadAllText("temp.json");
//
// var newData = JsonSerializer.Deserialize<Person[]>(jsonTwo);
// Console.WriteLine(newData?[0].Name);
//
// if (newData != null)
//     foreach (var item in newData)
//     {
//         Console.WriteLine($"Name: {item.Name} - Age: {item.Age}");
//     }