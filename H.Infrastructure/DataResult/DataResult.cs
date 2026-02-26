using System;
using System.Collections.Generic;
using System.Text;

namespace H.Infrastructure.DataResult
{
    public class TokenResult
    {
        /// <summary>
        /// token值
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 是否成功 true:成功 false:失败
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }
    }
}
