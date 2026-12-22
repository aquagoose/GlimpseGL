#!/usr/bin/env dotnet
#:package piko.SDL3@0.0.6.1
#:project ../src/GlimpseGL/GlimpseGL.csproj
#:project ../src/GlimpseGL.GL33/GlimpseGL.GL33.csproj

using System.Drawing;
using GlimpseGL;
using GlimpseGL.GL33;
using piko.SDL3;

if (!SDL.Init(SDL.InitFlags.Video))
    throw new Exception($"Failed to initialize SDL: {SDL.GetError()}");

SDL.GLSetAttribute(SDL.GLAttr.ContextMajorVersion, 3);
SDL.GLSetAttribute(SDL.GLAttr.ContextMinorVersion, 3);
SDL.GLSetAttribute(SDL.GLAttr.ContextProfileMask, (int) SDL.GLProfile.Core);

SDL.Window window = SDL.CreateWindow("GlimpseGL - Clear and Presentation tests", 800, 600, SDL.WindowFlags.Opengl);
if (window.IsNull)
    throw new Exception($"Failed to create window: {SDL.GetError()}");

SDL.GLContextState context = SDL.GLCreateContext(window);
if (context.IsNull)
    throw new Exception($"Failed to create GL context: {SDL.GetError()}");
    
if (!SDL.GLMakeCurrent(window, context))
    throw new Exception($"Failed to make current: {SDL.GetError()}");
    
GL gl = new GL(new GL33Backend(SDL.GLGetProcAddress, interval =>
{
    SDL.GLSetSwapInterval(interval);
    SDL.GLSwapWindow(window);
}));

bool running = true;
while (running)
{
    while (SDL.PollEvent(out SDL.Event sdlEvent))
    {
        switch ((SDL.EventType) sdlEvent.Type)
        {
            case SDL.EventType.Quit:
                running = false;
                break;
        }
    }
    
    gl.Clear(Color.CornflowerBlue);
    gl.Present();
}

gl.Dispose();
SDL.GLDestroyContext(context);
SDL.DestroyWindow(window);
SDL.Quit();