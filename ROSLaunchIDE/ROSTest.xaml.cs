using System;
using System.Collections.Generic;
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
using Rosbridge.Client;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Threading;
using NodeEditor;

namespace ROSLaunchIDE
{
    /// <summary>
    /// ROSTest.xaml 的交互逻辑
    /// </summary>
    public partial class ROSTest : Window
    {
        /// <summary>
        /// ROS2
        /// </summary>
        private MessageDispatcher _md;
        private bool _isConnected = false;

        private Publisher pubMsg;
        private Subscriber subMsg;
        private ServiceClient clientSetConfig;      //设置参数：帧率，包路径
        private ServiceClient clientNodes;
        private ServiceClient clientNodesDetails;

        public ROSTest()
        {
            InitializeComponent();
        }

        private async void InitROS()
        {
            clientSetConfig = new ServiceClient("/add_two_ints", _md);
            clientNodes = new ServiceClient("/rosapi/nodes", _md);
            clientNodesDetails = new ServiceClient("/rosapi/node_details", _md);
            pubMsg = new Publisher("/chatter", "std_msgs/msg/String", _md);
            subMsg = new Subscriber("/chatter", "std_msgs/msg/String", _md);

            await pubMsg.AdvertiseAsync();
            await subMsg.SubscribeAsync();
            subMsg.MessageReceived += SubMsg_MessageReceived;
        }

        private void SubMsg_MessageReceived(object sender, MessageReceivedEventArgs e)
        {

            ROSString msg;

            //收到消息

            Debug.Print("收到消息：" + e.Message["msg"].ToString());
            msg = e.Message["msg"].ToObject<ROSString>();
            Debug.Print("订阅消息：" + msg.data);

            Dispatcher.Invoke(() =>
            {
                try
                {
                    this.listBoxSubMsg.Items.Add(msg.data);
                }
                catch { }
            });

            //this.listBoxSubMsg.Items.Add(msg.data);
        }

        private async void BConROS_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //_md = new MessageDispatcher(new Socket(new Uri(this.tbIp.Text)), new MessageSerializerV2_0());
                await _md.StartAsync();

