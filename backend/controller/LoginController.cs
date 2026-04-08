using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.application;
using backend.dto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace backend.controller
{
    [Route("/Login")]    
    [ApiController]
    public class LoginController:ControllerBase
    {
        private  LoginService loginService;
            public LoginController(LoginService loginService)
        {
            this.loginService = loginService;
        }
        [HttpPost]
        public async Task<IActionResult> Logar([FromBody] LoginDto dto)
        {
            var resposta = await loginService.Logar(dto);
            if (resposta == null)
            {
                return Unauthorized("Usuário ou senha incorretos");
            }
            return Ok(resposta);
        

        }
    }

}
