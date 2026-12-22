global using SilkGL = Silk.NET.OpenGL.GL;
using System.Drawing;
using Silk.NET.OpenGL;

namespace GlimpseGL.GL33;

public class GL33Backend : Backend
{
    private readonly SilkGL _gl;
    private readonly Action<int> _presentFunc;
    
    public GL33Backend(Func<string, nint> getProcAddressFunc, Action<int> presentFunc)
    {
        _gl = SilkGL.GetApi(getProcAddressFunc);
        _presentFunc = presentFunc;
    }
    
    public override void BeginRendering(float r, float g, float b, float a)
    {
        _gl.ClearColor(r, g, b, a);
        _gl.Clear(ClearBufferMask.ColorBufferBit);
    }
    
    public override void EndRendering() { }
    
    public override void Present(int swapInterval)
    {
        _presentFunc(swapInterval);
    }

    public override void Dispose()
    {
        _gl.Dispose();
    }
}