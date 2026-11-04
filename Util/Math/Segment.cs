using System;
using System.Drawing;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Segment
    {
        public Point3 p1;
        public Point3 p2;

        static Pen pen = new Pen(Color.Red);

        public Segment(Point3 p1, Point3 p2)
        {
            this.p1 = p1;
            this.p2 = p2;
        }

        void ProjectPoint(
            Point3 pos,
            Vector3 camVec,
            int Width,
            int Height,
            double windowScale,
            double hozAngleCos,
            double vertAngleCos,

            Point3 p,
            Point3 pn
        )
        {
            var pVec = p - pos;
            p.isCountable = Vector3.Cos(camVec, pVec) > 0;
            double lambda = camVec.SquareLength() / (pVec * camVec);

            if (!p.isCountable) lambda = camVec * (pos + camVec - p) / (camVec * (p - pn));
            if (p.isCountable) lambda = camVec.SquareLength() / (pVec * camVec);

            var vd = lambda * pVec - camVec;

            Vector3 vr = new Vector3(camVec.y, -camVec.x, 0);
            lambda = vr * vd / vr.SquareLength();

            Vector3 vdHosComponent = lambda * vr;
            Vector3 vdVertComponent = vd - vdHosComponent;

            p.xd = (lambda * vr).Length() * System.Math.Sign(lambda) * windowScale + Width / 2;
            p.yd = Height - ((vd - (lambda * vr)).Length() * System.Math.Sign(vd.z) * windowScale + Height / 2);
        }

        public void Draw(
            Point3 pos,
            Vector3 camVec,
            int Width,
            int Height,
            double windowScale,
            double hozAngleCos,
            double vertAngleCos,
            Graphics g,

            Point3 p,
            Point3 pn
        )
        {
            ProjectPoint(
                pos,
                camVec,
                Width,
                Height,
                windowScale,
                hozAngleCos,
                vertAngleCos,
                p1,
                p2
            );
            ProjectPoint(
                pos,
                camVec,
                Width,
                Height,
                windowScale,
                hozAngleCos,
                vertAngleCos,
                p2,
                p1
            );
            Point pp1 = p1.ToPoint();
            Point pp2 = p2.ToPoint();
            if ((!p1.isCountable && !p2.isCountable) || (pp1.X == pp2.X && pp1.Y == pp2.Y)) return;
            else if (p1.isCountable && !p2.isCountable)
            {

            }
            g.DrawLine(pen, pp1, pp2);
        }
    }
}
