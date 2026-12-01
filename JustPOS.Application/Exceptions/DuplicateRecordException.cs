namespace JustPOS.Application.Exceptions
{
    // Thrown when a save breaks a unique index
    public class DuplicateRecordException(Exception inner)
        : Exception("A record with the same unique value already exists.", inner);
}