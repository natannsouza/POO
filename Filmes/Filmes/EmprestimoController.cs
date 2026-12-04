namespace Filmes;

public class EmprestimoController
{
    //atributos
    private List<EmprestimoModel> _colecaoEmprestimos;
    private int _posicao;


    private ClienteController _clienteController;
    private FilmeController _filmeController;


    public EmprestimoController(ClienteController clienteController, FilmeController filmeController)
    {
        _clienteController = clienteController;
        _filmeController = filmeController;

        _colecaoEmprestimos = new List<EmprestimoModel>();

        _colecaoEmprestimos.Add(new EmprestimoModel());
    }

    private bool Buscar(int numero)
    {
        bool encontrei = false;
        for (int i = 0; i < _colecaoEmprestimos.Count; i++)
        {
            if (_colecaoEmprestimos[i].Numero == numero)
            {
                _posicao = i;
                encontrei = true;
                break;
            }
        }
        return encontrei;
    }

    private bool ExisteEmprestimoAtivoDoLivro(string isbn)
    {
        bool existe = false;
        for (int i = 0; i < _colecaoEmprestimos.Count; i++)
        {
            if (_colecaoEmprestimos[i].Isbn == isbn && _colecaoEmprestimos[i].Situacao == "A")
            {
                existe = true;
                break;
            }
        }

        return existe;
    }

    public void ExecutarCRUD()
    {
        EmprestimoView view = new EmprestimoView();
        EmprestimoModel emprestimo = new EmprestimoModel();
        string resp;
        string titulo, nome;
        view.MostrarFormulario();


        view.EntrarDados("PK", emprestimo);


        bool achei = Buscar(emprestimo.Numero);

        if (!achei)
        {
            resp = view.Perguntar("Numeor nao encontrado, deseja cadastrar? S/N");
            if (resp.ToLower() == "s")
            {
                view.EntrarDados("ISBN", emprestimo);
                titulo = _filmeController.ConsultarTitulo(emprestimo.Isbn);
                if (titulo == null)
                {
                    view.Perguntar("ISBN nao encontrado");
                }
                else
                {
                    view.MostrarTitulo(titulo);
                    if (ExisteEmprestimoAtivoDoLivro(emprestimo.Isbn))
                    {
                        view.Perguntar("Livro já emprestado! cadastro cancelado");
                    }
                    else
                    {
                        view.EntrarDados("MATRICULA", emprestimo);
                        nome = _clienteController.ConsultarNome(emprestimo.Matricula);
                    }
                }
            }
           
        }
    }
}