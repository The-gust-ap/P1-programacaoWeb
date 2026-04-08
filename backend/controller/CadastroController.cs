using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.application;
using backend.dto;
using backend.models;
using Microsoft.AspNetCore.Mvc;

namespace backend.controller
{
    [ApiController]
    [Route("Cadastro")]
    public class CadastroController:ControllerBase
    {
        private readonly CadastroService service;
        public CadastroController(CadastroService _service)
        {
            service = _service;
        }
        [HttpPost]
        public async Task<IActionResult> cadastrar([FromBody] UsuarioDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var registro = await service.Registrar(dto);
                return Ok(registro);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }
      
    }
}