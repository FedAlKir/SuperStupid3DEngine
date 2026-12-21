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
        double critAngleCos;
        double camVecLength;
        Point3 windowCenter;
        Vector3 correction = new Vector3(8, 31, 0);
        double windowScale = 100;
        Vector3 screenFormat = new Vector3(16, 9, 0);

        Point3 pos = new Point3(/*1000, 0, 0*/104, 202, 0);
        double theta = /*Math.PI*/3.1057785;
        double phi = /*0*/-0.152681;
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

        List<Polygon> polygons;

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
                new Point3(100, 100, 100),  //A
                new Point3(100, -100, 100), //B
                new Point3(100, -100, -100),//C
                new Point3(100, 100, -100), //D

                new Point3(-100, 100, 100), //A1
                new Point3(-100, -100, 100),//B1
                new Point3(-100, -100, -100),//C1
                new Point3(-100, 100, -100) //D1
            };

            polygons = new List<Polygon>
            {
                new Polygon(new Point3[4] { points[0], points[1], points[2], points[3] }, Color.Red),
                new Polygon(new Point3[4] { points[4], points[5], points[6], points[7] }, Color.Red),

                new Polygon(new Point3[4] { points[0], points[4], points[7], points[3] }, Color.Green),
                new Polygon(new Point3[4] { points[1], points[5], points[6], points[2] }, Color.Green),

                new Polygon(new Point3[4] { points[0], points[4], points[5], points[1] }, Color.Blue),
                new Polygon(new Point3[4] { points[2], points[6], points[7], points[3] }, Color.Blue),
            };

            Paint += Render;

            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            windowCenter = new Point3(Width / 2, Height / 2, 0);

            camVecLength = screenFormat.x / 2 / Math.Tan(Math.PI * 50 / 180);
            camVec = new Vector3(Math.Cos(theta), Math.Sin(theta), Math.Tan(phi)).Normalize() * camVecLength;

            critAngleCos = Math.Cos(Math.PI * 89 / 180);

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
            e.Graphics.Clear(Color.Black);
            polygons.Sort((p1, p2) =>
            {
                if ((pos - p1.Average()).Length() == (pos - p2.Average()).Length()) return 0;
                return 1 / (pos - p1.Average()).Length() > 1 / (pos - p2.Average()).Length() ? 1 : -1;
            });
            DrawPolygons(e.Graphics);
        }

        void ProjectPolygons()
        {
            foreach (Polygon p in polygons)
            {
                p.Project(new Util.ProjectionData()
                    {
                        Width = Width,
                        Height = Height,
                        pos = pos,
                        camVec = camVec,
                        windowScale = windowScale,
                        critAngleCos = critAngleCos
                    }
                );
            }
        }

        void DrawPolygons(Graphics g)
        {
            foreach (Polygon p in polygons)
            {
                p.Draw(g, new Util.ProjectionData()
                {
                    Width = Width,
                    Height = Height,
                    pos = pos,
                    camVec = camVec,
                    windowScale = windowScale,
                    critAngleCos = critAngleCos
                });
            }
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
