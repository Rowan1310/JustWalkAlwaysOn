Imports System
Imports System.Collections.Generic
Imports StardewModdingAPI
Imports StardewModdingAPI.Events
Imports StardewValley

Public Class Entry
    Inherits [Mod]

    Private _config As ModConfig
    Private ReadOnly _originalSpeeds As New Dictionary(Of NPC, Integer)()
    Private _wasEventActive As Boolean = False

    Public Overrides Sub Entry(helper As IModHelper)
        _config = helper.ReadConfig(Of ModConfig)()
        _config.Normalize()

        helper.Events.GameLoop.UpdateTicked += AddressOf OnUpdateTicked
        helper.Events.GameLoop.ReturnedToTitle += AddressOf OnReturnedToTitle

        Monitor.Log("Just Walk Always On loaded. NPC speed boost is permanently enabled.", LogLevel.Info)
    End Sub

    Private Sub OnUpdateTicked(sender As Object, e As UpdateTickedEventArgs)
        If Not Context.IsWorldReady Then
            Return
        End If

        Dim eventIsActive As Boolean = Game1.eventUp

        If eventIsActive AndAlso Not _config.ApplyDuringEvents Then
            If Not _wasEventActive Then
                RestoreAll()
            End If
            _wasEventActive = True
            Return
        End If

        _wasEventActive = eventIsActive
        ApplyToAllVillagers()
    End Sub

    Private Sub ApplyToAllVillagers()
        For Each location As GameLocation In Game1.locations
            If location Is Nothing Then
                Continue For
            End If

            For Each npc As NPC In location.characters
                If npc Is Nothing OrElse Not npc.isVillager() Then
                    Continue For
                End If

                If Not _originalSpeeds.ContainsKey(npc) Then
                    _originalSpeeds.Add(npc, npc.Speed)
                End If

                Dim originalSpeed As Integer = _originalSpeeds(npc)
                Dim boostedSpeed As Integer = CInt(Math.Round(originalSpeed * CDbl(_config.SpeedMultiplier), MidpointRounding.AwayFromZero))
                boostedSpeed = Math.Max(0, boostedSpeed)

                If _config.SpeedCap > 0 Then
                    boostedSpeed = Math.Min(boostedSpeed, _config.SpeedCap)
                End If

                npc.Speed = boostedSpeed
            Next
        Next
    End Sub

    Private Sub RestoreAll()
        For Each pair As KeyValuePair(Of NPC, Integer) In _originalSpeeds
            If pair.Key IsNot Nothing Then
                pair.Key.Speed = pair.Value
            End If
        Next

        _originalSpeeds.Clear()
    End Sub

    Private Sub OnReturnedToTitle(sender As Object, e As ReturnedToTitleEventArgs)
        RestoreAll()
        _wasEventActive = False
    End Sub
End Class

Public Class ModConfig
    Public Property SpeedMultiplier As Single = 2.0F
    Public Property SpeedCap As Integer = 5
    Public Property ApplyDuringEvents As Boolean = False

    Public Sub Normalize()
        If Single.IsNaN(SpeedMultiplier) OrElse Single.IsInfinity(SpeedMultiplier) Then
            SpeedMultiplier = 2.0F
        End If

        SpeedMultiplier = Math.Max(0.1F, Math.Min(SpeedMultiplier, 10.0F))
        SpeedCap = Math.Max(0, Math.Min(SpeedCap, 20))
    End Sub
End Class
