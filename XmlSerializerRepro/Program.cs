using System.Xml.Serialization;

// this line crashes on .net10, but works on .net9
var xmlSerializer = new XmlSerializer(typeof(Customer));

Console.WriteLine("Please press any key to exit...");
Console.ReadKey();


public class Customer
{
    [XmlElement("PARTY_IDREF")]
    public PartyIdRef? PartyIdRef { get; set; }
}

public class PartyId
{
    public PartyId()
    {
        Value = null!;
    }

    public PartyId(string value, string? type)
    {
        Type = type;
        Value = value;
    }

    [XmlAttribute("type")]
    public string? Type { get; set; }

    [XmlText]
    public string Value { get; set; }
}

public class PartyIdRef : PartyIdRefBase<PartyIdRef>
{
    public PartyIdRef()
    {
        Value = null!;
    }

    public PartyIdRef(string value, string? type)
    {
        Type = type;
        Value = value;
    }

    [XmlAttribute("type")]
    public override string? Type { get; set; }

    [XmlText]
    public override string Value { get; set; }
}

public abstract class PartyIdRefBase<TConcrete> where TConcrete : PartyIdRefBase<TConcrete>
{
    public PartyIdRefBase()
    {
        Value = null!;
    }

    public PartyIdRefBase(string value, string? type)
    {
        Type = type;
        Value = value;
    }

    [XmlAttribute("type")]
    public virtual string? Type { get; set; }

    [XmlText]
    public virtual string Value { get; set; }
}
