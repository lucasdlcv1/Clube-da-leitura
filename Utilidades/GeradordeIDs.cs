namespace ClubeDaLeitura.ConsoleApp.Utilidades;

public static class GeradorDeIDs
{
    private static int contador = 0;
    private static int contadorRevistas = 0;

    public static int GerarID()
    {
        contador++;
        return contador;
    }

    public static int ObterIdRevista()
    {
        contadorRevistas++;
        return contadorRevistas;
    }

}

