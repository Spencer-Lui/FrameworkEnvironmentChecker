namespace FrameworkEnvironmentChecker
{
    partial class EnvironmentChecker
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lblWindows = new System.Windows.Forms.Label();
            this.lblArchitecture = new System.Windows.Forms.Label();
            this.lblFramework = new System.Windows.Forms.Label();
            this.lblRelease = new System.Windows.Forms.Label();
            this.lblCompatibility = new System.Windows.Forms.Label();
            this.lblWindowsResult = new System.Windows.Forms.Label();
            this.lblArchitectureResult = new System.Windows.Forms.Label();
            this.lblFrameworkResult = new System.Windows.Forms.Label();
            this.lblReleaseResult = new System.Windows.Forms.Label();
            this.lblCompatibilityResult = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // lblWindows
            // 
            this.lblWindows.AutoSize = true;
            this.lblWindows.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblWindows.Location = new System.Drawing.Point(49, 52);
            this.lblWindows.Name = "lblWindows";
            this.lblWindows.Size = new System.Drawing.Size(143, 20);
            this.lblWindows.TabIndex = 0;
            this.lblWindows.Text = "Windows Version";
            // 
            // lblArchitecture
            // 
            this.lblArchitecture.AutoSize = true;
            this.lblArchitecture.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblArchitecture.Location = new System.Drawing.Point(49, 111);
            this.lblArchitecture.Name = "lblArchitecture";
            this.lblArchitecture.Size = new System.Drawing.Size(129, 20);
            this.lblArchitecture.TabIndex = 1;
            this.lblArchitecture.Text = "OS Architecture";
            // 
            // lblFramework
            // 
            this.lblFramework.AutoSize = true;
            this.lblFramework.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblFramework.Location = new System.Drawing.Point(49, 180);
            this.lblFramework.Name = "lblFramework";
            this.lblFramework.Size = new System.Drawing.Size(161, 20);
            this.lblFramework.TabIndex = 2;
            this.lblFramework.Text = "Installed Framework";
            // 
            // lblRelease
            // 
            this.lblRelease.AutoSize = true;
            this.lblRelease.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblRelease.Location = new System.Drawing.Point(49, 241);
            this.lblRelease.Name = "lblRelease";
            this.lblRelease.Size = new System.Drawing.Size(156, 20);
            this.lblRelease.TabIndex = 3;
            this.lblRelease.Text = "Framework Release";
            // 
            // lblCompatibility
            // 
            this.lblCompatibility.AutoSize = true;
            this.lblCompatibility.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblCompatibility.Location = new System.Drawing.Point(49, 309);
            this.lblCompatibility.Name = "lblCompatibility";
            this.lblCompatibility.Size = new System.Drawing.Size(201, 20);
            this.lblCompatibility.TabIndex = 4;
            this.lblCompatibility.Text = "Framework Compatibility";
            // 
            // lblWindowsResult
            // 
            this.lblWindowsResult.AutoSize = true;
            this.lblWindowsResult.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblWindowsResult.Location = new System.Drawing.Point(406, 52);
            this.lblWindowsResult.Name = "lblWindowsResult";
            this.lblWindowsResult.Size = new System.Drawing.Size(68, 20);
            this.lblWindowsResult.TabIndex = 5;
            this.lblWindowsResult.Text = "Waiting";
            // 
            // lblArchitectureResult
            // 
            this.lblArchitectureResult.AutoSize = true;
            this.lblArchitectureResult.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblArchitectureResult.Location = new System.Drawing.Point(406, 111);
            this.lblArchitectureResult.Name = "lblArchitectureResult";
            this.lblArchitectureResult.Size = new System.Drawing.Size(68, 20);
            this.lblArchitectureResult.TabIndex = 6;
            this.lblArchitectureResult.Text = "Waiting";
            // 
            // lblFrameworkResult
            // 
            this.lblFrameworkResult.AutoSize = true;
            this.lblFrameworkResult.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblFrameworkResult.Location = new System.Drawing.Point(406, 180);
            this.lblFrameworkResult.Name = "lblFrameworkResult";
            this.lblFrameworkResult.Size = new System.Drawing.Size(68, 20);
            this.lblFrameworkResult.TabIndex = 7;
            this.lblFrameworkResult.Text = "Waiting";
            // 
            // lblReleaseResult
            // 
            this.lblReleaseResult.AutoSize = true;
            this.lblReleaseResult.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblReleaseResult.Location = new System.Drawing.Point(406, 241);
            this.lblReleaseResult.Name = "lblReleaseResult";
            this.lblReleaseResult.Size = new System.Drawing.Size(68, 20);
            this.lblReleaseResult.TabIndex = 8;
            this.lblReleaseResult.Text = "Waiting";
            // 
            // lblCompatibilityResult
            // 
            this.lblCompatibilityResult.AutoSize = true;
            this.lblCompatibilityResult.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblCompatibilityResult.Location = new System.Drawing.Point(406, 309);
            this.lblCompatibilityResult.Name = "lblCompatibilityResult";
            this.lblCompatibilityResult.Size = new System.Drawing.Size(68, 20);
            this.lblCompatibilityResult.TabIndex = 9;
            this.lblCompatibilityResult.Text = "Waiting";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblResult.Location = new System.Drawing.Point(53, 371);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(56, 20);
            this.lblResult.TabIndex = 10;
            this.lblResult.Text = "Ready";
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblCountdown.Location = new System.Drawing.Point(410, 371);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(49, 20);
            this.lblCountdown.TabIndex = 11;
            this.lblCountdown.Text = "空白";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(53, 420);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(691, 23);
            this.progressBar1.TabIndex = 12;
            // 
            // EnvironmentChecker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 463);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblCountdown);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblCompatibilityResult);
            this.Controls.Add(this.lblReleaseResult);
            this.Controls.Add(this.lblFrameworkResult);
            this.Controls.Add(this.lblArchitectureResult);
            this.Controls.Add(this.lblWindowsResult);
            this.Controls.Add(this.lblCompatibility);
            this.Controls.Add(this.lblRelease);
            this.Controls.Add(this.lblFramework);
            this.Controls.Add(this.lblArchitecture);
            this.Controls.Add(this.lblWindows);
            this.Name = "EnvironmentChecker";
            this.Text = "FrameworkEnvironmentChecker";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWindows;
        private System.Windows.Forms.Label lblArchitecture;
        private System.Windows.Forms.Label lblFramework;
        private System.Windows.Forms.Label lblRelease;
        private System.Windows.Forms.Label lblCompatibility;
        private System.Windows.Forms.Label lblWindowsResult;
        private System.Windows.Forms.Label lblArchitectureResult;
        private System.Windows.Forms.Label lblFrameworkResult;
        private System.Windows.Forms.Label lblReleaseResult;
        private System.Windows.Forms.Label lblCompatibilityResult;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}

