namespace Filmes
{

    internal class EmprestimoView
    {
        //atributos
        private int _colIni, _colFin, _linIni, _linFin, _colDados, _linDados;
        private List<string> _campos;

        public EmprestimoView()
        {
            _campos = new List<string>();

            _campos.Add("Numero:                 ");
            _campos.Add("ISBN:                   ");
            _campos.Add("Matricula:              ");
            _campos.Add("Data emprestimo:        ");
          

            _colIni = 18;
            _linIni = 4;

            _colFin = _colIni + _campos[0].Length + 1 + 30;
            _linFin = _linIni + _campos.Count + 1 + 2;

            _colDados = _colIni + _campos[0].Length + 1;
            _linDados = _linIni + 2;
        }

        public void MostrarFormulario()
        {

        }

        public EmprestimoModel EntrarDados(string qual, EmprestimoModel emprestimo)
        {
            return emprestimo;
        }

        public void MostrarDados(EmprestimoModel emprestimo)
        {
            
        }

        public string Perguntar(string resposta)
        {
            return resposta;
        }
    }
}