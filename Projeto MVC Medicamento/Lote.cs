using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_MVC_Medicamento
{
    class Lote
    {
        //Propriedades
        private int _id;
        private int _qtde;
        private DateTime _venc;

        //Construtor
        public Lote()
        {

        }

        public Lote(int id, int qtde, DateTime venc)
        {
            Id = id;
            Qtde = qtde;
            Venc = venc;
        }

        //Getters e Setters
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int Qtde
        {
            get { return _qtde; }
            set { _qtde = value; }
        }
        public DateTime Venc
        {
            get { return _venc; }
            set { _venc = value; }
        }

        //Metodos Publicos
        public override string ToString()
        {
            return $"{Id} - {Qtde} - {Venc}";
        }

    }
}
