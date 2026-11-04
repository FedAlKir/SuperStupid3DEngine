using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Polygon
    {
        Triangle[] triangles;

        Segment[] drawableSegments;

        public Polygon(Point3[] points)
        {
            triangles = new Triangle[points.Length - 2];
            drawableSegments = new Segment[7];
            drawableSegments[0] = new Segment(points[0], points[1]);
            drawableSegments[drawableSegments.Length - 1] = new Segment(points[0], points[points.Length - 1]);

            for (int i = 1; i < points.Length - 1; ++i)
            {
                triangles[i - 1] = new Triangle(points[0], points[i], points[i + 1]);
                drawableSegments[i] = new Segment(points[i], points[i + 1]);
            }
        }

        public void Draw(
            Point3 pos,
            Vector3 camVec,
            int Width,
            int Height,
            double windowScale,
            double hozAngleCos,
            double vertAngleCos,
            Graphics g
        )
        {
            foreach (Segment s in drawableSegments)
            {
                s.Draw(
                    Point3 pos,
                    Vector3 camVec,
                    int Width,
                    int Height,
                    double windowScale,
                    double hozAngleCos,
                    double vertAngleCos,
                    Graphics g
                );
            }
        }
    }
}
