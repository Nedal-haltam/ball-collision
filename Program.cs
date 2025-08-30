using Raylib_cs;
using System.Drawing;
using System.Numerics;
using Color = Raylib_cs.Color;

namespace ball_collision
{
    internal class Program
    {
        static readonly Random random = new();
        static readonly List<Cell> moving = [];
        static readonly List<Cell> stationary = [];
        static int w, h;
        static Color GetRandomColor() => new(random.Next(256), random.Next(256), random.Next(256));
        struct Cell(Vector2 position, Vector2 velocity, float r, Color c)
        {
            public Vector2 center = position;
            public Vector2 velocity = velocity;
            public Color color = c;
            public float radius = r;
        }
        static void Render()
        {
            for (int i = 0; i < moving.Count; i++)
            {
                Raylib.DrawCircleV(moving[i].center, moving[i].radius, moving[i].color);
            }
            for (int i = 0; i < stationary.Count; i++)
            {
                Raylib.DrawCircleV(stationary[i].center, stationary[i].radius, stationary[i].color);
            }
        }
        static void StationaryBehaviour(ref Cell c1)
        {
            for (int i = 0; i < stationary.Count; i++)
            {
                Cell c2 = stationary[i];
                float dist = Vector2.Distance(c1.center, c2.center);
                float minDist = c1.radius + c2.radius;

                if (dist < minDist)
                {
                    // Simple elastic collision response: swap velocities
                    (c2.velocity, c1.velocity) = (c1.velocity, c2.velocity);

                    // Optional: separate overlapping circles
                    Vector2 normal = Vector2.Normalize(c1.center - c2.center);
                    float overlap = 0.5f * (minDist - dist + 1); // Add 1 pixel cushion
                    c1.center += normal * overlap;
                    c2.center -= normal * overlap;
                    c1.color = GetRandomColor();
                    c2.color = GetRandomColor();
                }
            }
        }
        static void BoundariesBehaviour(ref Cell c)
        {
            if (false)
            {
                if (c.center.X - c.radius <= 0)
                {
                    c.center.X = w - c.radius;
                    c.velocity.Y *= -1;
                }
                else if (c.center.X + c.radius >= w)
                {
                    c.center.X = c.radius;
                    c.velocity.Y *= -1;
                }
                if (c.center.Y - c.radius <= 0)
                {
                    c.center.Y = h - c.radius;
                    c.velocity.X *= -1;
                }
                else if (c.center.Y + c.radius >= h)
                {
                    c.center.Y = c.radius;
                    c.velocity.X *= -1;
                }
            }
            else
            {
                bool dirx = c.center.X - c.radius <= 0 || c.center.X + c.radius >= w;
                bool diry = c.center.Y - c.radius <= 0 || c.center.Y + c.radius >= h;
                if (dirx)
                {
                    c.velocity.X *= -1;
                    c.center.X = Math.Clamp(c.center.X, c.radius, w - c.radius);
                    c.color = GetRandomColor();
                }
                if (diry)
                {
                    c.velocity.Y *= -1;
                    c.center.Y = Math.Clamp(c.center.Y, c.radius, h - c.radius);
                    c.color = GetRandomColor();
                }
            }
        }
        static void Update()
        {
            float dt = Raylib.GetFrameTime();
            for (int i = 0; i < moving.Count; i++)
            {
                Cell c1 = moving[i];
                for (int j = i + 1; j < moving.Count; j++) // Avoid redundant checks
                {
                    Cell c2 = moving[j];
                    float dist = Vector2.Distance(c1.center, c2.center);
                    float minDist = c1.radius + c2.radius;

                    if (dist < minDist)
                    {
                        // Simple elastic collision response: swap velocities
                        (c2.velocity, c1.velocity) = (c1.velocity, c2.velocity);

                        // Optional: separate overlapping circles
                        Vector2 normal = Vector2.Normalize(c1.center - c2.center);
                        float overlap = 0.5f * (minDist - dist + 1); // Add 1 pixel cushion
                        c1.center += normal * overlap;
                        c2.center -= normal * overlap;
                        c1.color = GetRandomColor();
                        c2.color = GetRandomColor();
                        moving[j] = c2;
                    }
                }
                BoundariesBehaviour(ref c1);
                StationaryBehaviour(ref c1);
                moving[i] = c1;
            }
            for (int i = 0; i < moving.Count; i++)
            {
                Cell c = moving[i];
                c.center.X += c.velocity.X * dt;
                c.center.Y += c.velocity.Y * dt;
                moving[i] = c;
            }
        }
        static Cell GetNewCell(float x, float y)
        {
            Vector2 pos = new(x, y);
            float r = 12.0f + 5.0f * random.NextSingle();
            Color c = GetRandomColor();
            float vx = 100.0f + 100.0f * random.NextSingle();
            float vy = 100.0f + 100.0f * random.NextSingle();
            vx = random.NextSingle() > 0.5f ? -vx : vx;
            vy = random.NextSingle() > 0.5f ? -vy : vy;
            return new(pos, new(vx, vy), r, c);
        }
        static Cell GetNewCellV(Vector2 v) => GetNewCell(v.X, v.Y);
        static void Init(int n = 30)
        {
            for (int i = 0; i < n; i++)
            {
                moving.Add(GetNewCell(random.Next(Raylib.GetScreenWidth()), random.Next(Raylib.GetScreenHeight())));
            }
        }
        static void Gui()
        {
            Raylib.SetConfigFlags(ConfigFlags.AlwaysRunWindow | ConfigFlags.ResizableWindow);
            Raylib.SetTargetFPS(60);
            Raylib.InitWindow(800, 600, "Balls");
            Init();
            bool WillUpdate = true;
            while (!Raylib.WindowShouldClose())
            {
                w = Raylib.GetScreenWidth();
                h = Raylib.GetScreenHeight();
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);
                if (Raylib.IsKeyPressed(KeyboardKey.R))
                {
                    moving.Clear();
                    stationary.Clear();
                    Init();
                }
                if (Raylib.IsKeyPressed(KeyboardKey.Space))
                {
                    WillUpdate = !WillUpdate;
                }
                if (Raylib.IsMouseButtonReleased(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), new(0, 0, w, h)))
                {
                    moving.Add(GetNewCellV(Raylib.GetMousePosition()));
                }
                if (Raylib.IsMouseButtonReleased(MouseButton.Right) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), new(0, 0, w, h)))
                {
                    stationary.Add(GetNewCellV(Raylib.GetMousePosition()));
                }

                if (WillUpdate)
                {
                    Update();
                }
                Render();

                Raylib.DrawFPS(0, 0);
                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();

        }
        static void Main()
        {
            Gui();
        }
    }
}
