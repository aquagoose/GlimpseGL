global using SilkGL = Silk.NET.OpenGL.GL;
using System.Drawing;
using Silk.NET.OpenGL;

namespace GlimpseGL.GL33;

public class GL33Renderer : GL
{
    public override bool IsDisposed { get; protected set; }
    
    private readonly SilkGL _gl;
    private readonly Action<int> _presentFunc;
    
    public GL33Renderer(Func<string, nint> getProcAddressFunc, Action<int> presentFunc)
    {
        _gl = SilkGL.GetApi(getProcAddressFunc);
        _presentFunc = presentFunc;
    }

    public override void Clear(Color color)
    {
        _gl.ClearColor(color);
        _gl.Clear(ClearBufferMask.ColorBufferBit);
    }
    
    public override void Present()
    {
        _presentFunc(1);
    }

    public override void Dispose()
    {
        _gl.Dispose();
    }
}