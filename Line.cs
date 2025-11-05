using System;
using System.IO;

[Serializable]
public class Line
{
    public string Value { get; set; }
    
    public int Length { get; set; }

    public Line()
    {
        Value = string.Empty;
        Length = 0;
    }

    public Line(string value)
    {
        Value = value;
        Length = value.Length;
    }

    public bool SearchChar(char c)
    {
        return Value.Contains(c);
    }

    public void Reverse()
    {
        char[] charArray = Value.ToCharArray();
        Array.Reverse(charArray);
        Value = new string(charArray);
    }

    public void AddString(string s)
    {
        Value += s;
        Length = Value.Length; 
    }

    public void WriteTo(BinaryWriter bw)
    {
        bw.Write(Value ?? string.Empty);
        bw.Write(Length);
    }

    public static Line ReadFrom(BinaryReader br)
    {
        string val = br.ReadString();
        int len = br.ReadInt32();
        var line = new Line(val) { Length = len };
        return line;
    }

    public override string ToString()
    {
        return $"Значення: \"{Value}\", Довжина: {Length}";
    }
}