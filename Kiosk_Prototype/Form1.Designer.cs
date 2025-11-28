namespace Kiosk_Prototype
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Kiosk_Prototype.Models.Product product57 = new Kiosk_Prototype.Models.Product();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Kiosk_Prototype.Models.Product product58 = new Kiosk_Prototype.Models.Product();
            Kiosk_Prototype.Models.Product product59 = new Kiosk_Prototype.Models.Product();
            Kiosk_Prototype.Models.Product product60 = new Kiosk_Prototype.Models.Product();
            Kiosk_Prototype.Models.Product product61 = new Kiosk_Prototype.Models.Product();
            Kiosk_Prototype.Models.Product product62 = new Kiosk_Prototype.Models.Product();
            Kiosk_Prototype.Models.Product product63 = new Kiosk_Prototype.Models.Product();
            this.productList1 = new Kiosk_Prototype.Components.Products.ProductList();
            this.roundedButton2 = new Kiosk_Prototype.Components.RoundedButton();
            this.roundedButton1 = new Kiosk_Prototype.Components.RoundedButton();
            this.orderSummaryControl1 = new Kiosk_Prototype.Components.OrderSummaryControl();
            this.picklist = new Kiosk_Prototype.Components.Picks.PickList();
            this.headerControllor1 = new Kiosk_Prototype.Components.HeaderControllor();
            this.countDownTimer1 = new Kiosk_Prototype.Components.CountDownTimer(this.components);
            this.SuspendLayout();
            // 
            // productList1
            // 
            this.productList1.AutoScroll = true;
            this.productList1.BackColor = System.Drawing.Color.Transparent;
            this.productList1.BorderColor = System.Drawing.Color.Black;
            this.productList1.BorderWidth = 2;
            product57.ID = 1;
            product57.Image = ((System.Drawing.Image)(resources.GetObject("product57.Image")));
            product57.Price = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            product57.Title = "Apple";
            product58.ID = 2;
            product58.Image = ((System.Drawing.Image)(resources.GetObject("product58.Image")));
            product58.Price = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            product58.Title = "Chicken";
            product59.ID = 3;
            product59.Image = ((System.Drawing.Image)(resources.GetObject("product59.Image")));
            product59.Price = new decimal(new int[] {
            3000,
            0,
            0,
            0});
            product59.Title = "Cookie";
            product60.ID = 4;
            product60.Image = ((System.Drawing.Image)(resources.GetObject("product60.Image")));
            product60.Price = new decimal(new int[] {
            4000,
            0,
            0,
            0});
            product60.Title = "Hamburger";
            product61.ID = 5;
            product61.Image = ((System.Drawing.Image)(resources.GetObject("product61.Image")));
            product61.Price = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            product61.Title = "Icecream";
            product62.ID = 6;
            product62.Image = ((System.Drawing.Image)(resources.GetObject("product62.Image")));
            product62.Price = new decimal(new int[] {
            6000,
            0,
            0,
            0});
            product62.Title = "jajjang";
            product63.ID = 7;
            product63.Image = ((System.Drawing.Image)(resources.GetObject("product63.Image")));
            product63.Price = new decimal(new int[] {
            7000,
            0,
            0,
            0});
            product63.Title = "Pizza";
            this.productList1.Items.Add(product57);
            this.productList1.Items.Add(product58);
            this.productList1.Items.Add(product59);
            this.productList1.Items.Add(product60);
            this.productList1.Items.Add(product61);
            this.productList1.Items.Add(product62);
            this.productList1.Items.Add(product63);
            this.productList1.Location = new System.Drawing.Point(22, 89);
            this.productList1.Margin = new System.Windows.Forms.Padding(1);
            this.productList1.Name = "productList1";
            this.productList1.Size = new System.Drawing.Size(770, 298);
            this.productList1.TabIndex = 8;
            this.productList1.ItemClicked += new System.EventHandler<Kiosk_Prototype.Models.Product>(this.productList1_ItemClicked_1);
            // 
            // roundedButton2
            // 
            this.roundedButton2.BackColor = System.Drawing.Color.Salmon;
            this.roundedButton2.BorderColor = System.Drawing.Color.Salmon;
            this.roundedButton2.BorderWidth = 2;
            this.roundedButton2.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.roundedButton2.ForeColor = System.Drawing.Color.White;
            this.roundedButton2.Location = new System.Drawing.Point(533, 483);
            this.roundedButton2.Margin = new System.Windows.Forms.Padding(0);
            this.roundedButton2.Name = "roundedButton2";
            this.roundedButton2.Size = new System.Drawing.Size(122, 90);
            this.roundedButton2.TabIndex = 7;
            this.roundedButton2.Text = "Cancel";
            this.roundedButton2.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // roundedButton1
            // 
            this.roundedButton1.BackColor = System.Drawing.Color.DodgerBlue;
            this.roundedButton1.BorderColor = System.Drawing.Color.DodgerBlue;
            this.roundedButton1.BorderWidth = 2;
            this.roundedButton1.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.roundedButton1.ForeColor = System.Drawing.Color.White;
            this.roundedButton1.Location = new System.Drawing.Point(670, 483);
            this.roundedButton1.Margin = new System.Windows.Forms.Padding(0);
            this.roundedButton1.Name = "roundedButton1";
            this.roundedButton1.Size = new System.Drawing.Size(122, 90);
            this.roundedButton1.TabIndex = 7;
            this.roundedButton1.Text = "Buy";
            this.roundedButton1.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // orderSummaryControl1
            // 
            this.orderSummaryControl1.BorderColor = System.Drawing.Color.DodgerBlue;
            this.orderSummaryControl1.BorderWidth = 1;
            this.orderSummaryControl1.Count = 0;
            this.orderSummaryControl1.Location = new System.Drawing.Point(533, 389);
            this.orderSummaryControl1.Margin = new System.Windows.Forms.Padding(1);
            this.orderSummaryControl1.Name = "orderSummaryControl1";
            this.orderSummaryControl1.Size = new System.Drawing.Size(259, 100);
            this.orderSummaryControl1.TabIndex = 6;
            this.orderSummaryControl1.TotalPrice = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // picklist
            // 
            this.picklist.BackColor = System.Drawing.Color.Transparent;
            this.picklist.BorderColor = System.Drawing.Color.Salmon;
            this.picklist.BorderWidth = 1;
            this.picklist.Location = new System.Drawing.Point(22, 389);
            this.picklist.Margin = new System.Windows.Forms.Padding(1);
            this.picklist.Name = "picklist";
            this.picklist.Size = new System.Drawing.Size(490, 184);
            this.picklist.TabIndex = 4;
            this.picklist.ItemValueChanged += new Kiosk_Prototype.Components.Picks.ItemValueChangedHandler(this.picklist_ItemValueChanged);
            // 
            // headerControllor1
            // 
            this.headerControllor1.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerControllor1.HeaderDescriptionFunc = "Wellcome_Kiosk_Restaurant";
            this.headerControllor1.HeaderTitleFunc = "Kiosk_Restaurant";
            this.headerControllor1.Location = new System.Drawing.Point(0, 0);
            this.headerControllor1.Margin = new System.Windows.Forms.Padding(1);
            this.headerControllor1.Name = "headerControllor1";
            this.headerControllor1.Size = new System.Drawing.Size(810, 111);
            this.headerControllor1.TabIndex = 0;
            // 
            // countDownTimer1
            // 
            this.countDownTimer1.WaitSeconds = 10;
            this.countDownTimer1.Tick += new Kiosk_Prototype.Components.CountDownTickEventHandler(this.countDownTimer1_Tick_1);
            this.countDownTimer1.CountDownEnded += new System.Action(this.countDownTimer1_CountDownEnded);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(810, 581);
            this.Controls.Add(this.productList1);
            this.Controls.Add(this.roundedButton2);
            this.Controls.Add(this.roundedButton1);
            this.Controls.Add(this.orderSummaryControl1);
            this.Controls.Add(this.picklist);
            this.Controls.Add(this.headerControllor1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private Components.HeaderControllor headerControllor1;
        private Components.Picks.PickList picklist;
        private Components.OrderSummaryControl orderSummaryControl1;
        private Components.RoundedButton roundedButton1;
        private Components.RoundedButton roundedButton2;
        private Components.CountDownTimer countDownTimer1;
        private Components.Products.ProductList productList1;
    }
}

