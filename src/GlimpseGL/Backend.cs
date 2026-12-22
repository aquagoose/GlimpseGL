using System.Drawing;

namespace GlimpseGL;

/// <summary>
/// The low-level graphics backend implementation.
/// </summary>
public abstract class Backend : IDisposable
{
    public abstract void BeginRendering(float r, float g, float b, float a);

    public abstract void EndRendering();

    public abstract void Present(int swapInterval);
    
    /// <summary>
    /// Dispose of the <see cref="Backend"/>.
    /// </summary>
    public abstract void Dispose();
}