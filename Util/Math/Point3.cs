using System.ComponentModel.Design.Serialization;
using System.Drawing;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Point3 : Vector3
    {
        public double xd;
        public double yd;
        public bool isCountable { get; private set; } = true;
        public Point3(double x, double y, double z) : base(x, y, z) { }

        public void SetCountable(ProjectionData data) => isCountable = Cos(data.camVec, this - data.pos) >= data.critAngleCos;

        double Pow(double x, double y = 2) => System.Math.Pow(x, y);
        double Pow(Vector3 v) => v.SquareLength();
        double Sqrt(double x) => System.Math.Sqrt(x);
        double Max(double a, double b) => a > b ? a : b;

        double? CalcLambda(ProjectionData data, Point3 pn)
        {
            Vector3 v1 = pn - data.pos, v2 = this - pn, v = data.camVec.Normalize();
            double cac = data.critAngleCos;

            bool IsValid(double root)
            {
                if (double.IsInfinity(root) || double.IsNaN(root) || root < 0 || root > 1) return false;

                return v * (v1 + v2 * root) > 0;
            }

            double a = Pow(cac) * Pow(v2) - Pow(v * v2);
            double b = 2 * (Pow(cac) * (v1 * v2) - (v * v1) * (v * v2));
            double c = Pow(cac) * Pow(v1) - Pow(v * v1);

            const double EPS = 1e-10;

            if (System.Math.Abs(a) < EPS)
            {
                if (System.Math.Abs(b) < EPS)
                {
                    return null;
                }

                double root = -c / b;

                if (IsValid(root)) return root;
                return null;
            }

            double D = Pow(b) - 4 * a * c;

            if (D < 0)
            {
                return null;
            }

            double root1 = (-b + Sqrt(D)) / (2 * a), root2 = (-b - Sqrt(D)) / (2 * a);

            if (IsValid(root1) && IsValid(root2)) return Max(root1, root2);
            if (IsValid(root1)) return root1;
            if (IsValid(root2)) return root2;
            return null;
        }

        Point3 LinePlaneIntersection(Point3 c, Vector3 v1, Vector3 v2, Point3 p, Vector3 d)
        {
            Vector3 v = new Vector3(
                v1.y * v2.z - v2.y * v1.z,
                v2.x * v1.z - v1.x * v2.z,
                v1.x * v2.y - v2.x * v1.y
            );

            double lambda = (c - p) * v / (d * v);

            return p + lambda * d;
        }

        public void Project0(ProjectionData data, Point3 pn = null)
        {
            double y1 = Sqrt(Pow(data.camVec.x) / (Pow(data.camVec.x) + Pow(data.camVec.y)));
            Vector3 xdv = new Vector3(
                -data.camVec.y * y1 / data.camVec.x,
                y1,
                0
            );
            double z2 = Sqrt(Pow(data.camVec.x * xdv.y - data.camVec.y * xdv.x) / (Pow(xdv.y * data.camVec.z) + Pow(xdv.x * data.camVec.z) + Pow(data.camVec.x * xdv.y - data.camVec.y * xdv.x)));
            Vector3 ydv = new Vector3(
                -data.camVec.z * xdv.y * z2 / (data.camVec.x * xdv.y - data.camVec.y * xdv.x),
                data.camVec.z * xdv.x * z2 / (data.camVec.x * xdv.y - data.camVec.y * xdv.x),
                z2
            );

            Vector3 dirVec = isCountable ? this - data.pos : this - pn;

            var vd = LinePlaneIntersection(data.pos + data.camVec, xdv, ydv, this, dirVec) - data.pos - data.camVec;

            Vector3 vr = new Vector3(data.camVec.y, -data.camVec.x, 0);
            double lambda = vr * vd / vr.SquareLength();

            xd = (lambda * vr).Length() * System.Math.Sign(lambda) * data.windowScale + data.Width / 2;
            yd = data.Height - ((vd - (lambda * vr)).Length() * System.Math.Sign(vd.z) * data.windowScale + data.Height / 2);
        }

        public void Project(ProjectionData data, Point3 pn = null)
        {
            var pVec = isCountable ?
                this - data.pos :
                //pn + (data.critAngleCos - data.camVec * (pn - data.pos)) / ((this - pn) * data.camVec) * (this - pn) - data.pos;
                pn + CalcLambda(data, pn).Value * (this - pn) - data.pos;   

            double lambda = data.camVec.SquareLength() / (pVec * data.camVec);

            var vd = lambda * pVec - data.camVec;

            Vector3 vr = new Vector3(data.camVec.y, -data.camVec.x, 0);
            lambda = vr * vd / vr.SquareLength();

            xd = (lambda * vr).Length() * System.Math.Sign(lambda) * data.windowScale + data.Width / 2;
            yd = data.Height - ((vd - (lambda * vr)).Length() * System.Math.Sign(vd.z) * data.windowScale + data.Height / 2);
        }

        public void Project(ProjectionData data, Point3 pn1, Point3 pn2)
        {
            if (isCountable)
            {
                Project(data);
            }
            else if (pn1.isCountable && pn2.isCountable)
            {
                pn1.Project(data);
                pn2.Project(data);

                Project(data, pn1);
                Point3 pp1 = new Point3(xd, yd, 0);
                Project(data, pn2);
                Point3 pp2 = new Point3(xd, yd, 0);

                Vector3 v1 = pp1 - new Point3(pn1.xd, pn1.yd, 0);
                Vector3 v2 = pp2 - new Point3(pn2.xd, pn2.yd, 0);

                //Point3 res = pp1 + v1 * ((pp1.x - pp2.x) * v2.y - (pp1.y - pp2.y) * v2.x) / (v1.y * v2.x - v1.x * v2.y);
                Point3 res = pp1 + v1 * ((pp2.x - pp1.x) * v2.y - (pp2.y - pp1.y) * v2.x) / (v1.x * v2.y - v1.y * v2.x);

                xd = res.x;
                yd = res.y;
            }
            else
            {
                Point3 pn = pn1.isCountable ? pn1 : pn2;
                pn.Project(data);

                Project(data, pn);
                Point3 pp = new Point3(xd, yd, 0), ppn = new Point3(pn.xd, pn.yd, 0);
                double lambda = CalcLambda(data, pn).Value;

                pp = ppn + (pp - ppn) / lambda;

                xd = pp.x;
                yd = pp.y;
            }
        }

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

        public static bool operator ==(Point3 p1, Point3 p2)
        {
            return p1.x == p2.x && p1.y == p2.y && p1.z == p2.z;
        }

        public static bool operator !=(Point3 p1, Point3 p2)
        {
            return !(p1 == p2);
        }

        public Point ToPoint()
        {
            return new Point((int)xd, (int)yd);
        }
    }
}
