using SFML.Graphics;
using SFML.Window;
using SFML.System;

namespace SFMLBasics;

internal class Program
{
    static void Main(string[] args)
    {
        var settings = new ContextSettings(0, 0, 8);
        var window = new RenderWindow(new VideoMode(800, 600), "SFML", Styles.Resize | Styles.Close, settings);
        window.SetFramerateLimit(1);
        window.SetKeyRepeatEnabled(false);
        

        window.Closed += (sender, e) => window.Close();

        var clock = new Clock();
        var tr = new VertexArray(PrimitiveType.Triangles);
        tr.Append(new Vertex(new Vector2f(10f, 10f), Color.Red));
        tr.Append(new Vertex(new Vector2f(100f, 10f), Color.Blue));
        tr.Append(new Vertex(new Vector2f(100f, 100f), Color.Green));

        while (window.IsOpen)
        {
            var delta = clock.Restart().AsSeconds();
            //Console.WriteLine(delta);
            window.DispatchEvents();
            window.Clear();

            window.Draw(tr);

            window.Display();
        }

    }
}
