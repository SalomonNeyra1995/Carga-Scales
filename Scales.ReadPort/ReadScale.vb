Imports System.IO
Imports System.Threading
Imports System.Drawing
Imports System.Data
Imports System.Configuration



Public Class ReadScale

    Dim ruta As String
    Dim serialPort As New IO.Ports.SerialPort
    Dim serialPort2 As New IO.Ports.SerialPort
    Dim serialPort3 As New IO.Ports.SerialPort
    Dim serialPort4 As New IO.Ports.SerialPort
    Dim serialPort5 As New IO.Ports.SerialPort
    Dim serialPort6 As New IO.Ports.SerialPort
    Dim serialPort7 As New IO.Ports.SerialPort
    Dim serialPort8 As New IO.Ports.SerialPort
    Dim Ports As String()
    Dim ResultadoKilos As String = "00.0"
    Private Shared logger As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub


    Public Function ReadPort(ByVal PuertoCOM As String) As String
        Ports = System.IO.Ports.SerialPort.GetPortNames()
        Try
            conectarSerialPort(Ports)
        Catch ex As Exception
            Throw New ArgumentException("Error al conectarse con los puertos." + PuertoCOM + " - " + ex.Message)
        End Try
        Thread.Sleep(100)
        SimulaTimer(PuertoCOM)
        Return ResultadoKilos
    End Function


    Private Sub conectarSerialPort(ByVal puertos As String())
        Dim i As Integer
        Dim cantidad As Integer
        cantidad = IIf(puertos.Length > 8, 8, puertos.Length)
        Dim puertoleido As String = ""
        Try
            'establece los parametros iniciales del serialPort
            For i = 0 To cantidad - 1
                Select Case i
                    Case 0
                        With serialPort
                            .PortName = puertos(i)
                            .BaudRate = 9600
                            .Parity = IO.Ports.Parity.None
                            .DataBits = 8
                            .StopBits = IO.Ports.StopBits.One
                        End With
                        puertoleido = puertos(i)
                        'abre el serialPort
                        serialPort.Open()
                        'limpio puerto
                        serialPort.DiscardInBuffer()

                    Case 1
                        With serialPort2
                            .PortName = puertos(i)
                            .BaudRate = 9600
                            .Parity = IO.Ports.Parity.None
                            .DataBits = 8
                            .StopBits = IO.Ports.StopBits.One
                        End With
                        puertoleido = puertos(i)
                        'abre el serialPort
                        serialPort2.Open()
                        'limpio puerto
                        serialPort2.DiscardInBuffer()

                    Case 2
                        puertoleido = puertos(i)
                        With serialPort3
                            .PortName = puertos(i)
                            .BaudRate = 9600
                            .Parity = IO.Ports.Parity.None
                            .DataBits = 8
                            .StopBits = IO.Ports.StopBits.One
                        End With
                        'abre el serialPort
                        serialPort3.Open()
                        'limpio puerto
                        serialPort3.DiscardInBuffer()

                    Case 3
                        puertoleido = puertos(i)
                        With serialPort4
                            .PortName = puertos(i)
                            .BaudRate = 9600
                            .Parity = IO.Ports.Parity.None
                            .DataBits = 8
                            .StopBits = IO.Ports.StopBits.One
                        End With
                        'abre el serialPort
                        serialPort4.Open()
                        'limpio puerto
                        serialPort4.DiscardInBuffer()

                    Case 4
                        puertoleido = puertos(i)
                        With serialPort5
                            .PortName = puertos(i)
                            .BaudRate = 9600
                            .Parity = IO.Ports.Parity.None
                            .DataBits = 8
                            .StopBits = IO.Ports.StopBits.One
                        End With
                        'abre el serialPort
                        serialPort5.Open()
                        'limpio puerto
                        serialPort5.DiscardInBuffer()

                    Case 5
                        puertoleido = puertos(i)
                        With serialPort6
                            .PortName = puertos(i)
                            .BaudRate = 9600
                            .Parity = IO.Ports.Parity.None
                            .DataBits = 8
                            .StopBits = IO.Ports.StopBits.One
                        End With
                        'abre el serialPort
                        serialPort6.Open()
                        'limpio puerto
                        serialPort6.DiscardInBuffer()

                    Case 6
                        puertoleido = puertos(i)
                        With serialPort7
                            .PortName = puertos(i)
                            .BaudRate = 9600
                            .Parity = IO.Ports.Parity.None
                            .DataBits = 8
                            .StopBits = IO.Ports.StopBits.One
                        End With
                        'abre el serialPort
                        serialPort7.Open()
                        'limpio puerto
                        serialPort7.DiscardInBuffer()

                    Case 7
                        puertoleido = puertos(i)
                        With serialPort8
                            .PortName = puertos(i)
                            .BaudRate = 9600
                            .Parity = IO.Ports.Parity.None
                            .DataBits = 8
                            .StopBits = IO.Ports.StopBits.One
                        End With
                        'abre el serialPort
                        serialPort8.Open()
                        'limpio puerto
                        serialPort8.DiscardInBuffer()

                End Select
            Next

        Catch ex As Exception
            Throw New Exception("Error de lectura de puerto " + puertoleido + ".")
            Return
        End Try
    End Sub

    Public Sub SimulaTimer(ByVal PuertoCOM As String)
        Dim i, cantidad As Integer
        cantidad = IIf(Ports.Length > 8, 8, Ports.Length)
        For i = 0 To cantidad - 1
            Select Case i
                Case 0
                    Try
                        LecturaPuerto(serialPort.ReadExisting(), i, PuertoCOM)
                        serialPort.Close()
                    Catch ex As Exception
                    End Try

                Case 1
                    Try
                        LecturaPuerto(serialPort2.ReadExisting(), i, PuertoCOM)
                        serialPort2.Close()
                    Catch ex As Exception
                    End Try
                Case 2
                    Try
                        LecturaPuerto(serialPort3.ReadExisting(), i, PuertoCOM)
                        serialPort3.Close()
                        'My.Computer.FileSystem.DeleteFile(ruta + "\" + cadenapuerto + ".txt")
                    Catch ex As Exception
                    End Try
                Case 3
                    Try
                        LecturaPuerto(serialPort4.ReadExisting(), i, PuertoCOM)
                        serialPort4.Close()
                    Catch ex As Exception
                    End Try

                Case 4
                    Try
                        LecturaPuerto(serialPort5.ReadExisting(), i, PuertoCOM)
                        serialPort5.Close()
                    Catch ex As Exception
                    End Try

                Case 5
                    Try
                        LecturaPuerto(serialPort6.ReadExisting(), i, PuertoCOM)
                        serialPort6.Close()
                    Catch ex As Exception
                    End Try

                Case 6
                    Try
                        LecturaPuerto(serialPort7.ReadExisting(), i, PuertoCOM)
                        serialPort7.Close()
                    Catch ex As Exception
                    End Try

                Case 7
                    Try

                        LecturaPuerto(serialPort8.ReadExisting(), i, PuertoCOM)
                        serialPort8.Close()
                    Catch ex As Exception
                    End Try

            End Select
        Next

    End Sub

    Public Sub LecturaPuerto(ByVal bufferllegada As String, ByVal posicion As Integer, ByVal PuertoCOM As String)
        Dim datos2008human, datos2008bytes As String
        datos2008bytes = bufferllegada
        datos2008human = ""
        For intAux As Integer = 1 To Len(datos2008bytes)
            datos2008human = datos2008human & IIf((Asc(Mid(datos2008bytes, intAux, 1))) > 15, Hex(Asc(Mid(datos2008bytes, intAux, 1))), "0" & CStr(Hex(Asc(Mid(datos2008bytes, intAux, 1))))) '& "-"
        Next
        EscribirFicherosporPuerto(Ports(posicion), formato_entero(datos2008human), PuertoCOM)
    End Sub

    Public Function formato_entero(ByVal cadena As String) As String

        Dim negativo, positivo, indice_decimal As Integer
        Dim lecturacadena, construccionpeso, cadena_retorno As String
        Dim conv_decimal As Decimal

        Dim _separadorDecimal As String

        _separadorDecimal = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator

        positivo = cadena.IndexOf("B")
        negativo = cadena.IndexOf("D")
        If (positivo > 0) Then
            lecturacadena = cadena.Substring(positivo + 1, 24)
        ElseIf (negativo > 0) Then
            lecturacadena = cadena.Substring(negativo + 1, 24)
        Else
            Return "No Rec."
            Exit Function
        End If
        construccionpeso = lecturacadena.Substring(3, 1) _
                            + lecturacadena.Substring(5, 1) _
                            + lecturacadena.Substring(7, 1) _
                            + lecturacadena.Substring(9, 1) _
                            + _separadorDecimal + lecturacadena.Substring(11, 1) _
                            + lecturacadena.Substring(15, 1)

        ' construccionpeso = IIf(construccionpeso.Substring(construccionpeso.Length - 1, 1) = 0, construccionpeso.Substring(0, construccionpeso.Length - 2), construccionpeso)
        conv_decimal = Convert.ToDecimal(construccionpeso)
        cadena_retorno = conv_decimal.ToString()
        cadena_retorno = cadena_retorno.Replace(",", ".")

        indice_decimal = cadena_retorno.IndexOf(".")
        If indice_decimal = -1 Then
            cadena_retorno = cadena_retorno + ".0"
        End If

        If (negativo > 0) Then
            cadena_retorno = "-" + cadena_retorno
        End If

        cadena_retorno = cadena_retorno ' + " kg"
        cadena_retorno = cadena_retorno.Substring(0, cadena_retorno.Length - 1)
        Return cadena_retorno

    End Function
    Public Sub EscribirFicherosporPuerto(ByVal puerto As String, ByVal mensaje As String, ByVal PuertoCOM As String)
        Dim index, cadenapuerto As String
        cadenapuerto = ""
        Dim i, num As Integer
        For i = 0 To puerto.Length - 1
            index = puerto.Substring(i, 1)
            Try
                num = Convert.ToInt32(index)
                cadenapuerto = cadenapuerto + "_" + index
            Catch ex As Exception
                cadenapuerto = cadenapuerto + index
            End Try
        Next

        If (mensaje = "No Rec.") Then
            Return
        End If

        If PuertoCOM = puerto Then
            If mensaje = "" Then
                mensaje = "0000000.0"
            End If
            ResultadoKilos = mensaje.Replace("-", "")
            Return
        End If

    End Sub


End Class
