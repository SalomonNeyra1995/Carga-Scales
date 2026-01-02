Imports System.IO
Imports System.Threading
Imports System.Drawing
Imports System.Data
Imports UTILITARIOS
Imports System.Configuration

Module Module1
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
    Dim nombreequipo As String
    ''' <summary>
    ''' Nro de Hir o Grupo son lo mismo
    ''' </summary>
    ''' <remarks></remarks>
    Dim HIR As String
    ''' <summary>
    ''' Nro de Guia Master
    ''' </summary>
    ''' <remarks></remarks>
    Dim Master As String
    ''' <summary>
    ''' Nro de Guia House 
    ''' </summary>
    ''' <remarks></remarks>
    Dim Guia As String
    ''' <summary>
    ''' Destino
    ''' </summary>
    ''' <remarks></remarks>
    Dim Destino As String
    ''' <summary>
    ''' Nombre del archivo
    ''' </summary>
    ''' <remarks></remarks>
    Dim FileName As String
    ''' <summary>
    ''' Ruta del archivo
    ''' </summary>
    ''' <remarks></remarks>
    Dim Path As String
    ''' <summary>
    ''' Numero de Piezas
    ''' </summary>
    ''' <remarks></remarks>
    Dim Piezas As String
    ''' <summary>
    ''' Consignatario
    ''' </summary>
    ''' <remarks></remarks>
    Dim Consignatario As String
    ''' <summary>
    ''' Nro de Manifiesto
    ''' </summary>
    ''' <remarks></remarks>
    Dim Manifiesto As String
    ''' <summary>
    ''' Puerto COM de lectura
    ''' </summary>
    ''' <remarks></remarks>
    Dim PuertoCOM As String


    ' Dim PuertoIng As String
    Public ImpreKilos As String

    Public Sub Ayuda()
        Console.WriteLine("")
        Console.WriteLine("Uso : BalanzaVB.exe [Numero Grupo]@[Master]@[House]@[Destino]@[Ruta]@[Nombre Archivo.scl]@[bultos]@[Consignatario]@[Manifiesto]@[puerto]")
        Console.WriteLine("")
        Console.WriteLine("Opciones :")
        Console.WriteLine("Group number             Hoja de identificacion rapida")
        Console.WriteLine("AWB number               Nro de la guia Master si no se envia enviar NULL")
        Console.WriteLine("HAWB number              Nro de la Guia House si no se envia enviar NULL")
        Console.WriteLine("Destination              Destino del vuelo si no envia enviar NULL")
        Console.WriteLine("Return file – Path       Direccion donde se Generara los Archivos de la balanza")
        Console.WriteLine("                         Ejemplo: C:\Talma\LecturasBalanza")
        Console.WriteLine("Return file – Filename   Puerto de Lectura de la Balanza")
        Console.WriteLine("Pieces                   Cantidad de piezas.")
        Console.WriteLine("Consignee                condignatario de la guia")
        Console.WriteLine("Manifest number.         Numero de manifiesto")
        Console.WriteLine("COM number.              Puerto de Lectura de la Balanza")
        Console.WriteLine("                         Los puertos pueden ser COM1, COM2, COM3, etc")
     

    End Sub
    Dim LogProceso As String
    Dim LogActivo As String
    Dim VariableTemp As String = ""

    Sub Main()
        Console.WriteLine("iniciando Aplicacion")
        Dim cmdLineParams As String() = Environment.GetCommandLineArgs()

        If cmdLineParams.Length > 1 Then
            Dim temp As String
            temp = cmdLineParams(1)
            If temp = "?" Then
                Ayuda()
                Return
            End If
            Dim ParametrosSplit() As String

            'DETERMINAMOS LA CANTIDAD DE PARAMETROS

            For i = 1 To cmdLineParams.Length - 1 Step 1
                VariableTemp = VariableTemp + cmdLineParams(i).ToString() + " "
            Next

            VariableTemp = VariableTemp.Substring(0, VariableTemp.Length - 1)



            'ParametrosSplit = cmdLineParams(1).Split("@")
            ParametrosSplit = VariableTemp.Split("@")


            HIR = IIf(ParametrosSplit(0).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(0).Trim())
            Master = IIf(ParametrosSplit(1).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(1).Trim())
            Guia = IIf(ParametrosSplit(2).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(2).Trim())
            Destino = IIf(ParametrosSplit(3).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(3).Trim())
            ruta = IIf(ParametrosSplit(4).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(4).Trim())
            FileName = IIf(ParametrosSplit(5).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(5).Trim())
            Piezas = IIf(ParametrosSplit(6).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(6).Trim())
            Consignatario = IIf(ParametrosSplit(7).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(7).Trim())
            Manifiesto = IIf(ParametrosSplit(8).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(8).Trim())
            PuertoCOM = IIf(ParametrosSplit(9).ToString().ToUpper().Trim() = "", String.Empty, ParametrosSplit(9).Trim())


            'HIR = ParametrosSplit(0)
            'Master = IIf(ParametrosSplit(1).ToString().ToUpper() = "", "NULL", ParametrosSplit(1))
            'Guia = IIf(ParametrosSplit(2).ToString().ToUpper() = "", "NULL", ParametrosSplit(2))
            'Destino = IIf(ParametrosSplit(3).ToString().ToUpper() = "", "NULL", ParametrosSplit(3))
            'PuertoIng = IIf(ParametrosSplit(4).ToString().ToUpper() = "", "NULL", ParametrosSplit(4))
            'ruta = IIf(ParametrosSplit(5).ToString().ToUpper() = "", "NULL", ParametrosSplit(5))



            'If String.IsNullOrEmpty(HIR) Then
            '    Console.WriteLine("Ingrese el Nro de HIR")
            '    Return
            'End If
            If String.IsNullOrEmpty(PuertoCOM) Then
                Console.WriteLine("Ingrese un Puerto COM")
                Return
            End If
            If String.IsNullOrEmpty(ruta) Then
                Console.WriteLine("ruta invalida")
                Return
            End If
        End If


        LogProceso = "..:: LOG DEL PROCESO DE IMPRESION FECHA ::.."
        LogProceso = LogProceso + "@Copyright (c) 2014, 2014,   All rights reserved. "
        LogProceso = LogProceso + "@======================================================="
        LogProceso = LogProceso + "@Fecha : " + System.DateTime.Now.ToString()
        LogProceso = LogProceso + "@Equipo que ejecuta: " + System.Environment.MachineName
        LogProceso = LogProceso + "@Usuario que Ejecuta: " + System.Environment.UserName
        LogProceso = LogProceso + "@Nombre del Dominio: " + System.Environment.UserDomainName
        LogProceso = LogProceso + "@======================================================="
        LogProceso = LogProceso + "@comando enviados por HERMES: " + VariableTemp.ToString.Replace("@", "|")
        LogProceso = LogProceso + "@======================================================="



        Console.WriteLine("paso 1 ... ok")
        nombreequipo = System.Net.Dns.GetHostName.ToString

        Ports = System.IO.Ports.SerialPort.GetPortNames()
      
        LogProceso = LogProceso + "@" + "2.- Validando Lectura de puertos COM"
        Try
            conectarSerialPort(Ports)
        Catch ex As Exception
            Console.WriteLine("Error al conectarse con los puertos.")
            LogProceso = LogProceso + "@" + "2.(error) Error al conectarse con los puertos.=>" + ex.Message
            Return
        End Try
        Thread.Sleep(300)

        LogProceso = LogProceso + "@" + "3.- Iniciando proceso de Lectura de puertos COM"

        Console.WriteLine("paso 2 ... ok")

        SimulaTimer()
        LogProceso = LogProceso + "@" + "4.- Finaliza captura de peso."
        Console.WriteLine("Finalizo Captura")
        LogProceso = LogProceso + "@" + "5.- Iniciando Proceso de Impresion."
        'Imprimir()
        Console.WriteLine("Imprine etiketa")
        LogProceso = LogProceso + "@" + "6.- Finaliza proceso de Impresion."

        Creacion_log()
        Lanzar_App()

    End Sub
    Public Sub Lanzar_App()


        Dim VaribalesSend As String
        VaribalesSend = HIR + "@" + Master + "@" + Guia + "@" + Destino + "@" + ruta + "@" + FileName + "@" + _
                    Piezas + "@" + Consignatario + "@" + Manifiesto + "@" + PuertoCOM

        If ImpreKilos = "" Then
            Console.WriteLine("7.- el peso no se capturo . Variable" + VaribalesSend)
            LogProceso = LogProceso + "@" + "7.- el peso no se capturo ." + VaribalesSend
            ImpreKilos = "0"
            'Return
        End If


        VaribalesSend = VaribalesSend + "@" + ImpreKilos.Replace("-", "")

      
        LogProceso = LogProceso + "@" + "7.- variables del aplicativo ." + VaribalesSend
        LogProceso = LogProceso + "@" + "8.- ubicacion del aplicativo windows." + ConfigurationManager.AppSettings("PathApp")

        LogProceso = LogProceso + "@" + "9.- Inicialdo aplicativo externo."


        Console.WriteLine("8.- ubicacion del aplicativo windows." + ConfigurationManager.AppSettings("PathApp"))
        Console.WriteLine("9.- Inicialdo aplicativo externo.")

        'System.Diagnostics.Process.Start(ConfigurationManager.AppSettings("PathApp"), VaribalesSend)
        'Return
        'System.Threading.Thread.Sleep(3000)
        Dim startInfo As New ProcessStartInfo()

        startInfo.CreateNoWindow = False
        startInfo.UseShellExecute = False
        startInfo.FileName = ConfigurationManager.AppSettings("PathApp") ' "dcm2jpg.exe"
        startInfo.WindowStyle = ProcessWindowStyle.Normal
        startInfo.Arguments = VaribalesSend

        Dim Proceso = System.Diagnostics.Process.Start(startInfo)


        While Proceso.MainWindowHandle = 0
            System.Threading.Thread.Sleep(10)
        End While

        LanzarAPP.Ejecutar(Proceso.MainWindowHandle)



        'Dim Proceso = System.Diagnostics.Process.Start(ConfigurationManager.AppSettings("PathApp"), VaribalesSend)


    End Sub
  



    Public Sub Creacion_log()
        If File.Exists("C:\ImpresionAlmacen\logProceso.log") = True Then
            File.Delete("C:\ImpresionAlmacen\logProceso.log")
        End If
        Dim logArchivo As New System.IO.StreamWriter("C:\ImpresionAlmacen\logProceso.log")
        Dim LineasLog() As String
        LineasLog = LogProceso.Split("@")
        For Each ch As String In LineasLog
            logArchivo.WriteLine(ch)
        Next

        logArchivo.Close()

    End Sub


    Public Sub ConfigurarMedidasFormulario(ByVal cantidad As Integer, ByVal puertos As String())
        If cantidad > 8 Then
            Console.WriteLine("Existen mas de 8 puertos COM, solo se configurará 8")
            Return
        End If

    End Sub

    Public Sub CrearDirectorioPrincipal()
        Dim dir As New System.IO.DirectoryInfo(ruta)
        If dir.Exists Then
            'En este caso existe el directorio ya puedes crear los ficheros que se quiera con System.IO.FileInfo(dir.FullName & "\filename.ext") borrando solo los .txt

            For Each archivos As String In Directory.GetFiles(ruta, _
                                                  "*.txt", _
                                                  SearchOption.AllDirectories)
                My.Computer.FileSystem.DeleteFile(archivos)
            Next

        Else
            'No existe, asi que lo creamos con el metodo create()
            dir.Create()
        End If
    End Sub

    Public Sub EscribirFicherosporPuerto(ByVal puerto As String, ByVal mensaje As String)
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

        'Dim str As String = ruta + "\" + HIR + "_" + cadenapuerto + ".txt"
        'Dim str As String = ruta + "\" + FileName
        If (mensaje = "No Rec.") Then
            'My.Computer.FileSystem.DeleteFile(str)
            'Return

        End If
        If PuertoCOM = puerto Then
            'Dim sw As New System.IO.StreamWriter(str)
            If mensaje = "" Then
                mensaje = "0000000.0"
            End If
            'mensaje = nombreequipo + "|" + puerto + "|" + mensaje

            ImpreKilos = mensaje
            Console.WriteLine("kilos para etiketa :" + ImpreKilos)

            mensaje = mensaje.PadLeft(9, "0")
            'sw.WriteLine(mensaje)
            'sw.Close()

            Console.WriteLine("Peso : " + mensaje)


        End If

    End Sub
    Dim TextBox1 As String
    Dim TextBox2 As String
    Dim TextBox3 As String
    Dim TextBox4 As String
    Dim TextBox5 As String
    Dim TextBox6 As String
    Dim TextBox7 As String
    Dim TextBox8 As String

    Public Sub SimulaTimer()
        Dim i, cantidad As Integer
        cantidad = IIf(Ports.Length > 8, 8, Ports.Length)
        For i = 0 To cantidad - 1
            Select Case i
                Case 0
                    Try

                        LecturaPuerto(serialPort.ReadExisting(), i)
                        'Computer.FileSystem.DeleteFile(ruta + "\" + cadenapuerto + ".txt")
                    Catch ex As Exception
                    End Try

                Case 1
                    Try
                        LecturaPuerto(serialPort2.ReadExisting(), i)
                    Catch ex As Exception
                    End Try
                Case 2
                    Try
                        LecturaPuerto(serialPort3.ReadExisting(), i)
                        'My.Computer.FileSystem.DeleteFile(ruta + "\" + cadenapuerto + ".txt")
                    Catch ex As Exception
                    End Try
                Case 3
                    Try
                        LecturaPuerto(serialPort4.ReadExisting(), i)
                    Catch ex As Exception
                    End Try

                Case 4
                    Try
                        LecturaPuerto(serialPort5.ReadExisting(), i)
                    Catch ex As Exception
                    End Try

                Case 5
                    Try
                        LecturaPuerto(serialPort6.ReadExisting(), i)
                    Catch ex As Exception
                    End Try

                Case 6
                    Try
                        LecturaPuerto(serialPort7.ReadExisting(), i)
                    Catch ex As Exception
                    End Try

                Case 7
                    Try

                        LecturaPuerto(serialPort8.ReadExisting(), i)
                    Catch ex As Exception
                    End Try

            End Select

        Next
    End Sub

    Public Sub LecturaPuerto(ByVal bufferllegada As String, ByVal posicion As Integer)
        Dim datos2008human, datos2008bytes As String
        datos2008bytes = bufferllegada
        datos2008human = ""
        For intAux As Integer = 1 To Len(datos2008bytes)
            datos2008human = datos2008human & IIf((Asc(Mid(datos2008bytes, intAux, 1))) > 15, Hex(Asc(Mid(datos2008bytes, intAux, 1))), "0" & CStr(Hex(Asc(Mid(datos2008bytes, intAux, 1))))) '& "-"
        Next

        Select Case posicion
            Case 0
                TextBox1 = formato_entero(datos2008human)
            Case 1
                TextBox2 = formato_entero(datos2008human)
            Case 2
                TextBox3 = formato_entero(datos2008human)
            Case 3
                TextBox4 = formato_entero(datos2008human)
            Case 4
                TextBox5 = formato_entero(datos2008human)
            Case 5
                TextBox6 = formato_entero(datos2008human)
            Case 6
                TextBox7 = formato_entero(datos2008human)
            Case 7
                TextBox8 = formato_entero(datos2008human)
        End Select

        EscribirFicherosporPuerto(Ports(posicion), formato_entero(datos2008human))


    End Sub

    Sub conectarSerialPort(ByVal puertos As String())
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
            Console.WriteLine("Error de lectura de puerto " + puertoleido + ".")
            Return
        End Try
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

    Public Sub Imprimir()
        Try


            Dim column As New DataColumn("texto")
            newTabla.Columns.Add(column)

            LogProceso = LogProceso + "@" + " 5.1 .- sacando la extencion del HIR."

            Dim name() As String
            name = HIR.Split(".")


            LogProceso = LogProceso + "@" + " 5.2 .- Nombre del archivo a generar.=>" + name(0).ToString()
            Dim OBJ As New UTILITARIOS.UTIL.IO
            LogProceso = LogProceso + "@" + " 5.3 .- Creando data temporal para imprimir. transitos o normal"

            If Destino.Trim().ToUpper() = "LIM" Then
                GenerarArchivoImpreNormal(name(0).ToString(), Master, Guia, Destino, ImpreKilos)
            Else
                GenerarArchivoImpreTransito(name(0).ToString(), Master, Guia, Destino, ImpreKilos)
            End If

            LogProceso = LogProceso + "@" + " 5.4 .- Creando el archivo a imprimir en C:\ImpresionAlmacen."

            If Directory.Exists("C:\ImpresionAlmacen\") = False Then
                Directory.CreateDirectory("C:\ImpresionAlmacen\")
            End If
            OBJ.GenerarPlanoSinCab("C:\ImpresionAlmacen\", newTabla, "", "Almacen", False)
            LogProceso = LogProceso + "@" + " 5.5 .- Iniciando proceso de impresion."
            printArt("C:\ImpresionAlmacen\Almacen.txt")
            newTabla = New DataTable()
        Catch ex As Exception

        End Try


    End Sub



    Dim newTabla As New DataTable


    Public Sub GenerarArchivoImpreTransito(ByVal sHIR As String, ByVal sMaster As String, ByVal sHouse As String, ByVal sDestino As String, ByVal KilosBarra As String)
        Dim oFila As DataRow
        oFila = newTabla.NewRow

        If (sMaster = "NULL") Then
            sMaster = ""
        Else
            sMaster = sMaster.Substring(sMaster.Length - 4, 4)
        End If

        If (sHouse = "NULL") Then
            sHouse = ""

        Else
            sHouse = sHouse.Substring(sHouse.Length - 8, 8)
        End If



        newFilaRow(newTabla, "texto", "^XA~TA000~JSN^LT0^MNW^MTT^PON^PMN^LH0,0^JMA^PR5,5~SD10^JUS^LRN^CI0^XZ")
        newFilaRow(newTabla, "texto", "^XA")
        newFilaRow(newTabla, "texto", "^MMT")
        newFilaRow(newTabla, "texto", "^PW807")
        newFilaRow(newTabla, "texto", "^LL1215")
        newFilaRow(newTabla, "texto", "^LS0")
        newFilaRow(newTabla, "texto", "^BY2,3,353^FT149,414^B3N,N,,Y,N")
        newFilaRow(newTabla, "texto", "^FD" + sHIR + "^FS")
        newFilaRow(newTabla, "texto", "^FT41,1033^A0N,273,192^FH\^FD" + sHouse + "^FS")
        newFilaRow(newTabla, "texto", "^FT36,766^A0N,404,393^FH\^FD" + sMaster + "^FS")
        newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS")
        newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\^FD" + sDestino + "^FS")
        newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\^FD" + KilosBarra + "^FS")
        newFilaRow(newTabla, "texto", "^FT50,1132^A0N,51,35^FH\^FD" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "^FS")
        newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS")
        newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS")
        newFilaRow(newTabla, "texto", "^FO40,461^GB751,0,1^FS")
        newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS")
        newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS")
        newFilaRow(newTabla, "texto", "^FO40,807^GB751,0,1^FS")
        newFilaRow(newTabla, "texto", "^LRY^FO40,462^GB751,0,344^FS^LRN")
        newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ")




    End Sub
    Public Sub GenerarArchivoImpreNormal(ByVal sHIR As String, ByVal sMaster As String, ByVal sHouse As String, ByVal sDestino As String, ByVal KilosBarra As String)
        Dim oFila As DataRow
        oFila = newTabla.NewRow

        If (sMaster = "NULL") Then
            sMaster = ""
        Else
            sMaster = sMaster.Substring(sMaster.Length - 4, 4)
        End If

        If (sHouse = "NULL") Then
            sHouse = ""

        Else
            sHouse = sHouse.Substring(sHouse.Length - 8, 8)
        End If



        newFilaRow(newTabla, "texto", "^XA~TA000~JSN^LT0^MNW^MTT^PON^PMN^LH0,0^JMA^PR5,5~SD10^JUS^LRN^CI0^XZ")
        newFilaRow(newTabla, "texto", "^XA")
        newFilaRow(newTabla, "texto", "^MMT")
        newFilaRow(newTabla, "texto", "^PW807")
        newFilaRow(newTabla, "texto", "^LL1215")
        newFilaRow(newTabla, "texto", "^LS0")
        newFilaRow(newTabla, "texto", "^BY2,3,353^FT149,414^B3N,N,,Y,N")
        newFilaRow(newTabla, "texto", "^FD" + sHIR + "^FS")
        newFilaRow(newTabla, "texto", "^FT41,1033^A0N,273,192^FH\^FD" + sHouse + "^FS")
        newFilaRow(newTabla, "texto", "^FT36,766^A0N,404,393^FH\^FD" + sMaster + "^FS")
        newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS")
        newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\^FD" + sDestino + "^FS")
        newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\^FD" + KilosBarra + "^FS")
        newFilaRow(newTabla, "texto", "^FT50,1132^A0N,51,35^FH\^FD" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "^FS")
        newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS")
        newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS")
        newFilaRow(newTabla, "texto", "^FO40,461^GB751,0,1^FS")
        newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS")
        newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS")
        newFilaRow(newTabla, "texto", "^FO40,807^GB751,0,1^FS")
        newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ")




    End Sub

    Public Sub newFilaRow(ByVal oTabla As DataTable, ByVal Column As String, ByVal TextoTable As String)
        Dim oFila As DataRow = oTabla.NewRow
        oFila(Column) = TextoTable
        oTabla.Rows.Add(oFila)
        oFila = oTabla.NewRow()
    End Sub

    Dim fileToPrint As StreamReader
    Dim printFont As Font
    Dim printDocument1 As New System.Drawing.Printing.PrintDocument()



    Public Sub printArt(ByVal Ruta As String)
        LogProceso = LogProceso + "@" + " 5.6 .- Estableciondo Tipos de letras a imprimir (Arial)."
        AddHandler printDocument1.PrintPage, AddressOf PrintDocument1_PrintPage


        fileToPrint = New System.IO.StreamReader(Ruta)
        printFont = New System.Drawing.Font("Arial", 10)
        LogProceso = LogProceso + "@" + " 5.7 .- Creando el Hilo de Ejecucion a la impresora"
        printDocument1.Print()
        fileToPrint.Close()
    End Sub

    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Try
            Dim linesPerPage As Single = 0
            Dim yPos As Single = 0
            Dim count As Integer = 0
            Dim leftMargin As Single = e.MarginBounds.Left
            Dim topMargin As Single = e.MarginBounds.Top
            Dim line As String = Nothing
            linesPerPage = e.MarginBounds.Height / printFont.GetHeight(e.Graphics)
            While count < linesPerPage
                line = fileToPrint.ReadLine()
                If line Is Nothing Then
                    Exit While
                End If
                yPos = topMargin + count * printFont.GetHeight(e.Graphics)
                e.Graphics.DrawString(line, printFont, Brushes.Black, leftMargin, _
                   yPos, New StringFormat())
                count += 1
            End While
            If Not (line Is Nothing) Then
                e.HasMorePages = True
            End If
            LogProceso = LogProceso + "@" + " 5.8 .- Finalizo el Hilo de Ejecucion a la impresora sin problema"
        Catch ex As Exception
            LogProceso = LogProceso + "@" + " 5.8 (Error) .- Error en la Ejecucion del Hilo.==>" + ex.Message
        End Try

    End Sub


End Module
