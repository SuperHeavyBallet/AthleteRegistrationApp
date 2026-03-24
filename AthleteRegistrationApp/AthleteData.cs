using System;
using System.Security.Cryptography.X509Certificates;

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
	public string FirstName { get; }
    public string LastName { get; }
    public decimal Bodyweight { get; }
    public DateTime DateOfBirth { get; }
    public string Club { get; }

    public Groups Group { get; }
    public List<Arm> Arms { get; }

    public string WeightCategory { get; }

    public int Number { get; set;  }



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

        WeightCategory = GetWeightCategory(bodyWeight, group);

        
        
        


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

    public string FullName => $"{FirstName} {LastName}";

    public string ArmsDisplay => string.Join(", ", Arms);

    public override string ToString()
    {
        return $"{FullName} , ({WeightCategory}kg) , {Club} , {ArmsDisplay} , # {Number}";
    }
}
