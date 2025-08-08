using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioExplorando.Models
{
    public class Suite
    {
        public Suite() { }
        public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
        {
            TipoSuite = tipoSuite;
            Capacidade = capacidade;
            ValorDiaria = valorDiaria;
        }
        private string _tipoSuite;
        private int _capacidade;
        private decimal _valorDiaria;
        public string TipoSuite
        {
            get => _tipoSuite;
            set
            {
                if (value == "")
                {
                    throw new ArgumentException("Tipo de suíte não pode ser vazio.");
                }
                _tipoSuite = value;
            }

        }
        public int Capacidade
        {
            get => _capacidade;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Capacidade deve ser maior que zero.");
                }
                _capacidade = value;
            }
        }
        public decimal ValorDiaria
        {
            get => _valorDiaria;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Valor da diária não pode ser negativo.");
                }
                _valorDiaria = value;
            }
        }

    }
}