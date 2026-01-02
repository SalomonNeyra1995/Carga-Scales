Public Class LanzarAPP
    <System.Runtime.InteropServices.DllImport("user32.dll")> _
    Private Shared Function ShowWindow(ByVal hWnd As System.IntPtr, ByVal nCmdShow As Integer) As Integer
    End Function

    <System.Runtime.InteropServices.DllImport("user32.dll")> _
    Private Shared Function SetForegroundWindow(ByVal hWnd As System.IntPtr) As Boolean
    End Function

    Private Const SW_SHOWMAXIMIZED As Integer = 3
    Private Const SW_SHOWNORMAL As Integer = 1


    Public Shared Sub Ejecutar(ByVal hWnd As System.IntPtr)

        Try

        
        'Le indico al SO que será la vantana Foreground

        'ts.Start()


        'Muestro la ventana
            SetForegroundWindow(hWnd)

            ' ShowWindow(hWnd, 0)

        Catch ex As Exception
            Console.WriteLine(ex.Message)
        End Try
    End Sub

End Class
