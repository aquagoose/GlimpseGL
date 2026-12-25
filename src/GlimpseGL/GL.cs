using System.Drawing;

namespace GlimpseGL;

/// <summary>
/// The main graphics library class, containing high level drawing functions.
/// </summary>
public abstract class GL : IDisposable
{
    /// <summary>
    /// Gets if this graphics library is disposed.
    /// </summary>
    public abstract bool IsDisposed { get; protected set; }

    public abstract void Clear(Color color);

    public abstract void Present();

    /// <summary>
    /// Dispose of the graphics library.
    /// </summary>
    public abstract void Dispose();
}