using System;
using System.Collections.Generic;
using System.Text;

namespace AppClientes.Entidades
{
    public class Cliente
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public DateTime DataHoraCadastro { get; set; } = DateTime.Now;

        public void SalvarDados()
        {
            var streamWriter = new StreamWriter("C:\\Temp\\clientes.txt", true);

            streamWriter.WriteLine(Id);
            streamWriter.WriteLine(Nome);
            streamWriter.WriteLine(Email);
            streamWriter.WriteLine(Cpf);
            streamWriter.WriteLine(Telefone);
            streamWriter.WriteLine(DataHoraCadastro);
            streamWriter.WriteLine("...");

            streamWriter.Close();
        }
    }
} 