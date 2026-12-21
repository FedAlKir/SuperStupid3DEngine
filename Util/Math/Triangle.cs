using System;
using System.Drawing;
using System.Linq;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Triangle
    {
        bool isCountable;

        Point3[] points;

        Segment[] segments;

        Pen pen;

        public Triangle(Point3 p1, Point3 p2, Point3 p3, Color color)
        {
            points = new Point3[3] { p1, p2, p3 };
            segments = new Segment[3]
            {
                new Segment(p1, p2),
                new Segment(p2, p3),
                new Segment(p1, p3)
            };
            pen = new Pen(color);
        }

        public void Project(ProjectionData data)
        {
            if (pen.Color == Color.Green)
            {
                int a = 0;
            }
            isCountable = false;
            foreach (Point3 p in points)
            {
                p.SetCountable(data);
                isCountable = isCountable || p.isCountable;
            }

            if (!isCountable) return;

            for (int i = 0; i < 3; ++i)
            {
                points[i].Project(data, points[(i + 1) % 3], points[(i + 2) % 3]);
            }
        }

        public void ProjectSegments(ProjectionData data)
        {
            isCountable = false;
            foreach (Point3 p in points)
            {
                p.SetCountable(data);
                isCountable = isCountable || p.isCountable;
            }

            if (!isCountable) return;

            foreach (Segment s in segments) {
                s.Project(data);
            }
        }

        public void Draw(Graphics g)
        {
            if (!isCountable) return;
            try
            {
                g.FillPolygon(pen.Brush, points.Select(p => p.ToPoint()).ToArray());
            }
            catch (OverflowException) { }
        }

        public void DrawSegments(Graphics g)
        {
            foreach (var s in segments) s.Draw(g);
        }
    }
}
