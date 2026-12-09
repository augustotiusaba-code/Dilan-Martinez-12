/// <summary>Datos de un trabajo de impresión (propiedades de solo lectura).</summary>
public class TrabajoImpresion
{
    public int Codigo { get; }
    public string Usuario { get; }
    public string Documento { get; }
    public int Paginas { get; }

    public TrabajoImpresion(int codigo, string usuario, string documento, int paginas)
    {
        Codigo = codigo;
        Usuario = usuario;
        Documento = documento;
        Paginas = paginas;
    }

    /// <summary>Representación del trabajo para imprimirlo en consola.</summary>
    public override string ToString()
    {
        return $"Trabajo {Codigo} | {Usuario} | {Documento} | {Paginas} páginas";
    }
}
