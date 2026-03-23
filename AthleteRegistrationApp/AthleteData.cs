using System;

public enum Group
{
    Master,
    Senior,
    Junior23,
    Junior19,
    Amateur,
    Female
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

    public List<Group> Groups { get; }
    public List<Arm> Arms { get; }

    public Athlete(
        string firstName,
        string lastName,
        decimal bodyWeight,
        DateTime dateOfBirth,
        string club,
        List<Group> groups,
        List<Arm> arms
        )
    {
        // basic validation
        if(string.IsNullOrWhiteSpace( firstName ))
                throw new ArgumentException("First Name required");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last Name required");

        if (groups == null || groups.Count == 0)
            throw new ArgumentException("At least one group required");

        if (arms == null || arms.Count == 0)
            throw new ArgumentException("At least one arm required");

        FirstName = firstName;
        LastName = lastName;
        Bodyweight = bodyWeight;
        DateOfBirth = dateOfBirth;
        Club = club;

        Groups = groups;
        Arms = arms;

    }

    public string FullName => $"{FirstName} {LastName}";

    public override string ToString()
    {
        return $"{FullName} , ({Bodyweight}kg) , {Club}";
    }
}
