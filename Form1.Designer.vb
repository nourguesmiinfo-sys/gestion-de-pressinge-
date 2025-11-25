<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.code = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.vetements = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.type_nottoyage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.supplement = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.quantite = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Button_annuler = New System.Windows.Forms.Button()
        Me.Button_ajoute = New System.Windows.Forms.Button()
        Me.txtnbr = New System.Windows.Forms.NumericUpDown()
        Me.label1 = New System.Windows.Forms.Label()
        Me.gbsupplements = New System.Windows.Forms.GroupBox()
        Me.cbAnti = New System.Windows.Forms.CheckBox()
        Me.cb_defrissage = New System.Windows.Forms.CheckBox()
        Me.gbtype = New System.Windows.Forms.GroupBox()
        Me.rb_rapassage = New System.Windows.Forms.RadioButton()
        Me.rb_lavage = New System.Windows.Forms.RadioButton()
        Me.rb_nettoyage = New System.Windows.Forms.RadioButton()
        Me.gbVetement = New System.Windows.Forms.GroupBox()
        Me.rb_chemise = New System.Windows.Forms.RadioButton()
        Me.rb_pantallon = New System.Windows.Forms.RadioButton()
        Me.rb_robe = New System.Windows.Forms.RadioButton()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Buttonexit = New System.Windows.Forms.Button()
        Me.Buttonsuparticle = New System.Windows.Forms.Button()
        Me.Buttonnbarticle = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtnbr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbsupplements.SuspendLayout()
        Me.gbtype.SuspendLayout()
        Me.gbVetement.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.code, Me.vetements, Me.type_nottoyage, Me.supplement, Me.quantite})
        Me.DataGridView1.Location = New System.Drawing.Point(-3, 457)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.Size = New System.Drawing.Size(837, 150)
        Me.DataGridView1.TabIndex = 23
        '
        'code
        '
        Me.code.HeaderText = "Code"
        Me.code.MinimumWidth = 6
        Me.code.Name = "code"
        Me.code.Width = 125
        '
        'vetements
        '
        Me.vetements.HeaderText = "Vetements"
        Me.vetements.MinimumWidth = 6
        Me.vetements.Name = "vetements"
        Me.vetements.Width = 125
        '
        'type_nottoyage
        '
        Me.type_nottoyage.HeaderText = "Type de nettoyage"
        Me.type_nottoyage.MinimumWidth = 6
        Me.type_nottoyage.Name = "type_nottoyage"
        Me.type_nottoyage.Width = 125
        '
        'supplement
        '
        Me.supplement.HeaderText = "Supplements"
        Me.supplement.MinimumWidth = 6
        Me.supplement.Name = "supplement"
        Me.supplement.Width = 125
        '
        'quantite
        '
        Me.quantite.HeaderText = "Quantite"
        Me.quantite.MinimumWidth = 6
        Me.quantite.Name = "quantite"
        Me.quantite.Width = 125
        '
        'Button_annuler
        '
        Me.Button_annuler.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Button_annuler.Location = New System.Drawing.Point(116, 269)
        Me.Button_annuler.Name = "Button_annuler"
        Me.Button_annuler.Size = New System.Drawing.Size(75, 37)
        Me.Button_annuler.TabIndex = 22
        Me.Button_annuler.Text = "Annuler"
        Me.Button_annuler.UseVisualStyleBackColor = False
        '
        'Button_ajoute
        '
        Me.Button_ajoute.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Button_ajoute.Location = New System.Drawing.Point(15, 269)
        Me.Button_ajoute.Name = "Button_ajoute"
        Me.Button_ajoute.Size = New System.Drawing.Size(75, 37)
        Me.Button_ajoute.TabIndex = 21
        Me.Button_ajoute.Text = "Ajouter"
        Me.Button_ajoute.UseVisualStyleBackColor = False
        '
        'txtnbr
        '
        Me.txtnbr.Location = New System.Drawing.Point(15, 211)
        Me.txtnbr.Name = "txtnbr"
        Me.txtnbr.Size = New System.Drawing.Size(120, 22)
        Me.txtnbr.TabIndex = 20
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Location = New System.Drawing.Point(22, 172)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(113, 16)
        Me.label1.TabIndex = 19
        Me.label1.Text = "Nombre d'articles"
        '
        'gbsupplements
        '
        Me.gbsupplements.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gbsupplements.Controls.Add(Me.cbAnti)
        Me.gbsupplements.Controls.Add(Me.cb_defrissage)
        Me.gbsupplements.Location = New System.Drawing.Point(497, 25)
        Me.gbsupplements.Name = "gbsupplements"
        Me.gbsupplements.Size = New System.Drawing.Size(302, 125)
        Me.gbsupplements.TabIndex = 18
        Me.gbsupplements.TabStop = False
        Me.gbsupplements.Text = "supplements"
        '
        'cbAnti
        '
        Me.cbAnti.AutoSize = True
        Me.cbAnti.Location = New System.Drawing.Point(192, 40)
        Me.cbAnti.Name = "cbAnti"
        Me.cbAnti.Size = New System.Drawing.Size(100, 20)
        Me.cbAnti.TabIndex = 1
        Me.cbAnti.Text = "Anti Taches"
        Me.cbAnti.UseVisualStyleBackColor = True
        '
        'cb_defrissage
        '
        Me.cb_defrissage.AutoSize = True
        Me.cb_defrissage.Location = New System.Drawing.Point(22, 40)
        Me.cb_defrissage.Name = "cb_defrissage"
        Me.cb_defrissage.Size = New System.Drawing.Size(103, 20)
        Me.cb_defrissage.TabIndex = 0
        Me.cb_defrissage.Text = "Défreissage"
        Me.cb_defrissage.UseVisualStyleBackColor = True
        '
        'gbtype
        '
        Me.gbtype.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gbtype.Controls.Add(Me.rb_rapassage)
        Me.gbtype.Controls.Add(Me.rb_lavage)
        Me.gbtype.Controls.Add(Me.rb_nettoyage)
        Me.gbtype.Location = New System.Drawing.Point(256, 25)
        Me.gbtype.Name = "gbtype"
        Me.gbtype.Size = New System.Drawing.Size(200, 125)
        Me.gbtype.TabIndex = 17
        Me.gbtype.TabStop = False
        Me.gbtype.Text = "Type de nettoyage"
        '
        'rb_rapassage
        '
        Me.rb_rapassage.AutoSize = True
        Me.rb_rapassage.Location = New System.Drawing.Point(32, 88)
        Me.rb_rapassage.Name = "rb_rapassage"
        Me.rb_rapassage.Size = New System.Drawing.Size(100, 20)
        Me.rb_rapassage.TabIndex = 4
        Me.rb_rapassage.TabStop = True
        Me.rb_rapassage.Text = "Rapassage"
        Me.rb_rapassage.UseVisualStyleBackColor = True
        '
        'rb_lavage
        '
        Me.rb_lavage.AutoSize = True
        Me.rb_lavage.Location = New System.Drawing.Point(32, 62)
        Me.rb_lavage.Name = "rb_lavage"
        Me.rb_lavage.Size = New System.Drawing.Size(74, 20)
        Me.rb_lavage.TabIndex = 3
        Me.rb_lavage.TabStop = True
        Me.rb_lavage.Text = "Lavage"
        Me.rb_lavage.UseVisualStyleBackColor = True
        '
        'rb_nettoyage
        '
        Me.rb_nettoyage.AutoSize = True
        Me.rb_nettoyage.Location = New System.Drawing.Point(32, 36)
        Me.rb_nettoyage.Name = "rb_nettoyage"
        Me.rb_nettoyage.Size = New System.Drawing.Size(129, 20)
        Me.rb_nettoyage.TabIndex = 2
        Me.rb_nettoyage.TabStop = True
        Me.rb_nettoyage.Text = "Nettoyage â Sec"
        Me.rb_nettoyage.UseVisualStyleBackColor = True
        '
        'gbVetement
        '
        Me.gbVetement.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gbVetement.Controls.Add(Me.rb_chemise)
        Me.gbVetement.Controls.Add(Me.rb_pantallon)
        Me.gbVetement.Controls.Add(Me.rb_robe)
        Me.gbVetement.Location = New System.Drawing.Point(15, 25)
        Me.gbVetement.Name = "gbVetement"
        Me.gbVetement.Size = New System.Drawing.Size(200, 125)
        Me.gbVetement.TabIndex = 16
        Me.gbVetement.TabStop = False
        Me.gbVetement.Text = "Choix Vetement"
        '
        'rb_chemise
        '
        Me.rb_chemise.AutoSize = True
        Me.rb_chemise.Location = New System.Drawing.Point(22, 88)
        Me.rb_chemise.Name = "rb_chemise"
        Me.rb_chemise.Size = New System.Drawing.Size(81, 20)
        Me.rb_chemise.TabIndex = 2
        Me.rb_chemise.TabStop = True
        Me.rb_chemise.Text = "Chemise"
        Me.rb_chemise.UseVisualStyleBackColor = True
        '
        'rb_pantallon
        '
        Me.rb_pantallon.AutoSize = True
        Me.rb_pantallon.Location = New System.Drawing.Point(22, 62)
        Me.rb_pantallon.Name = "rb_pantallon"
        Me.rb_pantallon.Size = New System.Drawing.Size(84, 20)
        Me.rb_pantallon.TabIndex = 1
        Me.rb_pantallon.TabStop = True
        Me.rb_pantallon.Text = "Pontallon"
        Me.rb_pantallon.UseVisualStyleBackColor = True
        '
        'rb_robe
        '
        Me.rb_robe.AutoSize = True
        Me.rb_robe.Location = New System.Drawing.Point(22, 36)
        Me.rb_robe.Name = "rb_robe"
        Me.rb_robe.Size = New System.Drawing.Size(62, 20)
        Me.rb_robe.TabIndex = 0
        Me.rb_robe.TabStop = True
        Me.rb_robe.Text = "Robe"
        Me.rb_robe.UseVisualStyleBackColor = True
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'Buttonexit
        '
        Me.Buttonexit.BackColor = System.Drawing.Color.Red
        Me.Buttonexit.Location = New System.Drawing.Point(797, 613)
        Me.Buttonexit.Name = "Buttonexit"
        Me.Buttonexit.Size = New System.Drawing.Size(89, 41)
        Me.Buttonexit.TabIndex = 24
        Me.Buttonexit.Text = "exit"
        Me.Buttonexit.UseVisualStyleBackColor = False
        '
        'Buttonsuparticle
        '
        Me.Buttonsuparticle.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Buttonsuparticle.Location = New System.Drawing.Point(15, 334)
        Me.Buttonsuparticle.Name = "Buttonsuparticle"
        Me.Buttonsuparticle.Size = New System.Drawing.Size(141, 37)
        Me.Buttonsuparticle.TabIndex = 25
        Me.Buttonsuparticle.Text = "supprimer article "
        Me.Buttonsuparticle.UseVisualStyleBackColor = False
        '
        'Buttonnbarticle
        '
        Me.Buttonnbarticle.BackColor = System.Drawing.Color.Lime
        Me.Buttonnbarticle.Location = New System.Drawing.Point(12, 397)
        Me.Buttonnbarticle.Name = "Buttonnbarticle"
        Me.Buttonnbarticle.Size = New System.Drawing.Size(141, 33)
        Me.Buttonnbarticle.TabIndex = 26
        Me.Buttonnbarticle.Text = "nombre article "
        Me.Buttonnbarticle.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(898, 666)
        Me.Controls.Add(Me.Buttonnbarticle)
        Me.Controls.Add(Me.Buttonsuparticle)
        Me.Controls.Add(Me.Buttonexit)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Button_annuler)
        Me.Controls.Add(Me.Button_ajoute)
        Me.Controls.Add(Me.txtnbr)
        Me.Controls.Add(Me.label1)
        Me.Controls.Add(Me.gbsupplements)
        Me.Controls.Add(Me.gbtype)
        Me.Controls.Add(Me.gbVetement)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtnbr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbsupplements.ResumeLayout(False)
        Me.gbsupplements.PerformLayout()
        Me.gbtype.ResumeLayout(False)
        Me.gbtype.PerformLayout()
        Me.gbVetement.ResumeLayout(False)
        Me.gbVetement.PerformLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents code As DataGridViewTextBoxColumn
    Friend WithEvents vetements As DataGridViewTextBoxColumn
    Friend WithEvents type_nottoyage As DataGridViewTextBoxColumn
    Friend WithEvents supplement As DataGridViewTextBoxColumn
    Friend WithEvents quantite As DataGridViewTextBoxColumn
    Friend WithEvents Button_annuler As Button
    Friend WithEvents Button_ajoute As Button
    Friend WithEvents txtnbr As NumericUpDown
    Friend WithEvents label1 As Label
    Friend WithEvents gbsupplements As GroupBox
    Friend WithEvents cbAnti As CheckBox
    Friend WithEvents cb_defrissage As CheckBox
    Friend WithEvents gbtype As GroupBox
    Friend WithEvents rb_rapassage As RadioButton
    Friend WithEvents rb_lavage As RadioButton
    Friend WithEvents rb_nettoyage As RadioButton
    Friend WithEvents gbVetement As GroupBox
    Friend WithEvents rb_chemise As RadioButton
    Friend WithEvents rb_pantallon As RadioButton
    Friend WithEvents rb_robe As RadioButton
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents Buttonexit As Button
    Friend WithEvents Buttonsuparticle As Button
    Friend WithEvents Buttonnbarticle As Button
End Class
