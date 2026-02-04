
Imports Mysql.Data
Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing
Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports System.Text
Imports System.Windows.Forms
Public Class Form1

    Dim cn As MySqlConnection

    Private Sub TabPage2_Click(sender As Object, e As EventArgs) Handles saisie_page.Click


    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        BunifuFormDock1.SubscribeControlToDragEvents(Panel1)
        BunifuFormDock1.SubscribeControlToDragEvents(Panel2)

        deco1.Hide()
        deco2.Hide()
        deco3.Hide()
        deco4.Hide()
        deco5.Hide()
        deco6.Hide()
        led2.Hide()

        btn_impression.Enabled = False
        btn_saisie.Enabled = False


    End Sub



    Private Sub Btn_acceuil_Click(sender As Object, e As EventArgs) Handles btn_acceuil.Click

        deco2.Hide()
        deco3.Hide()
        deco4.Hide()
        deco5.Hide()
        deco1.Show()
        deco6.Hide()

        BunifuPages1.SetPage("Acceuil")


    End Sub

    Private Sub Btn_saisie_Click(sender As Object, e As EventArgs) Handles btn_saisie.Click

        deco1.Hide()
        deco3.Hide()
        deco4.Hide()
        deco5.Hide()
        deco2.Show()
        deco6.Hide()

        BunifuPages1.SetPage("Saisie")


    End Sub

    Private Sub Btn_impression_Click(sender As Object, e As EventArgs) Handles btn_impression.Click

        deco1.Hide()
        deco2.Hide()
        deco4.Hide()
        deco5.Hide()
        deco3.Show()
        deco6.Hide()

        BunifuPages1.SetPage("Impression")


    End Sub

    Private Sub Btn_about_Click(sender As Object, e As EventArgs)

        deco1.Hide()
        deco2.Hide()
        deco3.Hide()
        deco5.Hide()
        deco4.Show()
        deco6.Hide()

        BunifuPages1.SetPage("Modification")


    End Sub

    Private Sub Btn_contact_Click(sender As Object, e As EventArgs) Handles btn_about.Click

        deco1.Hide()
        deco2.Hide()
        deco3.Hide()
        deco4.Hide()
        deco5.Show()
        deco6.Hide()

        BunifuPages1.SetPage("About us")


    End Sub

    Private Sub Btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click

        Me.Close()


    End Sub

    Private Sub Guna2TextBox3_TextChanged(sender As Object, e As EventArgs) Handles text_nbrrallonge.TextChanged

    End Sub

    Private Sub Btn_contact_Click_1(sender As Object, e As EventArgs) Handles btn_contact.Click

        deco1.Hide()
        deco2.Hide()
        deco3.Hide()
        deco4.Hide()
        deco5.Hide()
        deco6.Show()

        BunifuPages1.SetPage("Contact")

    End Sub

    Private Sub Btn_enregistrer_Click(sender As Object, e As EventArgs) Handles btn_enregistrer.Click


        If cn.State = ConnectionState.Open Then

            If text_nomclient.Text.Trim() = "" Then

                MessageBox.Show("Entrez un nom")


            ElseIf text_telephone.Text.Trim() = "" Then

                MessageBox.Show("Entrez un numero")


            Else

                Dim n1 As String = text_nbrrallonge.Text

                Dim n2 As String = text_nbrcalculatrice.Text

                Dim n3 As String = text_usb.Text

                Dim p1 As String = prix_rallonge.Text

                Dim p2 As String = prix_calculatrice.Text

                Dim p3 As String = prix_usb.Text



                Dim x1 As Double = CDbl(n1)
                Dim x2 As Double = CDbl(n2)
                Dim x3 As Double = CDbl(n3)

                Dim y1 As Double = CDbl(p1)
                Dim y2 As Double = CDbl(p2)
                Dim y3 As Double = CDbl(p3)

                Dim m1 As Double = x1 * y1
                Dim m2 As Double = x2 * y2
                Dim m3 As Double = x3 * y3



                Dim cmd As New MySqlCommand("INSERT INTO facture(nom, telephone, jour) VALUES(@nom, @telephone, @jour)", cn)

                cmd.Parameters.AddWithValue("@nom", text_nomclient.Text)
                cmd.Parameters.AddWithValue("@telephone", text_telephone.Text)
                cmd.Parameters.AddWithValue("@jour", facture_date.Value)

                cmd.ExecuteNonQuery()
                cmd.Parameters.Clear()

                Dim id As Integer = Display_id()


                Dim cmd1 As New MySqlCommand("UPDATE facture set total=? WHERE idfacture=" & id & "", cn)


                cmd1.Parameters.AddWithValue("@total", m1 + m2 + m3)


                Dim cmd2 As New MySqlCommand("INSERT INTO produit(id, designation, pu, quantité, montant) VALUES(@id, @designation, @pu, @quantité, @montant)", cn)

                cmd2.Parameters.AddWithValue("@id", id)
                cmd2.Parameters.AddWithValue("@designation", nbr_rallonge.Text)
                cmd2.Parameters.AddWithValue("@pu", y1)
                cmd2.Parameters.AddWithValue("@quantité", x1)
                cmd2.Parameters.AddWithValue("@montant", x1 * y1)


                Dim cmd3 As New MySqlCommand("INSERT INTO produit(id, designation, pu, quantité, montant) VALUES(@id, @designation, @pu, @quantité, @montant)", cn)

                cmd3.Parameters.AddWithValue("@id", id)
                cmd3.Parameters.AddWithValue("@designation", nbr_calculatrice.Text)
                cmd3.Parameters.AddWithValue("@pu", y2)
                cmd3.Parameters.AddWithValue("@quantité", x2)
                cmd3.Parameters.AddWithValue("@montant", x2 * y2)

                Dim cmd4 As New MySqlCommand("INSERT INTO produit(id, designation, pu, quantité, montant) VALUES(@id, @designation, @pu, @quantité, @montant)", cn)


                cmd4.Parameters.AddWithValue("@id", id)
                cmd4.Parameters.AddWithValue("@designation", nbr_usb.Text)
                cmd4.Parameters.AddWithValue("@pu", y3)
                cmd4.Parameters.AddWithValue("@quantité", x3)
                cmd4.Parameters.AddWithValue("@montant", x3 * y3)

                cmd2.ExecuteNonQuery()
                cmd3.ExecuteNonQuery()
                cmd4.ExecuteNonQuery()
                cmd1.ExecuteNonQuery()

                cmd2.Parameters.Clear()
                cmd3.Parameters.Clear()
                cmd4.Parameters.Clear()
                cmd1.Parameters.Clear()

                MessageBox.Show("ajouté")

            End If


        Else

            MessageBox.Show("vous n'êtes pas connecté")

        End If

    End Sub


    Function Display_id() As Integer


        Dim recupid As New MySqlCommand("SELECT MAX(idfacture) AS LastID FROM facture", cn)

        recupid.ExecuteNonQuery()

        Dim id As Integer = Convert.ToInt32(recupid.ExecuteScalar())

        recupid.Parameters.Clear()

        Return id


    End Function



    Private Sub Btn_effacer_Click(sender As Object, e As EventArgs) Handles btn_effacer.Click


        text_nomclient.Text = ""
        text_telephone.Text = ""
        text_nbrcalculatrice.Text = ""
        text_nbrrallonge.Text = ""
        text_usb.Text = ""
        prix_calculatrice.Text = ""
        prix_rallonge.Text = ""
        prix_usb.Text = ""

    End Sub


    Private Sub Button2_Click_2(sender As Object, e As EventArgs) Handles Button2.Click

        Dim str As String


        Try

            str = "SELECT `nom` FROM `facture` GROUP BY `nom`"

            Dim da As New MySqlDataAdapter(str, cn)
            Dim dt As New DataTable
            da.Fill(dt)

            If dt.Rows.Count > 0 Then

                ComboBox1.DataSource = dt
                ComboBox1.DisplayMember = "nom"
                ComboBox1.ValueMember = ""

            End If


        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub Btn_imprimer_Click_2(sender As Object, e As EventArgs) Handles btn_imprimer.Click

        Dim BMP As Bitmap
        Dim pd As New PrintDocument
        Dim pdialog As New PrintDialog
        Dim ppd As New PrintPreviewDialog
        BMP = New Bitmap(GroupBox2.Width, GroupBox2.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb)
        GroupBox2.DrawToBitmap(BMP, New Rectangle(0, 0, GroupBox2.Width, GroupBox2.Height))
        AddHandler pd.PrintPage, (Sub(s, args)
                                      args.Graphics.DrawImage(BMP, 0, 0)
                                      args.HasMorePages = False
                                  End Sub)
        'choose a printer
        pdialog.ShowDialog(Me)
        pd.PrinterSettings.PrinterName = pdialog.PrinterSettings.PrinterName

        If pd.PrinterSettings.CanDuplex.ToString Then
            pd.PrinterSettings.Duplex = Duplex.Vertical
        End If

        'Preview the document
        ppd.Document = pd
        ppd.ShowDialog(Me)

        pd.Print()      'actually print data

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click

        Dim cn2 As MySqlConnection

        cn2 = New MySqlConnection

        Dim cm As MySqlCommand

        cn2.ConnectionString = "server=localhost;database=gestion_facture ;user id=root;password=root;port=3308"

        Dim reader As MySqlDataReader

        Try

            cn2.Open()

            Dim query As String

            query = "SELECT * FROM `facture` WHERE nom='" & ComboBox1.Text & "' "

            cm = New MySqlCommand(query, cn2)

            reader = cm.ExecuteReader

            While reader.Read

                textbox_facture.Text = reader.GetInt32("idfacture")
                textbox_telephone.Text = reader.GetString("telephone")
                textbox_total.Text = reader.GetString("total")
                textbox_date.Text = reader.GetString("jour")

            End While

        Catch ex As Exception

            MessageBox.Show(ex.Message)


        End Try

    End Sub

    Private Sub Etape3_Click_1(sender As Object, e As EventArgs) Handles Etape3.Click

        If cn.State = ConnectionState.Open Then

            ListView1.Items.Clear()




            Dim cmd As New MySqlCommand("SELECT * FROM produit WHERE id='" & textbox_facture.Text & "'", cn)

            Using L As MySqlDataReader = cmd.ExecuteReader()

                While L.Read

                    Dim designation As String = L("designation")
                    Dim pu As Integer = L("pu")
                    Dim quantite As Double = L("quantité")
                    Dim montant As Double = L("montant")

                    ListView1.Items.Add(New ListViewItem(New String() {designation, pu, quantite, montant}))

                End While

            End Using

        Else

            MessageBox.Show("vous n'êtes pas connecté")

        End If

    End Sub

    Private Sub Btn_connection_Click_1(sender As Object, e As EventArgs) Handles btn_connection.Click


        If btn_connection.Text = "Se connecter" Then

            cn = New MySqlConnection("server=localhost;database=gestion_facture" & ";user id=" & TextBox1.Text & ";password=" & TextBox2.Text & ";port=3308")


            Try

                If cn.State = ConnectionState.Closed Then

                    cn.Open()

                    led1.Hide()
                    led2.Show()
                    label_admin.Text = "     Admin"
                    btn_impression.Enabled = True
                    btn_saisie.Enabled = True


                    btn_connection.Text = "Se déconnecter"
                    TextBox1.Text = ""
                    TextBox2.Text = ""

                End If

            Catch ex As Exception

                MessageBox.Show(ex.Message)

            End Try

        Else

            cn.Close()
            btn_connection.Text = "Se connecter"

            led2.Hide()
            led1.Show()
            label_admin.Text = "BillingCMR"
            btn_impression.Enabled = False
            btn_saisie.Enabled = False


            TextBox1.Text = ""
            TextBox2.Text = ""

        End If

    End Sub
End Class
