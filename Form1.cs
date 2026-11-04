using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using SuperStupid3DEngine.Util.Math;

namespace SuperStupid3DEngine
{
    public partial class Form1 : Form
    {

        const double ROTATION_QUANT = 0.001884954;
        const double VELOCITY = 500;
        double horisontalVisAngle;
        double hozAngleCos;
        double verticalVisAngle;
        double vertAngleCos;
        double camVecLength;
        Point3 windowCenter;
        Vector3 correction = new Vector3(8, 31, 0);
        double windowScale = 50;

        Point3 pos = new Point3(1000, 0, 0);
        double theta = Math.PI;
        double phi = 0;
        Vector3 camVec;

        Vector3 vel = new Vector3(0, 0, 0);
        Dictionary<Keys, bool> velComponents = new Dictionary<Keys, bool>()
        {
            { Keys.W, false },
            { Keys.A, false },
            { Keys.S, false },
            { Keys.D, false },
            { Keys.Space, false },
            { Keys.ShiftKey, false }
        };

        Point3[] points;

        Segment[] segments;

        Polygon[] polygons;

        Pen redPen = new Pen(Color.Red);

        Thread processThread;
        delegate void UpdateDataLabel();
        UpdateDataLabel updatePosLabelMethod;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Cursor.Hide();

            points = new Point3[]
            {
                new Point3(100, 100, 100),//A
                new Point3(100, -100, 100),//B
                new Point3(100, -100, -100),//C
                new Point3(100, 100, -100),//D

                new Point3(-100, 100, 100),//A1
                new Point3(-100, -100, 100),//B1
                new Point3(-100, -100, -100),//C1
                new Point3(-100, 100, -100)//D1
            };

            segments = new Segment[]
            {
                new Segment(points[0], points[1]),
                new Segment(points[1], points[2]),
                new Segment(points[2], points[3]),
                new Segment(points[3], points[0]),

                new Segment(points[4], points[5]),
                new Segment(points[5], points[6]),
                new Segment(points[6], points[7]),
                new Segment(points[7], points[4]),

                new Segment(points[0], points[4]),
                new Segment(points[1], points[5]),
                new Segment(points[2], points[6]),
                new Segment(points[3], points[7])
            };

            polygons = new Polygon[6]
            {
                new Polygon(new Point3[4] { points[0], points[1], points[2], points[3] }),
                new Polygon(new Point3[4] { points[4], points[5], points[6], points[7] }),

                new Polygon(new Point3[4] { points[0], points[4], points[7], points[3] }),
                new Polygon(new Point3[4] { points[1], points[5], points[6], points[2] }),

                new Polygon(new Point3[4] { points[0], points[4], points[5], points[1] }),
                new Polygon(new Point3[4] { points[2], points[6], points[7], points[3] }),
            };

            Paint += Render;

            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            windowCenter = new Point3(Width / 2, Height / 2, 0);

            horisontalVisAngle = Math.PI * 50 / 180;
            verticalVisAngle = Math.Atan(9 * Math.Tan(horisontalVisAngle) / 16);
            hozAngleCos = Math.Cos(horisontalVisAngle);
            vertAngleCos = Math.Cos(verticalVisAngle);

            camVecLength = 8 / Math.Tan(horisontalVisAngle);
            camVec = new Vector3(Math.Cos(theta), Math.Sin(theta), Math.Tan(phi)).Normalize() * camVecLength;

            updatePosLabelMethod = () =>
            {
                label1.Text = $"Pos: ({Math.Round(pos.x)}; {Math.Round(pos.y)}; {Math.Round(pos.z)})";
                label2.Text = $"Theta: {theta}";
                label3.Text = $"Phi: {phi}";
            };
            processThread = new Thread(ProcessLoop);
            processThread.Start();
        }

