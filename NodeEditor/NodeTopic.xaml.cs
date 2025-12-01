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
    /// NodeTopic.xaml 的交互逻辑
    /// </summary>
    public partial class NodeTopic : UserControl
    {
        bool _isMouseDown = false;
        //鼠标按下的位置
        Point _mouseDownPosition;
        //鼠标按下控件的位置
        Point _mouseDownControlPosition;

        public NodeTopic()
        {
            InitializeComponent();
        }

        #region 属性
        public double X
        {
            get
            {
                return Canvas.GetLeft(this);
            }
            set
            {
                Canvas.SetLeft(this, value);
            }
        }

        public double Y
        {
            get
            {
                return Canvas.GetTop(this);
            }
            set
            {
                Canvas.SetTop(this, value);
            }
        }

        private bool mIsSelected = false;
        public bool isSelected
        {
            set
            {
                SolidColorBrush brush = new SolidColorBrush();
                if (value)
                {
                    brush.Color = Color.FromArgb(0xFF, 0x05, 0xFC, 0xEF);
                }
                else
                {
                    brush.Color = Color.FromArgb(0xFF, 0x00, 0x00, 0x00);
                }

                this.rt.Stroke = brush;
                mIsSelected = value;
            }
            get
            {
                return mIsSelected;
            }
        }

        public string NodeTopicName
        {
            get
            {
                return this.labNode.Content.ToString();
            }
            set
            {
                this.labNode.Content = value;
                //this.Name = value;
            }
        }

        private Canvas mParentCanvas;
        #endregion

        #region 事件
        public delegate void NodeTopicMouseDownHanlder(NodeTopic node);
        public event NodeTopicMouseDownHanlder NodeTopicMouseDown;

        public delegate void NodeTopicMouseMoveHanlder(NodeTopic node);
        public event NodeTopicMouseMoveHanlder NodeTopicMouseMove;
        #endregion

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            DependencyObject parent;
            parent = this.Parent;

            Debug.Print("ParentType:" + parent.GetType().ToString());
            Debug.Print("CanvasType:" + typeof(Canvas).ToString());

            if (parent.GetType() == typeof(Canvas))
            {
                mParentCanvas = (Canvas)parent;
                Debug.Print("CanvasParent:" + mParentCanvas.Name);
            }
        }

        private void UserControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (NodeTopicMouseDown != null)
            {
                NodeTopicMouseDown(this);
                Debug.Print("节点单击：" + this.NodeTopicName);
            }

            if (e.LeftButton == MouseButtonState.Pressed)
            {
                var c = sender as UIElement;
                _isMouseDown = true;
                _mouseDownPosition = e.GetPosition(mParentCanvas);

                _mouseDownControlPosition = new Point(double.IsNaN(Canvas.GetLeft(this)) ? 0 : Canvas.GetLeft(this), double.IsNaN(Canvas.GetTop(this)) ? 0 : Canvas.GetTop(this));
                c.CaptureMouse();

                isSelected = true;


            }
        }

        private void UserControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isMouseDown)
            {
                var c = sender as UIElement;
                var pos = e.GetPosition(mParentCanvas);
                var dp = pos - _mouseDownPosition;
                Canvas.SetLeft(this, _mouseDownControlPosition.X + dp.X);
                Canvas.SetTop(this, _mouseDownControlPosition.Y + dp.Y);

                if (NodeTopicMouseMove != null)
                {
                    NodeTopicMouseMove(this);
                }

            }
        }

        private void UserControl_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var c = sender as UIElement;
            _isMouseDown = false;
            c.ReleaseMouseCapture();
        }

        public Point GetInPoint(UIElement uI)
        {
            Point point = new Point();
            Point retPoint;

            point.X = ElInputPoint.Width / 2;
            point.Y = ElInputPoint.Height / 2;
            retPoint = this.ElInputPoint.TranslatePoint(point, uI);

            return retPoint;
        }

        public Point GetOutPoint(UIElement uI)
        {
            Point point = new Point();
            Point retPoint;

            point.X = ElOutPutPoint.Width / 2;
            point.Y = ElOutPutPoint.Height / 2;
            retPoint = this.ElOutPutPoint.TranslatePoint(point, uI);

            return retPoint;
        }
    }
}
