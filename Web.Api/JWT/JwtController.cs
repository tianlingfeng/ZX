using H.Infrastructure.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using H.Infrastructure.DataResult;

namespace Web.Api.JWT
{
    [Route("api/[controller]")]
    [ApiController]
    public class JwtController : ControllerBase
    {
        [HttpPost]
        public TokenResult CreateToken(string username, string pwd)
        {
            TokenResult result = new TokenResult();

            //假设用户名为"admin"，密码为"123"  
            if (username == "admin" && pwd == "123")
            {

                var payload = new Dictionary<string, object>
                {
                    { "username",username },
                    { "userid", "1" },
                    { "userrole", "1" }
                };
                JwtHelp jwtManager = new JwtHelp();
                string jwtToken = jwtManager.CreatJwtToken(payload);

                result.Token = jwtToken;
                result.Success = true;
                result.Message = "成功";
            }
            else
            {
                result.Token = "";
                result.Success = false;
                result.Message = "生成token失败";
            }

            //return Json(result);
            //get请求需要修改成这样
            return result;
        }
    }
}
