namespace ListaDeCompras.ConsoleApp.Utilidades;

public static class GeradorIds
{
    private static int contadorIdsCategoria = 1;
    private static int contadorIdsProduto = 1;
    public static int ObterIdsCategoria()
    {
        return contadorIdsCategoria++;
    }
    public static int ObterIdsProduto()
    {
        return contadorIdsProduto++;
    }

}
