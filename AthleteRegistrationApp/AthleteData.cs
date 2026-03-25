using System;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json.Serialization;

public enum Groups
{
    Master,
    Senior,
    Junior23,
    Junior19,
    Amateur,
    Female,
    Empty
}

public enum Arm
{
    Left,
    Right
}




public class Athlete
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public decimal Bodyweight { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Club { get; set; }
    public Groups Group { get; set; }
    public List<Arm> Arms { get; set; }
    public int Number { get; set; }





    public Athlete(
        string firstName,
        string lastName,
        decimal bodyWeight,
        DateTime dateOfBirth,
        string club,
        Groups group,
        List<Arm> arms
        
        )
    {
        // basic validation
        if(string.IsNullOrWhiteSpace( firstName ))
                throw new ArgumentException("First Name required");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last Name required");

        if (group == Groups.Empty)
            throw new ArgumentException("Group required");

        if (arms == null || arms.Count == 0)
            throw new ArgumentException("At least one arm required");

        FirstName = firstName;
        LastName = lastName;
        Bodyweight = bodyWeight;
        DateOfBirth = dateOfBirth;
        Club = club;

        Group = group;
        Arms = arms;



        
        
        


    }


    private string GetWeightCategory(decimal bodyweight, Groups group)
    {
        switch (group)
        {
            case Groups.Female:
                if (bodyweight < 50) return "-50";
                if (bodyweight < 60) return "-60";
                if (bodyweight < 70) return "-70";
                return "+70";

            case Groups.Amateur:
                if (bodyweight < 70) return "-70";
                if (bodyweight < 80) return "-80";
                if (bodyweight < 90) return "-90";
                return "+90";

            case Groups.Master:
            case Groups.Senior:
            case Groups.Junior23:
            case Groups.Junior19:
                if (bodyweight < 60) return "-60";
                if (bodyweight < 70) return "-70";
                if (bodyweight < 80) return "-80";
                if (bodyweight < 90) return "-90";
                if (bodyweight < 100) return "-100";
                if (bodyweight < 110) return "-110";
                return "+110";

            default:
                throw new ArgumentOutOfRangeException(nameof(group), "Unknown group");
        }
    }

    [JsonIgnore]
    public string FullName => $"{FirstName} {LastName}";

    [JsonIgnore]
    public string ArmsDisplay => string.Join(", ", Arms);

    [JsonIgnore]
    public string WeightCategory => GetWeightCategory(Bodyweight, Group);

    public override string ToString()
    {
        return $"{FullName} , ({WeightCategory}kg) , {Club} , {ArmsDisplay} , # {Number}";
    }
}
