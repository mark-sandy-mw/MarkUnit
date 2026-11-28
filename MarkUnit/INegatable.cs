namespace MarkUnit
{
    /// <summary>Stages that can negate the next condition with <c>Not()</c>.</summary>
    public interface INegatable<out T>
    {
        T Not();
    }
}
