using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HemoMobile.Server.Models
{
    public class NewVersion
    {
        /// <summary>
        /// apk下载的地址
        /// </summary>
        public string apkUrl { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 更新内容
        /// </summary>
        public string content { get; set; }

        /// <summary>
        /// 更新类型，0:不强制更新，1:强制更新
        /// </summary>
        public int type { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string versionCode { get; set; }
    }
}