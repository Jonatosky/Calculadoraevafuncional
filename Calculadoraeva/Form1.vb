Public Class Form1

    ' Variables globales
    Private valor1 As Double = 0
    Private valor2 As Double = 0
    Private operacion As String = ""
    Private resultado As Double = 0

    ' ============= BOTONES NUMÉRICOS =============
    Private Sub AgregarNumero(sender As Object, e As EventArgs) _
        Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click,
                btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click

        Dim boton As Button = CType(sender, Button)
        txtDisplay.Text &= boton.Text
    End Sub

    ' ============= BOTONES DE OPERACIÓN =============
    Private Sub SeleccionarOperacion(sender As Object, e As EventArgs) _
        Handles btnSuma.Click, btnResta.Click, btnMult.Click, btnDiv.Click

        If txtDisplay.Text = "" Then
            MessageBox.Show("Primero ingresa un número", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        valor1 = Val(txtDisplay.Text)
        Dim boton As Button = CType(sender, Button)
        operacion = boton.Text
        txtDisplay.Clear()
    End Sub

    ' ============= BOTÓN "=" CALCULAR RESULTADO =============
    Private Sub btnIgual_Click(sender As Object, e As EventArgs) Handles btnIgual.Click
        Try
            If txtDisplay.Text = "" Then
                MessageBox.Show("Ingrese un número para continuar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            valor2 = Val(txtDisplay.Text)

            Select Case operacion
                Case "+"
                    resultado = valor1 + valor2
                Case "-"
                    resultado = valor1 - valor2
                Case "*"
                    resultado = valor1 * valor2
                Case "/"
                    If valor2 = 0 Then
                        MessageBox.Show("No se puede dividir entre cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                    resultado = valor1 / valor2
                Case Else
                    MessageBox.Show("Selecciona una operación", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
            End Select

            txtDisplay.Text = resultado.ToString()

        Catch ex As Exception
            MessageBox.Show("Error en el cálculo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============= BOTÓN "C" LIMPIAR =============
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtDisplay.Clear()
        valor1 = 0
        valor2 = 0
        resultado = 0
        operacion = ""
    End Sub

End Class
