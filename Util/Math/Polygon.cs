using System.Drawing;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Polygon
    {
        Point3[] points;

        Triangle[] triangles;

        Segment[] drawableSegments;


        public Polygon(Point3[] points, Color color)
        {
            triangles = new Triangle[points.Length - 2];
            drawableSegments = new Segment[points.Length];
            drawableSegments[0] = new Segment(points[0], points[1]);
            drawableSegments[drawableSegments.Length - 1] = new Segment(points[0], points[points.Length - 1]);

            for (int i = 1; i < points.Length - 1; ++i)
            {
                triangles[i - 1] = new Triangle(points[0], points[i], points[i + 1], color);
                drawableSegments[i] = new Segment(points[i], points[i + 1]);
            }

            this.points = points;
        }

        public void Project(ProjectionData data)
        {
            foreach (Triangle t in triangles)
            {
                t.Project(data);
            }
        }

        public void ProjectSegments(ProjectionData data)
        {
            foreach (Segment s in drawableSegments)
            {
                s.Project(data);
            }
        }

        public void ProjectTrianglesSegments(ProjectionData data)
        {
            foreach (Triangle t in triangles)
            {
                t.ProjectSegments(data);
            }
        }

        public void Draw(Graphics g, ProjectionData data)
        {
            foreach (Triangle t in triangles)
            {
                t.Project(data);
                t.Draw(g);
                t.ProjectSegments(data);
                t.DrawSegments(g);
            }
        }

        public void DrawSegments(Graphics g)
        {
            foreach (Segment s in drawableSegments)
            {
                s.Draw(g);
            }
        }

        public void DrawTriangles(Graphics g)
        {
            foreach (Triangle t in triangles) t.DrawSegments(g);
        }

        public Point3 Average()
        {
            double x = 0, y = 0, z = 0;
            foreach (Point3 p in points)
            {
                x += p.x;
                y += p.y;
                z += p.z;
            }
            return (new Point3(x, y, z) / points.Length).ToPoint3();
        }
    }
}
