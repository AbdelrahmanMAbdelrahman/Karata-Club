namespace KarataClub.Domain.People.Instructors;

internal class InstructorErrors
{
    internal static Error InvalidInstructorId= Error.Validation("InstructorErrors.InvalidInstructorId", "Invalid Instructor Id");

    public static Error InvalidQualifications = Error.Validation("InstructorErrors.InvalidQualifications", "Invalid Qualifications");
}
