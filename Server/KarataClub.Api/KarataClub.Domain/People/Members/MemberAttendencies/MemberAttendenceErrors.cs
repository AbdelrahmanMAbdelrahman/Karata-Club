


namespace KarataClub.Domain.People.Members.MemberAttendencies
{
    internal static class MemberAttendenceErrors
    {
        internal static Result<MemberAttendence> InvalidAttendenceId(Guid attendenceId)
        => Error.Validation("MemberAttendenceErrors.InvalidAttendenceId", $"Invalid Attendence Id{attendenceId}");

        internal static Result<MemberAttendence> InvalidMemberId(Guid memberId)
        => Error.Validation("MemberAttendenceErrors.InvalidSessionId", $"Invalid Attendence Id{memberId}");

        internal static Result<MemberAttendence> InvalidSessionId(Guid sessionId)
       => Error.Validation("MemberAttendenceErrors.InvalidSessionId", "Invalid Session Id");
    }
}
