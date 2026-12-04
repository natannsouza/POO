namespace Filmes
{

    internal class EmprestimoView
    {
        //atributos
        private int _colIni, _colFin, _linIni, _linFin, _colDados, _linDados;
        private List<string> _campos;
        private Tela _tela;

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
            if (qual == "PK")
            {
                Console.SetCursorPosition(_colDados, _linDados);
                emprestimo.Numero = Convert.ToInt32(Console.ReadLine());
            }else if (qual == "ISBN")
            {
                Console.SetCursorPosition(_colDados, _linDados + 2);
                emprestimo.Isbn = Console.ReadLine();
            }else if (qual == "MATRICUlA")
            {
                Console.SetCursorPosition(_colDados, _linDados+3);
                emprestimo.Matricula = Console.ReadLine();
            }else if (qual == "DT")
            {
                emprestimo.DataEmprestimo = DateTime.Today;
                emprestimo.Situacao = "A";

                MostrarDatasESituacao(emprestimo);
            }
        }

        public void MostrarDados(EmprestimoModel emprestimo)
        {
            Console.SetCursorPosition(_colDados, _linDados + 1);
            Console.Write(emprestimo.Numero);
            
            Console.SetCursorPosition(_colDados, _linDados + 2);
            Console.Write(emprestimo.Isbn);
            
            Console.SetCursorPosition(_colDados, _linDados + 3);
            Console.Write(emprestimo.Matricula);

            Console.SetCursorPosition(_colDados, _linDados + 4);
            Console.Write(emprestimo.DataEmprestimo);
            
            MostrarDatasESituacao(emprestimo);
        }

        private void MostrarDatasESituacao(EmprestimoModel emprestimo)
        {
            
        }
        public string Perguntar(string pergunta)
        {
            string resposta  = "";
            Console.SetCursorPosition(_colIni+1, _linIni -1);
            Console.Write(pergunta);
            resposta = Console.ReadLine();
            
            return resposta;
        }
    }
}