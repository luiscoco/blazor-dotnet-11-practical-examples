namespace Example;
public sealed class SubmissionCounter
{
    private int count;
    public int Accepted => count;

    public void Add() => Interlocked.Increment(ref count);
}
