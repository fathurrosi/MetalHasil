using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;
using MetalHasil.Dto;
using MetalHasil.Dta;

namespace MetalHasil.v2.Master
{
    public partial class frmPrivilege : MasterPage, ITransButton
    {
        List<Privilege> PrivilegeList = new List<Privilege>();
        public enum RoleAccess
        {
            AllowRead,
            AllowCreate,
            AllowUpdate,
            AllowDelete,
            AllowPrint
        }

        public class ItemHelper
        {
            public ItemHelper(RoleAccess roleAccess, int roleID, int menuID, bool check)
            {
                RoleAccess = roleAccess;
                RoleID = roleID;
                MenuID = menuID;
                Check = check;
            }
            public int RoleID { get; set; }
            public int MenuID { get; set; }
            public RoleAccess RoleAccess { get; set; }
            public bool Check { get; set; }
            public override string ToString()
            {
                return RoleAccess.ToString();
            }
        }

        public frmPrivilege()
        {
            InitializeComponent();

            cbCreate.Tag = RoleAccess.AllowCreate;
            cbUpdate.Tag = RoleAccess.AllowUpdate;
            cbDelete.Tag = RoleAccess.AllowDelete;
            cbPrint.Tag = RoleAccess.AllowPrint;

            cbCreate.CheckedChanged += new EventHandler(CheckedChanged);
            cbUpdate.CheckedChanged += new EventHandler(CheckedChanged);
            cbDelete.CheckedChanged += new EventHandler(CheckedChanged);
            cbPrint.CheckedChanged += new EventHandler(CheckedChanged);



        }

        void EnableCheckBox(bool enable)
        {
            cbCreate.Enabled = enable;
            cbUpdate.Enabled = enable;
            cbDelete.Enabled = enable;
            cbPrint.Enabled = enable;
        }

        public int SelectedRoleID
        {
            get
            {
                int roleID = 0;
                int.TryParse(cboRole.SelectedValue.ToString(), out roleID);
                return roleID;
            }
        }

        private void frmPrivilege_Load(object sender, EventArgs e)
        {
            cboRole.ValueMember = "ID";
            cboRole.DisplayMember = "Name";
            cboRole.DataSource = RoleItem.GetRoles();
            cboRole.SelectedIndex = 0;

            LoadData();
        }

        void LoadData()
        {
            PrivilegeList = PrivilegeItem.GetByRoleID(SelectedRoleID);

            tvPrivilege.Nodes.Clear();
            List<MetalHasil.Dto.Menu> list = MetalHasil.Dta.MenuItem.GetMenus();
            List<MetalHasil.Dto.Menu> parentList = list.Where(t => t.ParentID == 0).OrderBy(t => t.Sequence).ToList();
            TreeNode root = new TreeNode();
            root.Text = "Daftar Menu";
            root.Name = "Root";

            parentList.ForEach(t =>
            {
                TreeNode parent = new TreeNode();
                parent.Name = t.ID.ToString();
                parent.Text = t.Name;
                parent.Tag = t;
                parent.ToolTipText = t.Description;
                Privilege item = PrivilegeList.Where(p => p.MenuID == t.ID).FirstOrDefault();
                parent.Checked = (item != null) ? item.AllowRead : false;

                if (list.Where(t1 => t1.ParentID == t.ID).Count() > 0)
                    LoadMenu(parent, list, t.ID, PrivilegeList);

                root.Nodes.Add(parent);
            });

            tvPrivilege.Nodes.Add(root);
            tvPrivilege.ExpandAll();
            EnableCheckBox(false);
        }

        void LoadMenu(TreeNode tMenuItem, List<MetalHasil.Dto.Menu> list, int parentID, List<Privilege> prevList)
        {
            list.Where(t => t.ParentID == parentID).ToList().ForEach(t =>
            {
                TreeNode child = new TreeNode();
                child.Name = t.Code;
                child.Text = t.Name;
                child.Tag = t;
                child.ToolTipText = t.Description;

                if (list.Where(t1 => t1.ParentID == t.ID).Count() > 0)
                    LoadMenu(child, list, t.ID, prevList);

                Privilege item = prevList.Where(p => p.MenuID == t.ID).FirstOrDefault();
                child.Checked = (item != null) ? item.AllowRead : false;
                tMenuItem.Nodes.Add(child);

            });
        }

