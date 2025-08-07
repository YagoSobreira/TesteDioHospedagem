using System;
using System.Collections.Generic;

namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }
        public Suite Suite { get; set; }
        public int DiasReservados { get; set; }

        public Reserva() { }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            // Verifica se a suíte foi previamente cadastrada
            if (Suite == null)
                throw new Exception("Suíte não cadastrada. Cadastre a suíte primeiro.");
            
            // Verifica se a capacidade é suficiente
            if (Suite.Capacidade >= hospedes.Count)
            {
                Hospedes = hospedes;
            }
            else
            {
                throw new Exception($"Capacidade da suíte insuficiente. Capacidade: {Suite.Capacidade}, Hóspedes: {hospedes.Count}");
            }
        }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            // Retorna 0 se não houver hóspedes
            return Hospedes?.Count ?? 0;
        }

        public decimal CalcularValorDiaria()
        {
            // Verifica se a suíte foi cadastrada
            if (Suite == null)
                throw new Exception("Suíte não cadastrada. Impossível calcular valor.");
            
            decimal valor = DiasReservados * Suite.ValorDiaria;

            // Aplica desconto de 10% para estadias >= 10 dias
            if (DiasReservados >= 10)
            {
                valor *= 0.90M; // Equivalente a 10% de desconto
            }

            return valor;
        }
    }
}