using NodeEditor;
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
using System.Windows.Shapes;

namespace ROSLaunchIDE
{
    /// <summary>
    /// Window1.xaml 的交互逻辑
    /// </summary>
    public partial class Window1 : Window
    {
        private TreeView mTreeView;
        public Window1(TreeView tree)
        {
            InitializeComponent();
            mTreeView = tree;
        }


        private void bSetNodePos_Click(object sender, RoutedEventArgs e)
        {
            NodeEditor.NodePanel nodePanel;

            nodePanel = this.nodeEditor.SelectNode;
            nodePanel.X = Convert.ToDouble(this.tbX.Text);
            nodePanel.Y = Convert.ToDouble(this.tbY.Text);
        }

        private void bGetNodePos_Click(object sender, RoutedEventArgs e)
        {
            NodeEditor.NodePanel nodePanel;
            nodePanel = this.nodeEditor.SelectNode;
            this.tbX.Text = nodePanel.X.ToString();
            this.tbY.Text = nodePanel.Y.ToString();
        }

        private void nodeEditor_NodeSelectChanged(NodeEditor.NodePanel node)
        {
            NodeEditor.NodePanel nodePanel;
            nodePanel = this.nodeEditor.SelectNode;
            this.tbX.Text = nodePanel.X.ToString();
            this.tbY.Text = nodePanel.Y.ToString();
        }

        private void bAddNode_Click(object sender, RoutedEventArgs e)
        {
            NodeEditor.NodePanel nodePanel = new NodeEditor.NodePanel();
            nodePanel.X = 100;
            nodePanel.Y = 100;
            //this.nodeEditor.Add(nodePanel);
        }

        private void bDelNode_Click(object sender, RoutedEventArgs e)
        {
            
            //this.nodeEditor.Delete(this.nodeEditor.SelectNode);
        }

        private void bAddPub_Click(object sender, RoutedEventArgs e)
        {
            ItemPubTopic pubTopic = new NodeEditor.ItemPubTopic();
            pubTopic.TopicName = this.tbTopicName.Text;
            this.nodeEditor.SelectNode.Add(pubTopic);
        }

        private void bDelPub_Click(object sender, RoutedEventArgs e)
        {
            NodeEditor.ItemPubTopic itemPubTopic;

            itemPubTopic = this.nodeEditor.SelectNode.PubTopicItmes.Children[0] as ItemPubTopic;
            this.nodeEditor.SelectNode.Delete(itemPubTopic);
        }

        private void bSetLinePos_Click(object sender, RoutedEventArgs e)
        {
            double x1, y1, x2, y2;

            x1 = Convert.ToDouble(this.tbLineX1.Text);
            y1 = Convert.ToDouble(this.tbLineY1.Text);
            x2 =Convert.ToDouble(this.tbLineX2.Text);
            y2 = Convert.ToDouble(this.tbLineY2.Text);

            //this.nodeEditor.PNodeLine.SetLinePoint(x1, y1, x2, y2);
        }

        private void bGetNodePos_Copy_Click(object sender, RoutedEventArgs e)
        {
            double x1, y1, x2, y2;

            //x1 = this.nodeEditor.PNodeLine.X1;
            //y1 = this.nodeEditor.PNodeLine.Y1;
            //x2 = this.nodeEditor.PNodeLine.X2;
            //y2 = this.nodeEditor.PNodeLine.Y2;

            //this.tbLineX1.Text = x1.ToString();
            //this.tbLineY1.Text = y1.ToString();
            //this.tbLineX2.Text = x2.ToString();
            //this.tbLineY2.Text = y2.ToString();
        }

        private void bGetPubPoint_Click(object sender, RoutedEventArgs e)
        {
            string info;
            Point point;

            NodeEditor.ItemPubTopic pub;

            pub = this.nodeEditor.NodeItems.Values.First().PubTopicItmes.Children[0] as ItemPubTopic;

            point = pub.GetPoint(this.nodeEditor.Panel);
            info = string.Format("Pub[{0}]:[{1}],[{2}]",
                pub.TopicName,
                point.X,
                point.Y
                );

            Debug.Print(info);
        }

        private void bAddSub_Click(object sender, RoutedEventArgs e)
        {
            ItemSubTopic subTopic = new NodeEditor.ItemSubTopic();
            subTopic.TopicName = this.tbTopicName.Text;
            this.nodeEditor.SelectNode.Add(subTopic);
        }

        private void bDelSub_Click(object sender, RoutedEventArgs e)
        {

        }

