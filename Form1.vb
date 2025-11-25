Public Class Form1
    Private Sub Button_ajoute_Click(sender As Object, e As EventArgs) Handles Button_ajoute.Click
        Dim article As Article
        Dim test As Boolean = False
        For Each ctrl In gbVetement.Controls
            If ctrl.checked Then
                article.vetements = ctrl.text 'bech mat93dch tktb kol radiobuton wa7do haka partiq akfer 
                test = True 'ttaked rw utulisature d5l 7aja 
            End If
        Next
        If test = False Then 'ken mad5lch a3tih error 
            ErrorProvider1.SetError(gbVetement, "Veuiller choisir un vetements!")
            Return ' <-- empêche l'ajout si rien n'est sélectionné 
        Else
            ErrorProvider1.SetError(gbVetement, "")
        End If
        test = False
        For Each ctrl In gbtype.Controls 'nafs l7keya 3wedha 
            If ctrl.checked Then
                article.typeNettoyage = ctrl.text
                test = True
            End If
        Next
        If test = False Then
            ErrorProvider1.SetError(gbtype, "Veuiller choisir un type de nettoyage!")
            Return
        Else
            ErrorProvider1.SetError(gbtype, "")
        End If
        Dim nb As Integer
        nb = CInt(txtnbr.Value)
        If nb = 0 Then
            ErrorProvider1.SetError(txtnbr, "Veuiller ajouter un nombre > 0!")
            Return 'lezm tktbha 5tr blech biha bech ytsajel 7ata keno 0!!!
        Else
            ErrorProvider1.SetError(txtnbr, "")

        End If
        article.nombre = nb
        article.initArticle() 'hevi mte3 il supplements ili 3mltha fil module 
        If cb_defrissage.Checked Then 'chekbox tnjm ta5tar akfer min 1 so mtnjmch t3mlhom fost if wa7da il kol 5tr kif maynajm ya5atra wa7da ynjm y5tarhom 2 or may5tar chy 
            article.supplement(0) = True 'inti fil fonction initalise fil faus
        End If
        If cbAnti.Checked Then
            article.supplement(1) = True
        End If
        ajouterArticle(article)
        MAJ_DGV()



    End Sub
    Private Sub MAJ_DGV() ' 7ot fost il  datg
        DataGridView1.Rows.Clear()
        For Each i In listeArticles
            Dim supp As String = ""
            If i.supplement(0) = True Then
                supp = supp & " " & "derfreissage"
            End If
            If i.supplement(1) Then
                supp = supp & "  " & "anti tache"
            End If
            DataGridView1.Rows.Add(i.code, i.vetements, i.typeNettoyage, supp, i.nombre)

        Next
        DataGridView1.Refresh()
    End Sub
    Private Sub INIT() ' initalisition min awl we jdid 
        txtnbr.Value = 0
        For Each cont In gbVetement.Controls
            cont.checked = False
        Next
        For Each cont In gbtype.Controls
            cont.checked = False
        Next
        cb_defrissage.Checked = False
        cbAnti.Checked = False



    End Sub

    Private Sub Button_annuler_Click(sender As Object, e As EventArgs) Handles Button_annuler.Click
        INIT()
    End Sub

    Private Sub Buttonexit_Click(sender As Object, e As EventArgs) Handles Buttonexit.Click
        Me.Close()
    End Sub

    Private Sub Buttonsuparticle_Click(sender As Object, e As EventArgs) Handles Buttonsuparticle.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Veuillez sélectionner un article à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        Dim index As Integer = DataGridView1.SelectedRows(0).Index


        If index >= 0 And index < listeArticles.Count Then
            listeArticles.RemoveAt(index)
        End If


        DataGridView1.Rows.RemoveAt(index)
    End Sub

    Private Sub Buttonnbarticle_Click(sender As Object, e As EventArgs) Handles Buttonnbarticle.Click
        MessageBox.Show("Nombre d'articles : " & listeArticles.Count.ToString(), "Info")
    End Sub
End Class
