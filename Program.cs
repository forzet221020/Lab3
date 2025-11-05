using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using System.Text.Json;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Line[] linesArray = new Line[4]
        {
            new Line("Перший рядок"),
            new Line("Другий для тесту"),
            new Line("Третій"),
            new Line("Четвертий рядок.")
        };

        Console.WriteLine("--- Початковий масив ---");
        PrintArray(linesArray);

        linesArray[0].AddString(" (додано!)");
        Console.WriteLine("\n--- Масив після зміни (до серіалізації) ---");
        PrintArray(linesArray);

        
        Console.WriteLine("\n--- 1. Бінарна серіалізація ---");
        string binaryFile = "data.bin";
        
        #pragma warning disable SYSLIB0011 
        
        using (FileStream fs = new FileStream(binaryFile, FileMode.Create))
        {
            BinaryFormatter binFormatter = new BinaryFormatter();
            binFormatter.Serialize(fs, linesArray);
            Console.WriteLine("Масив серіалізовано (бінарно) в " + binaryFile);
        }

        Line[] binDeserializedArray = null;
        using (FileStream fs = new FileStream(binaryFile, FileMode.Open))
        {
            BinaryFormatter binFormatter = new BinaryFormatter();
            binDeserializedArray = (Line[])binFormatter.Deserialize(fs);
            Console.WriteLine("Масив десеріалізовано (бінарно):");
        }
        PrintArray(binDeserializedArray);
        
        #pragma warning restore SYSLIB0011

        Console.WriteLine("\n--- 2. XML серіалізація ---");
        string xmlFile = "data.xml";
        XmlSerializer xmlSerializer = new XmlSerializer(typeof(Line[]));

        using (FileStream fs = new FileStream(xmlFile, FileMode.Create))
        {
            xmlSerializer.Serialize(fs, linesArray);
            Console.WriteLine("Масив серіалізовано (XML) в " + xmlFile);
        }

        Line[] xmlDeserializedArray = null;
        using (FileStream fs = new FileStream(xmlFile, FileMode.Open))
        {
            xmlDeserializedArray = (Line[])xmlSerializer.Deserialize(fs);
            Console.WriteLine("Масив десеріалізовано (XML):");
        }
        PrintArray(xmlDeserializedArray);

        Console.WriteLine("\n--- 3. JSON серіалізація ---");
        string jsonFile = "data.json";
        
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true }; 

        string jsonString = JsonSerializer.Serialize(linesArray, jsonOptions);
        File.WriteAllText(jsonFile, jsonString);
        Console.WriteLine("Масив серіалізовано (JSON) в " + jsonFile);

        jsonString = File.ReadAllText(jsonFile);
        Line[] jsonDeserializedArray = JsonSerializer.Deserialize<Line[]>(jsonString);
        Console.WriteLine("Масив десеріалізовано (JSON):");
        PrintArray(jsonDeserializedArray);

        Console.WriteLine("\n--- 4. Серіалізація Колекції (List<T>) ---");
        List<Line> linesList = new List<Line>
        {
            new Line("Елемент списку 1"),
            new Line("Елемент списку 2")
        };
        string jsonListFile = "data_list.json";

        string jsonListString = JsonSerializer.Serialize(linesList, jsonOptions);
        File.WriteAllText(jsonListFile, jsonListString);
        
        List<Line> jsonDeserializedList = JsonSerializer.Deserialize<List<Line>>(File.ReadAllText(jsonListFile));
        Console.WriteLine("Колекцію List<Line> десеріалізовано:");
        foreach (var item in jsonDeserializedList)
        {
            Console.WriteLine(item);
        }
        
        Console.WriteLine("\nПорівняння з масивом:");
        Console.WriteLine("Процес серіалізації/десеріалізації колекцій майже ідентичний до масивів.");

        Console.WriteLine("\n--- 5. Користувацька (власна) серіалізація ---");
        string customFile = "data.custom";

        using (FileStream fs = new FileStream(customFile, FileMode.Create))
        using (BinaryWriter bw = new BinaryWriter(fs, Encoding.UTF8))
        {
            bw.Write(linesArray.Length);
            foreach (var item in linesArray)
            {
                item.WriteTo(bw);
            }
            Console.WriteLine("Масив серіалізовано (користувацьки) в " + customFile);
        }

        Line[] customDeserializedArray = null;
        using (FileStream fs = new FileStream(customFile, FileMode.Open))
        using (BinaryReader br = new BinaryReader(fs, Encoding.UTF8))
        {
            int count = br.ReadInt32();
            customDeserializedArray = new Line[count];
            for (int i = 0; i < count; i++)
            {
                customDeserializedArray[i] = Line.ReadFrom(br);
            }
            Console.WriteLine("Масив десеріалізовано (користувацьки):");
        }
        PrintArray(customDeserializedArray);
    }

    public static void PrintArray(Line[] array)
    {
        if (array == null) return;
        foreach (var item in array)
        {
            Console.WriteLine($" > {item}");
        }
    }
}