        private void bGetSubPoint_Click(object sender, RoutedEventArgs e)
        {
            string info;
            Point point;

            NodeEditor.ItemSubTopic sub;

            sub = this.nodeEditor.NodeItems.Values.First().SubTopicItmes.Children[0] as ItemSubTopic;

            point = sub.GetPoint(this.nodeEditor.Panel);
            info = string.Format("Sub[{0}]:[{1}],[{2}]",
                sub.TopicName,
                point.X,
                point.Y
                );

            Debug.Print(info);
        }

        private void bAddNodes_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            this.nodeEditor.NodeItems.Clear();
            this.nodeEditor.ClearNode();

            for (int i=0;i<2;i++)
            {
                NodePanel nodePanel = new NodePanel();

                nodePanel.NodeName = "Node" + i.ToString();
                nodePanel.X = random.Next(0, 600);
                nodePanel.Y = random.Next(0, 600);

                ItemSubTopic itemSubTopic = new ItemSubTopic();
                ItemPubTopic itemPubTopic = new ItemPubTopic();

                itemSubTopic.TopicName = "Topic1";
                itemPubTopic.TopicName = "Topic1";
                nodePanel.Add(itemSubTopic);
                nodePanel.Add(itemPubTopic);
                this.nodeEditor.NodeItems.Add(nodePanel.NodeName, nodePanel);
            }

            this.nodeEditor.UpdataForNodes();
        }

        private void bAddNodesLines_Click(object sender, RoutedEventArgs e)
        {
            this.nodeEditor.UpdataForLines();
        }

        private void bGetLinePos_Click(object sender, RoutedEventArgs e)
        {
            double x1, y1, x2, y2;

            x1=this.nodeEditor.SelectLine.X1;
            x2 = this.nodeEditor.SelectLine.X2;
            y1 = this.nodeEditor.SelectLine.Y1;
            y2 = this.nodeEditor.SelectLine.Y2;

            this.tbLineX1.Text = x1.ToString();
            this.tbLineX2.Text = x2.ToString();
            this.tbLineY1.Text = y1.ToString();
            this.tbLineY2.Text = y2.ToString();

        }

        private void bClearNodes_Click(object sender, RoutedEventArgs e)
        {
            this.nodeEditor.ClearNode();
        }

        private void bClearLine_Click(object sender, RoutedEventArgs e)
        {
            this.nodeEditor.ClearLine();
        }

        private void bAddNodes_Copy_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            this.nodeEditor.NodeItems.Clear();

            for (int i = 0; i < this.mTreeView.Items.Count; i++)
            {
                NodePanel nodePanel = new NodePanel();
                TreeViewItem nodeTopicItem;
                nodeTopicItem = this.mTreeView.Items[i] as TreeViewItem;

                nodePanel.NodeName = nodeTopicItem.Header.ToString();
                nodePanel.X = random.Next(0, 600);
                nodePanel.Y = random.Next(0, 600);

                TreeViewItem nodeSubItems, nodePubItems;

                nodePubItems = nodeTopicItem.Items[0] as TreeViewItem;
                nodeSubItems = nodeTopicItem.Items[1] as TreeViewItem;

                for(int j=0;j<nodePubItems.Items.Count;j++)
                {
                    ItemPubTopic itemPubTopic = new ItemPubTopic();
                    TreeViewItem nodePubItem;
                    nodePubItem = nodePubItems.Items[j] as TreeViewItem;

                    itemPubTopic.TopicName = nodePubItem.Header.ToString();
                    nodePanel.Add(itemPubTopic);
                }

                for (int j = 0; j < nodeSubItems.Items.Count; j++)
                {
                    ItemSubTopic itemSubTopic = new ItemSubTopic();
                    TreeViewItem nodeSubItem;
                    nodeSubItem = nodeSubItems.Items[j] as TreeViewItem;

                    itemSubTopic.TopicName = nodeSubItem.Header.ToString();
                    nodePanel.Add(itemSubTopic);
                }
                this.nodeEditor.NodeItems.Add(nodePanel.NodeName, nodePanel);
            }

            this.nodeEditor.UpdataForNodes();
        }

        private void bAddNodes_Copy1_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            this.nodeEditor.NodeTopicItems.Clear();
            this.nodeEditor.ClearTopic();

            for (int i = 0; i < 2; i++)
            {
                NodeTopic nodeTopic = new NodeTopic();

                nodeTopic.NodeTopicName = "Topic" + i.ToString();
                nodeTopic.X = random.Next(0, 600);
                nodeTopic.Y = random.Next(0, 600);

                this.nodeEditor.NodeTopicItems.Add(nodeTopic.NodeTopicName,nodeTopic);
            }
            this.nodeEditor.UpdataForTopicNodes();
        }
    }
}
