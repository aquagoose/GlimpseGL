namespace GlimpseGL;

/// <summary>
/// The main graphics library class.
/// </summary>
public abstract class GL : IDisposable
{
    /// <summary>
    /// Gets if this graphics library is disposed.
    /// </summary>
    public abstract bool IsDisposed { get; protected set; }
    
    /// <summary>
    /// Dispose of the graphics library.
    /// </summary>
    public abstract void Dispose();
}