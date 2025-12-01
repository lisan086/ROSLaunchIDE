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
    /// UserControl2.xaml 的交互逻辑
    /// </summary>
    public partial class NodePanel : UserControl
    {
        bool _isMouseDown = false;
        //鼠标按下的位置
        Point _mouseDownPosition;
        //鼠标按下控件的位置
        Point _mouseDownControlPosition;

        private Canvas mParentCanvas;

        public NodePanel()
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
                Canvas.SetLeft(this,value);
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

        private bool mIsSelected=false;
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

        public StackPanel SubTopicItmes
        {
            get
            {
                return this.SubPanel;
            }

        }
        public StackPanel PubTopicItmes
        {
            get
            {
                return this.PubPanel;
            }

        }

        public string NodeName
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

        #endregion


        #region 事件
        public delegate void NodePanelMouseDownHanlder(NodePanel node);
        public event NodePanelMouseDownHanlder NodePanelMouseDown;

        public delegate void NodePanelMouseMoveHanlder(NodePanel node);
        public event NodePanelMouseMoveHanlder NodePanelMouseMove;
        #endregion

        private void bTest_Click(object sender, RoutedEventArgs e)
        {
            //if(this.Pub1.Height==40)
            //{
            //    this.Pub1.Height = 80;
            //}
            //else
            //{
            //    this.Pub1.Height = 40;
            //}
            
            MessageBox.Show("折叠按钮");
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            DependencyObject parent;
            parent=this.Parent;

            Debug.Print("ParentType:" + parent.GetType().ToString());
            Debug.Print("CanvasType:" + typeof(Canvas).ToString());

            if (parent.GetType() == typeof(Canvas))
            {
                mParentCanvas =(Canvas)parent;
                Debug.Print("CanvasParent:" + mParentCanvas.Name);
            }
        }

        private void UserControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(NodePanelMouseDown!=null)
            {
                NodePanelMouseDown(this);
                Debug.Print("节点单击：" + this.NodeName);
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

                if(NodePanelMouseMove!=null)
                {
                    NodePanelMouseMove(this);
                }
                
            }
        }

        private void UserControl_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var c = sender as UIElement;
            _isMouseDown = false;
            c.ReleaseMouseCapture();

            //isSelected = false;
        }

        public void Add(ItemPubTopic item)
        {
            this.PubPanel.Children.Add(item);
        }

        public void Add(ItemSubTopic item)
        {
            this.SubPanel.Children.Add(item);
        }

        public void Delete(ItemPubTopic item)
        {
            this.PubPanel.Children.Remove(item);
        }

        public void Delete(ItemSubTopic item)
        {
            this.SubPanel.Children.Remove(item);
        }

    }
}
