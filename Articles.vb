Module Articles
    Public Structure Article
        Dim code As String
        Dim vetements As String
        Dim typeNettoyage As String
        Dim nombre As Integer
        Public supplement As List(Of Boolean) 'supplement is currently Nothing (null) just declarti khw 
        Public Sub initArticle() 'initialiser la liste supplement pour un article.
            supplement = New List(Of Boolean)({False, False})
        End Sub
    End Structure
    Public listeArticles As New List(Of Article)

    Public Sub ajouterArticle(A As Article)
        A.code = A.vetements.Substring(0, 1) & "_" & listeArticles.Count 'prend la première lettre du vêtement et nombre articles déjà dans la liste !le code unique ex "c_o"
        listeArticles.Add(A) 'baed nzid fil liste il code 
    End Sub
End Module
