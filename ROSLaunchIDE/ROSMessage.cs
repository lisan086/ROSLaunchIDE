using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ROSLaunchIDE
{
    public partial class ROSTest
    {
        //消息
        /// <summary>
        /// 测试Action
        /// </summary>
        private class Lzm_Action
        {
            public byte node_id { get; set; }
            public double node_speed { get; set; }
            public double node_position { get; set; }
        }

        /// <summary>
        /// 发布audio消息
        /// </summary>
        private class Lzm_Audio
        {
            public byte is_play { get; set; }
            public string audio_file { get; set; }
        }

        private class Lzm_Max_Record_Cmd
        {
            public string bag_file { get; set; }
            public UInt32 frame_rate { get; set; }
        }

        private class Lzm_Max_Record_Cmd_Reponse
        {
            public UInt32 ret_code { get; set; }
        }

        private class AddTwoInts
        {
            public Int64 a { get; set; }
            public Int64 b { get; set; }
        }

        private class AddTwoInts_Reponse
        {
            public Int64 sum { get; set; }
        }

        private class NodeDetails_Request
        {
            public string node { get; set; }
        }

        private class NodeDetails_Reponse
        {
            public string[] subscribing { get; set; }
            public string[] publishing { get; set; }
            public string[] services { get; set; }
        }

        private class Nodes_Reponse
        {
            public string[] nodes { get; set; }
        }

        private class Lzm_Max_Record_Data
        {
            public byte is_record { get; set; }
            public Int32 frame_id { get; set; }

            public byte node_id { get; set; }
            public double node_position { get; set; }
            public double node_speed { get; set; }
        }

        private class ROSString
        {
            public string data { get; set; }
        }
    }
}
