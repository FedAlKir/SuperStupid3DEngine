using System;
using System.Drawing;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Segment
    {
        public Point3 p1;
        public Point3 p2;

        static Pen pen = new Pen(Color.White, 3);

        public Segment(Point3 p1, Point3 p2)
        {
            this.p1 = p1;
            this.p2 = p2;
        }

        public void Project(ProjectionData data)
        {
            p1.SetCountable(data.pos, data.camVec);
            p2.SetCountable(data.pos, data.camVec);

            if (!p1.isCountable && !p2.isCountable) return;

            p1.Project(data, p2);

            p2.Project(data, p1);
         }

        public void Draw(Graphics g)
        {
            if ((!p1.isCountable && !p2.isCountable) || (p1.ToPoint().X == p2.ToPoint().X && p1.ToPoint().Y == p2.ToPoint().Y)) return;

            try
            {
                g.DrawLine(pen, p1.ToPoint(), p2.ToPoint());
            }
            catch (OverflowException) { }
        }
    }
}
