using System.Drawing;

namespace GlimpseGL;

/// <summary>
/// The main graphics library class, containing high level drawing functions.
/// </summary>
public sealed class GL : IDisposable
{
    /// <summary>
    /// Gets if this graphics library is disposed.
    /// </summary>
    public bool IsDisposed { get; private set; }

    private bool _isRendering;

    public readonly Backend Backend;

    public GL(Backend backend)
    {
        Backend = backend;
        _isRendering = false;
    }

    public void Clear(Color color)
    {
        if (_isRendering)
        {
            Backend.EndRendering();
            _isRendering = false; // don't really need to set this value. but i'm gonna do it anyway
        }

        float r = color.R / (float) byte.MaxValue;
        float g = color.G / (float) byte.MaxValue;
        float b = color.B / (float) byte.MaxValue;
        float a = color.A / (float) byte.MaxValue;
        
        Backend.BeginRendering(r, g, b, a);
        _isRendering = true;
    }

    public void Present()
    {
        if (_isRendering)
        {
            Backend.EndRendering();
            _isRendering = false;
        }
        
        Backend.Present(1);
    }

    /// <summary>
    /// Dispose of the graphics library.
    /// </summary>
    public void Dispose()
    {
        if (IsDisposed)
            return;
        IsDisposed = true;
        
        Backend.Dispose();
    }
}