using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_MVC_Medicamento
{
    class Medicamento
    {
        //Propriedades
        private int _id;
        private string _nome;
        private string _laboratorio;
        private Queue<Lote> _lotes;

        //Construtores
        public Medicamento()
        {
            Lotes = new Queue<Lote>();
        }

        public Medicamento(int id, string nome, string laboratorio)
        {
            Id = id;
            Nome = nome;
            Laboratorio = laboratorio;
            Lotes = new Queue<Lote>();
        }

        //Getters e Setters
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        public string Laboratorio
        {
            get { return _laboratorio; }
            set { _laboratorio = value; }
        }

        public Queue<Lote> Lotes
        {
            get { return _lotes; }
            set { _lotes = value; }
        }

        //Metodos Publicos


    }
}
