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
}