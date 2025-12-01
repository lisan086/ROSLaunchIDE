using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NodeEditor
{
    /// <summary>
    /// NodeLine.xaml 的交互逻辑
    /// </summary>
    public partial class NodeLine : UserControl
    {
        Path path1=new Path();
        private BezierSegment bzs= new BezierSegment();

        #region 事件
        public delegate void NodeLineMouseDownHanlder(NodeLine line);
        public event NodeLineMouseDownHanlder NodeLineMouseDown;
        #endregion

        #region 属性
        public double LineWidth
        {
            set
            {
                path1.StrokeThickness = value;
            }
            get
            {
                return path1.StrokeThickness;
            }

        }

        Brush mLineBrush;
        public Brush LineBrush
        {
            get
            {
                return mLineBrush;
            }
            set
            {
                mLineBrush = value;
                path1.Stroke = value;
                this.ELEndPoint.Fill = value;
                this.ELStartPoint.Fill = value;
            }
        }

        //public Brush PointBrush
        //{
        //    set
        //    {
        //        ELStartPoint.Fill = value;
        //        ELEndPoint.Fill = value;
        //    }
        //    get
        //    {
        //        return ELStartPoint.Fill;
        //    }
        //}

        public double X1
        {
            get
            {
                double x1;
                x1= Canvas.GetLeft(this);
                return x1;
            }
        }

        public double Y1
        {
            get
            {
                double y1;
                y1= Canvas.GetTop(this);
                return y1;
            }
        }

        public double X2
        {
            get
            {
                double ret;
                ret = (X1 + this.Width * this.RenderTransform.Value.M11);
                return ret;
            }
        }

        public double Y2
        {
            get
            {
                double ret;
                ret = (Y1 + this.Height * this.RenderTransform.Value.M22);
                return ret;
            }
        }
        #endregion

        public NodeLine()
        {
            InitializeComponent();
            //初始化贝塞尔曲线
            bzs.IsStroked = true;
            //初始化线条
            LineBrush = Brushes.Green;
            LineWidth = 3;
            this.grid.Children.Add(path1);
            //path1.MouseEnter += Path1_MouseEnter;
            //path1.MouseLeave += Path1_MouseLeave;
            SolidColorBrush solidColorBrush = new SolidColorBrush();

            solidColorBrush.Color = Color.FromArgb(0xFF, 255, 0x00, 0x00);
            this.path1.Stroke = solidColorBrush;
            this.ELEndPoint.Fill = solidColorBrush;
            this.ELStartPoint.Fill = solidColorBrush;

        }

        private void Path1_MouseLeave(object sender, MouseEventArgs e)
        {
            //this.LineBrush = Brushes.Green;
        }

        private void Path1_MouseEnter(object sender, MouseEventArgs e)
        {
            //this.LineBrush = Brushes.Red;
        }

        public void SetLinePoint(Point p1, Point p2)
        {
            SetLinePoint(p1.X,p1.Y,p2.X,p2.Y);
        }

        public void SetLinePoint(double x1,double y1,double x2,double y2)
        {
            double mWidth, mHeight;

            mWidth = (x2 - x1);
            mHeight = (y2 - y1);

            MatrixTransform matrixTransform = new MatrixTransform();
            Matrix matrix;
            matrix = this.RenderTransform.Value;

            if (mWidth >= 0)
            {
                matrix.M11 = 1;
            }
            else
            {
                matrix.M11 = -1;
            }

            if (mHeight >= 0)
            {
                matrix.M22 = 1;
            }
            else
            {
                matrix.M22 = -1;
            }
            
            matrixTransform.Matrix = matrix;
            this.RenderTransform = matrixTransform;

            Canvas.SetLeft(this, x1);
            Canvas.SetTop(this, y1);
            this.Width = Math.Abs(mWidth);
            this.Height = Math.Abs(mHeight);

            UpdataBZLine();
        }

        private void PaintLine(double x1, double y1, double x2, double y2,double sx)
        {
            double n;

            n= (Math.Abs(x1 - x2)*0.6);
            if (sx>=0)
            {
                n =n/2;
            }

            if (n < 100)
                n = 100;

            PathFigure pf = new PathFigure();
            Point point1 = new Point();
            Point point2 = new Point();
            Point point3 = new Point();
            Point point4 = new Point();
            PathFigureCollection pfc = new PathFigureCollection();


            point1.X = x1;
            point1.Y = y1;
            point4.X = x2;
            point4.Y = y2;

            point2.X = point1.X + n*sx;
            point2.Y = point1.Y;

            point3.X = point4.X - n*sx;
            point3.Y = point4.Y;

            pf.StartPoint = point1;

            bzs.Point1 = point2;
            bzs.Point2 = point3;
            bzs.Point3 = point4;

            pf.Segments.Add(bzs);

            pfc.Add(pf);
            PathGeometry pg = new PathGeometry(pfc);
            Debug.Print(pg.ToString());

            path1.Data = pg;

            Thickness thickness = new Thickness();

            thickness.Left = 0;
            thickness.Top = 0;
            thickness.Right = -1*n;
            thickness.Bottom = -1*n;

            path1.Margin = thickness;
        }

        private void UpdataBZLine()
        {
            double x2, y2;

            x2 = this.ActualWidth;
            y2 = this.ActualHeight;
            PaintLine(0, 0, x2, y2, this.RenderTransform.Value.M11);
        }
        
        private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {

            UpdataBZLine();
        }

        private void userControl_MouseEnter(object sender, MouseEventArgs e)
        {
            path1.Stroke = Brushes.Red;
            this.ELEndPoint.Fill = Brushes.Red;
            this.ELStartPoint.Fill = Brushes.Red;
        }

        private void userControl_MouseLeave(object sender, MouseEventArgs e)
        {
            path1.Stroke = mLineBrush;
            this.ELEndPoint.Fill = mLineBrush;
            this.ELStartPoint.Fill = mLineBrush;
        }

        private void userControl_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (NodeLineMouseDown != null)
            {
                NodeLineMouseDown(this);
            }
        }
    }
}
