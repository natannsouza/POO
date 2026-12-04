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
    }
}