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
    /// UserControl1.xaml 的交互逻辑
    /// </summary>
    public partial class NodeEditorUI : UserControl
    {
        private NodePanel mSelectNode;
        private NodeLine mSelectLine;
        private NodeTopic mSelectTopicNode;

        private Dictionary<string, NodePanel> mNodeItems = new Dictionary<string, NodePanel>();
        private Dictionary<string, NodeTopic> mNodeTopicItems = new Dictionary<string, NodeTopic>();
        private List<NodeLine> mLineItems = new List<NodeLine>();

        #region 事件
        public delegate void NodeSelectChangedHanlder(NodePanel node);
        public event NodeSelectChangedHanlder NodeSelectChanged;
        public delegate void TopicSelectChangedHanlder(NodeTopic node);
        public event TopicSelectChangedHanlder TopicSelectChanged;
        #endregion

        public NodeEditorUI()
        {
            InitializeComponent();
            OnDrawGrid(this.canvas.Width,this.canvas.Height);
        }

        public Dictionary<string, NodePanel> NodeItems
        {
            get
            {
                return mNodeItems;
            }
        }

        public Dictionary<string, NodeTopic> NodeTopicItems
        {
            get
            {
                return mNodeTopicItems;
            }
        }

        public Canvas Panel
        {
            get
            {
                return this.canvas;
            }
        }

        public NodePanel SelectNode
        {
            get
            {
                return mSelectNode;
            }
        }

        public NodeLine SelectLine
        {
            get
            {
                return mSelectLine;
            }
        }

        public NodeTopic SelectTopicNode
        {
            get
            {
                return mSelectTopicNode;
            }
        }

        /// <summary>
        /// Node选中时将当前想置顶
        /// </summary>
        /// <param name="node"></param>
        private void NodePanel_NodePanelMouseDown(NodePanel node)
        {
            //清除上个选中节点
            if (this.mSelectNode != null)
            {
                this.mSelectNode.isSelected = false;
                //设置图层为顶层
                Canvas.SetZIndex(this.mSelectNode, this.canvas.Children.Count);
            }

            //显示新的选中节点
            this.mSelectNode = node;
            //设置图层为顶层
            Canvas.SetZIndex(this.mSelectNode, this.canvas.Children.Count + 1);
            Debug.Print("选中节点：" + node.Name);

            if (NodeSelectChanged != null)
            {
                NodeSelectChanged(node);
            }
        }

        /// <summary>
        /// 清楚Node
        /// </summary>
        public void ClearNode()
        {
            foreach (NodePanel uI in this.mNodeItems.Values)
            {
                this.canvas.Children.Remove(uI);
            }
            this.mNodeItems.Clear();
        }

        /// <summary>
        /// 清楚Topic
        /// </summary>
        public void ClearTopic()
        {
            foreach (NodeTopic uI in this.mNodeTopicItems.Values)
            {
                this.canvas.Children.Remove(uI);
            }
            this.mNodeTopicItems.Clear();
        }


        /// <summary>
        /// 清楚所有连线
        /// </summary>
        public void ClearLine()
        {
            for (int i = 0; i < this.mLineItems.Count; i++)
            {
                UIElement uI = this.mLineItems[i];
                this.canvas.Children.Remove(uI);
            }
            this.mLineItems.Clear();
        }

        /// <summary>
        /// 刷新节点
        /// </summary>
        public void UpdataForNodes()
        {
            foreach (NodePanel nodePanel in mNodeItems.Values)
            {
                nodePanel.NodePanelMouseDown += NodePanel_NodePanelMouseDown;
                nodePanel.NodePanelMouseMove += NodePanel_NodePanelMouseMove;
                this.canvas.Children.Add(nodePanel);
            }
        }

        /// <summary>
        /// 刷新Topic节点
        /// </summary>
        public void UpdataForTopicNodes()
        {
            foreach (NodeTopic nodeTopic in mNodeTopicItems.Values)
            {
                nodeTopic.NodeTopicMouseDown += NodeTopic_NodeTopicMouseDown;
                nodeTopic.NodeTopicMouseMove += NodeTopic_NodeTopicMouseMove;
                this.canvas.Children.Add(nodeTopic);
            }
        }

        /// <summary>
        /// Topic节点移动时，刷新连接线
        /// </summary>
        /// <param name="node"></param>
        private void NodeTopic_NodeTopicMouseMove(NodeTopic node)
        {
            ClearLine();
            UpdataForLines();
        }

        /// <summary>
        /// Topic选中时将当前想置顶
        /// </summary>
        /// <param name="node"></param>
        private void NodeTopic_NodeTopicMouseDown(NodeTopic node)
        {
            //清除上个选中节点
            if (this.mSelectTopicNode != null)
            {
                this.mSelectTopicNode.isSelected = false;
                //设置图层为顶层
                Canvas.SetZIndex(this.mSelectTopicNode, this.canvas.Children.Count);
            }

            //显示新的选中节点
            this.mSelectTopicNode = node;
            //设置图层为顶层
            Canvas.SetZIndex(this.mSelectTopicNode, this.canvas.Children.Count + 1);
            Debug.Print("选中Topic节点：" + node.NodeTopicName);

            if (TopicSelectChanged != null)
            {
                TopicSelectChanged(node);
            }
        }

        /// <summary>
        /// 节点面板移动时，刷新连接线
        /// </summary>
        /// <param name="node"></param>
        private void NodePanel_NodePanelMouseMove(NodePanel node)
        {
            ClearLine();
            UpdataForLines();
        }

        private void Pline_NodeLineMouseDown(NodeLine line)
        {
            //清除上个选中线条
            if (this.mSelectLine != null)
            {
                //设置图层为顶层
                Canvas.SetZIndex(this.mSelectLine, this.canvas.Children.Count);
            }

            //显示新的选中线条
            this.mSelectLine = line;
            //设置图层为顶层
            Canvas.SetZIndex(this.mSelectLine, this.canvas.Children.Count + 1);
        }

        private void AddLine(Point point1, Point point2,Brush brush)
        {
            mSelectLine = new NodeLine();

            mSelectLine.SetLinePoint(point1, point2);
            mSelectLine.RenderTransformOrigin = new Point(0, 0);
            mSelectLine.NodeLineMouseDown += Pline_NodeLineMouseDown;
            mSelectLine.LineBrush = brush;
            mLineItems.Add(mSelectLine);
            this.canvas.Children.Add(mSelectLine);
        }

        /// <summary>
        /// 刷新连接线
        /// </summary>
        public void UpdataForLines()
        {
            foreach(NodeTopic nodeTopic in mNodeTopicItems.Values)
            {
                foreach(NodePanel nodePanel in mNodeItems.Values)
                {
                    //更新Sub
                    for(int i=0;i<nodePanel.SubPanel.Children.Count;i++)
                    {
                        ItemSubTopic itemSubTopic = nodePanel.SubPanel.Children[i] as ItemSubTopic;
                        if (nodeTopic.NodeTopicName == itemSubTopic.TopicName)
                        {
                            Point point1= nodeTopic.GetOutPoint(this.canvas);
                            Point point2 = itemSubTopic.GetPoint(this.canvas);

                            AddLine(point1, point2,Brushes.LightGreen);

                        }
                    }

                    //更新Pub
                    for (int i = 0; i < nodePanel.PubPanel.Children.Count; i++)
                    {
                        ItemPubTopic itemPubTopic = nodePanel.PubPanel.Children[i] as ItemPubTopic;
                        if (nodeTopic.NodeTopicName == itemPubTopic.TopicName)
                        {
                            Point point1 = itemPubTopic.GetPoint(this.canvas);
                            Point point2 = nodeTopic.GetInPoint(this.canvas);
                            
                            AddLine(point1, point2,Brushes.LightBlue);
                        }
                    }

                }
                
            }    
        }

        //public void Add(NodePanel item)
        //{
        //    mNodeItems.Add(item.Name, item);
        //}

        //public void Delete(NodePanel item)
        //{
        //    this.canvas.Children.Remove(item);
        //}

        public void AddSubItem(NodePanel nodePanel, ItemPubTopic itemPubTopic)
        {
            nodePanel.Add(itemPubTopic);
        }

        public void AddSubItem(NodePanel nodePanel, ItemSubTopic itemSubTopic)
        {
            nodePanel.Add(itemSubTopic);
        }

        private void OnDrawGrid(double nWidth, double nHeight)
        {
            double _CanvasScale = 5;

            SolidColorBrush brush1 = new SolidColorBrush();
            SolidColorBrush brush2 = new SolidColorBrush();
            brush1.Color = Color.FromArgb(60, 0, 0, 0);
            brush2.Color = Color.FromArgb(30, 0, 0, 0);

            double nIncrement = 10 * _CanvasScale;             //网格间的间隔 根据比例绘制
            int n;

            //画竖线
            n = 5;
            for (double f = 0; f < nWidth; f += nIncrement)
            {
                Line line = new Line();
                line.Stroke = (n++ % 5 == 0 ? brush1 : brush2);
                line.X1 = f;
                line.Y1 = 0;
                line.X2 = f;
                line.Y2 = nHeight;
                line.StrokeThickness = 3;
                Canvas.SetZIndex(line, -1);
                this.canvas.Children.Add(line);
            }

            //画横线
            n = 5;
            for (double f = 0; f < nHeight; f += nIncrement)
            {
                Line line = new Line();
                line.Stroke = (n++ % 5 == 0 ? brush1 : brush2);
                line.X1 = 0;
                line.Y1 = f;
                line.X2 = nWidth;
                line.Y2 = f;
                line.StrokeThickness = 3;
                Canvas.SetZIndex(line, -1);
                this.canvas.Children.Add(line);
            }
        }
    }
}
