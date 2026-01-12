Public Class Form1
    Dim partida As C3EnRatlla
    Dim nPartidesJugades As Integer = 0
    Private Sub btnIniciJoc_Click(sender As Object, e As EventArgs) Handles btnIniciJoc.Click

        'Perpeto que es pugui clicar sobre les labels
        lblCasellaAA.Enabled = True
        lblCasellaAB.Enabled = True
        lblCasellaAC.Enabled = True
        lblCasellaBA.Enabled = True
        lblCasellaBB.Enabled = True
        lblCasellaBC.Enabled = True
        lblCasellaCA.Enabled = True
        lblCasellaCB.Enabled = True
        lblCasellaCC.Enabled = True
        'creo la partida de 3 en ratlla
        partida = New C3EnRatlla
        partida.Jugador = "X"
        'Un cop amb la partida creada aprofito per buidar el que hi hagi a la vista a partir de la funció d'acutalitzarVista
        partida.actualitzarVista()
        'Desabilito el botó ja que ja estem jugant
        btnIniciJoc.Enabled = False
    End Sub
    Public Sub acabaPartida()
        'Activo el boto per tornar a fer una altra partida i deshabilito les caselles fins que no es torni a preme el boto
        btnIniciJoc.Enabled = True

        lblCasellaAA.Enabled = False
        lblCasellaAB.Enabled = False
        lblCasellaAC.Enabled = False
        lblCasellaBA.Enabled = False
        lblCasellaBB.Enabled = False
        lblCasellaBC.Enabled = False
        lblCasellaCA.Enabled = False
        lblCasellaCB.Enabled = False
        lblCasellaCC.Enabled = False
        nPartidesJugades = nPartidesJugades + 1
        lblTotalPartides.Text = CInt(nPartidesJugades)
    End Sub

    Private Sub lblCasellaAA_Click(sender As Object, e As EventArgs) Handles lblCasellaAA.Click
        partida.moviment(0, 0)
    End Sub

    Private Sub lblCasellaBA_Click(sender As Object, e As EventArgs) Handles lblCasellaBA.Click
        partida.moviment(1, 0)
    End Sub

    Private Sub lblCasellaCA_Click(sender As Object, e As EventArgs) Handles lblCasellaCA.Click
        partida.moviment(2, 0)
    End Sub

    Private Sub lblCasellaAB_Click(sender As Object, e As EventArgs) Handles lblCasellaAB.Click
        partida.moviment(0, 1)
    End Sub

    Private Sub lblCasellaBB_Click(sender As Object, e As EventArgs) Handles lblCasellaBB.Click
        partida.moviment(1, 1)
    End Sub

    Private Sub lblCasellaCB_Click(sender As Object, e As EventArgs) Handles lblCasellaCB.Click
        partida.moviment(2, 1)
    End Sub

    Private Sub lblCasellaAC_Click(sender As Object, e As EventArgs) Handles lblCasellaAC.Click
        partida.moviment(0, 2)
    End Sub

    Private Sub lblCasellaBC_Click(sender As Object, e As EventArgs) Handles lblCasellaBC.Click
        partida.moviment(1, 2)
    End Sub

    Private Sub lblCasellaCC_Click(sender As Object, e As EventArgs) Handles lblCasellaCC.Click
        partida.moviment(2, 2)
    End Sub
End Class