        void ProcessLoop()
        {
            long lastTime = 0, currTime = 0;

            Stopwatch timer = new Stopwatch();
            timer.Start();
            while (true)
            {
                currTime = timer.ElapsedTicks * 1_000_000 / Stopwatch.Frequency;
                if (vel.Length() != 0) pos += vel * (currTime - lastTime) * 0.000001;
                lastTime = currTime;

                Invoke(updatePosLabelMethod);

                Invalidate();
            }
        }

        void Render(object sender, PaintEventArgs e)
        {
            DrawSegments(e.Graphics);
        }

        void CalcPointsDisplayPos()
        {
            foreach (Point3 p in points)
            {
                var pVec = p - pos;
                p.isCountable = Vector3.Cos(camVec, pVec) > 0;
                double lambda = camVec.SquareLength() / (pVec * camVec);
                //if (!p.isCountable) lambda = (camVec * (pos + camVec - p)) / (camVec*);
                //if (p.isCountable) lambda = camVec.SquareLength() / (pVec * camVec);
                var vd = lambda * pVec - camVec;

                Vector3 vr = new Vector3(camVec.y, -camVec.x, 0);
                lambda = vr * vd / vr.SquareLength();

                Vector3 vdHosComponent = lambda * vr;
                Vector3 vdVertComponent = vd - vdHosComponent;

                p.xd = (lambda * vr).Length() * Math.Sign(lambda) * windowScale + Width / 2;
                p.yd = Height - ((vd - (lambda * vr)).Length() * Math.Sign(vd.z) * windowScale + Height / 2);
            }
        }

        void DrawPolygons(Graphics g)
        {
            foreach (Polygon p in polygons)
            {
                p.Draw(
                    pos,
                    camVec,
                    Width,
                    Height,
                    windowScale,
                    hozAngleCos,
                    vertAngleCos,
                    g
                );
            }
        }

        void DrawSegments(Graphics g)
        {
            Point p1;
            Point p2;
            foreach (Segment s in segments)
            {
                p1 = s.p1.ToPoint();
                p2 = s.p2.ToPoint();
                if ((!s.p1.isCountable && !s.p2.isCountable) || (p1.X == p2.X && p1.Y == p2.Y)) continue;
                g.DrawLine(redPen, p1, p2);

            }
        }

        void CalcEdgePoint(Point3 visiblePoint, Point3 notVisiblePoint)
        {

        }

        void UpdateVelVec()
        {
            vel = new Vector3(0, 0, 0);
            if (velComponents[Keys.W]) vel += new Vector3(camVec.x, camVec.y, 0).Normalize();
            if (velComponents[Keys.A]) vel += new Vector3(-camVec.y, camVec.x, 0).Normalize();
            if (velComponents[Keys.S]) vel -= new Vector3(camVec.x, camVec.y, 0).Normalize();
            if (velComponents[Keys.D]) vel -= new Vector3(-camVec.y, camVec.x, 0).Normalize();
            if (velComponents[Keys.Space]) vel += new Vector3(0, 0, 1);
            if (velComponents[Keys.ShiftKey]) vel -= new Vector3(0, 0, 1);
            vel = vel.Normalize() * VELOCITY;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            theta += (windowCenter.x - e.X) * ROTATION_QUANT;
            phi += (windowCenter.y - e.Y) * ROTATION_QUANT;
            if (phi >= Math.PI / 2 || phi <= -Math.PI / 2) phi -= (windowCenter.y - e.Y) * ROTATION_QUANT;

            camVec = new Vector3(Math.Cos(theta), Math.Sin(theta), Math.Tan(phi)).Normalize() * camVecLength;

            Cursor.Position = correction + windowCenter + Location;

            UpdateVelVec();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            if (!velComponents.ContainsKey(e.KeyCode) || velComponents[e.KeyCode]) return;
            velComponents[e.KeyCode] = true;
            UpdateVelVec();
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (!velComponents.ContainsKey(e.KeyCode)) return;
            velComponents[e.KeyCode] = false;
            UpdateVelVec();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            processThread.Abort();
        }

        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            Height = Width * 9 / 16;
            windowCenter = new Point3(Width / 2, Height / 2, 0);
            windowScale = Width / 16;
        }
    }
}
