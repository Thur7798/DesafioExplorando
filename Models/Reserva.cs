using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioExplorando.Models
{
    public class Reserva
    {
        public Reserva()
        {

        }
        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }
        public List<Pessoa> Hospedes { get; set; }
        public Suite suite { get; set; }

        private int _diasReservados;
        public int DiasReservados
        {
            get => _diasReservados;
            set
            {
                if (value < 1)
                {
                    throw new ArgumentException("A quantidade de dias reservados deve ser pelo menos 1.");
                }
                _diasReservados = value;
            }
        }

        public void cadastrarSuite(Suite suite)
        {
            this.suite = suite;
        }

        public void cadastrarHospedes(List<Pessoa> hospedes)
        {
            if (hospedes.Count == 0)
            {
                throw new ArgumentException("É necessário cadastrar pelo menos um hóspede.");
            }
            this.Hospedes = hospedes;
        }

        public decimal calcularValorDiaria()
        {
            decimal valorDiaria = suite.ValorDiaria * DiasReservados;
            if (DiasReservados >= 10)
            {
                valorDiaria *= 0.9m; // Aplicando 10% de desconto
            }
            return valorDiaria;
        }
    }
}