Imports System.Diagnostics.Eventing.Reader

Public Class C3EnRatlla

    'En resum, la classe C3EnRatlla ha de contenir com a mínim:
    ' Una propietat que permeti guardar o obtenir el jugador actual (si O ó X).
    ' Un enumerat amb l'estat actual del joc.
    ' Un constructor sense paràmetres que incialitzarà la classe.
    ' Un mètode que guardarà a la matriu la tirada realitzada per l'usuari.
    ' Un mètode que indicarà si hem arribat al final de la partida. Ha de retornar l'estat. Per
    'tal de realitzar aquesta acció comprovarà si ha guanyat algú (mirant les caselles
    'corresponents de la matriu), si s'ha produït un empat (no queden caselles lliures) o si
    's'ha de continuar jugant.

    'Creo la mtriu per jugar al tres en ratlla
    Private _partidaTresEnRatlla(2, 2) As String
    'Es valora en O o X
    Private _jugadorActual As String
    Private _guanyador As String
    Private _esFiPartida As Boolean
    Sub New()
        Dim i As Integer = 0
        Dim j As Integer
        'Instancio totes les cel·les de la matriu en "" per indicar que estan en blan al principi
        While i < 3
            j = 0
            While j < 3
                _partidaTresEnRatlla(i, j) = ""
                j = j + 1
            End While
            i = i + 1
        End While
    End Sub
    Public Sub canviJugador()
        'Aquí canvio el valor del jugador actual
        If _jugadorActual = "X" Then
            _jugadorActual = "O"
        ElseIf _jugadorActual = "O" Then
            _jugadorActual = "X"
        End If
    End Sub
    Public Property EsFiPartida() As Boolean
        Get
            Return _esFiPartida
        End Get
        Set(value As Boolean)
            _esFiPartida = value
        End Set
    End Property
    Public Property Jugador() As String
        Get
            Return _jugadorActual
        End Get
        Set(value As String)
            _jugadorActual = value
        End Set
    End Property

    Public Sub moviment(x As Integer, y As Integer)
        'Primer he de comprovar que no sigui una casella que ja estigui ocupada
        If Not (_partidaTresEnRatlla(x, y).Equals("X") Or _partidaTresEnRatlla(x, y).Equals("O")) Then
            'poso el simbol del jugador actual a la casella de la partida
            _partidaTresEnRatlla(x, y) = _jugadorActual
            'Actualitzo la vista
            actualitzarVista()
            'Comprovo si s'ha acabat el joc
            If esFinalPartida() Then
                Form1.acabaPartida()
            End If
            'canvio el jugador actual ja que passa a ser torn de l'altre
            canviJugador()
        End If
    End Sub
    Private Function esFinalPartida() As Boolean
        'Comprovo si hi ha alguna linia
        If hiHaLinia() Then
            Return True
        End If

        'Comprovo si totes les linies estan plenes
        If esPle() Then
            Return True
        End If

        'sino esta ple ni hi ha cap linia llavors retorno false ja que encara hi han jugades a fer
        Return False
    End Function
    Private Function hiHaLinia() As Boolean
        'Ho miro tot a mà ja que només son 8 linies possibles 3 verticals, 3 horitzontals i 2 diagonals
        'Diagonals
        If (Not _partidaTresEnRatlla(0, 0).Equals("")) And _partidaTresEnRatlla(0, 0).Equals(_partidaTresEnRatlla(1, 1)) And _partidaTresEnRatlla(0, 0).Equals(_partidaTresEnRatlla(2, 2)) Then
            Return True
        End If
        If (Not _partidaTresEnRatlla(2, 0).Equals("")) And _partidaTresEnRatlla(2, 0).Equals(_partidaTresEnRatlla(1, 1)) And _partidaTresEnRatlla(2, 0).Equals(_partidaTresEnRatlla(0, 2)) Then
            Return True
        End If

        'Verticals
        If (Not _partidaTresEnRatlla(0, 0).Equals("")) And _partidaTresEnRatlla(0, 0).Equals(_partidaTresEnRatlla(0, 1)) And _partidaTresEnRatlla(0, 1).Equals(_partidaTresEnRatlla(0, 2)) Then
            Return True
        End If
        If (Not _partidaTresEnRatlla(1, 0).Equals("")) And _partidaTresEnRatlla(1, 0).Equals(_partidaTresEnRatlla(1, 1)) And _partidaTresEnRatlla(1, 1).Equals(_partidaTresEnRatlla(1, 2)) Then
            Return True
        End If
        If (Not _partidaTresEnRatlla(2, 0).Equals("")) And _partidaTresEnRatlla(0, 0).Equals(_partidaTresEnRatlla(2, 1)) And _partidaTresEnRatlla(2, 1).Equals(_partidaTresEnRatlla(2, 2)) Then
            Return True
        End If

        'horitzontals
        If (Not _partidaTresEnRatlla(0, 0).Equals("")) And _partidaTresEnRatlla(0, 0).Equals(_partidaTresEnRatlla(1, 0)) And _partidaTresEnRatlla(1, 0).Equals(_partidaTresEnRatlla(2, 0)) Then
            Return True
        End If
        If (Not _partidaTresEnRatlla(0, 1).Equals("")) And _partidaTresEnRatlla(0, 1).Equals(_partidaTresEnRatlla(1, 1)) And _partidaTresEnRatlla(1, 1).Equals(_partidaTresEnRatlla(2, 1)) Then
            Return True
        End If
        If (Not _partidaTresEnRatlla(0, 2).Equals("")) And _partidaTresEnRatlla(0, 2).Equals(_partidaTresEnRatlla(1, 2)) And _partidaTresEnRatlla(1, 2).Equals(_partidaTresEnRatlla(2, 2)) Then
            Return True
        End If

        'Ara puc garantir que no hi ha cap linia i pertant retorno false
        Return False

    End Function
    Private Function esPle() As Boolean
        Dim i As Integer = 0
        Dim j As Integer
        While i < 3
            j = 0
            While j < 3
                If _partidaTresEnRatlla(i, j) <> "X" And _partidaTresEnRatlla(i, j) <> "O" Then
                    Return False
                End If
                j = j + 1
            End While
            i = i + 1
        End While
        'Si ja ha acabat i no ha trobat cap casella que no fos X o O doncs considerarà que ja és plena
        Return True
    End Function
    Public Sub actualitzarVista()
        Form1.lblCasellaAA.Text = _partidaTresEnRatlla(0, 0)
        Form1.lblCasellaAB.Text = _partidaTresEnRatlla(0, 1)
        Form1.lblCasellaAC.Text = _partidaTresEnRatlla(0, 2)
        Form1.lblCasellaBA.Text = _partidaTresEnRatlla(1, 0)
        Form1.lblCasellaBB.Text = _partidaTresEnRatlla(1, 1)
        Form1.lblCasellaBC.Text = _partidaTresEnRatlla(1, 2)
        Form1.lblCasellaCA.Text = _partidaTresEnRatlla(2, 0)
        Form1.lblCasellaCB.Text = _partidaTresEnRatlla(2, 1)
        Form1.lblCasellaCC.Text = _partidaTresEnRatlla(2, 2)
    End Sub

End Class
