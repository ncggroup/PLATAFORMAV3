Namespace Features.Atenciones
    Public NotInheritable Class AtencionRecord
        Public Sub New(cuenta As String, fua As String, paciente As String, fecha As DateOnly, servicio As String, estado As String, observaciones As String, periodo As String, prestacion As String, totalPagar As Decimal, tipoAtencion As String, contrato As String, historia As String, fechaNacimiento As String, documento As String, horaEgreso As String)
            Me.Cuenta = cuenta
            Me.Fua = fua
            Me.Paciente = paciente
            Me.Fecha = fecha
            Me.Servicio = servicio
            Me.Estado = estado
            Me.Observaciones = observaciones
            Me.Periodo = periodo
            Me.Prestacion = prestacion
            Me.TotalPagar = totalPagar
            Me.TipoAtencion = tipoAtencion
            Me.Contrato = contrato
            Me.Historia = historia
            Me.FechaNacimiento = fechaNacimiento
            Me.Documento = documento
            Me.HoraEgreso = horaEgreso
        End Sub

        Public ReadOnly Property Cuenta As String
        Public ReadOnly Property Fua As String
        Public ReadOnly Property Paciente As String
        Public ReadOnly Property Fecha As DateOnly
        Public ReadOnly Property Servicio As String
        Public ReadOnly Property Estado As String
        Public ReadOnly Property Observaciones As String
        Public ReadOnly Property Periodo As String
        Public ReadOnly Property Prestacion As String
        Public ReadOnly Property TotalPagar As Decimal
        Public ReadOnly Property TipoAtencion As String
        Public ReadOnly Property Contrato As String
        Public ReadOnly Property Historia As String
        Public ReadOnly Property FechaNacimiento As String
        Public ReadOnly Property Documento As String
        Public ReadOnly Property HoraEgreso As String
    End Class
End Namespace
