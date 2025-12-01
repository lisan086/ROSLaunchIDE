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

namespace NodeEditor
{
    /// <summary>
    /// ItemSubTopic.xaml 的交互逻辑
    /// </summary>
    public partial class ItemSubTopic : UserControl
    {
        public ItemSubTopic()
        {
            InitializeComponent();
        }

        public string TopicName
        {
            get
            {
                return labTopicName.Content.ToString();
            }
            set
            {
                labTopicName.Content = value;
            }
        }

        private static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            //get parent item
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            //we've reached the end of the tree
            if (parentObject == null) return null;

            //check if the parent matches the type we're looking for
            T parent = parentObject as T;
            if (parent != null)
                return parent;
            else
                return FindParent<T>(parentObject);
        }

        public Point GetPoint()
        {
            Point point = new Point();
            Point retPoint = new Point();

            Canvas _parentContentPane = FindParent<Canvas>(this);
            point.X = elConnectPoint.Width / 2;
            point.Y = elConnectPoint.Height / 2;

            if (_parentContentPane != null)
            {
                retPoint = this.elConnectPoint.TranslatePoint(point, _parentContentPane);
            }
            else
            {
                retPoint.X = -1;
                retPoint.Y = -1;
            }
            return retPoint;
        }

        public Point GetPoint(UIElement uI)
        {
            Point point = new Point();
            Point retPoint;

            point.X = elConnectPoint.Width / 2;
            point.Y = elConnectPoint.Height / 2;
            retPoint= this.elConnectPoint.TranslatePoint(point, uI);

            return retPoint;

        }
    }
}
