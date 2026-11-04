using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Triangle
    {
        Point3[] points;

        public Point dp1 { get => points[0].ToPoint(); }
        public Point dp2 { get => points[1].ToPoint(); }
        public Point dp3 { get => points[2].ToPoint(); }

        public Triangle(Point3 p1, Point3 p2, Point3 p3)
        {
            points = new Point3[3] { p1, p2, p3 };
        }

        public void ProjectPoints(
            Point3 pos,
            Vector3 camVec,
            int Width,
            int Height,
            double windowScale,
            double hozAngleCos,
            double vertAngleCos
        )
        {
            foreach (Point3 p in points)
            {
                var pVec = p - pos;
                double lambda1 = camVec.SquareLength() / (pVec * camVec);
                var vd = lambda1 * pVec - camVec;

                Vector3 vr = new Vector3(camVec.y, -camVec.x, 0);
                double lambda2 = vr * vd / vr.SquareLength();

                Vector3 vdHosComponent = lambda2 * vr;
                Vector3 vdVertComponent = vd - vdHosComponent;

                p.isCountable = Vector3.Cos(camVec, pVec) > 0;

                p.xd = (lambda2 * vr).Length() * System.Math.Sign(lambda2) * windowScale + Width / 2;
                p.yd = Height - ((vd - (lambda2 * vr)).Length() * System.Math.Sign(vd.z) * windowScale + Height / 2);
            }
        }

        public void Draw() { }
    }
}
