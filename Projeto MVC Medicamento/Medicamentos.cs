using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_MVC_Medicamento
{
    class Medicamentos
    {
        //Propriedades
        private List<Medicamento> _listaMedicamentos;

        //Construtores
        public Medicamentos()
        {
            ListaMedicamentos = new List<Medicamento>();
        }

        //Getters e Setters
        public List<Medicamento> ListaMedicamentos
        {
            get { return _listaMedicamentos; }
            set { _listaMedicamentos = value; }
        }

        //Metodos Publicos


    }
}