        void SetRoleAccess(int roleID, int menuID, bool isChecked, RoleAccess roleAccess)
        {
            Privilege item = null;
            if (PrivilegeList.Where(t => t.RoleID == roleID && t.MenuID == menuID).Count() == 0)
            {
                item = new Privilege();
                item.MenuID = menuID;
                item.RoleID = roleID;

                if (roleAccess == RoleAccess.AllowCreate) item.AllowCreate = isChecked;
                else if (roleAccess == RoleAccess.AllowDelete) item.AllowDelete = isChecked;
                else if (roleAccess == RoleAccess.AllowPrint) item.AllowPrint = isChecked;
                else if (roleAccess == RoleAccess.AllowUpdate) item.AllowUpdate = isChecked;
                PrivilegeList.Add(item);
            }
            else
            {
                for (int i = 0; i < PrivilegeList.Count; i++)
                {
                    item = PrivilegeList[i];
                    if (item.MenuID == menuID && item.RoleID == roleID)
                    {
                        if (roleAccess == RoleAccess.AllowCreate) PrivilegeList[i].AllowCreate = isChecked;
                        else if (roleAccess == RoleAccess.AllowDelete) PrivilegeList[i].AllowDelete = isChecked;
                        else if (roleAccess == RoleAccess.AllowPrint) PrivilegeList[i].AllowPrint = isChecked;
                        else if (roleAccess == RoleAccess.AllowUpdate) PrivilegeList[i].AllowUpdate = isChecked;
                        else if (roleAccess == RoleAccess.AllowRead) PrivilegeList[i].AllowRead = isChecked;
                        break;
                    }
                }
            }
        }

        void CheckAllChildNodes(TreeNode tNode, bool nodeChecked)
        {
            foreach (TreeNode node in tNode.Nodes)
            {
                RoleAccess rAccess = RoleAccess.AllowRead;
                node.Checked = nodeChecked;
                MetalHasil.Dto.Menu menu = (MetalHasil.Dto.Menu)node.Tag;
                if (menu != null) SetRoleAccess(SelectedRoleID, menu.ID, node.Checked, rAccess);

                if (node.Nodes.Count > 0)
                    CheckAllChildNodes(node, nodeChecked);
            }
        }

        public override void _Save()
        {
            if (IsValid()) Save();
            base._Save();
        }

        public bool IsValid()
        {
            if (cboRole.SelectedIndex == -1)
            {
                cboRole.Focus();
                return false;
            }
            return true;
        }

        public void Save()
        {
            try
            {
                PrivilegeItem.Update(PrivilegeList);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                Utilities.ShowInformation("Data berhasil disimpan");
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                Utilities.ShowInformation(ex.Message);
                this.DialogResult = System.Windows.Forms.DialogResult.Retry;
            }
        }

        List<Privilege> IterateTreeNode(TreeNode node)
        {
            List<Privilege> pList = new List<Privilege>();
            foreach (TreeNode childNode in node.Nodes)
            {
                if (childNode.Checked)
                {
                    MetalHasil.Dto.Menu menu = (MetalHasil.Dto.Menu)childNode.Tag;
                    Privilege p = new Privilege();
                    p.MenuID = menu.ID;
                    p.RoleID = SelectedRoleID;
                    pList.Add(p);
                }

                if (childNode.Nodes.Count > 0)
                {
                    List<Privilege> result = IterateTreeNode(childNode);
                    pList.AddRange(result);
                }
            }
            return pList;
        }

        public void Cancel()
        {
            //this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void tv_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Action != TreeViewAction.Unknown)
            {
                RoleAccess rAccess = RoleAccess.AllowRead;
                MetalHasil.Dto.Menu menu = (MetalHasil.Dto.Menu)e.Node.Tag;
                if (menu != null) SetRoleAccess(SelectedRoleID, menu.ID, e.Node.Checked, rAccess);

                if (e.Node.Nodes.Count > 0)
                    CheckAllChildNodes(e.Node, e.Node.Checked);
            }
        }

        private void tvPrivilege_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var temp = e.Action;
            //clbPrivilege.Items.Clear();
            TreeNode node = e.Node;
            MetalHasil.Dto.Menu m = (MetalHasil.Dto.Menu)node.Tag;
            if (m == null) return;
            int roleID = 0;
            int.TryParse(string.Format("{0}", cboRole.SelectedValue), out roleID);

            Privilege item = PrivilegeList.Where(t => t.RoleID == roleID && t.MenuID == m.ID).FirstOrDefault();

            cbCreate.Checked = (item == null) ? false : item.AllowCreate;
            cbUpdate.Checked = (item == null) ? false : item.AllowUpdate;
            cbDelete.Checked = (item == null) ? false : item.AllowDelete;
            cbPrint.Checked = (item == null) ? false : item.AllowPrint;

            EnableCheckBox(true);
        }

        private void clbPrivilege_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            //ItemHelper itemHelper = (ItemHelper)clbPrivilege.SelectedItem;
            //if (itemHelper != null)
            //{
            //    bool check = e.NewValue.ToString().ToLower() == "checked" ? true : false;
            //    SetRoleAccess(itemHelper.RoleID, itemHelper.MenuID, check, itemHelper.RoleAccess);
            //}
        }

        private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void CheckedChanged(object sender, EventArgs e)
        {
            CheckBox cb = (CheckBox)sender;
            TreeNode node = tvPrivilege.SelectedNode;
            if (node == null)
            {
                Utilities.ShowInformation("Pilih menu yang akan dikasih akses");
                return;
            }
            MetalHasil.Dto.Menu m = (MetalHasil.Dto.Menu)node.Tag;
            if (m == null) return;
            int roleID = 0;
            int.TryParse(string.Format("{0}", cboRole.SelectedValue), out roleID);


            RoleAccess ra = (RoleAccess)cb.Tag;
            SetRoleAccess(roleID, m.ID, cb.Checked, ra);
        }


    }
}
