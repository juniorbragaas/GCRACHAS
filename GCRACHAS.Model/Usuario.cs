using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GCRACHAS.Model
{
    public class Usuario
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public Guid Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Foto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Senha { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public Guid? IdPessoa { get; set; }
    }
       
}
