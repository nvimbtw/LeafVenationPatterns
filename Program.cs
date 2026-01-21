using System.Numerics;
using Raylib_cs;

class Node
{
    public int x;
    public int y;
    public int r = 2;
}

class VeinNode : Node
{
    public List<Auxin> influences = new List<Auxin>();

    public VeinNode(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public void Draw()
    {
        Raylib.DrawCircle(this.x, this.y, r, Color.White);
        Raylib.DrawCircle(this.x, this.y, r / 2, Color.DarkGray);
    }

    public Vector2 GrowthDirection()
    {
        Vector2 growthDirection = Vector2.Zero;
        Vector2 veinVector = new Vector2(this.x, this.y);

        foreach (var auxin in influences)
        {
            Vector2 auxVector = new Vector2(auxin.x, auxin.y);
            Vector2 toAuxin = auxVector - veinVector;

            float lengthSquared = toAuxin.LengthSquared();
            if (lengthSquared > 0.000001f) // Avoid division by zero
            {
                float length = MathF.Sqrt(lengthSquared);
                growthDirection += toAuxin / length;
            }
        }

        if (growthDirection.LengthSquared() > 0.000001f)
        {
            return Vector2.Normalize(growthDirection);
        }
        return Vector2.Zero;
    }
}

class Auxin : Node
{
    public Auxin(int scrWidth, int scrHeight)
    {
        var rand = new Random();
        this.x = rand.Next(0, scrWidth);
        this.y = rand.Next(0, scrHeight);
    }

    public void Draw()
    {
        Raylib.DrawCircle(this.x, this.y, r, Color.Green);
        Raylib.DrawCircle(this.x, this.y, r / 2, Color.DarkGreen);
    }

    public void DrawLine(VeinNode vein)
    {
        Raylib.DrawLine(this.x, this.y, vein.x, vein.y, Color.DarkGray);
    }
}

class LeafVenation
{
    static void Main(string[] args)
    {
        const int scrWidth = 1200;
        const int scrHeight = 700;

        List<VeinNode> veins = new List<VeinNode>();
        List<Auxin> auxins = new List<Auxin>();

        VeinNode starterVein = new VeinNode(scrWidth / 2, scrHeight * 2 / 3);
        veins.Add(starterVein);

        auxins.AddRange(AddAuxins(scrWidth, scrHeight, 1));

        Raylib.InitWindow(scrWidth, scrHeight, "");
        Raylib.SetTargetFPS(144);

        while (!Raylib.WindowShouldClose())
        {
            auxins.AddRange(AddAuxins(scrWidth, scrHeight, 10));
            veins.AddRange(Grow(veins));
            auxins = RemoveIntersecting(auxins, veins);
            Raylib.BeginDrawing();
            {
                Raylib.ClearBackground(Color.Black);
                PrintVeins(veins);
                PrintAuxins(auxins);
                DrawInfluences(auxins, veins);
            }
            Raylib.EndDrawing();
            Thread.Sleep(100);
        }
    }

    public static void PrintVeins(List<VeinNode> veins)
    {
        foreach (var vein in veins) vein.Draw();
    }

    public static void PrintAuxins(List<Auxin> auxins)
    {
        foreach (var auxin in auxins) auxin.Draw();
    }

    public static List<Auxin> AddAuxins(int scrWidth, int scrHeight, int AmountOfAuxins)
    {
        List<Auxin> auxins = new List<Auxin>();
        for (int i = 0; i < AmountOfAuxins; i++)
        {
            Auxin newAuxin = new Auxin(scrWidth, scrHeight);
            auxins.Add(newAuxin);
        }
        return auxins;
    }

    public static List<Auxin> RemoveIntersecting(List<Auxin> auxins, List<VeinNode> veins)
    {
        float killDistance = auxins[1].r * 20;
        List<Auxin> newAuxins = new List<Auxin>(auxins.Count);
        float killDistanceSquared = killDistance * killDistance;

        foreach (var auxin in auxins)
        {
            Vector2 auxVector = new Vector2(auxin.x, auxin.y);
            bool isFarFromAllVeins = true;
            foreach (var vein in veins)
            {
                Vector2 veinVector = new Vector2(vein.x, vein.y);
                float distanceSquared = Vector2.DistanceSquared(auxVector, veinVector);
                if (distanceSquared <= killDistanceSquared)
                {
                    isFarFromAllVeins = false;
                    break;
                }
            }
            if (isFarFromAllVeins)
            {
                newAuxins.Add(auxin);
            }
        }
        return newAuxins;
    }

    public static void DrawInfluences(List<Auxin> auxins, List<VeinNode> veins)
    {
        foreach (var vein in veins)
        {
            vein.influences.Clear();
        }

        foreach (var auxin in auxins)
        {
            VeinNode closest = ClosestVeinNode(auxin, veins);
            if (closest != null)
            {
                auxin.DrawLine(closest);
                closest.influences.Add(auxin);
            }
        }
    }

    public static VeinNode ClosestVeinNode(Auxin auxin, List<VeinNode> veins)
    {
        float shortestDistanceSquared = float.MaxValue;
        Vector2 auxVector = new Vector2(auxin.x, auxin.y);
        VeinNode closest = null;

        foreach (var vein in veins)
        {
            Vector2 veinVector = new Vector2(vein.x, vein.y);
            float distanceSquared = Vector2.DistanceSquared(auxVector, veinVector);

            if (distanceSquared < shortestDistanceSquared)
            {
                shortestDistanceSquared = distanceSquared;
                closest = vein;
            }
        }
        return closest;
    }

    public static List<VeinNode> Grow(List<VeinNode> veins)
    {
        List<VeinNode> newVeins = new List<VeinNode>(veins.Count);

        foreach (var vein in veins)
        {
            if (vein.influences.Count == 0) continue;

            Vector2 growthDirection = vein.GrowthDirection();
            Vector2 currPosition = new Vector2(vein.x, vein.y);

            Vector2 newVeinPosition = currPosition + growthDirection * vein.r * 2;
            VeinNode newVein = new VeinNode((int)newVeinPosition.X, (int)newVeinPosition.Y);
            newVeins.Add(newVein);
        }

        return newVeins;
    }
}
