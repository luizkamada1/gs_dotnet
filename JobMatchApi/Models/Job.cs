namespace JobMatchApi.Models;

/// <summary>
/// Representa uma vaga de emprego na plataforma, usada para demonstrar boas práticas REST.
/// </summary>
public class Job
{
    public int Id { get; set; }

    /// <summary>
    /// Título da vaga (ex: Desenvolvedor .NET Júnior)
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Descrição breve da vaga.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Lista de habilidades/competências requeridas (campo simples para exemplo).
    /// </summary>
    public string? RequiredSkills { get; set; }

    /// <summary>
    /// Modelo de trabalho (Presencial, Remoto, Híbrido).
    /// </summary>
    public string? WorkMode { get; set; }

    /// <summary>
    /// Localização da vaga (cidade/estado ou país).
    /// </summary>
    public string? Location { get; set; }
}
