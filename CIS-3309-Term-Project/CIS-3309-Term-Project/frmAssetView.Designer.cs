namespace CIS_3309_Term_Project
{
    partial class frmAssetView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtStorage = new System.Windows.Forms.TextBox();
            this.cboState = new System.Windows.Forms.ComboBox();
            this.lblAssignedUserID = new System.Windows.Forms.Label();
            this.txtRam = new System.Windows.Forms.TextBox();
            this.txtCPU = new System.Windows.Forms.TextBox();
            this.lblRAM = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.lblCPU = new System.Windows.Forms.Label();
            this.btnCloseViewAsset = new System.Windows.Forms.Button();
            this.chkAssetAutofill = new System.Windows.Forms.CheckBox();
            this.txtAssetImage = new System.Windows.Forms.TextBox();
            this.txtOS = new System.Windows.Forms.TextBox();
            this.txtDateLastStateChange = new System.Windows.Forms.TextBox();
            this.txtMake = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblStorage = new System.Windows.Forms.Label();
            this.lblOS = new System.Windows.Forms.Label();
            this.lblPictureAsset = new System.Windows.Forms.Label();
            this.lblDataLastStateChange = new System.Windows.Forms.Label();
            this.lblMake = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.lblDisplay = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.pbxProfile = new System.Windows.Forms.PictureBox();
            this.txtAssetId = new System.Windows.Forms.TextBox();
            this.lblAssetId = new System.Windows.Forms.Label();
            this.txtAssignedUserID = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbxProfile)).BeginInit();
            this.SuspendLayout();
            // 
            // txtStorage
            // 
            this.txtStorage.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStorage.Location = new System.Drawing.Point(420, 610);
            this.txtStorage.Margin = new System.Windows.Forms.Padding(2);
            this.txtStorage.Name = "txtStorage";
            this.txtStorage.Size = new System.Drawing.Size(173, 30);
            this.txtStorage.TabIndex = 73;
            // 
            // cboState
            // 
            this.cboState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboState.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboState.FormattingEnabled = true;
            this.cboState.Items.AddRange(new object[] {
            "Retired",
            "Broken",
            "In_Use",
            "In_Stock"});
            this.cboState.Location = new System.Drawing.Point(419, 388);
            this.cboState.Margin = new System.Windows.Forms.Padding(2);
            this.cboState.Name = "cboState";
            this.cboState.Size = new System.Drawing.Size(173, 31);
            this.cboState.TabIndex = 72;
            // 
            // lblAssignedUserID
            // 
            this.lblAssignedUserID.AutoSize = true;
            this.lblAssignedUserID.BackColor = System.Drawing.Color.Transparent;
            this.lblAssignedUserID.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignedUserID.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblAssignedUserID.Location = new System.Drawing.Point(312, 262);
            this.lblAssignedUserID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAssignedUserID.Name = "lblAssignedUserID";
            this.lblAssignedUserID.Size = new System.Drawing.Size(138, 23);
            this.lblAssignedUserID.TabIndex = 70;
            this.lblAssignedUserID.Text = "Assigned UserID:";
            // 
            // txtRam
            // 
            this.txtRam.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRam.Location = new System.Drawing.Point(420, 544);
            this.txtRam.Margin = new System.Windows.Forms.Padding(2);
            this.txtRam.Name = "txtRam";
            this.txtRam.Size = new System.Drawing.Size(173, 30);
            this.txtRam.TabIndex = 69;
            // 
            // txtCPU
            // 
            this.txtCPU.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCPU.Location = new System.Drawing.Point(420, 510);
            this.txtCPU.Margin = new System.Windows.Forms.Padding(2);
            this.txtCPU.Name = "txtCPU";
            this.txtCPU.Size = new System.Drawing.Size(173, 30);
            this.txtCPU.TabIndex = 68;
            // 
            // lblRAM
            // 
            this.lblRAM.AutoSize = true;
            this.lblRAM.BackColor = System.Drawing.Color.Transparent;
            this.lblRAM.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRAM.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblRAM.Location = new System.Drawing.Point(347, 547);
            this.lblRAM.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRAM.Name = "lblRAM";
            this.lblRAM.Size = new System.Drawing.Size(50, 23);
            this.lblRAM.TabIndex = 67;
            this.lblRAM.Text = "RAM:";
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.BackColor = System.Drawing.Color.Transparent;
            this.lblState.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblState.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblState.Location = new System.Drawing.Point(346, 391);
            this.lblState.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(53, 23);
            this.lblState.TabIndex = 66;
            this.lblState.Text = "State:";
            this.lblState.Click += new System.EventHandler(this.lblState_Click);
            // 
            // lblCPU
            // 
            this.lblCPU.AutoSize = true;
            this.lblCPU.BackColor = System.Drawing.Color.Transparent;
            this.lblCPU.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPU.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblCPU.Location = new System.Drawing.Point(347, 517);
            this.lblCPU.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCPU.Name = "lblCPU";
            this.lblCPU.Size = new System.Drawing.Size(47, 23);
            this.lblCPU.TabIndex = 65;
            this.lblCPU.Text = "CPU:";
            // 
            // btnCloseViewAsset
            // 
            this.btnCloseViewAsset.Font = new System.Drawing.Font("Ebrima", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseViewAsset.Location = new System.Drawing.Point(567, 636);
            this.btnCloseViewAsset.Margin = new System.Windows.Forms.Padding(2);
            this.btnCloseViewAsset.Name = "btnCloseViewAsset";
            this.btnCloseViewAsset.Size = new System.Drawing.Size(125, 33);
            this.btnCloseViewAsset.TabIndex = 64;
            this.btnCloseViewAsset.Text = "Close";
            this.btnCloseViewAsset.UseVisualStyleBackColor = true;
            this.btnCloseViewAsset.Click += new System.EventHandler(this.btnCloseViewAsset_Click);
            // 
            // chkAssetAutofill
            // 
            this.chkAssetAutofill.AutoSize = true;
            this.chkAssetAutofill.BackColor = System.Drawing.Color.Transparent;
            this.chkAssetAutofill.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.chkAssetAutofill.Location = new System.Drawing.Point(420, 482);
            this.chkAssetAutofill.Margin = new System.Windows.Forms.Padding(2);
            this.chkAssetAutofill.Name = "chkAssetAutofill";
            this.chkAssetAutofill.Size = new System.Drawing.Size(291, 27);
            this.chkAssetAutofill.TabIndex = 63;
            this.chkAssetAutofill.Text = "Autofill with my computer\'s specs";
            this.chkAssetAutofill.UseVisualStyleBackColor = false;
            this.chkAssetAutofill.CheckedChanged += new System.EventHandler(this.chkAssetAutofill_CheckedChanged);
            // 
            // txtAssetImage
            // 
            this.txtAssetImage.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssetImage.Location = new System.Drawing.Point(420, 453);
            this.txtAssetImage.Margin = new System.Windows.Forms.Padding(2);
            this.txtAssetImage.Name = "txtAssetImage";
            this.txtAssetImage.Size = new System.Drawing.Size(173, 30);
            this.txtAssetImage.TabIndex = 62;
            this.txtAssetImage.TextChanged += new System.EventHandler(this.txtAssetImage_TextChanged);
            // 
            // txtOS
            // 
            this.txtOS.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOS.Location = new System.Drawing.Point(420, 577);
            this.txtOS.Margin = new System.Windows.Forms.Padding(2);
            this.txtOS.Name = "txtOS";
            this.txtOS.Size = new System.Drawing.Size(173, 30);
            this.txtOS.TabIndex = 61;
            // 
            // txtDateLastStateChange
            // 
            this.txtDateLastStateChange.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateLastStateChange.Location = new System.Drawing.Point(419, 290);
            this.txtDateLastStateChange.Margin = new System.Windows.Forms.Padding(2);
            this.txtDateLastStateChange.Name = "txtDateLastStateChange";
            this.txtDateLastStateChange.ReadOnly = true;
            this.txtDateLastStateChange.Size = new System.Drawing.Size(173, 30);
            this.txtDateLastStateChange.TabIndex = 60;
            // 
            // txtMake
            // 
            this.txtMake.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMake.Location = new System.Drawing.Point(420, 354);
            this.txtMake.Margin = new System.Windows.Forms.Padding(2);
            this.txtMake.Name = "txtMake";
            this.txtMake.Size = new System.Drawing.Size(173, 30);
            this.txtMake.TabIndex = 59;
            // 
            // txtModel
            // 
            this.txtModel.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModel.Location = new System.Drawing.Point(420, 321);
            this.txtModel.Margin = new System.Windows.Forms.Padding(2);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(173, 30);
            this.txtModel.TabIndex = 58;
            // 
            // lblStorage
            // 
            this.lblStorage.AutoSize = true;
            this.lblStorage.BackColor = System.Drawing.Color.Transparent;
            this.lblStorage.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStorage.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblStorage.Location = new System.Drawing.Point(347, 613);
            this.lblStorage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStorage.Name = "lblStorage";
            this.lblStorage.Size = new System.Drawing.Size(73, 23);
            this.lblStorage.TabIndex = 57;
            this.lblStorage.Text = "Storage:";
            // 
            // lblOS
            // 
            this.lblOS.AutoSize = true;
            this.lblOS.BackColor = System.Drawing.Color.Transparent;
            this.lblOS.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOS.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblOS.Location = new System.Drawing.Point(347, 580);
            this.lblOS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOS.Name = "lblOS";
            this.lblOS.Size = new System.Drawing.Size(36, 23);
            this.lblOS.TabIndex = 56;
            this.lblOS.Text = "OS:";
            // 
            // lblPictureAsset
            // 
            this.lblPictureAsset.AutoSize = true;
            this.lblPictureAsset.BackColor = System.Drawing.Color.Transparent;
            this.lblPictureAsset.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPictureAsset.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblPictureAsset.Location = new System.Drawing.Point(261, 456);
            this.lblPictureAsset.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPictureAsset.Name = "lblPictureAsset";
            this.lblPictureAsset.Size = new System.Drawing.Size(223, 23);
            this.lblPictureAsset.TabIndex = 55;
            this.lblPictureAsset.Text = "Asset Image URL (Optional):";
            // 
            // lblDataLastStateChange
            // 
            this.lblDataLastStateChange.AutoSize = true;
            this.lblDataLastStateChange.BackColor = System.Drawing.Color.Transparent;
            this.lblDataLastStateChange.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataLastStateChange.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDataLastStateChange.Location = new System.Drawing.Point(262, 293);
            this.lblDataLastStateChange.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDataLastStateChange.Name = "lblDataLastStateChange";
            this.lblDataLastStateChange.Size = new System.Drawing.Size(217, 23);
            this.lblDataLastStateChange.TabIndex = 54;
            this.lblDataLastStateChange.Text = "Most Recent State Change:";
            // 
            // lblMake
            // 
            this.lblMake.AutoSize = true;
            this.lblMake.BackColor = System.Drawing.Color.Transparent;
            this.lblMake.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMake.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblMake.Location = new System.Drawing.Point(347, 360);
            this.lblMake.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMake.Name = "lblMake";
            this.lblMake.Size = new System.Drawing.Size(55, 23);
            this.lblMake.TabIndex = 53;
            this.lblMake.Text = "Make:";
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.BackColor = System.Drawing.Color.Transparent;
            this.lblModel.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblModel.Location = new System.Drawing.Point(347, 324);
            this.lblModel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(62, 23);
            this.lblModel.TabIndex = 52;
            this.lblModel.Text = "Model:";
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Ebrima", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(421, 636);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(125, 33);
            this.btnDelete.TabIndex = 75;
            this.btnDelete.Text = "Delete Asset";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.Font = new System.Drawing.Font("Ebrima", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveChanges.Location = new System.Drawing.Point(278, 636);
            this.btnSaveChanges.Margin = new System.Windows.Forms.Padding(2);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(125, 33);
            this.btnSaveChanges.TabIndex = 74;
            this.btnSaveChanges.Text = "Save Changes";
            this.btnSaveChanges.UseVisualStyleBackColor = true;
            this.btnSaveChanges.Click += new System.EventHandler(this.btnSaveChanges_Click);
            // 
            // lblDisplay
            // 
            this.lblDisplay.AutoSize = true;
            this.lblDisplay.BackColor = System.Drawing.Color.Transparent;
            this.lblDisplay.Font = new System.Drawing.Font("Ebrima", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplay.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDisplay.Location = new System.Drawing.Point(315, 41);
            this.lblDisplay.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDisplay.Name = "lblDisplay";
            this.lblDisplay.Size = new System.Drawing.Size(572, 64);
            this.lblDisplay.TabIndex = 76;
            this.lblDisplay.Text = "Make changes to the asset or delete it\r\nAssign the asset to a user by typing the " +
    "User\'s ID";
            this.lblDisplay.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtLocation
            // 
            this.txtLocation.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLocation.Location = new System.Drawing.Point(420, 420);
            this.txtLocation.Margin = new System.Windows.Forms.Padding(2);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(173, 30);
            this.txtLocation.TabIndex = 78;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.BackColor = System.Drawing.Color.Transparent;
            this.lblLocation.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocation.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblLocation.Location = new System.Drawing.Point(347, 429);
            this.lblLocation.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(79, 23);
            this.lblLocation.TabIndex = 77;
            this.lblLocation.Text = "Location:";
            // 
            // pbxProfile
            // 
            this.pbxProfile.BackColor = System.Drawing.Color.Transparent;
            this.pbxProfile.Image = global::CIS_3309_Term_Project.Properties.Resources.computerSymbol;
            this.pbxProfile.Location = new System.Drawing.Point(420, 85);
            this.pbxProfile.Margin = new System.Windows.Forms.Padding(2);
            this.pbxProfile.Name = "pbxProfile";
            this.pbxProfile.Size = new System.Drawing.Size(176, 139);
            this.pbxProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxProfile.TabIndex = 79;
            this.pbxProfile.TabStop = false;
            this.pbxProfile.Validated += new System.EventHandler(this.pbxProfile_Validated);
            // 
            // txtAssetId
            // 
            this.txtAssetId.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssetId.Location = new System.Drawing.Point(420, 228);
            this.txtAssetId.Margin = new System.Windows.Forms.Padding(2);
            this.txtAssetId.Name = "txtAssetId";
            this.txtAssetId.ReadOnly = true;
            this.txtAssetId.Size = new System.Drawing.Size(173, 30);
            this.txtAssetId.TabIndex = 84;
            // 
            // lblAssetId
            // 
            this.lblAssetId.AutoSize = true;
            this.lblAssetId.BackColor = System.Drawing.Color.Transparent;
            this.lblAssetId.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssetId.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblAssetId.Location = new System.Drawing.Point(345, 237);
            this.lblAssetId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAssetId.Name = "lblAssetId";
            this.lblAssetId.Size = new System.Drawing.Size(76, 23);
            this.lblAssetId.TabIndex = 83;
            this.lblAssetId.Text = "Asset ID:";
            // 
            // txtAssignedUserID
            // 
            this.txtAssignedUserID.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssignedUserID.Location = new System.Drawing.Point(420, 259);
            this.txtAssignedUserID.Margin = new System.Windows.Forms.Padding(2);
            this.txtAssignedUserID.Name = "txtAssignedUserID";
            this.txtAssignedUserID.Size = new System.Drawing.Size(173, 30);
            this.txtAssignedUserID.TabIndex = 85;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Ebrima", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTitle.Location = new System.Drawing.Point(429, 9);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(202, 48);
            this.lblTitle.TabIndex = 101;
            this.lblTitle.Text = "Asset View";
            // 
            // frmAssetView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.BackgroundImage = global::CIS_3309_Term_Project.Properties.Resources.BlueGradientBackground;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CausesValidation = false;
            this.ClientSize = new System.Drawing.Size(989, 699);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtAssignedUserID);
            this.Controls.Add(this.txtAssetId);
            this.Controls.Add(this.lblAssetId);
            this.Controls.Add(this.pbxProfile);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.lblDisplay);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSaveChanges);
            this.Controls.Add(this.txtStorage);
            this.Controls.Add(this.cboState);
            this.Controls.Add(this.lblAssignedUserID);
            this.Controls.Add(this.txtRam);
            this.Controls.Add(this.txtCPU);
            this.Controls.Add(this.lblRAM);
            this.Controls.Add(this.lblState);
            this.Controls.Add(this.lblCPU);
            this.Controls.Add(this.btnCloseViewAsset);
            this.Controls.Add(this.chkAssetAutofill);
            this.Controls.Add(this.txtAssetImage);
            this.Controls.Add(this.txtOS);
            this.Controls.Add(this.txtDateLastStateChange);
            this.Controls.Add(this.txtMake);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.lblStorage);
            this.Controls.Add(this.lblOS);
            this.Controls.Add(this.lblPictureAsset);
            this.Controls.Add(this.lblDataLastStateChange);
            this.Controls.Add(this.lblMake);
            this.Controls.Add(this.lblModel);
            this.Font = new System.Drawing.Font("Ebrima", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmAssetView";
            this.ShowIcon = false;
            this.Text = "Asset Manager System - Asset View";
            this.Load += new System.EventHandler(this.frmAssetView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxProfile)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtStorage;
        private System.Windows.Forms.ComboBox cboState;
        private System.Windows.Forms.Label lblAssignedUserID;
        private System.Windows.Forms.TextBox txtRam;
        private System.Windows.Forms.TextBox txtCPU;
        private System.Windows.Forms.Label lblRAM;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblCPU;
        private System.Windows.Forms.Button btnCloseViewAsset;
        private System.Windows.Forms.CheckBox chkAssetAutofill;
        private System.Windows.Forms.TextBox txtAssetImage;
        private System.Windows.Forms.TextBox txtOS;
        private System.Windows.Forms.TextBox txtDateLastStateChange;
        private System.Windows.Forms.TextBox txtMake;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblStorage;
        private System.Windows.Forms.Label lblOS;
        private System.Windows.Forms.Label lblPictureAsset;
        private System.Windows.Forms.Label lblDataLastStateChange;
        private System.Windows.Forms.Label lblMake;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.PictureBox pbxProfile;
        private System.Windows.Forms.TextBox txtAssetId;
        private System.Windows.Forms.Label lblAssetId;
        private System.Windows.Forms.TextBox txtAssignedUserID;
        private System.Windows.Forms.Label lblTitle;
    }
}