                MessageBox.Show("ROS启动成功");
                this.BConROS.IsEnabled = false;
                this.elStatus.Fill = new SolidColorBrush(Color.FromRgb(0, 255, 0));
                InitROS();
                _isConnected = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                     "错误，无法连接到ROS服务器", MessageBoxButton.OK, MessageBoxImage.Error);
                _md = null;
                this.BConROS.IsEnabled = true;
                this.elStatus.Fill = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                _isConnected = false;
            }
        }

        private async void BDisConROS_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_isConnected)
                {
                    await _md.StopAsync();
                    _md = null;

                    _isConnected = false;

                    MessageBox.Show("ROS关闭");
                    this.BConROS.IsEnabled = true;
                    this.elStatus.Fill = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                     "错误，无法关闭ROS服务器", MessageBoxButton.OK, MessageBoxImage.Error);
                _md = null;
                this.BConROS.IsEnabled = true;
                this.elStatus.Fill = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                _isConnected = false;
            }
        }

        private async void PubMsg(string str)
        {
            ROSString msg = new ROSString();
            string SerializeMsg;

            //发布消息
            msg.data = str;

            SerializeMsg = JsonConvert.SerializeObject(msg);
            Debug.WriteLine(SerializeMsg);
            var obj = JObject.Parse(SerializeMsg);
            await pubMsg.PublishAsync(obj);

        }

        private void BPubMsg_Click(object sender, RoutedEventArgs e)
        {
            PubMsg(this.tbPubMessage.Text);
        }


        private async void BCallServer_Click(object sender, RoutedEventArgs e)
        {
            AddTwoInts message = new AddTwoInts();
            message.a = Convert.ToInt64(this.tbIntA.Text);
            message.b = Convert.ToInt64(this.tbIntB.Text);


            string str = JsonConvert.SerializeObject(message);
            Debug.WriteLine("服务请求：" + str);
            var obj = JObject.Parse(str);

            //var result = await _serviceClient.Call(argsList.ToObject<List<dynamic>>());
            var result = await clientSetConfig.Call(true, obj);

            //Debug.WriteLine(result.ToString());

            try
            {
                AddTwoInts_Reponse msg = JsonConvert.DeserializeObject<AddTwoInts_Reponse>(result.ToString());
                if (msg != null)
                {
                    Debug.Print("结果：" + msg.sum.ToString());

                    Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            this.listBoxSubMsg_Copy.Items.Add(string.Format("{0}+{1}={2}", message.a.ToString(), message.b.ToString(), msg.sum.ToString()));
                        }
                        catch { }
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("设置参数失败", ex.Message);
            }
        }

        private async void BCallServer_Copy_Click(object sender, RoutedEventArgs e)
        {
            //var result = await _serviceClient.Call(argsList.ToObject<List<dynamic>>());
            var result = await clientNodes.Call(false, null);

            //Debug.WriteLine(result.ToString());

            try
            {
                Nodes_Reponse msg = JsonConvert.DeserializeObject<Nodes_Reponse>(result.ToString());
                if (msg != null)
                {
                    foreach (string node in msg.nodes)
                    {
                        Debug.Print("Node：" + node);
                    }


                    Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            foreach (string node in msg.nodes)
                            {
                                this.listBoxSubMsg_Copy1.Items.Add(string.Format("{0}", node));
                            }
                        }
                        catch { }
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("设置参数失败", ex.Message);
            }
        }

        private void bTest_Click(object sender, RoutedEventArgs e)
        {
            Window1 window1 = new Window1(this.tree1);
            window1.Show();
        }

        private async Task<bool> GetNodeDetail(string node)
        {
            NodeDetails_Request message = new NodeDetails_Request();
            message.node = node;

            string str = JsonConvert.SerializeObject(message);
            Debug.WriteLine("服务请求：" + str);
            var obj = JObject.Parse(str);

            try
            {
                var result = await clientNodesDetails.Call(true, obj);
                Debug.WriteLine(result.ToString());

                NodeDetails_Reponse msg = JsonConvert.DeserializeObject<NodeDetails_Reponse>(result.ToString());
                if (msg != null)
                {
                    Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            TreeViewItem rootItem = new TreeViewItem();
                            TreeViewItem pubItem = new TreeViewItem();
                            TreeViewItem subItem = new TreeViewItem();

                            pubItem.Header = "Pubs";
                            foreach (string pubName in msg.publishing)
                            {
                                TreeViewItem item = new TreeViewItem();
                                item.Header = pubName;
                                pubItem.Items.Add(item);
                            }

                            subItem.Header = "Subs";
                            foreach (string subName in msg.subscribing)
                            {
                                TreeViewItem item = new TreeViewItem();
                                item.Header = subName;
                                subItem.Items.Add(item);
                            }

                            rootItem.Header = node;
                            rootItem.Items.Add(pubItem);
                            rootItem.Items.Add(subItem);

                            this.tree1.Items.Add(rootItem);

                        }
                        catch { }
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("设置参数失败", ex.Message);
            }

            return true;
        }

        //public void AddDetails(string node)
        //{
        //    GetNodeDetail(node);
        //}

        private Dictionary<string, NodePanel> mNodeItems = new Dictionary<string, NodePanel>();

        private async void BCallServer_Copy1_Click(object sender, RoutedEventArgs e)
        {
            string nodeName;
            for (int i = 0; i < this.listBoxSubMsg_Copy1.Items.Count; i++)
            {
                nodeName = this.listBoxSubMsg_Copy1.Items[i].ToString();

                switch (nodeName)
                {
                    case "/rosbridge_websocket":
                    case "/rosapi":
                    case "/rosapi_params":
                        continue;
                }

                await GetNodeDetail(this.listBoxSubMsg_Copy1.Items[i].ToString());
                Thread.Sleep(100);
            }


        }

        private void BCallServer_Copy2_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
