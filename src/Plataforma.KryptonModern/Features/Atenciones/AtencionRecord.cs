namespace Plataforma.KryptonModern.Features.Atenciones;

public sealed record AtencionRecord(
    string Cuenta,
    string Fua,
    string Paciente,
    DateOnly Fecha,
    string Servicio,
    string Estado,
    string Observaciones,
    string Periodo,
    string Prestacion,
    decimal TotalPagar,
    string TipoAtencion,
    string Contrato,
    string Historia,
    string FechaNacimiento,
    string Documento,
    string HoraEgreso);
