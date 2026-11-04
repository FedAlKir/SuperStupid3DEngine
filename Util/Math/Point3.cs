using System.Drawing;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Point3 : Vector3
    {
        public double xd;
        public double yd;
        public bool isCountable = true;
        public Point3(double x, double y, double z) : base(x, y, z) { }

        public static Vector3 operator -(Point3 p1, Point3 p2)
        {
            return new Vector3(p1.x - p2.x, p1.y - p2.y, p1.z - p2.z);
        }

        public static Point3 operator +(Point3 p, Vector3 v)
        {
            return new Point3(p.x + v.x, p.y + v.y, p.z + v.z);
        }

        public static Vector3 operator -(Point3 p, Vector3 v)
        {
            return p + (v * -1);
        }

        public Point ToPoint()
        {
            return new Point((int)xd, (int)yd);
        }
    }
}
