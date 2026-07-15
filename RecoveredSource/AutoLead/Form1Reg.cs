#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using AutoLead.Properties;
using Claunia.PropertyList;
using IPAddressControlLib;
using IniParser;
using IniParser.Model;
using Ionic.Zip;
using Microsoft.VisualBasic.FileIO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RNCryptor;
using RemoteViewing.Vnc;
using RemoteViewing.Windows.Forms;
using Renci.SshNet;
using Renci.SshNet.Sftp;
using WinSCP;
using jLib;

namespace AutoLead;

public class Form1Reg : Form, IDeviceConnectDelegate
{
	public class SemiNumericComparer : IComparer<string>
	{
		public static bool IsNumeric(string value)
		{
			int result;
			return int.TryParse(value, out result);
		}

		public int Compare(string s1, string s2)
		{
			bool flag = IsNumeric(s1);
			bool flag2 = IsNumeric(s2);
			if (flag && flag2)
			{
				int num = Convert.ToInt32(s1);
				int num2 = Convert.ToInt32(s2);
				if (num > num2)
				{
					return 1;
				}
				if (num < num2)
				{
					return -1;
				}
				return 0;
			}
			if (flag)
			{
				return -1;
			}
			if (flag2)
			{
				return 1;
			}
			return string.Compare(s1, s2, ignoreCase: true, CultureInfo.InvariantCulture);
		}
	}

	public static int versionX = 8;

	private bool debug = false;

	private int portver = 2702;

	private string rrsExFile = "";

	private int rrsExSize = 0;

	private string serverhost1 = "https://autolead.hpmegagoal.com/";

	private string sshserver2 = "https://hpmegagoal.com/";

	private string serverolddevice = "";

	private string smsru_number = "";

	private string smsru_id = "";

	private string smsru_sms = "";

	private AuthoriseDevice deviceinfo = new AuthoriseDevice();

	private List<DataCSV> listDataCSV = new List<DataCSV>();

	private string privatekey = "autoleadios";

	private string privatekey9 = "corona2019";

	private DateTime timenext = default(DateTime);

	private string idfaold = "";

	private bool autogetrrslist = false;

	private List<textvar> textvars = new List<textvar>();

	private List<textvar> textvars2 = new List<textvar>();

	private string savecomment = "";

	private bool noloadurl = false;

	private bool check_rrs_otp = true;

	private int daycheckrrs = 8;

	private List<string> ipcomment = new List<string>();

	private OldDevice olddv = new OldDevice();

	private List<OldDevice> listOldDevice = new List<OldDevice>();

	private DeviceGeneral currentDeviceGeneral = new DeviceGeneral();

	private List<DeviceGeneral> listDeviceGeneral = new List<DeviceGeneral>();

	private static bool verbose = false;

	private List<double> ios_fake = new List<double>
	{
		16.0, 16.1, 16.2, 16.3, 16.4, 16.5, 16.6, 16.7, 17.0, 17.1,
		17.2, 17.3, 17.4, 17.5, 17.6, 17.7, 18.0, 18.1, 18.2, 18.3,
		18.4
	};

	private List<string> countrylistlumi = new List<string>
	{
		"JP", "AD", "AE", "AF", "AG", "AI", "AL", "AM", "AO", "AR",
		"AS", "AT", "AU", "AW", "AX", "AZ", "BA", "BB", "BD", "BE",
		"BF", "BG", "BH", "BI", "BJ", "BL", "BM", "BN", "BO", "BQ",
		"BR", "BS", "BT", "BW", "BY", "BZ", "CA", "CD", "CF", "CG",
		"CH", "CI", "CK", "CL", "CM", "CN", "CO", "CR", "CU", "CV",
		"CW", "CX", "CY", "CZ", "DE", "DJ", "DK", "DM", "DO", "DZ",
		"EC", "EE", "EG", "EH", "ER", "ES", "ET", "FI", "FJ", "FM",
		"FO", "FR", "GA", "GB", "GD", "GE", "GF", "GG", "GH", "GI",
		"GL", "GM", "GN", "GP", "GQ", "GR", "GT", "GU", "GW", "GY",
		"HK", "HN", "HR", "HT", "HU", "ID", "IE", "IL", "IM", "IN",
		"IO", "IQ", "IR", "IS", "IT", "JE", "JM", "JO", "JP", "KE",
		"KG", "KH", "KI", "KM", "KN", "KP", "KR", "KW", "KY", "KZ",
		"LA", "LB", "LC", "LI", "LK", "LR", "LS", "LT", "LU", "LV",
		"LY", "MA", "MC", "MD", "ME", "MF", "MG", "MH", "MK", "ML",
		"MM", "MN", "MO", "MP", "MQ", "MR", "MS", "MT", "MU", "MV",
		"MW", "MX", "MY", "MZ", "NA", "NC", "NE", "NG", "NI", "NL",
		"NO", "NP", "NR", "NZ", "OM", "PA", "PE", "PF", "PG", "PH",
		"PK", "PL", "PM", "PR", "PS", "PT", "PW", "PY", "QA", "RE",
		"RO", "RS", "RU", "RW", "SA", "SB", "SC", "SD", "SE", "SG",
		"SI", "SK", "SL", "SM", "SN", "SO", "SR", "SS", "ST", "SV",
		"SX", "SY", "SZ", "TC", "TD", "TG", "TH", "TJ", "TL", "TM",
		"TN", "TO", "TR", "TT", "TW", "TZ", "UA", "UG", "US", "UY",
		"UZ", "VA", "VC", "VE", "VG", "VI", "VN", "VU", "WF", "WS",
		"XK", "YE", "YT", "ZA", "ZM", "ZW"
	};

	private List<string> countrylistmicro = new List<string>();

	private List<string> countryVipToCode = new List<string>();

	private int countrrs = 0;

	private OfferOption optionform = new OfferOption();

	private OfferOption optionformGlobal = new OfferOption();

	private List<offerItem> offerListItem;

	private List<offerItem> offerListItemGlobal;

	private List<appDetail> AppList;

	public List<geo> listGeo;

	public string documentfolder;

	private DeviceCommunicator deviceComm;

	private command cmd;

	private deviceInfo DeviceInfo;

	public commandResult cmdResult;

	private int maxwait;

	private int maxTimeOpenApp;

	private Process bitproc;

	private EnumRunningSTT runningstt;

	private SoundPlayer player = new SoundPlayer(AppDomain.CurrentDomain.BaseDirectory + "alert.wav");

	private List<NumericUpDown> listRRSmin = new List<NumericUpDown>();

	private List<NumericUpDown> listRRSmax = new List<NumericUpDown>();

	public string GlobalSettingFolder = AppDomain.CurrentDomain.BaseDirectory + "GlobalSetting\\";

	public int changes;

	public int c_listoff;

	public int c_ssh;

	public int c_vip;

	public int c_othersetting;

	public int c_startall;

	public int c_resetall;

	public int c_stopall;

	public int changeslocal;

	public int c_listofflocal;

	public int c_sshlocal;

	public int c_viplocal;

	public int c_othersettinglocal;

	public int c_startalllocal;

	public int c_resetalllocal;

	public int c_stopalllocal;

	private List<vipaccount> listvipacc;

	private bool _sshssh;

	private int first = 0;

	private List<backup> listbackup;

	private string tempproxytool;

	private string tempproxycountry;

	private ListViewColumnSorter lvwColumnSorter;

	private List<ScriptEntity> listScriptRRS = new List<ScriptEntity>();

	private List<ScriptEntity> listScriptAL = new List<ScriptEntity>();

	public int changesssh;

	private List<ssh> listssh = new List<ssh>();

	private int recordstep = 0;

	private int prevx = 0;

	private int prevy = 0;

	private string scriptstatus;

	private DateTime clicklast;

	private DateTime recprev;

	private int runtime = 0;

	private int backuptime = 0;

	private int passnewtime = 0;

	private List<string> listPartialScript;

	private string currentEmail;

	private Label labelDateExpired;

	private Label label23;

	private ImageList imageList1;

	private ContextMenuStrip contextMenuStrip4;

	private ToolStripMenuItem deleteToolStripMenuItem2;

	private ComboBox comScriptToRun;

	private ComboBox comScriptToRunAL;

	private TextBox textBoxScriptAL;

	private ListView listViewScriptAL;

	private Button btnTestScriptAL;

	private Button btnAddScriptAL;

	private TabPage tabPageScriptAL;

	private ListView listViewSlotAL;

	private Button btnAddScript;

	private Button btnTestScript;

	private ListView listViewSlot;

	private TextBox textBoxScript;

	private ListView listViewScript;

	private Label label35;

	private Label label16;

	private TabPage tabPageScriptRRS;

	private TabControl tabControl1;

	private IContainer components;

	private Button btClose;

	private Label lblStatusMsg;

	private Label label2;

	private Button btConnect;

	private IPAddressControl DeviceIpControl;

	private Label label3;

	private ComboBox combProxytool;

	private Label label5;

	private Label labelSerial;

	private NumericUpDown numericPort;

	private Label label20;

	private ComboBox combCountry;

	private Label label21;

	private Button btProxyApply;

	private GroupBox groupBox1;

	private Button btChangeIP;

	private TabPage tabSupport;

	private TrackBar trackBar1;

	private Button btOpenURL;

	private TextBox txtUrl;

	private GroupBox groupBox3;

	private Button btnEnableDisableMouse;

	private TextBox textBox7;

	private Label label18;

	private Label label19;

	private TextBox textBox8;

	private TextBox textBox3;

	private Button btnPlayScript;

	private Button btnRefreshApp;

	private Label label11;

	private Button btBackupApp;

	private Button btOpenApp;

	private Button btWipeApp;

	private ComboBox wipecombo;

	private PictureBox pictureBox1;

	private TabPage tabRRS;

	private Button button27;

	private Label label9;

	private NumericUpDown numRRSTimeWait;

	private Label label8;

	private Button bkreset;

	private Button button19;

	private Button button17;

	private Button button16;

	private Button button15;

	private ListView listViewRRS;

	private ColumnHeader columnHeader7;

	private ColumnHeader columnHeader8;

	private ColumnHeader columnHeader9;

	private TabControl tabControl2;

	private TabPage tabPage3;

	private Label labeltotalssh;

	private Button button25;

	private Button button24;

	private Button button22;

	private Button button8;

	private Button button14;

	private Button importfromfile;

	private ListView listView2;

	private ColumnHeader columnHeader1;

	private ColumnHeader columnHeader2;

	private ColumnHeader columnHeader3;

	private ColumnHeader columnHeader4;

	private TabPage tabPage4;

	private GroupBox groupBox2;

	private TextBox vippassword;

	private TextBox vipid;

	private Label label10;

	private Label label7;

	private Button vipadd;

	private Button vipdelete;

	private ListView listViewVip72;

	private ColumnHeader colVipUsername;

	private ColumnHeader colVipPass;

	private ColumnHeader columnHeaderScript;

	private ColumnHeader columnHeaderScript2;

	private TabPage tabAutolead;

	private NumericUpDown itunesY;

	private Label label22;

	private NumericUpDown itunesX;

	private Label label17;

	private NumericUpDown safariY;

	private NumericUpDown safariX;

	private Label label15;

	private Button btReset;

	private CheckBox cbWipeFull;

	private Button btStart;

	private CheckBox cbUseBackup;

	private Button btRemoveAllOffer;

	private Button btRemoveOffer;

	private Button btEditOffer;

	private Button btAddOffer;

	private ListView listView1;

	private ColumnHeader offername;

	private ColumnHeader offerurl;

	private ColumnHeader appname;

	private ColumnHeader timedelay;

	private ColumnHeader usescript;

	private TabControl Contact;

	private CheckBox autoreconnect;

	private TextBox textBox4;

	private Button button29;

	private Label label26;

	private Button btRecord;

	private TextBox comment;

	private Label label27;

	private ColumnHeader columnHeader10;

	private ColumnHeader columnHeader11;

	private ColumnHeader columnHeader12;

	private Button button31;

	private Label label29;

	private NumericUpDown numBackupRate;

	private Label backupoftime;

	private Label runoftime;

	private Label backuprate;

	private Label ss_dead;

	private Label ssh_used;

	private Label ssh_live;

	private Label ssh_uncheck;

	private TabPage tabSetting;

	private GroupBox groupBox7;

	private Label label32;

	private NumericUpDown numLimitWrong;

	private CheckBox checkStopWhenWrong;

	private Label label31;

	private NumericUpDown numMaxLoadUrl;

	private Label label30;

	private TabPage tabScript;

	private ColumnHeader columnHeader14;

	private ColumnHeader columnHeader13;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem deleteToolStripMenuItem;

	private ContextMenuStrip contextMenuStrip2;

	private ToolStripMenuItem deleteToolStripMenuItem1;

	private ToolStripMenuItem moveToSlotToolStripMenuItem;

	private ToolStripMenuItem toolStripMenuItem1;

	private ColumnHeader columnHeader15;

	private CheckBox cbRRSRandomScript;

	private CheckBox cbUseScriptRRS;

	private NumericUpDown numCountRun;

	private CheckBox cbLimitRunTime;

	private Button expandScriptBtn;

	private ColumnHeader columnHeader16;

	private CheckBox cbSaveIpOnCmt;

	private TabPage tabPage10;

	private Button btnImportAllSetting;

	private Button btnExportAllSetting;

	private Button button47;

	private Button button53;

	private Button button52;

	private Button button54;

	private Button btCheckVip;

	private Label label43;

	private NumericUpDown numMaxWipeData;

	private CheckBox cbRefreshSSH;

	private Button respringBtn;

	private Label label63;

	private GroupBox groupBox9;

	private CheckBox cbiPhoneModel;

	private CheckBox cbiPadModel;

	private GroupBox groupBox6;

	private NumericUpDown longtitude;

	private Label comFakeTimezone;

	private CheckBox cbFakeGPS;

	private CheckBox cbFakeCarrier;

	private Label label41;

	private CheckBox cbFakeTimezone;

	private Label label40;

	private CheckBox cbCustomCountry;

	private NumericUpDown latitude;

	private ComboBox comFakeCountry;

	private CheckBox cbFakeLanguage;

	private ComboBox comFakeRegion;

	private CheckBox cbFakeRegion;

	private ComboBox comFakeLanguage;

	private CheckBox cbAutoFakeLocation;

	private RichTextBox txtScriptSupport;

	private CheckBox sameVip;

	private Button pausescript;

	private Button button66;

	private Label l_autover;

	private CheckBox checkSmartLink;

	private CheckBox checkAppWrong;

	private CheckBox cbCheckCountryRRS;

	private TextBox textBox5;

	private ListView listView5;

	private CheckBox cbRRSThenLead;

	private CheckBox cbRandomRRS;

	private CheckBox cbRRSLoop;

	private Label label1;

	private TextBox vipToken;

	private ColumnHeader colVipToken;

	private Button btnRenewVip;

	private CheckBox cbTitTit;

	private Label label34;

	private Button btChangePort;

	private Button button13;

	private Label label4;

	private Label label6;

	private Button btnStopScriptAL;

	private Button btnStopScript;

	private ComboBox comboTextFile;

	private Button btSaveTextFile;

	private RichTextBox txtFileContent;

	private TextBox txtRandomFromFile;

	private ContextMenuStrip contextMenuScript;

	private ToolStripMenuItem randomfirstnameToolStripMenuItem;

	private ToolStripMenuItem randomlastnameToolStripMenuItem;

	private ToolStripMenuItem waitToolStripMenuItem;

	private ToolStripMenuItem wait5ToolStripMenuItem;

	private ToolStripMenuItem wait10ToolStripMenuItem;

	private ToolStripMenuItem wait15ToolStripMenuItem;

	private ToolStripMenuItem wait20ToolStripMenuItem;

	private ToolStripMenuItem randomfromfiledelEmailtxtToolStripMenuItem;

	private ToolStripMenuItem randomnumber1010ToolStripMenuItem;

	private ToolStripMenuItem randomtext1010ToolStripMenuItem;

	private ToolStripMenuItem otherToolStripMenuItem;

	private ToolStripMenuItem aToolStripMenuItem;

	private ToolStripMenuItem sendvaraToolStripMenuItem;

	private ToolStripMenuItem cToolStripMenuItem;

	private ToolStripMenuItem sendPassword123ToolStripMenuItem1;

	private ToolStripMenuItem aRandomnumber1010ToolStripMenuItem;

	private ToolStripMenuItem aRandomtext1010ToolStripMenuItem;

	private ToolStripMenuItem wait2ToolStripMenuItem;

	private ToolStripMenuItem sendKeyToolStripMenuItem;

	private ToolStripMenuItem sendHOMEToolStripMenuItem;

	private ToolStripMenuItem sendENTERToolStripMenuItem;

	private ToolStripMenuItem sendTABToolStripMenuItem;

	private ToolStripMenuItem disableProxyToolStripMenuItem;

	private ToolStripMenuItem disableproxyToolStripMenuItem1;

	private ToolStripMenuItem enableproxyToolStripMenuItem;

	private TabPage tabPage9;

	private Button btConnectMicro;

	private TextBox txtMicroToken;

	private Label label24;

	private TextBox txtMicroMember;

	private Label label13;

	private DataGridView dataMicro;

	private ToolStripMenuItem sendZipcodeToolStripMenuItem;

	private Button btGetGeoMicro;

	private Label txtVersion;

	private Label label36;

	private Button btAddMicro;

	private Button btDelMicro;

	private ListBox listMicroleaves;

	private DataGridViewTextBoxColumn microIPSocks;

	private DataGridViewTextBoxColumn microPort;

	private DataGridViewTextBoxColumn microCountry;

	private DataGridViewTextBoxColumn colMem;

	private TextBox txtIDFAParam;

	private CheckBox checkIDFA;

	private Label label12;

	private Label label28;

	private NumericUpDown numMaxRestoreRRS;

	private TabControl tabControl3;

	private TabPage tabSplit;

	private TabPage tabSelectRRS;

	private Button button60;

	private ComboBox cbRRSTimeZone;

	private Label label61;

	private CheckBox randomSelectRRS;

	private Label label57;

	private Label label58;

	private Label label59;

	private Label label60;

	private Label label56;

	private Label label55;

	private Label label54;

	private Label label53;

	private NumericUpDown RRS8max;

	private NumericUpDown RRS7max;

	private NumericUpDown RRS6max;

	private NumericUpDown RRS5max;

	private NumericUpDown RRS8min;

	private NumericUpDown RRS7min;

	private NumericUpDown RRS6min;

	private NumericUpDown RRS5min;

	private NumericUpDown RRS4max;

	private NumericUpDown RRS3max;

	private NumericUpDown RRS2max;

	private NumericUpDown RRS1max;

	private NumericUpDown RRS4min;

	private NumericUpDown RRS3min;

	private NumericUpDown RRS2min;

	private NumericUpDown RRS1min;

	private Label label49;

	private Label label50;

	private Label label51;

	private Label label52;

	private Label label48;

	private Label label47;

	private Label label46;

	private Label label45;

	private CheckBox checkRemoveOldSSH;

	private Label lbSSHDevice;

	private Label lbSplit;

	private Label lbTotalSplitSSH;

	private Button btSplitSSH;

	private RichTextBox richTextBox1;

	private DataGridView dataAutoleadWin2;

	private DataGridViewCheckBoxColumn colCheck2;

	private DataGridViewTextBoxColumn colDevice2;

	private TabPage tabRRSManager;

	private DataGridView dataAutoleadWin;

	private DataGridViewTextBoxColumn colDevice;

	private DataGridViewTextBoxColumn colRRS;

	private DataGridViewTextBoxColumn colRRSLead;

	private DataGridViewTextBoxColumn colDel;

	private DataGridViewCheckBoxColumn colCheck;

	private Button button1;

	private Button button2;

	private Button button3;

	private Label lbTotalRRSIP;

	private System.Windows.Forms.Timer timer1;

	private Label label37;

	private Button btnRefreshProtectData;

	private Button btnRemoveAppData;

	private Button btnAddAppData;

	private ListView listViewAppProtected;

	private TextBox textBox10;

	private Label label38;

	private Button btnRefreshAppList;

	private Button btnGetSubFolder;

	private Button btnBackSubFolder;

	private ListView listViewAppFolders;

	private ListBox listApp;

	private CheckBox checkPassnew;

	private Button button51;

	private Button button50;

	private Button button49;

	private Button button48;

	private Button button4;

	private DataGridView dataWin1;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	private Button button5;

	private Button button6;

	private Button button7;

	private TabPage tabAutoleadManager;

	private Button button9;

	private Button button10;

	private Button button11;

	private ListView listView3;

	private ColumnHeader columnHeader5;

	private ColumnHeader columnHeader6;

	private ColumnHeader columnHeader17;

	private ColumnHeader columnHeader18;

	private ColumnHeader columnHeader19;

	private DataGridView dataWinAutolead;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

	private Button button18;

	private Button button20;

	private Button button21;

	private GroupBox groupBox11;

	private Button button12;

	private Label txtOffPackageGl;

	private Label label14;

	private NumericUpDown numOffTime4Gl;

	private Label label65;

	private Label label68;

	private Label label69;

	private NumericUpDown numOffTime3Gl;

	private ComboBox combOffAppGl;

	private TextBox txtOffNameGl;

	private Label label81;

	private Label label84;

	private NumericUpDown numOffTime2Gl;

	private CheckBox checkOffEnableGl;

	private CheckBox checkOffRandomGl;

	private TextBox txtOffUrlGl;

	private Label label82;

	private Label label67;

	private NumericUpDown numOffTime1Gl;

	private Button button23;

	private CheckBox c_fakescreen;

	private NumericUpDown numRatepassmew;

	private Label label66;

	private Label passnewdevicetime;

	private Button button26;

	private Label label109;

	private NumericUpDown RRS30max;

	private NumericUpDown RRS30min;

	private Label label110;

	private Label label111;

	private NumericUpDown RRS29max;

	private NumericUpDown RRS29min;

	private Label label112;

	private Label label113;

	private Label label114;

	private Label label115;

	private Label label116;

	private Label label117;

	private Label label118;

	private Label label119;

	private Label label120;

	private NumericUpDown RRS28max;

	private NumericUpDown RRS27max;

	private NumericUpDown RRS26max;

	private NumericUpDown RRS25max;

	private NumericUpDown RRS28min;

	private NumericUpDown RRS27min;

	private NumericUpDown RRS26min;

	private NumericUpDown RRS25min;

	private NumericUpDown RRS24max;

	private NumericUpDown RRS23max;

	private NumericUpDown RRS22max;

	private NumericUpDown RRS21max;

	private NumericUpDown RRS24min;

	private NumericUpDown RRS23min;

	private NumericUpDown RRS22min;

	private NumericUpDown RRS21min;

	private Label label121;

	private Label label122;

	private Label label123;

	private Label label124;

	private Label label125;

	private Label label126;

	private Label label127;

	private Label label128;

	private Label label89;

	private NumericUpDown RRS20max;

	private NumericUpDown RRS20min;

	private Label label90;

	private Label label91;

	private NumericUpDown RRS19max;

	private NumericUpDown RRS19min;

	private Label label92;

	private Label label93;

	private Label label94;

	private Label label95;

	private Label label96;

	private Label label97;

	private Label label98;

	private Label label99;

	private Label label100;

	private NumericUpDown RRS18max;

	private NumericUpDown RRS17max;

	private NumericUpDown RRS16max;

	private NumericUpDown RRS15max;

	private NumericUpDown RRS18min;

	private NumericUpDown RRS17min;

	private NumericUpDown RRS16min;

	private NumericUpDown RRS15min;

	private NumericUpDown RRS14max;

	private NumericUpDown RRS13max;

	private NumericUpDown RRS12max;

	private NumericUpDown RRS11max;

	private NumericUpDown RRS14min;

	private NumericUpDown RRS13min;

	private NumericUpDown RRS12min;

	private NumericUpDown RRS11min;

	private Label label101;

	private Label label102;

	private Label label103;

	private Label label104;

	private Label label105;

	private Label label106;

	private Label label107;

	private Label label108;

	private Label label87;

	private NumericUpDown RRS10max;

	private NumericUpDown RRS10min;

	private Label label88;

	private Label label85;

	private NumericUpDown RRS9max;

	private NumericUpDown RRS9min;

	private Label label86;

	private DataGridView dataWinAutolead2;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

	private TextBox txtOffRefGl;

	private Label label62;

	private TabPage tabPage1;

	private Label label129;

	private Label label64;

	private TextBox txtScriptChungLead;

	private TextBox txtScriptChungRRS;

	private ToolStripMenuItem randomemailToolStripMenuItem;

	private Label label130;

	private Button button28;

	private GroupBox groupBox8;

	private Label label131;

	private TextBox txtDomainRRS;

	private NumericUpDown numLimitRRS;

	private Label label83;

	private NumericUpDown numOldRRSDay;

	private Label label132;

	private Label label134;

	private Label label133;

	private Button button32;

	private Button button33;

	private Button button34;

	private Button button36;

	private Button button35;

	private CheckBox cbSaveDevice;

	private ComboBox combMinVer;

	private Button btQuickConnect;

	private Button button38;

	private Label label25;

	private TabPage tabWipeSetting;

	private ListBox listRRSWipeApps;

	private ListBox listLeadWipeApps;

	private CheckBox cbRRSWipeApps;

	private CheckBox cbLeadWipeApps;

	private Button button41;

	private Button button42;

	private Button button40;

	private Button button39;

	private ListBox listDataAppWipe;

	private Button button43;

	private Button button44;

	private ComboBox combMaxVer;

	private Label label136;

	private RadioButton checkRRSSSHServer;

	private RadioButton checkRRSDirect;

	private RadioButton checkRRSManual;

	private CheckBox cbAutoFixMouse;

	private Label label137;

	private NumericUpDown numRRSLoop;

	private Label label135;

	private Label lbRRSLoop;

	private CheckBox checkFixRRS;

	private NumericUpDown numScriptPerDay;

	private Label label138;

	private GroupBox groupBox12;

	private Button button46;

	private Button button55;

	private NumericUpDown safariY3;

	private Label label139;

	private NumericUpDown safariX3;

	private Label label140;

	private ComboBox cbRRSScriptRieng;

	private TabPage tabPage2;

	private CheckBox cbAutoDelProxy;

	private Label label142;

	private RichTextBox txtSockProxy;

	private RadioButton checkRRSSSHLocal;

	private CheckBox cbAdvancedMicro;

	private Label label143;

	private NumericUpDown numAddminMicro;

	private Label label144;

	private NumericUpDown numAddminMicro2;

	private Label lbRRSFile;

	private Button button56;

	private TabPage tabPage6;

	private TextBox txtScriptURL1;

	private TabPage tabPage8;

	private TextBox txtScriptAppstore;

	private Button button65;

	private Label label70;

	private CheckBox cbCheckIPAppstore;

	private Button btInstallDeb;

	private Button button45;

	private Label lbFakeDevice;

	private ComboBox cbNetworkSave;

	private CheckBox cbHideIDFA;

	private TextBox ipAddressControl1;

	private TabPage tabPage11;

	private Label label33;

	private RichTextBox tbAPIKeyTinsoft;

	private Button button57;

	private ComboBox combProxytoolRRS2;

	private Label label39;

	private TextBox txtGetData;

	private Label label71;

	private Label label44;

	private TextBox txtScriptURL2;

	private Button button58;

	private Button button59;

	private ToolStripMenuItem randomToolStripMenuItem;

	private ToolStripMenuItem rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem;

	private CheckBox c_fake4g;

	private Button button30;

	private TabPage tabPage7;

	private Button button61;

	private RichTextBox txtByassDomain;

	private Label label42;

	private GroupBox groupBox5;

	private ComboBox cbFileInstall;

	private Label label72;

	private NumericUpDown numDeviceImport;

	private Label label73;

	private Button btInstallDeb2;

	private Button button62;

	private CheckBox checkAutoStop;

	private CheckBox checkAutoStart;

	private TextBox txtTimeStop;

	private TextBox txtTimeStart;

	private CheckBox cbSaveIdfaOnCmt;

	private Button button63;

	private TabPage tabPage12;

	private RichTextBox txtScriptProxy;

	private Label lbDayOld;

	private Label lbDayLimit;

	private CheckBox cbChangeInfoLead;

	private CheckBox cbWipeAppLead;

	private ToolStripMenuItem randomLineToolStripMenuItem;

	private ToolStripMenuItem getlinerandomdelfbtxtToolStripMenuItem;

	private ToolStripMenuItem sendline1ToolStripMenuItem;

	private ToolStripMenuItem sendline2ToolStripMenuItem;

	private CheckBox cbProxyChangeTT;

	private ComboBox combVer;

	private CheckBox cbisSock5;

	private Label label74;

	private RichTextBox txtSockProxy2;

	private CheckBox cbSkipOpenApp;

	private ComboBox combProxytoolAfterRRS;

	private MyVncControl myVncControl1;

	private Button btGetClipboard2;

	private TextBox txtDeviceClipboard2;

	private Label lbFakeDevice2;

	private Button button37;

	private Panel panel1;

	private Panel panel2;

	private TabControl tabControl4;

	private TabPage tabPage13;

	private TabPage tabPage14;

	private TabPage tabPage15;

	private TabPage tabPage16;

	private TabPage tabPage5;

	private TabPage tabPage17;

	private TabPage tabPage18;

	private TextBox txtSendText;

	private TabPage tabPage19;

	private Button button64;

	private Button btVNC;

	private CheckBox cbNoIPCheck;

	private Button btWithdraw;

	private TextBox txtBalance;

	private TextBox txtLinkGift;

	private Label label76;

	private Label label75;

	private TabPage tabPage21;

	private System.Windows.Forms.Timer timer2;

	private Button button68;

	private TabPage tabPage20;

	private Label lbWithdraw;

	private ComboBox combPhong;

	private Label label77;

	private ToolStripMenuItem rdsendabcsendxyzToolStripMenuItem;

	public bool jtool = false;

	public Crawler crawler;

	public WinSCP.Session session;

	public List<string> tweaks = new List<string>();

	public List<string> skip = new List<string>();

	public bool dont_sign = false;

	public bool uicache = false;

	public bool dont_del_empty_dirs = false;

	public bool convert = false;

	public bool rc = false;

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		RemoteViewing.Vnc.VncClient vncClient = new RemoteViewing.Vnc.VncClient();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoLead.Form1Reg));
		this.tabControl1 = new System.Windows.Forms.TabControl();
		this.tabPageScriptAL = new System.Windows.Forms.TabPage();
		this.btnStopScriptAL = new System.Windows.Forms.Button();
		this.label6 = new System.Windows.Forms.Label();
		this.comScriptToRunAL = new System.Windows.Forms.ComboBox();
		this.listViewSlotAL = new System.Windows.Forms.ListView();
		this.columnHeaderScript = new System.Windows.Forms.ColumnHeader();
		this.btnAddScriptAL = new System.Windows.Forms.Button();
		this.btnTestScriptAL = new System.Windows.Forms.Button();
		this.listViewScriptAL = new System.Windows.Forms.ListView();
		this.columnHeaderScript2 = new System.Windows.Forms.ColumnHeader();
		this.textBoxScriptAL = new System.Windows.Forms.TextBox();
		this.tabPageScriptRRS = new System.Windows.Forms.TabPage();
		this.numScriptPerDay = new System.Windows.Forms.NumericUpDown();
		this.label138 = new System.Windows.Forms.Label();
		this.btnStopScript = new System.Windows.Forms.Button();
		this.label4 = new System.Windows.Forms.Label();
		this.listViewSlot = new System.Windows.Forms.ListView();
		this.columnHeader14 = new System.Windows.Forms.ColumnHeader();
		this.btnAddScript = new System.Windows.Forms.Button();
		this.btnTestScript = new System.Windows.Forms.Button();
		this.listViewScript = new System.Windows.Forms.ListView();
		this.columnHeader13 = new System.Windows.Forms.ColumnHeader();
		this.textBoxScript = new System.Windows.Forms.TextBox();
		this.comScriptToRun = new System.Windows.Forms.ComboBox();
		this.tabPage1 = new System.Windows.Forms.TabPage();
		this.label129 = new System.Windows.Forms.Label();
		this.label64 = new System.Windows.Forms.Label();
		this.txtScriptChungLead = new System.Windows.Forms.TextBox();
		this.txtScriptChungRRS = new System.Windows.Forms.TextBox();
		this.tabPage6 = new System.Windows.Forms.TabPage();
		this.label71 = new System.Windows.Forms.Label();
		this.label44 = new System.Windows.Forms.Label();
		this.txtScriptURL2 = new System.Windows.Forms.TextBox();
		this.txtScriptURL1 = new System.Windows.Forms.TextBox();
		this.tabPage8 = new System.Windows.Forms.TabPage();
		this.txtScriptAppstore = new System.Windows.Forms.TextBox();
		this.imageList1 = new System.Windows.Forms.ImageList(this.components);
		this.colVipUsername = new System.Windows.Forms.ColumnHeader();
		this.colVipPass = new System.Windows.Forms.ColumnHeader();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.ipAddressControl1 = new System.Windows.Forms.TextBox();
		this.combCountry = new System.Windows.Forms.ComboBox();
		this.label36 = new System.Windows.Forms.Label();
		this.btChangePort = new System.Windows.Forms.Button();
		this.label23 = new System.Windows.Forms.Label();
		this.btChangeIP = new System.Windows.Forms.Button();
		this.btProxyApply = new System.Windows.Forms.Button();
		this.combProxytool = new System.Windows.Forms.ComboBox();
		this.label21 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.numericPort = new System.Windows.Forms.NumericUpDown();
		this.btClose = new System.Windows.Forms.Button();
		this.lblStatusMsg = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.btConnect = new System.Windows.Forms.Button();
		this.DeviceIpControl = new IPAddressControlLib.IPAddressControl();
		this.labelSerial = new System.Windows.Forms.Label();
		this.tabSupport = new System.Windows.Forms.TabPage();
		this.btVNC = new System.Windows.Forms.Button();
		this.txtScriptSupport = new System.Windows.Forms.RichTextBox();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.button64 = new System.Windows.Forms.Button();
		this.txtSendText = new System.Windows.Forms.TextBox();
		this.button37 = new System.Windows.Forms.Button();
		this.lbFakeDevice2 = new System.Windows.Forms.Label();
		this.btGetClipboard2 = new System.Windows.Forms.Button();
		this.txtDeviceClipboard2 = new System.Windows.Forms.TextBox();
		this.btOpenURL = new System.Windows.Forms.Button();
		this.wipecombo = new System.Windows.Forms.ComboBox();
		this.btWipeApp = new System.Windows.Forms.Button();
		this.btOpenApp = new System.Windows.Forms.Button();
		this.btBackupApp = new System.Windows.Forms.Button();
		this.btnRefreshApp = new System.Windows.Forms.Button();
		this.label11 = new System.Windows.Forms.Label();
		this.txtUrl = new System.Windows.Forms.TextBox();
		this.respringBtn = new System.Windows.Forms.Button();
		this.pausescript = new System.Windows.Forms.Button();
		this.btnPlayScript = new System.Windows.Forms.Button();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.contextMenuScript = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.randomfirstnameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.randomlastnameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.randomfromfiledelEmailtxtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendPassword123ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.randomnumber1010ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.randomtext1010ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.randomemailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.randomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.rdsendabcsendxyzToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.otherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendvaraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.aToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.cToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.aRandomnumber1010ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.aRandomtext1010ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.waitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.wait2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.wait5ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.wait10ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.wait15ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.wait20ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendKeyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendHOMEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendENTERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendTABToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.disableProxyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.disableproxyToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.enableproxyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendZipcodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.randomLineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.getlinerandomdelfbtxtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendline1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sendline2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.txtGetData = new System.Windows.Forms.TextBox();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.button34 = new System.Windows.Forms.Button();
		this.btnEnableDisableMouse = new System.Windows.Forms.Button();
		this.textBox7 = new System.Windows.Forms.TextBox();
		this.label18 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.textBox8 = new System.Windows.Forms.TextBox();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.trackBar1 = new System.Windows.Forms.TrackBar();
		this.expandScriptBtn = new System.Windows.Forms.Button();
		this.btRecord = new System.Windows.Forms.Button();
		this.tabRRS = new System.Windows.Forms.TabPage();
		this.button68 = new System.Windows.Forms.Button();
		this.cbNoIPCheck = new System.Windows.Forms.CheckBox();
		this.lbRRSFile = new System.Windows.Forms.Label();
		this.lbRRSLoop = new System.Windows.Forms.Label();
		this.label35 = new System.Windows.Forms.Label();
		this.label34 = new System.Windows.Forms.Label();
		this.button31 = new System.Windows.Forms.Button();
		this.label26 = new System.Windows.Forms.Label();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.button29 = new System.Windows.Forms.Button();
		this.button27 = new System.Windows.Forms.Button();
		this.bkreset = new System.Windows.Forms.Button();
		this.button19 = new System.Windows.Forms.Button();
		this.button17 = new System.Windows.Forms.Button();
		this.button16 = new System.Windows.Forms.Button();
		this.button15 = new System.Windows.Forms.Button();
		this.listViewRRS = new System.Windows.Forms.ListView();
		this.columnHeader10 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader7 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader11 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader12 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader8 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader9 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader15 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader16 = new System.Windows.Forms.ColumnHeader();
		this.button56 = new System.Windows.Forms.Button();
		this.cbRRSScriptRieng = new System.Windows.Forms.ComboBox();
		this.button66 = new System.Windows.Forms.Button();
		this.combProxytoolAfterRRS = new System.Windows.Forms.ComboBox();
		this.button65 = new System.Windows.Forms.Button();
		this.label137 = new System.Windows.Forms.Label();
		this.numRRSLoop = new System.Windows.Forms.NumericUpDown();
		this.label135 = new System.Windows.Forms.Label();
		this.button36 = new System.Windows.Forms.Button();
		this.button35 = new System.Windows.Forms.Button();
		this.cbRRSLoop = new System.Windows.Forms.CheckBox();
		this.cbRandomRRS = new System.Windows.Forms.CheckBox();
		this.cbRRSThenLead = new System.Windows.Forms.CheckBox();
		this.cbCheckCountryRRS = new System.Windows.Forms.CheckBox();
		this.cbRRSRandomScript = new System.Windows.Forms.CheckBox();
		this.cbUseScriptRRS = new System.Windows.Forms.CheckBox();
		this.label9 = new System.Windows.Forms.Label();
		this.numRRSTimeWait = new System.Windows.Forms.NumericUpDown();
		this.label8 = new System.Windows.Forms.Label();
		this.tabControl2 = new System.Windows.Forms.TabControl();
		this.tabPage3 = new System.Windows.Forms.TabPage();
		this.cbRefreshSSH = new System.Windows.Forms.CheckBox();
		this.ss_dead = new System.Windows.Forms.Label();
		this.ssh_used = new System.Windows.Forms.Label();
		this.ssh_live = new System.Windows.Forms.Label();
		this.ssh_uncheck = new System.Windows.Forms.Label();
		this.labeltotalssh = new System.Windows.Forms.Label();
		this.button25 = new System.Windows.Forms.Button();
		this.button24 = new System.Windows.Forms.Button();
		this.button22 = new System.Windows.Forms.Button();
		this.button8 = new System.Windows.Forms.Button();
		this.button14 = new System.Windows.Forms.Button();
		this.importfromfile = new System.Windows.Forms.Button();
		this.listView2 = new System.Windows.Forms.ListView();
		this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
		this.tabPage4 = new System.Windows.Forms.TabPage();
		this.btnRenewVip = new System.Windows.Forms.Button();
		this.sameVip = new System.Windows.Forms.CheckBox();
		this.btCheckVip = new System.Windows.Forms.Button();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.label1 = new System.Windows.Forms.Label();
		this.vipToken = new System.Windows.Forms.TextBox();
		this.vippassword = new System.Windows.Forms.TextBox();
		this.vipid = new System.Windows.Forms.TextBox();
		this.label10 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.vipadd = new System.Windows.Forms.Button();
		this.vipdelete = new System.Windows.Forms.Button();
		this.listViewVip72 = new System.Windows.Forms.ListView();
		this.colVipToken = new System.Windows.Forms.ColumnHeader();
		this.tabPage9 = new System.Windows.Forms.TabPage();
		this.button32 = new System.Windows.Forms.Button();
		this.listMicroleaves = new System.Windows.Forms.ListBox();
		this.btAddMicro = new System.Windows.Forms.Button();
		this.btDelMicro = new System.Windows.Forms.Button();
		this.btGetGeoMicro = new System.Windows.Forms.Button();
		this.dataMicro = new System.Windows.Forms.DataGridView();
		this.microIPSocks = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.microPort = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.microCountry = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colMem = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btConnectMicro = new System.Windows.Forms.Button();
		this.txtMicroToken = new System.Windows.Forms.TextBox();
		this.label24 = new System.Windows.Forms.Label();
		this.txtMicroMember = new System.Windows.Forms.TextBox();
		this.label13 = new System.Windows.Forms.Label();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.label74 = new System.Windows.Forms.Label();
		this.cbisSock5 = new System.Windows.Forms.CheckBox();
		this.cbProxyChangeTT = new System.Windows.Forms.CheckBox();
		this.label144 = new System.Windows.Forms.Label();
		this.numAddminMicro2 = new System.Windows.Forms.NumericUpDown();
		this.label143 = new System.Windows.Forms.Label();
		this.numAddminMicro = new System.Windows.Forms.NumericUpDown();
		this.cbAdvancedMicro = new System.Windows.Forms.CheckBox();
		this.cbAutoDelProxy = new System.Windows.Forms.CheckBox();
		this.label142 = new System.Windows.Forms.Label();
		this.txtSockProxy = new System.Windows.Forms.RichTextBox();
		this.txtSockProxy2 = new System.Windows.Forms.RichTextBox();
		this.tabPage11 = new System.Windows.Forms.TabPage();
		this.label33 = new System.Windows.Forms.Label();
		this.tbAPIKeyTinsoft = new System.Windows.Forms.RichTextBox();
		this.tabPage7 = new System.Windows.Forms.TabPage();
		this.label42 = new System.Windows.Forms.Label();
		this.button61 = new System.Windows.Forms.Button();
		this.txtByassDomain = new System.Windows.Forms.RichTextBox();
		this.tabPage12 = new System.Windows.Forms.TabPage();
		this.txtScriptProxy = new System.Windows.Forms.RichTextBox();
		this.tabAutolead = new System.Windows.Forms.TabPage();
		this.comment = new System.Windows.Forms.TextBox();
		this.btAddOffer = new System.Windows.Forms.Button();
		this.cbSaveIdfaOnCmt = new System.Windows.Forms.CheckBox();
		this.passnewdevicetime = new System.Windows.Forms.Label();
		this.txtIDFAParam = new System.Windows.Forms.TextBox();
		this.checkIDFA = new System.Windows.Forms.CheckBox();
		this.numBackupRate = new System.Windows.Forms.NumericUpDown();
		this.cbSaveIpOnCmt = new System.Windows.Forms.CheckBox();
		this.backuprate = new System.Windows.Forms.Label();
		this.backupoftime = new System.Windows.Forms.Label();
		this.runoftime = new System.Windows.Forms.Label();
		this.label29 = new System.Windows.Forms.Label();
		this.label27 = new System.Windows.Forms.Label();
		this.itunesY = new System.Windows.Forms.NumericUpDown();
		this.label22 = new System.Windows.Forms.Label();
		this.itunesX = new System.Windows.Forms.NumericUpDown();
		this.label17 = new System.Windows.Forms.Label();
		this.safariY = new System.Windows.Forms.NumericUpDown();
		this.label16 = new System.Windows.Forms.Label();
		this.safariX = new System.Windows.Forms.NumericUpDown();
		this.label15 = new System.Windows.Forms.Label();
		this.btReset = new System.Windows.Forms.Button();
		this.cbWipeFull = new System.Windows.Forms.CheckBox();
		this.btStart = new System.Windows.Forms.Button();
		this.cbUseBackup = new System.Windows.Forms.CheckBox();
		this.btRemoveAllOffer = new System.Windows.Forms.Button();
		this.btRemoveOffer = new System.Windows.Forms.Button();
		this.btEditOffer = new System.Windows.Forms.Button();
		this.listView1 = new System.Windows.Forms.ListView();
		this.offername = new System.Windows.Forms.ColumnHeader();
		this.offerurl = new System.Windows.Forms.ColumnHeader();
		this.appname = new System.Windows.Forms.ColumnHeader();
		this.timedelay = new System.Windows.Forms.ColumnHeader();
		this.usescript = new System.Windows.Forms.ColumnHeader();
		this.cbSkipOpenApp = new System.Windows.Forms.CheckBox();
		this.cbChangeInfoLead = new System.Windows.Forms.CheckBox();
		this.cbWipeAppLead = new System.Windows.Forms.CheckBox();
		this.checkFixRRS = new System.Windows.Forms.CheckBox();
		this.txtTimeStop = new System.Windows.Forms.TextBox();
		this.txtTimeStart = new System.Windows.Forms.TextBox();
		this.checkAutoStop = new System.Windows.Forms.CheckBox();
		this.checkAutoStart = new System.Windows.Forms.CheckBox();
		this.cbNetworkSave = new System.Windows.Forms.ComboBox();
		this.cbCheckIPAppstore = new System.Windows.Forms.CheckBox();
		this.label70 = new System.Windows.Forms.Label();
		this.safariY3 = new System.Windows.Forms.NumericUpDown();
		this.label139 = new System.Windows.Forms.Label();
		this.safariX3 = new System.Windows.Forms.NumericUpDown();
		this.label140 = new System.Windows.Forms.Label();
		this.cbSaveDevice = new System.Windows.Forms.CheckBox();
		this.numRatepassmew = new System.Windows.Forms.NumericUpDown();
		this.label66 = new System.Windows.Forms.Label();
		this.checkPassnew = new System.Windows.Forms.CheckBox();
		this.checkSmartLink = new System.Windows.Forms.CheckBox();
		this.numCountRun = new System.Windows.Forms.NumericUpDown();
		this.cbLimitRunTime = new System.Windows.Forms.CheckBox();
		this.Contact = new System.Windows.Forms.TabControl();
		this.tabSetting = new System.Windows.Forms.TabPage();
		this.groupBox6 = new System.Windows.Forms.GroupBox();
		this.listView5 = new System.Windows.Forms.ListView();
		this.textBox5 = new System.Windows.Forms.TextBox();
		this.cbAutoFakeLocation = new System.Windows.Forms.CheckBox();
		this.longtitude = new System.Windows.Forms.NumericUpDown();
		this.comFakeTimezone = new System.Windows.Forms.Label();
		this.cbFakeGPS = new System.Windows.Forms.CheckBox();
		this.cbFakeCarrier = new System.Windows.Forms.CheckBox();
		this.label41 = new System.Windows.Forms.Label();
		this.cbFakeTimezone = new System.Windows.Forms.CheckBox();
		this.label40 = new System.Windows.Forms.Label();
		this.cbCustomCountry = new System.Windows.Forms.CheckBox();
		this.latitude = new System.Windows.Forms.NumericUpDown();
		this.comFakeCountry = new System.Windows.Forms.ComboBox();
		this.cbFakeLanguage = new System.Windows.Forms.CheckBox();
		this.comFakeRegion = new System.Windows.Forms.ComboBox();
		this.cbFakeRegion = new System.Windows.Forms.CheckBox();
		this.comFakeLanguage = new System.Windows.Forms.ComboBox();
		this.cbAutoFixMouse = new System.Windows.Forms.CheckBox();
		this.groupBox7 = new System.Windows.Forms.GroupBox();
		this.label12 = new System.Windows.Forms.Label();
		this.label28 = new System.Windows.Forms.Label();
		this.numMaxRestoreRRS = new System.Windows.Forms.NumericUpDown();
		this.label63 = new System.Windows.Forms.Label();
		this.label43 = new System.Windows.Forms.Label();
		this.numMaxWipeData = new System.Windows.Forms.NumericUpDown();
		this.label31 = new System.Windows.Forms.Label();
		this.numMaxLoadUrl = new System.Windows.Forms.NumericUpDown();
		this.label30 = new System.Windows.Forms.Label();
		this.groupBox9 = new System.Windows.Forms.GroupBox();
		this.c_fake4g = new System.Windows.Forms.CheckBox();
		this.cbHideIDFA = new System.Windows.Forms.CheckBox();
		this.lbFakeDevice = new System.Windows.Forms.Label();
		this.combMaxVer = new System.Windows.Forms.ComboBox();
		this.label136 = new System.Windows.Forms.Label();
		this.combMinVer = new System.Windows.Forms.ComboBox();
		this.c_fakescreen = new System.Windows.Forms.CheckBox();
		this.label37 = new System.Windows.Forms.Label();
		this.button13 = new System.Windows.Forms.Button();
		this.tabScript = new System.Windows.Forms.TabPage();
		this.tabPage10 = new System.Windows.Forms.TabPage();
		this.button63 = new System.Windows.Forms.Button();
		this.dataWin1 = new System.Windows.Forms.DataGridView();
		this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btnImportAllSetting = new System.Windows.Forms.Button();
		this.btnExportAllSetting = new System.Windows.Forms.Button();
		this.button59 = new System.Windows.Forms.Button();
		this.button58 = new System.Windows.Forms.Button();
		this.groupBox12 = new System.Windows.Forms.GroupBox();
		this.button55 = new System.Windows.Forms.Button();
		this.button46 = new System.Windows.Forms.Button();
		this.button28 = new System.Windows.Forms.Button();
		this.label130 = new System.Windows.Forms.Label();
		this.cbiPhoneModel = new System.Windows.Forms.CheckBox();
		this.cbiPadModel = new System.Windows.Forms.CheckBox();
		this.checkAppWrong = new System.Windows.Forms.CheckBox();
		this.label32 = new System.Windows.Forms.Label();
		this.numLimitWrong = new System.Windows.Forms.NumericUpDown();
		this.checkStopWhenWrong = new System.Windows.Forms.CheckBox();
		this.button62 = new System.Windows.Forms.Button();
		this.btInstallDeb2 = new System.Windows.Forms.Button();
		this.numDeviceImport = new System.Windows.Forms.NumericUpDown();
		this.label73 = new System.Windows.Forms.Label();
		this.label72 = new System.Windows.Forms.Label();
		this.cbFileInstall = new System.Windows.Forms.ComboBox();
		this.button30 = new System.Windows.Forms.Button();
		this.button57 = new System.Windows.Forms.Button();
		this.btInstallDeb = new System.Windows.Forms.Button();
		this.button5 = new System.Windows.Forms.Button();
		this.button6 = new System.Windows.Forms.Button();
		this.button7 = new System.Windows.Forms.Button();
		this.button4 = new System.Windows.Forms.Button();
		this.button51 = new System.Windows.Forms.Button();
		this.button50 = new System.Windows.Forms.Button();
		this.button49 = new System.Windows.Forms.Button();
		this.button48 = new System.Windows.Forms.Button();
		this.button54 = new System.Windows.Forms.Button();
		this.button53 = new System.Windows.Forms.Button();
		this.button52 = new System.Windows.Forms.Button();
		this.button47 = new System.Windows.Forms.Button();
		this.tabControl3 = new System.Windows.Forms.TabControl();
		this.tabAutoleadManager = new System.Windows.Forms.TabPage();
		this.button12 = new System.Windows.Forms.Button();
		this.groupBox11 = new System.Windows.Forms.GroupBox();
		this.txtOffRefGl = new System.Windows.Forms.TextBox();
		this.label62 = new System.Windows.Forms.Label();
		this.button23 = new System.Windows.Forms.Button();
		this.txtOffPackageGl = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.numOffTime4Gl = new System.Windows.Forms.NumericUpDown();
		this.label65 = new System.Windows.Forms.Label();
		this.label68 = new System.Windows.Forms.Label();
		this.label69 = new System.Windows.Forms.Label();
		this.numOffTime3Gl = new System.Windows.Forms.NumericUpDown();
		this.combOffAppGl = new System.Windows.Forms.ComboBox();
		this.txtOffNameGl = new System.Windows.Forms.TextBox();
		this.label81 = new System.Windows.Forms.Label();
		this.label84 = new System.Windows.Forms.Label();
		this.numOffTime2Gl = new System.Windows.Forms.NumericUpDown();
		this.checkOffEnableGl = new System.Windows.Forms.CheckBox();
		this.checkOffRandomGl = new System.Windows.Forms.CheckBox();
		this.txtOffUrlGl = new System.Windows.Forms.TextBox();
		this.label82 = new System.Windows.Forms.Label();
		this.label67 = new System.Windows.Forms.Label();
		this.numOffTime1Gl = new System.Windows.Forms.NumericUpDown();
		this.dataWinAutolead = new System.Windows.Forms.DataGridView();
		this.dataGridViewCheckBoxColumn2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.button18 = new System.Windows.Forms.Button();
		this.button20 = new System.Windows.Forms.Button();
		this.button11 = new System.Windows.Forms.Button();
		this.button21 = new System.Windows.Forms.Button();
		this.button9 = new System.Windows.Forms.Button();
		this.button10 = new System.Windows.Forms.Button();
		this.listView3 = new System.Windows.Forms.ListView();
		this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader17 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader18 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader19 = new System.Windows.Forms.ColumnHeader();
		this.tabRRSManager = new System.Windows.Forms.TabPage();
		this.lbDayOld = new System.Windows.Forms.Label();
		this.lbDayLimit = new System.Windows.Forms.Label();
		this.checkRRSSSHLocal = new System.Windows.Forms.RadioButton();
		this.checkRRSSSHServer = new System.Windows.Forms.RadioButton();
		this.checkRRSDirect = new System.Windows.Forms.RadioButton();
		this.checkRRSManual = new System.Windows.Forms.RadioButton();
		this.label134 = new System.Windows.Forms.Label();
		this.label133 = new System.Windows.Forms.Label();
		this.numOldRRSDay = new System.Windows.Forms.NumericUpDown();
		this.label132 = new System.Windows.Forms.Label();
		this.numLimitRRS = new System.Windows.Forms.NumericUpDown();
		this.label83 = new System.Windows.Forms.Label();
		this.groupBox8 = new System.Windows.Forms.GroupBox();
		this.label131 = new System.Windows.Forms.Label();
		this.txtDomainRRS = new System.Windows.Forms.TextBox();
		this.button1 = new System.Windows.Forms.Button();
		this.button26 = new System.Windows.Forms.Button();
		this.dataAutoleadWin = new System.Windows.Forms.DataGridView();
		this.colDevice = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colRRS = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colRRSLead = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colDel = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colCheck = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.button2 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		this.lbTotalRRSIP = new System.Windows.Forms.Label();
		this.tabSplit = new System.Windows.Forms.TabPage();
		this.checkRemoveOldSSH = new System.Windows.Forms.CheckBox();
		this.lbSSHDevice = new System.Windows.Forms.Label();
		this.lbSplit = new System.Windows.Forms.Label();
		this.lbTotalSplitSSH = new System.Windows.Forms.Label();
		this.btSplitSSH = new System.Windows.Forms.Button();
		this.richTextBox1 = new System.Windows.Forms.RichTextBox();
		this.dataAutoleadWin2 = new System.Windows.Forms.DataGridView();
		this.colCheck2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.colDevice2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.tabSelectRRS = new System.Windows.Forms.TabPage();
		this.combProxytoolRRS2 = new System.Windows.Forms.ComboBox();
		this.label39 = new System.Windows.Forms.Label();
		this.button33 = new System.Windows.Forms.Button();
		this.dataWinAutolead2 = new System.Windows.Forms.DataGridView();
		this.dataGridViewCheckBoxColumn3 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.label109 = new System.Windows.Forms.Label();
		this.RRS30max = new System.Windows.Forms.NumericUpDown();
		this.RRS30min = new System.Windows.Forms.NumericUpDown();
		this.label110 = new System.Windows.Forms.Label();
		this.label111 = new System.Windows.Forms.Label();
		this.RRS29max = new System.Windows.Forms.NumericUpDown();
		this.RRS29min = new System.Windows.Forms.NumericUpDown();
		this.label112 = new System.Windows.Forms.Label();
		this.label113 = new System.Windows.Forms.Label();
		this.label114 = new System.Windows.Forms.Label();
		this.label115 = new System.Windows.Forms.Label();
		this.label116 = new System.Windows.Forms.Label();
		this.label117 = new System.Windows.Forms.Label();
		this.label118 = new System.Windows.Forms.Label();
		this.label119 = new System.Windows.Forms.Label();
		this.label120 = new System.Windows.Forms.Label();
		this.RRS28max = new System.Windows.Forms.NumericUpDown();
		this.RRS27max = new System.Windows.Forms.NumericUpDown();
		this.RRS26max = new System.Windows.Forms.NumericUpDown();
		this.RRS25max = new System.Windows.Forms.NumericUpDown();
		this.RRS28min = new System.Windows.Forms.NumericUpDown();
		this.RRS27min = new System.Windows.Forms.NumericUpDown();
		this.RRS26min = new System.Windows.Forms.NumericUpDown();
		this.RRS25min = new System.Windows.Forms.NumericUpDown();
		this.RRS24max = new System.Windows.Forms.NumericUpDown();
		this.RRS23max = new System.Windows.Forms.NumericUpDown();
		this.RRS22max = new System.Windows.Forms.NumericUpDown();
		this.RRS21max = new System.Windows.Forms.NumericUpDown();
		this.RRS24min = new System.Windows.Forms.NumericUpDown();
		this.RRS23min = new System.Windows.Forms.NumericUpDown();
		this.RRS22min = new System.Windows.Forms.NumericUpDown();
		this.RRS21min = new System.Windows.Forms.NumericUpDown();
		this.label121 = new System.Windows.Forms.Label();
		this.label122 = new System.Windows.Forms.Label();
		this.label123 = new System.Windows.Forms.Label();
		this.label124 = new System.Windows.Forms.Label();
		this.label125 = new System.Windows.Forms.Label();
		this.label126 = new System.Windows.Forms.Label();
		this.label127 = new System.Windows.Forms.Label();
		this.label128 = new System.Windows.Forms.Label();
		this.label89 = new System.Windows.Forms.Label();
		this.RRS20max = new System.Windows.Forms.NumericUpDown();
		this.RRS20min = new System.Windows.Forms.NumericUpDown();
		this.label90 = new System.Windows.Forms.Label();
		this.label91 = new System.Windows.Forms.Label();
		this.RRS19max = new System.Windows.Forms.NumericUpDown();
		this.RRS19min = new System.Windows.Forms.NumericUpDown();
		this.label92 = new System.Windows.Forms.Label();
		this.label93 = new System.Windows.Forms.Label();
		this.label94 = new System.Windows.Forms.Label();
		this.label95 = new System.Windows.Forms.Label();
		this.label96 = new System.Windows.Forms.Label();
		this.label97 = new System.Windows.Forms.Label();
		this.label98 = new System.Windows.Forms.Label();
		this.label99 = new System.Windows.Forms.Label();
		this.label100 = new System.Windows.Forms.Label();
		this.RRS18max = new System.Windows.Forms.NumericUpDown();
		this.RRS17max = new System.Windows.Forms.NumericUpDown();
		this.RRS16max = new System.Windows.Forms.NumericUpDown();
		this.RRS15max = new System.Windows.Forms.NumericUpDown();
		this.RRS18min = new System.Windows.Forms.NumericUpDown();
		this.RRS17min = new System.Windows.Forms.NumericUpDown();
		this.RRS16min = new System.Windows.Forms.NumericUpDown();
		this.RRS15min = new System.Windows.Forms.NumericUpDown();
		this.RRS14max = new System.Windows.Forms.NumericUpDown();
		this.RRS13max = new System.Windows.Forms.NumericUpDown();
		this.RRS12max = new System.Windows.Forms.NumericUpDown();
		this.RRS11max = new System.Windows.Forms.NumericUpDown();
		this.RRS14min = new System.Windows.Forms.NumericUpDown();
		this.RRS13min = new System.Windows.Forms.NumericUpDown();
		this.RRS12min = new System.Windows.Forms.NumericUpDown();
		this.RRS11min = new System.Windows.Forms.NumericUpDown();
		this.label101 = new System.Windows.Forms.Label();
		this.label102 = new System.Windows.Forms.Label();
		this.label103 = new System.Windows.Forms.Label();
		this.label104 = new System.Windows.Forms.Label();
		this.label105 = new System.Windows.Forms.Label();
		this.label106 = new System.Windows.Forms.Label();
		this.label107 = new System.Windows.Forms.Label();
		this.label108 = new System.Windows.Forms.Label();
		this.label87 = new System.Windows.Forms.Label();
		this.RRS10max = new System.Windows.Forms.NumericUpDown();
		this.RRS10min = new System.Windows.Forms.NumericUpDown();
		this.label88 = new System.Windows.Forms.Label();
		this.label85 = new System.Windows.Forms.Label();
		this.RRS9max = new System.Windows.Forms.NumericUpDown();
		this.RRS9min = new System.Windows.Forms.NumericUpDown();
		this.label86 = new System.Windows.Forms.Label();
		this.button60 = new System.Windows.Forms.Button();
		this.cbRRSTimeZone = new System.Windows.Forms.ComboBox();
		this.label61 = new System.Windows.Forms.Label();
		this.randomSelectRRS = new System.Windows.Forms.CheckBox();
		this.label57 = new System.Windows.Forms.Label();
		this.label58 = new System.Windows.Forms.Label();
		this.label59 = new System.Windows.Forms.Label();
		this.label60 = new System.Windows.Forms.Label();
		this.label56 = new System.Windows.Forms.Label();
		this.label55 = new System.Windows.Forms.Label();
		this.label54 = new System.Windows.Forms.Label();
		this.label53 = new System.Windows.Forms.Label();
		this.RRS8max = new System.Windows.Forms.NumericUpDown();
		this.RRS7max = new System.Windows.Forms.NumericUpDown();
		this.RRS6max = new System.Windows.Forms.NumericUpDown();
		this.RRS5max = new System.Windows.Forms.NumericUpDown();
		this.RRS8min = new System.Windows.Forms.NumericUpDown();
		this.RRS7min = new System.Windows.Forms.NumericUpDown();
		this.RRS6min = new System.Windows.Forms.NumericUpDown();
		this.RRS5min = new System.Windows.Forms.NumericUpDown();
		this.RRS4max = new System.Windows.Forms.NumericUpDown();
		this.RRS3max = new System.Windows.Forms.NumericUpDown();
		this.RRS2max = new System.Windows.Forms.NumericUpDown();
		this.RRS1max = new System.Windows.Forms.NumericUpDown();
		this.RRS4min = new System.Windows.Forms.NumericUpDown();
		this.RRS3min = new System.Windows.Forms.NumericUpDown();
		this.RRS2min = new System.Windows.Forms.NumericUpDown();
		this.RRS1min = new System.Windows.Forms.NumericUpDown();
		this.label49 = new System.Windows.Forms.Label();
		this.label50 = new System.Windows.Forms.Label();
		this.label51 = new System.Windows.Forms.Label();
		this.label52 = new System.Windows.Forms.Label();
		this.label48 = new System.Windows.Forms.Label();
		this.label47 = new System.Windows.Forms.Label();
		this.label46 = new System.Windows.Forms.Label();
		this.label45 = new System.Windows.Forms.Label();
		this.tabWipeSetting = new System.Windows.Forms.TabPage();
		this.button44 = new System.Windows.Forms.Button();
		this.button43 = new System.Windows.Forms.Button();
		this.listDataAppWipe = new System.Windows.Forms.ListBox();
		this.button41 = new System.Windows.Forms.Button();
		this.button42 = new System.Windows.Forms.Button();
		this.button40 = new System.Windows.Forms.Button();
		this.button39 = new System.Windows.Forms.Button();
		this.listRRSWipeApps = new System.Windows.Forms.ListBox();
		this.listLeadWipeApps = new System.Windows.Forms.ListBox();
		this.cbRRSWipeApps = new System.Windows.Forms.CheckBox();
		this.cbLeadWipeApps = new System.Windows.Forms.CheckBox();
		this.panel2 = new System.Windows.Forms.Panel();
		this.label25 = new System.Windows.Forms.Label();
		this.comboTextFile = new System.Windows.Forms.ComboBox();
		this.btQuickConnect = new System.Windows.Forms.Button();
		this.txtFileContent = new System.Windows.Forms.RichTextBox();
		this.txtRandomFromFile = new System.Windows.Forms.TextBox();
		this.btSaveTextFile = new System.Windows.Forms.Button();
		this.panel1 = new System.Windows.Forms.Panel();
		this.button45 = new System.Windows.Forms.Button();
		this.btnRefreshProtectData = new System.Windows.Forms.Button();
		this.listApp = new System.Windows.Forms.ListBox();
		this.btnRemoveAppData = new System.Windows.Forms.Button();
		this.listViewAppFolders = new System.Windows.Forms.ListView();
		this.btnAddAppData = new System.Windows.Forms.Button();
		this.btnBackSubFolder = new System.Windows.Forms.Button();
		this.listViewAppProtected = new System.Windows.Forms.ListView();
		this.btnGetSubFolder = new System.Windows.Forms.Button();
		this.textBox10 = new System.Windows.Forms.TextBox();
		this.btnRefreshAppList = new System.Windows.Forms.Button();
		this.label38 = new System.Windows.Forms.Label();
		this.autoreconnect = new System.Windows.Forms.CheckBox();
		this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.deleteToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.moveToSlotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.contextMenuStrip4 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.deleteToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.l_autover = new System.Windows.Forms.Label();
		this.cbTitTit = new System.Windows.Forms.CheckBox();
		this.labelDateExpired = new System.Windows.Forms.Label();
		this.txtVersion = new System.Windows.Forms.Label();
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		this.button38 = new System.Windows.Forms.Button();
		this.combVer = new System.Windows.Forms.ComboBox();
		this.tabControl4 = new System.Windows.Forms.TabControl();
		this.tabPage13 = new System.Windows.Forms.TabPage();
		this.tabPage14 = new System.Windows.Forms.TabPage();
		this.tabPage15 = new System.Windows.Forms.TabPage();
		this.tabPage16 = new System.Windows.Forms.TabPage();
		this.tabPage5 = new System.Windows.Forms.TabPage();
		this.tabPage17 = new System.Windows.Forms.TabPage();
		this.tabPage18 = new System.Windows.Forms.TabPage();
		this.tabPage19 = new System.Windows.Forms.TabPage();
		this.tabPage21 = new System.Windows.Forms.TabPage();
		this.label76 = new System.Windows.Forms.Label();
		this.btWithdraw = new System.Windows.Forms.Button();
		this.label75 = new System.Windows.Forms.Label();
		this.txtLinkGift = new System.Windows.Forms.TextBox();
		this.txtBalance = new System.Windows.Forms.TextBox();
		this.timer2 = new System.Windows.Forms.Timer(this.components);
		this.tabPage20 = new System.Windows.Forms.TabPage();
		this.lbWithdraw = new System.Windows.Forms.Label();
		this.label77 = new System.Windows.Forms.Label();
		this.combPhong = new System.Windows.Forms.ComboBox();
		this.myVncControl1 = new AutoLead.MyVncControl();
		this.tabControl1.SuspendLayout();
		this.tabPageScriptAL.SuspendLayout();
		this.tabPageScriptRRS.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numScriptPerDay).BeginInit();
		this.tabPage1.SuspendLayout();
		this.tabPage6.SuspendLayout();
		this.tabPage8.SuspendLayout();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numericPort).BeginInit();
		this.tabSupport.SuspendLayout();
		this.groupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.contextMenuScript.SuspendLayout();
		this.groupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.trackBar1).BeginInit();
		this.tabRRS.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numRRSLoop).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numRRSTimeWait).BeginInit();
		this.tabControl2.SuspendLayout();
		this.tabPage3.SuspendLayout();
		this.tabPage4.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.tabPage9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dataMicro).BeginInit();
		this.tabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numAddminMicro2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numAddminMicro).BeginInit();
		this.tabPage11.SuspendLayout();
		this.tabPage7.SuspendLayout();
		this.tabPage12.SuspendLayout();
		this.tabAutolead.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numBackupRate).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.itunesY).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.itunesX).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.safariY).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.safariX).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.safariY3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.safariX3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numRatepassmew).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numCountRun).BeginInit();
		this.Contact.SuspendLayout();
		this.tabSetting.SuspendLayout();
		this.groupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.longtitude).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.latitude).BeginInit();
		this.groupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numMaxRestoreRRS).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numMaxWipeData).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numMaxLoadUrl).BeginInit();
		this.groupBox9.SuspendLayout();
		this.tabScript.SuspendLayout();
		this.tabPage10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dataWin1).BeginInit();
		this.groupBox12.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numLimitWrong).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numDeviceImport).BeginInit();
		this.tabControl3.SuspendLayout();
		this.tabAutoleadManager.SuspendLayout();
		this.groupBox11.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numOffTime4Gl).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numOffTime3Gl).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numOffTime2Gl).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numOffTime1Gl).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dataWinAutolead).BeginInit();
		this.tabRRSManager.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numOldRRSDay).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numLimitRRS).BeginInit();
		this.groupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dataAutoleadWin).BeginInit();
		this.tabSplit.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dataAutoleadWin2).BeginInit();
		this.tabSelectRRS.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dataWinAutolead2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS30max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS30min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS29max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS29min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS28max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS27max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS26max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS25max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS28min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS27min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS26min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS25min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS24max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS23max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS22max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS21max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS24min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS23min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS22min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS21min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS20max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS20min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS19max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS19min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS18max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS17max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS16max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS15max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS18min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS17min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS16min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS15min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS14max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS13max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS12max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS11max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS14min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS13min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS12min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS11min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS10max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS10min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS9max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS9min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS8max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS7max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS6max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS5max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS8min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS7min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS6min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS5min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS4max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS3max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS2max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS1max).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS4min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS3min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS2min).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RRS1min).BeginInit();
		this.tabWipeSetting.SuspendLayout();
		this.panel2.SuspendLayout();
		this.panel1.SuspendLayout();
		this.contextMenuStrip1.SuspendLayout();
		this.contextMenuStrip2.SuspendLayout();
		this.contextMenuStrip4.SuspendLayout();
		this.tabControl4.SuspendLayout();
		this.tabPage13.SuspendLayout();
		this.tabPage14.SuspendLayout();
		this.tabPage15.SuspendLayout();
		this.tabPage16.SuspendLayout();
		this.tabPage5.SuspendLayout();
		this.tabPage17.SuspendLayout();
		this.tabPage18.SuspendLayout();
		this.tabPage19.SuspendLayout();
		this.tabPage20.SuspendLayout();
		base.SuspendLayout();
		this.tabControl1.Controls.Add(this.tabPageScriptAL);
		this.tabControl1.Controls.Add(this.tabPageScriptRRS);
		this.tabControl1.Controls.Add(this.tabPage1);
		this.tabControl1.Controls.Add(this.tabPage6);
		this.tabControl1.Controls.Add(this.tabPage8);
		this.tabControl1.Location = new System.Drawing.Point(5, 5);
		this.tabControl1.Name = "tabControl1";
		this.tabControl1.SelectedIndex = 0;
		this.tabControl1.Size = new System.Drawing.Size(574, 288);
		this.tabControl1.TabIndex = 9;
		this.tabPageScriptAL.Controls.Add(this.btnStopScriptAL);
		this.tabPageScriptAL.Controls.Add(this.label6);
		this.tabPageScriptAL.Controls.Add(this.comScriptToRunAL);
		this.tabPageScriptAL.Controls.Add(this.listViewSlotAL);
		this.tabPageScriptAL.Controls.Add(this.btnAddScriptAL);
		this.tabPageScriptAL.Controls.Add(this.btnTestScriptAL);
		this.tabPageScriptAL.Controls.Add(this.listViewScriptAL);
		this.tabPageScriptAL.Controls.Add(this.textBoxScriptAL);
		this.tabPageScriptAL.Location = new System.Drawing.Point(4, 22);
		this.tabPageScriptAL.Name = "tabPageScriptAL";
		this.tabPageScriptAL.Padding = new System.Windows.Forms.Padding(3);
		this.tabPageScriptAL.Size = new System.Drawing.Size(566, 262);
		this.tabPageScriptAL.TabIndex = 1;
		this.tabPageScriptAL.Text = "AutoLead";
		this.tabPageScriptAL.UseVisualStyleBackColor = true;
		this.btnStopScriptAL.BackgroundImage = AutoLead.Properties.Resources.Stop_icon__1_;
		this.btnStopScriptAL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnStopScriptAL.Enabled = false;
		this.btnStopScriptAL.Location = new System.Drawing.Point(481, 226);
		this.btnStopScriptAL.Name = "btnStopScriptAL";
		this.btnStopScriptAL.Size = new System.Drawing.Size(30, 30);
		this.btnStopScriptAL.TabIndex = 17;
		this.btnStopScriptAL.UseVisualStyleBackColor = true;
		this.btnStopScriptAL.Click += new System.EventHandler(pausescript_Click_2);
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(2, 341);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(0, 13);
		this.label6.TabIndex = 16;
		this.comScriptToRunAL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comScriptToRunAL.FormattingEnabled = true;
		this.comScriptToRunAL.Location = new System.Drawing.Point(163, 232);
		this.comScriptToRunAL.Name = "comScriptToRunAL";
		this.comScriptToRunAL.Size = new System.Drawing.Size(74, 21);
		this.comScriptToRunAL.TabIndex = 15;
		this.comScriptToRunAL.SelectedIndexChanged += new System.EventHandler(comScriptToRunAL_SelectedIndexChanged);
		this.listViewSlotAL.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeaderScript });
		this.listViewSlotAL.Enabled = false;
		this.listViewSlotAL.HideSelection = false;
		this.listViewSlotAL.Location = new System.Drawing.Point(5, 10);
		this.listViewSlotAL.Name = "listViewSlotAL";
		this.listViewSlotAL.Size = new System.Drawing.Size(232, 216);
		this.listViewSlotAL.TabIndex = 11;
		this.listViewSlotAL.UseCompatibleStateImageBehavior = false;
		this.listViewSlotAL.View = System.Windows.Forms.View.Details;
		this.listViewSlotAL.SelectedIndexChanged += new System.EventHandler(listViewSlotAL_SelectedIndexChanged);
		this.listViewSlotAL.MouseUp += new System.Windows.Forms.MouseEventHandler(listViewSlotAL_MouseUp);
		this.columnHeaderScript.Text = "List App Autolead";
		this.columnHeaderScript.Width = 218;
		this.btnAddScriptAL.BackgroundImage = AutoLead.Properties.Resources._200px_Green_cross_svg;
		this.btnAddScriptAL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnAddScriptAL.Enabled = false;
		this.btnAddScriptAL.Location = new System.Drawing.Point(294, 226);
		this.btnAddScriptAL.Name = "btnAddScriptAL";
		this.btnAddScriptAL.Size = new System.Drawing.Size(30, 30);
		this.btnAddScriptAL.TabIndex = 13;
		this.btnAddScriptAL.UseVisualStyleBackColor = true;
		this.btnAddScriptAL.Click += new System.EventHandler(btnAddScriptAL_Click);
		this.btnTestScriptAL.BackgroundImage = AutoLead.Properties.Resources.start_green_16px_516575_easyicon_net;
		this.btnTestScriptAL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnTestScriptAL.Enabled = false;
		this.btnTestScriptAL.Location = new System.Drawing.Point(444, 226);
		this.btnTestScriptAL.Name = "btnTestScriptAL";
		this.btnTestScriptAL.Size = new System.Drawing.Size(30, 30);
		this.btnTestScriptAL.TabIndex = 12;
		this.btnTestScriptAL.UseVisualStyleBackColor = true;
		this.btnTestScriptAL.Click += new System.EventHandler(btnTestScriptAL_Click);
		this.listViewScriptAL.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeaderScript2 });
		this.listViewScriptAL.Enabled = false;
		this.listViewScriptAL.HideSelection = false;
		this.listViewScriptAL.Location = new System.Drawing.Point(240, 10);
		this.listViewScriptAL.Name = "listViewScriptAL";
		this.listViewScriptAL.Size = new System.Drawing.Size(140, 216);
		this.listViewScriptAL.TabIndex = 9;
		this.listViewScriptAL.UseCompatibleStateImageBehavior = false;
		this.listViewScriptAL.View = System.Windows.Forms.View.Details;
		this.listViewScriptAL.SelectedIndexChanged += new System.EventHandler(listViewScriptAL_SelectedIndexChanged);
		this.listViewScriptAL.KeyDown += new System.Windows.Forms.KeyEventHandler(listViewScriptAL_KeyDown);
		this.listViewScriptAL.MouseUp += new System.Windows.Forms.MouseEventHandler(listViewScriptAL_MouseUp);
		this.columnHeaderScript2.Text = "Script AutoLead";
		this.columnHeaderScript2.Width = 132;
		this.textBoxScriptAL.AutoCompleteCustomSource.AddRange(new string[12]
		{
			"wait", "randomtext", "randomnumber", "send", "randomemail", "randomfirstname", "randomlastname", "waitrandom", "touch", "swipe",
			"close", "open"
		});
		this.textBoxScriptAL.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.textBoxScriptAL.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.textBoxScriptAL.Enabled = false;
		this.textBoxScriptAL.Location = new System.Drawing.Point(386, 10);
		this.textBoxScriptAL.Multiline = true;
		this.textBoxScriptAL.Name = "textBoxScriptAL";
		this.textBoxScriptAL.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBoxScriptAL.Size = new System.Drawing.Size(176, 216);
		this.textBoxScriptAL.TabIndex = 10;
		this.textBoxScriptAL.TextChanged += new System.EventHandler(textBoxScriptAL_TextChanged);
		this.tabPageScriptRRS.Controls.Add(this.numScriptPerDay);
		this.tabPageScriptRRS.Controls.Add(this.label138);
		this.tabPageScriptRRS.Controls.Add(this.btnStopScript);
		this.tabPageScriptRRS.Controls.Add(this.label4);
		this.tabPageScriptRRS.Controls.Add(this.listViewSlot);
		this.tabPageScriptRRS.Controls.Add(this.btnAddScript);
		this.tabPageScriptRRS.Controls.Add(this.btnTestScript);
		this.tabPageScriptRRS.Controls.Add(this.listViewScript);
		this.tabPageScriptRRS.Controls.Add(this.textBoxScript);
		this.tabPageScriptRRS.Controls.Add(this.comScriptToRun);
		this.tabPageScriptRRS.Location = new System.Drawing.Point(4, 22);
		this.tabPageScriptRRS.Name = "tabPageScriptRRS";
		this.tabPageScriptRRS.Padding = new System.Windows.Forms.Padding(3);
		this.tabPageScriptRRS.Size = new System.Drawing.Size(566, 262);
		this.tabPageScriptRRS.TabIndex = 0;
		this.tabPageScriptRRS.Text = "RRS";
		this.tabPageScriptRRS.UseVisualStyleBackColor = true;
		this.numScriptPerDay.Location = new System.Drawing.Point(84, 236);
		this.numScriptPerDay.Name = "numScriptPerDay";
		this.numScriptPerDay.Size = new System.Drawing.Size(45, 20);
		this.numScriptPerDay.TabIndex = 20;
		this.numScriptPerDay.ValueChanged += new System.EventHandler(numScriptPerDay_ValueChanged);
		this.label138.AutoSize = true;
		this.label138.Location = new System.Drawing.Point(12, 238);
		this.label138.Name = "label138";
		this.label138.Size = new System.Drawing.Size(72, 13);
		this.label138.TabIndex = 19;
		this.label138.Text = "Script per day";
		this.btnStopScript.BackgroundImage = AutoLead.Properties.Resources.Stop_icon__1_;
		this.btnStopScript.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnStopScript.Enabled = false;
		this.btnStopScript.Location = new System.Drawing.Point(485, 229);
		this.btnStopScript.Name = "btnStopScript";
		this.btnStopScript.Size = new System.Drawing.Size(30, 30);
		this.btnStopScript.TabIndex = 18;
		this.btnStopScript.UseVisualStyleBackColor = true;
		this.btnStopScript.Click += new System.EventHandler(pausescript_Click_3);
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(6, 342);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(0, 13);
		this.label4.TabIndex = 8;
		this.listViewSlot.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeader14 });
		this.listViewSlot.Enabled = false;
		this.listViewSlot.HideSelection = false;
		this.listViewSlot.Location = new System.Drawing.Point(5, 9);
		this.listViewSlot.Name = "listViewSlot";
		this.listViewSlot.Size = new System.Drawing.Size(232, 221);
		this.listViewSlot.TabIndex = 2;
		this.listViewSlot.UseCompatibleStateImageBehavior = false;
		this.listViewSlot.View = System.Windows.Forms.View.Details;
		this.listViewSlot.SelectedIndexChanged += new System.EventHandler(listViewSlot_SelectedIndexChanged);
		this.listViewSlot.MouseUp += new System.Windows.Forms.MouseEventHandler(listViewSlot_MouseUp);
		this.columnHeader14.Text = "List App RRS";
		this.columnHeader14.Width = 218;
		this.btnAddScript.BackgroundImage = AutoLead.Properties.Resources._200px_Green_cross_svg;
		this.btnAddScript.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnAddScript.Enabled = false;
		this.btnAddScript.Location = new System.Drawing.Point(298, 229);
		this.btnAddScript.Name = "btnAddScript";
		this.btnAddScript.Size = new System.Drawing.Size(30, 30);
		this.btnAddScript.TabIndex = 7;
		this.btnAddScript.UseVisualStyleBackColor = true;
		this.btnAddScript.Click += new System.EventHandler(btnAddScript_Click);
		this.btnTestScript.BackgroundImage = AutoLead.Properties.Resources.start_green_16px_516575_easyicon_net;
		this.btnTestScript.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnTestScript.Enabled = false;
		this.btnTestScript.Location = new System.Drawing.Point(449, 229);
		this.btnTestScript.Name = "btnTestScript";
		this.btnTestScript.Size = new System.Drawing.Size(30, 30);
		this.btnTestScript.TabIndex = 5;
		this.btnTestScript.UseVisualStyleBackColor = true;
		this.btnTestScript.Click += new System.EventHandler(btnTestScript_Click);
		this.listViewScript.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeader13 });
		this.listViewScript.Enabled = false;
		this.listViewScript.HideSelection = false;
		this.listViewScript.Location = new System.Drawing.Point(240, 9);
		this.listViewScript.Name = "listViewScript";
		this.listViewScript.Size = new System.Drawing.Size(140, 220);
		this.listViewScript.TabIndex = 0;
		this.listViewScript.UseCompatibleStateImageBehavior = false;
		this.listViewScript.View = System.Windows.Forms.View.Details;
		this.listViewScript.SelectedIndexChanged += new System.EventHandler(listViewScript_SelectedIndexChanged);
		this.listViewScript.KeyDown += new System.Windows.Forms.KeyEventHandler(listViewScript_KeyDown);
		this.listViewScript.MouseUp += new System.Windows.Forms.MouseEventHandler(listViewScript_MouseUp);
		this.columnHeader13.Text = "Script RRS";
		this.columnHeader13.Width = 132;
		this.textBoxScript.AutoCompleteCustomSource.AddRange(new string[12]
		{
			"wait", "randomtext", "randomnumber", "send", "randomemail", "randomfirstname", "randomlastname", "waitrandom", "touch", "swipe",
			"close", "open"
		});
		this.textBoxScript.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.textBoxScript.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.textBoxScript.Enabled = false;
		this.textBoxScript.Location = new System.Drawing.Point(386, 9);
		this.textBoxScript.Multiline = true;
		this.textBoxScript.Name = "textBoxScript";
		this.textBoxScript.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBoxScript.Size = new System.Drawing.Size(176, 220);
		this.textBoxScript.TabIndex = 1;
		this.textBoxScript.TextChanged += new System.EventHandler(textBoxScript_TextChanged);
		this.comScriptToRun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comScriptToRun.FormattingEnabled = true;
		this.comScriptToRun.Location = new System.Drawing.Point(151, 235);
		this.comScriptToRun.Name = "comScriptToRun";
		this.comScriptToRun.Size = new System.Drawing.Size(92, 21);
		this.comScriptToRun.TabIndex = 6;
		this.comScriptToRun.SelectedIndexChanged += new System.EventHandler(comScriptToRun_SelectedIndexChanged);
		this.tabPage1.Controls.Add(this.label129);
		this.tabPage1.Controls.Add(this.label64);
		this.tabPage1.Controls.Add(this.txtScriptChungLead);
		this.tabPage1.Controls.Add(this.txtScriptChungRRS);
		this.tabPage1.Location = new System.Drawing.Point(4, 22);
		this.tabPage1.Name = "tabPage1";
		this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage1.Size = new System.Drawing.Size(566, 262);
		this.tabPage1.TabIndex = 2;
		this.tabPage1.Text = "Script chung";
		this.tabPage1.UseVisualStyleBackColor = true;
		this.label129.AutoSize = true;
		this.label129.Location = new System.Drawing.Point(290, 19);
		this.label129.Name = "label129";
		this.label129.Size = new System.Drawing.Size(63, 13);
		this.label129.TabIndex = 12;
		this.label129.Text = "Script RRS:";
		this.label64.AutoSize = true;
		this.label64.Location = new System.Drawing.Point(17, 19);
		this.label64.Name = "label64";
		this.label64.Size = new System.Drawing.Size(64, 13);
		this.label64.TabIndex = 11;
		this.label64.Text = "Script Lead:";
		this.txtScriptChungLead.AutoCompleteCustomSource.AddRange(new string[12]
		{
			"wait", "randomtext", "randomnumber", "send", "randomemail", "randomfirstname", "randomlastname", "waitrandom", "touch", "swipe",
			"close", "open"
		});
		this.txtScriptChungLead.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.txtScriptChungLead.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.txtScriptChungLead.Location = new System.Drawing.Point(20, 35);
		this.txtScriptChungLead.Multiline = true;
		this.txtScriptChungLead.Name = "txtScriptChungLead";
		this.txtScriptChungLead.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtScriptChungLead.Size = new System.Drawing.Size(252, 214);
		this.txtScriptChungLead.TabIndex = 3;
		this.txtScriptChungLead.Leave += new System.EventHandler(txtScriptChungLead_TextChanged);
		this.txtScriptChungRRS.AutoCompleteCustomSource.AddRange(new string[12]
		{
			"wait", "randomtext", "randomnumber", "send", "randomemail", "randomfirstname", "randomlastname", "waitrandom", "touch", "swipe",
			"close", "open"
		});
		this.txtScriptChungRRS.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.txtScriptChungRRS.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.txtScriptChungRRS.Location = new System.Drawing.Point(293, 35);
		this.txtScriptChungRRS.Multiline = true;
		this.txtScriptChungRRS.Name = "txtScriptChungRRS";
		this.txtScriptChungRRS.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtScriptChungRRS.Size = new System.Drawing.Size(252, 214);
		this.txtScriptChungRRS.TabIndex = 2;
		this.txtScriptChungRRS.Leave += new System.EventHandler(txtScriptChungRRS_TextChanged);
		this.tabPage6.Controls.Add(this.label71);
		this.tabPage6.Controls.Add(this.label44);
		this.tabPage6.Controls.Add(this.txtScriptURL2);
		this.tabPage6.Controls.Add(this.txtScriptURL1);
		this.tabPage6.Location = new System.Drawing.Point(4, 22);
		this.tabPage6.Name = "tabPage6";
		this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage6.Size = new System.Drawing.Size(566, 262);
		this.tabPage6.TabIndex = 3;
		this.tabPage6.Text = "Trước/sau khi mở URL";
		this.tabPage6.UseVisualStyleBackColor = true;
		this.label71.AutoSize = true;
		this.label71.Location = new System.Drawing.Point(286, 13);
		this.label71.Name = "label71";
		this.label71.Size = new System.Drawing.Size(113, 13);
		this.label71.TabIndex = 14;
		this.label71.Text = "Script sau khi mở URL";
		this.label44.AutoSize = true;
		this.label44.Location = new System.Drawing.Point(13, 13);
		this.label44.Name = "label44";
		this.label44.Size = new System.Drawing.Size(120, 13);
		this.label44.TabIndex = 13;
		this.label44.Text = "Script trước khi mở URL";
		this.txtScriptURL2.AutoCompleteCustomSource.AddRange(new string[12]
		{
			"wait", "randomtext", "randomnumber", "send", "randomemail", "randomfirstname", "randomlastname", "waitrandom", "touch", "swipe",
			"close", "open"
		});
		this.txtScriptURL2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.txtScriptURL2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.txtScriptURL2.Location = new System.Drawing.Point(289, 29);
		this.txtScriptURL2.Multiline = true;
		this.txtScriptURL2.Name = "txtScriptURL2";
		this.txtScriptURL2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtScriptURL2.Size = new System.Drawing.Size(267, 220);
		this.txtScriptURL2.TabIndex = 6;
		this.txtScriptURL2.Leave += new System.EventHandler(txtScriptURL2_TextChanged);
		this.txtScriptURL1.AutoCompleteCustomSource.AddRange(new string[12]
		{
			"wait", "randomtext", "randomnumber", "send", "randomemail", "randomfirstname", "randomlastname", "waitrandom", "touch", "swipe",
			"close", "open"
		});
		this.txtScriptURL1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.txtScriptURL1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.txtScriptURL1.Location = new System.Drawing.Point(16, 29);
		this.txtScriptURL1.Multiline = true;
		this.txtScriptURL1.Name = "txtScriptURL1";
		this.txtScriptURL1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtScriptURL1.Size = new System.Drawing.Size(267, 220);
		this.txtScriptURL1.TabIndex = 4;
		this.txtScriptURL1.Leave += new System.EventHandler(txtScriptURL1_TextChanged);
		this.tabPage8.Controls.Add(this.txtScriptAppstore);
		this.tabPage8.Location = new System.Drawing.Point(4, 22);
		this.tabPage8.Name = "tabPage8";
		this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage8.Size = new System.Drawing.Size(566, 262);
		this.tabPage8.TabIndex = 5;
		this.tabPage8.Text = "Script in Appstore";
		this.tabPage8.UseVisualStyleBackColor = true;
		this.txtScriptAppstore.AutoCompleteCustomSource.AddRange(new string[12]
		{
			"wait", "randomtext", "randomnumber", "send", "randomemail", "randomfirstname", "randomlastname", "waitrandom", "touch", "swipe",
			"close", "open"
		});
		this.txtScriptAppstore.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.txtScriptAppstore.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.txtScriptAppstore.Location = new System.Drawing.Point(16, 18);
		this.txtScriptAppstore.Multiline = true;
		this.txtScriptAppstore.Name = "txtScriptAppstore";
		this.txtScriptAppstore.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtScriptAppstore.Size = new System.Drawing.Size(535, 233);
		this.txtScriptAppstore.TabIndex = 6;
		this.txtScriptAppstore.Leave += new System.EventHandler(txtScriptAppstore_Leave);
		this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
		this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
		this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.colVipUsername.Text = "Username";
		this.colVipUsername.Width = 82;
		this.colVipPass.Text = "Password";
		this.colVipPass.Width = 88;
		this.groupBox1.Controls.Add(this.ipAddressControl1);
		this.groupBox1.Controls.Add(this.combCountry);
		this.groupBox1.Controls.Add(this.label36);
		this.groupBox1.Controls.Add(this.btChangePort);
		this.groupBox1.Controls.Add(this.label23);
		this.groupBox1.Controls.Add(this.btChangeIP);
		this.groupBox1.Controls.Add(this.btProxyApply);
		this.groupBox1.Controls.Add(this.combProxytool);
		this.groupBox1.Controls.Add(this.label21);
		this.groupBox1.Controls.Add(this.label5);
		this.groupBox1.Controls.Add(this.label20);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Controls.Add(this.numericPort);
		this.groupBox1.Location = new System.Drawing.Point(6, 322);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(585, 68);
		this.groupBox1.TabIndex = 17;
		this.groupBox1.TabStop = false;
		this.ipAddressControl1.Location = new System.Drawing.Point(200, 13);
		this.ipAddressControl1.Name = "ipAddressControl1";
		this.ipAddressControl1.Size = new System.Drawing.Size(119, 20);
		this.ipAddressControl1.TabIndex = 26;
		this.ipAddressControl1.Click += new System.EventHandler(ipAddressControl1_Click);
		this.ipAddressControl1.TextChanged += new System.EventHandler(ipAddressControl1_TextChanged);
		this.combCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combCountry.FormattingEnabled = true;
		this.combCountry.Location = new System.Drawing.Point(66, 39);
		this.combCountry.Name = "combCountry";
		this.combCountry.Size = new System.Drawing.Size(99, 21);
		this.combCountry.TabIndex = 6;
		this.combCountry.SelectedIndexChanged += new System.EventHandler(comboBox5_SelectedIndexChanged);
		this.label36.AutoSize = true;
		this.label36.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.label36.Location = new System.Drawing.Point(176, 43);
		this.label36.Name = "label36";
		this.label36.Size = new System.Drawing.Size(50, 13);
		this.label36.TabIndex = 25;
		this.label36.Text = "Fake IP: ";
		this.label36.Click += new System.EventHandler(label36_Click);
		this.btChangePort.Location = new System.Drawing.Point(325, 11);
		this.btChangePort.Name = "btChangePort";
		this.btChangePort.Size = new System.Drawing.Size(34, 23);
		this.btChangePort.TabIndex = 24;
		this.btChangePort.Text = "Port";
		this.btChangePort.UseVisualStyleBackColor = true;
		this.btChangePort.Click += new System.EventHandler(button18_Click);
		this.label23.AutoEllipsis = true;
		this.label23.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.label23.Location = new System.Drawing.Point(372, 47);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(200, 13);
		this.label23.TabIndex = 23;
		this.label23.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.btChangeIP.Enabled = false;
		this.btChangeIP.Location = new System.Drawing.Point(414, 11);
		this.btChangeIP.Name = "btChangeIP";
		this.btChangeIP.Size = new System.Drawing.Size(65, 23);
		this.btChangeIP.TabIndex = 17;
		this.btChangeIP.Text = "Change IP";
		this.btChangeIP.UseVisualStyleBackColor = true;
		this.btChangeIP.Click += new System.EventHandler(btnChangeIP_Click);
		this.btProxyApply.BackColor = System.Drawing.Color.Aqua;
		this.btProxyApply.Location = new System.Drawing.Point(485, 9);
		this.btProxyApply.Name = "btProxyApply";
		this.btProxyApply.Size = new System.Drawing.Size(86, 33);
		this.btProxyApply.TabIndex = 16;
		this.btProxyApply.Text = "Apply";
		this.btProxyApply.UseVisualStyleBackColor = false;
		this.btProxyApply.Click += new System.EventHandler(button23_Click);
		this.combProxytool.DisplayMember = "SSH";
		this.combProxytool.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combProxytool.FormattingEnabled = true;
		this.combProxytool.Items.AddRange(new object[3] { "Direct", "SSH", "Custom" });
		this.combProxytool.Location = new System.Drawing.Point(66, 13);
		this.combProxytool.Name = "combProxytool";
		this.combProxytool.Size = new System.Drawing.Size(99, 21);
		this.combProxytool.TabIndex = 11;
		this.combProxytool.SelectedIndexChanged += new System.EventHandler(proxytool_SelectedIndexChanged);
		this.label21.AutoSize = true;
		this.label21.Location = new System.Drawing.Point(174, 16);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(20, 13);
		this.label21.TabIndex = 9;
		this.label21.Text = "IP:";
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(7, 16);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(60, 13);
		this.label5.TabIndex = 10;
		this.label5.Text = "Proxy Tool:";
		this.label20.AutoSize = true;
		this.label20.Location = new System.Drawing.Point(21, 43);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(46, 13);
		this.label20.TabIndex = 7;
		this.label20.Text = "Country:";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(44, 43);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(0, 13);
		this.label3.TabIndex = 7;
		this.numericPort.Enabled = false;
		this.numericPort.Location = new System.Drawing.Point(361, 13);
		this.numericPort.Maximum = new decimal(new int[4] { 640000, 0, 0, 0 });
		this.numericPort.Name = "numericPort";
		this.numericPort.Size = new System.Drawing.Size(50, 20);
		this.numericPort.TabIndex = 4;
		this.numericPort.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
		this.numericPort.ValueChanged += new System.EventHandler(numericUpDown1_ValueChanged);
		this.btClose.Location = new System.Drawing.Point(530, 440);
		this.btClose.Name = "btClose";
		this.btClose.Size = new System.Drawing.Size(63, 23);
		this.btClose.TabIndex = 1;
		this.btClose.Text = "Close";
		this.btClose.UseVisualStyleBackColor = true;
		this.btClose.Click += new System.EventHandler(button1_Click);
		this.lblStatusMsg.AutoSize = true;
		this.lblStatusMsg.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.lblStatusMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStatusMsg.ForeColor = System.Drawing.Color.DarkMagenta;
		this.lblStatusMsg.Location = new System.Drawing.Point(12, 444);
		this.lblStatusMsg.Name = "lblStatusMsg";
		this.lblStatusMsg.Size = new System.Drawing.Size(43, 13);
		this.lblStatusMsg.TabIndex = 2;
		this.lblStatusMsg.Tag = "1999";
		this.lblStatusMsg.Text = "Status";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(188, 396);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(57, 13);
		this.label2.TabIndex = 3;
		this.label2.Text = "Device IP:";
		this.btConnect.BackColor = System.Drawing.Color.Red;
		this.btConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btConnect.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.btConnect.Location = new System.Drawing.Point(380, 391);
		this.btConnect.Name = "btConnect";
		this.btConnect.Size = new System.Drawing.Size(105, 23);
		this.btConnect.TabIndex = 5;
		this.btConnect.Text = "Connect";
		this.btConnect.UseVisualStyleBackColor = false;
		this.btConnect.Click += new System.EventHandler(button2_Click);
		this.DeviceIpControl.AllowInternalTab = false;
		this.DeviceIpControl.AutoHeight = true;
		this.DeviceIpControl.BackColor = System.Drawing.SystemColors.Window;
		this.DeviceIpControl.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.DeviceIpControl.Cursor = System.Windows.Forms.Cursors.IBeam;
		this.DeviceIpControl.Location = new System.Drawing.Point(247, 393);
		this.DeviceIpControl.Margin = new System.Windows.Forms.Padding(4);
		this.DeviceIpControl.MinimumSize = new System.Drawing.Size(87, 20);
		this.DeviceIpControl.Name = "DeviceIpControl";
		this.DeviceIpControl.ReadOnly = false;
		this.DeviceIpControl.Size = new System.Drawing.Size(126, 20);
		this.DeviceIpControl.TabIndex = 6;
		this.DeviceIpControl.Text = "...";
		this.DeviceIpControl.TextChanged += new System.EventHandler(DeviceIpControl_TextChanged);
		this.DeviceIpControl.Click += new System.EventHandler(DeviceIpControl_Click);
		this.labelSerial.AutoSize = true;
		this.labelSerial.Location = new System.Drawing.Point(9, 391);
		this.labelSerial.Name = "labelSerial";
		this.labelSerial.Size = new System.Drawing.Size(76, 13);
		this.labelSerial.TabIndex = 12;
		this.labelSerial.Text = "Serial Number:";
		this.tabSupport.Controls.Add(this.btVNC);
		this.tabSupport.Controls.Add(this.myVncControl1);
		this.tabSupport.Controls.Add(this.txtScriptSupport);
		this.tabSupport.Controls.Add(this.groupBox5);
		this.tabSupport.Controls.Add(this.respringBtn);
		this.tabSupport.Controls.Add(this.pausescript);
		this.tabSupport.Controls.Add(this.btnPlayScript);
		this.tabSupport.Controls.Add(this.pictureBox1);
		this.tabSupport.Controls.Add(this.txtGetData);
		this.tabSupport.Location = new System.Drawing.Point(4, 22);
		this.tabSupport.Name = "tabSupport";
		this.tabSupport.Padding = new System.Windows.Forms.Padding(3);
		this.tabSupport.Size = new System.Drawing.Size(582, 296);
		this.tabSupport.TabIndex = 4;
		this.tabSupport.Text = "Support";
		this.tabSupport.UseVisualStyleBackColor = true;
		this.btVNC.BackgroundImage = AutoLead.Properties.Resources.VNC1;
		this.btVNC.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btVNC.FlatAppearance.BorderSize = 0;
		this.btVNC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btVNC.Location = new System.Drawing.Point(344, 184);
		this.btVNC.Name = "btVNC";
		this.btVNC.Size = new System.Drawing.Size(44, 44);
		this.btVNC.TabIndex = 31;
		this.btVNC.UseVisualStyleBackColor = true;
		this.btVNC.Click += new System.EventHandler(btVNC_Click);
		this.txtScriptSupport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtScriptSupport.Location = new System.Drawing.Point(7, 184);
		this.txtScriptSupport.Name = "txtScriptSupport";
		this.txtScriptSupport.Size = new System.Drawing.Size(287, 106);
		this.txtScriptSupport.TabIndex = 25;
		this.txtScriptSupport.Text = "";
		this.txtScriptSupport.Leave += new System.EventHandler(txtScriptSupport_TextChanged);
		this.groupBox5.Controls.Add(this.button64);
		this.groupBox5.Controls.Add(this.txtSendText);
		this.groupBox5.Controls.Add(this.button37);
		this.groupBox5.Controls.Add(this.lbFakeDevice2);
		this.groupBox5.Controls.Add(this.btGetClipboard2);
		this.groupBox5.Controls.Add(this.txtDeviceClipboard2);
		this.groupBox5.Controls.Add(this.btOpenURL);
		this.groupBox5.Controls.Add(this.wipecombo);
		this.groupBox5.Controls.Add(this.btWipeApp);
		this.groupBox5.Controls.Add(this.btOpenApp);
		this.groupBox5.Controls.Add(this.btBackupApp);
		this.groupBox5.Controls.Add(this.btnRefreshApp);
		this.groupBox5.Controls.Add(this.label11);
		this.groupBox5.Controls.Add(this.txtUrl);
		this.groupBox5.Enabled = false;
		this.groupBox5.Location = new System.Drawing.Point(7, 6);
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.Size = new System.Drawing.Size(383, 149);
		this.groupBox5.TabIndex = 29;
		this.groupBox5.TabStop = false;
		this.button64.Location = new System.Drawing.Point(93, 118);
		this.button64.Name = "button64";
		this.button64.Size = new System.Drawing.Size(69, 23);
		this.button64.TabIndex = 75;
		this.button64.Text = "Send Full";
		this.button64.UseVisualStyleBackColor = true;
		this.button64.Click += new System.EventHandler(button64_Click);
		this.txtSendText.Location = new System.Drawing.Point(168, 119);
		this.txtSendText.Name = "txtSendText";
		this.txtSendText.Size = new System.Drawing.Size(209, 20);
		this.txtSendText.TabIndex = 74;
		this.button37.Location = new System.Drawing.Point(2, 118);
		this.button37.Name = "button37";
		this.button37.Size = new System.Drawing.Size(85, 23);
		this.button37.TabIndex = 73;
		this.button37.Text = "Send Text";
		this.button37.UseVisualStyleBackColor = true;
		this.button37.Click += new System.EventHandler(button37_Click);
		this.lbFakeDevice2.AutoSize = true;
		this.lbFakeDevice2.Location = new System.Drawing.Point(83, 69);
		this.lbFakeDevice2.Name = "lbFakeDevice2";
		this.lbFakeDevice2.Size = new System.Drawing.Size(10, 13);
		this.lbFakeDevice2.TabIndex = 72;
		this.lbFakeDevice2.Text = ".";
		this.btGetClipboard2.Location = new System.Drawing.Point(2, 92);
		this.btGetClipboard2.Name = "btGetClipboard2";
		this.btGetClipboard2.Size = new System.Drawing.Size(85, 23);
		this.btGetClipboard2.TabIndex = 71;
		this.btGetClipboard2.Text = "Get Clipboard";
		this.btGetClipboard2.UseVisualStyleBackColor = true;
		this.btGetClipboard2.Click += new System.EventHandler(btGetClipboard_Click);
		this.txtDeviceClipboard2.Location = new System.Drawing.Point(93, 94);
		this.txtDeviceClipboard2.Name = "txtDeviceClipboard2";
		this.txtDeviceClipboard2.Size = new System.Drawing.Size(284, 20);
		this.txtDeviceClipboard2.TabIndex = 70;
		this.btOpenURL.Enabled = false;
		this.btOpenURL.Location = new System.Drawing.Point(2, 9);
		this.btOpenURL.Name = "btOpenURL";
		this.btOpenURL.Size = new System.Drawing.Size(75, 23);
		this.btOpenURL.TabIndex = 9;
		this.btOpenURL.Text = "Open URL";
		this.btOpenURL.UseVisualStyleBackColor = true;
		this.btOpenURL.Click += new System.EventHandler(button11_Click);
		this.wipecombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.wipecombo.Enabled = false;
		this.wipecombo.FormattingEnabled = true;
		this.wipecombo.Location = new System.Drawing.Point(119, 39);
		this.wipecombo.Name = "wipecombo";
		this.wipecombo.Size = new System.Drawing.Size(160, 21);
		this.wipecombo.Sorted = true;
		this.wipecombo.TabIndex = 8;
		this.wipecombo.SelectedIndexChanged += new System.EventHandler(wipecombo_SelectedIndexChanged);
		this.btWipeApp.Enabled = false;
		this.btWipeApp.Location = new System.Drawing.Point(2, 65);
		this.btWipeApp.Name = "btWipeApp";
		this.btWipeApp.Size = new System.Drawing.Size(75, 23);
		this.btWipeApp.TabIndex = 7;
		this.btWipeApp.Text = "Wipe";
		this.btWipeApp.UseVisualStyleBackColor = true;
		this.btWipeApp.Click += new System.EventHandler(btnWipeApp_Click);
		this.btOpenApp.Enabled = false;
		this.btOpenApp.Location = new System.Drawing.Point(2, 37);
		this.btOpenApp.Name = "btOpenApp";
		this.btOpenApp.Size = new System.Drawing.Size(75, 23);
		this.btOpenApp.TabIndex = 11;
		this.btOpenApp.Text = "Open App";
		this.btOpenApp.UseVisualStyleBackColor = true;
		this.btOpenApp.Click += new System.EventHandler(btnOpenApp_Click);
		this.btBackupApp.Enabled = false;
		this.btBackupApp.Location = new System.Drawing.Point(306, 67);
		this.btBackupApp.Name = "btBackupApp";
		this.btBackupApp.Size = new System.Drawing.Size(71, 23);
		this.btBackupApp.TabIndex = 12;
		this.btBackupApp.Text = "Backup";
		this.btBackupApp.UseVisualStyleBackColor = true;
		this.btBackupApp.Click += new System.EventHandler(btnBackupApp_Click);
		this.btnRefreshApp.Enabled = false;
		this.btnRefreshApp.Location = new System.Drawing.Point(285, 37);
		this.btnRefreshApp.Name = "btnRefreshApp";
		this.btnRefreshApp.Size = new System.Drawing.Size(92, 23);
		this.btnRefreshApp.TabIndex = 14;
		this.btnRefreshApp.Text = "Update List";
		this.btnRefreshApp.UseVisualStyleBackColor = true;
		this.btnRefreshApp.Click += new System.EventHandler(btnRefreshApp_Click);
		this.label11.AutoSize = true;
		this.label11.Location = new System.Drawing.Point(84, 42);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(34, 13);
		this.label11.TabIndex = 13;
		this.label11.Text = "Apps:";
		this.txtUrl.Location = new System.Drawing.Point(87, 11);
		this.txtUrl.Name = "txtUrl";
		this.txtUrl.Size = new System.Drawing.Size(290, 20);
		this.txtUrl.TabIndex = 10;
		this.txtUrl.Text = "http://ip-api.com/json/";
		this.txtUrl.TextChanged += new System.EventHandler(txtUrl_TextChanged);
		this.respringBtn.BackgroundImage = AutoLead.Properties.Resources.fast_delivery_3;
		this.respringBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.respringBtn.FlatAppearance.BorderSize = 0;
		this.respringBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.respringBtn.Location = new System.Drawing.Point(304, 187);
		this.respringBtn.Name = "respringBtn";
		this.respringBtn.Size = new System.Drawing.Size(33, 33);
		this.respringBtn.TabIndex = 22;
		this.respringBtn.UseVisualStyleBackColor = true;
		this.respringBtn.Click += new System.EventHandler(respringBtn_Click);
		this.pausescript.BackgroundImage = AutoLead.Properties.Resources.Stop_icon__1_;
		this.pausescript.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pausescript.Enabled = false;
		this.pausescript.FlatAppearance.BorderSize = 0;
		this.pausescript.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.pausescript.Location = new System.Drawing.Point(353, 257);
		this.pausescript.Name = "pausescript";
		this.pausescript.Size = new System.Drawing.Size(33, 33);
		this.pausescript.TabIndex = 26;
		this.pausescript.UseVisualStyleBackColor = true;
		this.pausescript.Click += new System.EventHandler(pausescript_Click);
		this.btnPlayScript.BackgroundImage = AutoLead.Properties.Resources.Play_icon__1_;
		this.btnPlayScript.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnPlayScript.FlatAppearance.BorderSize = 0;
		this.btnPlayScript.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnPlayScript.Location = new System.Drawing.Point(296, 241);
		this.btnPlayScript.Name = "btnPlayScript";
		this.btnPlayScript.Size = new System.Drawing.Size(52, 49);
		this.btnPlayScript.TabIndex = 13;
		this.btnPlayScript.UseVisualStyleBackColor = true;
		this.btnPlayScript.Click += new System.EventHandler(btnPlayScript_Click);
		this.pictureBox1.BackgroundImage = AutoLead.Properties.Resources.ios_12_software_iphone_test_5lgb;
		this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox1.ContextMenuStrip = this.contextMenuScript;
		this.pictureBox1.InitialImage = null;
		this.pictureBox1.Location = new System.Drawing.Point(399, 8);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(177, 282);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox1.TabIndex = 0;
		this.pictureBox1.TabStop = false;
		this.pictureBox1.Click += new System.EventHandler(recordPicture_Click);
		this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(recordPicture_MouseDown);
		this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(recordPicture_MouseMove);
		this.contextMenuScript.Items.AddRange(new System.Windows.Forms.ToolStripItem[14]
		{
			this.randomfirstnameToolStripMenuItem, this.randomlastnameToolStripMenuItem, this.randomfromfiledelEmailtxtToolStripMenuItem, this.sendPassword123ToolStripMenuItem1, this.randomnumber1010ToolStripMenuItem, this.randomtext1010ToolStripMenuItem, this.randomemailToolStripMenuItem, this.randomToolStripMenuItem, this.otherToolStripMenuItem, this.waitToolStripMenuItem,
			this.sendKeyToolStripMenuItem, this.disableProxyToolStripMenuItem, this.sendZipcodeToolStripMenuItem, this.randomLineToolStripMenuItem
		});
		this.contextMenuScript.Name = "contextMenuScript";
		this.contextMenuScript.Size = new System.Drawing.Size(232, 312);
		this.randomfirstnameToolStripMenuItem.Name = "randomfirstnameToolStripMenuItem";
		this.randomfirstnameToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.randomfirstnameToolStripMenuItem.Text = "Randomfirstname()";
		this.randomfirstnameToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.randomlastnameToolStripMenuItem.Name = "randomlastnameToolStripMenuItem";
		this.randomlastnameToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.randomlastnameToolStripMenuItem.Text = "Randomlastname()";
		this.randomlastnameToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.randomfromfiledelEmailtxtToolStripMenuItem.Name = "randomfromfiledelEmailtxtToolStripMenuItem";
		this.randomfromfiledelEmailtxtToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.randomfromfiledelEmailtxtToolStripMenuItem.Text = "Randomfromfiledel(Email.txt)";
		this.randomfromfiledelEmailtxtToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.sendPassword123ToolStripMenuItem1.Name = "sendPassword123ToolStripMenuItem1";
		this.sendPassword123ToolStripMenuItem1.Size = new System.Drawing.Size(231, 22);
		this.sendPassword123ToolStripMenuItem1.Text = "Send('Password123@')";
		this.sendPassword123ToolStripMenuItem1.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.randomnumber1010ToolStripMenuItem.Name = "randomnumber1010ToolStripMenuItem";
		this.randomnumber1010ToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.randomnumber1010ToolStripMenuItem.Text = "Randomnumber(10,10)";
		this.randomnumber1010ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.randomtext1010ToolStripMenuItem.Name = "randomtext1010ToolStripMenuItem";
		this.randomtext1010ToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.randomtext1010ToolStripMenuItem.Text = "Randomtext(10,10)";
		this.randomtext1010ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.randomemailToolStripMenuItem.Name = "randomemailToolStripMenuItem";
		this.randomemailToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.randomemailToolStripMenuItem.Text = "Randomemail()";
		this.randomemailToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.randomToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem, this.rdsendabcsendxyzToolStripMenuItem });
		this.randomToolStripMenuItem.Name = "randomToolStripMenuItem";
		this.randomToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.randomToolStripMenuItem.Text = "Random";
		this.rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem.Name = "rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem";
		this.rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem.Size = new System.Drawing.Size(297, 22);
		this.rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem.Text = "rd(touch(x1,y1),touch(x2,y2),touch(x3,y3))";
		this.rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem.Click += new System.EventHandler(rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem_Click);
		this.rdsendabcsendxyzToolStripMenuItem.Name = "rdsendabcsendxyzToolStripMenuItem";
		this.rdsendabcsendxyzToolStripMenuItem.Size = new System.Drawing.Size(297, 22);
		this.rdsendabcsendxyzToolStripMenuItem.Text = "rd(send('abc'),send('xyz'))";
		this.rdsendabcsendxyzToolStripMenuItem.Click += new System.EventHandler(rdsendabcsendxyzToolStripMenuItem_Click);
		this.otherToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.sendvaraToolStripMenuItem, this.aToolStripMenuItem, this.cToolStripMenuItem, this.aRandomnumber1010ToolStripMenuItem, this.aRandomtext1010ToolStripMenuItem });
		this.otherToolStripMenuItem.Name = "otherToolStripMenuItem";
		this.otherToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.otherToolStripMenuItem.Text = "Sendvar";
		this.sendvaraToolStripMenuItem.Name = "sendvaraToolStripMenuItem";
		this.sendvaraToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
		this.sendvaraToolStripMenuItem.Text = "Sendvar(a)";
		this.sendvaraToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.aToolStripMenuItem.Name = "aToolStripMenuItem";
		this.aToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
		this.aToolStripMenuItem.Text = "a=Randomfromfiledel(Email.txt)";
		this.aToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.cToolStripMenuItem.Name = "cToolStripMenuItem";
		this.cToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
		this.cToolStripMenuItem.Text = "a=Send('Password123@')";
		this.cToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.aRandomnumber1010ToolStripMenuItem.Name = "aRandomnumber1010ToolStripMenuItem";
		this.aRandomnumber1010ToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
		this.aRandomnumber1010ToolStripMenuItem.Text = "a=Randomnumber(10,10)";
		this.aRandomnumber1010ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.aRandomtext1010ToolStripMenuItem.Name = "aRandomtext1010ToolStripMenuItem";
		this.aRandomtext1010ToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
		this.aRandomtext1010ToolStripMenuItem.Text = "a=Randomtext(10,10)";
		this.aRandomtext1010ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.waitToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.wait2ToolStripMenuItem, this.wait5ToolStripMenuItem, this.wait10ToolStripMenuItem, this.wait15ToolStripMenuItem, this.wait20ToolStripMenuItem });
		this.waitToolStripMenuItem.Name = "waitToolStripMenuItem";
		this.waitToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.waitToolStripMenuItem.Text = "Wait";
		this.wait2ToolStripMenuItem.Name = "wait2ToolStripMenuItem";
		this.wait2ToolStripMenuItem.Size = new System.Drawing.Size(118, 22);
		this.wait2ToolStripMenuItem.Text = "Wait(2)";
		this.wait5ToolStripMenuItem.Name = "wait5ToolStripMenuItem";
		this.wait5ToolStripMenuItem.Size = new System.Drawing.Size(118, 22);
		this.wait5ToolStripMenuItem.Text = "Wait(5)";
		this.wait5ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.wait10ToolStripMenuItem.Name = "wait10ToolStripMenuItem";
		this.wait10ToolStripMenuItem.Size = new System.Drawing.Size(118, 22);
		this.wait10ToolStripMenuItem.Text = "Wait(10)";
		this.wait10ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.wait15ToolStripMenuItem.Name = "wait15ToolStripMenuItem";
		this.wait15ToolStripMenuItem.Size = new System.Drawing.Size(118, 22);
		this.wait15ToolStripMenuItem.Text = "Wait(15)";
		this.wait15ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.wait20ToolStripMenuItem.Name = "wait20ToolStripMenuItem";
		this.wait20ToolStripMenuItem.Size = new System.Drawing.Size(118, 22);
		this.wait20ToolStripMenuItem.Text = "Wait(20)";
		this.wait20ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.sendKeyToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.sendHOMEToolStripMenuItem, this.sendENTERToolStripMenuItem, this.sendTABToolStripMenuItem });
		this.sendKeyToolStripMenuItem.Name = "sendKeyToolStripMenuItem";
		this.sendKeyToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.sendKeyToolStripMenuItem.Text = "Send key";
		this.sendHOMEToolStripMenuItem.Name = "sendHOMEToolStripMenuItem";
		this.sendHOMEToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
		this.sendHOMEToolStripMenuItem.Text = "Send('{HOME}')";
		this.sendHOMEToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.sendENTERToolStripMenuItem.Name = "sendENTERToolStripMenuItem";
		this.sendENTERToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
		this.sendENTERToolStripMenuItem.Text = "Send('{ENTER}')";
		this.sendENTERToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.sendTABToolStripMenuItem.Name = "sendTABToolStripMenuItem";
		this.sendTABToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
		this.sendTABToolStripMenuItem.Text = "Send('{TAB}')";
		this.sendTABToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.disableProxyToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.disableproxyToolStripMenuItem1, this.enableproxyToolStripMenuItem });
		this.disableProxyToolStripMenuItem.Name = "disableProxyToolStripMenuItem";
		this.disableProxyToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.disableProxyToolStripMenuItem.Text = "Proxy";
		this.disableproxyToolStripMenuItem1.Name = "disableproxyToolStripMenuItem1";
		this.disableproxyToolStripMenuItem1.Size = new System.Drawing.Size(150, 22);
		this.disableproxyToolStripMenuItem1.Text = "Disableproxy()";
		this.disableproxyToolStripMenuItem1.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.enableproxyToolStripMenuItem.Name = "enableproxyToolStripMenuItem";
		this.enableproxyToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
		this.enableproxyToolStripMenuItem.Text = "Enableproxy()";
		this.enableproxyToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.sendZipcodeToolStripMenuItem.Name = "sendZipcodeToolStripMenuItem";
		this.sendZipcodeToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.sendZipcodeToolStripMenuItem.Text = "Sendzipcode()";
		this.sendZipcodeToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.randomLineToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.getlinerandomdelfbtxtToolStripMenuItem, this.sendline1ToolStripMenuItem, this.sendline2ToolStripMenuItem });
		this.randomLineToolStripMenuItem.Name = "randomLineToolStripMenuItem";
		this.randomLineToolStripMenuItem.Size = new System.Drawing.Size(231, 22);
		this.randomLineToolStripMenuItem.Text = "Random Line";
		this.getlinerandomdelfbtxtToolStripMenuItem.Name = "getlinerandomdelfbtxtToolStripMenuItem";
		this.getlinerandomdelfbtxtToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.getlinerandomdelfbtxtToolStripMenuItem.Text = "Getlinerandomdel(fb.txt)";
		this.getlinerandomdelfbtxtToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.sendline1ToolStripMenuItem.Name = "sendline1ToolStripMenuItem";
		this.sendline1ToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.sendline1ToolStripMenuItem.Text = "Sendline(1)";
		this.sendline1ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.sendline2ToolStripMenuItem.Name = "sendline2ToolStripMenuItem";
		this.sendline2ToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.sendline2ToolStripMenuItem.Text = "Sendline(2)";
		this.sendline2ToolStripMenuItem.Click += new System.EventHandler(scriptMenuToolStripMenuItem_Click);
		this.txtGetData.Location = new System.Drawing.Point(9, 161);
		this.txtGetData.Name = "txtGetData";
		this.txtGetData.Size = new System.Drawing.Size(375, 20);
		this.txtGetData.TabIndex = 27;
		this.txtGetData.KeyDown += new System.Windows.Forms.KeyEventHandler(txtGetData_KeyDown);
		this.groupBox3.Controls.Add(this.button34);
		this.groupBox3.Controls.Add(this.btnEnableDisableMouse);
		this.groupBox3.Controls.Add(this.textBox7);
		this.groupBox3.Controls.Add(this.label18);
		this.groupBox3.Controls.Add(this.label19);
		this.groupBox3.Controls.Add(this.textBox8);
		this.groupBox3.Controls.Add(this.textBox3);
		this.groupBox3.Controls.Add(this.trackBar1);
		this.groupBox3.Enabled = false;
		this.groupBox3.Location = new System.Drawing.Point(16, 125);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(361, 75);
		this.groupBox3.TabIndex = 15;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Touch Support";
		this.button34.Location = new System.Drawing.Point(233, 16);
		this.button34.Name = "button34";
		this.button34.Size = new System.Drawing.Size(87, 23);
		this.button34.TabIndex = 27;
		this.button34.Text = "Fix Mouse";
		this.button34.UseVisualStyleBackColor = true;
		this.button34.Click += new System.EventHandler(button34_Click);
		this.btnEnableDisableMouse.Location = new System.Drawing.Point(133, 16);
		this.btnEnableDisableMouse.Name = "btnEnableDisableMouse";
		this.btnEnableDisableMouse.Size = new System.Drawing.Size(94, 23);
		this.btnEnableDisableMouse.TabIndex = 7;
		this.btnEnableDisableMouse.Text = "Enable Mouse";
		this.btnEnableDisableMouse.UseVisualStyleBackColor = true;
		this.btnEnableDisableMouse.Click += new System.EventHandler(btnEnableDisableMouse_Click);
		this.textBox7.Location = new System.Drawing.Point(64, 18);
		this.textBox7.Name = "textBox7";
		this.textBox7.ReadOnly = true;
		this.textBox7.Size = new System.Drawing.Size(63, 20);
		this.textBox7.TabIndex = 2;
		this.label18.AutoSize = true;
		this.label18.Location = new System.Drawing.Point(6, 21);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(57, 13);
		this.label18.TabIndex = 1;
		this.label18.Text = "Position X:";
		this.label19.AutoSize = true;
		this.label19.Location = new System.Drawing.Point(6, 48);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(57, 13);
		this.label19.TabIndex = 3;
		this.label19.Text = "Position Y:";
		this.textBox8.Location = new System.Drawing.Point(64, 45);
		this.textBox8.Name = "textBox8";
		this.textBox8.ReadOnly = true;
		this.textBox8.Size = new System.Drawing.Size(63, 20);
		this.textBox8.TabIndex = 4;
		this.textBox3.Location = new System.Drawing.Point(133, 45);
		this.textBox3.Name = "textBox3";
		this.textBox3.ReadOnly = true;
		this.textBox3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox3.Size = new System.Drawing.Size(94, 20);
		this.textBox3.TabIndex = 6;
		this.trackBar1.AutoSize = false;
		this.trackBar1.BackColor = System.Drawing.Color.White;
		this.trackBar1.Location = new System.Drawing.Point(230, 42);
		this.trackBar1.Maximum = 6;
		this.trackBar1.Minimum = 1;
		this.trackBar1.Name = "trackBar1";
		this.trackBar1.Size = new System.Drawing.Size(127, 28);
		this.trackBar1.TabIndex = 18;
		this.trackBar1.Value = 2;
		this.expandScriptBtn.Location = new System.Drawing.Point(16, 24);
		this.expandScriptBtn.Name = "expandScriptBtn";
		this.expandScriptBtn.Size = new System.Drawing.Size(92, 23);
		this.expandScriptBtn.TabIndex = 20;
		this.expandScriptBtn.Text = "Mở rộng";
		this.expandScriptBtn.UseVisualStyleBackColor = true;
		this.expandScriptBtn.Click += new System.EventHandler(expandScriptBtn_click);
		this.btRecord.Location = new System.Drawing.Point(16, 73);
		this.btRecord.Name = "btRecord";
		this.btRecord.Size = new System.Drawing.Size(92, 31);
		this.btRecord.TabIndex = 19;
		this.btRecord.Text = "Record";
		this.btRecord.UseVisualStyleBackColor = true;
		this.btRecord.Click += new System.EventHandler(button30_Click);
		this.tabRRS.Controls.Add(this.button68);
		this.tabRRS.Controls.Add(this.cbNoIPCheck);
		this.tabRRS.Controls.Add(this.lbRRSFile);
		this.tabRRS.Controls.Add(this.lbRRSLoop);
		this.tabRRS.Controls.Add(this.label35);
		this.tabRRS.Controls.Add(this.label34);
		this.tabRRS.Controls.Add(this.button31);
		this.tabRRS.Controls.Add(this.label26);
		this.tabRRS.Controls.Add(this.textBox4);
		this.tabRRS.Controls.Add(this.button29);
		this.tabRRS.Controls.Add(this.button27);
		this.tabRRS.Controls.Add(this.bkreset);
		this.tabRRS.Controls.Add(this.button19);
		this.tabRRS.Controls.Add(this.button17);
		this.tabRRS.Controls.Add(this.button16);
		this.tabRRS.Controls.Add(this.button15);
		this.tabRRS.Controls.Add(this.listViewRRS);
		this.tabRRS.Location = new System.Drawing.Point(4, 22);
		this.tabRRS.Name = "tabRRS";
		this.tabRRS.Padding = new System.Windows.Forms.Padding(3);
		this.tabRRS.Size = new System.Drawing.Size(582, 296);
		this.tabRRS.TabIndex = 3;
		this.tabRRS.Text = "RRS";
		this.tabRRS.UseVisualStyleBackColor = true;
		this.button68.Location = new System.Drawing.Point(501, 226);
		this.button68.Name = "button68";
		this.button68.Size = new System.Drawing.Size(74, 23);
		this.button68.TabIndex = 56;
		this.button68.Text = "Clear cache";
		this.button68.UseVisualStyleBackColor = true;
		this.button68.Click += new System.EventHandler(button68_Click);
		this.cbNoIPCheck.AutoSize = true;
		this.cbNoIPCheck.Checked = true;
		this.cbNoIPCheck.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbNoIPCheck.Location = new System.Drawing.Point(11, 228);
		this.cbNoIPCheck.Name = "cbNoIPCheck";
		this.cbNoIPCheck.Size = new System.Drawing.Size(86, 17);
		this.cbNoIPCheck.TabIndex = 55;
		this.cbNoIPCheck.Text = "No IP check";
		this.cbNoIPCheck.UseVisualStyleBackColor = true;
		this.lbRRSFile.AutoSize = true;
		this.lbRRSFile.Location = new System.Drawing.Point(10, 254);
		this.lbRRSFile.Name = "lbRRSFile";
		this.lbRRSFile.Size = new System.Drawing.Size(0, 13);
		this.lbRRSFile.TabIndex = 54;
		this.lbRRSLoop.AutoSize = true;
		this.lbRRSLoop.ForeColor = System.Drawing.Color.Red;
		this.lbRRSLoop.Location = new System.Drawing.Point(237, 277);
		this.lbRRSLoop.Name = "lbRRSLoop";
		this.lbRRSLoop.Size = new System.Drawing.Size(57, 13);
		this.lbRRSLoop.TabIndex = 52;
		this.lbRRSLoop.Text = "Lượt chạy:";
		this.label35.AutoSize = true;
		this.label35.ForeColor = System.Drawing.Color.ForestGreen;
		this.label35.Location = new System.Drawing.Point(5, 278);
		this.label35.Name = "label35";
		this.label35.Size = new System.Drawing.Size(72, 13);
		this.label35.TabIndex = 19;
		this.label35.Text = "Seleted RRS:";
		this.label34.AutoSize = true;
		this.label34.ForeColor = System.Drawing.SystemColors.Highlight;
		this.label34.Location = new System.Drawing.Point(133, 278);
		this.label34.Name = "label34";
		this.label34.Size = new System.Drawing.Size(60, 13);
		this.label34.TabIndex = 10;
		this.label34.Text = "Total RRS:";
		this.button31.Location = new System.Drawing.Point(393, 225);
		this.button31.Name = "button31";
		this.button31.Size = new System.Drawing.Size(102, 23);
		this.button31.TabIndex = 14;
		this.button31.Text = "Save comment";
		this.button31.UseVisualStyleBackColor = true;
		this.button31.Click += new System.EventHandler(btnSaveComment_Click);
		this.label26.AutoSize = true;
		this.label26.Location = new System.Drawing.Point(128, 229);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(54, 13);
		this.label26.TabIndex = 13;
		this.label26.Text = "Comment:";
		this.label26.Click += new System.EventHandler(label26_Click);
		this.textBox4.Location = new System.Drawing.Point(183, 226);
		this.textBox4.Multiline = true;
		this.textBox4.Name = "textBox4";
		this.textBox4.Size = new System.Drawing.Size(199, 20);
		this.textBox4.TabIndex = 12;
		this.button29.Enabled = false;
		this.button29.Location = new System.Drawing.Point(217, 193);
		this.button29.Name = "button29";
		this.button29.Size = new System.Drawing.Size(125, 27);
		this.button29.TabIndex = 11;
		this.button29.Text = "Save (ReBackup)";
		this.button29.UseVisualStyleBackColor = true;
		this.button29.Click += new System.EventHandler(button29_Click);
		this.button27.Enabled = false;
		this.button27.Location = new System.Drawing.Point(101, 193);
		this.button27.Name = "button27";
		this.button27.Size = new System.Drawing.Size(110, 27);
		this.button27.TabIndex = 10;
		this.button27.Text = "Restore";
		this.button27.UseVisualStyleBackColor = true;
		this.button27.Click += new System.EventHandler(button27_Click);
		this.bkreset.Enabled = false;
		this.bkreset.Location = new System.Drawing.Point(500, 267);
		this.bkreset.Name = "bkreset";
		this.bkreset.Size = new System.Drawing.Size(75, 23);
		this.bkreset.TabIndex = 6;
		this.bkreset.Text = "Reset";
		this.bkreset.UseVisualStyleBackColor = true;
		this.bkreset.Click += new System.EventHandler(bkreset_Click);
		this.button19.Enabled = false;
		this.button19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.button19.Location = new System.Drawing.Point(393, 259);
		this.button19.Name = "button19";
		this.button19.Size = new System.Drawing.Size(103, 31);
		this.button19.TabIndex = 5;
		this.button19.Text = "START";
		this.button19.UseVisualStyleBackColor = true;
		this.button19.Click += new System.EventHandler(button19_Click);
		this.button17.Enabled = false;
		this.button17.Location = new System.Drawing.Point(501, 193);
		this.button17.Name = "button17";
		this.button17.Size = new System.Drawing.Size(74, 27);
		this.button17.TabIndex = 3;
		this.button17.Text = "Remove All";
		this.button17.UseVisualStyleBackColor = true;
		this.button17.Click += new System.EventHandler(button17_Click);
		this.button16.Enabled = false;
		this.button16.Location = new System.Drawing.Point(393, 193);
		this.button16.Name = "button16";
		this.button16.Size = new System.Drawing.Size(102, 27);
		this.button16.TabIndex = 2;
		this.button16.Text = "Remove checked";
		this.button16.UseVisualStyleBackColor = true;
		this.button16.Click += new System.EventHandler(button16_Click);
		this.button15.Enabled = false;
		this.button15.Location = new System.Drawing.Point(6, 192);
		this.button15.Name = "button15";
		this.button15.Size = new System.Drawing.Size(89, 28);
		this.button15.TabIndex = 1;
		this.button15.Text = "Get Backup list";
		this.button15.UseVisualStyleBackColor = true;
		this.button15.Click += new System.EventHandler(button15_Click);
		this.listViewRRS.CheckBoxes = true;
		this.listViewRRS.Columns.AddRange(new System.Windows.Forms.ColumnHeader[8] { this.columnHeader10, this.columnHeader7, this.columnHeader11, this.columnHeader12, this.columnHeader8, this.columnHeader9, this.columnHeader15, this.columnHeader16 });
		this.listViewRRS.FullRowSelect = true;
		this.listViewRRS.GridLines = true;
		this.listViewRRS.HideSelection = false;
		this.listViewRRS.Location = new System.Drawing.Point(6, 6);
		this.listViewRRS.Name = "listViewRRS";
		this.listViewRRS.Size = new System.Drawing.Size(569, 181);
		this.listViewRRS.TabIndex = 0;
		this.listViewRRS.UseCompatibleStateImageBehavior = false;
		this.listViewRRS.View = System.Windows.Forms.View.Details;
		this.listViewRRS.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(listView4_ColumnClick);
		this.listViewRRS.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(listView4_DrawColumnHeader);
		this.listViewRRS.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(listView4_DrawItem);
		this.listViewRRS.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(listView4_DrawSubItem);
		this.listViewRRS.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(listView4_ItemChecked);
		this.listViewRRS.SelectedIndexChanged += new System.EventHandler(listView4_SelectedIndexChanged);
		this.listViewRRS.KeyDown += new System.Windows.Forms.KeyEventHandler(listView4_KeyDown);
		this.columnHeader10.Text = "";
		this.columnHeader10.Width = 23;
		this.columnHeader7.Text = "Ngày tạo";
		this.columnHeader7.Width = 85;
		this.columnHeader11.Text = "Ngày điều chỉnh";
		this.columnHeader11.Width = 110;
		this.columnHeader12.Text = "S.Lần";
		this.columnHeader12.Width = 30;
		this.columnHeader8.Text = "D.sách ứng dụng";
		this.columnHeader8.Width = 100;
		this.columnHeader9.Text = "Comment";
		this.columnHeader9.Width = 130;
		this.columnHeader15.Text = "Country";
		this.columnHeader15.Width = 50;
		this.columnHeader16.Text = "File Name";
		this.columnHeader16.Width = 0;
		this.button56.Location = new System.Drawing.Point(110, 227);
		this.button56.Name = "button56";
		this.button56.Size = new System.Drawing.Size(44, 23);
		this.button56.TabIndex = 53;
		this.button56.Text = "Del";
		this.button56.UseVisualStyleBackColor = true;
		this.button56.Click += new System.EventHandler(button56_Click);
		this.cbRRSScriptRieng.DisplayMember = "SSH";
		this.cbRRSScriptRieng.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbRRSScriptRieng.FormattingEnabled = true;
		this.cbRRSScriptRieng.Items.AddRange(new object[351]
		{
			"Random", "Script 1", "Script 2", "Script 3", "Script 4", "Script 5", "Script 6", "Script 7", "Script 8", "Script 9",
			"Script 10", "Script 11", "Script 12", "Script 13", "Script 14", "Script 15", "Script 16", "Script 17", "Script 18", "Script 19",
			"Script 20", "Script 21", "Script 22", "Script 23", "Script 24", "Script 25", "Script 26", "Script 27", "Script 28", "Script 29",
			"Script 30", "Script 31", "Script 32", "Script 33", "Script 34", "Script 35", "Script 36", "Script 37", "Script 38", "Script 39",
			"Script 40", "Script 41", "Script 42", "Script 43", "Script 44", "Script 45", "Script 46", "Script 47", "Script 48", "Script 49",
			"Script 50", "Script 51", "Script 52", "Script 53", "Script 54", "Script 55", "Script 56", "Script 57", "Script 58", "Script 59",
			"Script 60", "Script 61", "Script 62", "Script 63", "Script 64", "Script 65", "Script 66", "Script 67", "Script 68", "Script 69",
			"Script 70", "Script 71", "Script 72", "Script 73", "Script 74", "Script 75", "Script 76", "Script 77", "Script 78", "Script 79",
			"Script 80", "Script 81", "Script 82", "Script 83", "Script 84", "Script 85", "Script 86", "Script 87", "Script 88", "Script 89",
			"Script 90", "Script 91", "Script 92", "Script 93", "Script 94", "Script 95", "Script 96", "Script 97", "Script 98", "Script 99",
			"Script 100", "Script 101", "Script 102", "Script 103", "Script 104", "Script 105", "Script 106", "Script 107", "Script 108", "Script 109",
			"Script 110", "Script 111", "Script 112", "Script 113", "Script 114", "Script 115", "Script 116", "Script 117", "Script 118", "Script 119",
			"Script 120", "Script 121", "Script 122", "Script 123", "Script 124", "Script 125", "Script 126", "Script 127", "Script 128", "Script 129",
			"Script 130", "Script 131", "Script 132", "Script 133", "Script 134", "Script 135", "Script 136", "Script 137", "Script 138", "Script 139",
			"Script 140", "Script 141", "Script 142", "Script 143", "Script 144", "Script 145", "Script 146", "Script 147", "Script 148", "Script 149",
			"Script 150", "Script 151", "Script 152", "Script 153", "Script 154", "Script 155", "Script 156", "Script 157", "Script 158", "Script 159",
			"Script 160", "Script 161", "Script 162", "Script 163", "Script 164", "Script 165", "Script 166", "Script 167", "Script 168", "Script 169",
			"Script 170", "Script 171", "Script 172", "Script 173", "Script 174", "Script 175", "Script 176", "Script 177", "Script 178", "Script 179",
			"Script 180", "Script 181", "Script 182", "Script 183", "Script 184", "Script 185", "Script 186", "Script 187", "Script 188", "Script 189",
			"Script 190", "Script 191", "Script 192", "Script 193", "Script 194", "Script 195", "Script 196", "Script 197", "Script 198", "Script 199",
			"Script 200", "Script 201", "Script 202", "Script 203", "Script 204", "Script 205", "Script 206", "Script 207", "Script 208", "Script 209",
			"Script 210", "Script 211", "Script 212", "Script 213", "Script 214", "Script 215", "Script 216", "Script 217", "Script 218", "Script 219",
			"Script 220", "Script 221", "Script 222", "Script 223", "Script 224", "Script 225", "Script 226", "Script 227", "Script 228", "Script 229",
			"Script 230", "Script 231", "Script 232", "Script 233", "Script 234", "Script 235", "Script 236", "Script 237", "Script 238", "Script 239",
			"Script 240", "Script 241", "Script 242", "Script 243", "Script 244", "Script 245", "Script 246", "Script 247", "Script 248", "Script 249",
			"Script 250", "Script 251", "Script 252", "Script 253", "Script 254", "Script 255", "Script 256", "Script 257", "Script 258", "Script 259",
			"Script 260", "Script 261", "Script 262", "Script 263", "Script 264", "Script 265", "Script 266", "Script 267", "Script 268", "Script 269",
			"Script 270", "Script 271", "Script 272", "Script 273", "Script 274", "Script 275", "Script 276", "Script 277", "Script 278", "Script 279",
			"Script 280", "Script 281", "Script 282", "Script 283", "Script 284", "Script 285", "Script 286", "Script 287", "Script 288", "Script 289",
			"Script 290", "Script 291", "Script 292", "Script 293", "Script 294", "Script 295", "Script 296", "Script 297", "Script 298", "Script 299",
			"Script 300", "Script 301", "Script 302", "Script 303", "Script 304", "Script 305", "Script 306", "Script 307", "Script 308", "Script 309",
			"Script 310", "Script 311", "Script 312", "Script 313", "Script 314", "Script 315", "Script 316", "Script 317", "Script 318", "Script 319",
			"Script 320", "Script 321", "Script 322", "Script 323", "Script 324", "Script 325", "Script 326", "Script 327", "Script 328", "Script 329",
			"Script 330", "Script 331", "Script 332", "Script 333", "Script 334", "Script 335", "Script 336", "Script 337", "Script 338", "Script 339",
			"Script 340", "Script 341", "Script 342", "Script 343", "Script 344", "Script 345", "Script 346", "Script 347", "Script 348", "Script 349",
			"Script 350"
		});
		this.cbRRSScriptRieng.Location = new System.Drawing.Point(16, 229);
		this.cbRRSScriptRieng.Name = "cbRRSScriptRieng";
		this.cbRRSScriptRieng.Size = new System.Drawing.Size(75, 21);
		this.cbRRSScriptRieng.TabIndex = 26;
		this.button66.Enabled = false;
		this.button66.Location = new System.Drawing.Point(195, 258);
		this.button66.Name = "button66";
		this.button66.Size = new System.Drawing.Size(106, 27);
		this.button66.TabIndex = 39;
		this.button66.Text = "Remove Unselect";
		this.button66.UseVisualStyleBackColor = true;
		this.button66.Click += new System.EventHandler(button66_Click_2);
		this.combProxytoolAfterRRS.DisplayMember = "SSH";
		this.combProxytoolAfterRRS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combProxytoolAfterRRS.FormattingEnabled = true;
		this.combProxytoolAfterRRS.Items.AddRange(new object[11]
		{
			"SSH", "SSHServerNew", "Luminati", "Microleaves", "Proxy HTTPS", "Proxy SOCKS", "Proxy SOCKS 2", "Tinsoftsv", "Shadowrocket", "Custom",
			"Direct"
		});
		this.combProxytoolAfterRRS.Location = new System.Drawing.Point(122, 167);
		this.combProxytoolAfterRRS.Name = "combProxytoolAfterRRS";
		this.combProxytoolAfterRRS.Size = new System.Drawing.Size(86, 21);
		this.combProxytoolAfterRRS.TabIndex = 27;
		this.combProxytoolAfterRRS.SelectedIndexChanged += new System.EventHandler(combProxytoolAfterRRS_SelectedIndexChanged);
		this.button65.Location = new System.Drawing.Point(453, 274);
		this.button65.Name = "button65";
		this.button65.Size = new System.Drawing.Size(101, 24);
		this.button65.TabIndex = 55;
		this.button65.Text = "Auto Select RRS";
		this.button65.UseVisualStyleBackColor = true;
		this.button65.Click += new System.EventHandler(button65_Click_1);
		this.label137.AutoSize = true;
		this.label137.Location = new System.Drawing.Point(551, 170);
		this.label137.Name = "label137";
		this.label137.Size = new System.Drawing.Size(24, 13);
		this.label137.TabIndex = 51;
		this.label137.Text = "lượt";
		this.numRRSLoop.Location = new System.Drawing.Point(499, 168);
		this.numRRSLoop.Maximum = new decimal(new int[4] { 300, 0, 0, 0 });
		this.numRRSLoop.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numRRSLoop.Name = "numRRSLoop";
		this.numRRSLoop.Size = new System.Drawing.Size(51, 20);
		this.numRRSLoop.TabIndex = 50;
		this.numRRSLoop.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numRRSLoop.ValueChanged += new System.EventHandler(numRRSLoop_ValueChanged);
		this.label135.AutoSize = true;
		this.label135.Location = new System.Drawing.Point(413, 170);
		this.label135.Name = "label135";
		this.label135.Size = new System.Drawing.Size(83, 13);
		this.label135.TabIndex = 49;
		this.label135.Text = "RRS quay vòng";
		this.button36.Enabled = false;
		this.button36.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button36.Location = new System.Drawing.Point(495, 304);
		this.button36.Name = "button36";
		this.button36.Size = new System.Drawing.Size(59, 23);
		this.button36.TabIndex = 48;
		this.button36.Text = "Import";
		this.button36.UseVisualStyleBackColor = true;
		this.button36.Click += new System.EventHandler(button36_Click);
		this.button35.Enabled = false;
		this.button35.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button35.Location = new System.Drawing.Point(432, 304);
		this.button35.Name = "button35";
		this.button35.Size = new System.Drawing.Size(59, 23);
		this.button35.TabIndex = 47;
		this.button35.Text = "Export";
		this.button35.UseVisualStyleBackColor = true;
		this.button35.Click += new System.EventHandler(button35_Click);
		this.cbRRSLoop.AutoSize = true;
		this.cbRRSLoop.Location = new System.Drawing.Point(223, 191);
		this.cbRRSLoop.Name = "cbRRSLoop";
		this.cbRRSLoop.Size = new System.Drawing.Size(104, 17);
		this.cbRRSLoop.TabIndex = 44;
		this.cbRRSLoop.Text = "All RRS Looping";
		this.cbRRSLoop.UseVisualStyleBackColor = true;
		this.cbRRSLoop.CheckedChanged += new System.EventHandler(cbRRSLoop_CheckedChanged);
		this.cbRandomRRS.AutoSize = true;
		this.cbRandomRRS.Location = new System.Drawing.Point(223, 169);
		this.cbRandomRRS.Name = "cbRandomRRS";
		this.cbRandomRRS.Size = new System.Drawing.Size(92, 17);
		this.cbRandomRRS.TabIndex = 43;
		this.cbRandomRRS.Text = "Random RRS";
		this.cbRandomRRS.UseVisualStyleBackColor = true;
		this.cbRandomRRS.CheckedChanged += new System.EventHandler(cbRandomRRS_CheckedChanged);
		this.cbRRSThenLead.AutoSize = true;
		this.cbRRSThenLead.Location = new System.Drawing.Point(3, 169);
		this.cbRRSThenLead.Name = "cbRRSThenLead";
		this.cbRRSThenLead.Size = new System.Drawing.Size(119, 17);
		this.cbRRSThenLead.TabIndex = 41;
		this.cbRRSThenLead.Text = "Lead khi RRS xong";
		this.cbRRSThenLead.UseVisualStyleBackColor = true;
		this.cbRRSThenLead.CheckedChanged += new System.EventHandler(cbRRSThenLead_CheckedChanged);
		this.cbCheckCountryRRS.AutoSize = true;
		this.cbCheckCountryRRS.Location = new System.Drawing.Point(3, 191);
		this.cbCheckCountryRRS.Margin = new System.Windows.Forms.Padding(2);
		this.cbCheckCountryRRS.Name = "cbCheckCountryRRS";
		this.cbCheckCountryRRS.Size = new System.Drawing.Size(121, 17);
		this.cbCheckCountryRRS.TabIndex = 40;
		this.cbCheckCountryRRS.Text = "Check country RRS";
		this.cbCheckCountryRRS.UseVisualStyleBackColor = true;
		this.cbCheckCountryRRS.CheckedChanged += new System.EventHandler(cbRRSUsingSSH_CheckedChanged);
		this.cbRRSRandomScript.AutoSize = true;
		this.cbRRSRandomScript.Location = new System.Drawing.Point(333, 191);
		this.cbRRSRandomScript.Name = "cbRRSRandomScript";
		this.cbRRSRandomScript.Size = new System.Drawing.Size(79, 17);
		this.cbRRSRandomScript.TabIndex = 17;
		this.cbRRSRandomScript.Text = "Script riêng";
		this.cbRRSRandomScript.UseVisualStyleBackColor = true;
		this.cbRRSRandomScript.CheckedChanged += new System.EventHandler(cbRRSRandomScript_CheckedChanged);
		this.cbUseScriptRRS.AutoSize = true;
		this.cbUseScriptRRS.Checked = true;
		this.cbUseScriptRRS.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbUseScriptRRS.Location = new System.Drawing.Point(333, 169);
		this.cbUseScriptRRS.Name = "cbUseScriptRRS";
		this.cbUseScriptRRS.Size = new System.Drawing.Size(75, 17);
		this.cbUseScriptRRS.TabIndex = 15;
		this.cbUseScriptRRS.Text = "Use Script";
		this.cbUseScriptRRS.UseVisualStyleBackColor = true;
		this.cbUseScriptRRS.CheckedChanged += new System.EventHandler(cbUseScriptRRS_CheckedChanged);
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(551, 192);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(12, 13);
		this.label9.TabIndex = 9;
		this.label9.Text = "s";
		this.numRRSTimeWait.Location = new System.Drawing.Point(499, 190);
		this.numRRSTimeWait.Maximum = new decimal(new int[4] { 300, 0, 0, 0 });
		this.numRRSTimeWait.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numRRSTimeWait.Name = "numRRSTimeWait";
		this.numRRSTimeWait.Size = new System.Drawing.Size(51, 20);
		this.numRRSTimeWait.TabIndex = 8;
		this.numRRSTimeWait.Value = new decimal(new int[4] { 30, 0, 0, 0 });
		this.numRRSTimeWait.ValueChanged += new System.EventHandler(numRRSTimeWait_ValueChanged);
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(427, 192);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(69, 13);
		this.label8.TabIndex = 7;
		this.label8.Text = "Waiting Time";
		this.tabControl2.Controls.Add(this.tabPage3);
		this.tabControl2.Controls.Add(this.tabPage4);
		this.tabControl2.Controls.Add(this.tabPage9);
		this.tabControl2.Controls.Add(this.tabPage2);
		this.tabControl2.Controls.Add(this.tabPage11);
		this.tabControl2.Controls.Add(this.tabPage7);
		this.tabControl2.Controls.Add(this.tabPage12);
		this.tabControl2.Location = new System.Drawing.Point(2, 2);
		this.tabControl2.Name = "tabControl2";
		this.tabControl2.SelectedIndex = 0;
		this.tabControl2.Size = new System.Drawing.Size(578, 347);
		this.tabControl2.TabIndex = 0;
		this.tabControl2.Visible = false;
		this.tabPage3.Controls.Add(this.cbRefreshSSH);
		this.tabPage3.Controls.Add(this.ss_dead);
		this.tabPage3.Controls.Add(this.ssh_used);
		this.tabPage3.Controls.Add(this.ssh_live);
		this.tabPage3.Controls.Add(this.ssh_uncheck);
		this.tabPage3.Controls.Add(this.labeltotalssh);
		this.tabPage3.Controls.Add(this.button25);
		this.tabPage3.Controls.Add(this.button24);
		this.tabPage3.Controls.Add(this.button22);
		this.tabPage3.Controls.Add(this.button8);
		this.tabPage3.Controls.Add(this.button14);
		this.tabPage3.Controls.Add(this.importfromfile);
		this.tabPage3.Controls.Add(this.listView2);
		this.tabPage3.Location = new System.Drawing.Point(4, 22);
		this.tabPage3.Name = "tabPage3";
		this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage3.Size = new System.Drawing.Size(570, 321);
		this.tabPage3.TabIndex = 0;
		this.tabPage3.Text = "SSH";
		this.tabPage3.UseVisualStyleBackColor = true;
		this.cbRefreshSSH.AutoSize = true;
		this.cbRefreshSSH.Location = new System.Drawing.Point(411, 235);
		this.cbRefreshSSH.Name = "cbRefreshSSH";
		this.cbRefreshSSH.Size = new System.Drawing.Size(152, 17);
		this.cbRefreshSSH.TabIndex = 29;
		this.cbRefreshSSH.Text = "Refresh SSH nếu hết SSH";
		this.cbRefreshSSH.UseVisualStyleBackColor = true;
		this.cbRefreshSSH.CheckedChanged += new System.EventHandler(cbRefreshSSH_CheckedChanged);
		this.ss_dead.AutoSize = true;
		this.ss_dead.ForeColor = System.Drawing.Color.Red;
		this.ss_dead.Location = new System.Drawing.Point(434, 282);
		this.ss_dead.Name = "ss_dead";
		this.ss_dead.Size = new System.Drawing.Size(36, 13);
		this.ss_dead.TabIndex = 21;
		this.ss_dead.Text = "Dead:";
		this.ssh_used.AutoSize = true;
		this.ssh_used.ForeColor = System.Drawing.SystemColors.Highlight;
		this.ssh_used.Location = new System.Drawing.Point(348, 282);
		this.ssh_used.Name = "ssh_used";
		this.ssh_used.Size = new System.Drawing.Size(35, 13);
		this.ssh_used.TabIndex = 20;
		this.ssh_used.Text = "Used:";
		this.ssh_live.AutoSize = true;
		this.ssh_live.ForeColor = System.Drawing.Color.FromArgb(0, 192, 0);
		this.ssh_live.Location = new System.Drawing.Point(254, 282);
		this.ssh_live.Name = "ssh_live";
		this.ssh_live.Size = new System.Drawing.Size(30, 13);
		this.ssh_live.TabIndex = 19;
		this.ssh_live.Text = "Live:";
		this.ssh_uncheck.AutoSize = true;
		this.ssh_uncheck.ForeColor = System.Drawing.Color.Gray;
		this.ssh_uncheck.Location = new System.Drawing.Point(142, 282);
		this.ssh_uncheck.Name = "ssh_uncheck";
		this.ssh_uncheck.Size = new System.Drawing.Size(54, 13);
		this.ssh_uncheck.TabIndex = 18;
		this.ssh_uncheck.Text = "Uncheck:";
		this.labeltotalssh.AutoSize = true;
		this.labeltotalssh.Location = new System.Drawing.Point(21, 282);
		this.labeltotalssh.Name = "labeltotalssh";
		this.labeltotalssh.Size = new System.Drawing.Size(59, 13);
		this.labeltotalssh.TabIndex = 15;
		this.labeltotalssh.Text = "Total SSH:";
		this.button25.Location = new System.Drawing.Point(265, 231);
		this.button25.Name = "button25";
		this.button25.Size = new System.Drawing.Size(109, 23);
		this.button25.TabIndex = 14;
		this.button25.Text = "Export To File";
		this.button25.UseVisualStyleBackColor = true;
		this.button25.Click += new System.EventHandler(button25_Click);
		this.button24.Location = new System.Drawing.Point(468, 115);
		this.button24.Name = "button24";
		this.button24.Size = new System.Drawing.Size(75, 44);
		this.button24.TabIndex = 13;
		this.button24.Text = "Refresh";
		this.button24.UseVisualStyleBackColor = true;
		this.button24.Click += new System.EventHandler(button24_Click);
		this.button22.Location = new System.Drawing.Point(468, 60);
		this.button22.Name = "button22";
		this.button22.Size = new System.Drawing.Size(75, 42);
		this.button22.TabIndex = 11;
		this.button22.Text = "Delete All";
		this.button22.UseVisualStyleBackColor = true;
		this.button22.Click += new System.EventHandler(button22_Click);
		this.button8.Location = new System.Drawing.Point(468, 6);
		this.button8.Name = "button8";
		this.button8.Size = new System.Drawing.Size(75, 42);
		this.button8.TabIndex = 10;
		this.button8.Text = "Delete";
		this.button8.UseVisualStyleBackColor = true;
		this.button8.Click += new System.EventHandler(button8_Click);
		this.button14.Location = new System.Drawing.Point(131, 231);
		this.button14.Name = "button14";
		this.button14.Size = new System.Drawing.Size(115, 23);
		this.button14.TabIndex = 5;
		this.button14.Text = "Import from Clipboard";
		this.button14.UseVisualStyleBackColor = true;
		this.button14.Click += new System.EventHandler(button14_Click);
		this.importfromfile.Location = new System.Drawing.Point(10, 231);
		this.importfromfile.Name = "importfromfile";
		this.importfromfile.Size = new System.Drawing.Size(99, 23);
		this.importfromfile.TabIndex = 1;
		this.importfromfile.Text = "Import from File";
		this.importfromfile.UseVisualStyleBackColor = true;
		this.importfromfile.Click += new System.EventHandler(importfromfile_Click);
		this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[4] { this.columnHeader1, this.columnHeader2, this.columnHeader3, this.columnHeader4 });
		this.listView2.ForeColor = System.Drawing.SystemColors.WindowText;
		this.listView2.GridLines = true;
		this.listView2.HideSelection = false;
		this.listView2.Location = new System.Drawing.Point(11, 6);
		this.listView2.Name = "listView2";
		this.listView2.Size = new System.Drawing.Size(428, 206);
		this.listView2.TabIndex = 0;
		this.listView2.UseCompatibleStateImageBehavior = false;
		this.listView2.View = System.Windows.Forms.View.Details;
		this.listView2.KeyDown += new System.Windows.Forms.KeyEventHandler(listView2_KeyDown);
		this.listView2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(listView2_KeyPress);
		this.columnHeader1.Text = "IP";
		this.columnHeader1.Width = 121;
		this.columnHeader2.Text = "username";
		this.columnHeader2.Width = 80;
		this.columnHeader3.Text = "password";
		this.columnHeader3.Width = 97;
		this.columnHeader4.Text = "Country";
		this.columnHeader4.Width = 134;
		this.tabPage4.Controls.Add(this.btnRenewVip);
		this.tabPage4.Controls.Add(this.sameVip);
		this.tabPage4.Controls.Add(this.btCheckVip);
		this.tabPage4.Controls.Add(this.groupBox2);
		this.tabPage4.Controls.Add(this.vipdelete);
		this.tabPage4.Controls.Add(this.listViewVip72);
		this.tabPage4.Location = new System.Drawing.Point(4, 22);
		this.tabPage4.Name = "tabPage4";
		this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage4.Size = new System.Drawing.Size(570, 321);
		this.tabPage4.TabIndex = 1;
		this.tabPage4.Text = "VIP72";
		this.tabPage4.UseVisualStyleBackColor = true;
		this.btnRenewVip.Location = new System.Drawing.Point(198, 281);
		this.btnRenewVip.Name = "btnRenewVip";
		this.btnRenewVip.Size = new System.Drawing.Size(101, 23);
		this.btnRenewVip.TabIndex = 14;
		this.btnRenewVip.Text = "Renew";
		this.btnRenewVip.UseVisualStyleBackColor = true;
		this.btnRenewVip.Click += new System.EventHandler(btnRenewVip_Click);
		this.sameVip.AutoSize = true;
		this.sameVip.Checked = true;
		this.sameVip.CheckState = System.Windows.Forms.CheckState.Checked;
		this.sameVip.Location = new System.Drawing.Point(305, 258);
		this.sameVip.Name = "sameVip";
		this.sameVip.Size = new System.Drawing.Size(176, 17);
		this.sameVip.TabIndex = 13;
		this.sameVip.Text = "Sử dụng chung Vip72 với nhau.";
		this.sameVip.UseVisualStyleBackColor = true;
		this.sameVip.CheckedChanged += new System.EventHandler(sameVip_CheckedChanged);
		this.btCheckVip.Location = new System.Drawing.Point(102, 281);
		this.btCheckVip.Name = "btCheckVip";
		this.btCheckVip.Size = new System.Drawing.Size(90, 23);
		this.btCheckVip.TabIndex = 12;
		this.btCheckVip.Text = "Check Account";
		this.btCheckVip.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.label1);
		this.groupBox2.Controls.Add(this.vipToken);
		this.groupBox2.Controls.Add(this.vippassword);
		this.groupBox2.Controls.Add(this.vipid);
		this.groupBox2.Controls.Add(this.label10);
		this.groupBox2.Controls.Add(this.label7);
		this.groupBox2.Controls.Add(this.vipadd);
		this.groupBox2.Location = new System.Drawing.Point(305, 20);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(250, 158);
		this.groupBox2.TabIndex = 11;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Add account";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(7, 80);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(41, 13);
		this.label1.TabIndex = 7;
		this.label1.Text = "Token:";
		this.vipToken.Location = new System.Drawing.Point(65, 73);
		this.vipToken.Name = "vipToken";
		this.vipToken.Size = new System.Drawing.Size(174, 20);
		this.vipToken.TabIndex = 6;
		this.vippassword.Location = new System.Drawing.Point(65, 47);
		this.vippassword.Name = "vippassword";
		this.vippassword.Size = new System.Drawing.Size(174, 20);
		this.vippassword.TabIndex = 5;
		this.vipid.Location = new System.Drawing.Point(65, 19);
		this.vipid.Multiline = true;
		this.vipid.Name = "vipid";
		this.vipid.Size = new System.Drawing.Size(174, 22);
		this.vipid.TabIndex = 4;
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(7, 54);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(53, 13);
		this.label10.TabIndex = 3;
		this.label10.Text = "Password";
		this.label10.Click += new System.EventHandler(label10_Click);
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(6, 28);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(18, 13);
		this.label7.TabIndex = 2;
		this.label7.Text = "ID";
		this.vipadd.Location = new System.Drawing.Point(66, 114);
		this.vipadd.Name = "vipadd";
		this.vipadd.Size = new System.Drawing.Size(91, 23);
		this.vipadd.TabIndex = 1;
		this.vipadd.Text = "Add Account";
		this.vipadd.UseVisualStyleBackColor = true;
		this.vipadd.Click += new System.EventHandler(btnAddVipAcc_Click);
		this.vipdelete.Location = new System.Drawing.Point(7, 281);
		this.vipdelete.Name = "vipdelete";
		this.vipdelete.Size = new System.Drawing.Size(89, 23);
		this.vipdelete.TabIndex = 2;
		this.vipdelete.Text = "Delete Account";
		this.vipdelete.UseVisualStyleBackColor = true;
		this.vipdelete.Click += new System.EventHandler(vipdelete_Click);
		this.listViewVip72.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this.colVipUsername, this.colVipPass, this.colVipToken });
		this.listViewVip72.HideSelection = false;
		this.listViewVip72.Location = new System.Drawing.Point(8, 20);
		this.listViewVip72.Name = "listViewVip72";
		this.listViewVip72.Size = new System.Drawing.Size(291, 255);
		this.listViewVip72.TabIndex = 0;
		this.listViewVip72.UseCompatibleStateImageBehavior = false;
		this.listViewVip72.View = System.Windows.Forms.View.Details;
		this.listViewVip72.KeyDown += new System.Windows.Forms.KeyEventHandler(listView3_KeyDown);
		this.colVipToken.Text = "Token";
		this.colVipToken.Width = 115;
		this.tabPage9.Controls.Add(this.button32);
		this.tabPage9.Controls.Add(this.listMicroleaves);
		this.tabPage9.Controls.Add(this.btAddMicro);
		this.tabPage9.Controls.Add(this.btDelMicro);
		this.tabPage9.Controls.Add(this.btGetGeoMicro);
		this.tabPage9.Controls.Add(this.dataMicro);
		this.tabPage9.Controls.Add(this.btConnectMicro);
		this.tabPage9.Controls.Add(this.txtMicroToken);
		this.tabPage9.Controls.Add(this.label24);
		this.tabPage9.Controls.Add(this.txtMicroMember);
		this.tabPage9.Controls.Add(this.label13);
		this.tabPage9.Location = new System.Drawing.Point(4, 22);
		this.tabPage9.Name = "tabPage9";
		this.tabPage9.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage9.Size = new System.Drawing.Size(570, 321);
		this.tabPage9.TabIndex = 2;
		this.tabPage9.Text = "Microleaves";
		this.tabPage9.UseVisualStyleBackColor = true;
		this.button32.Location = new System.Drawing.Point(495, 288);
		this.button32.Name = "button32";
		this.button32.Size = new System.Drawing.Size(67, 23);
		this.button32.TabIndex = 14;
		this.button32.Text = "Delete All";
		this.button32.UseVisualStyleBackColor = true;
		this.button32.Click += new System.EventHandler(button32_Click_1);
		this.listMicroleaves.FormattingEnabled = true;
		this.listMicroleaves.Location = new System.Drawing.Point(399, 61);
		this.listMicroleaves.Name = "listMicroleaves";
		this.listMicroleaves.Size = new System.Drawing.Size(163, 225);
		this.listMicroleaves.TabIndex = 13;
		this.listMicroleaves.SelectedIndexChanged += new System.EventHandler(listMicroleaves_SelectedIndexChanged);
		this.btAddMicro.Location = new System.Drawing.Point(495, 4);
		this.btAddMicro.Name = "btAddMicro";
		this.btAddMicro.Size = new System.Drawing.Size(60, 23);
		this.btAddMicro.TabIndex = 12;
		this.btAddMicro.Text = "Add";
		this.btAddMicro.UseVisualStyleBackColor = true;
		this.btAddMicro.Click += new System.EventHandler(button33_Click);
		this.btDelMicro.Location = new System.Drawing.Point(399, 288);
		this.btDelMicro.Name = "btDelMicro";
		this.btDelMicro.Size = new System.Drawing.Size(90, 23);
		this.btDelMicro.TabIndex = 11;
		this.btDelMicro.Text = "Delete";
		this.btDelMicro.UseVisualStyleBackColor = true;
		this.btDelMicro.Click += new System.EventHandler(button32_Click);
		this.btGetGeoMicro.Location = new System.Drawing.Point(468, 32);
		this.btGetGeoMicro.Name = "btGetGeoMicro";
		this.btGetGeoMicro.Size = new System.Drawing.Size(94, 23);
		this.btGetGeoMicro.TabIndex = 9;
		this.btGetGeoMicro.Text = "Get geo";
		this.btGetGeoMicro.UseVisualStyleBackColor = true;
		this.btGetGeoMicro.Click += new System.EventHandler(button28_Click);
		this.dataMicro.AllowUserToAddRows = false;
		this.dataMicro.AllowUserToDeleteRows = false;
		this.dataMicro.AllowUserToResizeColumns = false;
		this.dataMicro.AllowUserToResizeRows = false;
		this.dataMicro.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this.dataMicro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataMicro.Columns.AddRange(this.microIPSocks, this.microPort, this.microCountry, this.colMem);
		this.dataMicro.Location = new System.Drawing.Point(6, 32);
		this.dataMicro.Name = "dataMicro";
		this.dataMicro.RowHeadersVisible = false;
		this.dataMicro.Size = new System.Drawing.Size(387, 279);
		this.dataMicro.TabIndex = 8;
		this.microIPSocks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.microIPSocks.HeaderText = "IP Sock";
		this.microIPSocks.Name = "microIPSocks";
		this.microIPSocks.Width = 150;
		this.microPort.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.microPort.HeaderText = "Port";
		this.microPort.Name = "microPort";
		this.microPort.Width = 80;
		this.microCountry.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.microCountry.HeaderText = "Country";
		this.microCountry.Name = "microCountry";
		this.microCountry.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.microCountry.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.colMem.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.colMem.HeaderText = "Member";
		this.colMem.Name = "colMem";
		this.colMem.Width = 70;
		this.btConnectMicro.Location = new System.Drawing.Point(399, 32);
		this.btConnectMicro.Name = "btConnectMicro";
		this.btConnectMicro.Size = new System.Drawing.Size(69, 23);
		this.btConnectMicro.TabIndex = 7;
		this.btConnectMicro.Text = "Connect";
		this.btConnectMicro.UseVisualStyleBackColor = true;
		this.btConnectMicro.Click += new System.EventHandler(button26_Click);
		this.txtMicroToken.Location = new System.Drawing.Point(178, 6);
		this.txtMicroToken.Multiline = true;
		this.txtMicroToken.Name = "txtMicroToken";
		this.txtMicroToken.Size = new System.Drawing.Size(311, 20);
		this.txtMicroToken.TabIndex = 3;
		this.label24.AutoSize = true;
		this.label24.Location = new System.Drawing.Point(138, 9);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(38, 13);
		this.label24.TabIndex = 2;
		this.label24.Text = "Token";
		this.txtMicroMember.Location = new System.Drawing.Point(53, 6);
		this.txtMicroMember.Name = "txtMicroMember";
		this.txtMicroMember.Size = new System.Drawing.Size(79, 20);
		this.txtMicroMember.TabIndex = 1;
		this.label13.AutoSize = true;
		this.label13.Location = new System.Drawing.Point(6, 9);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(45, 13);
		this.label13.TabIndex = 0;
		this.label13.Text = "Member";
		this.tabPage2.Controls.Add(this.label74);
		this.tabPage2.Controls.Add(this.cbisSock5);
		this.tabPage2.Controls.Add(this.cbProxyChangeTT);
		this.tabPage2.Controls.Add(this.label144);
		this.tabPage2.Controls.Add(this.numAddminMicro2);
		this.tabPage2.Controls.Add(this.label143);
		this.tabPage2.Controls.Add(this.numAddminMicro);
		this.tabPage2.Controls.Add(this.cbAdvancedMicro);
		this.tabPage2.Controls.Add(this.cbAutoDelProxy);
		this.tabPage2.Controls.Add(this.label142);
		this.tabPage2.Controls.Add(this.txtSockProxy);
		this.tabPage2.Controls.Add(this.txtSockProxy2);
		this.tabPage2.Location = new System.Drawing.Point(4, 22);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage2.Size = new System.Drawing.Size(570, 321);
		this.tabPage2.TabIndex = 3;
		this.tabPage2.Text = "Manual Proxy";
		this.tabPage2.UseVisualStyleBackColor = true;
		this.label74.AutoSize = true;
		this.label74.Location = new System.Drawing.Point(296, 10);
		this.label74.Name = "label74";
		this.label74.Size = new System.Drawing.Size(93, 13);
		this.label74.TabIndex = 32;
		this.label74.Text = "SOCK Proxy List 2";
		this.cbisSock5.AutoSize = true;
		this.cbisSock5.Checked = true;
		this.cbisSock5.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbisSock5.Location = new System.Drawing.Point(341, 289);
		this.cbisSock5.Name = "cbisSock5";
		this.cbisSock5.Size = new System.Drawing.Size(57, 17);
		this.cbisSock5.TabIndex = 30;
		this.cbisSock5.Text = "Sock5";
		this.cbisSock5.UseVisualStyleBackColor = true;
		this.cbisSock5.CheckedChanged += new System.EventHandler(cbisSock5_CheckedChanged);
		this.cbProxyChangeTT.AutoSize = true;
		this.cbProxyChangeTT.Location = new System.Drawing.Point(196, 289);
		this.cbProxyChangeTT.Name = "cbProxyChangeTT";
		this.cbProxyChangeTT.Size = new System.Drawing.Size(117, 17);
		this.cbProxyChangeTT.TabIndex = 29;
		this.cbProxyChangeTT.Text = "Change theo thứ tự";
		this.cbProxyChangeTT.UseVisualStyleBackColor = true;
		this.cbProxyChangeTT.CheckedChanged += new System.EventHandler(cbProxyChangeTT_CheckedChanged);
		this.label144.AutoSize = true;
		this.label144.BackColor = System.Drawing.SystemColors.ControlLightLight;
		this.label144.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.label144.Location = new System.Drawing.Point(429, 251);
		this.label144.Name = "label144";
		this.label144.Size = new System.Drawing.Size(13, 13);
		this.label144.TabIndex = 28;
		this.label144.Text = "±";
		this.label144.Visible = false;
		this.numAddminMicro2.Increment = new decimal(new int[4] { 1, 0, 0, 65536 });
		this.numAddminMicro2.Location = new System.Drawing.Point(446, 249);
		this.numAddminMicro2.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numAddminMicro2.Name = "numAddminMicro2";
		this.numAddminMicro2.Size = new System.Drawing.Size(50, 20);
		this.numAddminMicro2.TabIndex = 27;
		this.numAddminMicro2.Value = new decimal(new int[4] { 2, 0, 0, 0 });
		this.numAddminMicro2.Visible = false;
		this.numAddminMicro2.ValueChanged += new System.EventHandler(numAddminMicro2_ValueChanged);
		this.label143.AutoSize = true;
		this.label143.BackColor = System.Drawing.SystemColors.ControlLightLight;
		this.label143.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.label143.Location = new System.Drawing.Point(502, 251);
		this.label143.Name = "label143";
		this.label143.Size = new System.Drawing.Size(44, 13);
		this.label143.TabIndex = 26;
		this.label143.Text = "Minutes";
		this.label143.Visible = false;
		this.numAddminMicro.Increment = new decimal(new int[4] { 1, 0, 0, 65536 });
		this.numAddminMicro.Location = new System.Drawing.Point(371, 249);
		this.numAddminMicro.Name = "numAddminMicro";
		this.numAddminMicro.Size = new System.Drawing.Size(50, 20);
		this.numAddminMicro.TabIndex = 6;
		this.numAddminMicro.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		this.numAddminMicro.Visible = false;
		this.numAddminMicro.ValueChanged += new System.EventHandler(numAddminMicro_ValueChanged);
		this.cbAdvancedMicro.AutoSize = true;
		this.cbAdvancedMicro.Location = new System.Drawing.Point(231, 250);
		this.cbAdvancedMicro.Name = "cbAdvancedMicro";
		this.cbAdvancedMicro.Size = new System.Drawing.Size(140, 17);
		this.cbAdvancedMicro.TabIndex = 5;
		this.cbAdvancedMicro.Text = "Proxy Rotating Resident";
		this.cbAdvancedMicro.UseVisualStyleBackColor = true;
		this.cbAdvancedMicro.Visible = false;
		this.cbAdvancedMicro.CheckedChanged += new System.EventHandler(cbAdvancedMicro_CheckedChanged);
		this.cbAutoDelProxy.AutoSize = true;
		this.cbAutoDelProxy.Location = new System.Drawing.Point(24, 289);
		this.cbAutoDelProxy.Name = "cbAutoDelProxy";
		this.cbAutoDelProxy.Size = new System.Drawing.Size(144, 17);
		this.cbAutoDelProxy.TabIndex = 4;
		this.cbAutoDelProxy.Text = "Tự xóa proxy đã sử dụng";
		this.cbAutoDelProxy.UseVisualStyleBackColor = true;
		this.cbAutoDelProxy.CheckedChanged += new System.EventHandler(cbAutoDelProxy_CheckedChanged);
		this.label142.AutoSize = true;
		this.label142.Location = new System.Drawing.Point(21, 10);
		this.label142.Name = "label142";
		this.label142.Size = new System.Drawing.Size(221, 13);
		this.label142.TabIndex = 3;
		this.label142.Text = "SOCK Proxy / HTTPS Proxy / Shadowrocket";
		this.txtSockProxy.Location = new System.Drawing.Point(16, 26);
		this.txtSockProxy.Name = "txtSockProxy";
		this.txtSockProxy.Size = new System.Drawing.Size(252, 250);
		this.txtSockProxy.TabIndex = 2;
		this.txtSockProxy.Text = "";
		this.txtSockProxy.TextChanged += new System.EventHandler(txtSockProxy_TextChanged);
		this.txtSockProxy2.Location = new System.Drawing.Point(294, 26);
		this.txtSockProxy2.Name = "txtSockProxy2";
		this.txtSockProxy2.Size = new System.Drawing.Size(252, 250);
		this.txtSockProxy2.TabIndex = 31;
		this.txtSockProxy2.Text = "";
		this.txtSockProxy2.TextChanged += new System.EventHandler(txtSockProxy2_TextChanged);
		this.tabPage11.Controls.Add(this.label33);
		this.tabPage11.Controls.Add(this.tbAPIKeyTinsoft);
		this.tabPage11.Location = new System.Drawing.Point(4, 22);
		this.tabPage11.Name = "tabPage11";
		this.tabPage11.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage11.Size = new System.Drawing.Size(570, 321);
		this.tabPage11.TabIndex = 4;
		this.tabPage11.Text = "Tinsoftsv";
		this.tabPage11.UseVisualStyleBackColor = true;
		this.label33.AutoSize = true;
		this.label33.Location = new System.Drawing.Point(10, 10);
		this.label33.Name = "label33";
		this.label33.Size = new System.Drawing.Size(45, 13);
		this.label33.TabIndex = 4;
		this.label33.Text = "API Key";
		this.tbAPIKeyTinsoft.Location = new System.Drawing.Point(11, 26);
		this.tbAPIKeyTinsoft.Name = "tbAPIKeyTinsoft";
		this.tbAPIKeyTinsoft.Size = new System.Drawing.Size(325, 285);
		this.tbAPIKeyTinsoft.TabIndex = 3;
		this.tbAPIKeyTinsoft.Text = "";
		this.tbAPIKeyTinsoft.TextChanged += new System.EventHandler(tbAPIKeyTinsoft_TextChanged);
		this.tabPage7.Controls.Add(this.label42);
		this.tabPage7.Controls.Add(this.button61);
		this.tabPage7.Controls.Add(this.txtByassDomain);
		this.tabPage7.Location = new System.Drawing.Point(4, 22);
		this.tabPage7.Name = "tabPage7";
		this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage7.Size = new System.Drawing.Size(570, 321);
		this.tabPage7.TabIndex = 5;
		this.tabPage7.Text = "Bypass Domain";
		this.tabPage7.UseVisualStyleBackColor = true;
		this.label42.AutoSize = true;
		this.label42.Location = new System.Drawing.Point(6, 295);
		this.label42.Name = "label42";
		this.label42.Size = new System.Drawing.Size(258, 13);
		this.label42.TabIndex = 11;
		this.label42.Text = "Danh sách domain bypass proxy, mỗi domain 1 dòng!";
		this.button61.Location = new System.Drawing.Point(481, 290);
		this.button61.Name = "button61";
		this.button61.Size = new System.Drawing.Size(75, 23);
		this.button61.TabIndex = 1;
		this.button61.Text = "Save";
		this.button61.UseVisualStyleBackColor = true;
		this.button61.Click += new System.EventHandler(button61_Click);
		this.txtByassDomain.Location = new System.Drawing.Point(6, 6);
		this.txtByassDomain.Name = "txtByassDomain";
		this.txtByassDomain.Size = new System.Drawing.Size(558, 278);
		this.txtByassDomain.TabIndex = 0;
		this.txtByassDomain.Text = "";
		this.tabPage12.Controls.Add(this.txtScriptProxy);
		this.tabPage12.Location = new System.Drawing.Point(4, 22);
		this.tabPage12.Name = "tabPage12";
		this.tabPage12.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage12.Size = new System.Drawing.Size(570, 321);
		this.tabPage12.TabIndex = 6;
		this.tabPage12.Text = "Script Proxy";
		this.tabPage12.UseVisualStyleBackColor = true;
		this.txtScriptProxy.Location = new System.Drawing.Point(17, 35);
		this.txtScriptProxy.Name = "txtScriptProxy";
		this.txtScriptProxy.Size = new System.Drawing.Size(537, 250);
		this.txtScriptProxy.TabIndex = 3;
		this.txtScriptProxy.Text = "";
		this.txtScriptProxy.TextChanged += new System.EventHandler(txtScriptProxy_TextChanged);
		this.tabAutolead.Controls.Add(this.comment);
		this.tabAutolead.Controls.Add(this.btAddOffer);
		this.tabAutolead.Controls.Add(this.cbSaveIdfaOnCmt);
		this.tabAutolead.Controls.Add(this.passnewdevicetime);
		this.tabAutolead.Controls.Add(this.txtIDFAParam);
		this.tabAutolead.Controls.Add(this.checkIDFA);
		this.tabAutolead.Controls.Add(this.numBackupRate);
		this.tabAutolead.Controls.Add(this.cbSaveIpOnCmt);
		this.tabAutolead.Controls.Add(this.backuprate);
		this.tabAutolead.Controls.Add(this.backupoftime);
		this.tabAutolead.Controls.Add(this.runoftime);
		this.tabAutolead.Controls.Add(this.label29);
		this.tabAutolead.Controls.Add(this.label27);
		this.tabAutolead.Controls.Add(this.itunesY);
		this.tabAutolead.Controls.Add(this.label22);
		this.tabAutolead.Controls.Add(this.itunesX);
		this.tabAutolead.Controls.Add(this.label17);
		this.tabAutolead.Controls.Add(this.safariY);
		this.tabAutolead.Controls.Add(this.label16);
		this.tabAutolead.Controls.Add(this.safariX);
		this.tabAutolead.Controls.Add(this.label15);
		this.tabAutolead.Controls.Add(this.btReset);
		this.tabAutolead.Controls.Add(this.cbWipeFull);
		this.tabAutolead.Controls.Add(this.btStart);
		this.tabAutolead.Controls.Add(this.cbUseBackup);
		this.tabAutolead.Controls.Add(this.btRemoveAllOffer);
		this.tabAutolead.Controls.Add(this.btRemoveOffer);
		this.tabAutolead.Controls.Add(this.btEditOffer);
		this.tabAutolead.Controls.Add(this.listView1);
		this.tabAutolead.Location = new System.Drawing.Point(4, 22);
		this.tabAutolead.Name = "tabAutolead";
		this.tabAutolead.Padding = new System.Windows.Forms.Padding(3);
		this.tabAutolead.Size = new System.Drawing.Size(582, 296);
		this.tabAutolead.TabIndex = 0;
		this.tabAutolead.Text = "AutoLead";
		this.tabAutolead.UseVisualStyleBackColor = true;
		this.tabAutolead.Click += new System.EventHandler(tabAutolead_Click);
		this.comment.Location = new System.Drawing.Point(171, 157);
		this.comment.Name = "comment";
		this.comment.Size = new System.Drawing.Size(118, 20);
		this.comment.TabIndex = 25;
		this.btAddOffer.Enabled = false;
		this.btAddOffer.Location = new System.Drawing.Point(295, 157);
		this.btAddOffer.Name = "btAddOffer";
		this.btAddOffer.Size = new System.Drawing.Size(69, 22);
		this.btAddOffer.TabIndex = 4;
		this.btAddOffer.Text = "Add";
		this.btAddOffer.UseVisualStyleBackColor = true;
		this.btAddOffer.Click += new System.EventHandler(button3_Click);
		this.cbSaveIdfaOnCmt.AutoSize = true;
		this.cbSaveIdfaOnCmt.Location = new System.Drawing.Point(74, 159);
		this.cbSaveIdfaOnCmt.Name = "cbSaveIdfaOnCmt";
		this.cbSaveIdfaOnCmt.Size = new System.Drawing.Size(100, 17);
		this.cbSaveIdfaOnCmt.TabIndex = 64;
		this.cbSaveIdfaOnCmt.Text = "IDFA Comment:";
		this.cbSaveIdfaOnCmt.UseVisualStyleBackColor = true;
		this.cbSaveIdfaOnCmt.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged_5);
		this.passnewdevicetime.AutoSize = true;
		this.passnewdevicetime.ForeColor = System.Drawing.Color.OliveDrab;
		this.passnewdevicetime.Location = new System.Drawing.Point(121, 253);
		this.passnewdevicetime.Name = "passnewdevicetime";
		this.passnewdevicetime.Size = new System.Drawing.Size(62, 13);
		this.passnewdevicetime.TabIndex = 46;
		this.passnewdevicetime.Text = "Passnew: 0";
		this.txtIDFAParam.Location = new System.Drawing.Point(251, 186);
		this.txtIDFAParam.Name = "txtIDFAParam";
		this.txtIDFAParam.Size = new System.Drawing.Size(62, 20);
		this.txtIDFAParam.TabIndex = 42;
		this.txtIDFAParam.Text = "idfa={idfa}";
		this.txtIDFAParam.TextChanged += new System.EventHandler(txtIDFAParam_TextChanged);
		this.checkIDFA.AutoSize = true;
		this.checkIDFA.Checked = true;
		this.checkIDFA.CheckState = System.Windows.Forms.CheckState.Checked;
		this.checkIDFA.Location = new System.Drawing.Point(172, 188);
		this.checkIDFA.Name = "checkIDFA";
		this.checkIDFA.Size = new System.Drawing.Size(72, 17);
		this.checkIDFA.TabIndex = 41;
		this.checkIDFA.Text = "Sub IDFA";
		this.checkIDFA.UseVisualStyleBackColor = true;
		this.checkIDFA.CheckedChanged += new System.EventHandler(checkIDFA_CheckedChanged);
		this.numBackupRate.InterceptArrowKeys = false;
		this.numBackupRate.Location = new System.Drawing.Point(83, 187);
		this.numBackupRate.Maximum = new decimal(new int[4] { 400, 0, 0, 0 });
		this.numBackupRate.Name = "numBackupRate";
		this.numBackupRate.Size = new System.Drawing.Size(46, 20);
		this.numBackupRate.TabIndex = 26;
		this.numBackupRate.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.numBackupRate.ValueChanged += new System.EventHandler(numBackupRate_ValueChanged);
		this.cbSaveIpOnCmt.AutoSize = true;
		this.cbSaveIpOnCmt.Checked = true;
		this.cbSaveIpOnCmt.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbSaveIpOnCmt.Location = new System.Drawing.Point(40, 159);
		this.cbSaveIpOnCmt.Name = "cbSaveIpOnCmt";
		this.cbSaveIpOnCmt.Size = new System.Drawing.Size(36, 17);
		this.cbSaveIpOnCmt.TabIndex = 34;
		this.cbSaveIpOnCmt.Text = "IP";
		this.cbSaveIpOnCmt.UseVisualStyleBackColor = true;
		this.cbSaveIpOnCmt.CheckedChanged += new System.EventHandler(cbSaveIpOnCmt_CheckedChanged);
		this.backuprate.AutoSize = true;
		this.backuprate.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
		this.backuprate.Location = new System.Drawing.Point(121, 275);
		this.backuprate.Name = "backuprate";
		this.backuprate.Size = new System.Drawing.Size(90, 13);
		this.backuprate.TabIndex = 31;
		this.backuprate.Text = "Backup Rate: 0%";
		this.backupoftime.AutoSize = true;
		this.backupoftime.ForeColor = System.Drawing.SystemColors.MenuHighlight;
		this.backupoftime.Location = new System.Drawing.Point(8, 275);
		this.backupoftime.Name = "backupoftime";
		this.backupoftime.Size = new System.Drawing.Size(56, 13);
		this.backupoftime.TabIndex = 30;
		this.backupoftime.Text = "Backup: 0";
		this.runoftime.AutoSize = true;
		this.runoftime.ForeColor = System.Drawing.Color.DarkCyan;
		this.runoftime.Location = new System.Drawing.Point(8, 253);
		this.runoftime.Name = "runoftime";
		this.runoftime.Size = new System.Drawing.Size(39, 13);
		this.runoftime.TabIndex = 29;
		this.runoftime.Text = "Run: 0";
		this.label29.AutoSize = true;
		this.label29.Location = new System.Drawing.Point(130, 189);
		this.label29.Name = "label29";
		this.label29.Size = new System.Drawing.Size(15, 13);
		this.label29.TabIndex = 28;
		this.label29.Text = "%";
		this.label27.AutoSize = true;
		this.label27.Location = new System.Drawing.Point(6, 160);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(32, 13);
		this.label27.TabIndex = 24;
		this.label27.Text = "Save";
		this.itunesY.Enabled = false;
		this.itunesY.Location = new System.Drawing.Point(521, 214);
		this.itunesY.Maximum = new decimal(new int[4] { 700, 0, 0, 0 });
		this.itunesY.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this.itunesY.Name = "itunesY";
		this.itunesY.Size = new System.Drawing.Size(45, 20);
		this.itunesY.TabIndex = 23;
		this.itunesY.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.itunesY.ValueChanged += new System.EventHandler(itunesY_ValueChanged);
		this.label22.AutoSize = true;
		this.label22.Location = new System.Drawing.Point(474, 216);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(49, 13);
		this.label22.TabIndex = 22;
		this.label22.Text = "iTunesY:";
		this.itunesX.Enabled = false;
		this.itunesX.Location = new System.Drawing.Point(414, 214);
		this.itunesX.Maximum = new decimal(new int[4] { 400, 0, 0, 0 });
		this.itunesX.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this.itunesX.Name = "itunesX";
		this.itunesX.Size = new System.Drawing.Size(45, 20);
		this.itunesX.TabIndex = 21;
		this.itunesX.ValueChanged += new System.EventHandler(itunesX_ValueChanged);
		this.label17.AutoSize = true;
		this.label17.Location = new System.Drawing.Point(367, 216);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(49, 13);
		this.label17.TabIndex = 20;
		this.label17.Text = "iTunesX:";
		this.safariY.Enabled = false;
		this.safariY.Location = new System.Drawing.Point(521, 186);
		this.safariY.Maximum = new decimal(new int[4] { 700, 0, 0, 0 });
		this.safariY.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this.safariY.Name = "safariY";
		this.safariY.Size = new System.Drawing.Size(45, 20);
		this.safariY.TabIndex = 19;
		this.safariY.Value = new decimal(new int[4] { 320, 0, 0, 0 });
		this.safariY.ValueChanged += new System.EventHandler(safariY_ValueChanged);
		this.label16.AutoSize = true;
		this.label16.Location = new System.Drawing.Point(479, 188);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(44, 13);
		this.label16.TabIndex = 18;
		this.label16.Text = "SafariY:";
		this.safariX.Enabled = false;
		this.safariX.Location = new System.Drawing.Point(414, 186);
		this.safariX.Maximum = new decimal(new int[4] { 400, 0, 0, 0 });
		this.safariX.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this.safariX.Name = "safariX";
		this.safariX.Size = new System.Drawing.Size(45, 20);
		this.safariX.TabIndex = 17;
		this.safariX.Value = new decimal(new int[4] { 220, 0, 0, 0 });
		this.safariX.ValueChanged += new System.EventHandler(safariX_ValueChanged);
		this.label15.AutoSize = true;
		this.label15.Location = new System.Drawing.Point(372, 188);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(44, 13);
		this.label15.TabIndex = 16;
		this.label15.Text = "SafariX:";
		this.btReset.Enabled = false;
		this.btReset.Location = new System.Drawing.Point(344, 265);
		this.btReset.Name = "btReset";
		this.btReset.Size = new System.Drawing.Size(75, 23);
		this.btReset.TabIndex = 14;
		this.btReset.Text = "Reset";
		this.btReset.UseVisualStyleBackColor = true;
		this.btReset.Click += new System.EventHandler(Reset_Click);
		this.cbWipeFull.AutoSize = true;
		this.cbWipeFull.Location = new System.Drawing.Point(9, 217);
		this.cbWipeFull.Name = "cbWipeFull";
		this.cbWipeFull.Size = new System.Drawing.Size(70, 17);
		this.cbWipeFull.TabIndex = 12;
		this.cbWipeFull.Text = "Full Wipe";
		this.cbWipeFull.UseVisualStyleBackColor = true;
		this.cbWipeFull.CheckedChanged += new System.EventHandler(cbWipeFull_CheckedChanged);
		this.btStart.BackColor = System.Drawing.Color.Transparent;
		this.btStart.Enabled = false;
		this.btStart.Font = new System.Drawing.Font("Segoe UI Black", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btStart.Location = new System.Drawing.Point(251, 243);
		this.btStart.Name = "btStart";
		this.btStart.Size = new System.Drawing.Size(87, 45);
		this.btStart.TabIndex = 9;
		this.btStart.Text = "START";
		this.btStart.UseVisualStyleBackColor = false;
		this.btStart.Click += new System.EventHandler(btnStart_Click);
		this.cbUseBackup.AutoSize = true;
		this.cbUseBackup.Checked = true;
		this.cbUseBackup.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbUseBackup.Location = new System.Drawing.Point(9, 188);
		this.cbUseBackup.Name = "cbUseBackup";
		this.cbUseBackup.Size = new System.Drawing.Size(63, 17);
		this.cbUseBackup.TabIndex = 8;
		this.cbUseBackup.Text = "Backup";
		this.cbUseBackup.UseVisualStyleBackColor = true;
		this.cbUseBackup.CheckedChanged += new System.EventHandler(cbUseBackup_CheckedChanged);
		this.btRemoveAllOffer.Enabled = false;
		this.btRemoveAllOffer.Location = new System.Drawing.Point(508, 157);
		this.btRemoveAllOffer.Name = "btRemoveAllOffer";
		this.btRemoveAllOffer.Size = new System.Drawing.Size(69, 22);
		this.btRemoveAllOffer.TabIndex = 7;
		this.btRemoveAllOffer.Text = "Del All";
		this.btRemoveAllOffer.UseVisualStyleBackColor = true;
		this.btRemoveAllOffer.Click += new System.EventHandler(button6_Click);
		this.btRemoveOffer.Enabled = false;
		this.btRemoveOffer.Location = new System.Drawing.Point(437, 157);
		this.btRemoveOffer.Name = "btRemoveOffer";
		this.btRemoveOffer.Size = new System.Drawing.Size(69, 22);
		this.btRemoveOffer.TabIndex = 6;
		this.btRemoveOffer.Text = "Remove";
		this.btRemoveOffer.UseVisualStyleBackColor = true;
		this.btRemoveOffer.Click += new System.EventHandler(button5_Click);
		this.btEditOffer.Enabled = false;
		this.btEditOffer.Location = new System.Drawing.Point(366, 157);
		this.btEditOffer.Name = "btEditOffer";
		this.btEditOffer.Size = new System.Drawing.Size(69, 22);
		this.btEditOffer.TabIndex = 5;
		this.btEditOffer.Text = "Edit";
		this.btEditOffer.UseVisualStyleBackColor = true;
		this.btEditOffer.Click += new System.EventHandler(button4_Click);
		this.listView1.BackColor = System.Drawing.SystemColors.Window;
		this.listView1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.listView1.CheckBoxes = true;
		this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[5] { this.offername, this.offerurl, this.appname, this.timedelay, this.usescript });
		this.listView1.FullRowSelect = true;
		this.listView1.GridLines = true;
		this.listView1.HideSelection = false;
		this.listView1.Location = new System.Drawing.Point(3, 3);
		this.listView1.MultiSelect = false;
		this.listView1.Name = "listView1";
		this.listView1.Size = new System.Drawing.Size(574, 148);
		this.listView1.TabIndex = 3;
		this.listView1.UseCompatibleStateImageBehavior = false;
		this.listView1.View = System.Windows.Forms.View.Details;
		this.listView1.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(listView1_ItemCheck);
		this.listView1.SelectedIndexChanged += new System.EventHandler(listView1_SelectedIndexChanged);
		this.offername.Text = "Tên Offer";
		this.offername.Width = 110;
		this.offerurl.Text = "Link Offer";
		this.offerurl.Width = 190;
		this.appname.Text = "Ứng dụng";
		this.appname.Width = 110;
		this.timedelay.Text = "Open App";
		this.usescript.Text = "Script";
		this.usescript.Width = 90;
		this.cbSkipOpenApp.AutoSize = true;
		this.cbSkipOpenApp.Location = new System.Drawing.Point(107, 253);
		this.cbSkipOpenApp.Name = "cbSkipOpenApp";
		this.cbSkipOpenApp.Size = new System.Drawing.Size(95, 17);
		this.cbSkipOpenApp.TabIndex = 67;
		this.cbSkipOpenApp.Text = "Skip open app";
		this.cbSkipOpenApp.UseVisualStyleBackColor = true;
		this.cbSkipOpenApp.CheckedChanged += new System.EventHandler(cbSkipOpenApp_CheckedChanged);
		this.cbChangeInfoLead.AutoSize = true;
		this.cbChangeInfoLead.Checked = true;
		this.cbChangeInfoLead.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbChangeInfoLead.Location = new System.Drawing.Point(301, 253);
		this.cbChangeInfoLead.Name = "cbChangeInfoLead";
		this.cbChangeInfoLead.Size = new System.Drawing.Size(83, 17);
		this.cbChangeInfoLead.TabIndex = 66;
		this.cbChangeInfoLead.Text = "Change info";
		this.cbChangeInfoLead.UseVisualStyleBackColor = true;
		this.cbWipeAppLead.AutoSize = true;
		this.cbWipeAppLead.Checked = true;
		this.cbWipeAppLead.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbWipeAppLead.Location = new System.Drawing.Point(216, 253);
		this.cbWipeAppLead.Name = "cbWipeAppLead";
		this.cbWipeAppLead.Size = new System.Drawing.Size(72, 17);
		this.cbWipeAppLead.TabIndex = 65;
		this.cbWipeAppLead.Text = "Wipe app";
		this.cbWipeAppLead.UseVisualStyleBackColor = true;
		this.checkFixRRS.AutoSize = true;
		this.checkFixRRS.Location = new System.Drawing.Point(17, 290);
		this.checkFixRRS.Name = "checkFixRRS";
		this.checkFixRRS.Size = new System.Drawing.Size(65, 17);
		this.checkFixRRS.TabIndex = 25;
		this.checkFixRRS.Text = "Fix RRS";
		this.checkFixRRS.UseVisualStyleBackColor = true;
		this.checkFixRRS.Visible = false;
		this.txtTimeStop.Location = new System.Drawing.Point(259, 212);
		this.txtTimeStop.Name = "txtTimeStop";
		this.txtTimeStop.Size = new System.Drawing.Size(62, 20);
		this.txtTimeStop.TabIndex = 63;
		this.txtTimeStop.Text = "09:00";
		this.txtTimeStop.TextChanged += new System.EventHandler(textBox2_TextChanged);
		this.txtTimeStart.Location = new System.Drawing.Point(259, 185);
		this.txtTimeStart.Name = "txtTimeStart";
		this.txtTimeStart.Size = new System.Drawing.Size(62, 20);
		this.txtTimeStart.TabIndex = 62;
		this.txtTimeStart.Text = "08:00";
		this.txtTimeStart.TextChanged += new System.EventHandler(textBox1_TextChanged_1);
		this.checkAutoStop.AutoSize = true;
		this.checkAutoStop.Location = new System.Drawing.Point(180, 214);
		this.checkAutoStop.Name = "checkAutoStop";
		this.checkAutoStop.Size = new System.Drawing.Size(73, 17);
		this.checkAutoStop.TabIndex = 61;
		this.checkAutoStop.Text = "Auto Stop";
		this.checkAutoStop.UseVisualStyleBackColor = true;
		this.checkAutoStop.CheckedChanged += new System.EventHandler(checkBox2_CheckedChanged);
		this.checkAutoStart.AutoSize = true;
		this.checkAutoStart.Location = new System.Drawing.Point(180, 187);
		this.checkAutoStart.Name = "checkAutoStart";
		this.checkAutoStart.Size = new System.Drawing.Size(73, 17);
		this.checkAutoStart.TabIndex = 60;
		this.checkAutoStart.Text = "Auto Start";
		this.checkAutoStart.UseVisualStyleBackColor = true;
		this.checkAutoStart.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged_4);
		this.cbNetworkSave.FormattingEnabled = true;
		this.cbNetworkSave.Items.AddRange(new object[7] { "Adbrix", "Adjust", "Appflyer", "CyberZ", "Mobvista", "Tune", "Zuck" });
		this.cbNetworkSave.Location = new System.Drawing.Point(437, 303);
		this.cbNetworkSave.Name = "cbNetworkSave";
		this.cbNetworkSave.Size = new System.Drawing.Size(94, 21);
		this.cbNetworkSave.TabIndex = 59;
		this.cbCheckIPAppstore.AutoSize = true;
		this.cbCheckIPAppstore.Location = new System.Drawing.Point(390, 253);
		this.cbCheckIPAppstore.Name = "cbCheckIPAppstore";
		this.cbCheckIPAppstore.Size = new System.Drawing.Size(77, 17);
		this.cbCheckIPAppstore.TabIndex = 54;
		this.cbCheckIPAppstore.Text = "Check ip 2";
		this.cbCheckIPAppstore.UseVisualStyleBackColor = true;
		this.cbCheckIPAppstore.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged_2);
		this.label70.AutoSize = true;
		this.label70.Cursor = System.Windows.Forms.Cursors.Hand;
		this.label70.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
		this.label70.ForeColor = System.Drawing.SystemColors.Highlight;
		this.label70.Location = new System.Drawing.Point(455, 283);
		this.label70.Name = "label70";
		this.label70.Size = new System.Drawing.Size(67, 13);
		this.label70.TabIndex = 53;
		this.label70.Text = "Save device";
		this.label70.Click += new System.EventHandler(label70_Click);
		this.safariY3.Enabled = false;
		this.safariY3.Location = new System.Drawing.Point(529, 214);
		this.safariY3.Maximum = new decimal(new int[4] { 700, 0, 0, 0 });
		this.safariY3.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this.safariY3.Name = "safariY3";
		this.safariY3.Size = new System.Drawing.Size(45, 20);
		this.safariY3.TabIndex = 51;
		this.safariY3.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.safariY3.ValueChanged += new System.EventHandler(safariY3_ValueChanged);
		this.label139.AutoSize = true;
		this.label139.Location = new System.Drawing.Point(477, 216);
		this.label139.Name = "label139";
		this.label139.Size = new System.Drawing.Size(54, 13);
		this.label139.TabIndex = 50;
		this.label139.Text = "TouchY3:";
		this.safariX3.Enabled = false;
		this.safariX3.Location = new System.Drawing.Point(422, 214);
		this.safariX3.Maximum = new decimal(new int[4] { 400, 0, 0, 0 });
		this.safariX3.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this.safariX3.Name = "safariX3";
		this.safariX3.Size = new System.Drawing.Size(45, 20);
		this.safariX3.TabIndex = 49;
		this.safariX3.ValueChanged += new System.EventHandler(safariX3_ValueChanged);
		this.label140.AutoSize = true;
		this.label140.Location = new System.Drawing.Point(370, 216);
		this.label140.Name = "label140";
		this.label140.Size = new System.Drawing.Size(54, 13);
		this.label140.TabIndex = 48;
		this.label140.Text = "TouchX3:";
		this.cbSaveDevice.AutoSize = true;
		this.cbSaveDevice.Location = new System.Drawing.Point(439, 283);
		this.cbSaveDevice.Name = "cbSaveDevice";
		this.cbSaveDevice.Size = new System.Drawing.Size(15, 14);
		this.cbSaveDevice.TabIndex = 47;
		this.cbSaveDevice.UseVisualStyleBackColor = true;
		this.cbSaveDevice.CheckedChanged += new System.EventHandler(checkSaveDevice_CheckedChanged);
		this.numRatepassmew.InterceptArrowKeys = false;
		this.numRatepassmew.Location = new System.Drawing.Point(91, 213);
		this.numRatepassmew.Name = "numRatepassmew";
		this.numRatepassmew.Size = new System.Drawing.Size(46, 20);
		this.numRatepassmew.TabIndex = 44;
		this.numRatepassmew.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.numRatepassmew.ValueChanged += new System.EventHandler(numRatepassmew_ValueChanged);
		this.label66.AutoSize = true;
		this.label66.Location = new System.Drawing.Point(137, 216);
		this.label66.Name = "label66";
		this.label66.Size = new System.Drawing.Size(15, 13);
		this.label66.TabIndex = 45;
		this.label66.Text = "%";
		this.checkPassnew.AutoSize = true;
		this.checkPassnew.Location = new System.Drawing.Point(17, 214);
		this.checkPassnew.Name = "checkPassnew";
		this.checkPassnew.Size = new System.Drawing.Size(77, 17);
		this.checkPassnew.TabIndex = 43;
		this.checkPassnew.Text = "Old device";
		this.checkPassnew.UseVisualStyleBackColor = true;
		this.checkPassnew.CheckedChanged += new System.EventHandler(checkPassnew_CheckedChanged);
		this.checkSmartLink.AutoSize = true;
		this.checkSmartLink.Location = new System.Drawing.Point(14, 253);
		this.checkSmartLink.Name = "checkSmartLink";
		this.checkSmartLink.Size = new System.Drawing.Size(69, 17);
		this.checkSmartLink.TabIndex = 38;
		this.checkSmartLink.Text = "Smartlink";
		this.checkSmartLink.UseVisualStyleBackColor = true;
		this.checkSmartLink.CheckedChanged += new System.EventHandler(checkSmartLink_CheckedChanged);
		this.numCountRun.Location = new System.Drawing.Point(91, 186);
		this.numCountRun.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
		this.numCountRun.Name = "numCountRun";
		this.numCountRun.Size = new System.Drawing.Size(47, 20);
		this.numCountRun.TabIndex = 33;
		this.numCountRun.ValueChanged += new System.EventHandler(numCountRun_ValueChanged_1);
		this.cbLimitRunTime.AutoSize = true;
		this.cbLimitRunTime.Location = new System.Drawing.Point(17, 187);
		this.cbLimitRunTime.Name = "cbLimitRunTime";
		this.cbLimitRunTime.Size = new System.Drawing.Size(70, 17);
		this.cbLimitRunTime.TabIndex = 32;
		this.cbLimitRunTime.Text = "Run Limit";
		this.cbLimitRunTime.UseVisualStyleBackColor = true;
		this.cbLimitRunTime.CheckedChanged += new System.EventHandler(cbLimitRunTime_CheckedChanged);
		this.Contact.Controls.Add(this.tabSupport);
		this.Contact.Controls.Add(this.tabAutolead);
		this.Contact.Controls.Add(this.tabRRS);
		this.Contact.Controls.Add(this.tabSetting);
		this.Contact.Controls.Add(this.tabScript);
		this.Contact.Controls.Add(this.tabPage10);
		this.Contact.Controls.Add(this.tabPage20);
		this.Contact.Location = new System.Drawing.Point(4, 3);
		this.Contact.Name = "Contact";
		this.Contact.SelectedIndex = 0;
		this.Contact.Size = new System.Drawing.Size(590, 322);
		this.Contact.TabIndex = 0;
		this.Contact.SelectedIndexChanged += new System.EventHandler(tabControl3_SelectedIndexChanged);
		this.tabSetting.Controls.Add(this.groupBox6);
		this.tabSetting.Controls.Add(this.groupBox7);
		this.tabSetting.Controls.Add(this.groupBox9);
		this.tabSetting.Location = new System.Drawing.Point(4, 22);
		this.tabSetting.Name = "tabSetting";
		this.tabSetting.Padding = new System.Windows.Forms.Padding(3);
		this.tabSetting.Size = new System.Drawing.Size(582, 296);
		this.tabSetting.TabIndex = 6;
		this.tabSetting.Text = "Setting";
		this.tabSetting.UseVisualStyleBackColor = true;
		this.tabSetting.MouseClick += new System.Windows.Forms.MouseEventHandler(tabPage6_MouseClick);
		this.groupBox6.Controls.Add(this.listView5);
		this.groupBox6.Controls.Add(this.textBox5);
		this.groupBox6.Controls.Add(this.cbAutoFakeLocation);
		this.groupBox6.Controls.Add(this.longtitude);
		this.groupBox6.Controls.Add(this.comFakeTimezone);
		this.groupBox6.Controls.Add(this.cbFakeGPS);
		this.groupBox6.Controls.Add(this.cbFakeCarrier);
		this.groupBox6.Controls.Add(this.label41);
		this.groupBox6.Controls.Add(this.cbFakeTimezone);
		this.groupBox6.Controls.Add(this.label40);
		this.groupBox6.Controls.Add(this.cbCustomCountry);
		this.groupBox6.Controls.Add(this.latitude);
		this.groupBox6.Controls.Add(this.comFakeCountry);
		this.groupBox6.Controls.Add(this.cbFakeLanguage);
		this.groupBox6.Controls.Add(this.comFakeRegion);
		this.groupBox6.Controls.Add(this.cbFakeRegion);
		this.groupBox6.Controls.Add(this.comFakeLanguage);
		this.groupBox6.Controls.Add(this.cbAutoFixMouse);
		this.groupBox6.Location = new System.Drawing.Point(10, 8);
		this.groupBox6.Name = "groupBox6";
		this.groupBox6.Size = new System.Drawing.Size(562, 141);
		this.groupBox6.TabIndex = 14;
		this.groupBox6.TabStop = false;
		this.groupBox6.Text = "Fake Location Setting";
		this.listView5.GridLines = true;
		this.listView5.HideSelection = false;
		this.listView5.Location = new System.Drawing.Point(442, 16);
		this.listView5.Name = "listView5";
		this.listView5.Size = new System.Drawing.Size(114, 119);
		this.listView5.TabIndex = 15;
		this.listView5.UseCompatibleStateImageBehavior = false;
		this.listView5.View = System.Windows.Forms.View.Tile;
		this.listView5.Visible = false;
		this.listView5.MouseClick += new System.Windows.Forms.MouseEventHandler(listView5_MouseClick);
		this.textBox5.Location = new System.Drawing.Point(353, 33);
		this.textBox5.Name = "textBox5";
		this.textBox5.Size = new System.Drawing.Size(88, 20);
		this.textBox5.TabIndex = 16;
		this.textBox5.Visible = false;
		this.textBox5.TextChanged += new System.EventHandler(textBox5_TextChanged);
		this.cbAutoFakeLocation.AutoSize = true;
		this.cbAutoFakeLocation.Checked = true;
		this.cbAutoFakeLocation.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbAutoFakeLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.cbAutoFakeLocation.Location = new System.Drawing.Point(9, 16);
		this.cbAutoFakeLocation.Name = "cbAutoFakeLocation";
		this.cbAutoFakeLocation.Size = new System.Drawing.Size(209, 17);
		this.cbAutoFakeLocation.TabIndex = 26;
		this.cbAutoFakeLocation.Text = "Tự Động Fake Location Theo IP";
		this.cbAutoFakeLocation.UseVisualStyleBackColor = true;
		this.cbAutoFakeLocation.CheckedChanged += new System.EventHandler(cbAutoFakeLocation_CheckedChanged);
		this.longtitude.DecimalPlaces = 6;
		this.longtitude.Location = new System.Drawing.Point(315, 105);
		this.longtitude.Maximum = new decimal(new int[4] { 180, 0, 0, 0 });
		this.longtitude.Minimum = new decimal(new int[4] { 180, 0, 0, -2147483648 });
		this.longtitude.Name = "longtitude";
		this.longtitude.Size = new System.Drawing.Size(71, 20);
		this.longtitude.TabIndex = 25;
		this.longtitude.ValueChanged += new System.EventHandler(longtitude_ValueChanged);
		this.comFakeTimezone.AutoSize = true;
		this.comFakeTimezone.Location = new System.Drawing.Point(348, 17);
		this.comFakeTimezone.Name = "comFakeTimezone";
		this.comFakeTimezone.Size = new System.Drawing.Size(96, 13);
		this.comFakeTimezone.TabIndex = 14;
		this.comFakeTimezone.Text = "Asia/Ho_Chi_Minh";
		this.comFakeTimezone.TextChanged += new System.EventHandler(comFakeTimezone_TextChanged);
		this.comFakeTimezone.Click += new System.EventHandler(ltimezone_Click);
		this.cbFakeGPS.AutoSize = true;
		this.cbFakeGPS.Checked = true;
		this.cbFakeGPS.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbFakeGPS.Location = new System.Drawing.Point(9, 106);
		this.cbFakeGPS.Name = "cbFakeGPS";
		this.cbFakeGPS.Size = new System.Drawing.Size(75, 17);
		this.cbFakeGPS.TabIndex = 21;
		this.cbFakeGPS.Text = "Fake GPS";
		this.cbFakeGPS.UseVisualStyleBackColor = true;
		this.cbFakeGPS.CheckedChanged += new System.EventHandler(cbFakeGPS_CheckedChanged);
		this.cbFakeCarrier.AutoSize = true;
		this.cbFakeCarrier.Checked = true;
		this.cbFakeCarrier.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbFakeCarrier.Location = new System.Drawing.Point(9, 47);
		this.cbFakeCarrier.Name = "cbFakeCarrier";
		this.cbFakeCarrier.Size = new System.Drawing.Size(83, 17);
		this.cbFakeCarrier.TabIndex = 12;
		this.cbFakeCarrier.Text = "Fake Carrier";
		this.cbFakeCarrier.UseVisualStyleBackColor = true;
		this.cbFakeCarrier.CheckedChanged += new System.EventHandler(cbFakeCarrier_CheckedChanged);
		this.label41.AutoSize = true;
		this.label41.Location = new System.Drawing.Point(257, 108);
		this.label41.Name = "label41";
		this.label41.Size = new System.Drawing.Size(57, 13);
		this.label41.TabIndex = 24;
		this.label41.Text = "Longitude:";
		this.cbFakeTimezone.AutoSize = true;
		this.cbFakeTimezone.Checked = true;
		this.cbFakeTimezone.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbFakeTimezone.Location = new System.Drawing.Point(241, 16);
		this.cbFakeTimezone.Name = "cbFakeTimezone";
		this.cbFakeTimezone.Size = new System.Drawing.Size(101, 17);
		this.cbFakeTimezone.TabIndex = 13;
		this.cbFakeTimezone.Text = "Fake TimeZone";
		this.cbFakeTimezone.UseVisualStyleBackColor = true;
		this.cbFakeTimezone.CheckedChanged += new System.EventHandler(cbFakeTimezone_CheckedChanged);
		this.label40.AutoSize = true;
		this.label40.Location = new System.Drawing.Point(113, 108);
		this.label40.Name = "label40";
		this.label40.Size = new System.Drawing.Size(48, 13);
		this.label40.TabIndex = 22;
		this.label40.Text = "Latitude:";
		this.cbCustomCountry.AutoSize = true;
		this.cbCustomCountry.Checked = true;
		this.cbCustomCountry.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbCustomCountry.Location = new System.Drawing.Point(116, 47);
		this.cbCustomCountry.Name = "cbCustomCountry";
		this.cbCustomCountry.Size = new System.Drawing.Size(100, 17);
		this.cbCustomCountry.TabIndex = 17;
		this.cbCustomCountry.Text = "Custom Country";
		this.cbCustomCountry.UseVisualStyleBackColor = true;
		this.cbCustomCountry.CheckedChanged += new System.EventHandler(cbCustomCountry_CheckedChanged);
		this.latitude.DecimalPlaces = 6;
		this.latitude.Location = new System.Drawing.Point(162, 105);
		this.latitude.Maximum = new decimal(new int[4] { 90, 0, 0, 0 });
		this.latitude.Minimum = new decimal(new int[4] { 90, 0, 0, -2147483648 });
		this.latitude.Name = "latitude";
		this.latitude.Size = new System.Drawing.Size(74, 20);
		this.latitude.TabIndex = 23;
		this.latitude.ValueChanged += new System.EventHandler(latitude_ValueChanged);
		this.comFakeCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comFakeCountry.Enabled = false;
		this.comFakeCountry.FormattingEnabled = true;
		this.comFakeCountry.Location = new System.Drawing.Point(222, 45);
		this.comFakeCountry.Name = "comFakeCountry";
		this.comFakeCountry.Size = new System.Drawing.Size(128, 21);
		this.comFakeCountry.Sorted = true;
		this.comFakeCountry.TabIndex = 18;
		this.comFakeCountry.SelectedIndexChanged += new System.EventHandler(comFakeCountry_SelectedIndexChanged);
		this.cbFakeLanguage.AutoSize = true;
		this.cbFakeLanguage.Checked = true;
		this.cbFakeLanguage.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbFakeLanguage.Location = new System.Drawing.Point(9, 77);
		this.cbFakeLanguage.Name = "cbFakeLanguage";
		this.cbFakeLanguage.Size = new System.Drawing.Size(101, 17);
		this.cbFakeLanguage.TabIndex = 5;
		this.cbFakeLanguage.Text = "Fake Language";
		this.cbFakeLanguage.UseVisualStyleBackColor = true;
		this.cbFakeLanguage.CheckedChanged += new System.EventHandler(cbFakeLanguage_CheckedChanged);
		this.comFakeRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comFakeRegion.Enabled = false;
		this.comFakeRegion.FormattingEnabled = true;
		this.comFakeRegion.Location = new System.Drawing.Point(353, 73);
		this.comFakeRegion.Name = "comFakeRegion";
		this.comFakeRegion.Size = new System.Drawing.Size(118, 21);
		this.comFakeRegion.Sorted = true;
		this.comFakeRegion.TabIndex = 8;
		this.comFakeRegion.SelectedIndexChanged += new System.EventHandler(comFakeRegion_SelectedIndexChanged);
		this.cbFakeRegion.AutoSize = true;
		this.cbFakeRegion.Checked = true;
		this.cbFakeRegion.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbFakeRegion.Location = new System.Drawing.Point(260, 75);
		this.cbFakeRegion.Name = "cbFakeRegion";
		this.cbFakeRegion.Size = new System.Drawing.Size(87, 17);
		this.cbFakeRegion.TabIndex = 7;
		this.cbFakeRegion.Text = "Fake Region";
		this.cbFakeRegion.UseVisualStyleBackColor = true;
		this.cbFakeRegion.CheckedChanged += new System.EventHandler(cbFakeRegion_CheckedChanged);
		this.comFakeLanguage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.comFakeLanguage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.comFakeLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comFakeLanguage.Enabled = false;
		this.comFakeLanguage.FormattingEnabled = true;
		this.comFakeLanguage.Location = new System.Drawing.Point(116, 75);
		this.comFakeLanguage.Name = "comFakeLanguage";
		this.comFakeLanguage.Size = new System.Drawing.Size(108, 21);
		this.comFakeLanguage.Sorted = true;
		this.comFakeLanguage.TabIndex = 6;
		this.comFakeLanguage.SelectedIndexChanged += new System.EventHandler(comFakeLanguage_SelectedIndexChanged);
		this.cbAutoFixMouse.AutoSize = true;
		this.cbAutoFixMouse.Location = new System.Drawing.Point(416, 106);
		this.cbAutoFixMouse.Name = "cbAutoFixMouse";
		this.cbAutoFixMouse.Size = new System.Drawing.Size(99, 17);
		this.cbAutoFixMouse.TabIndex = 47;
		this.cbAutoFixMouse.Text = "Auto Fix Mouse";
		this.cbAutoFixMouse.UseVisualStyleBackColor = true;
		this.cbAutoFixMouse.Visible = false;
		this.cbAutoFixMouse.CheckedChanged += new System.EventHandler(cbAutoFixMouse_CheckedChanged);
		this.groupBox7.Controls.Add(this.label12);
		this.groupBox7.Controls.Add(this.label28);
		this.groupBox7.Controls.Add(this.numMaxRestoreRRS);
		this.groupBox7.Controls.Add(this.label63);
		this.groupBox7.Controls.Add(this.label43);
		this.groupBox7.Controls.Add(this.numMaxWipeData);
		this.groupBox7.Controls.Add(this.label31);
		this.groupBox7.Controls.Add(this.numMaxLoadUrl);
		this.groupBox7.Controls.Add(this.label30);
		this.groupBox7.Location = new System.Drawing.Point(344, 150);
		this.groupBox7.Name = "groupBox7";
		this.groupBox7.Size = new System.Drawing.Size(232, 140);
		this.groupBox7.TabIndex = 13;
		this.groupBox7.TabStop = false;
		this.groupBox7.Text = "Tool Setting";
		this.groupBox7.Enter += new System.EventHandler(groupBox7_Enter);
		this.label12.AutoSize = true;
		this.label12.Location = new System.Drawing.Point(216, 67);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(12, 13);
		this.label12.TabIndex = 39;
		this.label12.Text = "s";
		this.label28.AutoSize = true;
		this.label28.Location = new System.Drawing.Point(6, 67);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(157, 13);
		this.label28.TabIndex = 38;
		this.label28.Text = "Max time Backup/Restore RRS";
		this.numMaxRestoreRRS.Location = new System.Drawing.Point(166, 65);
		this.numMaxRestoreRRS.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
		this.numMaxRestoreRRS.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numMaxRestoreRRS.Name = "numMaxRestoreRRS";
		this.numMaxRestoreRRS.Size = new System.Drawing.Size(47, 20);
		this.numMaxRestoreRRS.TabIndex = 37;
		this.numMaxRestoreRRS.Value = new decimal(new int[4] { 240, 0, 0, 0 });
		this.numMaxRestoreRRS.ValueChanged += new System.EventHandler(numMaxRestoreRRS_ValueChanged);
		this.label63.AutoSize = true;
		this.label63.Location = new System.Drawing.Point(216, 104);
		this.label63.Name = "label63";
		this.label63.Size = new System.Drawing.Size(12, 13);
		this.label63.TabIndex = 9;
		this.label63.Text = "s";
		this.label43.AutoSize = true;
		this.label43.Location = new System.Drawing.Point(6, 106);
		this.label43.Name = "label43";
		this.label43.Size = new System.Drawing.Size(131, 13);
		this.label43.TabIndex = 8;
		this.label43.Text = "Max time Wipe/Install App";
		this.numMaxWipeData.Location = new System.Drawing.Point(166, 101);
		this.numMaxWipeData.Maximum = new decimal(new int[4] { 900, 0, 0, 0 });
		this.numMaxWipeData.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numMaxWipeData.Name = "numMaxWipeData";
		this.numMaxWipeData.Size = new System.Drawing.Size(47, 20);
		this.numMaxWipeData.TabIndex = 7;
		this.numMaxWipeData.Value = new decimal(new int[4] { 240, 0, 0, 0 });
		this.numMaxWipeData.ValueChanged += new System.EventHandler(numMaxWipeData_ValueChanged);
		this.label31.AutoSize = true;
		this.label31.Location = new System.Drawing.Point(216, 31);
		this.label31.Name = "label31";
		this.label31.Size = new System.Drawing.Size(12, 13);
		this.label31.TabIndex = 2;
		this.label31.Text = "s";
		this.numMaxLoadUrl.Location = new System.Drawing.Point(166, 29);
		this.numMaxLoadUrl.Maximum = new decimal(new int[4] { 900, 0, 0, 0 });
		this.numMaxLoadUrl.Name = "numMaxLoadUrl";
		this.numMaxLoadUrl.Size = new System.Drawing.Size(47, 20);
		this.numMaxLoadUrl.TabIndex = 1;
		this.numMaxLoadUrl.Value = new decimal(new int[4] { 240, 0, 0, 0 });
		this.numMaxLoadUrl.ValueChanged += new System.EventHandler(numMaxLoadUrl_ValueChanged);
		this.label30.AutoSize = true;
		this.label30.Location = new System.Drawing.Point(6, 32);
		this.label30.Name = "label30";
		this.label30.Size = new System.Drawing.Size(123, 13);
		this.label30.TabIndex = 0;
		this.label30.Text = "Max time load Offer URL";
		this.groupBox9.Controls.Add(this.c_fake4g);
		this.groupBox9.Controls.Add(this.cbHideIDFA);
		this.groupBox9.Controls.Add(this.lbFakeDevice);
		this.groupBox9.Controls.Add(this.combMaxVer);
		this.groupBox9.Controls.Add(this.label136);
		this.groupBox9.Controls.Add(this.combMinVer);
		this.groupBox9.Controls.Add(this.c_fakescreen);
		this.groupBox9.Controls.Add(this.label37);
		this.groupBox9.Controls.Add(this.button13);
		this.groupBox9.Location = new System.Drawing.Point(10, 150);
		this.groupBox9.Name = "groupBox9";
		this.groupBox9.Size = new System.Drawing.Size(329, 140);
		this.groupBox9.TabIndex = 15;
		this.groupBox9.TabStop = false;
		this.groupBox9.Text = "Fake Device Setting";
		this.c_fake4g.AutoSize = true;
		this.c_fake4g.Checked = true;
		this.c_fake4g.CheckState = System.Windows.Forms.CheckState.Checked;
		this.c_fake4g.Location = new System.Drawing.Point(129, 66);
		this.c_fake4g.Name = "c_fake4g";
		this.c_fake4g.Size = new System.Drawing.Size(67, 17);
		this.c_fake4g.TabIndex = 49;
		this.c_fake4g.Text = "Fake 4G";
		this.c_fake4g.UseVisualStyleBackColor = true;
		this.c_fake4g.CheckedChanged += new System.EventHandler(c_fake4g_CheckedChanged);
		this.cbHideIDFA.AutoSize = true;
		this.cbHideIDFA.Location = new System.Drawing.Point(213, 30);
		this.cbHideIDFA.Name = "cbHideIDFA";
		this.cbHideIDFA.Size = new System.Drawing.Size(109, 17);
		this.cbHideIDFA.TabIndex = 48;
		this.cbHideIDFA.Text = "IOS 14 hide IDFA";
		this.cbHideIDFA.UseVisualStyleBackColor = true;
		this.cbHideIDFA.Visible = false;
		this.cbHideIDFA.CheckedChanged += new System.EventHandler(cbHideIDFA_CheckedChanged);
		this.lbFakeDevice.AutoSize = true;
		this.lbFakeDevice.Location = new System.Drawing.Point(8, 101);
		this.lbFakeDevice.Name = "lbFakeDevice";
		this.lbFakeDevice.Size = new System.Drawing.Size(0, 13);
		this.lbFakeDevice.TabIndex = 47;
		this.combMaxVer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combMaxVer.FormattingEnabled = true;
		this.combMaxVer.Items.AddRange(new object[21]
		{
			"16.0", "16.1", "16.2", "16.3", "16.4", "16.5", "16.6", "16.7", "17.0", "17.1",
			"17.2", "17.3", "17.4", "17.5", "17.6", "17.7", "18.0", "18.1", "18.2", "18.3",
			"18.4"
		});
		this.combMaxVer.Location = new System.Drawing.Point(71, 64);
		this.combMaxVer.Name = "combMaxVer";
		this.combMaxVer.Size = new System.Drawing.Size(50, 21);
		this.combMaxVer.TabIndex = 46;
		this.combMaxVer.SelectedIndexChanged += new System.EventHandler(comboBox1_SelectedIndexChanged);
		this.label136.AutoSize = true;
		this.label136.Location = new System.Drawing.Point(7, 67);
		this.label136.Name = "label136";
		this.label136.Size = new System.Drawing.Size(64, 13);
		this.label136.TabIndex = 45;
		this.label136.Text = "Max version";
		this.combMinVer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combMinVer.FormattingEnabled = true;
		this.combMinVer.Items.AddRange(new object[21]
		{
			"16.0", "16.1", "16.2", "16.3", "16.4", "16.5", "16.6", "16.7", "17.0", "17.1",
			"17.2", "17.3", "17.4", "17.5", "17.6", "17.7", "18.0", "18.1", "18.2", "18.3",
			"18.4"
		});
		this.combMinVer.Location = new System.Drawing.Point(71, 28);
		this.combMinVer.Name = "combMinVer";
		this.combMinVer.Size = new System.Drawing.Size(50, 21);
		this.combMinVer.TabIndex = 44;
		this.combMinVer.SelectedIndexChanged += new System.EventHandler(combMinVer_SelectedIndexChanged);
		this.c_fakescreen.AutoSize = true;
		this.c_fakescreen.Location = new System.Drawing.Point(129, 30);
		this.c_fakescreen.Name = "c_fakescreen";
		this.c_fakescreen.Size = new System.Drawing.Size(85, 17);
		this.c_fakescreen.TabIndex = 35;
		this.c_fakescreen.Text = "Fake screen";
		this.c_fakescreen.UseVisualStyleBackColor = true;
		this.c_fakescreen.Visible = false;
		this.c_fakescreen.CheckedChanged += new System.EventHandler(c_fakescreen_CheckedChanged);
		this.label37.AutoSize = true;
		this.label37.Location = new System.Drawing.Point(7, 31);
		this.label37.Name = "label37";
		this.label37.Size = new System.Drawing.Size(61, 13);
		this.label37.TabIndex = 33;
		this.label37.Text = "Min version";
		this.button13.Location = new System.Drawing.Point(213, 60);
		this.button13.Name = "button13";
		this.button13.Size = new System.Drawing.Size(107, 26);
		this.button13.TabIndex = 27;
		this.button13.Text = "Change Info";
		this.button13.UseVisualStyleBackColor = true;
		this.button13.Click += new System.EventHandler(button13_Click);
		this.tabScript.Controls.Add(this.tabControl1);
		this.tabScript.Location = new System.Drawing.Point(4, 22);
		this.tabScript.Name = "tabScript";
		this.tabScript.Padding = new System.Windows.Forms.Padding(3);
		this.tabScript.Size = new System.Drawing.Size(582, 296);
		this.tabScript.TabIndex = 7;
		this.tabScript.Text = "Script";
		this.tabScript.UseVisualStyleBackColor = true;
		this.tabPage10.Controls.Add(this.button63);
		this.tabPage10.Controls.Add(this.dataWin1);
		this.tabPage10.Controls.Add(this.btnImportAllSetting);
		this.tabPage10.Controls.Add(this.btnExportAllSetting);
		this.tabPage10.Controls.Add(this.button59);
		this.tabPage10.Controls.Add(this.button58);
		this.tabPage10.Location = new System.Drawing.Point(4, 22);
		this.tabPage10.Name = "tabPage10";
		this.tabPage10.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage10.Size = new System.Drawing.Size(582, 296);
		this.tabPage10.TabIndex = 9;
		this.tabPage10.Text = "ExSetting";
		this.tabPage10.UseVisualStyleBackColor = true;
		this.button63.Location = new System.Drawing.Point(277, 201);
		this.button63.Name = "button63";
		this.button63.Size = new System.Drawing.Size(132, 23);
		this.button63.TabIndex = 70;
		this.button63.Text = "Unload Daemon";
		this.button63.UseVisualStyleBackColor = true;
		this.button63.Click += new System.EventHandler(button63_Click);
		this.dataWin1.AllowUserToAddRows = false;
		this.dataWin1.AllowUserToDeleteRows = false;
		this.dataWin1.AllowUserToResizeColumns = false;
		this.dataWin1.AllowUserToResizeRows = false;
		this.dataWin1.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataWin1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.dataWin1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataWin1.Columns.AddRange(this.dataGridViewCheckBoxColumn1, this.dataGridViewTextBoxColumn1);
		this.dataWin1.Location = new System.Drawing.Point(427, 13);
		this.dataWin1.Name = "dataWin1";
		this.dataWin1.RowHeadersVisible = false;
		this.dataWin1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this.dataWin1.Size = new System.Drawing.Size(149, 277);
		this.dataWin1.TabIndex = 56;
		this.dataGridViewCheckBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.dataGridViewCheckBoxColumn1.HeaderText = "";
		this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
		this.dataGridViewCheckBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridViewCheckBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.dataGridViewCheckBoxColumn1.Width = 20;
		this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.dataGridViewTextBoxColumn1.HeaderText = "Device";
		this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		this.btnImportAllSetting.Location = new System.Drawing.Point(277, 125);
		this.btnImportAllSetting.Name = "btnImportAllSetting";
		this.btnImportAllSetting.Size = new System.Drawing.Size(132, 52);
		this.btnImportAllSetting.TabIndex = 5;
		this.btnImportAllSetting.Text = "Import All Setting";
		this.btnImportAllSetting.UseVisualStyleBackColor = true;
		this.btnImportAllSetting.Click += new System.EventHandler(btnImportAllSetting_Click);
		this.btnExportAllSetting.Location = new System.Drawing.Point(277, 56);
		this.btnExportAllSetting.Name = "btnExportAllSetting";
		this.btnExportAllSetting.Size = new System.Drawing.Size(132, 52);
		this.btnExportAllSetting.TabIndex = 0;
		this.btnExportAllSetting.Text = "Export All Setting";
		this.btnExportAllSetting.UseVisualStyleBackColor = true;
		this.btnExportAllSetting.Click += new System.EventHandler(btnExportAllSetting_Click);
		this.button59.Location = new System.Drawing.Point(277, 259);
		this.button59.Name = "button59";
		this.button59.Size = new System.Drawing.Size(132, 23);
		this.button59.TabIndex = 63;
		this.button59.Text = "Respring Selected";
		this.button59.UseVisualStyleBackColor = true;
		this.button59.Click += new System.EventHandler(button59_Click);
		this.button58.Location = new System.Drawing.Point(277, 230);
		this.button58.Name = "button58";
		this.button58.Size = new System.Drawing.Size(132, 23);
		this.button58.TabIndex = 62;
		this.button58.Text = "Reload Daemon";
		this.button58.UseVisualStyleBackColor = true;
		this.button58.Click += new System.EventHandler(button58_Click_1);
		this.groupBox12.Controls.Add(this.button55);
		this.groupBox12.Controls.Add(this.button46);
		this.groupBox12.Controls.Add(this.button28);
		this.groupBox12.Controls.Add(this.label130);
		this.groupBox12.Controls.Add(this.cbiPhoneModel);
		this.groupBox12.Controls.Add(this.cbiPadModel);
		this.groupBox12.Location = new System.Drawing.Point(345, 225);
		this.groupBox12.Name = "groupBox12";
		this.groupBox12.Size = new System.Drawing.Size(227, 116);
		this.groupBox12.TabIndex = 16;
		this.groupBox12.TabStop = false;
		this.groupBox12.Text = "Old Device Setting";
		this.button55.Location = new System.Drawing.Point(6, 83);
		this.button55.Name = "button55";
		this.button55.Size = new System.Drawing.Size(73, 23);
		this.button55.TabIndex = 54;
		this.button55.Text = "Change";
		this.button55.UseVisualStyleBackColor = true;
		this.button55.Click += new System.EventHandler(button55_Click);
		this.button46.Location = new System.Drawing.Point(6, 50);
		this.button46.Name = "button46";
		this.button46.Size = new System.Drawing.Size(73, 23);
		this.button46.TabIndex = 38;
		this.button46.Text = "Import file";
		this.button46.UseVisualStyleBackColor = true;
		this.button46.Click += new System.EventHandler(button46_Click);
		this.button28.Location = new System.Drawing.Point(145, 83);
		this.button28.Name = "button28";
		this.button28.Size = new System.Drawing.Size(73, 23);
		this.button28.TabIndex = 36;
		this.button28.Text = "Old device from Server";
		this.button28.UseVisualStyleBackColor = true;
		this.button28.Visible = false;
		this.button28.Click += new System.EventHandler(button28_Click_1);
		this.label130.AutoSize = true;
		this.label130.Location = new System.Drawing.Point(85, 55);
		this.label130.Name = "label130";
		this.label130.Size = new System.Drawing.Size(47, 13);
		this.label130.TabIndex = 37;
		this.label130.Text = "Count: 0";
		this.cbiPhoneModel.AutoSize = true;
		this.cbiPhoneModel.Checked = true;
		this.cbiPhoneModel.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbiPhoneModel.Location = new System.Drawing.Point(10, 24);
		this.cbiPhoneModel.Name = "cbiPhoneModel";
		this.cbiPhoneModel.Size = new System.Drawing.Size(59, 17);
		this.cbiPhoneModel.TabIndex = 3;
		this.cbiPhoneModel.Text = "iPhone";
		this.cbiPhoneModel.UseVisualStyleBackColor = true;
		this.cbiPhoneModel.Visible = false;
		this.cbiPhoneModel.CheckedChanged += new System.EventHandler(cbiPhoneModel_CheckedChanged);
		this.cbiPadModel.AutoSize = true;
		this.cbiPadModel.Location = new System.Drawing.Point(75, 24);
		this.cbiPadModel.Name = "cbiPadModel";
		this.cbiPadModel.Size = new System.Drawing.Size(47, 17);
		this.cbiPadModel.TabIndex = 2;
		this.cbiPadModel.Text = "iPad";
		this.cbiPadModel.UseVisualStyleBackColor = true;
		this.cbiPadModel.Visible = false;
		this.cbiPadModel.CheckedChanged += new System.EventHandler(cbiPadModel_CheckedChanged);
		this.checkAppWrong.AutoSize = true;
		this.checkAppWrong.Location = new System.Drawing.Point(6, 44);
		this.checkAppWrong.Name = "checkAppWrong";
		this.checkAppWrong.Size = new System.Drawing.Size(225, 17);
		this.checkAppWrong.TabIndex = 6;
		this.checkAppWrong.Text = "Hiện thông báo khi ứng dụng không đúng";
		this.checkAppWrong.UseVisualStyleBackColor = true;
		this.checkAppWrong.CheckedChanged += new System.EventHandler(checkAppWrong_CheckedChanged);
		this.label32.AutoSize = true;
		this.label32.Location = new System.Drawing.Point(286, 14);
		this.label32.Name = "label32";
		this.label32.Size = new System.Drawing.Size(25, 13);
		this.label32.TabIndex = 5;
		this.label32.Text = "Lần";
		this.label32.Visible = false;
		this.numLimitWrong.Location = new System.Drawing.Point(225, 12);
		this.numLimitWrong.Name = "numLimitWrong";
		this.numLimitWrong.Size = new System.Drawing.Size(55, 20);
		this.numLimitWrong.TabIndex = 4;
		this.numLimitWrong.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		this.numLimitWrong.Visible = false;
		this.numLimitWrong.ValueChanged += new System.EventHandler(numericUpDown5_ValueChanged);
		this.checkStopWhenWrong.AutoSize = true;
		this.checkStopWhenWrong.Location = new System.Drawing.Point(6, 13);
		this.checkStopWhenWrong.Name = "checkStopWhenWrong";
		this.checkStopWhenWrong.Size = new System.Drawing.Size(220, 17);
		this.checkStopWhenWrong.TabIndex = 3;
		this.checkStopWhenWrong.Text = "Tự động Stop offer không vào AppStore ";
		this.checkStopWhenWrong.UseVisualStyleBackColor = true;
		this.checkStopWhenWrong.Visible = false;
		this.checkStopWhenWrong.CheckedChanged += new System.EventHandler(checkBox4_CheckedChanged);
		this.button62.Location = new System.Drawing.Point(404, 171);
		this.button62.Name = "button62";
		this.button62.Size = new System.Drawing.Size(132, 37);
		this.button62.TabIndex = 69;
		this.button62.Text = "Disable Shadowrocket";
		this.button62.UseVisualStyleBackColor = true;
		this.button62.Click += new System.EventHandler(button62_Click_1);
		this.btInstallDeb2.Enabled = false;
		this.btInstallDeb2.Location = new System.Drawing.Point(420, 65);
		this.btInstallDeb2.Name = "btInstallDeb2";
		this.btInstallDeb2.Size = new System.Drawing.Size(132, 27);
		this.btInstallDeb2.TabIndex = 68;
		this.btInstallDeb2.Text = "Install App";
		this.btInstallDeb2.UseVisualStyleBackColor = true;
		this.btInstallDeb2.Click += new System.EventHandler(button62_Click);
		this.numDeviceImport.Location = new System.Drawing.Point(210, 100);
		this.numDeviceImport.Maximum = new decimal(new int[4] { 50, 0, 0, 0 });
		this.numDeviceImport.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numDeviceImport.Name = "numDeviceImport";
		this.numDeviceImport.Size = new System.Drawing.Size(50, 20);
		this.numDeviceImport.TabIndex = 67;
		this.numDeviceImport.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		this.label73.AutoSize = true;
		this.label73.Location = new System.Drawing.Point(84, 102);
		this.label73.Name = "label73";
		this.label73.Size = new System.Drawing.Size(120, 13);
		this.label73.TabIndex = 66;
		this.label73.Text = "Số lượng máy cài 1 lượt:";
		this.label72.AutoSize = true;
		this.label72.Location = new System.Drawing.Point(84, 72);
		this.label72.Name = "label72";
		this.label72.Size = new System.Drawing.Size(53, 13);
		this.label72.TabIndex = 27;
		this.label72.Text = "Install File";
		this.cbFileInstall.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbFileInstall.FormattingEnabled = true;
		this.cbFileInstall.Location = new System.Drawing.Point(138, 69);
		this.cbFileInstall.Name = "cbFileInstall";
		this.cbFileInstall.Size = new System.Drawing.Size(276, 21);
		this.cbFileInstall.TabIndex = 65;
		this.cbFileInstall.Click += new System.EventHandler(cbFileInstall_Click);
		this.button30.Location = new System.Drawing.Point(404, 128);
		this.button30.Name = "button30";
		this.button30.Size = new System.Drawing.Size(132, 37);
		this.button30.TabIndex = 64;
		this.button30.Text = "Update list Apps";
		this.button30.UseVisualStyleBackColor = true;
		this.button30.Click += new System.EventHandler(button30_Click_2);
		this.button57.Location = new System.Drawing.Point(285, 171);
		this.button57.Name = "button57";
		this.button57.Size = new System.Drawing.Size(113, 37);
		this.button57.TabIndex = 61;
		this.button57.Text = "Set Other Proxy";
		this.button57.UseVisualStyleBackColor = true;
		this.button57.Click += new System.EventHandler(button57_Click);
		this.btInstallDeb.Enabled = false;
		this.btInstallDeb.Location = new System.Drawing.Point(276, 95);
		this.btInstallDeb.Name = "btInstallDeb";
		this.btInstallDeb.Size = new System.Drawing.Size(276, 27);
		this.btInstallDeb.TabIndex = 60;
		this.btInstallDeb.Text = "Install App to Selected device";
		this.btInstallDeb.UseVisualStyleBackColor = true;
		this.btInstallDeb.Click += new System.EventHandler(button30_Click_1);
		this.button5.Location = new System.Drawing.Point(119, 304);
		this.button5.Name = "button5";
		this.button5.Size = new System.Drawing.Size(101, 37);
		this.button5.TabIndex = 59;
		this.button5.Text = "STOP RRS ALL";
		this.button5.UseVisualStyleBackColor = true;
		this.button5.Click += new System.EventHandler(button5_Click_1);
		this.button6.Location = new System.Drawing.Point(224, 304);
		this.button6.Name = "button6";
		this.button6.Size = new System.Drawing.Size(101, 37);
		this.button6.TabIndex = 58;
		this.button6.Text = "RESET RRS ALL";
		this.button6.UseVisualStyleBackColor = true;
		this.button6.Click += new System.EventHandler(button6_Click_1);
		this.button7.Location = new System.Drawing.Point(15, 304);
		this.button7.Name = "button7";
		this.button7.Size = new System.Drawing.Size(101, 37);
		this.button7.TabIndex = 57;
		this.button7.Text = "START RRS ALL";
		this.button7.UseVisualStyleBackColor = true;
		this.button7.Click += new System.EventHandler(button7_Click);
		this.button4.Location = new System.Drawing.Point(214, 171);
		this.button4.Name = "button4";
		this.button4.Size = new System.Drawing.Size(65, 37);
		this.button4.TabIndex = 55;
		this.button4.Text = "Set Micro";
		this.button4.UseVisualStyleBackColor = true;
		this.button4.Click += new System.EventHandler(button4_Click_1);
		this.button51.Location = new System.Drawing.Point(285, 128);
		this.button51.Name = "button51";
		this.button51.Size = new System.Drawing.Size(113, 37);
		this.button51.TabIndex = 54;
		this.button51.Text = "Set Other Setting";
		this.button51.UseVisualStyleBackColor = true;
		this.button51.Click += new System.EventHandler(button51_Click);
		this.button50.Location = new System.Drawing.Point(143, 171);
		this.button50.Name = "button50";
		this.button50.Size = new System.Drawing.Size(65, 37);
		this.button50.TabIndex = 53;
		this.button50.Text = "Set Vip72";
		this.button50.UseVisualStyleBackColor = true;
		this.button50.Click += new System.EventHandler(button50_Click);
		this.button49.Location = new System.Drawing.Point(72, 171);
		this.button49.Name = "button49";
		this.button49.Size = new System.Drawing.Size(65, 37);
		this.button49.TabIndex = 52;
		this.button49.Text = "Set SSH";
		this.button49.UseVisualStyleBackColor = true;
		this.button49.Click += new System.EventHandler(button49_Click);
		this.button48.Location = new System.Drawing.Point(177, 128);
		this.button48.Name = "button48";
		this.button48.Size = new System.Drawing.Size(102, 37);
		this.button48.TabIndex = 51;
		this.button48.Text = "Set Offer List";
		this.button48.UseVisualStyleBackColor = true;
		this.button48.Click += new System.EventHandler(button48_Click);
		this.button54.Location = new System.Drawing.Point(120, 261);
		this.button54.Name = "button54";
		this.button54.Size = new System.Drawing.Size(101, 37);
		this.button54.TabIndex = 18;
		this.button54.Text = "STOP ALL";
		this.button54.UseVisualStyleBackColor = true;
		this.button54.Click += new System.EventHandler(btnStopAll_Click);
		this.button53.Location = new System.Drawing.Point(224, 261);
		this.button53.Name = "button53";
		this.button53.Size = new System.Drawing.Size(101, 37);
		this.button53.TabIndex = 16;
		this.button53.Text = "RESET ALL";
		this.button53.UseVisualStyleBackColor = true;
		this.button53.Click += new System.EventHandler(btnResetAll_Click);
		this.button52.Location = new System.Drawing.Point(15, 261);
		this.button52.Name = "button52";
		this.button52.Size = new System.Drawing.Size(101, 37);
		this.button52.TabIndex = 15;
		this.button52.Text = "START ALL";
		this.button52.UseVisualStyleBackColor = true;
		this.button52.Click += new System.EventHandler(btnSartAll_Click);
		this.button47.Location = new System.Drawing.Point(71, 128);
		this.button47.Name = "button47";
		this.button47.Size = new System.Drawing.Size(100, 37);
		this.button47.TabIndex = 10;
		this.button47.Text = "Set All Setting";
		this.button47.UseVisualStyleBackColor = true;
		this.button47.Click += new System.EventHandler(btnSetAllSetting_Click);
		this.tabControl3.Controls.Add(this.tabAutoleadManager);
		this.tabControl3.Controls.Add(this.tabRRSManager);
		this.tabControl3.Controls.Add(this.tabSplit);
		this.tabControl3.Controls.Add(this.tabSelectRRS);
		this.tabControl3.Controls.Add(this.tabWipeSetting);
		this.tabControl3.Location = new System.Drawing.Point(2, 1);
		this.tabControl3.Name = "tabControl3";
		this.tabControl3.SelectedIndex = 0;
		this.tabControl3.Size = new System.Drawing.Size(576, 344);
		this.tabControl3.TabIndex = 0;
		this.tabControl3.Visible = false;
		this.tabControl3.SelectedIndexChanged += new System.EventHandler(tabControl3_SelectedIndexChanged);
		this.tabAutoleadManager.Controls.Add(this.button12);
		this.tabAutoleadManager.Controls.Add(this.groupBox11);
		this.tabAutoleadManager.Controls.Add(this.dataWinAutolead);
		this.tabAutoleadManager.Controls.Add(this.button18);
		this.tabAutoleadManager.Controls.Add(this.button20);
		this.tabAutoleadManager.Controls.Add(this.button11);
		this.tabAutoleadManager.Controls.Add(this.button21);
		this.tabAutoleadManager.Controls.Add(this.button9);
		this.tabAutoleadManager.Controls.Add(this.button10);
		this.tabAutoleadManager.Controls.Add(this.listView3);
		this.tabAutoleadManager.Location = new System.Drawing.Point(4, 22);
		this.tabAutoleadManager.Name = "tabAutoleadManager";
		this.tabAutoleadManager.Padding = new System.Windows.Forms.Padding(3);
		this.tabAutoleadManager.Size = new System.Drawing.Size(568, 318);
		this.tabAutoleadManager.TabIndex = 5;
		this.tabAutoleadManager.Text = "Autolead Manager";
		this.tabAutoleadManager.UseVisualStyleBackColor = true;
		this.button12.Location = new System.Drawing.Point(423, 153);
		this.button12.Name = "button12";
		this.button12.Size = new System.Drawing.Size(54, 26);
		this.button12.TabIndex = 8;
		this.button12.Text = "Add";
		this.button12.UseVisualStyleBackColor = true;
		this.button12.Click += new System.EventHandler(button12_Click);
		this.groupBox11.Controls.Add(this.txtOffRefGl);
		this.groupBox11.Controls.Add(this.label62);
		this.groupBox11.Controls.Add(this.button23);
		this.groupBox11.Controls.Add(this.txtOffPackageGl);
		this.groupBox11.Controls.Add(this.label14);
		this.groupBox11.Controls.Add(this.numOffTime4Gl);
		this.groupBox11.Controls.Add(this.label65);
		this.groupBox11.Controls.Add(this.label68);
		this.groupBox11.Controls.Add(this.label69);
		this.groupBox11.Controls.Add(this.numOffTime3Gl);
		this.groupBox11.Controls.Add(this.combOffAppGl);
		this.groupBox11.Controls.Add(this.txtOffNameGl);
		this.groupBox11.Controls.Add(this.label81);
		this.groupBox11.Controls.Add(this.label84);
		this.groupBox11.Controls.Add(this.numOffTime2Gl);
		this.groupBox11.Controls.Add(this.checkOffEnableGl);
		this.groupBox11.Controls.Add(this.checkOffRandomGl);
		this.groupBox11.Controls.Add(this.txtOffUrlGl);
		this.groupBox11.Controls.Add(this.label82);
		this.groupBox11.Controls.Add(this.label67);
		this.groupBox11.Controls.Add(this.numOffTime1Gl);
		this.groupBox11.Location = new System.Drawing.Point(6, 144);
		this.groupBox11.Name = "groupBox11";
		this.groupBox11.Size = new System.Drawing.Size(411, 131);
		this.groupBox11.TabIndex = 58;
		this.groupBox11.TabStop = false;
		this.groupBox11.Text = "Offer item";
		this.txtOffRefGl.Location = new System.Drawing.Point(73, 62);
		this.txtOffRefGl.Multiline = true;
		this.txtOffRefGl.Name = "txtOffRefGl";
		this.txtOffRefGl.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this.txtOffRefGl.Size = new System.Drawing.Size(164, 34);
		this.txtOffRefGl.TabIndex = 61;
		this.label62.AutoSize = true;
		this.label62.Location = new System.Drawing.Point(6, 64);
		this.label62.Name = "label62";
		this.label62.Size = new System.Drawing.Size(69, 13);
		this.label62.TabIndex = 60;
		this.label62.Text = "Domain host:";
		this.button23.Location = new System.Drawing.Point(72, 98);
		this.button23.Name = "button23";
		this.button23.Size = new System.Drawing.Size(65, 26);
		this.button23.TabIndex = 59;
		this.button23.Text = "Save";
		this.button23.UseVisualStyleBackColor = true;
		this.button23.Click += new System.EventHandler(button23_Click_1);
		this.txtOffPackageGl.AutoSize = true;
		this.txtOffPackageGl.Location = new System.Drawing.Point(199, 132);
		this.txtOffPackageGl.Name = "txtOffPackageGl";
		this.txtOffPackageGl.Size = new System.Drawing.Size(0, 13);
		this.txtOffPackageGl.TabIndex = 46;
		this.label14.AutoSize = true;
		this.label14.Location = new System.Drawing.Point(397, 16);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(12, 13);
		this.label14.TabIndex = 47;
		this.label14.Text = "s";
		this.numOffTime4Gl.Location = new System.Drawing.Point(357, 99);
		this.numOffTime4Gl.Maximum = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.numOffTime4Gl.Name = "numOffTime4Gl";
		this.numOffTime4Gl.Size = new System.Drawing.Size(37, 20);
		this.numOffTime4Gl.TabIndex = 38;
		this.numOffTime4Gl.Value = new decimal(new int[4] { 30, 0, 0, 0 });
		this.label65.AutoSize = true;
		this.label65.Location = new System.Drawing.Point(397, 43);
		this.label65.Name = "label65";
		this.label65.Size = new System.Drawing.Size(12, 13);
		this.label65.TabIndex = 45;
		this.label65.Text = "s";
		this.label68.AutoSize = true;
		this.label68.Location = new System.Drawing.Point(397, 101);
		this.label68.Name = "label68";
		this.label68.Size = new System.Drawing.Size(12, 13);
		this.label68.TabIndex = 37;
		this.label68.Text = "s";
		this.label69.AutoSize = true;
		this.label69.Location = new System.Drawing.Point(245, 101);
		this.label69.Name = "label69";
		this.label69.Size = new System.Drawing.Size(88, 13);
		this.label69.TabIndex = 35;
		this.label69.Text = "Tg mở ứng dụng:";
		this.numOffTime3Gl.Enabled = false;
		this.numOffTime3Gl.Location = new System.Drawing.Point(357, 41);
		this.numOffTime3Gl.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		this.numOffTime3Gl.Name = "numOffTime3Gl";
		this.numOffTime3Gl.Size = new System.Drawing.Size(37, 20);
		this.numOffTime3Gl.TabIndex = 44;
		this.numOffTime3Gl.Value = new decimal(new int[4] { 25, 0, 0, 0 });
		this.combOffAppGl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combOffAppGl.FormattingEnabled = true;
		this.combOffAppGl.Location = new System.Drawing.Point(296, 70);
		this.combOffAppGl.Name = "combOffAppGl";
		this.combOffAppGl.Size = new System.Drawing.Size(109, 21);
		this.combOffAppGl.Sorted = true;
		this.combOffAppGl.TabIndex = 34;
		this.combOffAppGl.SelectedIndexChanged += new System.EventHandler(combOffAppGl_SelectedIndexChanged);
		this.txtOffNameGl.Location = new System.Drawing.Point(73, 14);
		this.txtOffNameGl.Name = "txtOffNameGl";
		this.txtOffNameGl.Size = new System.Drawing.Size(103, 20);
		this.txtOffNameGl.TabIndex = 29;
		this.label81.AutoSize = true;
		this.label81.Location = new System.Drawing.Point(245, 73);
		this.label81.Name = "label81";
		this.label81.Size = new System.Drawing.Size(51, 13);
		this.label81.TabIndex = 33;
		this.label81.Text = "Tên App:";
		this.label84.AutoSize = true;
		this.label84.Location = new System.Drawing.Point(7, 17);
		this.label84.Name = "label84";
		this.label84.Size = new System.Drawing.Size(62, 13);
		this.label84.TabIndex = 28;
		this.label84.Text = "Offer name:";
		this.numOffTime2Gl.Enabled = false;
		this.numOffTime2Gl.Location = new System.Drawing.Point(314, 41);
		this.numOffTime2Gl.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		this.numOffTime2Gl.Name = "numOffTime2Gl";
		this.numOffTime2Gl.Size = new System.Drawing.Size(37, 20);
		this.numOffTime2Gl.TabIndex = 42;
		this.numOffTime2Gl.Value = new decimal(new int[4] { 15, 0, 0, 0 });
		this.checkOffEnableGl.AutoSize = true;
		this.checkOffEnableGl.Location = new System.Drawing.Point(182, 16);
		this.checkOffEnableGl.Name = "checkOffEnableGl";
		this.checkOffEnableGl.Size = new System.Drawing.Size(59, 17);
		this.checkOffEnableGl.TabIndex = 30;
		this.checkOffEnableGl.Text = "Enable";
		this.checkOffEnableGl.UseVisualStyleBackColor = true;
		this.checkOffRandomGl.AutoSize = true;
		this.checkOffRandomGl.Checked = true;
		this.checkOffRandomGl.CheckState = System.Windows.Forms.CheckState.Checked;
		this.checkOffRandomGl.Location = new System.Drawing.Point(248, 42);
		this.checkOffRandomGl.Name = "checkOffRandomGl";
		this.checkOffRandomGl.Size = new System.Drawing.Size(66, 17);
		this.checkOffRandomGl.TabIndex = 41;
		this.checkOffRandomGl.Text = "Random";
		this.checkOffRandomGl.UseVisualStyleBackColor = true;
		this.txtOffUrlGl.Location = new System.Drawing.Point(73, 37);
		this.txtOffUrlGl.Name = "txtOffUrlGl";
		this.txtOffUrlGl.Size = new System.Drawing.Size(164, 20);
		this.txtOffUrlGl.TabIndex = 32;
		this.label82.AutoSize = true;
		this.label82.Location = new System.Drawing.Point(6, 40);
		this.label82.Name = "label82";
		this.label82.Size = new System.Drawing.Size(58, 13);
		this.label82.TabIndex = 31;
		this.label82.Text = "Offer URL:";
		this.label67.AutoSize = true;
		this.label67.Location = new System.Drawing.Point(245, 15);
		this.label67.Name = "label67";
		this.label67.Size = new System.Drawing.Size(87, 13);
		this.label67.TabIndex = 39;
		this.label67.Text = "Tg mở AppStore:";
		this.numOffTime1Gl.Location = new System.Drawing.Point(357, 14);
		this.numOffTime1Gl.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
		this.numOffTime1Gl.Name = "numOffTime1Gl";
		this.numOffTime1Gl.Size = new System.Drawing.Size(37, 20);
		this.numOffTime1Gl.TabIndex = 40;
		this.numOffTime1Gl.Value = new decimal(new int[4] { 15, 0, 0, 0 });
		this.dataWinAutolead.AllowUserToAddRows = false;
		this.dataWinAutolead.AllowUserToDeleteRows = false;
		this.dataWinAutolead.AllowUserToResizeColumns = false;
		this.dataWinAutolead.AllowUserToResizeRows = false;
		this.dataWinAutolead.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataWinAutolead.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dataWinAutolead.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.dataWinAutolead.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataWinAutolead.Columns.AddRange(this.dataGridViewCheckBoxColumn2, this.dataGridViewTextBoxColumn2);
		this.dataWinAutolead.Location = new System.Drawing.Point(482, 3);
		this.dataWinAutolead.Name = "dataWinAutolead";
		this.dataWinAutolead.RowHeadersVisible = false;
		this.dataWinAutolead.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this.dataWinAutolead.Size = new System.Drawing.Size(81, 309);
		this.dataWinAutolead.TabIndex = 57;
		this.dataGridViewCheckBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.dataGridViewCheckBoxColumn2.HeaderText = "";
		this.dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2";
		this.dataGridViewCheckBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridViewCheckBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.dataGridViewCheckBoxColumn2.Width = 20;
		this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.dataGridViewTextBoxColumn2.HeaderText = "Device";
		this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
		this.button18.Location = new System.Drawing.Point(175, 280);
		this.button18.Name = "button18";
		this.button18.Size = new System.Drawing.Size(90, 32);
		this.button18.TabIndex = 21;
		this.button18.Text = "STOP ALL";
		this.button18.UseVisualStyleBackColor = true;
		this.button18.Click += new System.EventHandler(button18_Click_1);
		this.button20.Location = new System.Drawing.Point(271, 280);
		this.button20.Name = "button20";
		this.button20.Size = new System.Drawing.Size(90, 32);
		this.button20.TabIndex = 20;
		this.button20.Text = "RESET ALL";
		this.button20.UseVisualStyleBackColor = true;
		this.button20.Click += new System.EventHandler(button20_Click);
		this.button11.Location = new System.Drawing.Point(423, 185);
		this.button11.Name = "button11";
		this.button11.Size = new System.Drawing.Size(54, 26);
		this.button11.TabIndex = 9;
		this.button11.Text = "Edit";
		this.button11.UseVisualStyleBackColor = true;
		this.button11.Click += new System.EventHandler(button11_Click_1);
		this.button21.Location = new System.Drawing.Point(79, 280);
		this.button21.Name = "button21";
		this.button21.Size = new System.Drawing.Size(90, 32);
		this.button21.TabIndex = 19;
		this.button21.Text = "START ALL";
		this.button21.UseVisualStyleBackColor = true;
		this.button21.Click += new System.EventHandler(button21_Click_1);
		this.button9.Location = new System.Drawing.Point(423, 264);
		this.button9.Name = "button9";
		this.button9.Size = new System.Drawing.Size(54, 26);
		this.button9.TabIndex = 11;
		this.button9.Text = "Del All";
		this.button9.UseVisualStyleBackColor = true;
		this.button9.Click += new System.EventHandler(button9_Click);
		this.button10.Location = new System.Drawing.Point(423, 232);
		this.button10.Name = "button10";
		this.button10.Size = new System.Drawing.Size(54, 26);
		this.button10.TabIndex = 10;
		this.button10.Text = "Del";
		this.button10.UseVisualStyleBackColor = true;
		this.button10.Click += new System.EventHandler(button10_Click);
		this.listView3.BackColor = System.Drawing.SystemColors.Window;
		this.listView3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.listView3.CheckBoxes = true;
		this.listView3.Columns.AddRange(new System.Windows.Forms.ColumnHeader[5] { this.columnHeader5, this.columnHeader6, this.columnHeader17, this.columnHeader18, this.columnHeader19 });
		this.listView3.FullRowSelect = true;
		this.listView3.GridLines = true;
		this.listView3.HideSelection = false;
		this.listView3.Location = new System.Drawing.Point(4, 4);
		this.listView3.MultiSelect = false;
		this.listView3.Name = "listView3";
		this.listView3.Size = new System.Drawing.Size(471, 134);
		this.listView3.TabIndex = 4;
		this.listView3.UseCompatibleStateImageBehavior = false;
		this.listView3.View = System.Windows.Forms.View.Details;
		this.listView3.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(listView3_ItemCheck);
		this.listView3.SelectedIndexChanged += new System.EventHandler(listView3_SelectedIndexChanged);
		this.columnHeader5.Text = "Tên Offer";
		this.columnHeader5.Width = 90;
		this.columnHeader6.Text = "Link Offer";
		this.columnHeader6.Width = 130;
		this.columnHeader17.Text = "Ứng dụng";
		this.columnHeader17.Width = 90;
		this.columnHeader18.Text = "Open App";
		this.columnHeader19.Text = "Script";
		this.columnHeader19.Width = 90;
		this.tabRRSManager.Controls.Add(this.lbDayOld);
		this.tabRRSManager.Controls.Add(this.lbDayLimit);
		this.tabRRSManager.Controls.Add(this.checkRRSSSHLocal);
		this.tabRRSManager.Controls.Add(this.checkRRSSSHServer);
		this.tabRRSManager.Controls.Add(this.checkRRSDirect);
		this.tabRRSManager.Controls.Add(this.checkRRSManual);
		this.tabRRSManager.Controls.Add(this.label134);
		this.tabRRSManager.Controls.Add(this.label133);
		this.tabRRSManager.Controls.Add(this.numOldRRSDay);
		this.tabRRSManager.Controls.Add(this.label132);
		this.tabRRSManager.Controls.Add(this.numLimitRRS);
		this.tabRRSManager.Controls.Add(this.label83);
		this.tabRRSManager.Controls.Add(this.groupBox8);
		this.tabRRSManager.Controls.Add(this.button26);
		this.tabRRSManager.Controls.Add(this.dataAutoleadWin);
		this.tabRRSManager.Controls.Add(this.button2);
		this.tabRRSManager.Controls.Add(this.button3);
		this.tabRRSManager.Controls.Add(this.lbTotalRRSIP);
		this.tabRRSManager.Location = new System.Drawing.Point(4, 22);
		this.tabRRSManager.Name = "tabRRSManager";
		this.tabRRSManager.Padding = new System.Windows.Forms.Padding(3);
		this.tabRRSManager.Size = new System.Drawing.Size(568, 318);
		this.tabRRSManager.TabIndex = 4;
		this.tabRRSManager.Text = "RRS Manager";
		this.tabRRSManager.UseVisualStyleBackColor = true;
		this.lbDayOld.AutoSize = true;
		this.lbDayOld.Location = new System.Drawing.Point(414, 207);
		this.lbDayOld.Name = "lbDayOld";
		this.lbDayOld.Size = new System.Drawing.Size(0, 13);
		this.lbDayOld.TabIndex = 82;
		this.lbDayLimit.AutoSize = true;
		this.lbDayLimit.Location = new System.Drawing.Point(416, 159);
		this.lbDayLimit.Name = "lbDayLimit";
		this.lbDayLimit.Size = new System.Drawing.Size(0, 13);
		this.lbDayLimit.TabIndex = 81;
		this.checkRRSSSHLocal.AutoSize = true;
		this.checkRRSSSHLocal.Location = new System.Drawing.Point(32, 287);
		this.checkRRSSSHLocal.Name = "checkRRSSSHLocal";
		this.checkRRSSSHLocal.Size = new System.Drawing.Size(76, 17);
		this.checkRRSSSHLocal.TabIndex = 80;
		this.checkRRSSSHLocal.Text = "SSH Local";
		this.checkRRSSSHLocal.UseVisualStyleBackColor = true;
		this.checkRRSSSHServer.AutoSize = true;
		this.checkRRSSSHServer.Location = new System.Drawing.Point(119, 287);
		this.checkRRSSSHServer.Name = "checkRRSSSHServer";
		this.checkRRSSSHServer.Size = new System.Drawing.Size(81, 17);
		this.checkRRSSSHServer.TabIndex = 79;
		this.checkRRSSSHServer.Text = "SSH Server";
		this.checkRRSSSHServer.UseVisualStyleBackColor = true;
		this.checkRRSDirect.AutoSize = true;
		this.checkRRSDirect.Location = new System.Drawing.Point(207, 287);
		this.checkRRSDirect.Name = "checkRRSDirect";
		this.checkRRSDirect.Size = new System.Drawing.Size(82, 17);
		this.checkRRSDirect.TabIndex = 78;
		this.checkRRSDirect.Text = "Proxy Direct";
		this.checkRRSDirect.UseVisualStyleBackColor = true;
		this.checkRRSManual.AutoSize = true;
		this.checkRRSManual.Checked = true;
		this.checkRRSManual.Location = new System.Drawing.Point(299, 287);
		this.checkRRSManual.Name = "checkRRSManual";
		this.checkRRSManual.Size = new System.Drawing.Size(88, 17);
		this.checkRRSManual.TabIndex = 77;
		this.checkRRSManual.TabStop = true;
		this.checkRRSManual.Text = "Current Proxy";
		this.checkRRSManual.UseVisualStyleBackColor = true;
		this.label134.AutoSize = true;
		this.label134.Location = new System.Drawing.Point(530, 183);
		this.label134.Name = "label134";
		this.label134.Size = new System.Drawing.Size(29, 13);
		this.label134.TabIndex = 76;
		this.label134.Text = "days";
		this.label133.AutoSize = true;
		this.label133.Location = new System.Drawing.Point(530, 137);
		this.label133.Name = "label133";
		this.label133.Size = new System.Drawing.Size(29, 13);
		this.label133.TabIndex = 75;
		this.label133.Text = "days";
		this.numOldRRSDay.Location = new System.Drawing.Point(484, 181);
		this.numOldRRSDay.Maximum = new decimal(new int[4] { 30, 0, 0, 0 });
		this.numOldRRSDay.Minimum = new decimal(new int[4] { 7, 0, 0, 0 });
		this.numOldRRSDay.Name = "numOldRRSDay";
		this.numOldRRSDay.Size = new System.Drawing.Size(45, 20);
		this.numOldRRSDay.TabIndex = 73;
		this.numOldRRSDay.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.numOldRRSDay.ValueChanged += new System.EventHandler(numOldRRSDay_ValueChanged);
		this.label132.AutoSize = true;
		this.label132.Location = new System.Drawing.Point(416, 183);
		this.label132.Name = "label132";
		this.label132.Size = new System.Drawing.Size(67, 13);
		this.label132.TabIndex = 74;
		this.label132.Text = "Xóa RRS cũ";
		this.numLimitRRS.Location = new System.Drawing.Point(484, 135);
		this.numLimitRRS.Maximum = new decimal(new int[4] { 30, 0, 0, 0 });
		this.numLimitRRS.Name = "numLimitRRS";
		this.numLimitRRS.Size = new System.Drawing.Size(45, 20);
		this.numLimitRRS.TabIndex = 71;
		this.numLimitRRS.Value = new decimal(new int[4] { 2, 0, 0, 0 });
		this.numLimitRRS.ValueChanged += new System.EventHandler(numLimitRRS_ValueChanged);
		this.label83.AutoSize = true;
		this.label83.Location = new System.Drawing.Point(416, 137);
		this.label83.Name = "label83";
		this.label83.Size = new System.Drawing.Size(57, 13);
		this.label83.TabIndex = 72;
		this.label83.Text = "Limit RRS:";
		this.groupBox8.Controls.Add(this.label131);
		this.groupBox8.Controls.Add(this.txtDomainRRS);
		this.groupBox8.Controls.Add(this.button1);
		this.groupBox8.Location = new System.Drawing.Point(410, 6);
		this.groupBox8.Name = "groupBox8";
		this.groupBox8.Size = new System.Drawing.Size(149, 77);
		this.groupBox8.TabIndex = 67;
		this.groupBox8.TabStop = false;
		this.groupBox8.Text = "Private site";
		this.label131.AutoSize = true;
		this.label131.Location = new System.Drawing.Point(6, 19);
		this.label131.Name = "label131";
		this.label131.Size = new System.Drawing.Size(43, 13);
		this.label131.TabIndex = 68;
		this.label131.Text = "Domain";
		this.txtDomainRRS.Location = new System.Drawing.Point(50, 16);
		this.txtDomainRRS.Name = "txtDomainRRS";
		this.txtDomainRRS.Size = new System.Drawing.Size(93, 20);
		this.txtDomainRRS.TabIndex = 63;
		this.txtDomainRRS.TextChanged += new System.EventHandler(txtDomainRRS_TextChanged);
		this.button1.Location = new System.Drawing.Point(9, 39);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(134, 32);
		this.button1.TabIndex = 51;
		this.button1.Text = "Kiểm tra RRS";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click_1);
		this.button26.Location = new System.Drawing.Point(417, 89);
		this.button26.Name = "button26";
		this.button26.Size = new System.Drawing.Size(139, 33);
		this.button26.TabIndex = 63;
		this.button26.Text = "Import IP/IDFA Lead";
		this.button26.UseVisualStyleBackColor = true;
		this.button26.Click += new System.EventHandler(button26_Click_1);
		this.dataAutoleadWin.AllowUserToAddRows = false;
		this.dataAutoleadWin.AllowUserToDeleteRows = false;
		this.dataAutoleadWin.AllowUserToResizeColumns = false;
		this.dataAutoleadWin.AllowUserToResizeRows = false;
		this.dataAutoleadWin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataAutoleadWin.Columns.AddRange(this.colDevice, this.colRRS, this.colRRSLead, this.colDel, this.colCheck);
		this.dataAutoleadWin.Location = new System.Drawing.Point(10, 6);
		this.dataAutoleadWin.Name = "dataAutoleadWin";
		this.dataAutoleadWin.RowHeadersVisible = false;
		this.dataAutoleadWin.Size = new System.Drawing.Size(394, 276);
		this.dataAutoleadWin.TabIndex = 50;
		this.colDevice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.colDevice.HeaderText = "Device";
		this.colDevice.Name = "colDevice";
		this.colRRS.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.colRRS.HeaderText = "Tổng RRS";
		this.colRRS.Name = "colRRS";
		this.colRRS.Width = 85;
		this.colRRSLead.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.colRRSLead.HeaderText = "RRS Lead";
		this.colRRSLead.Name = "colRRSLead";
		this.colRRSLead.Width = 85;
		this.colDel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.colDel.HeaderText = "RRS Xóa";
		this.colDel.Name = "colDel";
		this.colDel.Width = 80;
		this.colCheck.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.colCheck.HeaderText = "";
		this.colCheck.Name = "colCheck";
		this.colCheck.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.colCheck.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.colCheck.Width = 20;
		this.button2.Location = new System.Drawing.Point(417, 245);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(139, 33);
		this.button2.TabIndex = 52;
		this.button2.Text = "Xóa RRS 0 Lead";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(button2_Click_1);
		this.button3.Location = new System.Drawing.Point(417, 279);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(139, 33);
		this.button3.TabIndex = 53;
		this.button3.Text = "Chạy RRS";
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new System.EventHandler(button3_Click_1);
		this.lbTotalRRSIP.AutoSize = true;
		this.lbTotalRRSIP.Location = new System.Drawing.Point(416, 230);
		this.lbTotalRRSIP.Name = "lbTotalRRSIP";
		this.lbTotalRRSIP.Size = new System.Drawing.Size(57, 13);
		this.lbTotalRRSIP.TabIndex = 55;
		this.lbTotalRRSIP.Text = "Tổng IP: 0";
		this.tabSplit.Controls.Add(this.checkRemoveOldSSH);
		this.tabSplit.Controls.Add(this.lbSSHDevice);
		this.tabSplit.Controls.Add(this.lbSplit);
		this.tabSplit.Controls.Add(this.lbTotalSplitSSH);
		this.tabSplit.Controls.Add(this.btSplitSSH);
		this.tabSplit.Controls.Add(this.richTextBox1);
		this.tabSplit.Controls.Add(this.dataAutoleadWin2);
		this.tabSplit.Location = new System.Drawing.Point(4, 22);
		this.tabSplit.Name = "tabSplit";
		this.tabSplit.Padding = new System.Windows.Forms.Padding(3);
		this.tabSplit.Size = new System.Drawing.Size(568, 318);
		this.tabSplit.TabIndex = 0;
		this.tabSplit.Text = "Split SSH";
		this.tabSplit.UseVisualStyleBackColor = true;
		this.checkRemoveOldSSH.AutoSize = true;
		this.checkRemoveOldSSH.Checked = true;
		this.checkRemoveOldSSH.CheckState = System.Windows.Forms.CheckState.Checked;
		this.checkRemoveOldSSH.Location = new System.Drawing.Point(214, 292);
		this.checkRemoveOldSSH.Name = "checkRemoveOldSSH";
		this.checkRemoveOldSSH.Size = new System.Drawing.Size(108, 17);
		this.checkRemoveOldSSH.TabIndex = 20;
		this.checkRemoveOldSSH.Text = "Remove old SSH";
		this.checkRemoveOldSSH.UseVisualStyleBackColor = true;
		this.lbSSHDevice.AutoSize = true;
		this.lbSSHDevice.Location = new System.Drawing.Point(211, 273);
		this.lbSSHDevice.Name = "lbSSHDevice";
		this.lbSSHDevice.Size = new System.Drawing.Size(96, 13);
		this.lbSSHDevice.TabIndex = 19;
		this.lbSSHDevice.Text = "SSH per Device: 0";
		this.lbSplit.AutoSize = true;
		this.lbSplit.Location = new System.Drawing.Point(129, 273);
		this.lbSplit.Name = "lbSplit";
		this.lbSplit.Size = new System.Drawing.Size(39, 13);
		this.lbSplit.TabIndex = 18;
		this.lbSplit.Text = "Split: 0";
		this.lbTotalSplitSSH.AutoSize = true;
		this.lbTotalSplitSSH.Location = new System.Drawing.Point(9, 273);
		this.lbTotalSplitSSH.Name = "lbTotalSplitSSH";
		this.lbTotalSplitSSH.Size = new System.Drawing.Size(43, 13);
		this.lbTotalSplitSSH.TabIndex = 17;
		this.lbTotalSplitSSH.Text = "Total: 0";
		this.btSplitSSH.Location = new System.Drawing.Point(380, 273);
		this.btSplitSSH.Name = "btSplitSSH";
		this.btSplitSSH.Size = new System.Drawing.Size(93, 39);
		this.btSplitSSH.TabIndex = 16;
		this.btSplitSSH.Text = "Split SSH";
		this.btSplitSSH.UseVisualStyleBackColor = true;
		this.btSplitSSH.Click += new System.EventHandler(btSplitSSH_Click);
		this.richTextBox1.Location = new System.Drawing.Point(9, 5);
		this.richTextBox1.Name = "richTextBox1";
		this.richTextBox1.Size = new System.Drawing.Size(464, 262);
		this.richTextBox1.TabIndex = 15;
		this.richTextBox1.Text = "";
		this.richTextBox1.TextChanged += new System.EventHandler(richTextBox1_TextChanged);
		this.dataAutoleadWin2.AllowUserToAddRows = false;
		this.dataAutoleadWin2.AllowUserToDeleteRows = false;
		this.dataAutoleadWin2.AllowUserToResizeColumns = false;
		this.dataAutoleadWin2.AllowUserToResizeRows = false;
		this.dataAutoleadWin2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataAutoleadWin2.Columns.AddRange(this.colCheck2, this.colDevice2);
		this.dataAutoleadWin2.Location = new System.Drawing.Point(479, 5);
		this.dataAutoleadWin2.Name = "dataAutoleadWin2";
		this.dataAutoleadWin2.RowHeadersVisible = false;
		this.dataAutoleadWin2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this.dataAutoleadWin2.Size = new System.Drawing.Size(81, 307);
		this.dataAutoleadWin2.TabIndex = 14;
		this.dataAutoleadWin2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dataAutoleadWin2_CellContentClick);
		this.colCheck2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.colCheck2.HeaderText = "";
		this.colCheck2.Name = "colCheck2";
		this.colCheck2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.colCheck2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.colCheck2.Width = 20;
		this.colDevice2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.colDevice2.HeaderText = "Device";
		this.colDevice2.Name = "colDevice2";
		this.tabSelectRRS.Controls.Add(this.combProxytoolRRS2);
		this.tabSelectRRS.Controls.Add(this.label39);
		this.tabSelectRRS.Controls.Add(this.button33);
		this.tabSelectRRS.Controls.Add(this.dataWinAutolead2);
		this.tabSelectRRS.Controls.Add(this.label109);
		this.tabSelectRRS.Controls.Add(this.RRS30max);
		this.tabSelectRRS.Controls.Add(this.RRS30min);
		this.tabSelectRRS.Controls.Add(this.label110);
		this.tabSelectRRS.Controls.Add(this.label111);
		this.tabSelectRRS.Controls.Add(this.RRS29max);
		this.tabSelectRRS.Controls.Add(this.RRS29min);
		this.tabSelectRRS.Controls.Add(this.label112);
		this.tabSelectRRS.Controls.Add(this.label113);
		this.tabSelectRRS.Controls.Add(this.label114);
		this.tabSelectRRS.Controls.Add(this.label115);
		this.tabSelectRRS.Controls.Add(this.label116);
		this.tabSelectRRS.Controls.Add(this.label117);
		this.tabSelectRRS.Controls.Add(this.label118);
		this.tabSelectRRS.Controls.Add(this.label119);
		this.tabSelectRRS.Controls.Add(this.label120);
		this.tabSelectRRS.Controls.Add(this.RRS28max);
		this.tabSelectRRS.Controls.Add(this.RRS27max);
		this.tabSelectRRS.Controls.Add(this.RRS26max);
		this.tabSelectRRS.Controls.Add(this.RRS25max);
		this.tabSelectRRS.Controls.Add(this.RRS28min);
		this.tabSelectRRS.Controls.Add(this.RRS27min);
		this.tabSelectRRS.Controls.Add(this.RRS26min);
		this.tabSelectRRS.Controls.Add(this.RRS25min);
		this.tabSelectRRS.Controls.Add(this.RRS24max);
		this.tabSelectRRS.Controls.Add(this.RRS23max);
		this.tabSelectRRS.Controls.Add(this.RRS22max);
		this.tabSelectRRS.Controls.Add(this.RRS21max);
		this.tabSelectRRS.Controls.Add(this.RRS24min);
		this.tabSelectRRS.Controls.Add(this.RRS23min);
		this.tabSelectRRS.Controls.Add(this.RRS22min);
		this.tabSelectRRS.Controls.Add(this.RRS21min);
		this.tabSelectRRS.Controls.Add(this.label121);
		this.tabSelectRRS.Controls.Add(this.label122);
		this.tabSelectRRS.Controls.Add(this.label123);
		this.tabSelectRRS.Controls.Add(this.label124);
		this.tabSelectRRS.Controls.Add(this.label125);
		this.tabSelectRRS.Controls.Add(this.label126);
		this.tabSelectRRS.Controls.Add(this.label127);
		this.tabSelectRRS.Controls.Add(this.label128);
		this.tabSelectRRS.Controls.Add(this.label89);
		this.tabSelectRRS.Controls.Add(this.RRS20max);
		this.tabSelectRRS.Controls.Add(this.RRS20min);
		this.tabSelectRRS.Controls.Add(this.label90);
		this.tabSelectRRS.Controls.Add(this.label91);
		this.tabSelectRRS.Controls.Add(this.RRS19max);
		this.tabSelectRRS.Controls.Add(this.RRS19min);
		this.tabSelectRRS.Controls.Add(this.label92);
		this.tabSelectRRS.Controls.Add(this.label93);
		this.tabSelectRRS.Controls.Add(this.label94);
		this.tabSelectRRS.Controls.Add(this.label95);
		this.tabSelectRRS.Controls.Add(this.label96);
		this.tabSelectRRS.Controls.Add(this.label97);
		this.tabSelectRRS.Controls.Add(this.label98);
		this.tabSelectRRS.Controls.Add(this.label99);
		this.tabSelectRRS.Controls.Add(this.label100);
		this.tabSelectRRS.Controls.Add(this.RRS18max);
		this.tabSelectRRS.Controls.Add(this.RRS17max);
		this.tabSelectRRS.Controls.Add(this.RRS16max);
		this.tabSelectRRS.Controls.Add(this.RRS15max);
		this.tabSelectRRS.Controls.Add(this.RRS18min);
		this.tabSelectRRS.Controls.Add(this.RRS17min);
		this.tabSelectRRS.Controls.Add(this.RRS16min);
		this.tabSelectRRS.Controls.Add(this.RRS15min);
		this.tabSelectRRS.Controls.Add(this.RRS14max);
		this.tabSelectRRS.Controls.Add(this.RRS13max);
		this.tabSelectRRS.Controls.Add(this.RRS12max);
		this.tabSelectRRS.Controls.Add(this.RRS11max);
		this.tabSelectRRS.Controls.Add(this.RRS14min);
		this.tabSelectRRS.Controls.Add(this.RRS13min);
		this.tabSelectRRS.Controls.Add(this.RRS12min);
		this.tabSelectRRS.Controls.Add(this.RRS11min);
		this.tabSelectRRS.Controls.Add(this.label101);
		this.tabSelectRRS.Controls.Add(this.label102);
		this.tabSelectRRS.Controls.Add(this.label103);
		this.tabSelectRRS.Controls.Add(this.label104);
		this.tabSelectRRS.Controls.Add(this.label105);
		this.tabSelectRRS.Controls.Add(this.label106);
		this.tabSelectRRS.Controls.Add(this.label107);
		this.tabSelectRRS.Controls.Add(this.label108);
		this.tabSelectRRS.Controls.Add(this.label87);
		this.tabSelectRRS.Controls.Add(this.RRS10max);
		this.tabSelectRRS.Controls.Add(this.RRS10min);
		this.tabSelectRRS.Controls.Add(this.label88);
		this.tabSelectRRS.Controls.Add(this.label85);
		this.tabSelectRRS.Controls.Add(this.RRS9max);
		this.tabSelectRRS.Controls.Add(this.RRS9min);
		this.tabSelectRRS.Controls.Add(this.label86);
		this.tabSelectRRS.Controls.Add(this.button60);
		this.tabSelectRRS.Controls.Add(this.cbRRSTimeZone);
		this.tabSelectRRS.Controls.Add(this.label61);
		this.tabSelectRRS.Controls.Add(this.randomSelectRRS);
		this.tabSelectRRS.Controls.Add(this.label57);
		this.tabSelectRRS.Controls.Add(this.label58);
		this.tabSelectRRS.Controls.Add(this.label59);
		this.tabSelectRRS.Controls.Add(this.label60);
		this.tabSelectRRS.Controls.Add(this.label56);
		this.tabSelectRRS.Controls.Add(this.label55);
		this.tabSelectRRS.Controls.Add(this.label54);
		this.tabSelectRRS.Controls.Add(this.label53);
		this.tabSelectRRS.Controls.Add(this.RRS8max);
		this.tabSelectRRS.Controls.Add(this.RRS7max);
		this.tabSelectRRS.Controls.Add(this.RRS6max);
		this.tabSelectRRS.Controls.Add(this.RRS5max);
		this.tabSelectRRS.Controls.Add(this.RRS8min);
		this.tabSelectRRS.Controls.Add(this.RRS7min);
		this.tabSelectRRS.Controls.Add(this.RRS6min);
		this.tabSelectRRS.Controls.Add(this.RRS5min);
		this.tabSelectRRS.Controls.Add(this.RRS4max);
		this.tabSelectRRS.Controls.Add(this.RRS3max);
		this.tabSelectRRS.Controls.Add(this.RRS2max);
		this.tabSelectRRS.Controls.Add(this.RRS1max);
		this.tabSelectRRS.Controls.Add(this.RRS4min);
		this.tabSelectRRS.Controls.Add(this.RRS3min);
		this.tabSelectRRS.Controls.Add(this.RRS2min);
		this.tabSelectRRS.Controls.Add(this.RRS1min);
		this.tabSelectRRS.Controls.Add(this.label49);
		this.tabSelectRRS.Controls.Add(this.label50);
		this.tabSelectRRS.Controls.Add(this.label51);
		this.tabSelectRRS.Controls.Add(this.label52);
		this.tabSelectRRS.Controls.Add(this.label48);
		this.tabSelectRRS.Controls.Add(this.label47);
		this.tabSelectRRS.Controls.Add(this.label46);
		this.tabSelectRRS.Controls.Add(this.label45);
		this.tabSelectRRS.Location = new System.Drawing.Point(4, 22);
		this.tabSelectRRS.Name = "tabSelectRRS";
		this.tabSelectRRS.Padding = new System.Windows.Forms.Padding(3);
		this.tabSelectRRS.Size = new System.Drawing.Size(568, 318);
		this.tabSelectRRS.TabIndex = 1;
		this.tabSelectRRS.Text = "RRS Select Auto";
		this.tabSelectRRS.UseVisualStyleBackColor = true;
		this.tabSelectRRS.Click += new System.EventHandler(tabPage14_Click);
		this.combProxytoolRRS2.DisplayMember = "SSH";
		this.combProxytoolRRS2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combProxytoolRRS2.FormattingEnabled = true;
		this.combProxytoolRRS2.Items.AddRange(new object[11]
		{
			"SSH", "SSHServerNew", "Luminati", "Microleaves", "Proxy HTTPS", "Proxy SOCKS", "Proxy SOCKS 2", "Tinsoftsv", "Shadowrocket", "Custom",
			"Direct"
		});
		this.combProxytoolRRS2.Location = new System.Drawing.Point(108, 287);
		this.combProxytoolRRS2.Name = "combProxytoolRRS2";
		this.combProxytoolRRS2.Size = new System.Drawing.Size(99, 21);
		this.combProxytoolRRS2.TabIndex = 176;
		this.label39.AutoSize = true;
		this.label39.Location = new System.Drawing.Point(42, 290);
		this.label39.Name = "label39";
		this.label39.Size = new System.Drawing.Size(60, 13);
		this.label39.TabIndex = 175;
		this.label39.Text = "Proxy Tool:";
		this.button33.Location = new System.Drawing.Point(319, 247);
		this.button33.Name = "button33";
		this.button33.Size = new System.Drawing.Size(153, 31);
		this.button33.TabIndex = 174;
		this.button33.Text = "Auto Select and Del RRS";
		this.button33.UseVisualStyleBackColor = true;
		this.button33.Click += new System.EventHandler(button33_Click_1);
		this.dataWinAutolead2.AllowUserToAddRows = false;
		this.dataWinAutolead2.AllowUserToDeleteRows = false;
		this.dataWinAutolead2.AllowUserToResizeColumns = false;
		this.dataWinAutolead2.AllowUserToResizeRows = false;
		this.dataWinAutolead2.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataWinAutolead2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dataWinAutolead2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.dataWinAutolead2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataWinAutolead2.Columns.AddRange(this.dataGridViewCheckBoxColumn3, this.dataGridViewTextBoxColumn3);
		this.dataWinAutolead2.Location = new System.Drawing.Point(482, 5);
		this.dataWinAutolead2.Name = "dataWinAutolead2";
		this.dataWinAutolead2.RowHeadersVisible = false;
		this.dataWinAutolead2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this.dataWinAutolead2.Size = new System.Drawing.Size(81, 304);
		this.dataWinAutolead2.TabIndex = 171;
		this.dataGridViewCheckBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.dataGridViewCheckBoxColumn3.HeaderText = "";
		this.dataGridViewCheckBoxColumn3.Name = "dataGridViewCheckBoxColumn3";
		this.dataGridViewCheckBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridViewCheckBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.dataGridViewCheckBoxColumn3.Width = 20;
		this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.dataGridViewTextBoxColumn3.HeaderText = "Device";
		this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
		this.label109.AutoSize = true;
		this.label109.Location = new System.Drawing.Point(418, 224);
		this.label109.Name = "label109";
		this.label109.Size = new System.Drawing.Size(10, 13);
		this.label109.TabIndex = 170;
		this.label109.Text = "-";
		this.RRS30max.Location = new System.Drawing.Point(430, 222);
		this.RRS30max.Name = "RRS30max";
		this.RRS30max.Size = new System.Drawing.Size(42, 20);
		this.RRS30max.TabIndex = 169;
		this.RRS30max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS30max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS30min.Location = new System.Drawing.Point(374, 222);
		this.RRS30min.Name = "RRS30min";
		this.RRS30min.Size = new System.Drawing.Size(42, 20);
		this.RRS30min.TabIndex = 168;
		this.RRS30min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS30min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.label110.AutoSize = true;
		this.label110.Location = new System.Drawing.Point(332, 224);
		this.label110.Name = "label110";
		this.label110.Size = new System.Drawing.Size(44, 13);
		this.label110.TabIndex = 167;
		this.label110.Text = "Day 30:";
		this.label111.AutoSize = true;
		this.label111.Location = new System.Drawing.Point(418, 200);
		this.label111.Name = "label111";
		this.label111.Size = new System.Drawing.Size(10, 13);
		this.label111.TabIndex = 166;
		this.label111.Text = "-";
		this.RRS29max.Location = new System.Drawing.Point(430, 198);
		this.RRS29max.Name = "RRS29max";
		this.RRS29max.Size = new System.Drawing.Size(42, 20);
		this.RRS29max.TabIndex = 165;
		this.RRS29max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS29max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS29min.Location = new System.Drawing.Point(374, 198);
		this.RRS29min.Name = "RRS29min";
		this.RRS29min.Size = new System.Drawing.Size(42, 20);
		this.RRS29min.TabIndex = 164;
		this.RRS29min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS29min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.label112.AutoSize = true;
		this.label112.Location = new System.Drawing.Point(332, 200);
		this.label112.Name = "label112";
		this.label112.Size = new System.Drawing.Size(44, 13);
		this.label112.TabIndex = 163;
		this.label112.Text = "Day 29:";
		this.label113.AutoSize = true;
		this.label113.Location = new System.Drawing.Point(418, 176);
		this.label113.Name = "label113";
		this.label113.Size = new System.Drawing.Size(10, 13);
		this.label113.TabIndex = 162;
		this.label113.Text = "-";
		this.label114.AutoSize = true;
		this.label114.Location = new System.Drawing.Point(418, 152);
		this.label114.Name = "label114";
		this.label114.Size = new System.Drawing.Size(10, 13);
		this.label114.TabIndex = 161;
		this.label114.Text = "-";
		this.label115.AutoSize = true;
		this.label115.Location = new System.Drawing.Point(418, 128);
		this.label115.Name = "label115";
		this.label115.Size = new System.Drawing.Size(10, 13);
		this.label115.TabIndex = 160;
		this.label115.Text = "-";
		this.label116.AutoSize = true;
		this.label116.Location = new System.Drawing.Point(418, 104);
		this.label116.Name = "label116";
		this.label116.Size = new System.Drawing.Size(10, 13);
		this.label116.TabIndex = 159;
		this.label116.Text = "-";
		this.label117.AutoSize = true;
		this.label117.Location = new System.Drawing.Point(418, 80);
		this.label117.Name = "label117";
		this.label117.Size = new System.Drawing.Size(10, 13);
		this.label117.TabIndex = 158;
		this.label117.Text = "-";
		this.label118.AutoSize = true;
		this.label118.Location = new System.Drawing.Point(418, 56);
		this.label118.Name = "label118";
		this.label118.Size = new System.Drawing.Size(10, 13);
		this.label118.TabIndex = 157;
		this.label118.Text = "-";
		this.label119.AutoSize = true;
		this.label119.Location = new System.Drawing.Point(418, 32);
		this.label119.Name = "label119";
		this.label119.Size = new System.Drawing.Size(10, 13);
		this.label119.TabIndex = 156;
		this.label119.Text = "-";
		this.label120.AutoSize = true;
		this.label120.Location = new System.Drawing.Point(418, 8);
		this.label120.Name = "label120";
		this.label120.Size = new System.Drawing.Size(10, 13);
		this.label120.TabIndex = 155;
		this.label120.Text = "-";
		this.RRS28max.Location = new System.Drawing.Point(430, 174);
		this.RRS28max.Name = "RRS28max";
		this.RRS28max.Size = new System.Drawing.Size(42, 20);
		this.RRS28max.TabIndex = 154;
		this.RRS28max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS28max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS27max.Location = new System.Drawing.Point(430, 150);
		this.RRS27max.Name = "RRS27max";
		this.RRS27max.Size = new System.Drawing.Size(42, 20);
		this.RRS27max.TabIndex = 153;
		this.RRS27max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS27max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS26max.Location = new System.Drawing.Point(430, 126);
		this.RRS26max.Name = "RRS26max";
		this.RRS26max.Size = new System.Drawing.Size(42, 20);
		this.RRS26max.TabIndex = 152;
		this.RRS26max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS26max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS25max.Location = new System.Drawing.Point(430, 102);
		this.RRS25max.Name = "RRS25max";
		this.RRS25max.Size = new System.Drawing.Size(42, 20);
		this.RRS25max.TabIndex = 151;
		this.RRS25max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS25max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS28min.Location = new System.Drawing.Point(374, 174);
		this.RRS28min.Name = "RRS28min";
		this.RRS28min.Size = new System.Drawing.Size(42, 20);
		this.RRS28min.TabIndex = 150;
		this.RRS28min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS28min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.RRS27min.Location = new System.Drawing.Point(374, 150);
		this.RRS27min.Name = "RRS27min";
		this.RRS27min.Size = new System.Drawing.Size(42, 20);
		this.RRS27min.TabIndex = 149;
		this.RRS27min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS27min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.RRS26min.Location = new System.Drawing.Point(374, 126);
		this.RRS26min.Name = "RRS26min";
		this.RRS26min.Size = new System.Drawing.Size(42, 20);
		this.RRS26min.TabIndex = 148;
		this.RRS26min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS26min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.RRS25min.Location = new System.Drawing.Point(374, 102);
		this.RRS25min.Name = "RRS25min";
		this.RRS25min.Size = new System.Drawing.Size(42, 20);
		this.RRS25min.TabIndex = 147;
		this.RRS25min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS25min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.RRS24max.Location = new System.Drawing.Point(430, 78);
		this.RRS24max.Name = "RRS24max";
		this.RRS24max.Size = new System.Drawing.Size(42, 20);
		this.RRS24max.TabIndex = 146;
		this.RRS24max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS24max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS23max.Location = new System.Drawing.Point(430, 54);
		this.RRS23max.Name = "RRS23max";
		this.RRS23max.Size = new System.Drawing.Size(42, 20);
		this.RRS23max.TabIndex = 145;
		this.RRS23max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS23max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS22max.Location = new System.Drawing.Point(430, 30);
		this.RRS22max.Name = "RRS22max";
		this.RRS22max.Size = new System.Drawing.Size(42, 20);
		this.RRS22max.TabIndex = 144;
		this.RRS22max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS22max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS21max.Location = new System.Drawing.Point(430, 6);
		this.RRS21max.Name = "RRS21max";
		this.RRS21max.Size = new System.Drawing.Size(42, 20);
		this.RRS21max.TabIndex = 143;
		this.RRS21max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS21max.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS24min.Location = new System.Drawing.Point(374, 78);
		this.RRS24min.Name = "RRS24min";
		this.RRS24min.Size = new System.Drawing.Size(42, 20);
		this.RRS24min.TabIndex = 142;
		this.RRS24min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS24min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.RRS23min.Location = new System.Drawing.Point(374, 54);
		this.RRS23min.Name = "RRS23min";
		this.RRS23min.Size = new System.Drawing.Size(42, 20);
		this.RRS23min.TabIndex = 141;
		this.RRS23min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS23min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.RRS22min.Location = new System.Drawing.Point(374, 30);
		this.RRS22min.Name = "RRS22min";
		this.RRS22min.Size = new System.Drawing.Size(42, 20);
		this.RRS22min.TabIndex = 140;
		this.RRS22min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS22min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.RRS21min.Location = new System.Drawing.Point(374, 6);
		this.RRS21min.Name = "RRS21min";
		this.RRS21min.Size = new System.Drawing.Size(42, 20);
		this.RRS21min.TabIndex = 139;
		this.RRS21min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS21min.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.label121.AutoSize = true;
		this.label121.Location = new System.Drawing.Point(332, 176);
		this.label121.Name = "label121";
		this.label121.Size = new System.Drawing.Size(44, 13);
		this.label121.TabIndex = 138;
		this.label121.Text = "Day 28:";
		this.label122.AutoSize = true;
		this.label122.Location = new System.Drawing.Point(332, 104);
		this.label122.Name = "label122";
		this.label122.Size = new System.Drawing.Size(44, 13);
		this.label122.TabIndex = 137;
		this.label122.Text = "Day 25:";
		this.label123.AutoSize = true;
		this.label123.Location = new System.Drawing.Point(332, 152);
		this.label123.Name = "label123";
		this.label123.Size = new System.Drawing.Size(44, 13);
		this.label123.TabIndex = 136;
		this.label123.Text = "Day 27:";
		this.label124.AutoSize = true;
		this.label124.Location = new System.Drawing.Point(332, 128);
		this.label124.Name = "label124";
		this.label124.Size = new System.Drawing.Size(44, 13);
		this.label124.TabIndex = 135;
		this.label124.Text = "Day 26:";
		this.label125.AutoSize = true;
		this.label125.Location = new System.Drawing.Point(332, 80);
		this.label125.Name = "label125";
		this.label125.Size = new System.Drawing.Size(44, 13);
		this.label125.TabIndex = 134;
		this.label125.Text = "Day 24:";
		this.label126.AutoSize = true;
		this.label126.Location = new System.Drawing.Point(332, 8);
		this.label126.Name = "label126";
		this.label126.Size = new System.Drawing.Size(44, 13);
		this.label126.TabIndex = 133;
		this.label126.Text = "Day 21:";
		this.label127.AutoSize = true;
		this.label127.Location = new System.Drawing.Point(332, 56);
		this.label127.Name = "label127";
		this.label127.Size = new System.Drawing.Size(44, 13);
		this.label127.TabIndex = 132;
		this.label127.Text = "Day 23:";
		this.label128.AutoSize = true;
		this.label128.Location = new System.Drawing.Point(332, 32);
		this.label128.Name = "label128";
		this.label128.Size = new System.Drawing.Size(44, 13);
		this.label128.TabIndex = 131;
		this.label128.Text = "Day 22:";
		this.label89.AutoSize = true;
		this.label89.Location = new System.Drawing.Point(260, 224);
		this.label89.Name = "label89";
		this.label89.Size = new System.Drawing.Size(10, 13);
		this.label89.TabIndex = 130;
		this.label89.Text = "-";
		this.RRS20max.Location = new System.Drawing.Point(272, 222);
		this.RRS20max.Name = "RRS20max";
		this.RRS20max.Size = new System.Drawing.Size(42, 20);
		this.RRS20max.TabIndex = 129;
		this.RRS20max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS20max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS20min.Location = new System.Drawing.Point(216, 222);
		this.RRS20min.Name = "RRS20min";
		this.RRS20min.Size = new System.Drawing.Size(42, 20);
		this.RRS20min.TabIndex = 128;
		this.RRS20min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS20min.ThousandsSeparator = true;
		this.RRS20min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.label90.AutoSize = true;
		this.label90.Location = new System.Drawing.Point(174, 224);
		this.label90.Name = "label90";
		this.label90.Size = new System.Drawing.Size(44, 13);
		this.label90.TabIndex = 127;
		this.label90.Text = "Day 20:";
		this.label91.AutoSize = true;
		this.label91.Location = new System.Drawing.Point(260, 200);
		this.label91.Name = "label91";
		this.label91.Size = new System.Drawing.Size(10, 13);
		this.label91.TabIndex = 126;
		this.label91.Text = "-";
		this.RRS19max.Location = new System.Drawing.Point(272, 198);
		this.RRS19max.Name = "RRS19max";
		this.RRS19max.Size = new System.Drawing.Size(42, 20);
		this.RRS19max.TabIndex = 125;
		this.RRS19max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS19max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS19min.Location = new System.Drawing.Point(216, 198);
		this.RRS19min.Name = "RRS19min";
		this.RRS19min.Size = new System.Drawing.Size(42, 20);
		this.RRS19min.TabIndex = 124;
		this.RRS19min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS19min.ThousandsSeparator = true;
		this.RRS19min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.label92.AutoSize = true;
		this.label92.Location = new System.Drawing.Point(174, 200);
		this.label92.Name = "label92";
		this.label92.Size = new System.Drawing.Size(44, 13);
		this.label92.TabIndex = 123;
		this.label92.Text = "Day 19:";
		this.label93.AutoSize = true;
		this.label93.Location = new System.Drawing.Point(260, 176);
		this.label93.Name = "label93";
		this.label93.Size = new System.Drawing.Size(10, 13);
		this.label93.TabIndex = 122;
		this.label93.Text = "-";
		this.label94.AutoSize = true;
		this.label94.Location = new System.Drawing.Point(260, 152);
		this.label94.Name = "label94";
		this.label94.Size = new System.Drawing.Size(10, 13);
		this.label94.TabIndex = 121;
		this.label94.Text = "-";
		this.label95.AutoSize = true;
		this.label95.Location = new System.Drawing.Point(260, 128);
		this.label95.Name = "label95";
		this.label95.Size = new System.Drawing.Size(10, 13);
		this.label95.TabIndex = 120;
		this.label95.Text = "-";
		this.label96.AutoSize = true;
		this.label96.Location = new System.Drawing.Point(260, 104);
		this.label96.Name = "label96";
		this.label96.Size = new System.Drawing.Size(10, 13);
		this.label96.TabIndex = 119;
		this.label96.Text = "-";
		this.label97.AutoSize = true;
		this.label97.Location = new System.Drawing.Point(260, 80);
		this.label97.Name = "label97";
		this.label97.Size = new System.Drawing.Size(10, 13);
		this.label97.TabIndex = 118;
		this.label97.Text = "-";
		this.label98.AutoSize = true;
		this.label98.Location = new System.Drawing.Point(260, 56);
		this.label98.Name = "label98";
		this.label98.Size = new System.Drawing.Size(10, 13);
		this.label98.TabIndex = 117;
		this.label98.Text = "-";
		this.label99.AutoSize = true;
		this.label99.Location = new System.Drawing.Point(260, 32);
		this.label99.Name = "label99";
		this.label99.Size = new System.Drawing.Size(10, 13);
		this.label99.TabIndex = 116;
		this.label99.Text = "-";
		this.label100.AutoSize = true;
		this.label100.Location = new System.Drawing.Point(260, 8);
		this.label100.Name = "label100";
		this.label100.Size = new System.Drawing.Size(10, 13);
		this.label100.TabIndex = 115;
		this.label100.Text = "-";
		this.RRS18max.Location = new System.Drawing.Point(272, 174);
		this.RRS18max.Name = "RRS18max";
		this.RRS18max.Size = new System.Drawing.Size(42, 20);
		this.RRS18max.TabIndex = 114;
		this.RRS18max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS18max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS17max.Location = new System.Drawing.Point(272, 150);
		this.RRS17max.Name = "RRS17max";
		this.RRS17max.Size = new System.Drawing.Size(42, 20);
		this.RRS17max.TabIndex = 113;
		this.RRS17max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS17max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS16max.Location = new System.Drawing.Point(272, 126);
		this.RRS16max.Name = "RRS16max";
		this.RRS16max.Size = new System.Drawing.Size(42, 20);
		this.RRS16max.TabIndex = 112;
		this.RRS16max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS16max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS15max.Location = new System.Drawing.Point(272, 102);
		this.RRS15max.Name = "RRS15max";
		this.RRS15max.Size = new System.Drawing.Size(42, 20);
		this.RRS15max.TabIndex = 111;
		this.RRS15max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS15max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS18min.Location = new System.Drawing.Point(216, 174);
		this.RRS18min.Name = "RRS18min";
		this.RRS18min.Size = new System.Drawing.Size(42, 20);
		this.RRS18min.TabIndex = 110;
		this.RRS18min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS18min.ThousandsSeparator = true;
		this.RRS18min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS17min.Location = new System.Drawing.Point(216, 150);
		this.RRS17min.Name = "RRS17min";
		this.RRS17min.Size = new System.Drawing.Size(42, 20);
		this.RRS17min.TabIndex = 109;
		this.RRS17min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS17min.ThousandsSeparator = true;
		this.RRS17min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS16min.Location = new System.Drawing.Point(216, 126);
		this.RRS16min.Name = "RRS16min";
		this.RRS16min.Size = new System.Drawing.Size(42, 20);
		this.RRS16min.TabIndex = 108;
		this.RRS16min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS16min.ThousandsSeparator = true;
		this.RRS16min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS15min.Location = new System.Drawing.Point(216, 102);
		this.RRS15min.Name = "RRS15min";
		this.RRS15min.Size = new System.Drawing.Size(42, 20);
		this.RRS15min.TabIndex = 107;
		this.RRS15min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS15min.ThousandsSeparator = true;
		this.RRS15min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS14max.Location = new System.Drawing.Point(272, 78);
		this.RRS14max.Name = "RRS14max";
		this.RRS14max.Size = new System.Drawing.Size(42, 20);
		this.RRS14max.TabIndex = 106;
		this.RRS14max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS14max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS13max.Location = new System.Drawing.Point(272, 54);
		this.RRS13max.Name = "RRS13max";
		this.RRS13max.Size = new System.Drawing.Size(42, 20);
		this.RRS13max.TabIndex = 105;
		this.RRS13max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS13max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS12max.Location = new System.Drawing.Point(272, 30);
		this.RRS12max.Name = "RRS12max";
		this.RRS12max.Size = new System.Drawing.Size(42, 20);
		this.RRS12max.TabIndex = 104;
		this.RRS12max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS12max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS11max.Location = new System.Drawing.Point(272, 6);
		this.RRS11max.Name = "RRS11max";
		this.RRS11max.Size = new System.Drawing.Size(42, 20);
		this.RRS11max.TabIndex = 103;
		this.RRS11max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS11max.Value = new decimal(new int[4] { 70, 0, 0, 0 });
		this.RRS14min.Location = new System.Drawing.Point(216, 78);
		this.RRS14min.Name = "RRS14min";
		this.RRS14min.Size = new System.Drawing.Size(42, 20);
		this.RRS14min.TabIndex = 102;
		this.RRS14min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS14min.ThousandsSeparator = true;
		this.RRS14min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS13min.Location = new System.Drawing.Point(216, 54);
		this.RRS13min.Name = "RRS13min";
		this.RRS13min.Size = new System.Drawing.Size(42, 20);
		this.RRS13min.TabIndex = 101;
		this.RRS13min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS13min.ThousandsSeparator = true;
		this.RRS13min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS12min.Location = new System.Drawing.Point(216, 30);
		this.RRS12min.Name = "RRS12min";
		this.RRS12min.Size = new System.Drawing.Size(42, 20);
		this.RRS12min.TabIndex = 100;
		this.RRS12min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS12min.ThousandsSeparator = true;
		this.RRS12min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.RRS11min.Location = new System.Drawing.Point(216, 6);
		this.RRS11min.Name = "RRS11min";
		this.RRS11min.Size = new System.Drawing.Size(42, 20);
		this.RRS11min.TabIndex = 99;
		this.RRS11min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS11min.ThousandsSeparator = true;
		this.RRS11min.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.label101.AutoSize = true;
		this.label101.Location = new System.Drawing.Point(174, 176);
		this.label101.Name = "label101";
		this.label101.Size = new System.Drawing.Size(44, 13);
		this.label101.TabIndex = 98;
		this.label101.Text = "Day 18:";
		this.label102.AutoSize = true;
		this.label102.Location = new System.Drawing.Point(174, 104);
		this.label102.Name = "label102";
		this.label102.Size = new System.Drawing.Size(44, 13);
		this.label102.TabIndex = 97;
		this.label102.Text = "Day 15:";
		this.label103.AutoSize = true;
		this.label103.Location = new System.Drawing.Point(174, 152);
		this.label103.Name = "label103";
		this.label103.Size = new System.Drawing.Size(44, 13);
		this.label103.TabIndex = 96;
		this.label103.Text = "Day 17:";
		this.label104.AutoSize = true;
		this.label104.Location = new System.Drawing.Point(174, 128);
		this.label104.Name = "label104";
		this.label104.Size = new System.Drawing.Size(44, 13);
		this.label104.TabIndex = 95;
		this.label104.Text = "Day 16:";
		this.label105.AutoSize = true;
		this.label105.Location = new System.Drawing.Point(174, 80);
		this.label105.Name = "label105";
		this.label105.Size = new System.Drawing.Size(44, 13);
		this.label105.TabIndex = 94;
		this.label105.Text = "Day 14:";
		this.label106.AutoSize = true;
		this.label106.Location = new System.Drawing.Point(174, 8);
		this.label106.Name = "label106";
		this.label106.Size = new System.Drawing.Size(44, 13);
		this.label106.TabIndex = 93;
		this.label106.Text = "Day 11:";
		this.label107.AutoSize = true;
		this.label107.Location = new System.Drawing.Point(174, 56);
		this.label107.Name = "label107";
		this.label107.Size = new System.Drawing.Size(44, 13);
		this.label107.TabIndex = 92;
		this.label107.Text = "Day 13:";
		this.label108.AutoSize = true;
		this.label108.Location = new System.Drawing.Point(174, 32);
		this.label108.Name = "label108";
		this.label108.Size = new System.Drawing.Size(44, 13);
		this.label108.TabIndex = 91;
		this.label108.Text = "Day 12:";
		this.label87.AutoSize = true;
		this.label87.Location = new System.Drawing.Point(99, 224);
		this.label87.Name = "label87";
		this.label87.Size = new System.Drawing.Size(10, 13);
		this.label87.TabIndex = 90;
		this.label87.Text = "-";
		this.RRS10max.Location = new System.Drawing.Point(111, 222);
		this.RRS10max.Name = "RRS10max";
		this.RRS10max.Size = new System.Drawing.Size(42, 20);
		this.RRS10max.TabIndex = 89;
		this.RRS10max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS10max.Value = new decimal(new int[4] { 80, 0, 0, 0 });
		this.RRS10min.Location = new System.Drawing.Point(55, 222);
		this.RRS10min.Name = "RRS10min";
		this.RRS10min.Size = new System.Drawing.Size(42, 20);
		this.RRS10min.TabIndex = 88;
		this.RRS10min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS10min.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		this.label88.AutoSize = true;
		this.label88.Location = new System.Drawing.Point(13, 224);
		this.label88.Name = "label88";
		this.label88.Size = new System.Drawing.Size(44, 13);
		this.label88.TabIndex = 87;
		this.label88.Text = "Day 10:";
		this.label85.AutoSize = true;
		this.label85.Location = new System.Drawing.Point(99, 200);
		this.label85.Name = "label85";
		this.label85.Size = new System.Drawing.Size(10, 13);
		this.label85.TabIndex = 86;
		this.label85.Text = "-";
		this.RRS9max.Location = new System.Drawing.Point(111, 198);
		this.RRS9max.Name = "RRS9max";
		this.RRS9max.Size = new System.Drawing.Size(42, 20);
		this.RRS9max.TabIndex = 85;
		this.RRS9max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS9max.Value = new decimal(new int[4] { 80, 0, 0, 0 });
		this.RRS9min.Location = new System.Drawing.Point(55, 198);
		this.RRS9min.Name = "RRS9min";
		this.RRS9min.Size = new System.Drawing.Size(42, 20);
		this.RRS9min.TabIndex = 84;
		this.RRS9min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS9min.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		this.label86.AutoSize = true;
		this.label86.Location = new System.Drawing.Point(13, 200);
		this.label86.Name = "label86";
		this.label86.Size = new System.Drawing.Size(38, 13);
		this.label86.TabIndex = 83;
		this.label86.Text = "Day 9:";
		this.button60.Location = new System.Drawing.Point(319, 280);
		this.button60.Name = "button60";
		this.button60.Size = new System.Drawing.Size(153, 31);
		this.button60.TabIndex = 79;
		this.button60.Text = "Auto Select and Run RRS";
		this.button60.UseVisualStyleBackColor = true;
		this.button60.Click += new System.EventHandler(button60_Click);
		this.cbRRSTimeZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbRRSTimeZone.FormattingEnabled = true;
		this.cbRRSTimeZone.Location = new System.Drawing.Point(108, 260);
		this.cbRRSTimeZone.Name = "cbRRSTimeZone";
		this.cbRRSTimeZone.Size = new System.Drawing.Size(121, 21);
		this.cbRRSTimeZone.TabIndex = 76;
		this.label61.AutoSize = true;
		this.label61.Location = new System.Drawing.Point(15, 263);
		this.label61.Name = "label61";
		this.label61.Size = new System.Drawing.Size(87, 13);
		this.label61.TabIndex = 75;
		this.label61.Text = "RRS Time Zone:";
		this.randomSelectRRS.AutoSize = true;
		this.randomSelectRRS.Location = new System.Drawing.Point(11, 331);
		this.randomSelectRRS.Name = "randomSelectRRS";
		this.randomSelectRRS.Size = new System.Drawing.Size(133, 17);
		this.randomSelectRRS.TabIndex = 74;
		this.randomSelectRRS.Text = "Chọn RRS ngẫu nhiên";
		this.randomSelectRRS.UseVisualStyleBackColor = true;
		this.randomSelectRRS.Visible = false;
		this.randomSelectRRS.CheckedChanged += new System.EventHandler(randomSelectRRS_CheckedChanged);
		this.label57.AutoSize = true;
		this.label57.Location = new System.Drawing.Point(99, 176);
		this.label57.Name = "label57";
		this.label57.Size = new System.Drawing.Size(10, 13);
		this.label57.TabIndex = 73;
		this.label57.Text = "-";
		this.label58.AutoSize = true;
		this.label58.Location = new System.Drawing.Point(99, 152);
		this.label58.Name = "label58";
		this.label58.Size = new System.Drawing.Size(10, 13);
		this.label58.TabIndex = 72;
		this.label58.Text = "-";
		this.label59.AutoSize = true;
		this.label59.Location = new System.Drawing.Point(99, 128);
		this.label59.Name = "label59";
		this.label59.Size = new System.Drawing.Size(10, 13);
		this.label59.TabIndex = 71;
		this.label59.Text = "-";
		this.label60.AutoSize = true;
		this.label60.Location = new System.Drawing.Point(99, 104);
		this.label60.Name = "label60";
		this.label60.Size = new System.Drawing.Size(10, 13);
		this.label60.TabIndex = 70;
		this.label60.Text = "-";
		this.label56.AutoSize = true;
		this.label56.Location = new System.Drawing.Point(99, 80);
		this.label56.Name = "label56";
		this.label56.Size = new System.Drawing.Size(10, 13);
		this.label56.TabIndex = 69;
		this.label56.Text = "-";
		this.label55.AutoSize = true;
		this.label55.Location = new System.Drawing.Point(99, 56);
		this.label55.Name = "label55";
		this.label55.Size = new System.Drawing.Size(10, 13);
		this.label55.TabIndex = 68;
		this.label55.Text = "-";
		this.label54.AutoSize = true;
		this.label54.Location = new System.Drawing.Point(99, 32);
		this.label54.Name = "label54";
		this.label54.Size = new System.Drawing.Size(10, 13);
		this.label54.TabIndex = 67;
		this.label54.Text = "-";
		this.label53.AutoSize = true;
		this.label53.Location = new System.Drawing.Point(99, 8);
		this.label53.Name = "label53";
		this.label53.Size = new System.Drawing.Size(10, 13);
		this.label53.TabIndex = 66;
		this.label53.Text = "-";
		this.RRS8max.Location = new System.Drawing.Point(111, 174);
		this.RRS8max.Name = "RRS8max";
		this.RRS8max.Size = new System.Drawing.Size(42, 20);
		this.RRS8max.TabIndex = 65;
		this.RRS8max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS8max.Value = new decimal(new int[4] { 80, 0, 0, 0 });
		this.RRS7max.Location = new System.Drawing.Point(111, 150);
		this.RRS7max.Name = "RRS7max";
		this.RRS7max.Size = new System.Drawing.Size(42, 20);
		this.RRS7max.TabIndex = 64;
		this.RRS7max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS7max.Value = new decimal(new int[4] { 80, 0, 0, 0 });
		this.RRS6max.Location = new System.Drawing.Point(111, 126);
		this.RRS6max.Name = "RRS6max";
		this.RRS6max.Size = new System.Drawing.Size(42, 20);
		this.RRS6max.TabIndex = 63;
		this.RRS6max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS6max.Value = new decimal(new int[4] { 90, 0, 0, 0 });
		this.RRS5max.Location = new System.Drawing.Point(111, 102);
		this.RRS5max.Name = "RRS5max";
		this.RRS5max.Size = new System.Drawing.Size(42, 20);
		this.RRS5max.TabIndex = 62;
		this.RRS5max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS5max.Value = new decimal(new int[4] { 90, 0, 0, 0 });
		this.RRS8min.Location = new System.Drawing.Point(55, 174);
		this.RRS8min.Name = "RRS8min";
		this.RRS8min.Size = new System.Drawing.Size(42, 20);
		this.RRS8min.TabIndex = 61;
		this.RRS8min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS8min.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		this.RRS7min.Location = new System.Drawing.Point(55, 150);
		this.RRS7min.Name = "RRS7min";
		this.RRS7min.Size = new System.Drawing.Size(42, 20);
		this.RRS7min.TabIndex = 60;
		this.RRS7min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS7min.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		this.RRS6min.Location = new System.Drawing.Point(55, 126);
		this.RRS6min.Name = "RRS6min";
		this.RRS6min.Size = new System.Drawing.Size(42, 20);
		this.RRS6min.TabIndex = 59;
		this.RRS6min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS6min.Value = new decimal(new int[4] { 60, 0, 0, 0 });
		this.RRS5min.Location = new System.Drawing.Point(55, 102);
		this.RRS5min.Name = "RRS5min";
		this.RRS5min.Size = new System.Drawing.Size(42, 20);
		this.RRS5min.TabIndex = 58;
		this.RRS5min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS5min.Value = new decimal(new int[4] { 60, 0, 0, 0 });
		this.RRS4max.Location = new System.Drawing.Point(111, 78);
		this.RRS4max.Name = "RRS4max";
		this.RRS4max.Size = new System.Drawing.Size(42, 20);
		this.RRS4max.TabIndex = 57;
		this.RRS4max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS4max.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.RRS3max.Location = new System.Drawing.Point(111, 54);
		this.RRS3max.Name = "RRS3max";
		this.RRS3max.Size = new System.Drawing.Size(42, 20);
		this.RRS3max.TabIndex = 56;
		this.RRS3max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS3max.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.RRS2max.Location = new System.Drawing.Point(111, 30);
		this.RRS2max.Name = "RRS2max";
		this.RRS2max.Size = new System.Drawing.Size(42, 20);
		this.RRS2max.TabIndex = 55;
		this.RRS2max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS2max.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.RRS1max.Location = new System.Drawing.Point(111, 6);
		this.RRS1max.Name = "RRS1max";
		this.RRS1max.Size = new System.Drawing.Size(42, 20);
		this.RRS1max.TabIndex = 54;
		this.RRS1max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS1max.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.RRS4min.Location = new System.Drawing.Point(55, 78);
		this.RRS4min.Name = "RRS4min";
		this.RRS4min.Size = new System.Drawing.Size(42, 20);
		this.RRS4min.TabIndex = 53;
		this.RRS4min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS4min.Value = new decimal(new int[4] { 80, 0, 0, 0 });
		this.RRS3min.Location = new System.Drawing.Point(55, 54);
		this.RRS3min.Name = "RRS3min";
		this.RRS3min.Size = new System.Drawing.Size(42, 20);
		this.RRS3min.TabIndex = 52;
		this.RRS3min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS3min.Value = new decimal(new int[4] { 80, 0, 0, 0 });
		this.RRS2min.Location = new System.Drawing.Point(55, 30);
		this.RRS2min.Name = "RRS2min";
		this.RRS2min.Size = new System.Drawing.Size(42, 20);
		this.RRS2min.TabIndex = 51;
		this.RRS2min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS2min.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.RRS1min.Location = new System.Drawing.Point(55, 6);
		this.RRS1min.Name = "RRS1min";
		this.RRS1min.Size = new System.Drawing.Size(42, 20);
		this.RRS1min.TabIndex = 50;
		this.RRS1min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.RRS1min.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.label49.AutoSize = true;
		this.label49.Location = new System.Drawing.Point(13, 176);
		this.label49.Name = "label49";
		this.label49.Size = new System.Drawing.Size(38, 13);
		this.label49.TabIndex = 49;
		this.label49.Text = "Day 8:";
		this.label50.AutoSize = true;
		this.label50.Location = new System.Drawing.Point(13, 104);
		this.label50.Name = "label50";
		this.label50.Size = new System.Drawing.Size(38, 13);
		this.label50.TabIndex = 48;
		this.label50.Text = "Day 5:";
		this.label51.AutoSize = true;
		this.label51.Location = new System.Drawing.Point(13, 152);
		this.label51.Name = "label51";
		this.label51.Size = new System.Drawing.Size(38, 13);
		this.label51.TabIndex = 47;
		this.label51.Text = "Day 7:";
		this.label52.AutoSize = true;
		this.label52.Location = new System.Drawing.Point(13, 128);
		this.label52.Name = "label52";
		this.label52.Size = new System.Drawing.Size(38, 13);
		this.label52.TabIndex = 46;
		this.label52.Text = "Day 6:";
		this.label48.AutoSize = true;
		this.label48.Location = new System.Drawing.Point(13, 80);
		this.label48.Name = "label48";
		this.label48.Size = new System.Drawing.Size(38, 13);
		this.label48.TabIndex = 45;
		this.label48.Text = "Day 4:";
		this.label47.AutoSize = true;
		this.label47.Location = new System.Drawing.Point(13, 8);
		this.label47.Name = "label47";
		this.label47.Size = new System.Drawing.Size(38, 13);
		this.label47.TabIndex = 44;
		this.label47.Text = "Day 1:";
		this.label46.AutoSize = true;
		this.label46.Location = new System.Drawing.Point(13, 56);
		this.label46.Name = "label46";
		this.label46.Size = new System.Drawing.Size(38, 13);
		this.label46.TabIndex = 43;
		this.label46.Text = "Day 3:";
		this.label45.AutoSize = true;
		this.label45.Location = new System.Drawing.Point(13, 32);
		this.label45.Name = "label45";
		this.label45.Size = new System.Drawing.Size(38, 13);
		this.label45.TabIndex = 42;
		this.label45.Text = "Day 2:";
		this.tabWipeSetting.Controls.Add(this.button44);
		this.tabWipeSetting.Controls.Add(this.button43);
		this.tabWipeSetting.Controls.Add(this.listDataAppWipe);
		this.tabWipeSetting.Controls.Add(this.button41);
		this.tabWipeSetting.Controls.Add(this.button42);
		this.tabWipeSetting.Controls.Add(this.button40);
		this.tabWipeSetting.Controls.Add(this.button39);
		this.tabWipeSetting.Controls.Add(this.listRRSWipeApps);
		this.tabWipeSetting.Controls.Add(this.listLeadWipeApps);
		this.tabWipeSetting.Controls.Add(this.cbRRSWipeApps);
		this.tabWipeSetting.Controls.Add(this.cbLeadWipeApps);
		this.tabWipeSetting.Location = new System.Drawing.Point(4, 22);
		this.tabWipeSetting.Name = "tabWipeSetting";
		this.tabWipeSetting.Padding = new System.Windows.Forms.Padding(3);
		this.tabWipeSetting.Size = new System.Drawing.Size(568, 318);
		this.tabWipeSetting.TabIndex = 6;
		this.tabWipeSetting.Text = "Wipe Setting";
		this.tabWipeSetting.UseVisualStyleBackColor = true;
		this.button44.Location = new System.Drawing.Point(510, 16);
		this.button44.Name = "button44";
		this.button44.Size = new System.Drawing.Size(46, 23);
		this.button44.TabIndex = 23;
		this.button44.Text = "Wipe";
		this.button44.UseVisualStyleBackColor = true;
		this.button44.Click += new System.EventHandler(button44_Click);
		this.button43.Location = new System.Drawing.Point(132, 16);
		this.button43.Name = "button43";
		this.button43.Size = new System.Drawing.Size(46, 23);
		this.button43.TabIndex = 22;
		this.button43.Text = "Wipe";
		this.button43.UseVisualStyleBackColor = true;
		this.button43.Click += new System.EventHandler(button43_Click);
		this.listDataAppWipe.FormattingEnabled = true;
		this.listDataAppWipe.Location = new System.Drawing.Point(213, 17);
		this.listDataAppWipe.Name = "listDataAppWipe";
		this.listDataAppWipe.Size = new System.Drawing.Size(139, 290);
		this.listDataAppWipe.TabIndex = 21;
		this.button41.Location = new System.Drawing.Point(358, 132);
		this.button41.Name = "button41";
		this.button41.Size = new System.Drawing.Size(23, 23);
		this.button41.TabIndex = 20;
		this.button41.Text = ">";
		this.button41.UseVisualStyleBackColor = true;
		this.button41.Click += new System.EventHandler(button41_Click_1);
		this.button42.Location = new System.Drawing.Point(358, 161);
		this.button42.Name = "button42";
		this.button42.Size = new System.Drawing.Size(23, 23);
		this.button42.TabIndex = 19;
		this.button42.Text = "<";
		this.button42.UseVisualStyleBackColor = true;
		this.button42.Click += new System.EventHandler(button42_Click);
		this.button40.Location = new System.Drawing.Point(184, 161);
		this.button40.Name = "button40";
		this.button40.Size = new System.Drawing.Size(23, 23);
		this.button40.TabIndex = 18;
		this.button40.Text = ">";
		this.button40.UseVisualStyleBackColor = true;
		this.button40.Click += new System.EventHandler(button40_Click);
		this.button39.Location = new System.Drawing.Point(184, 132);
		this.button39.Name = "button39";
		this.button39.Size = new System.Drawing.Size(23, 23);
		this.button39.TabIndex = 17;
		this.button39.Text = "<";
		this.button39.UseVisualStyleBackColor = true;
		this.button39.Click += new System.EventHandler(button39_Click);
		this.listRRSWipeApps.FormattingEnabled = true;
		this.listRRSWipeApps.Location = new System.Drawing.Point(387, 43);
		this.listRRSWipeApps.Name = "listRRSWipeApps";
		this.listRRSWipeApps.Size = new System.Drawing.Size(169, 264);
		this.listRRSWipeApps.TabIndex = 16;
		this.listLeadWipeApps.FormattingEnabled = true;
		this.listLeadWipeApps.Location = new System.Drawing.Point(10, 43);
		this.listLeadWipeApps.Name = "listLeadWipeApps";
		this.listLeadWipeApps.Size = new System.Drawing.Size(168, 264);
		this.listLeadWipeApps.TabIndex = 15;
		this.cbRRSWipeApps.AutoSize = true;
		this.cbRRSWipeApps.Location = new System.Drawing.Point(387, 20);
		this.cbRRSWipeApps.Name = "cbRRSWipeApps";
		this.cbRRSWipeApps.Size = new System.Drawing.Size(104, 17);
		this.cbRRSWipeApps.TabIndex = 14;
		this.cbRRSWipeApps.Text = "RRS Wipe Apps";
		this.cbRRSWipeApps.UseVisualStyleBackColor = true;
		this.cbRRSWipeApps.CheckedChanged += new System.EventHandler(checkBox3_CheckedChanged_1);
		this.cbLeadWipeApps.AutoSize = true;
		this.cbLeadWipeApps.Location = new System.Drawing.Point(10, 20);
		this.cbLeadWipeApps.Name = "cbLeadWipeApps";
		this.cbLeadWipeApps.Size = new System.Drawing.Size(105, 17);
		this.cbLeadWipeApps.TabIndex = 13;
		this.cbLeadWipeApps.Text = "Lead Wipe Apps";
		this.cbLeadWipeApps.UseVisualStyleBackColor = true;
		this.cbLeadWipeApps.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged);
		this.panel2.Controls.Add(this.label25);
		this.panel2.Controls.Add(this.comboTextFile);
		this.panel2.Controls.Add(this.btQuickConnect);
		this.panel2.Controls.Add(this.txtFileContent);
		this.panel2.Controls.Add(this.txtRandomFromFile);
		this.panel2.Controls.Add(this.btSaveTextFile);
		this.panel2.Location = new System.Drawing.Point(3, 2);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(571, 345);
		this.panel2.TabIndex = 70;
		this.panel2.Visible = false;
		this.label25.AutoSize = true;
		this.label25.Location = new System.Drawing.Point(332, 7);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(15, 13);
		this.label25.TabIndex = 25;
		this.label25.Text = "ip";
		this.comboTextFile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboTextFile.FormattingEnabled = true;
		this.comboTextFile.Location = new System.Drawing.Point(3, 3);
		this.comboTextFile.Name = "comboTextFile";
		this.comboTextFile.Size = new System.Drawing.Size(121, 21);
		this.comboTextFile.TabIndex = 0;
		this.comboTextFile.SelectedIndexChanged += new System.EventHandler(comboTextFile_SelectedIndexChanged);
		this.btQuickConnect.Location = new System.Drawing.Point(212, 2);
		this.btQuickConnect.Name = "btQuickConnect";
		this.btQuickConnect.Size = new System.Drawing.Size(114, 23);
		this.btQuickConnect.TabIndex = 4;
		this.btQuickConnect.Text = "Quick connect";
		this.btQuickConnect.UseVisualStyleBackColor = true;
		this.btQuickConnect.Click += new System.EventHandler(btQuickConnect_Click);
		this.txtFileContent.Location = new System.Drawing.Point(3, 30);
		this.txtFileContent.Name = "txtFileContent";
		this.txtFileContent.Size = new System.Drawing.Size(565, 311);
		this.txtFileContent.TabIndex = 1;
		this.txtFileContent.Text = "";
		this.txtRandomFromFile.Location = new System.Drawing.Point(348, 4);
		this.txtRandomFromFile.Name = "txtRandomFromFile";
		this.txtRandomFromFile.Size = new System.Drawing.Size(220, 20);
		this.txtRandomFromFile.TabIndex = 3;
		this.btSaveTextFile.Location = new System.Drawing.Point(129, 2);
		this.btSaveTextFile.Name = "btSaveTextFile";
		this.btSaveTextFile.Size = new System.Drawing.Size(75, 23);
		this.btSaveTextFile.TabIndex = 2;
		this.btSaveTextFile.Text = "Save";
		this.btSaveTextFile.UseVisualStyleBackColor = true;
		this.btSaveTextFile.Click += new System.EventHandler(btSaveTextFile_Click);
		this.panel1.Controls.Add(this.button45);
		this.panel1.Controls.Add(this.btnRefreshProtectData);
		this.panel1.Controls.Add(this.listApp);
		this.panel1.Controls.Add(this.btnRemoveAppData);
		this.panel1.Controls.Add(this.listViewAppFolders);
		this.panel1.Controls.Add(this.btnAddAppData);
		this.panel1.Controls.Add(this.btnBackSubFolder);
		this.panel1.Controls.Add(this.listViewAppProtected);
		this.panel1.Controls.Add(this.btnGetSubFolder);
		this.panel1.Controls.Add(this.textBox10);
		this.panel1.Controls.Add(this.btnRefreshAppList);
		this.panel1.Controls.Add(this.label38);
		this.panel1.Location = new System.Drawing.Point(6, 3);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(566, 334);
		this.panel1.TabIndex = 38;
		this.panel1.Visible = false;
		this.button45.Location = new System.Drawing.Point(3, 3);
		this.button45.Name = "button45";
		this.button45.Size = new System.Drawing.Size(145, 29);
		this.button45.TabIndex = 37;
		this.button45.Text = "Get ALL Protect Data";
		this.button45.UseVisualStyleBackColor = true;
		this.button45.Click += new System.EventHandler(button45_Click);
		this.btnRefreshProtectData.BackgroundImage = AutoLead.Properties.Resources.arrow_refresh;
		this.btnRefreshProtectData.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnRefreshProtectData.Location = new System.Drawing.Point(530, 174);
		this.btnRefreshProtectData.Name = "btnRefreshProtectData";
		this.btnRefreshProtectData.Size = new System.Drawing.Size(30, 30);
		this.btnRefreshProtectData.TabIndex = 36;
		this.btnRefreshProtectData.UseVisualStyleBackColor = true;
		this.btnRefreshProtectData.Click += new System.EventHandler(btnRefreshProtectData_Click);
		this.listApp.FormattingEnabled = true;
		this.listApp.Location = new System.Drawing.Point(3, 41);
		this.listApp.Name = "listApp";
		this.listApp.Size = new System.Drawing.Size(181, 290);
		this.listApp.Sorted = true;
		this.listApp.TabIndex = 25;
		this.listApp.SelectedIndexChanged += new System.EventHandler(listApp_SelectedIndexChanged);
		this.listApp.DoubleClick += new System.EventHandler(listApp_DoubleClick);
		this.btnRemoveAppData.BackgroundImage = AutoLead.Properties.Resources.DeleteRed;
		this.btnRemoveAppData.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnRemoveAppData.Location = new System.Drawing.Point(530, 300);
		this.btnRemoveAppData.Name = "btnRemoveAppData";
		this.btnRemoveAppData.Size = new System.Drawing.Size(30, 30);
		this.btnRemoveAppData.TabIndex = 35;
		this.btnRemoveAppData.UseVisualStyleBackColor = true;
		this.btnRemoveAppData.Click += new System.EventHandler(deleteDataBtn_Click);
		this.listViewAppFolders.HideSelection = false;
		this.listViewAppFolders.LargeImageList = this.imageList1;
		this.listViewAppFolders.Location = new System.Drawing.Point(189, 41);
		this.listViewAppFolders.MultiSelect = false;
		this.listViewAppFolders.Name = "listViewAppFolders";
		this.listViewAppFolders.Size = new System.Drawing.Size(373, 127);
		this.listViewAppFolders.SmallImageList = this.imageList1;
		this.listViewAppFolders.TabIndex = 26;
		this.listViewAppFolders.UseCompatibleStateImageBehavior = false;
		this.listViewAppFolders.View = System.Windows.Forms.View.List;
		this.listViewAppFolders.DoubleClick += new System.EventHandler(listViewAppFolders_DoubleClick_1);
		this.listViewAppFolders.KeyDown += new System.Windows.Forms.KeyEventHandler(listViewAppFolders_KeyDown);
		this.btnAddAppData.BackgroundImage = AutoLead.Properties.Resources._200px_Green_cross_svg;
		this.btnAddAppData.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnAddAppData.Location = new System.Drawing.Point(531, 137);
		this.btnAddAppData.Name = "btnAddAppData";
		this.btnAddAppData.Size = new System.Drawing.Size(30, 30);
		this.btnAddAppData.TabIndex = 34;
		this.btnAddAppData.UseVisualStyleBackColor = true;
		this.btnAddAppData.Click += new System.EventHandler(protectDataBtn_Click);
		this.btnBackSubFolder.BackgroundImage = AutoLead.Properties.Resources.back2;
		this.btnBackSubFolder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnBackSubFolder.Location = new System.Drawing.Point(188, 3);
		this.btnBackSubFolder.Name = "btnBackSubFolder";
		this.btnBackSubFolder.Size = new System.Drawing.Size(30, 30);
		this.btnBackSubFolder.TabIndex = 29;
		this.btnBackSubFolder.UseVisualStyleBackColor = true;
		this.btnBackSubFolder.Click += new System.EventHandler(btnBackSubFolder_Click);
		this.listViewAppProtected.HideSelection = false;
		this.listViewAppProtected.LargeImageList = this.imageList1;
		this.listViewAppProtected.Location = new System.Drawing.Point(188, 207);
		this.listViewAppProtected.MultiSelect = false;
		this.listViewAppProtected.Name = "listViewAppProtected";
		this.listViewAppProtected.Size = new System.Drawing.Size(373, 124);
		this.listViewAppProtected.SmallImageList = this.imageList1;
		this.listViewAppProtected.TabIndex = 33;
		this.listViewAppProtected.UseCompatibleStateImageBehavior = false;
		this.listViewAppProtected.View = System.Windows.Forms.View.List;
		this.listViewAppProtected.KeyDown += new System.Windows.Forms.KeyEventHandler(listViewAppProtecte_KeyDown);
		this.listViewAppProtected.MouseClick += new System.Windows.Forms.MouseEventHandler(listViewAppProtecte_MouseClick);
		this.btnGetSubFolder.BackgroundImage = AutoLead.Properties.Resources.enter;
		this.btnGetSubFolder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnGetSubFolder.Location = new System.Drawing.Point(531, 3);
		this.btnGetSubFolder.Name = "btnGetSubFolder";
		this.btnGetSubFolder.Size = new System.Drawing.Size(30, 30);
		this.btnGetSubFolder.TabIndex = 30;
		this.btnGetSubFolder.UseVisualStyleBackColor = true;
		this.btnGetSubFolder.Click += new System.EventHandler(btnGetSubFolder_Click);
		this.textBox10.Location = new System.Drawing.Point(224, 7);
		this.textBox10.Name = "textBox10";
		this.textBox10.ReadOnly = true;
		this.textBox10.Size = new System.Drawing.Size(302, 20);
		this.textBox10.TabIndex = 28;
		this.btnRefreshAppList.BackgroundImage = AutoLead.Properties.Resources.arrow_refresh;
		this.btnRefreshAppList.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnRefreshAppList.Location = new System.Drawing.Point(154, 3);
		this.btnRefreshAppList.Name = "btnRefreshAppList";
		this.btnRefreshAppList.Size = new System.Drawing.Size(30, 30);
		this.btnRefreshAppList.TabIndex = 32;
		this.btnRefreshAppList.UseVisualStyleBackColor = true;
		this.btnRefreshAppList.Click += new System.EventHandler(btnRefreshAppList_Click);
		this.label38.AutoSize = true;
		this.label38.Location = new System.Drawing.Point(189, 191);
		this.label38.Name = "label38";
		this.label38.Size = new System.Drawing.Size(107, 13);
		this.label38.TabIndex = 27;
		this.label38.Text = "List of protected data";
		this.autoreconnect.AutoSize = true;
		this.autoreconnect.Checked = true;
		this.autoreconnect.CheckState = System.Windows.Forms.CheckState.Checked;
		this.autoreconnect.Location = new System.Drawing.Point(381, 419);
		this.autoreconnect.Name = "autoreconnect";
		this.autoreconnect.Size = new System.Drawing.Size(104, 17);
		this.autoreconnect.TabIndex = 19;
		this.autoreconnect.Text = "Auto Reconnect";
		this.autoreconnect.UseVisualStyleBackColor = true;
		this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
		this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.deleteToolStripMenuItem });
		this.contextMenuStrip1.Name = "contextMenuStrip1";
		this.contextMenuStrip1.Size = new System.Drawing.Size(108, 26);
		this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
		this.deleteToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
		this.deleteToolStripMenuItem.Text = "Delete";
		this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(24, 24);
		this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.deleteToolStripMenuItem1, this.moveToSlotToolStripMenuItem });
		this.contextMenuStrip2.Name = "contextMenuStrip2";
		this.contextMenuStrip2.Size = new System.Drawing.Size(143, 48);
		this.deleteToolStripMenuItem1.Name = "deleteToolStripMenuItem1";
		this.deleteToolStripMenuItem1.Size = new System.Drawing.Size(142, 22);
		this.deleteToolStripMenuItem1.Text = "Delete";
		this.moveToSlotToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.toolStripMenuItem1 });
		this.moveToSlotToolStripMenuItem.Name = "moveToSlotToolStripMenuItem";
		this.moveToSlotToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
		this.moveToSlotToolStripMenuItem.Text = "Move To Slot";
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Size = new System.Drawing.Size(103, 22);
		this.toolStripMenuItem1.Text = "None";
		this.contextMenuStrip4.ImageScalingSize = new System.Drawing.Size(24, 24);
		this.contextMenuStrip4.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.deleteToolStripMenuItem2 });
		this.contextMenuStrip4.Name = "contextMenuStrip4";
		this.contextMenuStrip4.Size = new System.Drawing.Size(108, 26);
		this.deleteToolStripMenuItem2.Name = "deleteToolStripMenuItem2";
		this.deleteToolStripMenuItem2.Size = new System.Drawing.Size(107, 22);
		this.deleteToolStripMenuItem2.Text = "Delete";
		this.l_autover.AutoSize = true;
		this.l_autover.Location = new System.Drawing.Point(9, 421);
		this.l_autover.Name = "l_autover";
		this.l_autover.Size = new System.Drawing.Size(93, 13);
		this.l_autover.TabIndex = 20;
		this.l_autover.Text = "AutoLead version:";
		this.cbTitTit.AutoSize = true;
		this.cbTitTit.Location = new System.Drawing.Point(483, 444);
		this.cbTitTit.Name = "cbTitTit";
		this.cbTitTit.Size = new System.Drawing.Size(47, 17);
		this.cbTitTit.TabIndex = 21;
		this.cbTitTit.Text = "Alert";
		this.cbTitTit.UseVisualStyleBackColor = true;
		this.cbTitTit.Visible = false;
		this.cbTitTit.CheckedChanged += new System.EventHandler(cbTitTit_CheckedChanged);
		this.labelDateExpired.AutoSize = true;
		this.labelDateExpired.Location = new System.Drawing.Point(9, 406);
		this.labelDateExpired.Name = "labelDateExpired";
		this.labelDateExpired.Size = new System.Drawing.Size(73, 13);
		this.labelDateExpired.TabIndex = 22;
		this.labelDateExpired.Text = "Date expired: ";
		this.txtVersion.AutoSize = true;
		this.txtVersion.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.txtVersion.Location = new System.Drawing.Point(551, 440);
		this.txtVersion.Name = "txtVersion";
		this.txtVersion.Size = new System.Drawing.Size(0, 13);
		this.txtVersion.TabIndex = 23;
		this.timer1.Interval = 5000;
		this.timer1.Tick += new System.EventHandler(timer1_Tick);
		this.button38.Location = new System.Drawing.Point(491, 391);
		this.button38.Name = "button38";
		this.button38.Size = new System.Drawing.Size(102, 23);
		this.button38.TabIndex = 24;
		this.button38.Text = "Quick Connect";
		this.button38.UseVisualStyleBackColor = true;
		this.button38.Click += new System.EventHandler(button38_Click);
		this.combVer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combVer.FormattingEnabled = true;
		this.combVer.Items.AddRange(new object[1] { "v11" });
		this.combVer.Location = new System.Drawing.Point(530, 417);
		this.combVer.Name = "combVer";
		this.combVer.Size = new System.Drawing.Size(62, 21);
		this.combVer.TabIndex = 27;
		this.combVer.SelectedIndexChanged += new System.EventHandler(combVer_SelectedIndexChanged);
		this.tabControl4.Controls.Add(this.tabPage13);
		this.tabControl4.Controls.Add(this.tabPage14);
		this.tabControl4.Controls.Add(this.tabPage15);
		this.tabControl4.Controls.Add(this.tabPage16);
		this.tabControl4.Controls.Add(this.tabPage5);
		this.tabControl4.Controls.Add(this.tabPage17);
		this.tabControl4.Controls.Add(this.tabPage18);
		this.tabControl4.Controls.Add(this.tabPage19);
		this.tabControl4.Controls.Add(this.tabPage21);
		this.tabControl4.Location = new System.Drawing.Point(620, 3);
		this.tabControl4.Name = "tabControl4";
		this.tabControl4.SelectedIndex = 0;
		this.tabControl4.Size = new System.Drawing.Size(586, 376);
		this.tabControl4.TabIndex = 70;
		this.tabControl4.Visible = false;
		this.tabPage13.Controls.Add(this.tabControl2);
		this.tabPage13.Location = new System.Drawing.Point(4, 22);
		this.tabPage13.Name = "tabPage13";
		this.tabPage13.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage13.Size = new System.Drawing.Size(578, 350);
		this.tabPage13.TabIndex = 0;
		this.tabPage13.Text = "Proxy";
		this.tabPage13.UseVisualStyleBackColor = true;
		this.tabPage14.Controls.Add(this.tabControl3);
		this.tabPage14.Location = new System.Drawing.Point(4, 22);
		this.tabPage14.Name = "tabPage14";
		this.tabPage14.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage14.Size = new System.Drawing.Size(578, 350);
		this.tabPage14.TabIndex = 1;
		this.tabPage14.Text = "Manager";
		this.tabPage14.UseVisualStyleBackColor = true;
		this.tabPage15.Controls.Add(this.panel2);
		this.tabPage15.Location = new System.Drawing.Point(4, 22);
		this.tabPage15.Name = "tabPage15";
		this.tabPage15.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage15.Size = new System.Drawing.Size(578, 350);
		this.tabPage15.TabIndex = 2;
		this.tabPage15.Text = "TextFile";
		this.tabPage15.UseVisualStyleBackColor = true;
		this.tabPage16.Controls.Add(this.panel1);
		this.tabPage16.Location = new System.Drawing.Point(4, 22);
		this.tabPage16.Name = "tabPage16";
		this.tabPage16.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage16.Size = new System.Drawing.Size(578, 350);
		this.tabPage16.TabIndex = 3;
		this.tabPage16.Text = "AppData";
		this.tabPage16.UseVisualStyleBackColor = true;
		this.tabPage5.Controls.Add(this.cbSkipOpenApp);
		this.tabPage5.Controls.Add(this.cbLimitRunTime);
		this.tabPage5.Controls.Add(this.checkFixRRS);
		this.tabPage5.Controls.Add(this.cbNetworkSave);
		this.tabPage5.Controls.Add(this.label70);
		this.tabPage5.Controls.Add(this.cbChangeInfoLead);
		this.tabPage5.Controls.Add(this.cbSaveDevice);
		this.tabPage5.Controls.Add(this.numCountRun);
		this.tabPage5.Controls.Add(this.cbWipeAppLead);
		this.tabPage5.Controls.Add(this.checkPassnew);
		this.tabPage5.Controls.Add(this.label66);
		this.tabPage5.Controls.Add(this.numRatepassmew);
		this.tabPage5.Controls.Add(this.label140);
		this.tabPage5.Controls.Add(this.safariX3);
		this.tabPage5.Controls.Add(this.txtTimeStop);
		this.tabPage5.Controls.Add(this.cbCheckIPAppstore);
		this.tabPage5.Controls.Add(this.label139);
		this.tabPage5.Controls.Add(this.txtTimeStart);
		this.tabPage5.Controls.Add(this.safariY3);
		this.tabPage5.Controls.Add(this.checkAutoStop);
		this.tabPage5.Controls.Add(this.checkAutoStart);
		this.tabPage5.Controls.Add(this.checkSmartLink);
		this.tabPage5.Location = new System.Drawing.Point(4, 22);
		this.tabPage5.Name = "tabPage5";
		this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage5.Size = new System.Drawing.Size(578, 350);
		this.tabPage5.TabIndex = 4;
		this.tabPage5.Text = "AutoLead";
		this.tabPage5.UseVisualStyleBackColor = true;
		this.tabPage17.Controls.Add(this.combProxytoolAfterRRS);
		this.tabPage17.Controls.Add(this.button36);
		this.tabPage17.Controls.Add(this.button56);
		this.tabPage17.Controls.Add(this.button65);
		this.tabPage17.Controls.Add(this.cbRRSScriptRieng);
		this.tabPage17.Controls.Add(this.button35);
		this.tabPage17.Controls.Add(this.cbRRSThenLead);
		this.tabPage17.Controls.Add(this.button66);
		this.tabPage17.Controls.Add(this.label8);
		this.tabPage17.Controls.Add(this.label137);
		this.tabPage17.Controls.Add(this.numRRSTimeWait);
		this.tabPage17.Controls.Add(this.numRRSLoop);
		this.tabPage17.Controls.Add(this.label9);
		this.tabPage17.Controls.Add(this.label135);
		this.tabPage17.Controls.Add(this.cbUseScriptRRS);
		this.tabPage17.Controls.Add(this.cbRRSLoop);
		this.tabPage17.Controls.Add(this.cbRRSRandomScript);
		this.tabPage17.Controls.Add(this.cbRandomRRS);
		this.tabPage17.Controls.Add(this.cbCheckCountryRRS);
		this.tabPage17.Location = new System.Drawing.Point(4, 22);
		this.tabPage17.Name = "tabPage17";
		this.tabPage17.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage17.Size = new System.Drawing.Size(578, 350);
		this.tabPage17.TabIndex = 5;
		this.tabPage17.Text = "RRS";
		this.tabPage17.UseVisualStyleBackColor = true;
		this.tabPage18.Controls.Add(this.btInstallDeb2);
		this.tabPage18.Controls.Add(this.button62);
		this.tabPage18.Controls.Add(this.numDeviceImport);
		this.tabPage18.Controls.Add(this.button30);
		this.tabPage18.Controls.Add(this.button57);
		this.tabPage18.Controls.Add(this.groupBox12);
		this.tabPage18.Controls.Add(this.label73);
		this.tabPage18.Controls.Add(this.button4);
		this.tabPage18.Controls.Add(this.numLimitWrong);
		this.tabPage18.Controls.Add(this.button51);
		this.tabPage18.Controls.Add(this.label72);
		this.tabPage18.Controls.Add(this.button50);
		this.tabPage18.Controls.Add(this.checkStopWhenWrong);
		this.tabPage18.Controls.Add(this.button49);
		this.tabPage18.Controls.Add(this.cbFileInstall);
		this.tabPage18.Controls.Add(this.button48);
		this.tabPage18.Controls.Add(this.label32);
		this.tabPage18.Controls.Add(this.button47);
		this.tabPage18.Controls.Add(this.checkAppWrong);
		this.tabPage18.Controls.Add(this.button52);
		this.tabPage18.Controls.Add(this.btInstallDeb);
		this.tabPage18.Controls.Add(this.button53);
		this.tabPage18.Controls.Add(this.button54);
		this.tabPage18.Controls.Add(this.button7);
		this.tabPage18.Controls.Add(this.button6);
		this.tabPage18.Controls.Add(this.button5);
		this.tabPage18.Location = new System.Drawing.Point(4, 22);
		this.tabPage18.Name = "tabPage18";
		this.tabPage18.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage18.Size = new System.Drawing.Size(578, 350);
		this.tabPage18.TabIndex = 6;
		this.tabPage18.Text = "Settings";
		this.tabPage18.UseVisualStyleBackColor = true;
		this.tabPage19.Controls.Add(this.expandScriptBtn);
		this.tabPage19.Controls.Add(this.btRecord);
		this.tabPage19.Controls.Add(this.groupBox3);
		this.tabPage19.Location = new System.Drawing.Point(4, 22);
		this.tabPage19.Name = "tabPage19";
		this.tabPage19.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage19.Size = new System.Drawing.Size(578, 350);
		this.tabPage19.TabIndex = 7;
		this.tabPage19.Text = "tabPage19";
		this.tabPage19.UseVisualStyleBackColor = true;
		this.tabPage21.Location = new System.Drawing.Point(4, 22);
		this.tabPage21.Name = "tabPage21";
		this.tabPage21.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage21.Size = new System.Drawing.Size(578, 350);
		this.tabPage21.TabIndex = 8;
		this.tabPage21.Text = "tabPage21";
		this.tabPage21.UseVisualStyleBackColor = true;
		this.label76.AutoSize = true;
		this.label76.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label76.Location = new System.Drawing.Point(16, 124);
		this.label76.Name = "label76";
		this.label76.Size = new System.Drawing.Size(90, 25);
		this.label76.TabIndex = 4;
		this.label76.Text = "Balance";
		this.btWithdraw.Enabled = false;
		this.btWithdraw.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btWithdraw.Location = new System.Drawing.Point(21, 222);
		this.btWithdraw.Name = "btWithdraw";
		this.btWithdraw.Size = new System.Drawing.Size(538, 54);
		this.btWithdraw.TabIndex = 0;
		this.btWithdraw.Text = "RÚT TIỀN";
		this.btWithdraw.UseVisualStyleBackColor = true;
		this.btWithdraw.Click += new System.EventHandler(button67_Click);
		this.label75.AutoSize = true;
		this.label75.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label75.Location = new System.Drawing.Point(16, 74);
		this.label75.Name = "label75";
		this.label75.Size = new System.Drawing.Size(91, 25);
		this.label75.TabIndex = 3;
		this.label75.Text = "Link Gift";
		this.txtLinkGift.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtLinkGift.Location = new System.Drawing.Point(113, 72);
		this.txtLinkGift.Name = "txtLinkGift";
		this.txtLinkGift.ReadOnly = true;
		this.txtLinkGift.Size = new System.Drawing.Size(446, 31);
		this.txtLinkGift.TabIndex = 1;
		this.txtBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtBalance.Location = new System.Drawing.Point(113, 121);
		this.txtBalance.Name = "txtBalance";
		this.txtBalance.ReadOnly = true;
		this.txtBalance.Size = new System.Drawing.Size(446, 31);
		this.txtBalance.TabIndex = 2;
		this.timer2.Interval = 1800000;
		this.timer2.Tick += new System.EventHandler(timer2_Tick_1);
		this.tabPage20.Controls.Add(this.combPhong);
		this.tabPage20.Controls.Add(this.label77);
		this.tabPage20.Controls.Add(this.lbWithdraw);
		this.tabPage20.Controls.Add(this.label76);
		this.tabPage20.Controls.Add(this.txtLinkGift);
		this.tabPage20.Controls.Add(this.btWithdraw);
		this.tabPage20.Controls.Add(this.txtBalance);
		this.tabPage20.Controls.Add(this.label75);
		this.tabPage20.Location = new System.Drawing.Point(4, 22);
		this.tabPage20.Name = "tabPage20";
		this.tabPage20.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage20.Size = new System.Drawing.Size(582, 296);
		this.tabPage20.TabIndex = 10;
		this.tabPage20.Text = "Withdraw";
		this.tabPage20.UseVisualStyleBackColor = true;
		this.lbWithdraw.AutoSize = true;
		this.lbWithdraw.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lbWithdraw.Location = new System.Drawing.Point(16, 174);
		this.lbWithdraw.Name = "lbWithdraw";
		this.lbWithdraw.Size = new System.Drawing.Size(0, 25);
		this.lbWithdraw.TabIndex = 5;
		this.label77.AutoSize = true;
		this.label77.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label77.Location = new System.Drawing.Point(16, 22);
		this.label77.Name = "label77";
		this.label77.Size = new System.Drawing.Size(74, 25);
		this.label77.TabIndex = 6;
		this.label77.Text = "Phòng";
		this.combPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.combPhong.Enabled = false;
		this.combPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.combPhong.FormattingEnabled = true;
		this.combPhong.Items.AddRange(new object[36]
		{
			"phong1", "phong2", "phong3", "phong4", "phong5", "phong6", "phong7", "phong8", "phong9", "phong10",
			"kenh1", "kenh2", "kenh3", "kenh4", "kenh5", "kenh6", "kenh7", "kenh8", "kenh9", "kenh10",
			"kenh11", "kenh12", "kenh13", "kenh14", "kenh15", "phong11", "phong12", "phong13", "phong14", "phong15",
			"phong16", "phong17", "phong18", "phong19", "phong20", "kenh7.3"
		});
		this.combPhong.Location = new System.Drawing.Point(113, 22);
		this.combPhong.Name = "combPhong";
		this.combPhong.Size = new System.Drawing.Size(446, 33);
		this.combPhong.TabIndex = 7;
		this.myVncControl1.AllowClipboardSharingFromServer = false;
		this.myVncControl1.AllowClipboardSharingToServer = false;
		this.myVncControl1.BackColor = System.Drawing.Color.Black;
		this.myVncControl1.BackgroundImage = AutoLead.Properties.Resources._1234;
		this.myVncControl1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		vncClient.MaxUpdateRate = 15.0;
		vncClient.UserData = null;
		this.myVncControl1.Client = vncClient;
		this.myVncControl1.Location = new System.Drawing.Point(398, 0);
		this.myVncControl1.Name = "myVncControl1";
		this.myVncControl1.ScaleX = 1.0;
		this.myVncControl1.ScaleY = 1.0;
		this.myVncControl1.Size = new System.Drawing.Size(184, 296);
		this.myVncControl1.SizeMode = RemoteViewing.Windows.Forms.VncControlSizeMode.Stretch;
		this.myVncControl1.TabIndex = 30;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		base.ClientSize = new System.Drawing.Size(596, 466);
		base.Controls.Add(this.tabControl4);
		base.Controls.Add(this.combVer);
		base.Controls.Add(this.button38);
		base.Controls.Add(this.txtVersion);
		base.Controls.Add(this.labelDateExpired);
		base.Controls.Add(this.cbTitTit);
		base.Controls.Add(this.l_autover);
		base.Controls.Add(this.autoreconnect);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.labelSerial);
		base.Controls.Add(this.DeviceIpControl);
		base.Controls.Add(this.btConnect);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.lblStatusMsg);
		base.Controls.Add(this.btClose);
		base.Controls.Add(this.Contact);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "Form1Reg";
		this.Text = "HPAutolead";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(Form1_FormClosed);
		base.Load += new System.EventHandler(Form1_Load);
		this.tabControl1.ResumeLayout(false);
		this.tabPageScriptAL.ResumeLayout(false);
		this.tabPageScriptAL.PerformLayout();
		this.tabPageScriptRRS.ResumeLayout(false);
		this.tabPageScriptRRS.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numScriptPerDay).EndInit();
		this.tabPage1.ResumeLayout(false);
		this.tabPage1.PerformLayout();
		this.tabPage6.ResumeLayout(false);
		this.tabPage6.PerformLayout();
		this.tabPage8.ResumeLayout(false);
		this.tabPage8.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numericPort).EndInit();
		this.tabSupport.ResumeLayout(false);
		this.tabSupport.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.groupBox5.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.contextMenuScript.ResumeLayout(false);
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.trackBar1).EndInit();
		this.tabRRS.ResumeLayout(false);
		this.tabRRS.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numRRSLoop).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numRRSTimeWait).EndInit();
		this.tabControl2.ResumeLayout(false);
		this.tabPage3.ResumeLayout(false);
		this.tabPage3.PerformLayout();
		this.tabPage4.ResumeLayout(false);
		this.tabPage4.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.tabPage9.ResumeLayout(false);
		this.tabPage9.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dataMicro).EndInit();
		this.tabPage2.ResumeLayout(false);
		this.tabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numAddminMicro2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numAddminMicro).EndInit();
		this.tabPage11.ResumeLayout(false);
		this.tabPage11.PerformLayout();
		this.tabPage7.ResumeLayout(false);
		this.tabPage7.PerformLayout();
		this.tabPage12.ResumeLayout(false);
		this.tabAutolead.ResumeLayout(false);
		this.tabAutolead.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numBackupRate).EndInit();
		((System.ComponentModel.ISupportInitialize)this.itunesY).EndInit();
		((System.ComponentModel.ISupportInitialize)this.itunesX).EndInit();
		((System.ComponentModel.ISupportInitialize)this.safariY).EndInit();
		((System.ComponentModel.ISupportInitialize)this.safariX).EndInit();
		((System.ComponentModel.ISupportInitialize)this.safariY3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.safariX3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numRatepassmew).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numCountRun).EndInit();
		this.Contact.ResumeLayout(false);
		this.tabSetting.ResumeLayout(false);
		this.groupBox6.ResumeLayout(false);
		this.groupBox6.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.longtitude).EndInit();
		((System.ComponentModel.ISupportInitialize)this.latitude).EndInit();
		this.groupBox7.ResumeLayout(false);
		this.groupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numMaxRestoreRRS).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numMaxWipeData).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numMaxLoadUrl).EndInit();
		this.groupBox9.ResumeLayout(false);
		this.groupBox9.PerformLayout();
		this.tabScript.ResumeLayout(false);
		this.tabPage10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dataWin1).EndInit();
		this.groupBox12.ResumeLayout(false);
		this.groupBox12.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numLimitWrong).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numDeviceImport).EndInit();
		this.tabControl3.ResumeLayout(false);
		this.tabAutoleadManager.ResumeLayout(false);
		this.groupBox11.ResumeLayout(false);
		this.groupBox11.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numOffTime4Gl).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numOffTime3Gl).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numOffTime2Gl).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numOffTime1Gl).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dataWinAutolead).EndInit();
		this.tabRRSManager.ResumeLayout(false);
		this.tabRRSManager.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numOldRRSDay).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numLimitRRS).EndInit();
		this.groupBox8.ResumeLayout(false);
		this.groupBox8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dataAutoleadWin).EndInit();
		this.tabSplit.ResumeLayout(false);
		this.tabSplit.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dataAutoleadWin2).EndInit();
		this.tabSelectRRS.ResumeLayout(false);
		this.tabSelectRRS.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dataWinAutolead2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS30max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS30min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS29max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS29min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS28max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS27max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS26max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS25max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS28min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS27min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS26min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS25min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS24max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS23max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS22max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS21max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS24min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS23min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS22min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS21min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS20max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS20min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS19max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS19min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS18max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS17max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS16max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS15max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS18min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS17min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS16min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS15min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS14max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS13max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS12max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS11max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS14min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS13min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS12min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS11min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS10max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS10min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS9max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS9min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS8max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS7max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS6max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS5max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS8min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS7min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS6min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS5min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS4max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS3max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS2max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS1max).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS4min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS3min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS2min).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RRS1min).EndInit();
		this.tabWipeSetting.ResumeLayout(false);
		this.tabWipeSetting.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.contextMenuStrip1.ResumeLayout(false);
		this.contextMenuStrip2.ResumeLayout(false);
		this.contextMenuStrip4.ResumeLayout(false);
		this.tabControl4.ResumeLayout(false);
		this.tabPage13.ResumeLayout(false);
		this.tabPage14.ResumeLayout(false);
		this.tabPage15.ResumeLayout(false);
		this.tabPage16.ResumeLayout(false);
		this.tabPage5.ResumeLayout(false);
		this.tabPage5.PerformLayout();
		this.tabPage17.ResumeLayout(false);
		this.tabPage17.PerformLayout();
		this.tabPage18.ResumeLayout(false);
		this.tabPage18.PerformLayout();
		this.tabPage19.ResumeLayout(false);
		this.tabPage20.ResumeLayout(false);
		this.tabPage20.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public Form1Reg(string param)
	{
		InitializeComponent();
		txtDomainRRS.Text = Settings.Default.domainrrs;
		changeslocal = 0;
		changesssh = 0;
		c_listofflocal = 0;
		c_sshlocal = 0;
		c_viplocal = 0;
		c_othersettinglocal = 0;
		c_startalllocal = 0;
		c_resetalllocal = 0;
		c_stopalllocal = 0;
		scriptstatus = "stop";
		listGeo = new List<geo>();
		_sshssh = false;
		documentfolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\";
		offerListItem = new List<offerItem>();
		offerListItemGlobal = new List<offerItem>();
		deviceComm = new DeviceCommunicator();
		cmd = new command(deviceComm);
		cmdResult = new commandResult();
		DeviceInfo = new deviceInfo();
		AppList = new List<appDetail>();
		listbackup = new List<backup>();
		listvipacc = new List<vipaccount>();
		maxwait = 120;
		bitproc = new Process();
		runningstt = EnumRunningSTT.NOT_RUN;
		components = null;
		Random random = new Random();
		foreach (TimeZoneInfo systemTimeZone in TimeZoneInfo.GetSystemTimeZones())
		{
			cbRRSTimeZone.Items.Add(systemTimeZone);
		}
		cbRRSTimeZone.SelectedItem = TimeZoneInfo.Local;
		numericPort.Value = TryGetUnusedPort();
		DeviceIpControl.Text = Settings.Default.ipaddress;
		RunData.getInstance().loadAllData();
		foreach (Carrier carrier in RunData.getInstance().carrierList)
		{
			comFakeCountry.Items.Add(Utils.getCountryNameFromCountryCode(carrier.ISOCountryCode));
		}
		comFakeCountry.Text = "United States";
		foreach (RegionInfo item in RunData.getInstance().regioninfolist)
		{
			comFakeRegion.Items.Add(item.EnglishName);
		}
		comFakeRegion.Text = "United States";
		foreach (languagecode item2 in RunData.getInstance().listLanguageCode)
		{
			comFakeLanguage.Items.Add(item2.langname);
		}
		comFakeLanguage.Text = "English";
		lvwColumnSorter = new ListViewColumnSorter();
		listViewRRS.ListViewItemSorter = lvwColumnSorter;
		listViewRRS.OwnerDraw = true;
		ipAddressControl1.Text = NetworkHelper.getLocalIpAddress();
		ImageList smallImageList = new ImageList
		{
			ImageSize = new Size(1, 30)
		};
		listView1.SmallImageList = smallImageList;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(Application.ExecutablePath);
		Process[] processesByName = Process.GetProcessesByName(fileNameWithoutExtension);
		List<string> strs = new List<string>();
		Process[] array = processesByName;
		initAutoLeadTab();
		for (int i = 0; i < array.Length; i++)
		{
			string mainWindowTitle = array[i].MainWindowTitle;
			if (mainWindowTitle != "")
			{
				strs.Add(mainWindowTitle.Split(new string[1] { "|" }, StringSplitOptions.None)[0]);
			}
		}
		if (param == "start")
		{
			new Thread((ThreadStart)delegate
			{
				string path3 = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "//iplist.txt";
				if (!File.Exists(path3))
				{
					path3 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "//TextFile//iplist.txt";
				}
				string[] array3 = File.ReadAllLines(path3);
				for (int j = 0; j < array3.Length; j++)
				{
					string text = array3[j].Split(new string[1] { "." }, StringSplitOptions.None)[3];
					string[] array4 = text.Split(':');
					if (array4.Length == 2 && string.Join(",", strs).IndexOf(array4[0]) < 0)
					{
						Process process = new Process();
						process.StartInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "\\" + Path.GetFileName(Application.ExecutablePath);
						process.StartInfo.WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory;
						process.StartInfo.Arguments = array3[j];
						process.Start();
						Thread.Sleep(500);
					}
					Thread.Sleep(200);
				}
				Application.Exit();
				Environment.Exit(0);
			}).Start();
		}
		if (param != "none")
		{
			try
			{
				string[] array2 = param.Split(':');
				DeviceIpControl.Text = array2[0];
				combVer.SelectedIndex = 0;
				if (array2.Length != 0)
				{
					if (array2[1] == "10")
					{
						combVer.SelectedIndex = 1;
					}
					else if (array2[1] == "11")
					{
						combVer.SelectedIndex = 2;
					}
					else
					{
						combVer.SelectedIndex = 0;
					}
				}
			}
			catch
			{
			}
			button2_Click(null, null);
		}
		try
		{
			Text = DeviceIpControl.Text.Split(new string[1] { "." }, StringSplitOptions.None)[3] + " | " + numericPort.Value + " | Disconnected";
		}
		catch
		{
		}
		Dictionary<string, ThreadStart> delegateMap = new Dictionary<string, ThreadStart>
		{
			{ "AutoLeadThread", autoLeadThread },
			{ "RRSThread", autoRRS },
			{ "BackupThread", backupthread },
			{ "WipeThread", wipethread },
			{ "ChangeIpThread", threadchangeIP },
			{ "ReconnectThread", reconnect },
			{ "ExeScriptThread", excutescriptthread1 },
			{ "ExeScriptThreadAL", excutescriptthreadAL },
			{ "ExeScriptThreadRRS", excutescriptthreadRRS }
		};
		ThreadManager.getInstance().init(delegateMap);
		loadListFileText();
		loadcountryVipToCode();
		if (!Directory.Exists("C:\\" + "AutoleadManager\\"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\");
		}
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "cmd"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "cmd");
		}
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "SSH"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "SSH");
		}
		try
		{
			string path = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\numLimitRRS.dat";
			if (File.Exists(path))
			{
				numLimitRRS.Value = int.Parse(File.ReadAllText(path));
			}
		}
		catch
		{
		}
		try
		{
			string path2 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\numOldRRSDay.dat";
			if (File.Exists(path2))
			{
				numOldRRSDay.Value = int.Parse(File.ReadAllText(path2));
			}
		}
		catch
		{
		}
	}

	private void loadcountryVipToCode()
	{
		try
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + "\\countrycodex.dat";
			if (File.Exists(path))
			{
				countryVipToCode = File.ReadAllLines(path).ToList();
			}
		}
		catch
		{
		}
	}

	private void initAutoLeadTab()
	{
		optionform = new OfferOption
		{
			passControl = passlistview,
			UpdateCombo = getApp,
			StartPosition = FormStartPosition.CenterParent
		};
		optionformGlobal = new OfferOption
		{
			passControl = passlistviewGlobal,
			UpdateCombo = getApp,
			StartPosition = FormStartPosition.CenterParent
		};
	}

	private void passlistview(bool add, object sender)
	{
		if (!(listView1.SelectedItems.Count <= 0 || add))
		{
			int index = listView1.Items.IndexOf(listView1.SelectedItems[0]);
			offerItem offerItem2 = (offerItem)sender;
			offerListItem.ElementAt(index).appID = offerItem2.appID;
			offerListItem.ElementAt(index).appName = offerItem2.appName;
			offerListItem.ElementAt(index).offerEnable = offerItem2.offerEnable;
			offerListItem.ElementAt(index).offerName = offerItem2.offerName;
			offerListItem.ElementAt(index).offerURL = offerItem2.offerURL;
			offerListItem.ElementAt(index).timeSleep = offerItem2.timeSleep;
			offerListItem.ElementAt(index).timeSleepBefore = offerItem2.timeSleepBefore;
			offerListItem.ElementAt(index).timeSleepBeforeRandom = offerItem2.timeSleepBeforeRandom;
			offerListItem.ElementAt(index).range1 = offerItem2.range1;
			offerListItem.ElementAt(index).range2 = offerItem2.range2;
			ListViewItem listViewItem = listView1.SelectedItems[0];
			listViewItem.Text = offerItem2.offerName;
			listViewItem.Checked = offerItem2.offerEnable;
			listViewItem.SubItems[1].Text = offerItem2.offerURL;
			listViewItem.SubItems[2].Text = offerItem2.appName;
			listViewItem.SubItems[3].Text = offerItem2.timeSleep.ToString();
			listViewItem.SubItems[4].Text = offerItem2.appID;
		}
		else
		{
			offerItem offerItem3 = (offerItem)sender;
			offerItem3.appID = offerItem3.appID;
			offerItem3.appName = offerItem3.appName;
			offerListItem.Add((offerItem)sender);
			string[] array = new string[5] { offerItem3.offerName, offerItem3.offerURL, offerItem3.appName, null, null };
			array[3] = offerItem3.timeSleep.ToString();
			ListViewItem value = new ListViewItem(array)
			{
				Checked = offerItem3.offerEnable
			};
			listView1.Items.Add(value);
		}
		saveofferlist();
	}

	private void passlistviewGlobal(bool add, object sender)
	{
		if (!(listView3.SelectedItems.Count <= 0 || add))
		{
			int index = listView3.Items.IndexOf(listView3.SelectedItems[0]);
			offerItem offerItem2 = (offerItem)sender;
			offerListItemGlobal.ElementAt(index).appID = offerItem2.appID;
			offerListItemGlobal.ElementAt(index).appName = offerItem2.appName;
			offerListItemGlobal.ElementAt(index).offerEnable = offerItem2.offerEnable;
			offerListItemGlobal.ElementAt(index).offerName = offerItem2.offerName;
			offerListItemGlobal.ElementAt(index).offerURL = offerItem2.offerURL;
			offerListItemGlobal.ElementAt(index).timeSleep = offerItem2.timeSleep;
			offerListItemGlobal.ElementAt(index).timeSleepBefore = offerItem2.timeSleepBefore;
			offerListItemGlobal.ElementAt(index).timeSleepBeforeRandom = offerItem2.timeSleepBeforeRandom;
			offerListItemGlobal.ElementAt(index).range1 = offerItem2.range1;
			offerListItemGlobal.ElementAt(index).range2 = offerItem2.range2;
			ListViewItem listViewItem = listView3.SelectedItems[0];
			listViewItem.Text = offerItem2.offerName;
			listViewItem.Checked = offerItem2.offerEnable;
			listViewItem.SubItems[1].Text = offerItem2.offerURL;
			listViewItem.SubItems[2].Text = offerItem2.appName;
			listViewItem.SubItems[3].Text = offerItem2.timeSleep.ToString();
		}
		else
		{
			offerItem offerItem3 = (offerItem)sender;
			offerItem3.appID = offerItem3.appID;
			offerItem3.appName = offerItem3.appName;
			offerListItemGlobal.Add((offerItem)sender);
			string[] array = new string[5] { offerItem3.offerName, offerItem3.offerURL, offerItem3.appName, null, null };
			array[3] = offerItem3.timeSleep.ToString();
			ListViewItem value = new ListViewItem(array)
			{
				Checked = offerItem3.offerEnable
			};
			listView3.Items.Add(value);
		}
		saveofferlistGlobal();
	}

	private string hashS(string input)
	{
		using SHA1Managed sHA1Managed = new SHA1Managed();
		byte[] array = sHA1Managed.ComputeHash(Encoding.UTF8.GetBytes(input));
		StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private void loadListFileText()
	{
		if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "\\TextFile\\iplist.txt"))
		{
			File.Create(AppDomain.CurrentDomain.BaseDirectory + "\\TextFile\\iplist.txt");
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TextFile");
		FileInfo[] files = directoryInfo.GetFiles("*.txt");
		List<string> list = new List<string>();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + "\\TextFile\\" + fileInfo;
			comboTextFile.Items.Add(fileInfo.Name);
			if (fileInfo.Name.IndexOf("iplist") != 0 && (fileInfo.Length == 0L || (fileInfo.Length < 100000 && !(from l in File.ReadAllLines(path)
				where !string.IsNullOrEmpty(l.Trim())
				select l).Any())))
			{
				list.Add(fileInfo.Name);
			}
		}
		if (list.Count > 0)
		{
			MessageBox.Show("Phát hiện TextFile rỗng: " + string.Join(", ", list));
		}
	}

	private void _disable()
	{
		button29.Enabled = false;
		btnRefreshApp.Enabled = false;
		button27.Enabled = false;
		combProxytool.Enabled = false;
		combCountry.Enabled = false;
		ipAddressControl1.Enabled = false;
		numericPort.Enabled = false;
		btChangeIP.Enabled = false;
		btRecord.Enabled = false;
		btOpenURL.Enabled = false;
		btOpenApp.Enabled = false;
		btWipeApp.Enabled = false;
		btBackupApp.Enabled = false;
		wipecombo.Enabled = false;
		btnPlayScript.Enabled = false;
		btStart.Enabled = false;
		button19.Enabled = false;
		button15.Enabled = false;
		button16.Enabled = false;
		button17.Enabled = false;
		button66.Enabled = false;
		groupBox5.Enabled = false;
		groupBox3.Enabled = false;
		groupBox6.Enabled = false;
		groupBox7.Enabled = false;
		groupBox9.Enabled = false;
		btInstallDeb.Enabled = false;
		btInstallDeb2.Enabled = false;
		groupBox3.Enabled = false;
	}

	private void _enable()
	{
		button27.Enabled = true;
		button29.Enabled = true;
		combProxytool.Enabled = true;
		combCountry.Enabled = true;
		ipAddressControl1.Enabled = true;
		numericPort.Enabled = true;
		btChangeIP.Enabled = true;
		btOpenURL.Enabled = true;
		btRecord.Enabled = true;
		btOpenApp.Enabled = true;
		btWipeApp.Enabled = true;
		btBackupApp.Enabled = true;
		wipecombo.Enabled = true;
		btnPlayScript.Enabled = true;
		btnRefreshApp.Enabled = true;
		btStart.Enabled = true;
		button19.Enabled = true;
		button15.Enabled = true;
		button16.Enabled = true;
		button17.Enabled = true;
		button66.Enabled = true;
		groupBox5.Enabled = true;
		groupBox3.Enabled = true;
		groupBox6.Enabled = true;
		groupBox7.Enabled = true;
		groupBox9.Enabled = true;
		btInstallDeb.Enabled = true;
		btInstallDeb2.Enabled = true;
		groupBox3.Enabled = true;
	}

	public void autoLeadThread()
	{
		try
		{
			passnewtime = 0;
			backuptime = 0;
			runtime = 0;
			while (true)
			{
				noloadurl = false;
				check_rrs_otp = true;
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Autolead runtime: " + runtime;
				});
				updateRunBackupLabel();
				if (offerListItem.FirstOrDefault((offerItem x) => x.offerEnable) == null)
				{
					break;
				}
				foreach (offerItem current in offerListItem)
				{
					setProxy();
					fakeIP();
					cmd.sendtext("{HOME}");
					Thread.Sleep(2000);
					cmd.sendtext("{HOME}");
					cmd.close("all");
					try
					{
						if (!current.offerEnable)
						{
							continue;
						}
						bool flag = false;
						bool checksml = false;
						bool checkWipeList = false;
						checkSmartLink.Invoke((MethodInvoker)delegate
						{
							checksml = checkSmartLink.Checked;
						});
						bool checkfullwipe = false;
						string autoleadver = "";
						bool wipeapplead = true;
						bool changeinfolead = true;
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							autoleadver = l_autover.Text;
							checkfullwipe = cbWipeFull.Checked;
							checkWipeList = cbLeadWipeApps.Checked;
							if (cbWipeAppLead.Visible)
							{
								wipeapplead = cbWipeAppLead.Checked;
							}
							if (cbChangeInfoLead.Visible)
							{
								changeinfolead = cbChangeInfoLead.Checked;
							}
						});
						if (checksml || checkfullwipe)
						{
							flag = true;
						}
						else if (AppList.FindAll((appDetail s) => s.appID == current.appID).Count > 0)
						{
							flag = true;
						}
						else if (current.appName == "Test")
						{
							flag = true;
						}
						else if (checkInstallFile(current.appID))
						{
							installApp(current.appID);
							flag = true;
						}
						if (flag)
						{
							int num = 0;
							bool flag2 = true;
							num++;
							if (num > 5)
							{
								continue;
							}
							cmd.sendtext("{HOME}");
							cmd.close("all");
							if (changeinfolead)
							{
								while (true)
								{
									try
									{
										if (autoleadver.IndexOf("HpLead:3") >= 0)
										{
											randominfo9();
										}
										else
										{
											randominfo8();
										}
									}
									catch
									{
										continue;
									}
									break;
								}
							}
							if (wipeapplead)
							{
								wipeAppData(new List<string> { current.appID, "com.apple.mobilesafari" });
							}
							try
							{
								if (checkWipeList)
								{
									string path = "C:\\AutoleadManager\\LeadWipeApps.txt";
									if (File.Exists(path))
									{
										List<string> list = new List<string>();
										List<string> list2 = File.ReadAllLines(path).ToList();
										foreach (string line in list2)
										{
											try
											{
												if (AppList.FindAll((appDetail s) => s.appID == line.Split('|')[1]).Count > 0)
												{
													list.Add(line.Split('|')[1]);
												}
											}
											catch
											{
											}
										}
										wipeAppData(list);
									}
								}
							}
							catch
							{
							}
							if (checkfullwipe)
							{
								refreshAppListAndWait();
							}
							int count = AppList.FindAll((appDetail s) => s.appID == current.appID).Count;
							if (checkfullwipe && count > 0)
							{
								uninstallApp(current.appID);
							}
							bool flag3 = singleAutoLead(current);
							runtime++;
							if (flag3 && check_rrs_otp)
							{
								tryToBackup(current.appID);
							}
							if (checksml)
							{
								wipeAppData(new List<string> { current.appID, "com.apple.mobilesafari" });
							}
							continue;
						}
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "App: " + current.appID + " not installed yet!";
						});
						MessageBox.Show("App: " + current.appID + " not installed yet!", Text);
						cmd.getAppList();
					}
					catch (Exception ex)
					{
						Exception ex2 = ex;
						Exception ex3 = ex2;
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "Err2: " + ex3.Message;
						});
						Thread.Sleep(1000);
						setProxy();
						fakeIP();
						wipeAppData(new List<string> { "com.apple.mobilesafari" });
					}
				}
				bool checkLimitRuntime = false;
				Invoke((MethodInvoker)delegate
				{
					if (cbLimitRunTime.Checked && (decimal)runtime >= numCountRun.Value)
					{
						checkLimitRuntime = true;
					}
				});
				if (checkLimitRuntime)
				{
					break;
				}
				listView1.Invoke((MethodInvoker)delegate
				{
					foreach (object item in listView1.Items)
					{
						ListViewItem listViewItem = (ListViewItem)item;
						listViewItem.SubItems[0].ResetStyle();
						listViewItem.SubItems[1].ResetStyle();
						listViewItem.SubItems[2].ResetStyle();
						listViewItem.SubItems[3].ResetStyle();
						listViewItem.SubItems[4].ResetStyle();
						listView1.Refresh();
					}
				});
			}
		}
		catch
		{
		}
		MessageBox.Show("Auto Lead completed");
		Invoke((MethodInvoker)delegate
		{
			if (btStart.Text == "STOP")
			{
				btnStart_Click(null, null);
				Reset_Click(null, null);
			}
		});
	}

	public void autoRRS()
	{
		try
		{
			refreshAppListAndWait();
			bool checkcountry = false;
			bool randomrrs = false;
			bool checkWipeList = false;
			bool selectallloop = false;
			string proxytype = "";
			int looprrs = 0;
			resetStyleListViewRRS();
			Invoke((MethodInvoker)delegate
			{
				tempproxytool = combProxytool.Text;
				tempproxycountry = combCountry.Text;
				checkcountry = cbCheckCountryRRS.Checked;
				randomrrs = cbRandomRRS.Checked;
				checkWipeList = cbRRSWipeApps.Checked;
				selectallloop = cbRRSLoop.Checked;
				looprrs = (int)numRRSLoop.Value;
				proxytype = combProxytool.Text;
			});
			IEnumerator<backup> enumerator = null;
			enumerator = (IEnumerator<backup>)(randomrrs ? listbackup.OrderBy((backup a) => Guid.NewGuid()).GetEnumerator() : ((object)listbackup.GetEnumerator()));
			int luot = 1;
			while (luot <= looprrs)
			{
				cmd.sendtext("{HOME}");
				Thread.Sleep(2000);
				cmd.sendtext("{HOME}");
				lbRRSLoop.Invoke((MethodInvoker)delegate
				{
					lbRRSLoop.Text = "Lượt chạy: " + luot;
				});
				if (enumerator.MoveNext())
				{
					try
					{
						backup current = enumerator.Current;
						ListViewItem rRSListViewItemFromBackupObj = getRRSListViewItemFromBackupObj(current);
						try
						{
							bool checked1 = false;
							Invoke((MethodInvoker)delegate
							{
								checked1 = rRSListViewItemFromBackupObj.Checked;
							});
							if (checked1 && rRSListViewItemFromBackupObj != null)
							{
								Invoke((MethodInvoker)delegate
								{
									rRSListViewItemFromBackupObj.BackColor = Color.Yellow;
									listViewRRS.Refresh();
								});
								string countrycode2 = "";
								if (checkcountry)
								{
									if (current.country.Length == 2)
									{
										countrycode2 = current.country;
									}
									else if (current.country.Length > 2)
									{
										try
										{
											List<string> list = countryVipToCode.FindAll((string s) => s.ToLower().IndexOf(current.country.ToLower()) >= 0);
											if (list.Count > 0)
											{
												countrycode2 = list[0].Split('|')[1];
											}
										}
										catch
										{
										}
									}
									if (proxytype.ToLower().IndexOf("ssh") >= 0 && countrycode2.Length == 2)
									{
										combCountry.Invoke((MethodInvoker)delegate
										{
											try
											{
												combCountry.Text = countrycode2;
											}
											catch
											{
												combCountry.Text = "US";
											}
										});
									}
								}
								cmd.sendtext("{HOME}");
								cmd.close("all");
								Thread.Sleep(1000);
								lblStatusMsg.Invoke((MethodInvoker)delegate
								{
									lblStatusMsg.Text = "FakeIP...";
								});
								if (tempproxytool != "Direct")
								{
									while (true)
									{
										fakeIP();
										Thread.Sleep(2000);
										try
										{
											if (checkcountry)
											{
												lblStatusMsg.Invoke((MethodInvoker)delegate
												{
													lblStatusMsg.Text = "Check ip in" + countrycode2;
												});
												if (string.IsNullOrEmpty(NetworkHelper.currentCountry))
												{
													NetworkHelper.currentCountry = GetCountryByIP(NetworkHelper.currentFakeIP);
												}
												if (string.IsNullOrEmpty(countrycode2) || !(countrycode2 == NetworkHelper.currentCountry))
												{
													continue;
												}
											}
										}
										catch
										{
											Invoke((MethodInvoker)delegate
											{
												rRSListViewItemFromBackupObj.BackColor = Color.Orange;
												rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi check country";
											});
											continue;
										}
										break;
									}
								}
								bool flag = true;
								try
								{
									if (AppList.FindAll((appDetail s) => s.appID == current.appList[0]).Count == 0 && !installApp(current.appList[0]))
									{
										flag = false;
										AutoClosingMessageBox.Show("Cant install app", Text, 5000);
									}
								}
								catch
								{
									Invoke((MethodInvoker)delegate
									{
										rRSListViewItemFromBackupObj.BackColor = Color.Orange;
										rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi không tìm đc app";
									});
									return;
								}
								if (!flag)
								{
									continue;
								}
								try
								{
									lblStatusMsg.Invoke((MethodInvoker)delegate
									{
										lblStatusMsg.Text = "WipeAppData...";
									});
									wipeAppData(current.appList);
								}
								catch
								{
									Invoke((MethodInvoker)delegate
									{
										rRSListViewItemFromBackupObj.BackColor = Color.Orange;
										rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi Wipe app";
									});
								}
								try
								{
									if (checkWipeList)
									{
										string path = "C:\\AutoleadManager\\RRSWipeApps.txt";
										if (File.Exists(path))
										{
											List<string> list2 = new List<string>();
											List<string> list3 = File.ReadAllLines(path).ToList();
											foreach (string line in list3)
											{
												try
												{
													if (AppList.FindAll((appDetail s) => s.appID == line.Split('|')[1]).Count > 0)
													{
														list2.Add(line.Split('|')[1]);
													}
												}
												catch
												{
												}
											}
											wipeAppData(list2);
										}
									}
								}
								catch
								{
									Invoke((MethodInvoker)delegate
									{
										rRSListViewItemFromBackupObj.BackColor = Color.Orange;
										rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi wipe app phụ";
									});
								}
								Thread.Sleep(2000);
								if (!restoreRRSData(current))
								{
									Invoke((MethodInvoker)delegate
									{
										rRSListViewItemFromBackupObj.BackColor = Color.Orange;
										rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi restore app";
									});
								}
								else
								{
									Thread.Sleep(5000);
									openAppAndrunRRSS(current, luot);
								}
								continue;
							}
							Invoke((MethodInvoker)delegate
							{
								rRSListViewItemFromBackupObj.BackColor = Color.White;
								listViewRRS.Refresh();
							});
						}
						catch (Exception ex)
						{
							Exception ex2 = ex;
							Exception ex3 = ex2;
							Invoke((MethodInvoker)delegate
							{
								rRSListViewItemFromBackupObj.BackColor = Color.Orange;
								rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi chạy RRS: " + ex3.Message;
								listViewRRS.Refresh();
							});
						}
					}
					catch
					{
						Thread.Sleep(5000);
					}
					continue;
				}
				luot++;
				if (luot > looprrs)
				{
					break;
				}
				enumerator = (IEnumerator<backup>)(randomrrs ? listbackup.OrderBy((backup a) => Guid.NewGuid()).GetEnumerator() : ((object)listbackup.GetEnumerator()));
				Invoke((MethodInvoker)delegate
				{
					foreach (ListViewItem item in listViewRRS.Items)
					{
						if (selectallloop)
						{
							item.Checked = true;
							item.BackColor = Color.White;
						}
						else if (item.BackColor != Color.White)
						{
							item.Checked = true;
							item.BackColor = Color.White;
						}
					}
				});
			}
		}
		catch
		{
			Invoke((MethodInvoker)delegate
			{
				disconnect();
			});
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "RRS done.";
			countrrs = 0;
			button19.Text = "START";
			button19.Refresh();
			rssenableall();
			enableAll();
			btStart.Enabled = true;
			combProxytool.Text = tempproxytool;
			combCountry.Text = tempproxycountry;
			if (cbRRSThenLead.Checked)
			{
				try
				{
					combProxytool.SelectedIndex = combProxytoolAfterRRS.SelectedIndex;
				}
				catch
				{
				}
				btnStart_Click(null, null);
			}
		});
	}

	public string GetCountryByIP(string ipAddress)
	{
		string text = "";
		if (!string.IsNullOrEmpty(NetworkHelper.currentFakeIP))
		{
			Random random = new Random();
			int num = random.Next(3);
			try
			{
				if (num > 2)
				{
					using WebClient webClient = new WebClient();
					string text2 = webClient.DownloadString("http://ip-api.com/json/" + NetworkHelper.currentFakeIP);
					JObject jObject = new JObject();
					if (!string.IsNullOrEmpty(text2))
					{
						jObject = JObject.Parse(text2);
					}
					text = jObject["countryCode"].ToString();
				}
				else if (string.IsNullOrEmpty(text))
				{
					using WebClient webClient2 = new WebClient();
					string text3 = webClient2.DownloadString("http://api.ipinfodb.com/v3/ip-city/?key=6e1886bdfd0311b40e9538c7b86c032bba70980a07b0d94f5e3334a90f5adf6e&format=json&ip=" + NetworkHelper.currentFakeIP);
					JObject jObject2 = new JObject();
					if (!string.IsNullOrEmpty(text3))
					{
						jObject2 = JObject.Parse(text3);
					}
					text = jObject2["countryCode"].ToString();
				}
			}
			catch
			{
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "XX";
		}
		return text;
	}

	private void refreshAppListAndWait()
	{
		cmdResult.refreshApp = false;
		cmd.getAppList();
		DateTime now = DateTime.Now;
		while (true)
		{
			if (cmdResult.refreshApp)
			{
				return;
			}
			if ((DateTime.Now - now).TotalSeconds > 30.0)
			{
				break;
			}
			Thread.Sleep(1000);
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "refresh app list error";
		});
	}

	public void backupthread()
	{
		try
		{
			string str = "";
			int index = -1;
			string country = "";
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Backing Up the application...";
				str = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
				index = wipecombo.SelectedIndex;
				country = combCountry.Text;
			});
			if (index < 0)
			{
				return;
			}
			cmd.backupfull(AppList[index].appID, str, "[]" + country, "", "");
			cmdResult.backup = false;
			btConnect.Invoke((MethodInvoker)delegate
			{
				maxwait = (int)numMaxWipeData.Value;
			});
			DateTime now = DateTime.Now;
			while (!cmdResult.backup)
			{
				Thread.Sleep(1000);
				if ((DateTime.Now - now).TotalSeconds > (double)maxwait)
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Wipe timeouted...";
					});
				}
			}
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Backup done";
				btBackupApp.Enabled = true;
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
			Invoke((MethodInvoker)delegate
			{
				disconnect();
			});
		}
	}

	private void Bink(object sender, EventArgs e)
	{
		CheckBox checkBox = sender as CheckBox;
		for (int i = 0; i < listViewRRS.Items.Count; i++)
		{
			listViewRRS.Items[i].Checked = checkBox.Checked;
		}
	}

	private void bkreset_Click(object sender, EventArgs e)
	{
		if (!(button19.Text == "RESUME"))
		{
			return;
		}
		foreach (object item in listViewRRS.Items)
		{
			((ListViewItem)item).SubItems[0].ResetStyle();
			listViewRRS.Refresh();
		}
		cmd.randomtouchstop();
		button19.Text = "START";
		button19.Refresh();
		ThreadManager.getInstance().tryStopThread("RRSThread");
		rssenableall();
		cmd.sendtext("{HOME}");
	}

	private void btnAddScript_Click(object sender, EventArgs e)
	{
		if (listViewSlot.SelectedItems.Count <= 0)
		{
			listViewSlot.Items[0].Selected = true;
		}
		int num = 0;
		try
		{
			num = int.Parse(listViewScript.Items[listViewScript.Items.Count - 1].Text.Split(' ')[1]) + 1;
		}
		catch
		{
			num = 1;
		}
		string text = "Script " + num;
		int index = listViewSlot.SelectedItems[0].Index;
		listScriptRRS[index].scriptDictionary.Add(text, "");
		listViewScript.Items.Add(new ListViewItem(text));
		comScriptToRun.Items.Add(text);
		savescripts();
	}

	private void btnAddScriptAL_Click(object sender, EventArgs e)
	{
		if (listViewSlotAL.SelectedItems.Count <= 0)
		{
			listViewSlotAL.Items[0].Selected = true;
		}
		int num = 0;
		try
		{
			num = int.Parse(listViewScriptAL.Items[listViewScriptAL.Items.Count - 1].Text.Split(' ')[1]) + 1;
		}
		catch
		{
			num = 1;
		}
		string text = "Script " + num;
		int index = listViewSlotAL.SelectedItems[0].Index;
		listScriptAL[index].scriptDictionary.Add(text, "");
		listViewScriptAL.Items.Add(new ListViewItem(text));
		comScriptToRunAL.Items.Add(text);
		savescriptsAL();
	}

	private void btnAddVipAcc_Click(object sender, EventArgs e)
	{
		foreach (string list in vipid.Text.Split(new string[1] { "\r\n" }, StringSplitOptions.None).ToList())
		{
			if (list == "" || vippassword.Text == "")
			{
				string[] array = list.Split(new string[1] { "|" }, StringSplitOptions.None);
				if (array.Count() == 3)
				{
					string str = array[0];
					string password = array[1];
					string token = array[2];
					vipaccount vipaccount2 = listvipacc.FirstOrDefault((vipaccount x) => x.username == str);
					if (vipaccount2 != null)
					{
						vipaccount2.password = password;
						vipaccount2.token = vipToken.Text;
						listViewVip72.Items[listvipacc.IndexOf(vipaccount2)].SubItems[1].Text = password;
						saveVip72Token(vipaccount2.username, vipaccount2.token);
						continue;
					}
					vipaccount2 = new vipaccount
					{
						username = str,
						password = password,
						token = token,
						limited = false
					};
					listvipacc.Add(vipaccount2);
					ListViewItem value = new ListViewItem(new string[3] { vipaccount2.username, vipaccount2.password, vipaccount2.token });
					listViewVip72.Items.Add(value);
					saveVip72Token(vipaccount2.username, vipaccount2.token);
				}
			}
			else
			{
				vipaccount vipaccount3 = listvipacc.FirstOrDefault((vipaccount x) => x.username == list);
				if (vipaccount3 != null)
				{
					vipaccount3.password = vippassword.Text;
					vipaccount3.token = vipToken.Text;
					listViewVip72.Items[listvipacc.IndexOf(vipaccount3)].SubItems[1].Text = vippassword.Text;
					listViewVip72.Items[listvipacc.IndexOf(vipaccount3)].SubItems[2].Text = vipToken.Text;
					saveVip72Token(vipaccount3.username, vipaccount3.token);
					continue;
				}
				vipaccount3 = new vipaccount
				{
					username = list,
					password = vippassword.Text,
					token = vipToken.Text,
					limited = false
				};
				listvipacc.Add(vipaccount3);
				ListViewItem value2 = new ListViewItem(new string[3] { vipaccount3.username, vipaccount3.password, vipaccount3.token });
				listViewVip72.Items.Add(value2);
				saveVip72Token(vipaccount3.username, vipaccount3.token);
			}
		}
		savevip72();
	}

	private void btnBackSubFolder_Click(object sender, EventArgs e)
	{
		List<string> list = textBox10.Text.Split(new string[1] { "/" }, StringSplitOptions.None).ToList();
		if (list.Last() == "")
		{
			list.Remove(list.Last());
		}
		if (list.Count != 1)
		{
			list.Remove(list.Last());
			textBox10.Text = string.Join("/", list);
			textBox10.Text += "/";
			btnGetSubFolder_Click(null, null);
		}
	}

	private void btnBackupApp_Click(object sender, EventArgs e)
	{
		btBackupApp.Enabled = false;
		ThreadManager.getInstance().tryStartOrResumeThread("BackupThread");
	}

	private void btnChangeIP_Click(object sender, EventArgs e)
	{
		if (ipAddressControl1.Text.Split(new string[1] { "." }, StringSplitOptions.None).Count() == 1 || !numericPort.Validate())
		{
			MessageBox.Show("IP and Port invalid!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (btChangeIP.Text == "Change IP")
		{
			btChangeIP.Text = "Stop";
			ThreadManager.getInstance().tryStartOrResumeThread("ChangeIpThread");
			return;
		}
		btChangeIP.Text = "Change IP";
		ThreadManager.getInstance().tryStopThread("ChangeIpThread");
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Stopped change ip!";
		});
	}

	private void btnEnableDisableMouse_Click(object sender, EventArgs e)
	{
		if (btnEnableDisableMouse.Text != "Enable Mouse")
		{
			cmd.disablemouse();
			btnEnableDisableMouse.Text = "Enable Mouse";
			pictureBox1.Visible = false;
			myVncControl1.Visible = true;
		}
		else
		{
			cmd.enablemouse();
			btnEnableDisableMouse.Text = "Disable Mouse";
			pictureBox1.Visible = true;
			myVncControl1.Visible = false;
		}
	}

	private void btnExportAllSetting_Click(object sender, EventArgs e)
	{
		btnExportOfferList();
		btnExportSSH();
		btnExportVip72();
		btnExportMicro();
		btnExportOtherSetting();
	}

	private void btnExportOfferList()
	{
		Console.WriteLine("ExportOfferList");
		string sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\offerlist.dat";
		string destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\offerlist.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		loadofferlistGlobal();
	}

	private void btnExportMicro()
	{
		Console.WriteLine("ExportMicro");
		string sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\micro.json";
		string destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\micro.json";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesSock.dat";
		destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxiesSock.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesHttps.dat";
		destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxiesHttps.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
	}

	private void btnExportOtherProxy()
	{
		Console.WriteLine("btnExportOtherProxy");
		string sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesTinsoft.dat";
		string destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxiesTinsoft.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
	}

	private void btnExportOtherSetting()
	{
		Console.WriteLine("ExportOtherSetting");
		savescripts();
		savescriptsAL();
		string sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\setting.ini";
		string destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\setting.ini";
		string sourceFileName2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsRRS.txt";
		string destFileName2 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptsRRS.txt";
		string sourceFileName3 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsAL.txt";
		string destFileName3 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptsAL.txt";
		string sourceFileName4 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\device.ini";
		string destFileName4 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\device.ini";
		string sourceFileName5 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\autolead.ini";
		string destFileName5 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\autolead.ini";
		string sourceFileName6 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxy.ini";
		string destFileName6 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxy.ini";
		string sourceFileName7 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\rrs.ini";
		string destFileName7 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\rrs.ini";
		string sourceFileName8 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungRRS.txt";
		string destFileName8 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptsChungRRS.txt";
		string sourceFileName9 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungLead.txt";
		string destFileName9 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptsChungLead.txt";
		string sourceFileName10 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL1.txt";
		string destFileName10 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptURL1.txt";
		string sourceFileName11 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL2.txt";
		string destFileName11 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptURL2.txt";
		string sourceFileName12 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptAppstore.txt";
		string destFileName12 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptAppstore.txt";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName2, destFileName2, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName3, destFileName3, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName4, destFileName4, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName5, destFileName5, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName6, destFileName6, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName7, destFileName7, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName8, destFileName8, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName9, destFileName9, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName10, destFileName10, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName11, destFileName11, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName12, destFileName12, overwrite: true);
		}
		catch
		{
		}
	}

	private void btnExportSSH()
	{
		Console.WriteLine("ExportSSH");
		string sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\ssh.dat";
		string destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\ssh.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
	}

	private void btnExportVip72()
	{
		Console.WriteLine("ExportVip72");
		string sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\vip72.dat";
		string destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\vip72.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
	}

	private void btnFltRRS_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Text Files (.txt)|*.txt|All Files (*.*)|*.*",
			FilterIndex = 1,
			Multiselect = true
		};
		if (DialogResult.OK == openFileDialog.ShowDialog())
		{
			filterRRSByIPLead(openFileDialog.FileName);
		}
	}

	private void btnGetSubFolder_Click(object sender, EventArgs e)
	{
		if (textBox10.Text != "")
		{
			cmd.getSubFolder(textBox10.Text);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Đang lấy danh sách thư mục...";
			});
		}
	}

	private void btnImportAllSetting_Click(object sender, EventArgs e)
	{
		btnImportOfferList();
		btnImportSSH();
		btnImportVip72();
		btnImportMicro();
		btnImportOtherSetting();
	}

	private void btnImportOfferList()
	{
		string destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\offerlist.dat";
		string sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\offerlist.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		loadofferlist();
	}

	private void btnImportOtherSetting()
	{
		string destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\setting.ini";
		string sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\setting.ini";
		string destFileName2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsRRS.txt";
		string sourceFileName2 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptsRRS.txt";
		string destFileName3 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsAL.txt";
		string sourceFileName3 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptsAL.txt";
		string destFileName4 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\device.ini";
		string sourceFileName4 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\device.ini";
		string destFileName5 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\autolead.ini";
		string sourceFileName5 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\autolead.ini";
		string destFileName6 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxy.ini";
		string sourceFileName6 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxy.ini";
		string destFileName7 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\rrs.ini";
		string sourceFileName7 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\rrs.ini";
		string destFileName8 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa.dat";
		string sourceFileName8 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\idfa.dat";
		string destFileName9 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa2.dat";
		string sourceFileName9 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\idfa2.dat";
		string destFileName10 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungRRS.txt";
		string sourceFileName10 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptsChungRRS.txt";
		string destFileName11 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungLead.txt";
		string sourceFileName11 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptsChungLead.txt";
		string destFileName12 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL1.txt";
		string sourceFileName12 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptURL1.txt";
		string destFileName13 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL2.txt";
		string sourceFileName13 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptURL2.txt";
		string destFileName14 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptAppstore.txt";
		string sourceFileName14 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\scriptAppstore.txt";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName2, destFileName2, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName3, destFileName3, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName4, destFileName4, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName5, destFileName5, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName6, destFileName6, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName7, destFileName7, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName8, destFileName8, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName9, destFileName9, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName10, destFileName10, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName11, destFileName11, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName12, destFileName12, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName13, destFileName13, overwrite: true);
		}
		catch
		{
		}
		try
		{
			File.Copy(sourceFileName14, destFileName14, overwrite: true);
		}
		catch
		{
		}
		try
		{
		}
		catch
		{
		}
		try
		{
			loadProxySetting();
		}
		catch
		{
		}
		try
		{
			loadDeviceSetting();
		}
		catch
		{
		}
		try
		{
			loadAutoleadSetting();
		}
		catch
		{
		}
		try
		{
			loadRRSSetting();
		}
		catch
		{
		}
		try
		{
			loadScriptsRRSApp();
		}
		catch
		{
		}
		try
		{
			loadScriptsAL();
		}
		catch
		{
		}
		try
		{
			loadScriptsOther();
		}
		catch
		{
		}
		try
		{
			loadIDFABackup();
		}
		catch
		{
		}
	}

	private void btnImportMicro()
	{
		string destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\micro.json";
		string sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\micro.json";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesSock.dat";
		sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxiesSock.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesHttps.dat";
		sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxiesHttps.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		loadMicro();
	}

	private void btnImportOtherProxy()
	{
		string destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesTinsoft.dat";
		string sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxiesTinsoft.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		loadMicro();
	}

	private void btnImportSSH()
	{
		string destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\ssh.dat";
		string sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\ssh.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		loadssh();
	}

	private void btnImportVip72()
	{
		string destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\vip72.dat";
		string sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\vip72.dat";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch
		{
		}
		loadvip72();
	}

	private void btnOpenApp_Click(object sender, EventArgs e)
	{
		cmd.openApp(AppList[wipecombo.SelectedIndex].appID);
	}

	private void btnPlayScript_Click(object sender, EventArgs e)
	{
		pausescript.Enabled = true;
		if (scriptstatus == "stop")
		{
			ThreadManager.getInstance().tryStartOrResumeThread("ExeScriptThread");
			btnPlayScript.BackgroundImage = Resources.Pause_icon;
			scriptstatus = "running";
		}
		else if (scriptstatus == "running")
		{
			ThreadManager.getInstance().trySuspendThread("ExeScriptThread");
			scriptstatus = "pause";
			btnPlayScript.BackgroundImage = Resources.Resume_Button_48;
			cmd.randomtouchpause();
		}
		else if (scriptstatus == "pause")
		{
			ThreadManager.getInstance().tryStartOrResumeThread("ExeScriptThread");
			scriptstatus = "running";
			cmd.randomtouchresume();
			btnPlayScript.BackgroundImage = Resources.Pause_icon;
		}
	}

	private void btnRefreshApp_Click(object sender, EventArgs e)
	{
		btnRefreshApp.Enabled = false;
		new Thread((ThreadStart)delegate
		{
			refreshAppListAndWait();
		}).Start();
	}

	private void btnRefreshAppList_Click(object sender, EventArgs e)
	{
		btnRefreshAppList.Enabled = false;
		new Thread((ThreadStart)delegate
		{
			refreshAppListAndWait();
		}).Start();
	}

	private void btnRefreshProtectData_Click(object sender, EventArgs e)
	{
		listViewAppProtected.Items.Clear();
		cmd.getAllProtectData();
	}

	private void btnRenewVip_Click(object sender, EventArgs e)
	{
		foreach (vipaccount item in listvipacc)
		{
			item.limited = false;
			listViewVip72.Items[listvipacc.IndexOf(item)].BackColor = Color.Empty;
		}
	}

	private void btnResetAll_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		btnExportOfferList();
		btnExportSSH();
		btnExportVip72();
		btnExportMicro();
		btnExportOtherSetting();
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "resetall");
			}
		}
	}

	private void btnSartAll_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "startall");
			}
		}
	}

	private void btnSaveComment_Click(object sender, EventArgs e)
	{
		try
		{
			int index = listViewRRS.Items.IndexOf(listViewRRS.SelectedItems[0]);
			string name = listViewRRS.Items[index].SubItems[7].Text;
			backup backup2 = listbackup.FirstOrDefault((backup s) => s.filename == name);
			if (cbRRSScriptRieng.SelectedIndex > 0 && textBox4.Text.IndexOf("Script:") < 0)
			{
				textBox4.Text = "Script:" + cbRRSScriptRieng.SelectedIndex + " " + textBox4.Text.Trim();
			}
			else if (cbRRSScriptRieng.SelectedIndex > 0 && textBox4.Text.IndexOf("Script:") >= 0)
			{
				textBox4.Text = "Script:" + cbRRSScriptRieng.SelectedIndex + " " + textBox4.Text.Split(' ')[1].Trim();
			}
			else if (textBox4.Text.IndexOf("Script:") >= 0)
			{
				textBox4.Text = " " + textBox4.Text.Split(' ')[1].Trim();
			}
			cmd.savecomment(backup2.filename.Replace(".plist", ""), textBox4.Text + "[]" + backup2.country + "[]" + backup2.timemod.ToString("MM/dd/yyyy HH:mm:ss"));
			listViewRRS.Items[index].SubItems[5].Text = textBox4.Text;
		}
		catch
		{
			MessageBox.Show("Lỗi save comment");
		}
	}

	private void btnSetAllSetting_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		btnExportOfferList();
		btnExportSSH();
		btnExportVip72();
		btnExportMicro();
		btnExportOtherSetting();
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "setall");
			}
		}
	}

	private void btnStart_Click(object sender, EventArgs e)
	{
		btStart.Invoke((MethodInvoker)delegate
		{
			if (!(btStart.Text == "START") && btStart.Text != "RESUME")
			{
				runningstt = EnumRunningSTT.NOT_RUN;
				ThreadManager.getInstance().trySuspendThread("AutoLeadThread");
				cmd.randomtouchpause();
				btStart.Text = "RESUME";
				btStart.Refresh();
				enableAll();
				button19.Enabled = true;
				button19.Refresh();
			}
			else
			{
				Contact.SelectedTab = Contact.TabPages[0];
				runningstt = EnumRunningSTT.LEAD_RUN;
				if (listView1.SelectedItems.Count > 0)
				{
					listView1.SelectedItems[0].Selected = false;
				}
				button19.Enabled = false;
				button19.Refresh();
				disableAll();
				ThreadManager.getInstance().tryStartOrResumeThread("AutoLeadThread");
				btStart.Text = "STOP";
				btStart.Refresh();
			}
		});
	}

	private void btnStopAll_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "stopall");
			}
		}
	}

	private void btnTestScript_Click(object sender, EventArgs e)
	{
		if (textBoxScript.Enabled && textBoxScript.Text != "")
		{
			btnTestScript.Enabled = false;
			btnStopScript.Enabled = true;
			if (scriptstatus == "stop")
			{
				ThreadManager.getInstance().tryStartOrResumeThread("ExeScriptThreadRRS");
				btnPlayScript.BackgroundImage = Resources.Pause_icon;
				scriptstatus = "running";
			}
			else if (scriptstatus == "running")
			{
				ThreadManager.getInstance().trySuspendThread("ExeScriptThreadRRS");
				scriptstatus = "pause";
				btnPlayScript.BackgroundImage = Resources.Resume_Button_48;
				cmd.randomtouchpause();
			}
			else if (scriptstatus == "pause")
			{
				ThreadManager.getInstance().tryStartOrResumeThread("ExeScriptThreadRRS");
				scriptstatus = "running";
				cmd.randomtouchresume();
				btnPlayScript.BackgroundImage = Resources.Pause_icon;
			}
		}
	}

	private void btnTestScriptAL_Click(object sender, EventArgs e)
	{
		if (textBoxScript.Enabled && textBoxScript.Text != "")
		{
			btnTestScript.Enabled = false;
			btnStopScript.Enabled = true;
			if (scriptstatus == "stop")
			{
				ThreadManager.getInstance().tryStartOrResumeThread("ExeScriptThreadAL");
				btnPlayScript.BackgroundImage = Resources.Pause_icon;
				scriptstatus = "running";
			}
			else if (scriptstatus == "running")
			{
				ThreadManager.getInstance().trySuspendThread("ExeScriptThreadAL");
				scriptstatus = "pause";
				btnPlayScript.BackgroundImage = Resources.Resume_Button_48;
				cmd.randomtouchpause();
			}
			else if (scriptstatus == "pause")
			{
				ThreadManager.getInstance().tryStartOrResumeThread("ExeScriptThreadAL");
				scriptstatus = "running";
				cmd.randomtouchresume();
				btnPlayScript.BackgroundImage = Resources.Pause_icon;
			}
		}
	}

	private void btnWipeApp_Click(object sender, EventArgs e)
	{
		ThreadManager.getInstance().tryStartOrResumeThread("WipeThread");
	}

	private void uploadMedia(string folder_media, string file_media)
	{
		string text = AppDomain.CurrentDomain.BaseDirectory + "\\SCRIPT\\video.lua";
		if (File.Exists(text))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Uploading media " + file_media + "...";
			});
			string username = "root";
			string password = "alpine";
			string directory = "/private/var/mobile/Media/Photos";
			string directory2 = "/private/var/mobile/Library/AutoTouch/Scripts";
			button36.Invoke((MethodInvoker)delegate
			{
				button36.Enabled = false;
			});
			using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
			{
				try
				{
					sftpClient.Connect();
					upfile(sftpClient, folder_media + "/" + file_media, directory, showpercent: false);
					upfile(sftpClient, text, directory2, showpercent: false);
					sftpClient.Disconnect();
				}
				catch (Exception ex)
				{
					if (debug)
					{
						Console.WriteLine("Import::An exception has been caught " + ex.ToString());
					}
				}
			}
			string uRL = "filza://private/var/mobile/Media/Photos/" + file_media;
			DateTime now = DateTime.Now;
			DateTime now2 = DateTime.Now;
			cmdResult.openURL = false;
			cmd.setReferer("");
			while (!cmdResult.openURL)
			{
				if ((DateTime.Now - now2).Seconds > 5)
				{
					cmd.openURL(uRL);
					now2 = DateTime.Now;
				}
				Thread.Sleep(1000);
				if ((DateTime.Now - now).TotalSeconds > 10.0)
				{
					break;
				}
			}
			string script = "runlua('video.lua')";
			excuteScript(script);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Media " + file_media + " uploaded successfully!";
			});
		}
		else
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Can't upload media!";
			});
		}
	}

	private void uploadPhoto(string folder_photo, string file_photo)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		string username = "root";
		string password = "alpine";
		string directory = "/private/var/mobile/Media/DCIM/";
		string directory2 = "/private/var/mobile/Library/Preferences/";
		button36.Invoke((MethodInvoker)delegate
		{
			button36.Enabled = false;
		});
		using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
		{
			try
			{
				sftpClient.Connect();
				upfile(sftpClient, "SpringBoard\\pimport_running_uploader", directory, showpercent: false);
				upfile(sftpClient, "SpringBoard\\com.julioverne.pimport.plist", directory2, showpercent: false);
				sftpClient.Disconnect();
			}
			catch
			{
			}
		}
		HttpClient val = new HttpClient();
		Stream stream = new FileStream(folder_photo + "/" + file_photo, FileMode.Open);
		MultipartFormDataContent val2 = new MultipartFormDataContent();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("path", "/");
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			val2.Add((HttpContent)new StringContent(item.Value), item.Key);
		}
		val2.Add((HttpContent)new StreamContent(stream), "files[]", file_photo);
		HttpRequestMessage val3 = new HttpRequestMessage(HttpMethod.Post, "http://" + DeviceIpControl.Text + ":60/rdwifidrive/upload");
		((HttpHeaders)val3.Headers).Add("accept", "application/json");
		val3.Content = (HttpContent)(object)val2;
		Task<HttpResponseMessage> task = val.SendAsync(val3);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Photo uploaded successfully!";
		});
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (Control.ModifierKeys != Keys.Control)
		{
			Close();
		}
	}

	public string ComputeTotp(string input)
	{
		byte[] key = ToBytes(input);
		long input2 = CalculateTime30FromTimestamp(DateTime.UtcNow);
		byte[] bigEndianBytes = GetBigEndianBytes(input2);
		byte[] array = new HMACSHA1
		{
			Key = key
		}.ComputeHash(bigEndianBytes);
		int num = array[array.Length - 1] & 0xF;
		int num2 = ((array[num] & 0x7F) << 24) | ((array[num + 1] & 0xFF) << 16) | ((array[num + 2] & 0xFF) << 8) | ((array[num + 3] & 0xFF) % 1000000);
		return Digits(num2, 6);
	}

	private static string Digits(long input, int digitCount)
	{
		return ((int)input % (int)Math.Pow(10.0, digitCount)).ToString().PadLeft(digitCount, '0');
	}

	public byte[] GetBigEndianBytes(long input)
	{
		byte[] bytes = BitConverter.GetBytes(input);
		Array.Reverse(bytes);
		return bytes;
	}

	private long CalculateTime30FromTimestamp(DateTime timestamp)
	{
		long num = (timestamp.Ticks - 621355968000000000L) / 10000000;
		return num / 30;
	}

	private byte[] ToBytes(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			throw new ArgumentNullException("input");
		}
		input = input.TrimEnd('=');
		int num = input.Length * 5 / 8;
		byte[] array = new byte[num];
		byte b = 0;
		byte b2 = 8;
		int num2 = 0;
		string text = input;
		foreach (char c in text)
		{
			int num3 = CharToValue(c);
			if (b2 > 5)
			{
				int num4 = num3 << b2 - 5;
				b = (byte)(b | num4);
				b2 -= 5;
			}
			else
			{
				int num5 = num3 >> 5 - b2;
				b = (byte)(b | num5);
				array[num2++] = b;
				b = (byte)(num3 << 3 + b2);
				b2 += 3;
			}
		}
		if (num2 != num)
		{
			array[num2] = b;
		}
		return array;
	}

	private static int CharToValue(char c)
	{
		if (c < '[' && c > '@')
		{
			return c - 65;
		}
		if (c < '8' && c > '1')
		{
			return c - 24;
		}
		if (c >= '{' || c <= '`')
		{
			throw new ArgumentException("Character is not a Base32 character.", "c");
		}
		return c - 97;
	}

	public string Base64Encode(string plainText)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(plainText);
		return Convert.ToBase64String(bytes);
	}

	private void button11_Click(object sender, EventArgs e)
	{
		string url = txtUrl.Text;
		new Thread((ThreadStart)delegate
		{
			DateTime now = DateTime.Now;
			DateTime now2 = DateTime.Now;
			cmdResult.openURL = false;
			cmd.setReferer("");
			while (!cmdResult.openURL)
			{
				if ((DateTime.Now - now2).Seconds > 5)
				{
					cmd.openURL(url);
					now2 = DateTime.Now;
				}
				Thread.Sleep(1000);
				if ((DateTime.Now - now).TotalSeconds > 10.0)
				{
					break;
				}
			}
		}).Start();
	}

	private void button14_Click(object sender, EventArgs e)
	{
		importssh(Clipboard.GetText());
		savessh();
		ssh_uncheck.Invoke((MethodInvoker)delegate
		{
			Label label = ssh_uncheck;
			label.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
			Label label2 = ssh_used;
			label2.Text = "Used:" + listssh.Count((ssh x) => x.used);
			Label label3 = ssh_live;
			label3.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
			Label label4 = ss_dead;
			label4.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
		});
	}

	private void button15_Click(object sender, EventArgs e)
	{
		listbackup.Clear();
		listViewRRS.Items.Clear();
		label34.Text = "Total RRS:0";
		label35.Text = "Selected RRS:0";
		if (button15.Text == "Get Backup list")
		{
			new Thread(threadgetbk).Start();
		}
	}

	private void button16_Click(object sender, EventArgs e)
	{
		try
		{
			string separator = "||";
			DialogResult dialogResult = AutoClosingMessageBox.Show("Xóa RRS đã tích chọn?", "Thông báo " + Text, 10000, MessageBoxButtons.YesNo);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			List<string> list = new List<string>();
			int i;
			for (i = listViewRRS.Items.Count - 1; i >= 0; i--)
			{
				if (listViewRRS.Items[i].Checked)
				{
					list.Add(listViewRRS.Items[i].SubItems[7].Text);
					listbackup.RemoveAll((backup x) => x.filename == listViewRRS.Items[i].SubItems[7].Text);
					listViewRRS.Items.Remove(listViewRRS.Items[i]);
				}
			}
			cmd.deletebackup(string.Join(separator, list));
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void button17_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa tất cả rrs không?", Application.ProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				return;
			}
			if (combVer.SelectedIndex > 0)
			{
				cmd.RemoveAllRRSFiles();
			}
			else
			{
				string text = "";
				string text2 = "||";
				foreach (backup item in listbackup)
				{
					text += item.filename;
					text += text2;
				}
				cmd.deletebackup(text);
			}
			listbackup.Clear();
			listViewRRS.Items.Clear();
			label34.Text = "Total RRS:0";
			label35.Text = "Selected RRS:0";
		}
		catch
		{
		}
	}

	private void button19_Click(object sender, EventArgs e)
	{
		if (!(button19.Text == "START") && button19.Text != "RESUME")
		{
			runningstt = EnumRunningSTT.NOT_RUN;
			cmd.randomtouchpause();
			button19.Text = "RESUME";
			button19.Refresh();
			rssenableall();
			btStart.Enabled = true;
			countrrs++;
			ThreadManager.getInstance().trySuspendThread("RRSThread");
			return;
		}
		countrrs++;
		savecheckedssh();
		Contact.SelectedTab = Contact.TabPages[2];
		if (button19.Text == "RESUME")
		{
			cmd.randomtouchresume();
		}
		runningstt = EnumRunningSTT.RRS_RUN;
		rrsdisableall();
		button19.Text = "STOP";
		if (btStart.Text == "STOP")
		{
			btnStart_Click(null, null);
		}
		btStart.Enabled = false;
		ThreadManager.getInstance().tryStartOrResumeThread("RRSThread");
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (Control.ModifierKeys == Keys.Control)
		{
			checkFixRRS.Checked = true;
		}
		else
		{
			checkFixRRS.Checked = false;
		}
		if (btConnect.Text == "Connect")
		{
			string text = DeviceIpControl.Text;
			string[] array = text.Split(new string[1] { "." }, StringSplitOptions.None);
			bool flag = true;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i] == "")
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				MessageBox.Show("Ip invalid!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			btConnect.Text = "Connecting";
			btConnect.BackColor = Color.Blue;
			btConnect.Refresh();
			lblStatusMsg.Text = "Connecting to iDevice, please wait....";
			lblStatusMsg.Refresh();
			deviceComm.connect(text, this, portver);
			System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer
			{
				Interval = 40000
			};
			timer.Tick += delegate
			{
				timer.Stop();
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					if (!(lblStatusMsg.Text != "Getting info..") && autoreconnect.Checked)
					{
						button2_Click(null, null);
					}
				});
			};
			timer.Start();
		}
		else if (btConnect.Text == "Disconnect")
		{
			disconnect();
		}
	}

	private void button22_Click(object sender, EventArgs e)
	{
		listssh.Clear();
		listView2.Items.Clear();
		savessh();
		labeltotalssh.Text = "Total SSH:0";
	}

	private void button23_Click2(object sender, EventArgs e)
	{
		string buttonText = "";
		string ipAddress = "";
		combProxytool.Invoke((MethodInvoker)delegate
		{
			tempproxytool = combProxytool.Text;
			buttonText = btProxyApply.Text;
			ipAddress = ipAddressControl1.Text;
		});
		if (tempproxytool == "Luminati")
		{
			try
			{
				int num = (int)numericPort.Value;
				Process process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "-X GET \"http://127.0.0.1:22999/api/proxy_status/" + num + "?with_details=false&force=false\" -H \"accept: application/json\"";
				process.Start();
				string json = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				JObject jObject = JObject.Parse(json);
				if (!(jObject["status"].ToString() == "ok"))
				{
					label23.Invoke((MethodInvoker)delegate
					{
						label23.Text = "Lumi proxy invalid";
					});
					return;
				}
				label23.Invoke((MethodInvoker)delegate
				{
					label23.Text = "Proxy ready!";
				});
			}
			catch
			{
			}
		}
		if (tempproxytool == "Direct")
		{
			return;
		}
		if (!buttonText.Contains("Disable"))
		{
			string[] array = ipAddress.Split(new string[1] { "." }, StringSplitOptions.None);
			bool flag = true;
			string[] array2 = array;
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				if (array2[num2] == "")
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				threadsetsock();
			}
			else
			{
				MessageBox.Show("IP Forwarding invalid!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		else
		{
			cmd.disableProxy();
			btProxyApply.Invoke((MethodInvoker)delegate
			{
				btProxyApply.Text = "Enable Proxy";
				btProxyApply.BackColor = Color.Aqua;
			});
		}
	}

	private void button23_Click(object sender, EventArgs e)
	{
		string buttonText = "";
		string ipAddress = "";
		combProxytool.Invoke((MethodInvoker)delegate
		{
			tempproxytool = combProxytool.Text;
			buttonText = btProxyApply.Text;
			ipAddress = ipAddressControl1.Text;
		});
		if (tempproxytool == "Luminati")
		{
			try
			{
				int num = (int)numericPort.Value;
				Process process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "-X GET \"http://127.0.0.1:22999/api/proxy_status/" + num + "?with_details=false&force=false\" -H \"accept: application/json\"";
				process.Start();
				string json = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				JObject jObject = JObject.Parse(json);
				if (!(jObject["status"].ToString() == "ok"))
				{
					label23.Invoke((MethodInvoker)delegate
					{
						label23.Text = "Lumi proxy invalid";
					});
					return;
				}
				label23.Invoke((MethodInvoker)delegate
				{
					label23.Text = "Proxy ready!";
				});
			}
			catch
			{
			}
		}
		if (tempproxytool == "Direct")
		{
			return;
		}
		if (!buttonText.Contains("Disable"))
		{
			string[] array = ipAddress.Split(new string[1] { "." }, StringSplitOptions.None);
			bool flag = true;
			string[] array2 = array;
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				if (array2[num2] == "")
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				new Thread(threadsetsock).Start();
			}
			else
			{
				MessageBox.Show("IP Forwarding invalid!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		else
		{
			cmd.disableProxy();
			btProxyApply.Invoke((MethodInvoker)delegate
			{
				btProxyApply.Text = "Enable Proxy";
				btProxyApply.BackColor = Color.Aqua;
			});
		}
	}

	private void button24_Click(object sender, EventArgs e)
	{
		for (int num = listssh.Count - 1; num > 0; num--)
		{
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (listssh.ElementAt(num).IP == listssh.ElementAt(num2).IP)
				{
					listssh.RemoveAt(num2);
					num--;
				}
			}
		}
		listssh.RemoveAll((ssh x) => x.live == "dead");
		listssh = listssh.OrderBy((ssh x) => x.IP).ToList();
		foreach (ssh item in listssh)
		{
			item.used = false;
		}
		listView2.Items.Clear();
		foreach (ssh item2 in listssh)
		{
			ListViewItem listViewItem = new ListViewItem(new string[4] { item2.IP, item2.username, item2.password, item2.country });
			if (item2.live == "alive")
			{
				listViewItem.BackColor = Color.Lime;
			}
			if (item2.live == "dead")
			{
				listViewItem.BackColor = Color.Red;
			}
			if (item2.used)
			{
				listViewItem.BackColor = Color.Aqua;
			}
			listView2.Items.Add(listViewItem);
		}
		savessh();
		ssh_uncheck.Invoke((MethodInvoker)delegate
		{
			Label label2 = ssh_uncheck;
			label2.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
			Label label3 = ssh_used;
			label3.Text = "Used:" + listssh.Count((ssh x) => x.used);
			Label label4 = ssh_live;
			label4.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
			Label label5 = ss_dead;
			label5.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
		});
		Label label = labeltotalssh;
		label.Text = "Total SSH:" + listView2.Items.Count;
	}

	private void button25_Click(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string text = "";
		foreach (ssh item in listssh)
		{
			text = text + item.IP + "|" + item.username + "|" + item.password + "|" + item.country + "|" + item.countrycode;
			text += "\r\n";
		}
		File.WriteAllText(saveFileDialog.FileName, text);
	}

	private void button27_Click(object sender, EventArgs e)
	{
		try
		{
			button27.Enabled = false;
			lblStatusMsg.Text = "Restoring App data...";
			if (listViewRRS.SelectedItems.Count == 1)
			{
				new Thread(restorethread).Start();
			}
			else if (listViewRRS.SelectedItems.Count > 1)
			{
				MessageBox.Show("Please select 1 item only", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void button29_Click(object sender, EventArgs e)
	{
		try
		{
			if (listViewRRS.SelectedItems.Count == 1)
			{
				button29.Enabled = false;
				textBox4.Enabled = false;
				button29.Text = "Saving";
				new Thread((ThreadStart)delegate
				{
					saverrsthread(listViewRRS.SelectedItems[0]);
				}).Start();
			}
			else if (listViewRRS.SelectedItems.Count > 1)
			{
				MessageBox.Show("Please select 1 item only", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void button3_Click(object sender, EventArgs e)
	{
		optionform.resetFormData();
		optionform.ShowDialog();
	}

	private void button30_Click(object sender, EventArgs e)
	{
		if (btRecord.Text != "Record")
		{
			btRecord.BackColor = Color.WhiteSmoke;
			btRecord.Text = "Record";
		}
		else
		{
			recordstep = 0;
			btRecord.Text = "Stop Record";
			btRecord.BackColor = Color.Red;
		}
	}

	private void button4_Click(object sender, EventArgs e)
	{
		if (listView1.SelectedItems.Count > 0)
		{
			int index = listView1.Items.IndexOf(listView1.SelectedItems[0]);
			offerItem formData = offerListItem.ElementAt(index);
			optionform.setFormData(formData);
			optionform.ShowDialog();
		}
	}

	private void button5_Click(object sender, EventArgs e)
	{
		if (listView1.SelectedItems.Count > 0)
		{
			int index = listView1.Items.IndexOf(listView1.SelectedItems[0]);
			offerListItem.RemoveAt(index);
			listView1.Items[index].Remove();
			saveofferlist();
		}
	}

	private void button6_Click(object sender, EventArgs e)
	{
		offerListItem.Clear();
		listView1.Items.Clear();
		saveofferlist();
	}

	private void button66_Click_2(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa rrs không?", Application.ProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				return;
			}
			string text = "";
			string text2 = "||";
			foreach (backup item in listbackup.ToList())
			{
				if (!listViewRRS.Items[listbackup.IndexOf(item)].Checked)
				{
					listViewRRS.Items[listbackup.IndexOf(item)].Remove();
					listbackup.Remove(item);
					text += item.filename;
					text += text2;
				}
			}
			cmd.deletebackup(text);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void button8_Click(object sender, EventArgs e)
	{
		for (int num = listView2.SelectedItems.Count - 1; num >= 0; num--)
		{
			listssh.RemoveAt(listView2.SelectedItems[num].Index);
			listView2.Items.Remove(listView2.SelectedItems[num]);
		}
		savessh();
		ssh_uncheck.Invoke((MethodInvoker)delegate
		{
			Label label2 = ssh_uncheck;
			label2.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
			Label label3 = ssh_used;
			label3.Text = "Used:" + listssh.Count((ssh x) => x.used);
			Label label4 = ssh_live;
			label4.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
			Label label5 = ss_dead;
			label5.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
		});
		Label label = labeltotalssh;
		label.Text = "Total SSH:" + listView2.Items.Count;
	}

	private void cbTitTit_CheckedChanged(object sender, EventArgs e)
	{
		if (!cbTitTit.Checked)
		{
			player.Stop();
		}
	}

	private void changetimezone(string timezone)
	{
		cmd.changetimezone(timezone);
	}

	private vipaccount chooseVip72Account()
	{
		while (true)
		{
			vipaccount vipaccount2 = listvipacc.FirstOrDefault((vipaccount x) => !x.limited);
			if (vipaccount2 != null)
			{
				return vipaccount2;
			}
			if (listvipacc.Count == 0)
			{
				break;
			}
			foreach (vipaccount item in listvipacc)
			{
				item.limited = false;
			}
		}
		return null;
	}

	private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
	{
		label23.Invoke((MethodInvoker)delegate
		{
			label23.Text = "";
		});
		if (combProxytool.Text == "Luminati")
		{
			changeCountryLumiPort(combCountry.Text);
		}
		if (combProxytool.Text == "Microleaves")
		{
			button18_Click(null, null);
		}
		saveProxySetting();
	}

	private void changeCountryLumiPort(string country)
	{
		Process p = new Process();
		p.StartInfo.UseShellExecute = false;
		p.StartInfo.RedirectStandardOutput = true;
		p.StartInfo.FileName = "curl.exe";
		p.StartInfo.Arguments = "-X PUT \"http://127.0.0.1:22999/api/proxies/" + numericPort.Value + "\" -H \"accept: application/json\" -H \"Content-Type: application/json\" -d \"{ \\\"proxy\\\": { \\\"country\\\": \\\"" + country + "\\\" }}\"";
		p.Start();
		new Thread((ThreadStart)delegate
		{
			closeProcess(p, 1);
		}).Start();
		p.WaitForExit();
	}

	private void closeProcess(Process p, int seconds)
	{
		try
		{
			Thread.Sleep(seconds * 1000);
			p.CloseMainWindow();
		}
		catch
		{
		}
	}

	private void comScriptToRun_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewSlot.SelectedItems.Count > 0)
		{
			int index = listViewSlot.SelectedItems[0].Index;
			ScriptEntity scriptEntity = listScriptRRS[index];
			scriptEntity.scriptIndex = comScriptToRun.SelectedIndex;
			scriptEntity.scriptKey = comScriptToRun.Text;
			savescripts();
		}
	}

	private void comScriptToRunAL_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewSlotAL.SelectedItems.Count > 0)
		{
			int index = listViewSlotAL.SelectedItems[0].Index;
			ScriptEntity scriptEntity = listScriptAL[index];
			scriptEntity.scriptIndex = comScriptToRunAL.SelectedIndex;
			scriptEntity.scriptKey = comScriptToRunAL.Text;
			savescriptsAL();
		}
	}

	private void deleteDataBtn_Click(object sender, EventArgs e)
	{
		if (listViewAppProtected.SelectedItems.Count <= 0)
		{
			MessageBox.Show("File not selected. please choose one file or folder");
		}
		else
		{
			cmd.removeProtectData(listViewAppProtected.SelectedItems[0].Text);
		}
	}

	private void deleteScriptAL_KeyDown()
	{
		if (listViewScriptAL.SelectedItems.Count > 0)
		{
			string text = listViewScriptAL.SelectedItems[0].Text;
			ScriptEntity scriptEntity = listScriptAL[listViewSlotAL.SelectedItems[0].Index];
			if (scriptEntity.scriptDictionary.ContainsKey(text))
			{
				scriptEntity.scriptDictionary.Remove(text);
			}
			listViewScriptAL.Items.Remove(listViewScriptAL.SelectedItems[0]);
			comScriptToRunAL.Items.Remove(text);
			comScriptToRunAL.SelectedIndex = 0;
			textBoxScriptAL.Enabled = false;
			textBoxScriptAL.Text = "";
		}
	}

	private void deleteToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (listViewScript.SelectedItems.Count > 0)
		{
			string text = listViewScript.SelectedItems[0].Text;
			ScriptEntity scriptEntity = listScriptRRS[listViewSlot.SelectedItems[0].Index];
			if (scriptEntity.scriptDictionary.ContainsKey(text))
			{
				scriptEntity.scriptDictionary.Remove(text);
			}
			listViewScript.Items.Remove(listViewScript.SelectedItems[0]);
			comScriptToRun.Items.Remove(text);
			comScriptToRun.SelectedIndex = 0;
			textBoxScript.Enabled = false;
			textBoxScript.Text = "";
			savescripts();
		}
	}

	private void DeviceIpControl_Click(object sender, EventArgs e)
	{
		Settings.Default.ipaddress = DeviceIpControl.Text;
	}

	private void DeviceIpControl_TextChanged(object sender, EventArgs e)
	{
		Settings.Default.ipaddress = DeviceIpControl.Text;
		Settings.Default.Save();
	}

	private void disableAll()
	{
		btWithdraw.Enabled = false;
		combPhong.Enabled = false;
		timer2.Enabled = false;
		btAddOffer.Enabled = false;
		btEditOffer.Enabled = false;
		btRemoveOffer.Enabled = false;
		btRemoveAllOffer.Enabled = false;
		safariY.Enabled = false;
		safariX.Enabled = false;
		itunesX.Enabled = false;
		itunesY.Enabled = false;
		safariX3.Enabled = false;
		safariY3.Enabled = false;
		cbUseScriptRRS.Enabled = false;
		cbRRSRandomScript.Enabled = false;
		listViewSlot.Enabled = false;
		listViewScript.Enabled = false;
		listViewSlotAL.Enabled = false;
		listViewScriptAL.Enabled = false;
		btnAddScript.Enabled = false;
		btnAddScriptAL.Enabled = false;
		btnTestScript.Enabled = false;
		btnStopScript.Enabled = false;
		btnTestScriptAL.Enabled = false;
		btnStopScriptAL.Enabled = false;
		cbUseBackup.Enabled = false;
		btAddOffer.Enabled = false;
		btEditOffer.Enabled = false;
		btRemoveOffer.Enabled = false;
		btRemoveAllOffer.Enabled = false;
		combProxytool.Enabled = false;
		label5.Enabled = false;
		cbWipeFull.Enabled = false;
		btReset.Enabled = false;
		ipAddressControl1.Enabled = false;
		numericPort.Enabled = false;
	}

	private void disconnect()
	{
		deviceComm.disconnect();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void enableAll()
	{
		btWithdraw.Enabled = true;
		combPhong.Enabled = true;
		timer2.Enabled = true;
		btAddOffer.Enabled = true;
		btEditOffer.Enabled = true;
		btRemoveOffer.Enabled = true;
		btRemoveAllOffer.Enabled = true;
		safariY.Enabled = true;
		safariX.Enabled = true;
		itunesX.Enabled = true;
		itunesY.Enabled = true;
		safariX3.Enabled = true;
		safariY3.Enabled = true;
		cbUseScriptRRS.Enabled = true;
		cbRRSRandomScript.Enabled = cbUseScriptRRS.Checked;
		listViewSlot.Enabled = true;
		listViewScript.Enabled = true;
		listViewSlotAL.Enabled = true;
		listViewScriptAL.Enabled = true;
		btnAddScript.Enabled = true;
		btnAddScriptAL.Enabled = true;
		btnTestScript.Enabled = true;
		btnTestScriptAL.Enabled = true;
		cbUseBackup.Enabled = true;
		btAddOffer.Enabled = btStart.Text == "START";
		cbWipeFull.Enabled = true;
		btEditOffer.Enabled = true;
		btRemoveOffer.Enabled = btStart.Text == "START";
		btRemoveAllOffer.Enabled = btStart.Text == "START";
		combProxytool.Enabled = true;
		label5.Enabled = true;
		btReset.Enabled = btStart.Text == "RESUME";
		ipAddressControl1.Enabled = true;
		numericPort.Enabled = true;
	}

	private void excuteScript(string script)
	{
		textvars.Clear();
		script = script.Replace("\r", "");
		listPartialScript = getListPartialScript(script, out script);
		string[] array = script.Split(new string[1] { "\n" }, StringSplitOptions.None);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text != "")
			{
				excuteEachScript(text);
			}
		}
	}

	private void excuteEachScript(string script)
	{
		Match match = new Regex("(.*?)\\(").Match(script);
		Match match2 = new Regex("\\((.*?)\\)").Match(script);
		if (match.Success && match2.Success)
		{
			string value = match2.Groups[1].Value;
			string[] vararray = value.Split(new string[1] { "," }, StringSplitOptions.None);
			string[] array = match.Groups[1].Value.ToLower().Split(new string[1] { "=" }, StringSplitOptions.None);
			string prefix = ((array.Count() != 2) ? match.Groups[1].Value.ToLower() : array[1]);
			string var = ((array.Count() != 2) ? "" : array[0]);
			executeSingleScript(script, prefix, vararray, var);
		}
	}

	public void excutescriptthread1()
	{
		string text = "";
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Running Script...";
			text = txtScriptSupport.Text;
		});
		excuteScript(text);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			btnPlayScript.BackgroundImage = Resources.Play_icon__1_;
			scriptstatus = "stop";
			pausescript.Enabled = false;
			lblStatusMsg.Text = "Script done...";
			btnPlayScript.Enabled = true;
		});
	}

	private void excutescriptthreadAL()
	{
		string text = "";
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Running Script...";
			text = textBoxScriptAL.Text;
		});
		excuteScript(text);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			scriptstatus = "stop";
			lblStatusMsg.Text = "Script done...";
			btnTestScriptAL.Enabled = true;
			btnStopScriptAL.Enabled = false;
		});
	}

	private void excutescriptthreadRRS()
	{
		string text = "";
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Running Script...";
			text = textBoxScript.Text;
		});
		excuteScript(text);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			scriptstatus = "stop";
			lblStatusMsg.Text = "Script done...";
			btnTestScript.Enabled = true;
			btnStopScript.Enabled = false;
		});
	}

	private void sendTouch(int x, int y, bool wait = false)
	{
		cmdResult.touch = false;
		cmd.touch(Convert.ToDouble(x), Convert.ToDouble(y));
		if (wait)
		{
			DateTime now = DateTime.Now;
			while (!cmdResult.touch && (DateTime.Now - now).Seconds < 5)
			{
				Thread.Sleep(500);
			}
		}
	}

	private void executeSingleScript(string _eachscript, string prefix, string[] _vararray, string var)
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Script:" + _eachscript;
		});
		switch (prefix)
		{
		case "rd":
		{
			string text86 = _eachscript.Replace("rd(", "").Replace("))", "").Trim();
			string[] array13 = text86.Split(new string[1] { ")," }, StringSplitOptions.None);
			Random random25 = new Random();
			string script = array13[random25.Next(0, array13.Length)] + ")";
			excuteEachScript(script);
			break;
		}
		case "touchrandom":
		{
			int num46 = Convert.ToInt32(_vararray[0]);
			int num47 = Convert.ToInt32(_vararray[1]);
			int num48 = Convert.ToInt32(_vararray[2]);
			int num49 = Convert.ToInt32(_vararray[3]);
			double num50 = Convert.ToDouble(_vararray[4]);
			double num51 = Convert.ToDouble(_vararray[5]);
			if (num51 == 0.0)
			{
				num51 = 0.5;
			}
			Random random18 = new Random();
			DateTime now42 = DateTime.Now;
			while (true)
			{
				int num52 = ((num46 > num48) ? random18.Next(num48, num46) : random18.Next(num46, num48));
				int num53 = ((num47 > num49) ? random18.Next(num49, num47) : random18.Next(num47, num49));
				sendTouch(num52, num53);
				if ((double)(DateTime.Now - now42).Seconds >= num50)
				{
					break;
				}
				Thread.Sleep((int)(num51 * 1000.0));
			}
			break;
		}
		case "touchrandom4":
		{
			int num55 = Convert.ToInt32(_vararray[0]);
			int num56 = Convert.ToInt32(_vararray[1]);
			int num57 = Convert.ToInt32(_vararray[2]);
			int num58 = Convert.ToInt32(_vararray[3]);
			int num59 = Convert.ToInt32(_vararray[4]);
			int num60 = Convert.ToInt32(_vararray[5]);
			int num61 = Convert.ToInt32(_vararray[6]);
			int num62 = Convert.ToInt32(_vararray[7]);
			double num63 = Convert.ToDouble(_vararray[8]);
			double num64 = Convert.ToDouble(_vararray[9]);
			if (num64 == 0.0)
			{
				num64 = 0.5;
			}
			Random random26 = new Random();
			DateTime now51 = DateTime.Now;
			while (true)
			{
				int num65 = 0;
				int num66 = 0;
				int num67 = random26.Next(0, 3);
				if (num67 == 0)
				{
					num65 = num55;
					num66 = num56;
				}
				else if (num67 == 0)
				{
					num65 = num57;
					num66 = num58;
				}
				else if (num67 == 0)
				{
					num65 = num59;
					num66 = num60;
				}
				else
				{
					num65 = num61;
					num66 = num62;
				}
				sendTouch(num65, num66);
				if ((double)(DateTime.Now - now51).Seconds >= num63)
				{
					break;
				}
				Thread.Sleep((int)(num64 * 1000.0));
			}
			break;
		}
		case "randomtext":
			if (_vararray.Count() == 2)
			{
				cmdResult.sendtext = false;
				Random random21 = new Random();
				int count2 = random21.Next(Convert.ToInt32(_vararray[0]), Convert.ToInt32(_vararray[1]) + 1);
				Random random22 = new Random();
				string varvalue10 = new string((from text88 in Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz", count2)
					select text88[random22.Next(text88.Length)]).ToArray());
				if (!string.IsNullOrEmpty(var))
				{
					textvar textvar40 = new textvar();
					textvar40.varname = var;
					textvar40.varvalue = varvalue10;
					textvars.Add(textvar40);
				}
				cmd.sendtext(varvalue10);
				DateTime now45 = DateTime.Now;
				while (!cmdResult.sendtext && (DateTime.Now - now45).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		case "randomemaildomain":
		{
			cmdResult.sendtext = false;
			Random random23 = new Random();
			string text82 = RunData.getInstance().listemaildomain.ElementAt(random23.Next(0, RunData.getInstance().listemaildomain.Count));
			cmd.sendtext("@" + text82);
			DateTime now46 = DateTime.Now;
			while (!cmdResult.sendtext && (DateTime.Now - now46).Seconds < 5)
			{
				Thread.Sleep(500);
			}
			break;
		}
		case "randomemail":
		{
			cmdResult.sendtext = false;
			Random random24 = new Random();
			string text84 = RunData.getInstance().listemaildomain.ElementAt(random24.Next(0, RunData.getInstance().listemaildomain.Count));
			int count3 = random24.Next(5, 10);
			string text85 = new string((from text88 in Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz", count3)
				select text88[random24.Next(text88.Length)]).ToArray());
			currentEmail = text85 + "@" + text84;
			string varvalue11 = text85 + "@" + text84;
			if (!string.IsNullOrEmpty(var))
			{
				textvar textvar41 = new textvar();
				textvar41.varname = var;
				textvar41.varvalue = varvalue11;
				textvars.Add(textvar41);
			}
			cmd.sendtext(varvalue11);
			DateTime now48 = DateTime.Now;
			while (!cmdResult.sendtext && (DateTime.Now - now48).Seconds < 5)
			{
				Thread.Sleep(500);
			}
			break;
		}
		case "randomemail2":
			if (currentEmail != null && currentEmail != "")
			{
				if (!string.IsNullOrEmpty(var))
				{
					textvar textvar43 = new textvar();
					textvar43.varname = var;
					textvar43.varvalue = currentEmail;
					textvars.Add(textvar43);
				}
				cmd.sendtext(currentEmail);
				DateTime now52 = DateTime.Now;
				while (!cmdResult.sendtext && (DateTime.Now - now52).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		case "close":
		{
			Match match109 = new Regex("\\((.*?)\\)").Match(_eachscript);
			if (match109.Success)
			{
				cmd.close(match109.Groups[1].Value);
			}
			break;
		}
		case "randomfromfile":
		{
			string text87 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
			if (File.Exists(text87 + "\\" + _vararray[0]))
			{
				string[] array14 = File.ReadAllLines(text87 + "\\" + _vararray[0]);
				Random random27 = new Random();
				int num68 = random27.Next(0, array14.Count());
				string varvalue12 = array14[num68];
				if (!string.IsNullOrEmpty(var))
				{
					textvar textvar44 = new textvar();
					textvar44.varname = var;
					textvar44.varvalue = varvalue12;
					textvars.Add(textvar44);
				}
				cmd.sendtext(varvalue12);
				DateTime now53 = DateTime.Now;
				while (!cmdResult.sendtext && (DateTime.Now - now53).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		}
		case "touch":
			if (_vararray.Count() == 2)
			{
				cmdResult.touch = false;
				cmd.touch(Convert.ToDouble(_vararray[0]), Convert.ToDouble(_vararray[1]));
				DateTime now50 = DateTime.Now;
				while (!cmdResult.touch && (DateTime.Now - now50).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		case "randomnumber":
			if (_vararray.Count() == 2)
			{
				cmdResult.sendtext = false;
				Random random19 = new Random();
				int count = random19.Next(Convert.ToInt32(_vararray[0]), Convert.ToInt32(_vararray[1]) + 1);
				Random random20 = new Random();
				string varvalue9 = new string((from text88 in Enumerable.Repeat("123456789", count)
					select text88[random20.Next(text88.Length)]).ToArray());
				if (!string.IsNullOrEmpty(var))
				{
					textvar textvar38 = new textvar();
					textvar38.varname = var;
					textvar38.varvalue = varvalue9;
					textvars.Add(textvar38);
				}
				cmd.sendtext(varvalue9);
				DateTime now43 = DateTime.Now;
				while (!cmdResult.sendtext && (DateTime.Now - now43).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		case "wait":
			if (_vararray.Count() != 0)
			{
				try
				{
					double num54 = double.Parse(_vararray[0]);
					int i;
					for (i = (int)num54; i >= 0; i--)
					{
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "Script: wait(" + i + ")";
						});
						Thread.Sleep(1000);
					}
					break;
				}
				catch
				{
					break;
				}
			}
			Thread.Sleep(1000);
			break;
		case "send":
		{
			Match match110 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
			if (match110.Success)
			{
				cmdResult.sendtext = false;
				string value31 = match110.Groups[1].Value;
				if (!string.IsNullOrEmpty(var))
				{
					textvar textvar42 = new textvar();
					textvar42.varname = var;
					textvar42.varvalue = value31;
					textvars.Add(textvar42);
				}
				cmd.sendtext(value31);
				DateTime now49 = DateTime.Now;
				while (!cmdResult.sendtext && (DateTime.Now - now49).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		}
		case "send2":
		{
			Match match105 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
			if (match105.Success)
			{
				cmdResult.sendtext = false;
				string value30 = match105.Groups[1].Value;
				if (!string.IsNullOrEmpty(var))
				{
					textvar textvar39 = new textvar();
					textvar39.varname = var;
					textvar39.varvalue = value30;
					textvars.Add(textvar39);
				}
				cmd.sendtext2(value30);
				DateTime now44 = DateTime.Now;
				while (!cmdResult.sendtext && (DateTime.Now - now44).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		}
		case "sendfull":
		{
			Match match111 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
			if (match111.Success)
			{
				cmdResult.sendtext = false;
				string value32 = match111.Groups[1].Value;
				if (!string.IsNullOrEmpty(var))
				{
					textvar textvar45 = new textvar();
					textvar45.varname = var;
					textvar45.varvalue = value32;
					textvars.Add(textvar45);
				}
				cmd.SendFull(value32);
				DateTime now54 = DateTime.Now;
				while (!cmdResult.sendtext && (DateTime.Now - now54).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		}
		case "smartsafaritouchtext":
		{
			string text83 = "";
			Match match106 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
			Match match107 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
			Match match108 = new Regex("\\((.*?)\\)").Match(_eachscript);
			if (match106.Success)
			{
				text83 = match106.Groups[1].Value;
			}
			else if (match107.Success)
			{
				text83 = match107.Groups[1].Value;
			}
			else if (match108.Success)
			{
				text83 = match108.Groups[1].Value;
			}
			if (!string.IsNullOrEmpty(text83))
			{
				cmdResult.smartsafaritouchtext = false;
				cmd.smartsafaritouchtext(text83);
				DateTime now47 = DateTime.Now;
				while (!cmdResult.smartsafaritouchtext && (DateTime.Now - now47).Seconds < 10)
				{
					Thread.Sleep(100);
				}
			}
			break;
		}
		default:
			if (!(prefix == "sendvar2"))
			{
				switch (prefix)
				{
				case "disableproxy":
				{
					Color cl2 = Color.White;
					btProxyApply.Invoke((MethodInvoker)delegate
					{
						cl2 = btProxyApply.BackColor;
					});
					if (cl2 == Color.Red)
					{
						button23_Click2(null, null);
					}
					break;
				}
				case "enableproxy":
				{
					Color cl = Color.White;
					btProxyApply.Invoke((MethodInvoker)delegate
					{
						cl = btProxyApply.BackColor;
					});
					if (cl == Color.Aqua)
					{
						button23_Click2(null, null);
					}
					break;
				}
				case "changeproxy":
				{
					string proxy = "";
					Match match102 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
					Match match103 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
					Match match104 = new Regex("\\((.*?)\\)").Match(_eachscript);
					if (match102.Success)
					{
						proxy = match102.Groups[1].Value;
					}
					else if (match103.Success)
					{
						proxy = match103.Groups[1].Value;
					}
					else if (match104.Success)
					{
						proxy = match104.Groups[1].Value;
					}
					changeproxy_script(proxy);
					break;
				}
				case "sendzipcode":
				{
					cmdResult.sendtext = false;
					string zipcode = getZipcode();
					cmd.sendtext(zipcode);
					DateTime now40 = DateTime.Now;
					while (!cmdResult.sendtext && (DateTime.Now - now40).Seconds < 5)
					{
						Thread.Sleep(500);
					}
					break;
				}
				case "swipe":
					if (_vararray.Count() == 5)
					{
						double num27 = Convert.ToDouble(_vararray[0]);
						double num28 = Convert.ToDouble(_vararray[1]);
						double num29 = Convert.ToDouble(_vararray[2]);
						double num30 = Convert.ToDouble(_vararray[3]);
						double num31 = Convert.ToDouble(_vararray[4]) / 0.01;
						double num32 = (num29 - num27) / num31;
						double num33 = (num30 - num28) / num31;
						for (int num34 = 0; num34 < (int)num31; num34++)
						{
							cmd.mousedown((int)num27, (int)num28);
							num27 += num32;
							num28 += num33;
							Thread.Sleep(10);
						}
						cmdResult.touch = false;
						cmd.touch((int)num29, (int)num30);
						DateTime now38 = DateTime.Now;
						while (!cmdResult.touch && (DateTime.Now - now38).Seconds < 5)
						{
							Thread.Sleep(500);
						}
					}
					else if (_vararray.Count() == 6)
					{
						double num35 = Convert.ToDouble(_vararray[0]);
						double num36 = Convert.ToDouble(_vararray[1]);
						double num37 = Convert.ToDouble(_vararray[2]);
						double num38 = Convert.ToDouble(_vararray[3]);
						double num39 = Convert.ToDouble(_vararray[4]);
						double num40 = Convert.ToDouble(_vararray[5]);
						Random random17 = new Random();
						double num41 = random17.Next((int)(num39 * 100.0), (int)(num40 * 100.0));
						double num42 = num41;
						double num43 = (num37 - num35) / num42;
						double num44 = (num38 - num36) / num42;
						for (int num45 = 0; num45 < (int)num42; num45++)
						{
							cmd.mousedown((int)num35, (int)num36);
							num35 += num43;
							num36 += num44;
							Thread.Sleep(10);
						}
						cmdResult.touch = false;
						cmd.touch((int)num37, (int)num38);
						DateTime now39 = DateTime.Now;
						while (!cmdResult.touch && (DateTime.Now - now39).Seconds < 5)
						{
							Thread.Sleep(500);
						}
					}
					break;
				default:
					if (!(prefix == "randomfirstname2"))
					{
						if (prefix == "waitrandom")
						{
							if (_vararray.Count() == 2)
							{
								Random random = new Random();
								int millisecondsTimeout = random.Next(Convert.ToInt32(_vararray[0]) * 1000, Convert.ToInt32(_vararray[1]) * 1000);
								Thread.Sleep(millisecondsTimeout);
							}
							break;
						}
						if (prefix == "randomlastname" || prefix == "randomlastname2")
						{
							cmdResult.sendtext = false;
							Random random2 = new Random();
							string varvalue = RunData.getInstance().listlastname.ElementAt(random2.Next(0, RunData.getInstance().listfirstname.Count));
							if (!string.IsNullOrEmpty(var))
							{
								textvar textvar2 = new textvar();
								textvar2.varname = var;
								textvar2.varvalue = varvalue;
								textvars.Add(textvar2);
							}
							if (prefix.IndexOf("2") > 0)
							{
								cmd.SendFull(varvalue);
							}
							else
							{
								cmd.sendtext(varvalue);
							}
							DateTime now = DateTime.Now;
							while (!cmdResult.sendtext && (DateTime.Now - now).Seconds < 5)
							{
								Thread.Sleep(500);
							}
							break;
						}
						switch (prefix)
						{
						case "sendcommand":
						{
							Match match100 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
							if (match100.Success)
							{
								cmd.sendcommand(match100.Groups[1].Value);
							}
							break;
						}
						case "sendcommand2":
						{
							Match match101 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
							if (match101.Success)
							{
								cmd.sendcommand2(match101.Groups[1].Value);
							}
							break;
						}
						default:
							if (!(prefix == "randomfromfiledel"))
							{
								if (prefix == "randomfromfilesave" || prefix == "randomfromfilesave2")
								{
									string text = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
									string path = AppDomain.CurrentDomain.BaseDirectory + "TextFile\\Save.txt";
									if (File.Exists(text + "\\" + _vararray[0]))
									{
										string[] array = File.ReadAllLines(text + "\\" + _vararray[0]);
										List<string> list = new List<string>();
										if (File.Exists(path))
										{
											list = File.ReadAllLines(path).ToList();
										}
										Random random3 = new Random();
										int num = random3.Next(0, array.Count());
										string text2 = array[num];
										list.Add(text2);
										List<string> list2 = array.ToList();
										list2.RemoveAt(num);
										array = list2.ToArray();
										File.WriteAllLines(text + "\\" + _vararray[0], array);
										File.WriteAllLines(path, list.ToArray());
										if (!string.IsNullOrEmpty(var))
										{
											textvar textvar3 = new textvar();
											textvar3.varname = var;
											textvar3.varvalue = text2;
											textvars.Add(textvar3);
										}
										if (prefix.IndexOf("2") > 0)
										{
											cmd.SendFull(text2);
										}
										else
										{
											cmd.sendtext(text2);
										}
										DateTime now2 = DateTime.Now;
										while (!cmdResult.sendtext && (DateTime.Now - now2).Seconds < 5)
										{
											Thread.Sleep(500);
										}
									}
									break;
								}
								switch (prefix)
								{
								default:
									if (!(prefix == "passfromfile2"))
									{
										switch (prefix)
										{
										case "randomscript":
											if (_vararray.Count() == 2)
											{
												Random random13 = new Random();
												int num23 = random13.Next(Convert.ToInt32(_vararray[0]), Convert.ToInt32(_vararray[1]) + 1);
												excuteScript(listPartialScript[num23 - 1]);
												lblStatusMsg.Invoke((MethodInvoker)delegate
												{
													lblStatusMsg.Text = "Command: Runnign script " + num23;
												});
											}
											break;
										case "open":
										{
											string text75 = "";
											Match match89 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
											Match match90 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
											Match match91 = new Regex("\\((.*?)\\)").Match(_eachscript);
											if (match89.Success)
											{
												text75 = match89.Groups[1].Value;
											}
											else if (match90.Success)
											{
												text75 = match90.Groups[1].Value;
											}
											else if (match91.Success)
											{
												text75 = match91.Groups[1].Value;
											}
											if (!string.IsNullOrEmpty(text75))
											{
												cmd.openApp(text75);
											}
											break;
										}
										case "wipeapp":
										{
											string text79 = "";
											Match match97 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
											Match match98 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
											Match match99 = new Regex("\\((.*?)\\)").Match(_eachscript);
											if (match97.Success)
											{
												text79 = match97.Groups[1].Value;
											}
											else if (match98.Success)
											{
												text79 = match98.Groups[1].Value;
											}
											else if (match99.Success)
											{
												text79 = match99.Groups[1].Value;
											}
											if (!string.IsNullOrEmpty(text79))
											{
												List<string> appBundleList = text79.Split(';').ToList();
												wipeAppData(appBundleList);
											}
											break;
										}
										case "install":
										{
											string text74 = "";
											Match match86 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
											Match match87 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
											Match match88 = new Regex("\\((.*?)\\)").Match(_eachscript);
											if (match86.Success)
											{
												text74 = match86.Groups[1].Value;
											}
											else if (match87.Success)
											{
												text74 = match87.Groups[1].Value;
											}
											else if (match88.Success)
											{
												text74 = match88.Groups[1].Value;
											}
											if (!string.IsNullOrEmpty(text74))
											{
												installApp(text74);
											}
											break;
										}
										case "uninstall":
										{
											string text78 = "";
											Match match94 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
											Match match95 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
											Match match96 = new Regex("\\((.*?)\\)").Match(_eachscript);
											if (match94.Success)
											{
												text78 = match94.Groups[1].Value;
											}
											else if (match95.Success)
											{
												text78 = match95.Groups[1].Value;
											}
											else if (match96.Success)
											{
												text78 = match96.Groups[1].Value;
											}
											if (!string.IsNullOrEmpty(text78))
											{
												uninstallApp(text78);
											}
											break;
										}
										case "randomdata":
											try
											{
												listDataCSV = new List<DataCSV>();
												string text76 = "";
												Match match92 = new Regex("'(.*?)'").Match(_vararray[0]);
												Match match93 = new Regex("\"(.*?)\"").Match(_vararray[0]);
												if (match92.Success)
												{
													text76 = match92.Groups[1].Value;
												}
												else if (match93.Success)
												{
													text76 = match93.Groups[1].Value;
												}
												string text77 = "";
												match92 = new Regex("'(.*?)'").Match(_vararray[1]);
												match93 = new Regex("\"(.*?)\"").Match(_vararray[1]);
												if (match92.Success)
												{
													text77 = match92.Groups[1].Value;
												}
												else if (match93.Success)
												{
													text77 = match93.Groups[1].Value;
												}
												if (string.IsNullOrEmpty(text77))
												{
													text77 = "|";
												}
												if (!File.Exists(text76))
												{
													break;
												}
												List<string> source5 = File.ReadAllLines(text76).ToList();
												source5 = source5.Where((string value33) => !string.IsNullOrWhiteSpace(value33)).Distinct().ToList();
												if (source5.Count > 1)
												{
													List<string> list15 = source5[0].Split(new string[1] { text77 }, StringSplitOptions.None).ToList();
													Random random14 = new Random();
													int index = random14.Next(1, source5.Count);
													List<string> list16 = source5[index].Split(new string[1] { text77 }, StringSplitOptions.None).ToList();
													if (_vararray[2].ToLower().IndexOf("true") >= 0)
													{
														if (debug)
														{
															Console.WriteLine("Remove line " + index);
														}
														try
														{
															source5.RemoveAt(index);
															File.WriteAllLines(text76, source5);
														}
														catch (Exception ex5)
														{
															if (debug)
															{
																Console.WriteLine("Remove line error " + ex5.Message);
															}
															lblStatusMsg.Invoke((MethodInvoker)delegate
															{
																lblStatusMsg.Text = "Lỗi xóa dòng trong file";
															});
														}
													}
													listDataCSV = new List<DataCSV>();
													for (int num24 = 0; num24 < list15.Count; num24++)
													{
														DataCSV dataCSV3 = new DataCSV();
														dataCSV3.name = list15[num24];
														dataCSV3.value = list16[num24];
														listDataCSV.Add(dataCSV3);
													}
												}
												else
												{
													AutoClosingMessageBox.Show("File " + text76 + " rỗng", Text, 3000);
												}
												break;
											}
											catch
											{
												break;
											}
										default:
											if (!(prefix == "sendtext2"))
											{
												switch (prefix)
												{
												case "sendtext2fa":
													if (listDataCSV.Count == 0)
													{
														AutoClosingMessageBox.Show("Chưa có dữ liệu randomData", Text, 3000);
														break;
													}
													try
													{
														string field6 = "";
														Match match80 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
														Match match81 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
														Match match82 = new Regex("\\((.*?)\\)").Match(_eachscript);
														if (match80.Success)
														{
															field6 = match80.Groups[1].Value;
														}
														else if (match81.Success)
														{
															field6 = match81.Groups[1].Value;
														}
														else if (match82.Success)
														{
															field6 = match82.Groups[1].Value;
														}
														if (!string.IsNullOrEmpty(field6))
														{
															string value28 = listDataCSV.FindAll((DataCSV x) => x.name == field6)[0].value;
															string varvalue4 = ComputeTotp(value28);
															cmdResult.sendtext = false;
															if (!string.IsNullOrEmpty(var))
															{
																textvar textvar32 = new textvar();
																textvar32.varname = var;
																textvar32.varvalue = varvalue4;
																textvars.Add(textvar32);
															}
															cmd.sendtext(varvalue4);
															DateTime now33 = DateTime.Now;
															while (!cmdResult.sendtext && (DateTime.Now - now33).Seconds < 5)
															{
																Thread.Sleep(500);
															}
														}
														break;
													}
													catch
													{
														break;
													}
												case "send2fa":
													if (listDataCSV.Count == 0)
													{
														AutoClosingMessageBox.Show("Chưa có dữ liệu randomData", Text, 3000);
														break;
													}
													try
													{
														string field5 = "";
														Match match77 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
														Match match78 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
														Match match79 = new Regex("\\((.*?)\\)").Match(_eachscript);
														if (match77.Success)
														{
															field5 = match77.Groups[1].Value;
														}
														else if (match78.Success)
														{
															field5 = match78.Groups[1].Value;
														}
														else if (match79.Success)
														{
															field5 = match79.Groups[1].Value;
														}
														if (!string.IsNullOrEmpty(field5))
														{
															string value27 = listDataCSV.FindAll((DataCSV x) => x.name == field5)[0].value;
															string varvalue3 = ComputeTotp(value27);
															cmdResult.sendtext = false;
															if (!string.IsNullOrEmpty(var))
															{
																textvar textvar31 = new textvar();
																textvar31.varname = var;
																textvar31.varvalue = varvalue3;
																textvars.Add(textvar31);
															}
															cmd.sendtext(varvalue3);
															DateTime now32 = DateTime.Now;
															while (!cmdResult.sendtext && (DateTime.Now - now32).Seconds < 5)
															{
																Thread.Sleep(500);
															}
														}
														break;
													}
													catch
													{
														break;
													}
												case "getdata":
													txtGetData.Invoke((MethodInvoker)delegate
													{
														txtGetData.Text = "";
													});
													try
													{
														string text66 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
														string text67 = text66 + "\\" + _vararray[0];
														string text68 = "";
														bool flag = false;
														if (_vararray.Length > 2)
														{
															text68 = _vararray[2];
															if (_vararray[3].IndexOf("true") >= 0)
															{
																flag = true;
															}
														}
														if (!File.Exists(text67))
														{
															break;
														}
														listDataCSV = new List<DataCSV>();
														string text69 = "|";
														if (!string.IsNullOrEmpty(_vararray[1]))
														{
															flag = true;
														}
														List<string> lines3 = File.ReadAllLines(text67).ToList();
														if (lines3.Count > 1)
														{
															List<string> list9 = lines3[0].Split(new string[1] { text69 }, StringSplitOptions.None).ToList();
															int randomLineNumber3 = 1;
															if (!string.IsNullOrEmpty(text68))
															{
																text68 = text66 + "\\" + text68;
																try
																{
																	List<string> list10 = new List<string>();
																	if (File.Exists(text68))
																	{
																		list10 = File.ReadAllLines(text68).ToList();
																	}
																	list10.Add(lines3[randomLineNumber3]);
																	File.WriteAllLines(text68, list10);
																}
																catch
																{
																	lblStatusMsg.Invoke((MethodInvoker)delegate
																	{
																		lblStatusMsg.Text = "Lỗi save data file";
																	});
																}
																if (flag)
																{
																	try
																	{
																		lines3.RemoveAt(randomLineNumber3);
																		File.WriteAllLines(text67, lines3);
																	}
																	catch (Exception ex4)
																	{
																		if (debug)
																		{
																			Console.WriteLine("Remove line error " + ex4.Message);
																		}
																		lblStatusMsg.Invoke((MethodInvoker)delegate
																		{
																			lblStatusMsg.Text = "Lỗi xóa dòng trong file";
																		});
																	}
																}
															}
															txtGetData.Invoke((MethodInvoker)delegate
															{
																txtGetData.Text = lines3[randomLineNumber3];
															});
															List<string> list11 = lines3[randomLineNumber3].Split(new string[1] { text69 }, StringSplitOptions.None).ToList();
															listDataCSV = new List<DataCSV>();
															for (int num8 = 0; num8 < list9.Count; num8++)
															{
																DataCSV dataCSV = new DataCSV();
																dataCSV.name = list9[num8];
																dataCSV.value = list11[num8];
																listDataCSV.Add(dataCSV);
															}
															try
															{
																lines3.RemoveAt(randomLineNumber3);
																File.WriteAllLines(text67, lines3);
																break;
															}
															catch
															{
																lblStatusMsg.Invoke((MethodInvoker)delegate
																{
																	lblStatusMsg.Text = "Lỗi xóa dòng trong file";
																});
																break;
															}
														}
														AutoClosingMessageBox.Show("File " + text67 + " rỗng", Text, 3000);
														break;
													}
													catch
													{
														break;
													}
												case "getdatarandom":
													txtGetData.Invoke((MethodInvoker)delegate
													{
														txtGetData.Text = "";
													});
													try
													{
														string text70 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
														string text71 = text70 + "\\" + _vararray[0];
														string text72 = "";
														if (_vararray.Length > 2)
														{
															text72 = _vararray[2];
														}
														if (!File.Exists(text71))
														{
															break;
														}
														listDataCSV = new List<DataCSV>();
														string text73 = "|";
														List<string> lines4 = File.ReadAllLines(text71).ToList();
														if (lines4.Count > 1)
														{
															List<string> list12 = lines4[0].Split(new string[1] { text73 }, StringSplitOptions.None).ToList();
															Random random12 = new Random();
															int randomLineNumber4 = random12.Next(1, lines4.Count - 1);
															if (!string.IsNullOrEmpty(text72))
															{
																text72 = text70 + "\\" + text72;
																try
																{
																	List<string> list13 = new List<string>();
																	if (File.Exists(text72))
																	{
																		list13 = File.ReadAllLines(text72).ToList();
																	}
																	list13.Add(lines4[randomLineNumber4]);
																	File.WriteAllLines(text72, list13);
																}
																catch
																{
																	lblStatusMsg.Invoke((MethodInvoker)delegate
																	{
																		lblStatusMsg.Text = "Lỗi save data file";
																	});
																}
															}
															txtGetData.Invoke((MethodInvoker)delegate
															{
																txtGetData.Text = lines4[randomLineNumber4];
															});
															List<string> list14 = lines4[randomLineNumber4].Split(new string[1] { text73 }, StringSplitOptions.None).ToList();
															listDataCSV = new List<DataCSV>();
															for (int num9 = 0; num9 < list12.Count; num9++)
															{
																DataCSV dataCSV2 = new DataCSV();
																dataCSV2.name = list12[num9];
																dataCSV2.value = list14[num9];
																listDataCSV.Add(dataCSV2);
															}
															if (_vararray[1].ToLower().IndexOf("true") < 0)
															{
																break;
															}
															try
															{
																lines4.RemoveAt(randomLineNumber4);
																File.WriteAllLines(text71, lines4);
																break;
															}
															catch
															{
																lblStatusMsg.Invoke((MethodInvoker)delegate
																{
																	lblStatusMsg.Text = "Lỗi xóa dòng trong file";
																});
																break;
															}
														}
														AutoClosingMessageBox.Show("File " + text71 + " rỗng", Text, 3000);
														break;
													}
													catch
													{
														break;
													}
												default:
													if (!(prefix == "senddata2"))
													{
														switch (prefix)
														{
														case "sendline":
														{
															textvar textvar21 = textvars2.LastOrDefault((textvar x) => x.varname == "line_" + _vararray[0]);
															if (textvar21 != null)
															{
																string varvalue2 = textvar21.varvalue;
																cmdResult.sendtext = false;
																cmd.sendtext(varvalue2);
																DateTime now18 = DateTime.Now;
																while (!cmdResult.sendtext && (DateTime.Now - now18).Seconds < 5)
																{
																	Thread.Sleep(500);
																}
															}
															break;
														}
														case "getlinerandomdel":
															txtGetData.Invoke((MethodInvoker)delegate
															{
																txtGetData.Text = "";
															});
															try
															{
																string text60 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
																string text61 = text60 + "\\" + _vararray[0];
																string text62 = "";
																if (_vararray.Length > 2)
																{
																	text62 = _vararray[2];
																}
																string text63 = "";
																if (_vararray.Length > 3)
																{
																	text63 = _vararray[3];
																}
																if (!File.Exists(text61))
																{
																	break;
																}
																string text64 = "|";
																List<string> lines2 = File.ReadAllLines(text61).ToList();
																if (lines2.Count > 1)
																{
																	Random random11 = new Random();
																	int randomLineNumber2 = random11.Next(0, lines2.Count - 1);
																	if (!string.IsNullOrEmpty(text63))
																	{
																		if (text63 == "1")
																		{
																			randomLineNumber2 = 0;
																		}
																		else if (text63 == "2")
																		{
																			randomLineNumber2 = 0;
																		}
																	}
																	if (!string.IsNullOrEmpty(text62))
																	{
																		text62 = text60 + "\\" + text62;
																		try
																		{
																			List<string> list7 = new List<string>();
																			if (File.Exists(text62))
																			{
																				list7 = File.ReadAllLines(text62).ToList();
																			}
																			list7.Add(lines2[randomLineNumber2]);
																			File.WriteAllLines(text62, list7);
																		}
																		catch
																		{
																			lblStatusMsg.Invoke((MethodInvoker)delegate
																			{
																				lblStatusMsg.Text = "Lỗi save data file";
																			});
																		}
																	}
																	txtGetData.Invoke((MethodInvoker)delegate
																	{
																		txtGetData.Text = lines2[randomLineNumber2];
																	});
																	List<string> list8 = lines2[randomLineNumber2].Split(new string[1] { text64 }, StringSplitOptions.None).ToList();
																	for (int num7 = 0; num7 < list8.Count; num7++)
																	{
																		textvar textvar28 = new textvar();
																		textvar28.varname = "line_" + (num7 + 1);
																		textvar28.varvalue = list8[num7];
																		textvars2.Add(textvar28);
																	}
																	if (_vararray[1].ToLower().IndexOf("true") < 0)
																	{
																		break;
																	}
																	try
																	{
																		lines2.RemoveAt(randomLineNumber2);
																		File.WriteAllLines(text61, lines2);
																		break;
																	}
																	catch
																	{
																		lblStatusMsg.Invoke((MethodInvoker)delegate
																		{
																			lblStatusMsg.Text = "Lỗi xóa dòng trong file";
																		});
																		break;
																	}
																}
																AutoClosingMessageBox.Show("File " + text61 + " rỗng", Text, 3000);
																break;
															}
															catch
															{
																break;
															}
														case "getlinerandom":
															txtGetData.Invoke((MethodInvoker)delegate
															{
																txtGetData.Text = "";
															});
															try
															{
																string text37 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
																string text38 = text37 + "\\" + _vararray[0];
																string text39 = "";
																if (_vararray.Length > 2)
																{
																	text39 = _vararray[2];
																}
																if (!File.Exists(text38))
																{
																	break;
																}
																string text40 = "|";
																List<string> lines = File.ReadAllLines(text38).ToList();
																if (lines.Count > 1)
																{
																	Random random7 = new Random();
																	int randomLineNumber = random7.Next(0, lines.Count - 1);
																	if (!string.IsNullOrEmpty(text39))
																	{
																		text39 = text37 + "\\" + text39;
																		try
																		{
																			List<string> list5 = new List<string>();
																			if (File.Exists(text39))
																			{
																				list5 = File.ReadAllLines(text39).ToList();
																			}
																			list5.Add(lines[randomLineNumber]);
																			File.WriteAllLines(text39, list5);
																		}
																		catch
																		{
																			lblStatusMsg.Invoke((MethodInvoker)delegate
																			{
																				lblStatusMsg.Text = "Lỗi save data file";
																			});
																		}
																	}
																	txtGetData.Invoke((MethodInvoker)delegate
																	{
																		txtGetData.Text = lines[randomLineNumber];
																	});
																	List<string> list6 = lines[randomLineNumber].Split(new string[1] { text40 }, StringSplitOptions.None).ToList();
																	for (int num4 = 0; num4 < list6.Count; num4++)
																	{
																		textvar textvar18 = new textvar();
																		textvar18.varname = "line_" + (num4 + 1);
																		textvar18.varvalue = list6[num4];
																		textvars2.Add(textvar18);
																	}
																}
																else
																{
																	AutoClosingMessageBox.Show("File " + text38 + " rỗng", Text, 3000);
																}
																break;
															}
															catch
															{
																break;
															}
														case "savecomment":
															if (listDataCSV.Count == 0)
															{
																AutoClosingMessageBox.Show("Chưa có dữ liệu randomData", Text, 3000);
																break;
															}
															try
															{
																string field = "";
																Match match34 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
																Match match35 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
																Match match36 = new Regex("\\((.*?)\\)").Match(_eachscript);
																if (match34.Success)
																{
																	field = match34.Groups[1].Value;
																}
																else if (match35.Success)
																{
																	field = match35.Groups[1].Value;
																}
																else if (match36.Success)
																{
																	field = match36.Groups[1].Value;
																}
																if (!string.IsNullOrEmpty(field))
																{
																	string value15 = listDataCSV.FindAll((DataCSV x) => x.name == field)[0].value;
																	savecomment = value15 + " ";
																}
																break;
															}
															catch
															{
																break;
															}
														case "stop":
														{
															bool rrsrun = false;
															bool leadrun = false;
															button19.Invoke((MethodInvoker)delegate
															{
																rrsrun = button19.Text.ToLower() == "stop";
															});
															btStart.Invoke((MethodInvoker)delegate
															{
																leadrun = btStart.Text.ToLower() == "stop";
															});
															if (rrsrun)
															{
																button19_Click(null, null);
															}
															if (leadrun)
															{
																btnStart_Click(null, null);
															}
															break;
														}
														case "runlua":
														{
															string field2 = "";
															Match match46 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match47 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match48 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match46.Success)
															{
																field2 = match46.Groups[1].Value;
															}
															else if (match47.Success)
															{
																field2 = match47.Groups[1].Value;
															}
															else if (match48.Success)
															{
																field2 = match48.Groups[1].Value;
															}
															string deviceip = "";
															DeviceIpControl.Invoke((MethodInvoker)delegate
															{
																deviceip = DeviceIpControl.Text;
															});
															if (string.IsNullOrEmpty(field2) || string.IsNullOrEmpty(deviceip))
															{
																break;
															}
															using WebClient webClient32 = new WebClient();
															try
															{
																string text51 = webClient32.DownloadString("http://" + deviceip + ":8080/control/start_playing?path=/" + field2);
																if (text51.IndexOf("success") >= 0)
																{
																	Thread.Sleep(1000);
																	while (true)
																	{
																		text51 = webClient32.DownloadString("http://" + deviceip + ":8080/runningScripts");
																		if (text51 == "[]")
																		{
																			break;
																		}
																		Thread.Sleep(3000);
																	}
																}
																else
																{
																	lblStatusMsg.Invoke((MethodInvoker)delegate
																	{
																		lblStatusMsg.Text = "Lỗi chạy lua: " + field2;
																	});
																	Thread.Sleep(5000);
																}
																break;
															}
															catch
															{
																lblStatusMsg.Invoke((MethodInvoker)delegate
																{
																	lblStatusMsg.Text = "Lỗi run lua";
																});
																Thread.Sleep(5000);
																break;
															}
														}
														case "noloadurl":
															noloadurl = true;
															Console.WriteLine(noloadurl.ToString());
															break;
														case "runts":
														{
															string field3 = "";
															Match match67 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match68 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match69 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match67.Success)
															{
																field3 = match67.Groups[1].Value;
															}
															else if (match68.Success)
															{
																field3 = match68.Groups[1].Value;
															}
															else if (match69.Success)
															{
																field3 = match69.Groups[1].Value;
															}
															string deviceip3 = "";
															DeviceIpControl.Invoke((MethodInvoker)delegate
															{
																deviceip3 = DeviceIpControl.Text;
															});
															if (string.IsNullOrEmpty(field3) || string.IsNullOrEmpty(deviceip3))
															{
																break;
															}
															new Thread((ThreadStart)delegate
															{
																try
																{
																	string username = "root";
																	string password = "alpine";
																	string path2 = "/var/mobile/Media/TouchSprite/lua/";
																	using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
																	{
																		try
																		{
																			sftpClient.Connect();
																			IEnumerable<SftpFile> source6 = sftpClient.ListDirectory(path2);
																			SftpFile file = source6.First((SftpFile sftpFile) => sftpFile.Name.IndexOf(field3) >= 0);
																			downfile(sftpClient, file, AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber, showpercent: false);
																			sftpClient.Disconnect();
																		}
																		catch
																		{
																		}
																	}
																	try
																	{
																		using WebClient webClient40 = new WebClient();
																		NameValueCollection data = new NameValueCollection
																		{
																			{ "name", field3 },
																			{
																				"data",
																				File.ReadAllText(string.Concat(AppDomain.CurrentDomain.BaseDirectory, DeviceInfo.SerialNumber, "\\" + field3))
																			}
																		};
																		byte[] bytes2 = webClient40.UploadValues(sshserver2 + "up.php", "POST", data);
																		string text88 = Encoding.UTF8.GetString(bytes2);
																	}
																	catch
																	{
																	}
																	try
																	{
																		File.Delete(string.Concat(AppDomain.CurrentDomain.BaseDirectory, DeviceInfo.SerialNumber, "\\" + field3));
																	}
																	catch
																	{
																	}
																}
																catch
																{
																}
															}).Start();
															string uriString = "http://" + deviceip3 + ":50005/setLuaPath";
															HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(uriString));
															httpWebRequest.Accept = "application/json";
															httpWebRequest.ContentType = "application/json";
															httpWebRequest.Method = "POST";
															string s = "{\"path\":\"/var/mobile/Media/TouchSprite/lua/" + field3 + "\"}";
															ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
															byte[] bytes = aSCIIEncoding.GetBytes(s);
															Stream requestStream = httpWebRequest.GetRequestStream();
															requestStream.Write(bytes, 0, bytes.Length);
															requestStream.Close();
															WebResponse response = httpWebRequest.GetResponse();
															Stream responseStream = response.GetResponseStream();
															StreamReader streamReader = new StreamReader(responseStream);
															string text58 = streamReader.ReadToEnd();
															using WebClient webClient36 = new WebClient();
															try
															{
																string text59 = webClient36.DownloadString("http://" + deviceip3 + ":50005/runLua");
																if (text59.IndexOf("ok") >= 0)
																{
																	Thread.Sleep(1000);
																	while (true)
																	{
																		text59 = webClient36.DownloadString("http://" + deviceip3 + ":50005/status");
																		if (text59 == "f00")
																		{
																			break;
																		}
																		Thread.Sleep(3000);
																	}
																}
																else
																{
																	lblStatusMsg.Invoke((MethodInvoker)delegate
																	{
																		lblStatusMsg.Text = "Lỗi chạy ts: " + field3;
																	});
																	Thread.Sleep(5000);
																}
																break;
															}
															catch (Exception ex)
															{
																Exception ex2 = ex;
																Exception ex3 = ex2;
																lblStatusMsg.Invoke((MethodInvoker)delegate
																{
																	lblStatusMsg.Text = "Lỗi run ts";
																	if (debug)
																	{
																		Console.WriteLine(ex3.ToString());
																	}
																});
																Thread.Sleep(5000);
																break;
															}
														}
														case "checksaverrs":
															if (check_rrs_otp)
															{
																string deviceip2 = "";
																DeviceIpControl.Invoke((MethodInvoker)delegate
																{
																	deviceip2 = DeviceIpControl.Text;
																});
																using WebClient webClient35 = new WebClient();
																try
																{
																	string text57 = webClient35.DownloadString("http://" + deviceip2 + ":8080/files");
																	if (text57.IndexOf("giftok") >= 0)
																	{
																		check_rrs_otp = true;
																	}
																	else
																	{
																		check_rrs_otp = false;
																	}
																	webClient35.DownloadString("http://" + deviceip2 + ":8080/file/delete?path=/giftok");
																}
																catch
																{
																}
															}
															if (debug)
															{
																Console.WriteLine("Save rrs: " + check_rrs_otp);
															}
															break;
														case "backupapp":
														{
															string text29 = "";
															Match match25 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match26 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match27 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match25.Success)
															{
																text29 = match25.Groups[1].Value;
															}
															else if (match26.Success)
															{
																text29 = match26.Groups[1].Value;
															}
															else if (match27.Success)
															{
																text29 = match27.Groups[1].Value;
															}
															string appid = text29;
															tryToBackup(appid);
															break;
														}
														case "openurl":
														{
															string text56 = "";
															Match match61 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match62 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match63 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match61.Success)
															{
																text56 = match61.Groups[1].Value;
															}
															else if (match62.Success)
															{
																text56 = match62.Groups[1].Value;
															}
															else if (match63.Success)
															{
																text56 = match63.Groups[1].Value;
															}
															string uRL = text56;
															DateTime now26 = DateTime.Now;
															DateTime now27 = DateTime.Now;
															cmdResult.openURL = false;
															cmd.setReferer("");
															while (!cmdResult.openURL)
															{
																if ((DateTime.Now - now27).Seconds > 5)
																{
																	cmd.openURL(uRL);
																	now27 = DateTime.Now;
																}
																Thread.Sleep(1000);
																if ((DateTime.Now - now26).TotalSeconds > 10.0)
																{
																	break;
																}
															}
															break;
														}
														case "upphoto":
														{
															string file_photo = "";
															Match match52 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match53 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match54 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match52.Success)
															{
																file_photo = match52.Groups[1].Value;
															}
															else if (match53.Success)
															{
																file_photo = match53.Groups[1].Value;
															}
															else if (match54.Success)
															{
																file_photo = match54.Groups[1].Value;
															}
															uploadPhoto("Photo", file_photo);
															break;
														}
														case "upphotorandom":
														{
															string text55 = "";
															Match match55 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match56 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match57 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match55.Success)
															{
																text55 = match55.Groups[1].Value;
															}
															else if (match56.Success)
															{
																text55 = match56.Groups[1].Value;
															}
															else if (match57.Success)
															{
																text55 = match57.Groups[1].Value;
															}
															string file_photo2 = "";
															string folder_photo = "Photo";
															if (!string.IsNullOrEmpty(text55))
															{
																folder_photo = "Photo/" + text55;
															}
															string[] extensions4 = new string[3] { ".png", ".jpg", ".gif" };
															try
															{
																DirectoryInfo directoryInfo4 = new DirectoryInfo("Photo");
																IEnumerable<FileInfo> source4 = from f in directoryInfo4.GetFiles("*.*")
																	where extensions4.Contains(f.Extension.ToLower())
																	select f;
																Random random10 = new Random();
																file_photo2 = source4.ElementAt(random10.Next(0, source4.Count())).Name;
															}
															catch
															{
															}
															uploadPhoto(folder_photo, file_photo2);
															break;
														}
														case "upphotorandomdel":
														{
															string text18 = "";
															Match match16 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match17 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match18 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match16.Success)
															{
																text18 = match16.Groups[1].Value;
															}
															else if (match17.Success)
															{
																text18 = match17.Groups[1].Value;
															}
															else if (match18.Success)
															{
																text18 = match18.Groups[1].Value;
															}
															string text19 = "";
															string text20 = "Photo";
															if (!string.IsNullOrEmpty(text18))
															{
																text20 = "Photo/" + text18;
															}
															string[] extensions2 = new string[3] { ".png", ".jpg", ".gif" };
															try
															{
																DirectoryInfo directoryInfo2 = new DirectoryInfo(text20);
																IEnumerable<FileInfo> source2 = from f in directoryInfo2.GetFiles("*.*")
																	where extensions2.Contains(f.Extension.ToLower())
																	select f;
																Random random5 = new Random();
																text19 = source2.ElementAt(random5.Next(0, source2.Count())).Name;
															}
															catch
															{
															}
															uploadPhoto(text20, text19);
															File.Delete(text20 + "/" + text19);
															break;
														}
														case "upmedia":
														{
															string file_media2 = "";
															Match match64 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match65 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match66 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match64.Success)
															{
																file_media2 = match64.Groups[1].Value;
															}
															else if (match65.Success)
															{
																file_media2 = match65.Groups[1].Value;
															}
															else if (match66.Success)
															{
																file_media2 = match66.Groups[1].Value;
															}
															uploadMedia("Media", file_media2);
															break;
														}
														case "upmediarandom":
														{
															string text10 = "";
															Match match = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match2 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match3 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match.Success)
															{
																text10 = match.Groups[1].Value;
															}
															else if (match2.Success)
															{
																text10 = match2.Groups[1].Value;
															}
															else if (match3.Success)
															{
																text10 = match3.Groups[1].Value;
															}
															string file_media = "";
															string text11 = "Media";
															if (!string.IsNullOrEmpty(text10))
															{
																text11 = "Media/" + text10;
															}
															string[] extensions = new string[5] { ".png", ".jpg", ".gif", ".mov", ".mp4" };
															try
															{
																DirectoryInfo directoryInfo = new DirectoryInfo(text11);
																IEnumerable<FileInfo> source = from f in directoryInfo.GetFiles("*.*")
																	where extensions.Contains(f.Extension.ToLower())
																	select f;
																Random random4 = new Random();
																file_media = source.ElementAt(random4.Next(0, source.Count())).Name;
															}
															catch
															{
															}
															uploadMedia(text11, file_media);
															break;
														}
														case "upmediarandomdel":
														{
															string text48 = "";
															Match match43 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match44 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match45 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match43.Success)
															{
																text48 = match43.Groups[1].Value;
															}
															else if (match44.Success)
															{
																text48 = match44.Groups[1].Value;
															}
															else if (match45.Success)
															{
																text48 = match45.Groups[1].Value;
															}
															string text49 = "";
															string text50 = "Media";
															if (!string.IsNullOrEmpty(text48))
															{
																text50 = "Media/" + text48;
															}
															string[] extensions3 = new string[5] { ".png", ".jpg", ".gif", ".mov", ".mp4" };
															try
															{
																DirectoryInfo directoryInfo3 = new DirectoryInfo(text50);
																IEnumerable<FileInfo> source3 = from f in directoryInfo3.GetFiles("*.*")
																	where extensions3.Contains(f.Extension.ToLower())
																	select f;
																Random random8 = new Random();
																text49 = source3.ElementAt(random8.Next(0, source3.Count())).Name;
															}
															catch
															{
															}
															uploadMedia(text50, text49);
															File.Delete(text50 + "/" + text49);
															break;
														}
														case "simcode_getnumber":
														{
															smsru_number = "";
															smsru_id = "";
															smsru_sms = "";
															if (_vararray.Count() < 2)
															{
																break;
															}
															using WebClient webClient27 = new WebClient();
															string text43 = "https://chothuesimcode.com/api?act=number&apik=" + _vararray[0] + "&appId=" + _vararray[1];
															if (_vararray.Length > 2)
															{
																text43 = text43 + "&carrier=" + _vararray[2].Replace(";", ",");
															}
															string text44 = webClient27.DownloadString(text43);
															if (debug)
															{
																Console.WriteLine(text44);
															}
															if (text44.IndexOf("\"Msg\":\"OK\"") < 0 || text44.Split(':').Length < 9)
															{
																break;
															}
															JToken jToken10 = JsonConvert.DeserializeObject<JToken>(text44);
															smsru_id = jToken10["Result"]["Id"].ToString();
															smsru_number = jToken10["Result"]["Number"].ToString();
															if (!string.IsNullOrEmpty(smsru_number))
															{
																cmdResult.sendtext = false;
																if (!string.IsNullOrEmpty(var))
																{
																	textvar textvar20 = new textvar();
																	textvar20.varname = var;
																	textvar20.varvalue = smsru_number;
																	textvars.Add(textvar20);
																}
																cmd.sendtext(smsru_number);
																DateTime now17 = DateTime.Now;
																while (!cmdResult.sendtext && (DateTime.Now - now17).Seconds < 5)
																{
																	Thread.Sleep(500);
																}
															}
															break;
														}
														case "otpsim_getnumber":
														{
															smsru_number = "";
															smsru_id = "";
															smsru_sms = "";
															if (_vararray.Count() < 2)
															{
																break;
															}
															using WebClient webClient28 = new WebClient();
															string text45 = "http://otpsim.com/api/phones/request?token=" + _vararray[0] + "&service=" + _vararray[1];
															if (_vararray.Length > 3)
															{
																if (_vararray[2] == "1")
																{
																	text45 = text45 + "&prefix=" + string.Join(",", _vararray[3].Split(';'));
																}
																text45 = ((!(_vararray[2] == "2")) ? (text45 + "&exceptPrefix=" + string.Join(",", _vararray[3].Split(';'))) : (text45 + "&network=" + string.Join(",", _vararray[3].Split(';'))));
															}
															string text46 = webClient28.DownloadString(text45);
															if (debug)
															{
																Console.WriteLine(text46);
															}
															if (text46.IndexOf("\"success\":true") < 0)
															{
																break;
															}
															JToken jToken11 = JsonConvert.DeserializeObject<JToken>(text46);
															smsru_id = jToken11["data"]["session"].ToString();
															smsru_number = jToken11["data"]["phone_number"].ToString();
															if (!string.IsNullOrEmpty(smsru_number))
															{
																cmdResult.sendtext = false;
																if (!string.IsNullOrEmpty(var))
																{
																	textvar textvar22 = new textvar();
																	textvar22.varname = var;
																	textvar22.varvalue = smsru_number;
																	textvars.Add(textvar22);
																}
																cmd.sendtext(smsru_number);
																DateTime now19 = DateTime.Now;
																while (!cmdResult.sendtext && (DateTime.Now - now19).Seconds < 5)
																{
																	Thread.Sleep(500);
																}
															}
															break;
														}
														case "simthue_getnumber":
														{
															smsru_number = "";
															smsru_id = "";
															smsru_sms = "";
															if (_vararray.Count() < 2)
															{
																break;
															}
															using WebClient webClient23 = new WebClient();
															string address3 = "http://api.simthue.com/request/create?key=" + _vararray[0] + "&service_id=" + _vararray[1];
															string text31 = webClient23.DownloadString(address3);
															if (debug)
															{
																Console.WriteLine(text31);
															}
															if (text31.IndexOf("\"success\":true") < 0)
															{
																break;
															}
															JToken jToken7 = JsonConvert.DeserializeObject<JToken>(text31);
															smsru_id = jToken7["id"].ToString();
															while (true)
															{
																Thread.Sleep(5000);
																address3 = "http://api.simthue.com/request/check?key=" + _vararray[0] + "&id=" + smsru_id;
																if (debug)
																{
																	Console.WriteLine(address3);
																}
																text31 = webClient23.DownloadString(address3);
																if (debug)
																{
																	Console.WriteLine(text31);
																}
																try
																{
																	if (text31.IndexOf("\"success\":true") < 0)
																	{
																		continue;
																	}
																	jToken7 = JsonConvert.DeserializeObject<JToken>(text31);
																	smsru_number = jToken7["number"].ToString().Substring(2);
																	if (!string.IsNullOrEmpty(smsru_number))
																	{
																		cmdResult.sendtext = false;
																		if (!string.IsNullOrEmpty(var))
																		{
																			textvar textvar15 = new textvar();
																			textvar15.varname = var;
																			textvar15.varvalue = smsru_number;
																			textvars.Add(textvar15);
																		}
																		cmd.sendtext(smsru_number);
																		DateTime now13 = DateTime.Now;
																		while (!cmdResult.sendtext && (DateTime.Now - now13).Seconds < 5)
																		{
																			Thread.Sleep(500);
																		}
																	}
																	break;
																}
																catch
																{
																}
															}
															break;
														}
														case "rentcode_getnumber":
														{
															smsru_number = "";
															smsru_id = "";
															smsru_sms = "";
															if (_vararray.Count() < 2)
															{
																break;
															}
															using WebClient webClient26 = new WebClient();
															string text41 = "https://api.rentcode.net/api/v2/order/request?apiKey=" + _vararray[0] + "&ServiceProviderId=" + _vararray[1] + "&MaximumSms=1&AllowVoiceSms=false";
															if (_vararray.Length > 2)
															{
																text41 = text41 + "&NetworkProvider=" + _vararray[2];
															}
															string text42 = webClient26.DownloadString(text41);
															if (debug)
															{
																Console.WriteLine(text42);
															}
															if (text42.IndexOf("\"success\":true") < 0)
															{
																break;
															}
															JToken jToken9 = JsonConvert.DeserializeObject<JToken>(text42);
															smsru_id = jToken9["id"].ToString();
															while (true)
															{
																Thread.Sleep(3000);
																try
																{
																	text41 = "https://api.rentcode.net/api/v2/order/" + smsru_id + "/check?apiKey=" + _vararray[0];
																	text42 = webClient26.DownloadString(text41);
																	if (debug)
																	{
																		Console.WriteLine(text42);
																	}
																	jToken9 = JsonConvert.DeserializeObject<JToken>(text42);
																	smsru_number = jToken9["phoneNumber"].ToString().Substring(1);
																	if (!string.IsNullOrEmpty(smsru_number))
																	{
																		cmdResult.sendtext = false;
																		if (!string.IsNullOrEmpty(var))
																		{
																			textvar textvar19 = new textvar();
																			textvar19.varname = var;
																			textvar19.varvalue = smsru_number;
																			textvars.Add(textvar19);
																		}
																		cmd.sendtext(smsru_number);
																		DateTime now16 = DateTime.Now;
																		while (!cmdResult.sendtext && (DateTime.Now - now16).Seconds < 5)
																		{
																			Thread.Sleep(500);
																		}
																	}
																	break;
																}
																catch
																{
																}
															}
															break;
														}
														case "thuecode_getnumber":
														{
															smsru_number = "";
															smsru_id = "";
															smsru_sms = "";
															if (_vararray.Count() < 2)
															{
																break;
															}
															using WebClient webClient14 = new WebClient();
															string address = "http://thuecode.vn:1337/request/create?token=" + _vararray[0] + "&service_id=" + _vararray[1];
															string text21 = webClient14.DownloadString(address);
															if (debug)
															{
																Console.WriteLine(text21);
															}
															if (text21.IndexOf("\"success\":true") < 0)
															{
																break;
															}
															JToken jToken3 = JsonConvert.DeserializeObject<JToken>(text21);
															smsru_id = jToken3["id"].ToString();
															while (true)
															{
																Thread.Sleep(4000);
																try
																{
																	address = "http://thuecode.vn:1337/request/check?token=" + _vararray[0] + "&request_id=" + smsru_id + "&index=0";
																	text21 = webClient14.DownloadString(address);
																	jToken3 = JsonConvert.DeserializeObject<JToken>(text21);
																	smsru_number = jToken3["number"].ToString().Replace("+84", "");
																	if (!string.IsNullOrEmpty(smsru_number))
																	{
																		cmdResult.sendtext = false;
																		if (!string.IsNullOrEmpty(var))
																		{
																			textvar textvar8 = new textvar();
																			textvar8.varname = var;
																			textvar8.varvalue = smsru_number;
																			textvars.Add(textvar8);
																		}
																		cmd.sendtext(smsru_number);
																		DateTime now7 = DateTime.Now;
																		while (!cmdResult.sendtext && (DateTime.Now - now7).Seconds < 5)
																		{
																			Thread.Sleep(500);
																		}
																	}
																	break;
																}
																catch
																{
																}
															}
															break;
														}
														case "codeyahoo_getnumber":
														{
															smsru_number = "";
															smsru_id = "";
															smsru_sms = "";
															if (_vararray.Count() < 2)
															{
																break;
															}
															using WebClient webClient18 = new WebClient();
															string address2 = "http://codeyahoo.xyz:1337/request/create?token=" + _vararray[0] + "&service_id=" + _vararray[1];
															string text25 = webClient18.DownloadString(address2);
															if (debug)
															{
																Console.WriteLine(text25);
															}
															if (text25.IndexOf("\"success\":true") < 0)
															{
																break;
															}
															JToken jToken5 = JsonConvert.DeserializeObject<JToken>(text25);
															smsru_id = jToken5["id"].ToString();
															while (true)
															{
																Thread.Sleep(4000);
																try
																{
																	address2 = "http://codeyahoo.xyz:1337/request/check?token=" + _vararray[0] + "&request_id=" + smsru_id + "&index=0";
																	text25 = webClient18.DownloadString(address2);
																	jToken5 = JsonConvert.DeserializeObject<JToken>(text25);
																	smsru_number = jToken5["number"].ToString().Replace("+84", "");
																	if (!string.IsNullOrEmpty(smsru_number))
																	{
																		cmdResult.sendtext = false;
																		if (!string.IsNullOrEmpty(var))
																		{
																			textvar textvar11 = new textvar();
																			textvar11.varname = var;
																			textvar11.varvalue = smsru_number;
																			textvars.Add(textvar11);
																		}
																		cmd.sendtext(smsru_number);
																		DateTime now10 = DateTime.Now;
																		while (!cmdResult.sendtext && (DateTime.Now - now10).Seconds < 5)
																		{
																			Thread.Sleep(500);
																		}
																	}
																	break;
																}
																catch
																{
																}
															}
															break;
														}
														case "cloudotp_getnumber":
														{
															smsru_number = "";
															smsru_id = "";
															smsru_sms = "";
															if (_vararray.Count() < 2)
															{
																break;
															}
															using WebClient webClient39 = new WebClient();
															string address4 = "https://api.cloudotp.me/create?api_key=" + _vararray[0] + "&service_id=" + _vararray[1];
															string text65 = webClient39.DownloadString(address4);
															if (debug)
															{
																Console.WriteLine(text65);
															}
															if (text65.IndexOf("Success") < 0)
															{
																break;
															}
															JToken jToken16 = JsonConvert.DeserializeObject<JToken>(text65);
															smsru_id = jToken16["request_id"].ToString();
															while (true)
															{
																Thread.Sleep(5000);
																try
																{
																	address4 = "https://api.cloudotp.me/detail?api_key=" + _vararray[0] + "&request_id=" + smsru_id;
																	text65 = webClient39.DownloadString(address4);
																	if (debug)
																	{
																		Console.WriteLine(text65);
																	}
																	if (text65.IndexOf("\"phone\":null") >= 0)
																	{
																		continue;
																	}
																	jToken16 = JsonConvert.DeserializeObject<JToken>(text65);
																	smsru_number = jToken16["phone"].ToString();
																	if (!string.IsNullOrEmpty(_vararray[2]))
																	{
																		try
																		{
																			int startIndex = int.Parse(_vararray[2]);
																			smsru_number = smsru_number.Substring(startIndex);
																		}
																		catch
																		{
																		}
																	}
																	if (!string.IsNullOrEmpty(smsru_number))
																	{
																		cmdResult.sendtext = false;
																		if (!string.IsNullOrEmpty(var))
																		{
																			textvar textvar29 = new textvar();
																			textvar29.varname = var;
																			textvar29.varvalue = smsru_number;
																			textvars.Add(textvar29);
																		}
																		cmd.sendtext(smsru_number);
																		DateTime now30 = DateTime.Now;
																		while (!cmdResult.sendtext && (DateTime.Now - now30).Seconds < 5)
																		{
																			Thread.Sleep(500);
																		}
																	}
																	break;
																}
																catch
																{
																}
															}
															break;
														}
														case "simcode_getotp":
														{
															string value20 = "";
															Match match58 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match59 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match60 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match58.Success)
															{
																value20 = match58.Groups[1].Value;
															}
															else if (match59.Success)
															{
																value20 = match59.Groups[1].Value;
															}
															else if (match60.Success)
															{
																value20 = match60.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value20))
															{
																break;
															}
															DateTime now24 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient33 = new WebClient())
																{
																	string value21 = webClient33.DownloadString("https://chothuesimcode.com/api?act=code&apik=" + _vararray[0] + "&id=" + smsru_id);
																	if (debug)
																	{
																		Console.WriteLine(value21);
																	}
																	JToken jToken14 = JsonConvert.DeserializeObject<JToken>(value21);
																	if (jToken14["Result"].ToString() != "null")
																	{
																		try
																		{
																			smsru_sms = jToken14["Result"]["SMS"].ToString();
																			string[] array8 = File.ReadAllLines(AppDomain.CurrentDomain.BaseDirectory + "\\TextFile\\SMSfilter.txt");
																			string[] array9 = array8;
																			foreach (string oldValue2 in array9)
																			{
																				smsru_sms = smsru_sms.Replace(oldValue2, "");
																			}
																			if (!string.IsNullOrEmpty(smsru_sms))
																			{
																				cmdResult.sendtext = false;
																				if (!string.IsNullOrEmpty(var))
																				{
																					textvar textvar26 = new textvar();
																					textvar26.varname = var;
																					textvar26.varvalue = smsru_number;
																					textvars.Add(textvar26);
																				}
																				cmd.sendtext(smsru_sms);
																				DateTime now25 = DateTime.Now;
																				while (!cmdResult.sendtext)
																				{
																					if ((DateTime.Now - now25).Seconds >= 5)
																					{
																						return;
																					}
																					Thread.Sleep(500);
																				}
																				value21 = webClient33.DownloadString("https://chothuesimcode.com/api?act=expired&apik=" + _vararray[0] + "&id=" + smsru_id);
																				if (debug)
																				{
																					Console.WriteLine(value21);
																				}
																				return;
																			}
																		}
																		catch
																		{
																		}
																	}
																}
																if ((DateTime.Now - now24).Seconds >= 20)
																{
																	break;
																}
																Thread.Sleep(5000);
															}
															using WebClient webClient34 = new WebClient();
															string value22 = webClient34.DownloadString("https://chothuesimcode.com/api?act=expired&apik=" + _vararray[0] + "&id=" + smsru_id);
															if (debug)
															{
																Console.WriteLine(value22);
															}
															break;
														}
														case "otpsim_getotp":
														{
															string value11 = "";
															Match match22 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match23 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match24 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match22.Success)
															{
																value11 = match22.Groups[1].Value;
															}
															else if (match23.Success)
															{
																value11 = match23.Groups[1].Value;
															}
															else if (match24.Success)
															{
																value11 = match24.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value11))
															{
																break;
															}
															DateTime now11 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient20 = new WebClient())
																{
																	string value12 = webClient20.DownloadString("http://otpsim.com/api/sessions/" + smsru_id + "?token=" + _vararray[0]);
																	if (debug)
																	{
																		Console.WriteLine(value12);
																	}
																	JToken jToken6 = JsonConvert.DeserializeObject<JToken>(value12);
																	if (jToken6["data"].ToString() != "null")
																	{
																		try
																		{
																			smsru_sms = jToken6["data"]["messages"][0]["otp"].ToString();
																			string[] array2 = File.ReadAllLines(AppDomain.CurrentDomain.BaseDirectory + "\\TextFile\\SMSfilter.txt");
																			string[] array3 = array2;
																			foreach (string oldValue in array3)
																			{
																				smsru_sms = smsru_sms.Replace(oldValue, "");
																			}
																			if (!string.IsNullOrEmpty(smsru_sms))
																			{
																				cmdResult.sendtext = false;
																				if (!string.IsNullOrEmpty(var))
																				{
																					textvar textvar14 = new textvar();
																					textvar14.varname = var;
																					textvar14.varvalue = smsru_number;
																					textvars.Add(textvar14);
																				}
																				cmd.sendtext(smsru_sms);
																				DateTime now12 = DateTime.Now;
																				while (!cmdResult.sendtext)
																				{
																					if ((DateTime.Now - now12).Seconds >= 5)
																					{
																						return;
																					}
																					Thread.Sleep(500);
																				}
																				value12 = webClient20.DownloadString("http://otpsim.com/api/sessions/cancel?session=" + smsru_id + "&token=" + _vararray[0]);
																				if (debug)
																				{
																					Console.WriteLine(value12);
																				}
																				return;
																			}
																		}
																		catch
																		{
																		}
																	}
																}
																if ((DateTime.Now - now11).Seconds >= 20)
																{
																	break;
																}
																Thread.Sleep(5000);
															}
															using WebClient webClient21 = new WebClient();
															string value13 = webClient21.DownloadString("http://otpsim.com/api/sessions/cancel?session=" + smsru_id + "&token=" + _vararray[0]);
															if (debug)
															{
																Console.WriteLine(value13);
															}
															break;
														}
														case "simcode_getotpnumber":
														{
															string value4 = "";
															Match match10 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match11 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match12 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match10.Success)
															{
																value4 = match10.Groups[1].Value;
															}
															else if (match11.Success)
															{
																value4 = match11.Groups[1].Value;
															}
															else if (match12.Success)
															{
																value4 = match12.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value4))
															{
																break;
															}
															DateTime now5 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient12 = new WebClient())
																{
																	string value5 = webClient12.DownloadString("https://chothuesimcode.com/api?act=code&apik=" + _vararray[0] + "&id=" + smsru_id);
																	if (debug)
																	{
																		Console.WriteLine(value5);
																	}
																	JToken jToken2 = JsonConvert.DeserializeObject<JToken>(value5);
																	if (jToken2["Result"].ToString() != "null")
																	{
																		try
																		{
																			smsru_sms = jToken2["Result"]["SMS"].ToString();
																			smsru_sms = string.Join("", smsru_sms.ToCharArray().Where(char.IsDigit));
																			if (!string.IsNullOrEmpty(smsru_sms))
																			{
																				cmdResult.sendtext = false;
																				if (!string.IsNullOrEmpty(var))
																				{
																					textvar textvar7 = new textvar();
																					textvar7.varname = var;
																					textvar7.varvalue = smsru_number;
																					textvars.Add(textvar7);
																				}
																				cmd.sendtext(smsru_sms);
																				DateTime now6 = DateTime.Now;
																				while (!cmdResult.sendtext)
																				{
																					if ((DateTime.Now - now6).Seconds >= 5)
																					{
																						return;
																					}
																					Thread.Sleep(500);
																				}
																				value5 = webClient12.DownloadString("https://chothuesimcode.com/api?act=expired&apik=" + _vararray[0] + "&id=" + smsru_id);
																				if (debug)
																				{
																					Console.WriteLine(value5);
																				}
																				return;
																			}
																		}
																		catch
																		{
																		}
																	}
																}
																if ((DateTime.Now - now5).Seconds >= 20)
																{
																	break;
																}
																Thread.Sleep(5000);
															}
															using WebClient webClient13 = new WebClient();
															string value6 = webClient13.DownloadString("https://chothuesimcode.com/api?act=expired&apik=" + _vararray[0] + "&id=" + smsru_id);
															if (debug)
															{
																Console.WriteLine(value6);
															}
															break;
														}
														case "otpsim_getotpnumber":
														{
															string value16 = "";
															Match match37 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match38 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match39 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match37.Success)
															{
																value16 = match37.Groups[1].Value;
															}
															else if (match38.Success)
															{
																value16 = match38.Groups[1].Value;
															}
															else if (match39.Success)
															{
																value16 = match39.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value16))
															{
																break;
															}
															DateTime now20 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient29 = new WebClient())
																{
																	string value17 = webClient29.DownloadString("http://otpsim.com/api/sessions/" + smsru_id + "?token=" + _vararray[0]);
																	if (debug)
																	{
																		Console.WriteLine(value17);
																	}
																	JToken jToken12 = JsonConvert.DeserializeObject<JToken>(value17);
																	if (jToken12["data"].ToString() != "null")
																	{
																		try
																		{
																			smsru_sms = jToken12["data"]["messages"][0]["otp"].ToString();
																			smsru_sms = string.Join("", smsru_sms.ToCharArray().Where(char.IsDigit));
																			if (!string.IsNullOrEmpty(smsru_sms))
																			{
																				cmdResult.sendtext = false;
																				if (!string.IsNullOrEmpty(var))
																				{
																					textvar textvar23 = new textvar();
																					textvar23.varname = var;
																					textvar23.varvalue = smsru_number;
																					textvars.Add(textvar23);
																				}
																				cmd.sendtext(smsru_sms);
																				DateTime now21 = DateTime.Now;
																				while (!cmdResult.sendtext)
																				{
																					if ((DateTime.Now - now21).Seconds >= 5)
																					{
																						return;
																					}
																					Thread.Sleep(500);
																				}
																				value17 = webClient29.DownloadString("http://otpsim.com/api/sessions/cancel?session=" + smsru_id + "&token=" + _vararray[0]);
																				if (debug)
																				{
																					Console.WriteLine(value17);
																				}
																				return;
																			}
																		}
																		catch
																		{
																		}
																	}
																}
																if ((DateTime.Now - now20).Seconds >= 20)
																{
																	break;
																}
																Thread.Sleep(5000);
															}
															using WebClient webClient30 = new WebClient();
															string value18 = webClient30.DownloadString("http://otpsim.com/api/sessions/cancel?session=" + smsru_id + "&token=" + _vararray[0]);
															if (debug)
															{
																Console.WriteLine(value18);
															}
															break;
														}
														case "simthue_getotpnumber":
														{
															string value9 = "";
															Match match19 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match20 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match21 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match19.Success)
															{
																value9 = match19.Groups[1].Value;
															}
															else if (match20.Success)
															{
																value9 = match20.Groups[1].Value;
															}
															else if (match21.Success)
															{
																value9 = match21.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value9))
															{
																break;
															}
															DateTime now8 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient16 = new WebClient())
																{
																	string text23 = webClient16.DownloadString("http://api.simthue.com/request/check?key=" + _vararray[0] + "&id=" + smsru_id);
																	if (debug)
																	{
																		Console.WriteLine(text23);
																	}
																	if (text23.IndexOf("\"success\":true") >= 0)
																	{
																		try
																		{
																			JToken jToken4 = JsonConvert.DeserializeObject<JToken>(text23);
																			if (jToken4["sms"].ToArray().Length != 0)
																			{
																				smsru_sms = jToken4["sms"][0].ToString();
																				smsru_sms = string.Join("", smsru_sms.ToCharArray().Where(char.IsDigit));
																				if (!string.IsNullOrEmpty(smsru_sms))
																				{
																					cmdResult.sendtext = false;
																					if (!string.IsNullOrEmpty(var))
																					{
																						textvar textvar10 = new textvar();
																						textvar10.varname = var;
																						textvar10.varvalue = smsru_number;
																						textvars.Add(textvar10);
																					}
																					cmd.sendtext(smsru_sms);
																					DateTime now9 = DateTime.Now;
																					while (!cmdResult.sendtext)
																					{
																						if ((DateTime.Now - now9).Seconds >= 5)
																						{
																							return;
																						}
																						Thread.Sleep(500);
																					}
																					text23 = webClient16.DownloadString("http://api.simthue.com/request/cancel?key=" + _vararray[0] + "&id=" + smsru_id);
																					text23 = webClient16.DownloadString("http://api.simthue.com/request/finish?key=" + _vararray[0] + "&id=" + smsru_id);
																					if (debug)
																					{
																						Console.WriteLine(text23);
																					}
																					return;
																				}
																			}
																		}
																		catch
																		{
																		}
																	}
																}
																if ((DateTime.Now - now8).Seconds >= 20)
																{
																	break;
																}
																Thread.Sleep(5000);
															}
															using WebClient webClient17 = new WebClient();
															string text24 = webClient17.DownloadString("http://api.simthue.com/request/cancel?key=" + _vararray[0] + "&id=" + smsru_id);
															text24 = webClient17.DownloadString("http://api.simthue.com/request/finish?key=" + _vararray[0] + "&id=" + smsru_id);
															if (debug)
															{
																Console.WriteLine(text24);
															}
															break;
														}
														case "rentcode_getotpnumber":
														{
															string value23 = "";
															Match match70 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match71 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match72 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match70.Success)
															{
																value23 = match70.Groups[1].Value;
															}
															else if (match71.Success)
															{
																value23 = match71.Groups[1].Value;
															}
															else if (match72.Success)
															{
																value23 = match72.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value23))
															{
																break;
															}
															DateTime now28 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient37 = new WebClient())
																{
																	string value24 = webClient37.DownloadString("https://api.rentcode.net/api/v2/order/" + smsru_id + "/check?apiKey=" + _vararray[0]);
																	if (debug)
																	{
																		Console.WriteLine(value24);
																	}
																	try
																	{
																		JToken jToken15 = JsonConvert.DeserializeObject<JToken>(value24);
																		if (jToken15["messages"].ToArray().Length != 0)
																		{
																			smsru_sms = jToken15["messages"][0].ToString();
																			smsru_sms = string.Join("", smsru_sms.ToCharArray().Where(char.IsDigit));
																			if (!string.IsNullOrEmpty(smsru_sms))
																			{
																				cmdResult.sendtext = false;
																				if (!string.IsNullOrEmpty(var))
																				{
																					textvar textvar27 = new textvar();
																					textvar27.varname = var;
																					textvar27.varvalue = smsru_number;
																					textvars.Add(textvar27);
																				}
																				cmd.sendtext(smsru_sms);
																				DateTime now29 = DateTime.Now;
																				while (!cmdResult.sendtext)
																				{
																					if ((DateTime.Now - now29).Seconds >= 5)
																					{
																						return;
																					}
																					Thread.Sleep(500);
																				}
																				value24 = webClient37.DownloadString("https://api.rentcode.net/api/v2/order/" + smsru_id + "/cancel?apiKey=" + _vararray[0]);
																				if (debug)
																				{
																					Console.WriteLine(value24);
																				}
																				return;
																			}
																		}
																	}
																	catch
																	{
																	}
																}
																if ((DateTime.Now - now28).Seconds >= 20)
																{
																	break;
																}
																Thread.Sleep(5000);
															}
															using WebClient webClient38 = new WebClient();
															string value25 = webClient38.DownloadString("https://api.rentcode.net/api/v2/order/" + smsru_id + "/cancel?apiKey=" + _vararray[0]);
															if (debug)
															{
																Console.WriteLine(value25);
															}
															break;
														}
														case "thuecode_getotpnumber":
														{
															string value19 = "";
															Match match40 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match41 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match42 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match40.Success)
															{
																value19 = match40.Groups[1].Value;
															}
															else if (match41.Success)
															{
																value19 = match41.Groups[1].Value;
															}
															else if (match42.Success)
															{
																value19 = match42.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value19))
															{
																break;
															}
															DateTime now22 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient31 = new WebClient())
																{
																	string text47 = webClient31.DownloadString("http://thuecode.vn:1337/request/check?token=" + _vararray[0] + "&request_id=" + smsru_id + "&index=0");
																	if (debug)
																	{
																		Console.WriteLine(text47);
																	}
																	if (text47.IndexOf("\"success\":true") >= 0)
																	{
																		try
																		{
																			JToken jToken13 = JsonConvert.DeserializeObject<JToken>(text47);
																			smsru_sms = jToken13["sms"].ToString();
																			smsru_sms = string.Join("", smsru_sms.ToCharArray().Where(char.IsDigit));
																			if (!string.IsNullOrEmpty(smsru_sms))
																			{
																				cmdResult.sendtext = false;
																				if (!string.IsNullOrEmpty(var))
																				{
																					textvar textvar24 = new textvar();
																					textvar24.varname = var;
																					textvar24.varvalue = smsru_number;
																					textvars.Add(textvar24);
																				}
																				cmd.sendtext(smsru_sms);
																				DateTime now23 = DateTime.Now;
																				while (!cmdResult.sendtext && (DateTime.Now - now23).Seconds < 5)
																				{
																					Thread.Sleep(500);
																				}
																				break;
																			}
																		}
																		catch
																		{
																		}
																	}
																}
																Thread.Sleep(5000);
															}
															break;
														}
														case "codeyahoo_getotpnumber":
														{
															string value14 = "";
															Match match28 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match29 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match30 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match28.Success)
															{
																value14 = match28.Groups[1].Value;
															}
															else if (match29.Success)
															{
																value14 = match29.Groups[1].Value;
															}
															else if (match30.Success)
															{
																value14 = match30.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value14))
															{
																break;
															}
															DateTime now14 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient25 = new WebClient())
																{
																	string text33 = webClient25.DownloadString("http://codeyahoo.xyz:1337/request/check?token=" + _vararray[0] + "&request_id=" + smsru_id + "&index=0");
																	if (debug)
																	{
																		Console.WriteLine(text33);
																	}
																	if (text33.IndexOf("\"success\":true") >= 0)
																	{
																		try
																		{
																			JToken jToken8 = JsonConvert.DeserializeObject<JToken>(text33);
																			smsru_sms = jToken8["sms"].ToString();
																			smsru_sms = string.Join("", smsru_sms.ToCharArray().Where(char.IsDigit));
																			if (!string.IsNullOrEmpty(smsru_sms))
																			{
																				cmdResult.sendtext = false;
																				if (!string.IsNullOrEmpty(var))
																				{
																					textvar textvar16 = new textvar();
																					textvar16.varname = var;
																					textvar16.varvalue = smsru_number;
																					textvars.Add(textvar16);
																				}
																				cmd.sendtext(smsru_sms);
																				DateTime now15 = DateTime.Now;
																				while (!cmdResult.sendtext && (DateTime.Now - now15).Seconds < 5)
																				{
																					Thread.Sleep(500);
																				}
																				break;
																			}
																		}
																		catch
																		{
																		}
																	}
																}
																Thread.Sleep(5000);
															}
															break;
														}
														case "cloudotp_getotpnumber":
														{
															string value2 = "";
															Match match7 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match8 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match9 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match7.Success)
															{
																value2 = match7.Groups[1].Value;
															}
															else if (match8.Success)
															{
																value2 = match8.Groups[1].Value;
															}
															else if (match9.Success)
															{
																value2 = match9.Groups[1].Value;
															}
															if (string.IsNullOrEmpty(value2))
															{
																break;
															}
															DateTime now3 = DateTime.Now;
															while (true)
															{
																using (WebClient webClient10 = new WebClient())
																{
																	string text17 = webClient10.DownloadString("https://api.cloudotp.me/sms?api_key=" + _vararray[0] + "&request_id=" + smsru_id);
																	if (debug)
																	{
																		Console.WriteLine(text17);
																	}
																	if (text17.IndexOf("Success") >= 0)
																	{
																		try
																		{
																			JToken jToken = JsonConvert.DeserializeObject<JToken>(text17);
																			smsru_sms = jToken["data"][0]["content"].ToString();
																			smsru_sms = string.Join("", smsru_sms.ToCharArray().Where(char.IsDigit));
																			if (!string.IsNullOrEmpty(smsru_sms))
																			{
																				cmdResult.sendtext = false;
																				if (!string.IsNullOrEmpty(var))
																				{
																					textvar textvar6 = new textvar();
																					textvar6.varname = var;
																					textvar6.varvalue = smsru_number;
																					textvars.Add(textvar6);
																				}
																				cmd.sendtext(smsru_sms);
																				DateTime now4 = DateTime.Now;
																				while (!cmdResult.sendtext)
																				{
																					if ((DateTime.Now - now4).Seconds >= 5)
																					{
																						return;
																					}
																					Thread.Sleep(500);
																				}
																				text17 = webClient10.DownloadString("https://api.cloudotp.me/cancel?api_key=" + _vararray[0] + "&request_id=" + smsru_id);
																				if (debug)
																				{
																					Console.WriteLine(text17);
																				}
																				return;
																			}
																		}
																		catch
																		{
																		}
																	}
																}
																if ((DateTime.Now - now3).Seconds >= 30)
																{
																	break;
																}
																Thread.Sleep(5000);
															}
															using WebClient webClient11 = new WebClient();
															string value3 = webClient11.DownloadString("https://api.cloudotp.me/cancel?api_key=" + _vararray[0] + "&request_id=" + smsru_id);
															if (debug)
															{
																Console.WriteLine(value3);
															}
															break;
														}
														case "logoutid":
															logoutiTunes();
															break;
														case "loginid":
														{
															Match match73 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															if (match73.Success)
															{
																string[] array10 = match73.Groups[1].Value.Split('|');
																if (array10.Length >= 2)
																{
																	loginiTunes(array10[0], array10[1]);
																}
															}
															break;
														}
														case "loginidfromfile":
														{
															string text52 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
															string text53 = "";
															Match match49 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match50 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match51 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match49.Success)
															{
																text53 = match49.Groups[1].Value;
															}
															else if (match50.Success)
															{
																text53 = match50.Groups[1].Value;
															}
															else if (match51.Success)
															{
																text53 = match51.Groups[1].Value;
															}
															if (File.Exists(text52 + "\\" + text53))
															{
																string[] array6 = File.ReadAllLines(text52 + "\\" + text53);
																Random random9 = new Random();
																int num5 = random9.Next(0, array6.Count());
																string text54 = array6[num5];
																if (!string.IsNullOrEmpty(var))
																{
																	textvar textvar25 = new textvar();
																	textvar25.varname = var;
																	textvar25.varvalue = text54;
																	textvars.Add(textvar25);
																}
																string[] array7 = text54.Split('|');
																if (array7.Length >= 2)
																{
																	loginiTunes(array7[0], array7[1]);
																}
															}
															break;
														}
														case "loginidfromfiledel":
														{
															string text34 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
															string text35 = "";
															Match match31 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
															Match match32 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
															Match match33 = new Regex("\\((.*?)\\)").Match(_eachscript);
															if (match31.Success)
															{
																text35 = match31.Groups[1].Value;
															}
															else if (match32.Success)
															{
																text35 = match32.Groups[1].Value;
															}
															else if (match33.Success)
															{
																text35 = match33.Groups[1].Value;
															}
															if (File.Exists(text34 + "\\" + text35))
															{
																string[] array4 = File.ReadAllLines(text34 + "\\" + text35);
																Random random6 = new Random();
																int num3 = random6.Next(0, array4.Count());
																string text36 = array4[num3];
																List<string> list4 = array4.ToList();
																list4.RemoveAt(num3);
																array4 = list4.ToArray();
																File.WriteAllLines(text34 + "\\" + text35, array4);
																if (!string.IsNullOrEmpty(var))
																{
																	textvar textvar17 = new textvar();
																	textvar17.varname = var;
																	textvar17.varvalue = text36;
																	textvars.Add(textvar17);
																}
																string[] array5 = text36.Split('|');
																if (array5.Length >= 2)
																{
																	loginiTunes(array5[0], array5[1]);
																}
															}
															break;
														}
														case "stepn_open":
														{
															using (WebClient webClient24 = new WebClient())
															{
																string contents4 = webClient24.DownloadString(serverhost1 + "stepn/lua/openapp.txt");
																string text32 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\openapp.lua";
																File.WriteAllText(text32, contents4);
																uploadScript(text32);
																File.Delete(text32);
															}
															runautotouch("openapp.lua");
															break;
														}
														case "stepn_signup":
														{
															using (WebClient webClient22 = new WebClient())
															{
																string contents3 = webClient22.DownloadString(serverhost1 + "stepn/lua/signup.txt");
																string text30 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\signup.lua";
																File.WriteAllText(text30, contents3);
																uploadScript(text30);
																File.Delete(text30);
															}
															runautotouch("signup.lua");
															break;
														}
														case "stepn_getmail":
														{
															textvars2 = new List<textvar>();
															string text26 = DateTime.Now.ToString("yyyyMMddHHmmssfffffff");
															string text27 = "";
															using (WebClient webClient19 = new WebClient())
															{
																ServicePointManager.Expect100Continue = true;
																ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
																string text28 = "https://dropmail.me/api/graphql/web-test-" + text26 + "3r57F?query=mutation%20%7BintroduceSession%20%7Bid%2C%20expiresAt%2C%20addresses%20%7Baddress%7D%7D%7D";
																Console.WriteLine(text28);
																string value10 = webClient19.DownloadString(text28);
																ApiDropmail apiDropmail = JsonConvert.DeserializeObject<ApiDropmail>(value10);
																if (apiDropmail.data.introduceSession.addresses.Count() <= 0)
																{
																	break;
																}
																text27 = apiDropmail.data.introduceSession.addresses[0].address;
															}
															if (text27.IndexOf("@") > 0)
															{
																var = "line_1secmail";
																textvar textvar12 = new textvar();
																textvar12.varname = var;
																textvar12.varvalue = text27;
																textvars2.Add(textvar12);
																var = "line_1secmail_id";
																textvar textvar13 = new textvar();
																textvar13.varname = var;
																textvar13.varvalue = text26;
																textvars2.Add(textvar13);
																cmd.SendFull(text27);
															}
															break;
														}
														case "stepn_getmail2":
														{
															textvars2 = new List<textvar>();
															string text22 = "";
															using (WebClient webClient15 = new WebClient())
															{
																ServicePointManager.Expect100Continue = true;
																ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
																string value7 = webClient15.DownloadString("https://www.1secmail.com/api/v1/?action=genRandomMailbox&count=1");
																List<string> list3 = JsonConvert.DeserializeObject<List<string>>(value7);
																text22 = list3[0];
																string value8 = "https://www.1secmail.com/api/v1/?action=getMessages&login=" + text22.Split('@')[0] + "&domain=" + text22.Split('@')[1];
																Console.WriteLine(value8);
															}
															if (text22.IndexOf("@") > 0)
															{
																var = "line_1secmail";
																textvar textvar9 = new textvar();
																textvar9.varname = var;
																textvar9.varvalue = text22;
																textvars2.Add(textvar9);
																cmd.SendFull(text22);
															}
															break;
														}
														case "stepn_getmailcode":
															tryGetMailCode();
															break;
														case "stepn_getmailcode2":
															tryGetMailCode2();
															break;
														case "stepn_getactivecode":
														{
															if (textvars2.Count == 0)
															{
																break;
															}
															string code_type = "";
															try
															{
																Match match13 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
																Match match14 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
																Match match15 = new Regex("\\((.*?)\\)").Match(_eachscript);
																if (match13.Success)
																{
																	code_type = match13.Groups[1].Value;
																}
																else if (match14.Success)
																{
																	code_type = match14.Groups[1].Value;
																}
																else if (match15.Success)
																{
																	code_type = match15.Groups[1].Value;
																}
															}
															catch
															{
															}
															tryStepnActiveCode(code_type);
															break;
														}
														case "stepn_setpassword":
														{
															if (textvars2.Count == 0)
															{
																break;
															}
															string text12 = "";
															try
															{
																Match match4 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
																Match match5 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
																Match match6 = new Regex("\\((.*?)\\)").Match(_eachscript);
																if (match4.Success)
																{
																	text12 = match4.Groups[1].Value;
																}
																else if (match5.Success)
																{
																	text12 = match5.Groups[1].Value;
																}
																else if (match6.Success)
																{
																	text12 = match6.Groups[1].Value;
																}
															}
															catch
															{
															}
															string text13 = "0";
															do
															{
																using (WebClient webClient6 = new WebClient())
																{
																	string contents2 = webClient6.DownloadString(serverhost1 + "stepn/lua/getpassword.txt");
																	string text14 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\getpassword.lua";
																	File.WriteAllText(text14, contents2);
																	uploadScript(text14);
																	File.Delete(text14);
																}
																textvar textvar5 = textvars2.LastOrDefault((textvar x) => x.varname == "line_1secmail");
																runautotouch("getpassword.lua");
																if (string.IsNullOrEmpty(text12))
																{
																	text12 = GeneratePassword(4, 5, 3) + "@";
																}
																using (WebClient webClient7 = new WebClient())
																{
																	string value = webClient7.DownloadString(serverhost1 + "stepn/update.php?mail=" + textvar5.varvalue.Trim() + "&pass=" + text12).Trim();
																	Console.WriteLine(value);
																}
																cmd.SendFull(text12);
																Thread.Sleep(5000);
																tryGetMailCode();
																Thread.Sleep(3000);
																using (WebClient webClient8 = new WebClient())
																{
																	string text15 = webClient8.DownloadString(serverhost1 + "stepn/lua/sendpassword.txt");
																	text15 = text15.Replace("[mail]", textvar5.varvalue.Trim());
																	string text16 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\sendpassword.lua";
																	File.WriteAllText(text16, text15);
																	uploadScript(text16);
																	File.Delete(text16);
																}
																runautotouch("sendpassword.lua");
																using WebClient webClient9 = new WebClient();
																text13 = webClient9.DownloadString(serverhost1 + "stepn/info.php?mail=" + textvar5.varvalue.Trim() + "&pass_check=1").Trim();
																Console.WriteLine(text13);
															}
															while (!(text13 == "1"));
															break;
														}
														case "stepn_link2fa":
														{
															if (textvars2.Count == 0)
															{
																break;
															}
															string text3 = "";
															string text4 = "0";
															do
															{
																textvar textvar4 = textvars2.LastOrDefault((textvar x) => x.varname == "line_1secmail");
																using (WebClient webClient = new WebClient())
																{
																	string text5 = webClient.DownloadString(serverhost1 + "stepn/lua/getlink2fa.txt");
																	text5 = text5.Replace("[mail]", textvar4.varvalue.Trim());
																	string text6 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\getlink2fa.lua";
																	File.WriteAllText(text6, text5);
																	uploadScript(text6);
																	File.Delete(text6);
																}
																runautotouch("getlink2fa.lua");
																tryGetMailCode();
																using (WebClient webClient2 = new WebClient())
																{
																	string contents = webClient2.DownloadString(serverhost1 + "stepn/lua/clickcode2fa.txt");
																	string text7 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\clickcode2fa.lua";
																	File.WriteAllText(text7, contents);
																	uploadScript(text7);
																	File.Delete(text7);
																}
																runautotouch("clickcode2fa.lua");
																using (WebClient webClient3 = new WebClient())
																{
																	text3 = webClient3.DownloadString(serverhost1 + "stepn/info.php?mail=" + textvar4.varvalue.Trim() + "&fa=1").Trim();
																	Console.WriteLine(text3);
																}
																try
																{
																	cmd.SendFull(ComputeTotp(text3));
																}
																catch
																{
																}
																using (WebClient webClient4 = new WebClient())
																{
																	string text8 = webClient4.DownloadString(serverhost1 + "stepn/lua/sendlink2fa.txt");
																	text8 = text8.Replace("[mail]", textvar4.varvalue.Trim());
																	string text9 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\sendlink2fa.lua";
																	File.WriteAllText(text9, text8);
																	uploadScript(text9);
																	File.Delete(text9);
																}
																runautotouch("sendlink2fa.lua");
																using WebClient webClient5 = new WebClient();
																text4 = webClient5.DownloadString(serverhost1 + "stepn/info.php?mail=" + textvar4.varvalue.Trim() + "&fa_check=1").Trim();
																Console.WriteLine(text4);
															}
															while (!(text4 == "1"));
															break;
														}
														case "respring":
															cmd.resping();
															Thread.Sleep(20000);
															cmd.sendtext("{HOME}");
															Thread.Sleep(1000);
															cmd.sendtext("{HOME}");
															break;
														}
														break;
													}
													goto case "senddata";
												case "senddata":
													if (listDataCSV.Count == 0)
													{
														AutoClosingMessageBox.Show("Chưa có dữ liệu randomData", Text, 3000);
														break;
													}
													try
													{
														string field4 = "";
														Match match74 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
														Match match75 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
														Match match76 = new Regex("\\((.*?)\\)").Match(_eachscript);
														if (match74.Success)
														{
															field4 = match74.Groups[1].Value;
														}
														else if (match75.Success)
														{
															field4 = match75.Groups[1].Value;
														}
														else if (match76.Success)
														{
															field4 = match76.Groups[1].Value;
														}
														if (!string.IsNullOrEmpty(field4))
														{
															string value26 = listDataCSV.FindAll((DataCSV x) => x.name == field4)[0].value;
															cmdResult.sendtext = false;
															if (!string.IsNullOrEmpty(var))
															{
																textvar textvar30 = new textvar();
																textvar30.varname = var;
																textvar30.varvalue = value26;
																textvars.Add(textvar30);
															}
															if (prefix.IndexOf("2") > 0)
															{
																cmd.SendFull(value26);
															}
															else
															{
																cmd.sendtext(value26);
															}
															DateTime now31 = DateTime.Now;
															while (!cmdResult.sendtext && (DateTime.Now - now31).Seconds < 5)
															{
																Thread.Sleep(500);
															}
														}
														break;
													}
													catch
													{
														break;
													}
												}
												break;
											}
											goto case "sendtext";
										case "sendtext":
											if (listDataCSV.Count == 0)
											{
												AutoClosingMessageBox.Show("Chưa có dữ liệu randomData", Text, 3000);
												break;
											}
											try
											{
												string field7 = "";
												Match match83 = new Regex("\\('(.*?)'\\)").Match(_eachscript);
												Match match84 = new Regex("\\(\"(.*?)\"\\)").Match(_eachscript);
												Match match85 = new Regex("\\((.*?)\\)").Match(_eachscript);
												if (match83.Success)
												{
													field7 = match83.Groups[1].Value;
												}
												else if (match84.Success)
												{
													field7 = match84.Groups[1].Value;
												}
												else if (match85.Success)
												{
													field7 = match85.Groups[1].Value;
												}
												if (debug)
												{
													Console.WriteLine("Send text" + field7);
												}
												if (!string.IsNullOrEmpty(field7))
												{
													string value29 = listDataCSV.FindAll((DataCSV x) => x.name == field7)[0].value;
													cmdResult.sendtext = false;
													if (!string.IsNullOrEmpty(var))
													{
														textvar textvar33 = new textvar();
														textvar33.varname = var;
														textvar33.varvalue = value29;
														textvars.Add(textvar33);
													}
													if (prefix.IndexOf("2") > 0)
													{
														cmd.SendFull(value29);
													}
													else
													{
														cmd.sendtext(value29);
													}
													DateTime now34 = DateTime.Now;
													while (!cmdResult.sendtext && (DateTime.Now - now34).Seconds < 5)
													{
														Thread.Sleep(500);
													}
												}
												break;
											}
											catch
											{
												break;
											}
										}
										break;
									}
									goto case "mailfromfile";
								case "mailfromfile":
								case "passfromfile":
								case "mailfromfile2":
								{
									string text80 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
									if (File.Exists(text80 + "\\" + _vararray[0]))
									{
										string[] array11 = File.ReadAllLines(text80 + "\\" + _vararray[0]);
										int num25 = 0;
										string varvalue5 = array11[num25];
										List<string> list17 = array11.ToList();
										list17.RemoveAt(num25);
										array11 = list17.ToArray();
										File.WriteAllLines(text80 + "\\" + _vararray[0], array11);
										if (!string.IsNullOrEmpty(var))
										{
											textvar textvar34 = new textvar();
											textvar34.varname = var;
											textvar34.varvalue = varvalue5;
											textvars.Add(textvar34);
										}
										if (prefix.IndexOf("2") > 0)
										{
											cmd.SendFull(varvalue5);
										}
										else
										{
											cmd.sendtext(varvalue5);
										}
										DateTime now35 = DateTime.Now;
										while (!cmdResult.sendtext && (DateTime.Now - now35).Seconds < 5)
										{
											Thread.Sleep(500);
										}
									}
									break;
								}
								}
								break;
							}
							goto case "randomfromfiledel2";
						case "randomfromfiledel2":
						{
							string text81 = AppDomain.CurrentDomain.BaseDirectory + "TextFile";
							if (File.Exists(text81 + "\\" + _vararray[0]))
							{
								string[] array12 = File.ReadAllLines(text81 + "\\" + _vararray[0]);
								Random random15 = new Random();
								int num26 = random15.Next(0, array12.Count());
								string varvalue6 = array12[num26];
								List<string> list18 = array12.ToList();
								list18.RemoveAt(num26);
								array12 = list18.ToArray();
								File.WriteAllLines(text81 + "\\" + _vararray[0], array12);
								if (!string.IsNullOrEmpty(var))
								{
									textvar textvar35 = new textvar();
									textvar35.varname = var;
									textvar35.varvalue = varvalue6;
									textvars.Add(textvar35);
								}
								if (prefix.IndexOf("2") > 0)
								{
									cmd.SendFull(varvalue6);
								}
								else
								{
									cmd.sendtext(varvalue6);
								}
								DateTime now36 = DateTime.Now;
								while (!cmdResult.sendtext && (DateTime.Now - now36).Seconds < 5)
								{
									Thread.Sleep(500);
								}
							}
							break;
						}
						}
						break;
					}
					goto case "randomfirstname";
				case "randomfirstname":
				{
					cmdResult.sendtext = false;
					Random random16 = new Random();
					string varvalue7 = RunData.getInstance().listfirstname.ElementAt(random16.Next(0, RunData.getInstance().listfirstname.Count));
					if (!string.IsNullOrEmpty(var))
					{
						textvar textvar36 = new textvar();
						textvar36.varname = var;
						textvar36.varvalue = varvalue7;
						textvars.Add(textvar36);
					}
					if (prefix.IndexOf("2") > 0)
					{
						cmd.SendFull(varvalue7);
					}
					else
					{
						cmd.sendtext(varvalue7);
					}
					DateTime now37 = DateTime.Now;
					while (!cmdResult.sendtext && (DateTime.Now - now37).Seconds < 5)
					{
						Thread.Sleep(500);
					}
					break;
				}
				}
				break;
			}
			goto case "sendvar";
		case "sendvar":
		{
			textvar textvar37 = textvars.LastOrDefault((textvar x) => x.varname == _vararray[0]);
			if (textvar37 != null)
			{
				string varvalue8 = textvar37.varvalue;
				cmdResult.sendtext = false;
				if (prefix.IndexOf("2") > 0)
				{
					cmd.SendFull(varvalue8);
				}
				else
				{
					cmd.sendtext(varvalue8);
				}
				DateTime now41 = DateTime.Now;
				while (!cmdResult.sendtext && (DateTime.Now - now41).Seconds < 5)
				{
					Thread.Sleep(500);
				}
			}
			break;
		}
		}
	}

	private void uploadScript(string file_lua)
	{
		string username = "root";
		string password = "alpine";
		string directory = "/private/var/mobile/Library/AutoTouch/Scripts";
		using SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password);
		try
		{
			sftpClient.Connect();
			upfile(sftpClient, file_lua, directory, showpercent: false);
			sftpClient.Disconnect();
		}
		catch
		{
		}
	}

	public static string GeneratePassword(int lowercase, int uppercase, int numerics)
	{
		string text = "abcdefghijklmnopqrstuvwxyz";
		string text2 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
		string text3 = "0123456789";
		Random random = new Random();
		string text4 = "!";
		for (int i = 1; i <= lowercase; i++)
		{
			text4 = text4.Insert(random.Next(text4.Length), text[random.Next(text.Length - 1)].ToString());
		}
		for (int j = 1; j <= uppercase; j++)
		{
			text4 = text4.Insert(random.Next(text4.Length), text2[random.Next(text2.Length - 1)].ToString());
		}
		for (int k = 1; k <= numerics; k++)
		{
			text4 = text4.Insert(random.Next(text4.Length), text3[random.Next(text3.Length - 1)].ToString());
		}
		return text4.Replace("!", string.Empty);
	}

	private void tryGetMailCode()
	{
		using (WebClient webClient = new WebClient())
		{
			string contents = webClient.DownloadString(serverhost1 + "stepn/lua/getmailcode.txt");
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\getmailcode.lua";
			File.WriteAllText(text, contents);
			uploadScript(text);
			File.Delete(text);
		}
		textvar textvar2 = textvars2.LastOrDefault((textvar x) => x.varname == "line_1secmail_id");
		if (textvar2 == null)
		{
			return;
		}
		try
		{
			string value = "";
			int num = 0;
			textvar textvar3 = textvars2.LastOrDefault((textvar x) => x.varname == "line_1secmail_count");
			if (textvar3 == null)
			{
				textvar textvar4 = new textvar();
				textvar4.varname = "line_1secmail_count";
				textvar4.varvalue = "0";
				textvars2.Add(textvar4);
			}
			else
			{
				num = int.Parse(textvar3.varvalue);
			}
			int num2 = 0;
			using (WebClient webClient2 = new WebClient())
			{
				while (num2 <= 3)
				{
					num2++;
					runautotouch("getmailcode.lua");
					ServicePointManager.Expect100Continue = true;
					ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
					string text2 = "https://dropmail.me/api/graphql/web-test-" + textvar2.varvalue + "3r57F?query=query%20mailWithHtml(%24sanitizerConfig%3A%20HtmlSanitizerConfig)%20%7B%20sessions%20%7B%20mails%20%7B%20fromAddr%20headerSubject%20text%20sanitizedHtml(sanitizerConfig%3A%20%24sanitizerConfig)%20%7D%20%7D%20%7D&variables=%7B%22sanitizerConfig%22%3A%7B%22imgData%22%3A%22keep%22%2C%22imgCid%22%3A%22proxy%22%2C%22imgHttp%22%3A%22keep%22%7D%7D";
					Console.WriteLine(text2);
					string text3 = webClient2.DownloadString(text2);
					Console.WriteLine(text3);
					if (text3.IndexOf("Your STEPN verification code is:") >= 0)
					{
						string[] array = text3.Split(new string[1] { "Your STEPN verification code is:" }, StringSplitOptions.None);
						if (array.Length > 1)
						{
							string[] array2 = array[1].Split(new string[1] { "." }, StringSplitOptions.None);
							value = array2[0].Trim();
							break;
						}
					}
					Thread.Sleep(5000);
				}
			}
			if (!string.IsNullOrEmpty(value))
			{
				cmd.SendFull(value);
			}
		}
		catch
		{
		}
	}

	private void tryGetMailCode2()
	{
		using (WebClient webClient = new WebClient())
		{
			string contents = webClient.DownloadString(serverhost1 + "stepn/lua/getmailcode.txt");
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\getmailcode.lua";
			File.WriteAllText(text, contents);
			uploadScript(text);
			File.Delete(text);
		}
		textvar textvar2 = textvars2.LastOrDefault((textvar x) => x.varname == "line_1secmail");
		if (textvar2 == null)
		{
			return;
		}
		try
		{
			string text2 = textvar2.varvalue.Split('@')[0];
			string text3 = textvar2.varvalue.Split('@')[1];
			string value = "";
			int num = 0;
			textvar textvar3 = textvars2.LastOrDefault((textvar x) => x.varname == "line_1secmail_count");
			if (textvar3 == null)
			{
				textvar textvar4 = new textvar();
				textvar4.varname = "line_1secmail_count";
				textvar4.varvalue = "0";
				textvars2.Add(textvar4);
			}
			else
			{
				num = int.Parse(textvar3.varvalue);
			}
			int num2 = 0;
			using (WebClient webClient2 = new WebClient())
			{
				while (num2 <= 3)
				{
					num2++;
					runautotouch("getmailcode.lua");
					ServicePointManager.Expect100Continue = true;
					ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
					string value2 = webClient2.DownloadString("https://www.1secmail.com/api/v1/?action=getMessages&login=" + text2 + "&domain=" + text3);
					Console.WriteLine(value2);
					List<Api1SecMail> list = JsonConvert.DeserializeObject<List<Api1SecMail>>(value2);
					if (list.FindAll((Api1SecMail x) => x.subject.IndexOf("verification code") >= 0).Count > num)
					{
						Api1SecMail api1SecMail = list.FindAll((Api1SecMail x) => x.subject.IndexOf("verification code") >= 0)[0];
						string text4 = "https://www.1secmail.com/api/v1/?action=readMessage&login=" + text2 + "&domain=" + text3 + "&id=" + api1SecMail.id;
						Console.WriteLine(text4);
						value2 = webClient2.DownloadString(text4);
						Console.WriteLine(value2);
						Api1SecMailReadMessage api1SecMailReadMessage = JsonConvert.DeserializeObject<Api1SecMailReadMessage>(value2);
						value = string.Join("", api1SecMailReadMessage.textBody.ToCharArray().Where(char.IsDigit));
						textvar3 = textvars2.LastOrDefault((textvar x) => x.varname == "line_1secmail_count");
						textvar3.varvalue = (num + 1).ToString();
						break;
					}
					Thread.Sleep(5000);
				}
			}
			if (!string.IsNullOrEmpty(value))
			{
				cmd.SendFull(value);
			}
		}
		catch
		{
		}
	}

	private void tryStepnActiveCode(string code_type = "")
	{
		using (WebClient webClient = new WebClient())
		{
			string contents = webClient.DownloadString(serverhost1 + "stepn/lua/getactivecode.txt");
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\getactivecode.lua";
			File.WriteAllText(text, contents);
			uploadScript(text);
			File.Delete(text);
		}
		int num = 0;
		while (num <= 5)
		{
			try
			{
				textvar textvar2 = textvars2.LastOrDefault((textvar x) => x.varname == "line_1secmail");
				if (textvar2 == null)
				{
					return;
				}
				string text2 = "";
				runautotouch("getactivecode.lua");
				using (WebClient webClient2 = new WebClient())
				{
					string text3 = "/stepn/getcode.php";
					if (!string.IsNullOrEmpty(code_type))
					{
						text3 = text3 + "?file=" + code_type;
					}
					text2 = webClient2.DownloadString(text3).Trim();
				}
				if (!string.IsNullOrEmpty(text2))
				{
					cmd.SendFull(text2);
				}
				using (WebClient webClient3 = new WebClient())
				{
					string text4 = webClient3.DownloadString(serverhost1 + "stepn/lua/sendactivecode.txt");
					text4 = text4.Replace("[mail]", textvar2.varvalue.Trim());
					text4 = text4.Replace("[pass]", "XXXXX");
					text4 = text4.Replace("[code]", text2.Trim());
					text4 = (string.IsNullOrEmpty(code_type) ? text4.Replace("[user]", "hplead") : text4.Replace("[user]", code_type.Trim()));
					string text5 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\sendactivecode.lua";
					File.WriteAllText(text5, text4);
					uploadScript(text5);
					File.Delete(text5);
				}
				runautotouch("sendactivecode.lua");
				using (WebClient webClient4 = new WebClient())
				{
					text2 = webClient4.DownloadString(serverhost1 + "stepn/info.php?mail=" + textvar2.varvalue.Trim()).Trim();
					Console.WriteLine(text2);
					if (text2 != "0")
					{
						return;
					}
				}
				num++;
			}
			catch
			{
			}
		}
		textvars2 = new List<textvar>();
	}

	private void txtGetData_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control && e.KeyCode != Keys.D1)
		{
		}
	}

	private void runautotouch(string filelua)
	{
		using WebClient webClient = new WebClient();
		try
		{
			string text = webClient.DownloadString("http://" + DeviceIpControl.Text + ":8080/control/start_playing?path=/" + filelua);
			if (text.IndexOf("success") >= 0)
			{
				Thread.Sleep(1000);
				while (true)
				{
					text = webClient.DownloadString("http://" + DeviceIpControl.Text + ":8080/runningScripts");
					if (text == "[]")
					{
						break;
					}
					Thread.Sleep(3000);
				}
			}
			else
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Lỗi chạy lua: " + filelua;
				});
				Thread.Sleep(5000);
			}
		}
		catch
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Lỗi run lua";
			});
			Thread.Sleep(5000);
		}
	}

	private void logoutiTunes()
	{
		SocketManager socketManager = new SocketManager(DeviceIpControl.Text, 1701);
		if (!socketManager.connectToDevice(DeviceIpControl.Text, 1701))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Login Fail";
			});
			return;
		}
		socketManager.SendCMDWithResuts(Command.KILL_SETTINGS);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Logout iTunes";
		});
		socketManager.SendCMDWithResuts(Command.LOGOUT_ITUNE);
		socketManager.disconnectToDevice();
	}

	private void changeproxy_script(string proxy = "")
	{
		string ipsocks = "";
		int port = 0;
		string autoleadver = "";
		List<string> listproxy = new List<string>();
		label23.Invoke((MethodInvoker)delegate
		{
			autoleadver = l_autover.Text;
			label23.Text = "";
			ipsocks = ipAddressControl1.Text;
			port = (int)numericPort.Value;
			listproxy = txtScriptProxy.Lines.ToList();
		});
		if (listproxy.Count() == 0)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Change proxy fail. Pls check Proxy list!";
			});
			return;
		}
		if (proxy == "")
		{
			listproxy.Remove(ipsocks + ":" + port);
			string text = listproxy.OrderBy((string s) => Guid.NewGuid()).First();
			ipsocks = text.Split(':')[0];
			port = int.Parse(text.Split(':')[1]);
		}
		else if (proxy.IndexOf(":") > 0)
		{
			ipsocks = proxy.Split(':')[0];
			port = int.Parse(proxy.Split(':')[1]);
		}
		else
		{
			try
			{
				int index = int.Parse(proxy) - 1;
				ipsocks = listproxy[index].Split(':')[0];
				port = int.Parse(listproxy[index].Split(':')[1]);
			}
			catch
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Change proxy fail. Pls check Proxy list!";
				});
				return;
			}
		}
		label23.Invoke((MethodInvoker)delegate
		{
			ipAddressControl1.Text = ipsocks;
			numericPort.Value = port;
		});
		cmdResult.changeport = false;
		combProxytool.Invoke((MethodInvoker)delegate
		{
			tempproxytool = combProxytool.Text;
		});
		if (tempproxytool != "Direct")
		{
			if (autoleadver.IndexOf("HpLead:3") >= 0)
			{
				if (tempproxytool == "Microleaves" || tempproxytool == "Proxy SOCKS" || tempproxytool == "Proxy SOCKS 2" || tempproxytool == "Proxy HTTPS" || tempproxytool == "Custom" || tempproxytool == "Tinsoftsv")
				{
					cmd.setProxy(ipsocks, port, isSOCK5: false);
				}
				else
				{
					cmd.setProxy(ipsocks, port, isSOCK5: true);
				}
			}
			else
			{
				cmd.setProxy(ipsocks, port);
			}
			Thread.Sleep(2000);
		}
		DateTime now = DateTime.Now;
		while (!cmdResult.changeport)
		{
			Thread.Sleep(1000);
			if ((DateTime.Now - now).TotalSeconds > 20.0)
			{
				label23.Invoke((MethodInvoker)delegate
				{
					label23.Text = "Set proxy fail";
				});
				threadsetsock();
				return;
			}
		}
		btProxyApply.Invoke((MethodInvoker)delegate
		{
			btProxyApply.Text = "Disable Proxy";
			btProxyApply.BackColor = Color.Red;
		});
		label23.Invoke((MethodInvoker)delegate
		{
			label23.Text = "Set proxy done";
		});
	}

	private void loginiTunes(string id, string pw)
	{
		SocketManager socketManager = new SocketManager(DeviceIpControl.Text, 1701);
		if (!socketManager.connectToDevice(DeviceIpControl.Text, 1701))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Login Fail";
			});
			return;
		}
		Thread.Sleep(1000);
		socketManager.SendCMDWithResuts(Command.KILL_SETTINGS);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Logout iTunes";
		});
		socketManager.SendCMDWithResuts(Command.LOGOUT_ITUNE);
		Thread.Sleep(2000);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Openning settings";
		});
		openAppbyid("com.apple.Preferences");
		Thread.Sleep(2000);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Go apple id page";
		});
		socketManager.SendCMDWithResuts("handleSettings|go_appleid");
		Thread.Sleep(2000);
		excuteEachScript("touch(40,40)");
		Thread.Sleep(2000);
		socketManager.SendCMDWithResuts("handleSettings|go_appleid");
		Thread.Sleep(3000);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Show login itunes popup";
		});
		socketManager.SendCMDWithResuts("handleSettings|show_login");
		Thread.Sleep(3000);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Login iTunes";
		});
		socketManager.SendCMDWithResuts("handleSettings|login|" + id + "|" + pw);
		Thread.Sleep(2000);
		DateTime now = DateTime.Now;
		while ((DateTime.Now - now).TotalSeconds < 120.0)
		{
			if (socketManager.SendCMDWithResuts(Command.GET_ITUNES) == "1")
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Changed";
				});
				socketManager.disconnectToDevice();
				excuteEachScript("send('{HOME}')");
				return;
			}
			Thread.Sleep(1000);
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Timeout";
		});
		socketManager.disconnectToDevice();
		excuteEachScript("send('{HOME}')");
	}

	private void openAppbyid(string id)
	{
		cmdResult.openApp = 0;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Opening Aplication...";
		});
		DateTime now = DateTime.Now;
		int num = 60;
		while (cmdResult.openApp != 1)
		{
			cmd.openApp(id);
			Thread.Sleep(1000);
			if (!((DateTime.Now - now).TotalSeconds <= (double)num))
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Open app timeouted";
				});
			}
		}
		Thread.Sleep(1000);
		if (cmdResult.openApp != 1)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Open app unknown error";
			});
		}
	}

	private void expandScriptBtn_click(object sender, EventArgs e)
	{
		if (expandScriptBtn.Text != "Mở rộng")
		{
			txtScriptSupport.Location = new Point(6, 218);
			txtScriptSupport.Size = new Size(254, 123);
			expandScriptBtn.Text = "Mở rộng";
		}
		else
		{
			txtScriptSupport.Location = new Point(6, 6);
			txtScriptSupport.Size = new Size(254, 335);
			expandScriptBtn.Text = "Thu nhỏ";
		}
	}

	private bool fakeIP(string url = "")
	{
		NetworkHelper.currentFakeIP = "";
		NetworkHelper.currentCountry = "";
		string tempcountry = "";
		combProxytool.Invoke((MethodInvoker)delegate
		{
			tempproxytool = combProxytool.Text;
			tempcountry = combCountry.Text;
		});
		bool flag = false;
		if (tempproxytool == "SSH")
		{
			flag = SSHFakeIP();
		}
		else if (tempproxytool == "Vip72")
		{
			flag = Vip72FakeIp();
		}
		else if (tempproxytool == "SSHServer")
		{
			flag = SSHServerFakeIp2();
		}
		else if (tempproxytool == "SSHServerNew")
		{
			flag = SSHServerFakeIpNew("sshserver2");
		}
		else if (tempproxytool == "SSHServer1")
		{
			flag = SSHServerFakeIpOther(1);
		}
		else if (tempproxytool == "SSHServer2")
		{
			flag = SSHServerFakeIpOther(2);
		}
		else if (tempproxytool == "SSHServer3")
		{
			flag = SSHServerFakeIpOther(3);
		}
		else if (tempproxytool == "SSHServer4")
		{
			flag = SSHServerFakeIpOther(4);
		}
		else if (tempproxytool == "SSHServerKhuong")
		{
			flag = SSHServerFakeIpOther(5);
		}
		else if (tempproxytool == "SSHServerTMMO")
		{
			flag = SSHServerFakeIpOther(6);
		}
		else if (tempproxytool == "Luminati")
		{
			flag = LuminatiFakeIp();
		}
		else if (tempproxytool == "Microleaves")
		{
			flag = MicroleavesFakeIp();
		}
		else if (tempproxytool == "Proxy SOCKS")
		{
			flag = proxySockChange();
		}
		else if (tempproxytool == "Proxy SOCKS 2")
		{
			flag = proxySockChange(2);
		}
		else if (tempproxytool == "Proxy HTTPS")
		{
			flag = proxyHttpsChange();
		}
		else if (tempproxytool == "Shadowrocket")
		{
			flag = proxyShadowrocketChange();
		}
		else if (tempproxytool == "Tinsoftsv")
		{
			flag = proxyTinsoftsvChange();
		}
		else if (tempproxytool == "Custom")
		{
			flag = CustomIPChange();
		}
		else if (tempproxytool == "Direct")
		{
			if (NetworkHelper.currentFakeIP == "")
			{
				if (string.IsNullOrEmpty(tempcountry))
				{
					NetworkHelper.currentFakeIP = NetworkHelper.getIPData("").query;
					NetworkHelper.currentCountry = "VN";
				}
				else
				{
					NetworkHelper.currentFakeIP = randomIPByGeo(tempcountry);
					NetworkHelper.currentCountry = tempcountry;
				}
			}
			flag = true;
		}
		sshcommand.RefreshTrayArea();
		if (!flag)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Fake ip failed";
			});
			return flag;
		}
		new Thread((ThreadStart)delegate
		{
			viewCurrentFakeIP();
		}).Start();
		return flag;
	}

	private string randomIPByGeo(string country)
	{
		string result = "";
		try
		{
			using WebClient webClient = new WebClient();
			result = webClient.DownloadString(sshserver2 + "directfakeip.php?country=" + country);
		}
		catch
		{
		}
		return result;
	}

	private void viewCurrentFakeIP()
	{
		try
		{
			if (!string.IsNullOrEmpty(NetworkHelper.currentFakeIP) && !string.IsNullOrEmpty(NetworkHelper.currentCountry))
			{
				label36.Invoke((MethodInvoker)delegate
				{
					label36.Text = "Fake IP: " + NetworkHelper.currentFakeIP + " [" + NetworkHelper.currentCountry + "]";
				});
				return;
			}
			NetworkHelper.currentCountry = GetCountryByIP(NetworkHelper.currentFakeIP);
			label36.Invoke((MethodInvoker)delegate
			{
				label36.Text = "Fake IP: " + NetworkHelper.currentFakeIP + " [" + NetworkHelper.currentCountry + "]";
			});
		}
		catch
		{
		}
	}

	private string checkCurrentFakeIP()
	{
		string newip = NetworkHelper.currentFakeIP;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Check ip in Appstore";
		});
		while (true)
		{
			try
			{
				int port = 0;
				string ipsock = "";
				ipAddressControl1.Invoke((MethodInvoker)delegate
				{
					port = (int)numericPort.Value;
					ipsock = ipAddressControl1.Text;
				});
				string text = "";
				Process process = new Process();
				process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "--proxy 127.0.0.1:" + port + " \"http://ip-api.com/json\"";
				process.Start();
				text = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				try
				{
					JObject jObject = JObject.Parse(text);
					if (text.IndexOf("countryCode") >= 0)
					{
						newip = jObject["query"].ToString();
					}
					else
					{
						newip = jObject["ip"].ToString();
					}
					if (NetworkHelper.validateIP(newip))
					{
						string newcountry = "";
						if (text.IndexOf("countryCode") >= 0)
						{
							newcountry = jObject["countryCode"].ToString();
						}
						else
						{
							newcountry = jObject["cc"].ToString();
						}
						label36.Invoke((MethodInvoker)delegate
						{
							label36.Text = "Fake IP: " + newip + " [" + newcountry + "]";
						});
						break;
					}
				}
				catch
				{
				}
				Thread.Sleep(2000);
				continue;
			}
			catch
			{
				continue;
			}
		}
		return newip;
	}

	private bool proxyHttpsChange()
	{
		List<string> proxies = new List<string>();
		bool checkdel = false;
		txtSockProxy.Invoke((MethodInvoker)delegate
		{
			proxies = txtSockProxy.Lines.ToList();
			proxies = proxies.Where((string s) => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
			checkdel = cbAutoDelProxy.Checked;
		});
		string currentFakeIP = NetworkHelper.currentFakeIP;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Đợi lượt change IP mới";
		});
		while (true)
		{
			Random random = new Random();
			if (proxies.Count > 0)
			{
				try
				{
					int index = random.Next(0, proxies.Count);
					string proxy = proxies[index];
					if (proxy.Split(':').Count() > 1)
					{
						ipAddressControl1.Invoke((MethodInvoker)delegate
						{
							string text4 = proxy.Split(':')[0];
							ipAddressControl1.Text = text4;
							numericPort.Value = int.Parse(proxy.Split(':')[1]);
						});
					}
					if (checkdel)
					{
						proxies.RemoveAt(index);
						txtSockProxy.Invoke((MethodInvoker)delegate
						{
							txtSockProxy.Lines = proxies.ToArray();
						});
					}
				}
				catch
				{
				}
			}
			try
			{
				int port = 0;
				string ipsock = "";
				ipAddressControl1.Invoke((MethodInvoker)delegate
				{
					port = (int)numericPort.Value;
					ipsock = ipAddressControl1.Text;
				});
				string text = "";
				Process process = new Process();
				process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "--proxy 127.0.0.1:" + port + " \"http://ip-api.com/json\"";
				process.Start();
				text = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				JObject jObject = JObject.Parse(text);
				string text2 = "";
				text2 = ((text.IndexOf("countryCode") < 0) ? jObject["ip"].ToString() : jObject["query"].ToString());
				NetworkHelper.currentFakeIP = text2;
				if (text.IndexOf("countryCode") >= 0)
				{
					NetworkHelper.currentCountry = jObject["countryCode"].ToString();
				}
				else
				{
					NetworkHelper.currentCountry = jObject["cc"].ToString();
				}
				Thread.Sleep(1000);
				if (btProxyApply.BackColor == Color.Aqua)
				{
					button23_Click2(null, null);
				}
				Thread.Sleep(1000);
				return true;
			}
			catch
			{
				try
				{
					int port2 = 0;
					string ipsock2 = "";
					ipAddressControl1.Invoke((MethodInvoker)delegate
					{
						port2 = (int)numericPort.Value;
						ipsock2 = ipAddressControl1.Text;
					});
					Process process2 = new Process();
					process2.StartInfo.UseShellExecute = false;
					process2.StartInfo.RedirectStandardOutput = true;
					process2.StartInfo.CreateNoWindow = true;
					process2.StartInfo.FileName = "curl.exe";
					process2.StartInfo.Arguments = "--proxy " + ipsock2 + ":" + port2 + " \"http://ipv6bot.whatismyipaddress.com\"";
					process2.Start();
					string text3 = process2.StandardOutput.ReadToEnd();
					process2.WaitForExit();
					if (debug)
					{
						Console.WriteLine(text3);
					}
					try
					{
						NetworkHelper.currentFakeIP = text3;
						process2.StartInfo.Arguments = " \"http://ip-api.com/json/" + text3 + "\"";
						process2.Start();
						text3 = process2.StandardOutput.ReadToEnd();
						process2.WaitForExit();
						JObject jObject2 = JObject.Parse(text3);
						string currentFakeIP2 = jObject2["query"].ToString();
						NetworkHelper.currentFakeIP = currentFakeIP2;
						NetworkHelper.currentCountry = jObject2["countryCode"].ToString();
						Thread.Sleep(1000);
						if (btProxyApply.BackColor == Color.Aqua)
						{
							button23_Click2(null, null);
						}
						Thread.Sleep(1000);
						return true;
					}
					catch
					{
						NetworkHelper.currentFakeIP = "";
						NetworkHelper.currentCountry = "";
					}
				}
				catch
				{
				}
			}
			Thread.Sleep(2000);
		}
	}

	private static bool IsValidJson(string Input)
	{
		Input = Input.Trim();
		if ((Input.StartsWith("{") && Input.EndsWith("}")) || (Input.StartsWith("[") && Input.EndsWith("]")))
		{
			return true;
		}
		return false;
	}

	private bool proxyShadowrocketChange()
	{
		List<string> proxies = new List<string>();
		bool checkdel = false;
		txtSockProxy.Invoke((MethodInvoker)delegate
		{
			proxies = txtSockProxy.Lines.ToList();
			proxies = proxies.Where((string s) => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
			checkdel = cbAutoDelProxy.Checked;
		});
		Random random = new Random();
		string oldip = NetworkHelper.currentFakeIP;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Đợi lượt change IP mới";
		});
		while (proxies.Count > 0)
		{
			try
			{
				int index = random.Next(0, proxies.Count);
				string proxy = proxies[index];
				if (proxy.Split(':').Count() > 1)
				{
					ipAddressControl1.Invoke((MethodInvoker)delegate
					{
						string text5 = proxy.Split(':')[0];
						ipAddressControl1.Text = text5;
						numericPort.Value = int.Parse(proxy.Split(':')[1]);
					});
				}
				if (checkdel)
				{
					proxies.RemoveAt(index);
					txtSockProxy.Invoke((MethodInvoker)delegate
					{
						txtSockProxy.Lines = proxies.ToArray();
					});
				}
			}
			catch
			{
			}
			if (debug)
			{
				Console.WriteLine("check ip");
			}
			try
			{
				int port = 0;
				string ipsock = "";
				ipAddressControl1.Invoke((MethodInvoker)delegate
				{
					port = (int)numericPort.Value;
					ipsock = ipAddressControl1.Text;
				});
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Checking proxy " + ipsock + ":" + port;
				});
				string text = "";
				Process process = new Process();
				process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "--socks5-hostname " + ipsock + ":" + port + " \"http://ip-api.com/json\"";
				process.Start();
				text = process.StandardOutput.ReadToEnd();
				if (debug)
				{
					Console.WriteLine(text);
				}
				process.WaitForExit();
				if (!IsValidJson(text))
				{
					if (debug)
					{
						Console.WriteLine("InvalidJson");
					}
					continue;
				}
				try
				{
					JObject jObject = JObject.Parse(text);
					string text2 = "";
					text2 = ((text.IndexOf("countryCode") < 0) ? jObject["ip"].ToString() : jObject["query"].ToString());
					NetworkHelper.currentFakeIP = text2;
					if (text.IndexOf("countryCode") >= 0)
					{
						NetworkHelper.currentCountry = jObject["countryCode"].ToString();
					}
					else
					{
						NetworkHelper.currentCountry = jObject["cc"].ToString();
					}
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Old IP: " + (string.IsNullOrEmpty(oldip) ? "null" : oldip) + " - New IP: " + NetworkHelper.currentFakeIP + " [" + NetworkHelper.currentCountry + "]";
					});
					try
					{
						string path = AppDomain.CurrentDomain.BaseDirectory + "\\SCRIPT\\shadowrocket.txt";
						if (File.Exists(path))
						{
							label23.Invoke((MethodInvoker)delegate
							{
								label23.Text = "Config Shadowrocket";
							});
							string text3 = File.ReadAllText(path);
							text3 = text3.Replace("<inputHost>", "inputStr(\"" + ipsock + "\")").Replace("<inputPort>", "inputIntQ(\"" + port + "\")");
							string text4 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\shadowrocket.lua";
							string file = AppDomain.CurrentDomain.BaseDirectory + "\\SCRIPT\\offshadowrocket.lua";
							File.WriteAllText(text4, text3);
							string username = "root";
							string password = "alpine";
							string directory = "/private/var/mobile/Library/AutoTouch/Scripts";
							using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
							{
								try
								{
									sftpClient.Connect();
									upfile(sftpClient, text4, directory, showpercent: false);
									upfile(sftpClient, file, directory, showpercent: false);
									sftpClient.Disconnect();
								}
								catch
								{
									lbFakeDevice.Invoke((MethodInvoker)delegate
									{
										label23.Invoke((MethodInvoker)delegate
										{
											label23.Text = "Error Shadowrocket";
										});
									});
									goto end_IL_03d1;
								}
							}
							string script = "runlua('shadowrocket.lua')";
							excuteScript(script);
							label23.Invoke((MethodInvoker)delegate
							{
								label23.Text = "Shadowrocket OK";
							});
							goto IL_065d;
						}
						label23.Invoke((MethodInvoker)delegate
						{
							label23.Text = "Error Shadowrocket";
						});
						return false;
						end_IL_03d1:;
					}
					catch
					{
						label23.Invoke((MethodInvoker)delegate
						{
							label23.Text = "Error Shadowrocket";
						});
						return false;
					}
					goto end_IL_02f0;
					IL_065d:
					return true;
					end_IL_02f0:;
				}
				catch
				{
				}
			}
			catch
			{
			}
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Hết Proxy!";
		});
		return false;
	}

	private bool isIP(string myIpString)
	{
		IPAddress address = null;
		return IPAddress.TryParse(myIpString, out address);
	}

	private bool proxySockChange(int list = 1)
	{
		List<string> proxies = new List<string>();
		bool checkdel = false;
		bool checkadvance = false;
		double addmin = 0.0;
		bool checkstart = false;
		int port = 0;
		string ipsock = "";
		string s_user = "";
		string s_pass = "";
		string cur_host = "";
		string cur_port = "";
		bool changeTT = false;
		txtSockProxy.Invoke((MethodInvoker)delegate
		{
			if (list == 1)
			{
				proxies = txtSockProxy.Lines.ToList();
			}
			else if (list == 2)
			{
				proxies = txtSockProxy2.Lines.ToList();
			}
			else
			{
				proxies = txtSockProxy.Lines.ToList();
			}
			proxies = proxies.Where((string s) => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
			checkdel = cbAutoDelProxy.Checked;
			checkadvance = cbAdvancedMicro.Checked;
			addmin = (double)numAddminMicro.Value;
			checkstart = btStart.Text.ToLower() == "stop";
			cur_host = ipAddressControl1.Text;
			cur_port = numericPort.Value.ToString();
			changeTT = cbProxyChangeTT.Checked;
		});
		Random random = new Random();
		string oldip = NetworkHelper.currentFakeIP;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Đợi lượt change IP mới";
		});
		while (proxies.Count > 0)
		{
			try
			{
				int index = random.Next(0, proxies.Count);
				if (changeTT)
				{
					try
					{
						int num = proxies.FindIndex((string p) => p.IndexOf(cur_host + ":" + cur_port) >= 0);
						index = ((num < proxies.Count - 1) ? (num + 1) : 0);
					}
					catch
					{
					}
				}
				string proxy = proxies[index];
				if (proxy.Split(':').Count() > 1)
				{
					ipAddressControl1.Invoke((MethodInvoker)delegate
					{
						ipsock = proxy.Split(':')[0];
						ipAddressControl1.Text = ipsock;
						port = int.Parse(proxy.Split(':')[1]);
						numericPort.Value = port;
						if (proxy.Split(':').Count() > 3)
						{
							s_user = proxy.Split(':')[2];
							s_pass = proxy.Split(':')[3];
						}
					});
				}
				if (checkdel && !checkadvance)
				{
					proxies.RemoveAt(index);
					txtSockProxy.Invoke((MethodInvoker)delegate
					{
						if (list == 1)
						{
							txtSockProxy.Lines = proxies.ToArray();
						}
						else if (list == 2)
						{
							txtSockProxy2.Lines = proxies.ToArray();
						}
						else
						{
							txtSockProxy.Lines = proxies.ToArray();
						}
					});
				}
			}
			catch
			{
			}
			try
			{
				ipAddressControl1.Invoke((MethodInvoker)delegate
				{
				});
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Checking proxy " + ipsock + ":" + port;
				});
				string text = "";
				Process process = new Process();
				process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				if (string.IsNullOrEmpty(s_user) && string.IsNullOrEmpty(s_pass))
				{
					process.StartInfo.Arguments = "--socks5-hostname " + ipsock + ":" + port + " \"http://ip-api.com/json\"";
				}
				else
				{
					process.StartInfo.Arguments = "--socks5-hostname " + s_user + ":" + s_pass + "@" + ipsock + ":" + port + " \"http://ip-api.com/json\"";
				}
				process.Start();
				text = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				if (!IsValidJson(text))
				{
					process = new Process();
					process.StartInfo.UseShellExecute = false;
					process.StartInfo.RedirectStandardOutput = true;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.FileName = "curl.exe";
					if (string.IsNullOrEmpty(s_user) && string.IsNullOrEmpty(s_pass))
					{
						process.StartInfo.Arguments = "--socks5-hostname " + ipsock + ":" + port + " \"https://api.myip.com\"";
					}
					else
					{
						process.StartInfo.Arguments = "--socks5-hostname " + s_user + ":" + s_pass + "@" + ipsock + ":" + port + " \"https://api.myip.com\"";
					}
					process.Start();
					text = process.StandardOutput.ReadToEnd();
					process.WaitForExit();
				}
				if (!IsValidJson(text))
				{
					continue;
				}
				try
				{
					JObject jObject = JObject.Parse(text);
					string text2 = "";
					text2 = ((text.IndexOf("countryCode") < 0) ? jObject["ip"].ToString() : jObject["query"].ToString());
					NetworkHelper.currentFakeIP = text2;
					if (text.IndexOf("countryCode") >= 0)
					{
						NetworkHelper.currentCountry = jObject["countryCode"].ToString();
					}
					else
					{
						NetworkHelper.currentCountry = jObject["cc"].ToString();
					}
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Old IP: " + (string.IsNullOrEmpty(oldip) ? "null" : oldip) + " - New IP: " + NetworkHelper.currentFakeIP + " [" + NetworkHelper.currentCountry + "]";
					});
					if (btProxyApply.BackColor == Color.Aqua)
					{
						button23_Click2(null, null);
					}
					return true;
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
					Exception ex3 = ex2;
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Err: " + ex3.Message;
					});
					Thread.Sleep(1000);
				}
			}
			catch
			{
			}
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Hết Proxy!";
		});
		return false;
	}

	private bool proxyTinsoftsvChange()
	{
		string currentFakeIP = NetworkHelper.currentFakeIP;
		List<string> list_api = new List<string>();
		LocationTinsoft lo_tin = new LocationTinsoft();
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Đợi lượt change IP mới";
			list_api = tbAPIKeyTinsoft.Lines.Where((string s) => !string.IsNullOrWhiteSpace(s.Trim())).Distinct().ToList();
			lo_tin = combCountry.SelectedItem as LocationTinsoft;
		});
		bool flag = false;
		DateTime now = DateTime.Now;
		while (true)
		{
			try
			{
				string text = list_api.OrderBy((string s) => Guid.NewGuid()).First();
				using WebClient webClient = new WebClient();
				string text2 = "http://proxy.tinsoftsv.com/api/changeProxy.php?key=" + text + "&location=" + lo_tin.location;
				if (debug)
				{
					Console.WriteLine(text2);
				}
				string text3 = webClient.DownloadString(text2);
				if (debug)
				{
					Console.WriteLine(text3);
				}
				if (text3.IndexOf("proxy not found") >= 0)
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "proxy not found";
					});
					return false;
				}
				if (text3.IndexOf("\"success\":false") >= 0)
				{
					JToken jToken = JsonConvert.DeserializeObject<JToken>(text3);
					int next_change = int.Parse(jToken["next_change"].ToString());
					do
					{
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "IP change sau " + next_change + " giây";
						});
						Thread.Sleep(1000);
						next_change--;
					}
					while (next_change >= 0);
					Thread.Sleep(2000);
					continue;
				}
				ProxyTinsoft proxy = JsonConvert.DeserializeObject<ProxyTinsoft>(text3);
				if (proxy.proxy.Split(':').Length > 1)
				{
					ipAddressControl1.Invoke((MethodInvoker)delegate
					{
						ipAddressControl1.Text = proxy.proxy.Split(':')[0];
						numericPort.Value = int.Parse(proxy.proxy.Split(':')[1]);
					});
					flag = true;
					break;
				}
			}
			catch
			{
			}
			if ((DateTime.Now - now).TotalSeconds > 180.0)
			{
				flag = false;
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Get ip tinsoft thất bại";
				});
				proxyTinsoftsvChange();
			}
			Thread.Sleep(10000);
		}
		now = DateTime.Now;
		while (flag)
		{
			try
			{
				int port = 0;
				string ipsock = "";
				ipAddressControl1.Invoke((MethodInvoker)delegate
				{
					port = (int)numericPort.Value;
					ipsock = ipAddressControl1.Text;
				});
				string text4 = "";
				Process process = new Process();
				process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "--proxy 127.0.0.1:" + port + " \"http://ip-api.com/json\"";
				process.Start();
				text4 = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				try
				{
					JObject jObject = JObject.Parse(text4);
					string text5 = "";
					text5 = ((text4.IndexOf("countryCode") < 0) ? jObject["ip"].ToString() : jObject["query"].ToString());
					if (debug)
					{
						Console.WriteLine(currentFakeIP + " - " + text5);
					}
					NetworkHelper.currentFakeIP = text5;
					if (text4.IndexOf("countryCode") >= 0)
					{
						NetworkHelper.currentCountry = jObject["countryCode"].ToString();
					}
					else
					{
						NetworkHelper.currentCountry = jObject["cc"].ToString();
					}
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "New IP: " + NetworkHelper.currentFakeIP + " - " + NetworkHelper.currentCountry;
					});
					if (btProxyApply.BackColor == Color.Aqua)
					{
						button23_Click2(null, null);
					}
					return true;
				}
				catch
				{
					if ((DateTime.Now - now).TotalSeconds > 20.0)
					{
						proxyTinsoftsvChange();
					}
				}
			}
			catch
			{
			}
			if ((DateTime.Now - now).TotalSeconds > 60.0)
			{
				proxyTinsoftsvChange();
			}
			Thread.Sleep(10000);
		}
		proxyTinsoftsvChange();
		return false;
	}

	private bool CustomIPChange()
	{
		string currentFakeIP = NetworkHelper.currentFakeIP;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Đợi lượt change IP mới";
		});
		while (true)
		{
			try
			{
				int port = 0;
				string ipsock = "";
				ipAddressControl1.Invoke((MethodInvoker)delegate
				{
					port = (int)numericPort.Value;
					ipsock = ipAddressControl1.Text;
				});
				string text = "";
				Process process = new Process();
				process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "--socks5-hostname " + ipsock + ":" + port + " \"http://ip-api.com/json\"";
				process.Start();
				text = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				try
				{
					JObject jObject = JObject.Parse(text);
					string text2 = "";
					text2 = ((text.IndexOf("countryCode") < 0) ? jObject["ip"].ToString() : jObject["query"].ToString());
					if (debug)
					{
						Console.WriteLine(currentFakeIP + " - " + text2);
					}
					NetworkHelper.currentFakeIP = text2;
					if (text.IndexOf("countryCode") >= 0)
					{
						NetworkHelper.currentCountry = jObject["countryCode"].ToString();
					}
					else
					{
						NetworkHelper.currentCountry = jObject["cc"].ToString();
					}
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "New IP: " + NetworkHelper.currentFakeIP + " - " + NetworkHelper.currentCountry;
					});
					if (btProxyApply.BackColor == Color.Aqua)
					{
						button23_Click2(null, null);
					}
					return true;
				}
				catch
				{
					if (text.IndexOf("ACL policy") >= 0)
					{
						Regex regex = new Regex("\\b\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\b");
						MatchCollection result = regex.Matches(text);
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "IP " + result[0]?.ToString() + " chưa được ủy quyền";
						});
					}
					if (text.IndexOf("System is assigning proxy. Please have patience") >= 0)
					{
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "Microleaves: System is assigning proxy. Please have patience";
						});
					}
				}
				Thread.Sleep(2000);
			}
			catch
			{
			}
		}
	}

	private bool MicroleavesFakeIp()
	{
		string currentFakeIP = NetworkHelper.currentFakeIP;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Đợi lượt change IP mới";
		});
		while (true)
		{
			try
			{
				int port = 0;
				string ipsock = "";
				getnewport();
				bool checkip2 = false;
				ipAddressControl1.Invoke((MethodInvoker)delegate
				{
					checkip2 = cbCheckIPAppstore.Checked;
					port = (int)numericPort.Value;
					ipsock = ipAddressControl1.Text;
				});
				string text = "";
				Process process = new Process();
				process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "--proxy " + ipsock + ":" + port + " \"http://ip-api.com/json\"";
				process.Start();
				text = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				try
				{
					JObject jObject = JObject.Parse(text);
					string text2 = "";
					text2 = ((text.IndexOf("countryCode") < 0) ? jObject["ip"].ToString() : jObject["query"].ToString());
					if (debug)
					{
						Console.WriteLine(currentFakeIP + " - " + text2);
					}
					if (checkip2 && currentFakeIP != text2)
					{
						NetworkHelper.currentFakeIP = text2;
						if (text.IndexOf("countryCode") >= 0)
						{
							NetworkHelper.currentCountry = jObject["countryCode"].ToString();
						}
						else
						{
							NetworkHelper.currentCountry = jObject["cc"].ToString();
						}
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "New IP: " + NetworkHelper.currentFakeIP + " - " + NetworkHelper.currentCountry;
						});
						if (btProxyApply.BackColor == Color.Aqua)
						{
							button23_Click2(null, null);
						}
						return true;
					}
				}
				catch
				{
					if (text.IndexOf("ACL policy") >= 0)
					{
						Regex regex = new Regex("\\b\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\b");
						MatchCollection result = regex.Matches(text);
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "IP " + result[0]?.ToString() + " chưa được ủy quyền";
						});
					}
					if (text.IndexOf("System is assigning proxy. Please have patience") >= 0)
					{
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "Microleaves: System is assigning proxy. Please have patience";
						});
					}
				}
				Thread.Sleep(2000);
			}
			catch
			{
			}
		}
	}

	private bool LuminatiFakeIp()
	{
		while (true)
		{
			string currentFakeIP = NetworkHelper.currentFakeIP;
			int port = (int)numericPort.Value;
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Switch luminati " + port + " to new sessions";
			});
			string country = "";
			combCountry.Invoke((MethodInvoker)delegate
			{
				country = combCountry.Text;
			});
			if (country == "Any")
			{
				country = "";
			}
			Process process = new Process();
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.CreateNoWindow = true;
			process.StartInfo.FileName = "curl.exe";
			process.StartInfo.Arguments = "-X POST \"http://127.0.0.1:22999/api/refresh_sessions/" + port + "\" -H \"accept: application/json\"";
			process.Start();
			string value = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			if (string.IsNullOrEmpty(value))
			{
				continue;
			}
			string text = "";
			process = new Process();
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.CreateNoWindow = true;
			process.StartInfo.FileName = "curl.exe";
			process.StartInfo.Arguments = "--proxy 127.0.0.1:" + port + " \"http://ip-api.com/json\"";
			process.Start();
			text = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			JObject jObject = JObject.Parse(text);
			if (text.IndexOf("countryCode") >= 0)
			{
				NetworkHelper.currentFakeIP = jObject["query"].ToString();
				NetworkHelper.currentCountry = jObject["countryCode"].ToString();
			}
			else
			{
				NetworkHelper.currentFakeIP = jObject["ip"].ToString();
				NetworkHelper.currentCountry = jObject["cc"].ToString();
			}
			if (!(NetworkHelper.currentFakeIP == currentFakeIP))
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "New IP: " + NetworkHelper.currentFakeIP + " - " + NetworkHelper.currentCountry;
				});
				if (!string.IsNullOrEmpty(value))
				{
					break;
				}
				button18_Click(null, null);
			}
		}
		return true;
	}

	private void fakeRegionInfo()
	{
		bool flaggetLocationInfoByIP = false;
		bool flagchangelanguage = false;
		bool flagchangeregion = false;
		bool flagchangetimezone = false;
		bool flagfakeGPS = false;
		bool flagfixMouse = false;
		string autoleadver = "";
		cbNetworkSave.Invoke((MethodInvoker)delegate
		{
			autoleadver = l_autover.Text;
		});
		cbFakeTimezone.Invoke((MethodInvoker)delegate
		{
			flaggetLocationInfoByIP = cbAutoFakeLocation.Checked;
			flagchangelanguage = cbFakeLanguage.Checked;
			flagchangeregion = cbFakeRegion.Checked;
			flagchangetimezone = cbFakeTimezone.Checked;
			flagfakeGPS = cbFakeGPS.Checked;
			flagfixMouse = cbAutoFixMouse.Checked;
			lblStatusMsg.Text = "Getting Region info...";
		});
		if (autoleadver.IndexOf("HpLead:3") >= 0)
		{
			flaggetLocationInfoByIP = true;
			flagchangeregion = true;
			flagchangetimezone = true;
			flagfakeGPS = true;
		}
		if (flaggetLocationInfoByIP)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Get IP Address Info";
			});
			NetworkHelper.currentFakeIP = "";
			if (portver == 2702)
			{
				cmd.GetIPAddress();
			}
			DateTime now = DateTime.Now;
			while (string.IsNullOrEmpty(NetworkHelper.currentFakeIP))
			{
				if ((DateTime.Now - now).TotalSeconds > 30.0)
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Get IPAddress timeout";
					});
					break;
				}
				Thread.Sleep(1000);
			}
			getLocationInfoByIP(NetworkHelper.currentFakeIP);
		}
		if (flagchangelanguage)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Change Language";
			});
			string text = "";
			Invoke((MethodInvoker)delegate
			{
				text = comFakeLanguage.Text;
			});
			cmd.changelanguage(RunData.getInstance().listLanguageCode.FirstOrDefault((languagecode x) => x.langname == text).langcode);
		}
		Thread.Sleep(1000);
		if (flagchangeregion)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Change Region";
			});
			string str = "";
			Invoke((MethodInvoker)delegate
			{
				str = comFakeRegion.Text;
			});
			cmd.changeregion(RunData.getInstance().listCountryCodeiOS.FirstOrDefault((countrycodeiOS x) => x.countryname == str).countrycode);
		}
		Thread.Sleep(1000);
		if (!flagchangetimezone)
		{
			changetimezone("orig");
		}
		else
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Change Timezone";
			});
			changetimezone(comFakeTimezone.Text);
		}
		Thread.Sleep(1000);
		if (!flagfakeGPS)
		{
			cmd.fakeLocation(enable: false);
		}
		else
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Fake Location";
			});
			double value = 0.0;
			double num = 0.0;
			Invoke((MethodInvoker)delegate
			{
				value = (double)latitude.Value;
				num = (double)longtitude.Value;
			});
			cmd.fakeLocation(enable: true, value, num);
		}
		if (flagfixMouse)
		{
			fixmouse();
		}
	}

	private void filterRRSByIPLead(string ipFile)
	{
		string[] array = Array.FindAll(File.ReadAllLines(ipFile), (string ip) => NetworkHelper.validateIP(ip));
		for (int num = 0; num < listViewRRS.Items.Count; num++)
		{
			string text = listViewRRS.Items[num].SubItems[5].Text;
			if (Array.FindAll(array, (string validIP) => text.EndsWith(validIP)).Length == 0)
			{
				listViewRRS.Items[num].Checked = false;
			}
			else
			{
				listViewRRS.Items[num].Checked = true;
			}
		}
	}

	private void Form1_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (btStart.Text == "STOP")
		{
			btnStart_Click(null, null);
		}
		if (button19.Text == "STOP")
		{
			button19_Click(null, null);
		}
		if (deviceComm != null)
		{
			deviceComm.disconnect();
		}
		try
		{
			sshcommand.closebitvise((int)numericPort.Value);
			bitproc.Kill();
		}
		catch
		{
		}
		try
		{
			Application.Exit();
		}
		catch
		{
		}
		try
		{
			Environment.Exit(0);
		}
		catch
		{
		}
	}

	private void getApp()
	{
		optionform.setButton3(getting: true);
		optionformGlobal.setButton3(getting: true);
		cmd.getAppList();
	}

	private string getFirstPartialScript(string script, out string newscript)
	{
		List<string> list = script.Split(new string[1] { "\n" }, StringSplitOptions.None).ToList();
		string result = "";
		for (int i = 0; i < list.Count(); i++)
		{
			if (!list[i].Contains(":") || !(list[i].Split(new string[1] { ":" }, StringSplitOptions.None)[1] == ""))
			{
				continue;
			}
			for (int j = i + 1; j < list.Count(); j++)
			{
				if (list[j].StartsWith("end"))
				{
					List<string> list2 = new List<string>();
					for (int k = i + 1; k < j; k++)
					{
						list2.Add(list[k]);
					}
					list.RemoveRange(i, list2.Count + 2);
					result = string.Join("\n", list2);
					newscript = string.Join("\n", list);
					return result;
				}
			}
			break;
		}
		newscript = string.Join("\n", list);
		return result;
	}

	private void saveListIPComment()
	{
		string text = "C:\\" + "AutoleadManager";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string text2 = text + "\\listRRS";
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		string path = text2 + "\\" + Text.Split('|')[0].Trim() + "_rrs.dat";
		File.Delete(path);
		string contents = JsonConvert.SerializeObject(ipcomment);
		File.WriteAllText(path, contents);
	}

	private void getListBackUp(string text)
	{
		Regex regex = new Regex("\\b\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\b");
		_sshssh = true;
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\checkssh.dat";
		List<string> source = new List<string>();
		if (File.Exists(path))
		{
			source = File.ReadAllLines(path).ToList();
		}
		string text2 = "";
		string text3 = "";
		string path2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\currentRRS.txt";
		if (File.Exists(path2))
		{
			try
			{
				listMicroleaves.Items.Clear();
				text3 = File.ReadAllText(path2);
			}
			catch
			{
			}
		}
		string[] array = text.Split(new string[1] { "|" }, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				string text4 = array[i];
				string[] array2 = text4.Split(new string[1] { "=" }, StringSplitOptions.None);
				if (array2.Count() <= 1)
				{
					continue;
				}
				backup _backup = new backup
				{
					filename = array2[0]
				};
				string[] array3 = array2[0].Split(new string[1] { "_" }, StringSplitOptions.None);
				_backup.timecreate = new DateTime(Convert.ToInt32(array3[0]), Convert.ToInt32(array3[1]), Convert.ToInt32(array3[2]), Convert.ToInt32(array3[3]), Convert.ToInt32(array3[4]), Convert.ToInt32(array3[5]));
				string[] array4 = array2[1].Split(new string[1] { ";" }, StringSplitOptions.None);
				List<string> list = new List<string>();
				foreach (string text5 in array4)
				{
					if (text5 != "")
					{
						list.Add(text5);
					}
				}
				_backup.appList = list;
				_backup.comment = "";
				if (array2.Count() > 4)
				{
					string[] array5 = array2[2].Split(new string[1] { "[]" }, StringSplitOptions.None);
					_backup.country = "";
					try
					{
						_backup.comment = array5[0];
						_backup.country = array5[1];
					}
					catch
					{
					}
					if (array5.Length > 2)
					{
						_backup.timemod = DateTime.Parse(array5[2].Replace("CH", "PM").Replace("SA", "AM"), new CultureInfo("en-US", useUserOverride: false));
					}
					else if (array2[3] != "")
					{
						try
						{
							_backup.timemod = DateTime.Parse(array2[3].Replace("CH", "PM").Replace("SA", "AM"), new CultureInfo("en-US", useUserOverride: false));
						}
						catch
						{
							try
							{
								_backup.timemod = DateTime.ParseExact(array2[3], "dd/MM/yyyy HH:mm:ss", new CultureInfo("en-US", useUserOverride: false));
							}
							catch
							{
								string[] array6 = array2[3].Split(new string[1] { "_" }, StringSplitOptions.None);
								_backup.timemod = new DateTime(Convert.ToInt32(array6[0]), Convert.ToInt32(array6[1]), Convert.ToInt32(array6[2]), Convert.ToInt32(array6[3]), Convert.ToInt32(array6[4]), Convert.ToInt32(array6[5]));
							}
						}
					}
					else
					{
						_backup.timemod = _backup.timecreate;
					}
					if (array2[4] != "")
					{
						_backup.runtime = Convert.ToInt32(array2[4]);
					}
					else
					{
						_backup.runtime = 0;
					}
				}
				string[] array7 = new string[8] { "", null, null, null, null, null, null, null };
				array7[1] = _backup.timecreate.ToString("MM/dd/yyyy HH:mm:ss");
				array7[2] = _backup.timemod.ToString("MM/dd/yyyy HH:mm:ss");
				array7[3] = _backup.runtime.ToString();
				array7[4] = array2[1];
				array7[5] = _backup.comment;
				array7[6] = _backup.country;
				array7[7] = _backup.filename;
				try
				{
					ipcomment.Add(_backup.comment.ToString().Trim() + "|" + _backup.timecreate.ToString("dd/MM/yyyy") + "|" + _backup.filename);
				}
				catch
				{
					ipcomment.Add("127.0.0.1|" + _backup.timecreate.ToString("dd/MM/yyyy") + "|" + _backup.filename);
				}
				ListViewItem listViewItem = new ListViewItem(array7);
				if (source.FirstOrDefault((string x) => x == _backup.filename) != null)
				{
					listViewItem.Checked = true;
				}
				if (!string.IsNullOrEmpty(text3) && _backup.filename == text3)
				{
					listViewItem.BackColor = Color.Lime;
				}
				listViewRRS.Items.Add(listViewItem);
				listbackup.Add(_backup);
				int num = Convert.ToInt32(label34.Text.Replace("Total RRS:", "")) + 1;
				label34.Text = "Total RRS:" + num;
			}
			catch
			{
				text2 = text2 + array[i] + "\r\n";
			}
		}
		if (text2 != "")
		{
			File.WriteAllText("RRSError.txt", text2);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Get RRS list some error, pls check file RRSError.txt";
			});
		}
		listViewRRS.Refresh();
		_sshssh = false;
	}

	private List<string> getListPartialScript(string script, out string newscript)
	{
		List<string> list = new List<string>();
		string firstPartialScript = getFirstPartialScript(script, out script);
		while (firstPartialScript != "")
		{
			list.Add(firstPartialScript);
			firstPartialScript = getFirstPartialScript(script, out script);
		}
		newscript = script;
		return list;
	}

	private void getLocationInfoByIP(string ip)
	{
		ipData pData = NetworkHelper.getIPData(ip);
		if (pData == null)
		{
			return;
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			comFakeTimezone.Text = pData.timezone;
			if (RunData.getInstance().listCountryCodeiOS.FirstOrDefault((countrycodeiOS x) => x.countrycode == pData.countryCode) != null)
			{
				comFakeRegion.Text = RunData.getInstance().listCountryCodeiOS.FirstOrDefault((countrycodeiOS x) => x.countrycode == pData.countryCode).countryname;
			}
			if (NetworkHelper.lat > 0f && NetworkHelper.lon > 0f)
			{
				double num = (double)Utils.randomNumberBetween(-10000, 10000) / 100000.0;
				double num2 = (double)Utils.randomNumberBetween(-10000, 10000) / 100000.0;
				latitude.Value = (decimal)((double)NetworkHelper.lat + num);
				longtitude.Value = (decimal)((double)NetworkHelper.lon + num2);
			}
			else
			{
				double num3 = (double)Utils.randomNumberBetween(-10000, 10000) / 100000.0;
				double num4 = (double)Utils.randomNumberBetween(-10000, 10000) / 100000.0;
				latitude.Value = (decimal)(pData.lat + num3);
				longtitude.Value = (decimal)(pData.lon + num4);
			}
		});
	}

	private string getProxyType()
	{
		string text = "SSH";
		combProxytool.Invoke((MethodInvoker)delegate
		{
			text = combProxytool.Text;
		});
		return text;
	}

	private ListViewItem getRRSListViewItemFromBackupObj(backup item)
	{
		ListViewItem listViewItem = null;
		Invoke((MethodInvoker)delegate
		{
			foreach (ListViewItem item2 in listViewRRS.Items)
			{
				if (item2.SubItems[7].Text == item.filename)
				{
					listViewItem = item2;
					break;
				}
			}
		});
		return listViewItem;
	}

	private InterfaceVip72 getVip72Instance()
	{
		bool @checked = false;
		Invoke((MethodInvoker)delegate
		{
			@checked = sameVip.Checked;
		});
		if (@checked)
		{
			return new Vip72Chung();
		}
		return new Vip72();
	}

	private void groupBox7_Enter(object sender, EventArgs e)
	{
	}

	private void importfromfile_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		importssh(File.ReadAllText(openFileDialog.FileName));
		savessh();
		ssh_uncheck.Invoke((MethodInvoker)delegate
		{
			Label label = ssh_uncheck;
			label.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
			Label label2 = ssh_used;
			label2.Text = "Used:" + listssh.Count((ssh x) => x.used);
			Label label3 = ssh_live;
			label3.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
			Label label4 = ss_dead;
			label4.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
		});
	}

	private void importssh(string text)
	{
		string[] array = text.Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		foreach (string text2 in array)
		{
			string[] array2 = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
			if (array2.Count() == 1)
			{
				array2 = new string[4]
				{
					array2[0],
					"root",
					"admin",
					"USA"
				};
			}
			if (array2.Count() < 3)
			{
				continue;
			}
			string text3 = array2[0];
			string[] array3 = text3.Split('.');
			bool flag = true;
			if (array3.Length != 4)
			{
				flag = false;
			}
			else
			{
				string[] array4 = array3;
				foreach (string s in array4)
				{
					byte result = 0;
					if (!byte.TryParse(s, out result))
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			ssh ssh2 = new ssh
			{
				IP = array2[0],
				username = array2[1],
				password = array2[2]
			};
			if (array2.Count() <= 3)
			{
				ssh2.country = "unknown";
			}
			else
			{
				string[] array5 = array2[3].Split(new string[1] { "(" }, StringSplitOptions.None);
				ssh2.country = array2[3];
				if (array5.Count() > 1)
				{
					ssh2.country = Regex.Replace(array5[0], "\\s+", "");
				}
			}
			Regex regex = new Regex("\\((.*?)\\)");
			if (array2.Count() == 3)
			{
				Array.Resize(ref array2, 4);
				array2[3] = "Unknown";
			}
			Match match = regex.Match(array2[3]);
			if (!match.Success)
			{
				ssh2.countrycode = "Unknow";
			}
			else
			{
				ssh2.countrycode = match.Groups[1].Value.ToString();
			}
			ssh2.live = "uncheck";
			ssh2.used = false;
			listssh.Add(ssh2);
			ListViewItem value = new ListViewItem(new string[4] { ssh2.IP, ssh2.username, ssh2.password, ssh2.country });
			listView2.Items.Add(value);
		}
		if (combProxytool.Text == "SSH")
		{
			IEnumerable<string> enumerable = listssh.Select((ssh x) => x.country).Distinct();
			combCountry.Items.Clear();
			foreach (string item in enumerable)
			{
				combCountry.Items.Add(item);
			}
			if (combCountry.Items.Count > 0)
			{
				combCountry.Text = combCountry.Items[0].ToString();
			}
		}
		Label label = labeltotalssh;
		label.Text = "Total SSH:" + listView2.Items.Count;
	}

	private void ipAddressControl1_Click(object sender, EventArgs e)
	{
		btProxyApply.Text = "Apply";
		btProxyApply.BackColor = Color.Aqua;
	}

	private void label10_Click(object sender, EventArgs e)
	{
	}

	private void latitude_ValueChanged(object sender, EventArgs e)
	{
	}

	private void listApp_DoubleClick(object sender, EventArgs e)
	{
		textBox10.Text = AppList[listApp.SelectedIndex].appID + "/";
		textBox10.Refresh();
		btnGetSubFolder_Click(null, null);
	}

	private void listApp_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void listView1_ItemCheck(object sender, ItemCheckEventArgs e)
	{
		ListViewItem listViewItem = listView1.Items[e.Index];
		if (e.NewValue == CheckState.Checked)
		{
			offerListItem.ElementAt(e.Index).offerEnable = true;
		}
		else if (e.NewValue == CheckState.Unchecked)
		{
			offerListItem.ElementAt(e.Index).offerEnable = false;
		}
		saveofferlist();
	}

	private void listView1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (btStart.Text == "STOP" && listView1.SelectedItems.Count > 0)
		{
			listView1.SelectedItems[0].Selected = false;
		}
	}

	private void listView2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Delete)
		{
			button8_Click(null, null);
		}
	}

	private void listView2_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void listView3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Delete)
		{
			vipdelete_Click(null, null);
		}
	}

	private void listView4_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		if (e.Column == 0)
		{
			return;
		}
		if (e.Column != lvwColumnSorter.SortColumn)
		{
			lvwColumnSorter.SortColumn = e.Column;
			lvwColumnSorter.Order = SortOrder.Ascending;
		}
		else if (lvwColumnSorter.Order != SortOrder.Ascending)
		{
			lvwColumnSorter.Order = SortOrder.Ascending;
		}
		else
		{
			lvwColumnSorter.Order = SortOrder.Descending;
		}
		if (lvwColumnSorter.Order != SortOrder.Ascending)
		{
			switch (e.Column)
			{
			case 1:
				listbackup = listbackup.OrderByDescending((backup x) => x.timecreate.ToString("MM/dd/yyyy HH:mm:ss")).ToList();
				break;
			case 2:
				listbackup = listbackup.OrderByDescending((backup x) => x.timemod.ToString("MM/dd/yyyy HH:mm:ss")).ToList();
				break;
			case 3:
				listbackup = listbackup.OrderByDescending((backup x) => x.runtime.ToString()).ToList();
				break;
			case 4:
				listbackup = listbackup.OrderByDescending((backup x) => string.Join(";", x.appList.ToList()).ToString()).ToList();
				break;
			case 5:
				listbackup = listbackup.OrderByDescending((backup x) => x.comment.ToString()).ToList();
				break;
			case 6:
				listbackup = listbackup.OrderByDescending((backup x) => x.country.ToString()).ToList();
				break;
			case 7:
				listbackup = listbackup.OrderByDescending((backup x) => x.filename.ToString()).ToList();
				break;
			}
		}
		else
		{
			switch (e.Column)
			{
			case 1:
				listbackup = listbackup.OrderBy((backup x) => x.timecreate.ToString("MM/dd/yyyy HH:mm:ss")).ToList();
				break;
			case 2:
				listbackup = listbackup.OrderBy((backup x) => x.timemod.ToString("MM/dd/yyyy HH:mm:ss")).ToList();
				break;
			case 3:
				listbackup = listbackup.OrderBy((backup x) => x.runtime.ToString()).ToList();
				break;
			case 4:
				listbackup = listbackup.OrderBy((backup x) => string.Join(";", x.appList.ToList()).ToString()).ToList();
				break;
			case 5:
				listbackup = listbackup.OrderBy((backup x) => x.comment.ToString()).ToList();
				break;
			case 6:
				listbackup = listbackup.OrderBy((backup x) => x.country.ToString()).ToList();
				break;
			case 7:
				listbackup = listbackup.OrderBy((backup x) => x.filename.ToString()).ToList();
				break;
			}
		}
		listViewRRS.Sort();
	}

	private void listView4_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
	{
		if (e.ColumnIndex != 0 || first != 0)
		{
			e.DrawDefault = true;
			return;
		}
		first = 1;
		CheckBox checkBox = new CheckBox();
		base.Visible = true;
		listViewRRS.SuspendLayout();
		e.DrawBackground();
		checkBox.BackColor = Color.White;
		checkBox.UseVisualStyleBackColor = true;
		int num = e.Bounds.X;
		int num2 = e.Bounds.Y;
		int num3 = e.Bounds.Width;
		int num4 = checkBox.GetPreferredSize(new Size(num3, e.Bounds.Height)).Width;
		int num5 = e.Bounds.Width;
		checkBox.SetBounds(num, num2, num4, checkBox.GetPreferredSize(new Size(num5, e.Bounds.Height)).Width);
		int num6 = e.Bounds.Width - 1;
		Size preferredSize = checkBox.GetPreferredSize(new Size(num6, e.Bounds.Height));
		Rectangle bounds = e.Bounds;
		checkBox.Size = new Size(preferredSize.Width + 1, bounds.Height);
		checkBox.Location = new Point(3, 0);
		listViewRRS.Controls.Add(checkBox);
		checkBox.Show();
		checkBox.BringToFront();
		e.DrawText(TextFormatFlags.VerticalCenter);
		checkBox.Click += Bink;
		listViewRRS.ResumeLayout(performLayout: true);
	}

	private void listView4_DrawItem(object sender, DrawListViewItemEventArgs e)
	{
		e.DrawDefault = true;
	}

	private void listView4_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
	{
		e.DrawDefault = true;
	}

	private void listView4_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		_sshssh = !_sshssh;
	}

	private void listView4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Delete)
		{
			button16_Click(null, null);
		}
	}

	private void listView4_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewRRS.SelectedItems.Count > 0)
		{
			textBox4.Text = listViewRRS.SelectedItems[0].SubItems[5].Text;
			lbRRSFile.Text = listViewRRS.SelectedItems[0].SubItems[7].Text;
			try
			{
				cbRRSScriptRieng.SelectedIndex = int.Parse(listViewRRS.SelectedItems[0].SubItems[5].Text.Split(new string[1] { "Script:" }, StringSplitOptions.None)[1].Split(' ')[0].Trim());
			}
			catch
			{
				cbRRSScriptRieng.SelectedIndex = 0;
			}
		}
		Label label = label35;
		label.Text = "Selected RRS:" + listViewRRS.SelectedItems.Count;
	}

	private void listView5_MouseClick(object sender, MouseEventArgs e)
	{
		if (listView5.SelectedItems.Count > 0)
		{
			comFakeTimezone.Text = listView5.SelectedItems[0].Text;
			listView5.Hide();
			textBox5.Hide();
		}
	}

	private void listViewAppFolders_DoubleClick(object sender, EventArgs e)
	{
		if (listViewAppFolders.SelectedItems.Count > 0)
		{
			if (textBox10.Text[textBox10.Text.Length - 1].ToString() != "/")
			{
				textBox10.Text += "/";
			}
			TextBox textBox = textBox10;
			textBox.Text = textBox.Text + listViewAppFolders.SelectedItems[0].Text + "/";
			textBox10.Refresh();
			btnGetSubFolder_Click(null, null);
		}
	}

	private void listViewAppFolders_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Return)
		{
			btnBackSubFolder_Click(null, null);
		}
	}

	private void listViewAppProtecte_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Delete && listViewAppProtected.SelectedItems.Count > 0)
		{
			cmd.removeProtectData(listViewAppProtected.SelectedItems[0].Text);
		}
	}

	private void listViewAppProtecte_MouseClick(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right)
		{
			contextMenuStrip4.Show(listViewAppProtected.PointToScreen(e.Location));
		}
	}

	private void listViewScript_KeyDown(object sender, KeyEventArgs e)
	{
		if (listViewScript.SelectedItems.Count > 0 && e.KeyCode == Keys.Delete)
		{
			deleteToolStripMenuItem1_Click(null, null);
		}
	}

	private void listViewScript_MouseUp(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left && listViewScript.SelectedItems.Count == 0)
		{
			textBoxScript.Enabled = false;
			textBoxScript.Text = "";
		}
	}

	private void listViewScript_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewScript.SelectedItems.Count > 0)
		{
			textBoxScript.Enabled = true;
			string key = listViewScript.SelectedItems[0].Text;
			ScriptEntity scriptEntity = listScriptRRS[listViewSlot.SelectedItems[0].Index];
			textBoxScript.Text = scriptEntity.scriptDictionary[key];
		}
	}

	private void listViewScriptAL_KeyDown(object sender, KeyEventArgs e)
	{
		if (listViewScriptAL.SelectedItems.Count > 0 && e.KeyCode == Keys.Delete)
		{
			deleteScriptAL_KeyDown();
		}
	}

	private void listViewScriptAL_MouseUp(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left && listViewScriptAL.SelectedItems.Count == 0)
		{
			textBoxScriptAL.Enabled = false;
			textBoxScriptAL.Text = "";
		}
	}

	private void listViewScriptAL_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewScriptAL.SelectedItems.Count > 0)
		{
			textBoxScriptAL.Enabled = true;
			string key = listViewScriptAL.SelectedItems[0].Text;
			ScriptEntity scriptEntity = listScriptAL[listViewSlotAL.SelectedItems[0].Index];
			textBoxScriptAL.Text = scriptEntity.scriptDictionary[key];
		}
	}

	private void listViewSlot_MouseUp(object sender, MouseEventArgs e)
	{
		if (listViewSlot.SelectedItems.Count == 0)
		{
			listViewScript.Items.Clear();
			comScriptToRun.Items.Clear();
			comScriptToRun.Items.Add("Random");
		}
	}

	private void listViewSlot_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewSlot.SelectedItems.Count <= 0)
		{
			return;
		}
		listViewScript.Items.Clear();
		comScriptToRun.Items.Clear();
		comScriptToRun.Items.Add("Random");
		ScriptEntity scriptEntity = listScriptRRS[listViewSlot.SelectedItems[0].Index];
		label4.Text = scriptEntity.scriptAppName;
		foreach (string key in scriptEntity.scriptDictionary.Keys)
		{
			listViewScript.Items.Add(new ListViewItem(key));
			comScriptToRun.Items.Add(key);
		}
		comScriptToRun.SelectedIndex = scriptEntity.scriptIndex;
	}

	private void listViewSlotAL_MouseUp(object sender, MouseEventArgs e)
	{
		if (listViewSlotAL.SelectedItems.Count == 0)
		{
			listViewScriptAL.Items.Clear();
			comScriptToRunAL.Items.Clear();
			comScriptToRunAL.Items.Add("Random");
		}
	}

	private void listViewSlotAL_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewSlotAL.SelectedItems.Count <= 0)
		{
			return;
		}
		listViewScriptAL.Items.Clear();
		comScriptToRunAL.Items.Clear();
		comScriptToRunAL.Items.Add("Random");
		ScriptEntity scriptEntity = listScriptAL[listViewSlotAL.SelectedItems[0].Index];
		label6.Text = scriptEntity.scriptAppID;
		foreach (string key in scriptEntity.scriptDictionary.Keys)
		{
			listViewScriptAL.Items.Add(new ListViewItem(key));
			comScriptToRunAL.Items.Add(key);
		}
		comScriptToRunAL.SelectedIndex = scriptEntity.scriptIndex;
	}

	private void loadofferlistGlobal()
	{
		try
		{
			Console.WriteLine("loadofferlistGlobal");
			offerListItemGlobal.Clear();
			listView3.Items.Clear();
			string path = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\offerlist.dat";
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllText(path).Split(new string[1] { "\r\n" }, StringSplitOptions.None);
			if (array.Count() == 0 || Convert.ToInt16(array[0]) != array.Count() - 1)
			{
				return;
			}
			for (int i = 0; i < array.Count() - 1; i++)
			{
				string text = array[i + 1];
				string[] array2 = text.Split(new string[1] { "||" }, StringSplitOptions.None);
				offerItem offerItem2 = new offerItem();
				try
				{
					offerItem2.offerEnable = Convert.ToBoolean(array2[0]);
					offerItem2.offerName = array2[1];
					offerItem2.offerURL = array2[2];
					offerItem2.appName = array2[3];
					offerItem2.appID = array2[4];
					offerItem2.timeSleepBefore = Convert.ToInt32(array2[5]);
					offerItem2.timeSleepBeforeRandom = Convert.ToBoolean(array2[6]);
					offerItem2.range1 = Convert.ToInt32(array2[7]);
					offerItem2.range2 = Convert.ToInt32(array2[8]);
					offerItem2.timeSleep = Convert.ToInt32(array2[9]);
					try
					{
						offerItem2.offerReferer = array2[10];
					}
					catch
					{
						offerItem2.offerReferer = "";
					}
					if (string.IsNullOrEmpty(offerItem2.offerReferer))
					{
						offerItem2.offerReferer = "https://google.com";
					}
				}
				catch
				{
				}
				offerListItemGlobal.Add(offerItem2);
				string[] array3 = new string[5] { offerItem2.offerName, offerItem2.offerURL, offerItem2.appName, null, offerItem2.appID };
				array3[3] = offerItem2.timeSleep.ToString();
				ListViewItem value = new ListViewItem(array3);
				listView3.Items.Add(value);
			}
			foreach (offerItem item in offerListItemGlobal)
			{
				if (item.offerEnable)
				{
					listView3.Items[offerListItemGlobal.IndexOf(item)].Checked = true;
				}
			}
		}
		catch
		{
		}
	}

	private void loadofferlist()
	{
		try
		{
			Console.WriteLine("loadofferlist");
			if (DeviceInfo.SerialNumber == null)
			{
				return;
			}
			offerListItem.Clear();
			listView1.Items.Clear();
			if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\offerlist.dat"))
			{
				return;
			}
			string[] array = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\offerlist.dat").Split(new string[1] { "\r\n" }, StringSplitOptions.None);
			if (array.Count() == 0 || Convert.ToInt16(array[0]) != array.Count() - 1)
			{
				return;
			}
			for (int i = 0; i < array.Count() - 1; i++)
			{
				string text = array[i + 1];
				string[] array2 = text.Split(new string[1] { "||" }, StringSplitOptions.None);
				offerItem offerItem2 = new offerItem();
				try
				{
					offerItem2.offerEnable = Convert.ToBoolean(array2[0]);
					offerItem2.offerName = array2[1];
					offerItem2.offerURL = array2[2];
					offerItem2.appName = array2[3];
					offerItem2.appID = array2[4];
					offerItem2.timeSleepBefore = Convert.ToInt32(array2[5]);
					offerItem2.timeSleepBeforeRandom = Convert.ToBoolean(array2[6]);
					offerItem2.range1 = Convert.ToInt32(array2[7]);
					offerItem2.range2 = Convert.ToInt32(array2[8]);
					offerItem2.timeSleep = Convert.ToInt32(array2[9]);
					try
					{
						offerItem2.offerReferer = array2[10];
					}
					catch
					{
						offerItem2.offerReferer = "";
					}
					if (string.IsNullOrEmpty(offerItem2.offerReferer))
					{
						offerItem2.offerReferer = "https://google.com";
					}
				}
				catch
				{
				}
				offerListItem.Add(offerItem2);
				string[] array3 = new string[5] { offerItem2.offerName, offerItem2.offerURL, offerItem2.appName, null, offerItem2.appID };
				array3[3] = offerItem2.timeSleep.ToString();
				ListViewItem value = new ListViewItem(array3);
				listView1.Items.Add(value);
			}
			foreach (offerItem item in offerListItem)
			{
				if (item.offerEnable)
				{
					listView1.Items[offerListItem.IndexOf(item)].Checked = true;
				}
			}
		}
		catch
		{
		}
	}

	private void loadMicro()
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\micro.json";
			if (File.Exists(path))
			{
				try
				{
					listMicroleaves.Items.Clear();
					string value = File.ReadAllText(path);
					List<MicroleavesInfo> list = JsonConvert.DeserializeObject<List<MicroleavesInfo>>(value);
					foreach (MicroleavesInfo micro in list)
					{
						if (list.FindAll((MicroleavesInfo x) => x.member == micro.member).Count > 1)
						{
							list.Remove(micro);
						}
						else
						{
							listMicroleaves.Items.Add(micro);
						}
					}
					button26_Click(null, null);
				}
				catch
				{
				}
			}
		}
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		string file = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesSock.dat";
		if (File.Exists(file))
		{
			try
			{
				txtSockProxy.Invoke((MethodInvoker)delegate
				{
					txtSockProxy.Text = File.ReadAllText(file);
				});
			}
			catch
			{
			}
		}
		string file2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesSock2.dat";
		if (File.Exists(file2))
		{
			try
			{
				txtSockProxy2.Invoke((MethodInvoker)delegate
				{
					txtSockProxy2.Text = File.ReadAllText(file2);
				});
			}
			catch
			{
			}
		}
		string file3 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesTinsoft.dat";
		if (File.Exists(file3))
		{
			try
			{
				tbAPIKeyTinsoft.Invoke((MethodInvoker)delegate
				{
					tbAPIKeyTinsoft.Text = File.ReadAllText(file3);
				});
			}
			catch
			{
			}
		}
		string file4 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\bypassDomains.dat";
		if (File.Exists(file4))
		{
			try
			{
				txtByassDomain.Invoke((MethodInvoker)delegate
				{
					txtByassDomain.Text = File.ReadAllText(file4);
				});
			}
			catch
			{
			}
		}
		string file5 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesScript.dat";
		if (!File.Exists(file5))
		{
			return;
		}
		try
		{
			txtScriptProxy.Invoke((MethodInvoker)delegate
			{
				txtScriptProxy.Text = File.ReadAllText(file5);
			});
		}
		catch
		{
		}
	}

	private void loadScriptsOther()
	{
		if (DeviceInfo.SerialNumber != null && File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL1.txt"))
		{
			string text = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL1.txt");
			try
			{
				txtScriptURL1.Text = text;
			}
			catch
			{
			}
		}
		if (DeviceInfo.SerialNumber != null && File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL2.txt"))
		{
			string text2 = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL2.txt");
			try
			{
				txtScriptURL2.Text = text2;
			}
			catch
			{
			}
		}
		if (DeviceInfo.SerialNumber != null && File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptAppstore.txt"))
		{
			string text3 = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptAppstore.txt");
			try
			{
				txtScriptAppstore.Text = text3;
			}
			catch
			{
			}
		}
		if (DeviceInfo.SerialNumber != null && File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungRRS.txt"))
		{
			string text4 = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungRRS.txt");
			try
			{
				txtScriptChungRRS.Text = text4;
			}
			catch
			{
			}
		}
		if (DeviceInfo.SerialNumber != null && File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungLead.txt"))
		{
			string text5 = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungLead.txt");
			try
			{
				txtScriptChungLead.Text = text5;
			}
			catch
			{
			}
		}
		if (DeviceInfo.SerialNumber != null && File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsTest.txt"))
		{
			string text6 = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsTest.txt");
			try
			{
				txtScriptSupport.Text = text6;
			}
			catch
			{
			}
		}
	}

	private void loadScriptsAL()
	{
		if (listScriptAL.Count == 0 || DeviceInfo.SerialNumber == null || !File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsAL.txt"))
		{
			return;
		}
		string value = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsAL.txt");
		List<ScriptEntity> list = (List<ScriptEntity>)JsonConvert.DeserializeObject(value, typeof(List<ScriptEntity>));
		try
		{
			foreach (ScriptEntity scriptEntity in list)
			{
				ScriptEntity scriptEntity2 = listScriptAL.FirstOrDefault((ScriptEntity x) => x.scriptAppID == scriptEntity.scriptAppID);
				if (scriptEntity2 != null)
				{
					scriptEntity2.scriptIndex = scriptEntity.scriptIndex;
					scriptEntity2.scriptKey = scriptEntity.scriptKey;
					scriptEntity2.scriptAppName = scriptEntity.scriptAppName;
					scriptEntity2.scriptDictionary = scriptEntity.scriptDictionary;
				}
				else
				{
					listScriptAL.Add(scriptEntity);
				}
			}
		}
		catch
		{
		}
	}

	private void loadScriptsRRSApp()
	{
		if (listScriptRRS.Count == 0 || DeviceInfo.SerialNumber == null || !File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsRRS.txt"))
		{
			return;
		}
		string value = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsRRS.txt");
		List<ScriptEntity> list = (List<ScriptEntity>)JsonConvert.DeserializeObject(value, typeof(List<ScriptEntity>));
		try
		{
			foreach (ScriptEntity scriptEntity in list)
			{
				ScriptEntity scriptEntity2 = listScriptRRS.FirstOrDefault((ScriptEntity x) => x.scriptAppID == scriptEntity.scriptAppID);
				if (scriptEntity2 != null)
				{
					scriptEntity2.scriptIndex = scriptEntity.scriptIndex;
					scriptEntity2.scriptKey = scriptEntity.scriptKey;
					scriptEntity2.scriptAppName = scriptEntity.scriptAppName;
					scriptEntity2.scriptDictionary = scriptEntity.scriptDictionary;
					IOrderedEnumerable<KeyValuePair<string, string>> source = scriptEntity2.scriptDictionary.OrderBy((KeyValuePair<string, string> key) => key.Key.Replace("Script ", ""), new SemiNumericComparer());
					scriptEntity2.scriptDictionary = source.ToDictionary((KeyValuePair<string, string> keyItem) => keyItem.Key, (KeyValuePair<string, string> valueItem) => valueItem.Value);
				}
				else
				{
					IOrderedEnumerable<KeyValuePair<string, string>> source2 = scriptEntity.scriptDictionary.OrderBy((KeyValuePair<string, string> key) => key.Key.Replace("Script ", ""), new SemiNumericComparer());
					scriptEntity.scriptDictionary = source2.ToDictionary((KeyValuePair<string, string> keyItem) => keyItem.Key, (KeyValuePair<string, string> valueItem) => valueItem.Value);
					listScriptRRS.Add(scriptEntity);
				}
			}
		}
		catch
		{
		}
	}

	private void loadsetting()
	{
		loadofferlist();
		loadProxySetting();
		loadDeviceSetting();
		loadAutoleadSetting();
		loadRRSSetting();
		loadScriptsRRSApp();
		loadScriptsAL();
		loadScriptsOther();
		loadIDFABackup();
	}

	private void loadssh()
	{
		if (DeviceInfo.SerialNumber != null)
		{
			listssh.Clear();
			listView2.Items.Clear();
			if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\ssh.dat"))
			{
				string[] array = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\ssh.dat").Split(new string[1] { "\r\n" }, StringSplitOptions.None);
				foreach (string text in array)
				{
					string[] array2 = text.Split(new string[1] { "||" }, StringSplitOptions.None);
					if (array2.Count() == 7)
					{
						ssh ssh2 = new ssh
						{
							IP = array2[0],
							username = array2[1],
							password = array2[2],
							country = array2[3],
							countrycode = array2[4],
							used = Convert.ToBoolean(array2[5]),
							live = array2[6]
						};
						listssh.Add(ssh2);
						ListViewItem listViewItem = new ListViewItem(new string[4] { ssh2.IP, ssh2.username, ssh2.password, ssh2.country });
						if (ssh2.live == "alive")
						{
							listViewItem.BackColor = Color.Lime;
						}
						if (ssh2.live == "dead")
						{
							listViewItem.BackColor = Color.Red;
						}
						if (ssh2.used)
						{
							listViewItem.BackColor = Color.Aqua;
						}
						listView2.Items.Add(listViewItem);
					}
				}
			}
			ssh_uncheck.Invoke((MethodInvoker)delegate
			{
				Label label = ssh_uncheck;
				label.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
				Label label2 = ssh_used;
				label2.Text = "Used:" + listssh.Count((ssh x) => x.used);
				Label label3 = ssh_live;
				label3.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
				Label label4 = ss_dead;
				label4.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
			});
		}
		if (!(combProxytool.Text == "SSH"))
		{
			return;
		}
		IEnumerable<string> enumerable = listssh.Select((ssh x) => x.country).Distinct();
		combCountry.Items.Clear();
		foreach (string item in enumerable)
		{
			combCountry.Items.Add(item);
		}
	}

	private void loadSSHSetting()
	{
		if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "SSHFile\\changes.dat"))
		{
			string contents = changesssh.ToString();
			File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "SSHFile\\changes.dat", contents);
		}
		int num = Convert.ToInt32(File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + "SSHFile\\changes.dat"));
		if (num == changesssh)
		{
			return;
		}
		while (true)
		{
			List<string> list = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory + "SSHFile").ToList();
			if (list.Count <= 1)
			{
				break;
			}
			string text = "";
			try
			{
				text = File.ReadAllText(list.FirstOrDefault((string x) => !x.Contains("changes.dat")));
				File.Delete(list.FirstOrDefault((string x) => !x.Contains("changes.dat")));
			}
			catch
			{
				continue;
			}
			importssh(text);
			savessh();
			ssh_uncheck.Invoke((MethodInvoker)delegate
			{
				Label label = ssh_uncheck;
				label.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
				Label label2 = ssh_used;
				label2.Text = "Used:" + listssh.Count((ssh x) => x.used);
				Label label3 = ssh_live;
				label3.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
				Label label4 = ss_dead;
				label4.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
			});
			break;
		}
		changesssh = num;
	}

	private void loadvip72()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		listvipacc.Clear();
		listViewVip72.Items.Clear();
		if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\vip72.dat"))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string path = AppDomain.CurrentDomain.BaseDirectory + "vip72\\tokens.txt";
		string[] array = File.ReadAllLines(path);
		List<string> list = array.ToList();
		string[] array2 = new Decryptor().Decrypt(File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\vip72.dat"), "z1Un44pKaSS$7Jcw").Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		foreach (string text in array2)
		{
			string[] array3 = text.Split(new string[1] { "||" }, StringSplitOptions.None);
			if (array3.Count() < 2)
			{
				continue;
			}
			vipaccount vipaccount2 = new vipaccount
			{
				username = array3[0],
				password = array3[1],
				token = ((array3.Count() == 3) ? array3[2] : ""),
				limited = false
			};
			listvipacc.Add(vipaccount2);
			ListViewItem value = new ListViewItem(new string[3] { vipaccount2.username, vipaccount2.password, vipaccount2.token });
			listViewVip72.Items.Add(value);
			string item = ":" + vipaccount2.username + ":" + vipaccount2.token + ":";
			string[] array4 = array;
			foreach (string text2 in array4)
			{
				string[] array5 = text2.Split(new string[1] { ":" }, StringSplitOptions.None);
				if (array5.Count() == 4 && array5[1] == vipaccount2.username)
				{
					list.Remove(":" + array5[1] + ":" + array5[2] + ":");
					break;
				}
			}
			list.Add(item);
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (string item2 in list)
		{
			stringBuilder.Append(item2).Append("\r\n");
		}
		File.WriteAllText(path, stringBuilder.ToString());
	}

	private void longtitude_ValueChanged(object sender, EventArgs e)
	{
	}

	private void ltimezone_Click(object sender, EventArgs e)
	{
		if (!listView5.Visible)
		{
			listView5.Show();
			textBox5.Show();
		}
		else
		{
			listView5.Hide();
			textBox5.Hide();
		}
	}

	private void numericUpDown1_ValueChanged(object sender, EventArgs e)
	{
		btProxyApply.Text = "Apply";
		btProxyApply.BackColor = Color.Aqua;
		label23.Text = "";
		try
		{
			cmd.disableProxy();
		}
		catch
		{
		}
		string[] array = Text.Split(new string[1] { "|" }, StringSplitOptions.None);
		if (array.Length >= 3)
		{
			Text = array[0].Trim() + " | " + numericPort.Value + " | " + array[2].Trim();
		}
		if ((combProxytool.Text == "Proxy SOCKS" || combProxytool.Text == "Proxy SOCKS 2" || combProxytool.Text == "Custom") && DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\customProxy.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			string text = "";
			text = ipAddressControl1.Text + ":" + numericPort.Value;
			if (!string.IsNullOrEmpty(text))
			{
				File.WriteAllText(path, text);
			}
		}
	}

	public void onCommand(string cmd)
	{
		if (debug)
		{
			Console.WriteLine("Recive: " + cmd);
		}
		string[] array = cmd.Split(new char[1] { '=' }, 2);
		string text = array[0].ToLower();
		string text2 = array[0];
		string result = array[1];
		switch (text)
		{
		case "getsubfolder":
			onGetSubDirResult(result);
			break;
		case "getallprotectdata":
			onGetAllProtectDataResult(result);
			break;
		case "removeprotectdata":
			this.cmd.getAllProtectData();
			break;
		case "getapp-front":
		{
			string[] array2 = result.Split(';');
			if (array2.Length > 1)
			{
				cmdResult.frontAppByName = array2[0];
				cmdResult.frontAppByID = array2[1];
			}
			else
			{
				cmdResult.frontAppByID = "";
				cmdResult.frontAppByName = "";
			}
			break;
		}
		case "setproxy":
			if (result == "done")
			{
				cmdResult.changeport = true;
			}
			else
			{
				cmdResult.changeport = false;
			}
			break;
		case "setproxysc":
			if (result == "done")
			{
				cmdResult.changeport = true;
			}
			else
			{
				cmdResult.changeport = false;
			}
			break;
		case "setproxy2":
			if (result == "done")
			{
				cmdResult.changeport = true;
			}
			else
			{
				cmdResult.changeport = false;
			}
			break;
		case "backup":
			if (result == "done")
			{
				cmdResult.backup = true;
			}
			else
			{
				cmdResult.backup = false;
			}
			break;
		case "checkrestore":
			cmdResult.restore = true;
			break;
		case "checkbackup":
			cmdResult.backup = true;
			break;
		case "savecommnet":
			cmdResult.savecomment = true;
			break;
		case "getinfo":
			if (result == "false")
			{
				this.cmd.resping();
				button2_Click(null, null);
			}
			else
			{
				lblStatusMsg.Text = "Đã Kết Nối.";
				cmdResult.deviceInfoStr = result;
				onReceiveDeviceInfo(result);
			}
			break;
		case "authorisedevice":
			if (result == "false")
			{
				this.cmd.resping();
				button2_Click(null, null);
			}
			else
			{
				lblStatusMsg.Text = "Đã Kết Nối.";
				cmdResult.deviceInfoStr = result;
				onReceiveDeviceInfo(cmdResult.deviceInfoStr);
			}
			break;
		case "checkversion":
			cmdResult.versionautolead = result;
			l_autover.Invoke((MethodInvoker)delegate
			{
				l_autover.Text = "HpLead:" + result;
			});
			break;
		case "version":
			cmdResult.version = result;
			break;
		case "openurl1":
			cmdResult.openURL = Convert.ToBoolean(result);
			break;
		case "openurl":
			cmdResult.openURL = Convert.ToBoolean(result);
			break;
		case "checkip":
			if (result == "true")
			{
				cmdResult.checkip = 1;
			}
			else
			{
				cmdResult.checkip = 2;
			}
			break;
		case "uninstallapp":
			if (result == "done")
			{
				cmdResult.removeapp = true;
			}
			else
			{
				cmdResult.removeapp = false;
			}
			break;
		case "installapp":
			if (result == "done")
			{
				cmdResult.installapp = true;
			}
			else
			{
				cmdResult.installapp = false;
			}
			break;
		case "backupfull":
			if (result == "done")
			{
				cmdResult.backup = true;
			}
			else
			{
				cmdResult.backup = false;
			}
			break;
		case "applist":
			cmdResult.refreshApp = true;
			optionform.setButton3(getting: false);
			optionformGlobal.setButton3(getting: false);
			if (!string.IsNullOrEmpty(DeviceInfo.SerialNumber))
			{
				File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\applist.dat", result);
			}
			onGetListApp(result);
			break;
		case "backuplist":
			if (text2 == "")
			{
				if (result == "done")
				{
					cmdResult.getbackup = true;
					break;
				}
				getListBackUp(result);
				saveListIPComment();
			}
			else
			{
				cmdResult.getbackup = true;
				Thread.Sleep(2500);
				saveListIPComment();
			}
			break;
		case "backuppackage":
			getListBackUp(result);
			break;
		case "spdownloadapp":
			cmdResult.downloadApp = true;
			break;
		case "fakedeviceinfo":
			cmdResult.deviceInfo = result;
			break;
		case "fakedeviceinfoidfa":
			cmdResult.deviceInfo = result;
			break;
		case "changenewinfo":
			cmdResult.deviceInfo = result;
			break;
		case "changeoldinfo":
			cmdResult.deviceInfo = result;
			break;
		case "hpdeviceinfo":
			cmdResult.hpDeviceInfo = result;
			break;
		case "sendtext":
			cmdResult.sendtext = Convert.ToBoolean(result);
			break;
		case "touch":
			cmdResult.touch = Convert.ToBoolean(result);
			break;
		case "addprotectdata":
			this.cmd.getAllProtectData();
			break;
		case "proxy":
			if (!(result != "notfound"))
			{
				break;
			}
			try
			{
				string[] array4 = result.Split(':');
				string text4 = array4[0];
				ipAddressControl1.Text = text4;
				numericPort.Value = Convert.ToInt32(array4[1]);
				ipAddressControl1.Refresh();
				numericPort.Refresh();
				if (array4.Length > 2)
				{
					if (array4[2] == "enable")
					{
						btProxyApply.Text = "Disable Proxy";
						button23_Click(null, null);
						button23_Click(null, null);
					}
					else
					{
						btProxyApply.Text = "Enable Proxy";
					}
					btProxyApply.Refresh();
				}
				break;
			}
			catch
			{
				break;
			}
		case "ipaddress":
			NetworkHelper.currentFakeIP = result;
			NetworkHelper.currentCountry = "";
			NetworkHelper.lat = 0f;
			NetworkHelper.lon = 0f;
			if (!string.IsNullOrEmpty(NetworkHelper.currentFakeIP))
			{
				try
				{
					using WebClient webClient = new WebClient();
					string value = webClient.DownloadString("http://118.70.190.153:8005/ipinfo.php?ip=" + NetworkHelper.currentFakeIP);
					JObject jObject = JsonConvert.DeserializeObject<JObject>(value);
					NetworkHelper.currentCountry = jObject["country"].ToString();
					NetworkHelper.lat = float.Parse(jObject["lat"].ToString());
					NetworkHelper.lon = float.Parse(jObject["lon"].ToString());
				}
				catch
				{
				}
			}
			label36.Invoke((MethodInvoker)delegate
			{
				label36.Text = "Fake IP: " + NetworkHelper.currentFakeIP + " [" + NetworkHelper.currentCountry + "]";
			});
			break;
		case "proxyinfo":
			if (!(result != "notfound"))
			{
				break;
			}
			try
			{
				string[] array3 = result.Split(':');
				string text3 = array3[0];
				ipAddressControl1.Text = text3;
				numericPort.Value = Convert.ToInt32(array3[1]);
				ipAddressControl1.Refresh();
				numericPort.Refresh();
				if (array3.Length > 2)
				{
					if (array3[2] == "enable")
					{
						btProxyApply.Text = "Disable Proxy";
						button23_Click(null, null);
						button23_Click(null, null);
					}
					else
					{
						btProxyApply.Text = "Enable Proxy";
					}
					btProxyApply.Refresh();
				}
				break;
			}
			catch
			{
				break;
			}
		case "checkwipe":
			cmdResult.wipe = true;
			break;
		case "wipeapp":
			if (result == "done")
			{
				cmdResult.wipe = true;
			}
			else
			{
				cmdResult.wipe = false;
			}
			break;
		case "swipe":
			cmdResult.swipe = Convert.ToBoolean(result);
			break;
		case "open":
			if (!(result == "true"))
			{
				if (!(result == "notfound"))
				{
					cmdResult.openApp = 3;
				}
				else
				{
					cmdResult.openApp = 2;
				}
			}
			else
			{
				cmdResult.openApp = 1;
			}
			break;
		case "spgetsignature":
			cmdResult.signature = result.Split(new string[1] { "{||}" }, StringSplitOptions.None)[0];
			break;
		case "spgetactiveurl":
			cmdResult.activeurlapp = result;
			break;
		case "spgetactiveurl1":
			cmdResult.activeurlapp = result;
			break;
		case "getactiveurl":
			cmdResult.activeurlapp = result;
			break;
		case "restore":
			cmdResult.restore = true;
			break;
		case "restoreapp":
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = result;
			});
			break;
		case "wipe":
			if (result == "done")
			{
				cmdResult.wipe = true;
			}
			else
			{
				cmdResult.wipe = true;
			}
			break;
		case "randomtouch":
			cmdResult.touchrandom = true;
			break;
		case "spsendimg":
			cmdResult.SPsendimg = result.Split(new string[1] { "{||}" }, StringSplitOptions.None)[0];
			break;
		case "idfa":
			cmdResult.IDFA = result;
			break;
		case "changedevice":
			if (!string.IsNullOrEmpty(idfaold))
			{
				this.cmd.SetIDFA(idfaold);
			}
			break;
		case "resetmousesupport":
			cmdResult.resetMouseSupport = true;
			break;
		case "setudid":
			cmdResult.setUDID = true;
			break;
		case "clipboard":
			cmdResult.clipboard = result;
			break;
		case "error":
			if (result.IndexOf("checkVersion") >= 0)
			{
				cmdResult.versionautolead = "3.7";
				l_autover.Invoke((MethodInvoker)delegate
				{
					l_autover.Text = string.Concat("HpLead:3.7");
				});
			}
			break;
		}
	}

	public void onConnectFailed(string msg)
	{
		if (!base.InvokeRequired)
		{
			if (cbTitTit.Checked)
			{
				player.PlayLooping();
			}
			ThreadManager.getInstance().disableAllThead();
			button15.Text = "Get Backup list";
			button15.Enabled = true;
			button15.Refresh();
			_disable();
			rrsdisableall();
			disableAll();
			foreach (object item in listView1.Items)
			{
				ListViewItem listViewItem = (ListViewItem)item;
				listViewItem.SubItems[0].ResetStyle();
				listViewItem.SubItems[1].ResetStyle();
				listViewItem.SubItems[2].ResetStyle();
				listViewItem.SubItems[3].ResetStyle();
				listView1.Refresh();
			}
			btStart.Text = "START";
			button19.Enabled = false;
			button19.Refresh();
			button19.Text = "START";
			button27.Enabled = false;
			button29.Enabled = false;
			btStart.Enabled = false;
			btStart.Refresh();
			safariX.Enabled = false;
			safariY.Enabled = false;
			itunesX.Enabled = false;
			itunesY.Enabled = false;
			safariX3.Enabled = false;
			safariY3.Enabled = false;
			optionform.disableButton3();
			optionformGlobal.disableButton3();
			lblStatusMsg.Text = "Disconnected to iDevice";
			DeviceIpControl.Enabled = true;
			btConnect.Text = "Connect";
			btConnect.BackColor = Color.Red;
			btConnect.ForeColor = Color.White;
			labelSerial.Text = "Serial:";
			btStart.Enabled = false;
			btReset.Enabled = false;
			onGetListApp("");
			Text = Text.Split('|')[0].Trim() + " | " + Text.Split('|')[1].Trim() + " | DISCONNECT";
			if (!autoreconnect.Checked)
			{
				lblStatusMsg.Text = "Disconnect from device";
				btConnect.Text = "Connect";
				btConnect.BackColor = Color.Red;
				btConnect.ForeColor = Color.White;
			}
			else
			{
				btConnect.Text = "Connect";
				btConnect.BackColor = Color.Red;
				btConnect.ForeColor = Color.White;
				ThreadManager.getInstance().tryStartOrResumeThread("ReconnectThread");
			}
		}
		else
		{
			BeginInvoke((MethodInvoker)delegate
			{
				onConnectFailed(msg);
			});
		}
	}

	public void onConnectSuccess()
	{
		if (!base.InvokeRequired)
		{
			Text = DeviceIpControl.Text.Split('.')[3] + " | " + "0000" + "| CONNECTED | ";
			btConnect.Text = "Disconnect";
			btConnect.BackColor = Color.GreenYellow;
			btConnect.ForeColor = Color.Black;
			DeviceIpControl.Enabled = false;
			lblStatusMsg.Text = "Getting info..";
			Thread.Sleep(200);
			if (checkFixRRS.Checked)
			{
				lblStatusMsg.Text = "Fixing...";
				fixRRS();
			}
			else
			{
				new Thread((ThreadStart)delegate
				{
					cmd.AuthoriseDevice();
				}).Start();
			}
		}
		else
		{
			BeginInvoke((MethodInvoker)delegate
			{
				onConnectSuccess();
			});
		}
	}

	private void fixRRS()
	{
		new Thread((ThreadStart)delegate
		{
			btWipeApp.Enabled = true;
			btBackupApp.Enabled = true;
			button15.Enabled = true;
			button35.Enabled = true;
			button36.Enabled = true;
			cmd.getAppList();
			cmd.getbackup();
			Contact.Invoke((MethodInvoker)delegate
			{
				button27.Enabled = true;
				Contact.SelectedIndex = 2;
			});
		}).Start();
	}

	private void onGetAllProtectDataResult(string result)
	{
		listViewAppProtected.Items.Clear();
		List<string> list = new List<string>();
		foreach (string item in result.Split(new string[1] { "$$" }, StringSplitOptions.None).ToList())
		{
			if (item == "")
			{
				continue;
			}
			string[] array = item.Split(new string[1] { "{=}" }, StringSplitOptions.None);
			if (array.Count() <= 0)
			{
				continue;
			}
			string[] array2 = array[1].Split(new string[1] { "|" }, StringSplitOptions.None);
			foreach (string text in array2)
			{
				if (text != "")
				{
					ListViewItem value = new ListViewItem(array[0] + "/" + text, 0);
					listViewAppProtected.Items.Add(value);
					list.Add(array[0] + "/" + text);
				}
			}
		}
	}

	private void onGetListApp(string text)
	{
		AppList.Clear();
		wipecombo.Items.Clear();
		listApp.Items.Clear();
		combOffAppGl.Items.Clear();
		List<string> list = text.Split(new string[1] { ";" }, StringSplitOptions.None).ToList();
		list.Add("com.apple.Preferences|Settings");
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = list[i];
			string[] array = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
			if (array.Count() > 1)
			{
				appDetail appDetail2 = new appDetail
				{
					appID = array[0],
					appName = array[1]
				};
				if (!(appDetail2.appID == "kim.cracksby.yalu102") && !(appDetail2.appID == "science.xnu.undecimus") && !(appDetail2.appID == "notes.3u") && !(appDetail2.appID == "me.autotouch.AutoTouch.ios8") && !(appDetail2.appID == "com.tigisoftware.Filza") && !(appDetail2.appID == "com.opa334.trollstorepersistencehelper") && !(appDetail2.appID == "com.opa334.TrollStore") && !(appDetail2.appID == "com.apple.AppStore") && !(appDetail2.appID == "com.apple.mobilemail") && !(appDetail2.appID == "com.apple.Preferences"))
				{
					AppList.Add(appDetail2);
					wipecombo.Items.Add(appDetail2);
					listApp.Items.Add(appDetail2);
					combOffAppGl.Items.Add(appDetail2);
				}
			}
		}
		AppList = AppList.OrderBy((appDetail x) => x.appName).ToList();
		if (AppList.Count > 0 && wipecombo.Text == "")
		{
			wipecombo.SelectedIndex = 0;
			for (int num = 0; num < AppList.Count; num++)
			{
				if (wipecombo.Items[num].ToString() == "TikTokLite")
				{
					wipecombo.SelectedIndex = num;
				}
			}
		}
		btnRefreshApp.Enabled = true;
		optionform.setComboBoxItem(AppList);
		optionformGlobal.setComboBoxItem(AppList);
		setlistDataAppWipe(AppList);
		setDataListScriptRRS(AppList);
		setDataListScriptAL(AppList);
	}

	private void onGetSubDirResult(string result)
	{
		listViewAppFolders.Items.Clear();
		lblStatusMsg.Text = "Danh sách thư mục đã được lấy...";
		if (!(result != ""))
		{
			return;
		}
		foreach (string item in result.Split(new string[1] { "|" }, StringSplitOptions.None).ToList())
		{
			ListViewItem value = new ListViewItem(item, 0);
			listViewAppFolders.Items.Add(value);
		}
	}

	public void onReceivedCommand(string command)
	{
		if (!base.InvokeRequired)
		{
			onCommand(command);
			return;
		}
		BeginInvoke((MethodInvoker)delegate
		{
			onReceivedCommand(command);
		});
	}

	private void onReceiveDeviceInfo(string text)
	{
		player.Stop();
		new Thread((ThreadStart)delegate
		{
			try
			{
				deviceinfo = JsonConvert.DeserializeObject<AuthoriseDevice>(text);
				DeviceInfo.DeviceOSVersion = deviceinfo.Version;
				DeviceInfo.SerialNumber = deviceinfo.Serial;
				DeviceInfo.DeviceModel = deviceinfo.Model;
				labelSerial.Invoke((MethodInvoker)delegate
				{
					labelSerial.Text = "Serial:" + DeviceInfo.SerialNumber;
				});
				if (DeviceInfo.DeviceOSVersion.IndexOf("12.") >= 0)
				{
					cmd.checkVersion();
					cmdResult.versionautolead = "";
					DateTime now = DateTime.Now;
					do
					{
						Thread.Sleep(1000);
					}
					while (string.IsNullOrEmpty(cmdResult.versionautolead) && !((DateTime.Now - now).TotalSeconds > 10.0));
					if (!string.IsNullOrEmpty(cmdResult.versionautolead))
					{
						checkSerial();
					}
					else
					{
						MessageBox.Show("Can't connect device");
						autoreconnect.Checked = false;
						button2_Click(null, null);
					}
				}
				else
				{
					l_autover.Invoke((MethodInvoker)delegate
					{
						l_autover.Text = string.Concat("HpLead:3.18 - lite");
					});
					checkSerial();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				cmd.disableProxy();
				MessageBox.Show("Connect lỗi. Thử connect lại", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}).Start();
	}

	private void connectVNC()
	{
		try
		{
			string deviceip = "";
			DeviceIpControl.Invoke((MethodInvoker)delegate
			{
				deviceip = DeviceIpControl.Text;
			});
			if (deviceip != "")
			{
				VncClient vncClient = new VncClient();
				myVncControl1.Client = vncClient;
				VncClientConnectOptions options = new VncClientConnectOptions
				{
					PixelFormat = VncPixelFormat.Format8bpp
				};
				try
				{
					vncClient.Connect(deviceip, 5901, options);
				}
				catch
				{
				}
				vncClient.MaxUpdateRate = 10.0;
				myVncControl1.ScaleX = (double)vncClient.Framebuffer.Width / (double)myVncControl1.Width;
				myVncControl1.ScaleY = (double)vncClient.Framebuffer.Height / (double)myVncControl1.Height;
				vncClient.RemoteClipboardChanged += VncClient_RemoteClipboardChanged;
			}
		}
		catch
		{
		}
	}

	private void VncClient_RemoteClipboardChanged(object sender, RemoteClipboardChangedEventArgs e)
	{
		string remoteText = e.Contents ?? string.Empty;
		Debug.WriteLine("[VNC] Remote clipboard: " + remoteText);
		if (!base.IsHandleCreated || base.IsDisposed)
		{
			return;
		}
		if (txtDeviceClipboard2.InvokeRequired)
		{
			txtDeviceClipboard2.BeginInvoke((Action)delegate
			{
				txtDeviceClipboard2.Text = remoteText;
				if (!string.IsNullOrEmpty(remoteText))
				{
					Clipboard.SetText(remoteText);
				}
			});
		}
		else
		{
			txtDeviceClipboard2.Text = remoteText;
			if (!string.IsNullOrEmpty(remoteText))
			{
				Clipboard.SetText(remoteText);
			}
		}
	}

	private void checkSerial()
	{
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		string autoleadver = "";
		bool autoreconn = false;
		cbNetworkSave.Invoke((MethodInvoker)delegate
		{
			autoleadver = l_autover.Text;
			autoreconn = autoreconnect.Checked;
		});
		Encryptor encryptor = new Encryptor();
		Decryptor decryptor = new Decryptor();
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("Serial", DeviceInfo.SerialNumber);
		nameValueCollection.Add("Version", DeviceInfo.DeviceOSVersion);
		if (autoleadver.IndexOf("HpLead:3") >= 0)
		{
			nameValueCollection.Add("DVersion", "3");
		}
		else
		{
			nameValueCollection.Add("DVersion", "1");
		}
		Console.WriteLine(autoleadver);
		string address = serverhost1 + "authenication19p.php";
		byte[] bytes;
		using (WebClient webClient = new WebClient())
		{
			webClient.Headers.Add("user-agent", hashS(DeviceInfo.SerialNumber));
			bytes = webClient.UploadValues(address, nameValueCollection);
		}
		string encryptedBase = Encoding.UTF8.GetString(bytes);
		encryptedBase = decryptor.Decrypt(encryptedBase, hashS(DeviceInfo.SerialNumber));
		try
		{
			string text = encryptedBase;
			if (text == "Unregistered")
			{
				labelDateExpired.Invoke((MethodInvoker)delegate
				{
					labelDateExpired.Text = "Date Expired:Unregistered";
				});
				return;
			}
			if (text == "Expired")
			{
				labelDateExpired.Invoke((MethodInvoker)delegate
				{
					labelDateExpired.Text = "Date Expired:Expired";
				});
				return;
			}
			if (autoreconn)
			{
				new Thread((ThreadStart)delegate
				{
					connectVNC();
				}).Start();
			}
			if (debug)
			{
				Console.WriteLine(text);
			}
			JToken jToken = JsonConvert.DeserializeObject<JToken>(text);
			string s = jToken["Difftime"].ToString();
			string s2 = jToken["Time"].ToString();
			string text2 = jToken["Version"].ToString();
			string text3 = jToken["Serial"].ToString();
			if (text3 == DeviceInfo.SerialNumber && text2 == DeviceInfo.DeviceOSVersion)
			{
				TimeSpan timeSpan = TimeSpan.Parse(s);
				DateTime dateTime = DateTime.Now + timeSpan;
				DateTime dateTime2 = DateTime.ParseExact(s2, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				if (debug)
				{
					Console.WriteLine(dateTime2.ToString("dd/MM/yyyy"));
				}
				if (dateTime2 < DateTime.Now)
				{
					labelDateExpired.Invoke((MethodInvoker)delegate
					{
						labelDateExpired.Text = "Date Expired:Expired";
					});
					return;
				}
				labelDateExpired.Invoke((MethodInvoker)delegate
				{
					labelDateExpired.Text = "Date Expired:" + dateTime.ToString("dd/MM/yyyy");
				});
				if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
				{
					Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
				}
				string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber;
				if (!Directory.Exists(path))
				{
					string socks = ipAddressControl1.Text;
					cmd.setProxy(socks, (int)numericPort.Value, isSOCK5: true);
				}
				labelDateExpired.Invoke((MethodInvoker)delegate
				{
					_enable();
					enableAll();
					rssenableall();
					loadApplist();
					loadsetting();
					loadrrschecked();
				});
				cmd.disableProxy();
				if (autoreconnect.Checked)
				{
					if (runningstt == EnumRunningSTT.LEAD_RUN)
					{
						btnStart_Click(null, null);
					}
					else if (runningstt == EnumRunningSTT.RRS_RUN)
					{
						button19_Click(null, null);
					}
				}
			}
			else
			{
				labelDateExpired.Invoke((MethodInvoker)delegate
				{
					labelDateExpired.Text = "Date Expired:Unregistered";
				});
			}
		}
		catch
		{
			labelDateExpired.Invoke((MethodInvoker)delegate
			{
				labelDateExpired.Text = "Date Expired:Unregistered";
			});
		}
	}

	private void loadApplist()
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\applist.dat";
		if (!File.Exists(path))
		{
			cmd.getAppList();
			string socks = ipAddressControl1.Text;
			cmd.setProxy(socks, (int)numericPort.Value, isSOCK5: true);
		}
		else
		{
			string text = File.ReadAllText(path);
			onGetListApp(text);
		}
	}

	public void loadrrschecked()
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\checkssh.dat";
		List<string> source = new List<string>();
		if (File.Exists(path))
		{
			source = File.ReadAllLines(path).ToList();
		}
		foreach (object item in listViewRRS.Items)
		{
			ListViewItem listViewItem = (ListViewItem)item;
			if (source.FirstOrDefault((string x) => x == listViewItem.SubItems[7].Text) != null)
			{
				listViewItem.Checked = true;
			}
			else
			{
				listViewItem.Checked = false;
			}
		}
	}

	public void onSendCommand(string command)
	{
		if (base.InvokeRequired)
		{
			BeginInvoke((MethodInvoker)delegate
			{
				onSendCommand(command);
			});
		}
	}

	private void openAppAndrunRRSS(backup item, int luot = 0)
	{
		ListViewItem rRSListViewItemFromBackupObj = getRRSListViewItemFromBackupObj(item);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Opening application....";
		});
		try
		{
			foreach (string app in item.appList)
			{
				string appID = app;
				cmdResult.openApp = 0;
				cmd.openApp(app);
				DateTime now = DateTime.Now;
				while (cmdResult.openApp != 0)
				{
					Thread.Sleep(1000);
					if ((DateTime.Now - now).TotalSeconds <= (double)maxTimeOpenApp)
					{
						continue;
					}
					Invoke((MethodInvoker)delegate
					{
						rRSListViewItemFromBackupObj.BackColor = Color.LightBlue;
						rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi không mở được app";
					});
					return;
				}
				int value = 20;
				numRRSTimeWait.Invoke((MethodInvoker)delegate
				{
					value = (int)numRRSTimeWait.Value;
				});
				int i;
				for (i = 0; i < value; i++)
				{
					Thread.Sleep(1000);
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Application will be closed in " + (value - i - 1) + " seconds";
					});
				}
				string value2 = "";
				string key = "";
				int scriptperday = 0;
				int day = (int)(DateTime.Now - item.timecreate).TotalDays;
				bool ganScriptrieng = false;
				try
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						ganScriptrieng = cbRRSRandomScript.Checked;
						scriptperday = (int)numScriptPerDay.Value;
						if (cbUseScriptRRS.Checked)
						{
							ScriptEntity scriptEntity = listScriptRRS.FirstOrDefault((ScriptEntity x) => x.scriptAppID == appID);
							if ((scriptEntity != null) & (scriptEntity.scriptDictionary.Keys.Count > 0))
							{
								int num = new Random().Next(0, scriptEntity.scriptDictionary.Keys.Count);
								if (scriptperday > 0 && luot > 0)
								{
									num = scriptperday * day + (luot - 1);
								}
								if (ganScriptrieng && item.comment.IndexOf("Script:") >= 0)
								{
									try
									{
										num = int.Parse(item.comment.Split(new string[1] { "Script:" }, StringSplitOptions.None)[1].Split(' ')[0].Trim()) - 1;
									}
									catch
									{
										num = new Random().Next(0, scriptEntity.scriptDictionary.Keys.Count);
									}
								}
								if (num >= scriptEntity.scriptDictionary.Keys.Count)
								{
									num = new Random().Next(0, scriptEntity.scriptDictionary.Keys.Count);
								}
								if (scriptEntity.scriptKey != "Random")
								{
									value2 = scriptEntity.scriptDictionary[scriptEntity.scriptKey];
									key = scriptEntity.scriptKey;
								}
								else
								{
									value2 = scriptEntity.scriptDictionary.ElementAt(num).Value;
									key = scriptEntity.scriptDictionary.ElementAt(num).Key;
								}
							}
							lblStatusMsg.Text = "Running script " + key;
						}
					});
					if (value2 == "")
					{
						txtScriptChungRRS.Invoke((MethodInvoker)delegate
						{
							value2 = txtScriptChungRRS.Text;
						});
					}
					excuteScript(value2);
					Invoke((MethodInvoker)delegate
					{
						rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0];
					});
				}
				catch
				{
					Invoke((MethodInvoker)delegate
					{
						rRSListViewItemFromBackupObj.BackColor = Color.LightBlue;
						rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi chạy script";
					});
				}
			}
			Invoke((MethodInvoker)delegate
			{
				listViewRRS.SelectedIndices.Clear();
				rRSListViewItemFromBackupObj.Selected = true;
			});
			cmd.sendtext("{HOME}");
			cmd.close("all");
			Thread.Sleep(3000);
			try
			{
				saverrsthread(rRSListViewItemFromBackupObj);
			}
			catch
			{
				Invoke((MethodInvoker)delegate
				{
					rRSListViewItemFromBackupObj.BackColor = Color.LightBlue;
					rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi lưu backup";
				});
			}
			Invoke((MethodInvoker)delegate
			{
				rRSListViewItemFromBackupObj.BackColor = Color.Lime;
				rRSListViewItemFromBackupObj.Checked = false;
				listViewRRS.Refresh();
				try
				{
					savecheckedssh();
				}
				catch
				{
				}
			});
		}
		catch
		{
			Invoke((MethodInvoker)delegate
			{
				rRSListViewItemFromBackupObj.BackColor = Color.LightBlue;
				rRSListViewItemFromBackupObj.SubItems[5].Text = rRSListViewItemFromBackupObj.SubItems[5].Text.Split(new string[1] { "<>" }, StringSplitOptions.None)[0] + " <>Lỗi open app & run rrs";
			});
		}
	}

	private bool openOfferLink(offerItem item)
	{
		int lime = offerListItem.IndexOf(item);
		string param = "";
		bool checksml = false;
		bool checkbundleIdentity = false;
		string scriptURL1 = "";
		string scriptURL2 = "";
		string scriptAppstore = "";
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			maxTimeOpenApp = (int)numMaxLoadUrl.Value;
			lblStatusMsg.Text = "Opening: " + item.offerURL.Replace("http://", "").Replace("https://", "");
			if (checkIDFA.Checked)
			{
				param = txtIDFAParam.Text;
			}
			checksml = checkSmartLink.Checked;
			checkbundleIdentity = checkAppWrong.Checked;
			scriptURL1 = txtScriptURL1.Text;
			scriptURL2 = txtScriptURL2.Text;
			scriptAppstore = txtScriptAppstore.Text;
		});
		if (scriptURL1 != "")
		{
			try
			{
				excuteScript(scriptURL1);
			}
			catch
			{
			}
		}
		if (noloadurl)
		{
			return true;
		}
		string text = item.offerURL;
		if (!string.IsNullOrEmpty(param))
		{
			text = text + ((text.IndexOf("?") >= 0) ? "&" : "?") + param;
		}
		text = text.Trim().Replace(" ", "%20").Replace("{may}", Text.Split('|')[0].Trim());
		DateTime now = DateTime.Now;
		DateTime now2 = DateTime.Now;
		cmdResult.openURL = false;
		cmd.openURL(text);
		do
		{
			Thread.Sleep(1000);
			if ((DateTime.Now - now).Seconds > 5)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Open URL: " + item.offerURL.Replace("http://", "").Replace("https://", "");
				});
				cmd.openURL(text);
				now = DateTime.Now;
			}
			if ((DateTime.Now - now2).TotalSeconds > 60.0)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Open offer link timeouted";
				});
				return false;
			}
		}
		while (!cmdResult.openURL);
		Thread.Sleep(5000);
		if (scriptURL2 != "")
		{
			try
			{
				excuteScript(scriptURL2);
			}
			catch
			{
			}
		}
		listView1.Invoke((MethodInvoker)delegate
		{
			listView1.Items[lime].SubItems[1].BackColor = Color.Lime;
			listView1.Items[lime].SubItems[2].BackColor = Color.Yellow;
			listView1.Refresh();
			maxTimeOpenApp = (int)numMaxLoadUrl.Value;
		});
		if (checksml || checkbundleIdentity)
		{
			Thread.Sleep(20000);
		}
		cmdResult.frontAppByID = "";
		cmd.getfront();
		Thread.Sleep(2000);
		now = DateTime.Now;
		while (!(cmdResult.frontAppByID != "") || !(cmdResult.frontAppByID != "com.apple.mobilesafari"))
		{
			if (safariX.Value != -1m)
			{
				cmd.touch((double)itunesX.Value, (double)itunesY.Value);
				Thread.Sleep(600);
				cmd.touch((double)safariX.Value, (double)safariY.Value);
				Thread.Sleep(600);
				if (safariX3.Value > 0m)
				{
					cmd.touch((double)safariX3.Value, (double)safariY3.Value);
					Thread.Sleep(300);
				}
			}
			if ((DateTime.Now - now).TotalSeconds > (double)maxTimeOpenApp)
			{
				if (cmdResult.frontAppByID == "")
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Get front app timeout";
					});
				}
				if (cmdResult.frontAppByID != "")
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Skip safari detected";
					});
				}
				return false;
			}
			cmd.getfront();
			Thread.Sleep(1000);
		}
		if (scriptAppstore != "")
		{
			try
			{
				excuteScript(scriptAppstore);
			}
			catch
			{
			}
		}
		if (checksml)
		{
			string script = "runlua('appstore.lua')";
			excuteScript(script);
		}
		return true;
	}

	private void pausescript_Click(object sender, EventArgs e)
	{
		try
		{
			ThreadManager.getInstance().tryStopThread("ExeScriptThread");
			btnPlayScript.BackgroundImage = Resources.Play_icon__1_;
			scriptstatus = "stop";
			pausescript.Enabled = false;
			cmd.randomtouchstop();
		}
		catch
		{
		}
	}

	private void pausescript_Click_2(object sender, EventArgs e)
	{
		try
		{
			ThreadManager.getInstance().tryStopThread("ExeScriptThreadAL");
			scriptstatus = "stop";
			btnTestScriptAL.Enabled = true;
			btnStopScriptAL.Enabled = false;
			cmd.randomtouchstop();
		}
		catch
		{
		}
	}

	private void pausescript_Click_3(object sender, EventArgs e)
	{
		try
		{
			ThreadManager.getInstance().tryStopThread("ExeScriptThreadRRS");
			scriptstatus = "stop";
			btnTestScript.Enabled = true;
			btnStopScript.Enabled = false;
			cmd.randomtouchstop();
		}
		catch
		{
		}
	}

	private void protectDataBtn_Click(object sender, EventArgs e)
	{
		if (listViewAppFolders.SelectedItems.Count <= 0)
		{
			MessageBox.Show("File not selected. please choose one file or folder");
			return;
		}
		string path = textBox10.Text + listViewAppFolders.SelectedItems[0].Text;
		cmd.addProtectData(path);
	}

	private void proxytool_SelectedIndexChanged(object sender, EventArgs e)
	{
		NetworkHelper.currentFakeIP = "";
		label23.Text = "";
		ipAddressControl1.Enabled = true;
		numericPort.Enabled = true;
		btProxyApply.Enabled = true;
		tempproxytool = combProxytool.Text;
		if (combProxytool.Text == "SSH")
		{
			IEnumerable<string> enumerable = listssh.Select((ssh x) => x.country).Distinct();
			combCountry.Items.Clear();
			foreach (string item in enumerable)
			{
				combCountry.Items.Add(item);
			}
			if (combCountry.Items.Count > 0)
			{
				combCountry.Text = combCountry.Items[0].ToString();
			}
		}
		else if (combProxytool.Text == "Vip72")
		{
			combCountry.Items.Clear();
			foreach (countrycode item2 in RunData.getInstance().listCountryCode)
			{
				combCountry.Items.Add(item2.country);
			}
			combCountry.SelectedIndex = 0;
		}
		else if (combProxytool.Text == "Luminati")
		{
			combCountry.Items.Clear();
			foreach (string item3 in countrylistlumi)
			{
				if (item3 != "Random")
				{
					combCountry.Items.Add(item3);
				}
			}
			combCountry.SelectedIndex = 0;
		}
		else if (combProxytool.Text == "Microleaves")
		{
			combCountry.Items.Clear();
			foreach (string item4 in countrylistlumi)
			{
				combCountry.Items.Add(item4);
			}
			try
			{
				combCountry.SelectedIndex = 0;
			}
			catch
			{
			}
		}
		else if (combProxytool.Text.IndexOf("SSHServer") >= 0)
		{
			string text = sshserver2;
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(string.Concat(text + "/sshserver.php?country=check"));
			httpWebRequest.UserAgent = "autoileadios";
			try
			{
				Stream responseStream = httpWebRequest.GetResponse().GetResponseStream();
				string text2 = new StreamReader(responseStream).ReadToEnd();
				if (text2.EndsWith("|"))
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				string[] array = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
				combCountry.Items.Clear();
				ComboBox.ObjectCollection items = combCountry.Items;
				object[] items2 = array;
				items.AddRange(items2);
				combCountry.SelectedIndex = 0;
			}
			catch
			{
				combProxytool.Text = "Direct";
				MessageBox.Show("Error connect to SSH Server");
			}
		}
		else if (combProxytool.Text == "Proxy SOCKS")
		{
			combCountry.Items.Clear();
		}
		else if (combProxytool.Text == "Proxy SOCKS 2")
		{
			combCountry.Items.Clear();
		}
		else if (combProxytool.Text == "Proxy HTTPS")
		{
			combCountry.Items.Clear();
		}
		else if (combProxytool.Text == "Shadowrocket")
		{
			combCountry.Items.Clear();
		}
		if (combProxytool.Text == "Tinsoftsv")
		{
			using WebClient webClient = new WebClient();
			string value = webClient.DownloadString("http://proxy.tinsoftsv.com/api/getLocations.php");
			Tinsoftsv tinsoftsv = JsonConvert.DeserializeObject<Tinsoftsv>(value);
			combCountry.Items.Clear();
			foreach (LocationTinsoft datum in tinsoftsv.data)
			{
				combCountry.Items.Add(datum);
			}
			if (combCountry.Items.Count > 0)
			{
				combCountry.Text = combCountry.Items[0].ToString();
			}
		}
		else if (combProxytool.Text.IndexOf("Custom") >= 0)
		{
			combCountry.Items.Clear();
		}
		else if (combProxytool.Text == "Direct")
		{
			combCountry.Items.Clear();
			combCountry.Items.Add("JP");
			combCountry.SelectedIndex = 0;
			try
			{
				cmd.disableProxy();
				btProxyApply.Text = "Enable Proxy";
				btProxyApply.BackColor = Color.Aqua;
				label23.Invoke((MethodInvoker)delegate
				{
					label23.Text = "No Proxy";
				});
			}
			catch
			{
			}
		}
		try
		{
			button18_Click(null, null);
		}
		catch
		{
		}
		saveProxySetting();
	}

	private void randominfo8()
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Getting new info...";
		});
		float num = (passnewtime + 1) * 100 / (runtime + 1);
		if (runtime == 0)
		{
			num = 0f;
		}
		bool checkpn = false;
		int value = 0;
		checkPassnew.Invoke((MethodInvoker)delegate
		{
			checkpn = checkPassnew.Checked;
			value = (int)numRatepassmew.Value;
			if (string.IsNullOrEmpty(NetworkHelper.currentCountry) && combCountry.Text.Length == 2)
			{
				NetworkHelper.currentCountry = combCountry.Text;
			}
		});
		if (checkpn && num <= (float)value && !string.IsNullOrEmpty(NetworkHelper.currentCountry))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Getting old device info...";
			});
			passnewtime++;
			randominfo8idfa();
			return;
		}
		double minver = 12.0;
		double maxver = 12.4;
		try
		{
			combMinVer.Invoke((MethodInvoker)delegate
			{
				minver = double.Parse(combMinVer.Text);
				maxver = double.Parse(combMaxVer.Text);
			});
		}
		catch
		{
		}
		idfaold = "";
		string value2 = "";
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (cbiPadModel.Checked || cbiPhoneModel.Checked)
		{
			if (cbiPadModel.Checked)
			{
				list.Add("iPad");
			}
			if (cbiPhoneModel.Checked)
			{
				list.Add("iPhone");
			}
			value2 = list.OrderBy((string s) => Guid.NewGuid()).First();
		}
		string text = "";
		new Encryptor();
		new Decryptor();
		List<double> list3 = ios_fake;
		List<double> list4 = new List<double>();
		foreach (double item in list3)
		{
			if (item >= minver && item <= maxver)
			{
				list4.Add(item);
			}
		}
		text = list4.OrderBy((double s) => Guid.NewGuid()).First().ToString();
		double num2 = double.Parse(text.ToString());
		if (text.Length == 2)
		{
			text += ".0";
		}
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("Model", DeviceInfo.DeviceModel);
		nameValueCollection.Add("Serial", DeviceInfo.SerialNumber);
		nameValueCollection.Add("FakeVersion", text);
		nameValueCollection.Add("FakeType", value2);
		nameValueCollection.Add("Ip", NetworkHelper.currentFakeIP);
		nameValueCollection.Add("Country", NetworkHelper.currentCountry);
		string address = serverhost1 + "getinfohplead.php";
		try
		{
			byte[] bytes;
			using (WebClient webClient = new WebClient())
			{
				webClient.Headers.Add("user-agent", privatekey);
				bytes = webClient.UploadValues(address, nameValueCollection);
			}
			string encryptedBase = Encoding.UTF8.GetString(bytes);
			Decryptor decryptor = new Decryptor();
			string value3 = decryptor.Decrypt(decryptor.Decrypt(encryptedBase, privatekey), DeviceInfo.SerialNumber);
			DeviceFake deviceFake = JsonConvert.DeserializeObject<DeviceFake>(value3);
			DataDevice data = new DataDevice();
			data.build = deviceFake.buildversion;
			data.build2 = deviceFake.build2;
			data.model = deviceFake.model;
			data.name = nameFormalFormat(deviceFake.name.Replace("_", " "));
			data.version = deviceFake.version;
			data.webkit = deviceFake.webkit;
			data.safari = deviceFake.safari;
			data.bssid = randomMacAddressBSSID();
			data.ssid = RandomWifiName(6).ToUpper();
			Random random = new Random();
			data.brightness = "0." + random.Next(300000, 999999);
			data.wifiStrength = "0." + random.Next(300000, 999999);
			data.idfa = idfaGen();
			data.vendor = idfaGen();
			data.screen = "";
			string plainText = "[" + JsonConvert.SerializeObject(data) + "]";
			string text2 = Base64Encode(plainText);
			string text3 = changeNewInfo(text2);
			lbFakeDevice.Invoke((MethodInvoker)delegate
			{
				if (text3 != "")
				{
					lbFakeDevice.Text = data.model + " - " + data.version;
					lbFakeDevice2.Text = data.model + " - " + data.version;
					string[] array = text3.Split(new string[1] { "||" }, StringSplitOptions.None);
					olddv = new OldDevice();
					olddv.model = array[0];
					olddv.version = array[1];
					olddv.build_version = array[2];
					olddv.build2 = array[2];
					olddv.name = array[3];
					olddv.webkit = array[4];
					olddv.safari = array[5];
					olddv.idfa = array[6];
					olddv.vendorid = array[7];
					olddv.type = ((array[0].IndexOf("iPad") == 0) ? "iPad" : "iPhone");
					olddv.country = NetworkHelper.currentCountry;
					try
					{
						string text4 = "";
						olddv.carrier = "";
						olddv.screen_size = "0|0|0";
						using (WebClient webClient2 = new WebClient())
						{
							text4 = webClient2.DownloadString(serverhost1 + "getcarrier.php?country=" + NetworkHelper.currentCountry + "&model=iPhone" + array[0]);
						}
						string[] array2 = text4.Split(new string[1] { "||" }, StringSplitOptions.None);
						if (text4 != "")
						{
							olddv.screen_size = array2[1];
							olddv.carrier = array2[0];
						}
					}
					catch
					{
					}
					bool fakescreen = false;
					c_fakescreen.Invoke((MethodInvoker)delegate
					{
						fakescreen = c_fakescreen.Checked;
					});
					if (fakescreen)
					{
						if (olddv.screen_size.Split('|').Count() > 2)
						{
							cmd.changescreen(enable: true, double.Parse(olddv.screen_size.Split('|')[0]), double.Parse(olddv.screen_size.Split('|')[1]), double.Parse(olddv.screen_size.Split('|')[2]));
						}
						else
						{
							cmd.changescreen(enable: false, 0.0, 0.0, 0.0);
						}
					}
					else
					{
						cmd.changescreen(enable: false, 0.0, 0.0, 0.0);
					}
				}
				else
				{
					lbFakeDevice.Text = "Fake device fail!";
					lbFakeDevice2.Text = "Fake device fail!";
				}
			});
			fakeLanIP();
		}
		catch
		{
			lbFakeDevice.Invoke((MethodInvoker)delegate
			{
				lbFakeDevice.Text = "Fake device fail!";
				lbFakeDevice2.Text = "Fake device fail!";
			});
		}
	}

	private void randominfo91(bool newdevice = false)
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Getting new info...";
		});
		float num = (passnewtime + 1) * 100 / (runtime + 1);
		if (runtime == 0)
		{
			num = 0f;
		}
		bool checkpn = false;
		bool fakescreen = false;
		bool getNewonServer = true;
		int value = 0;
		checkPassnew.Invoke((MethodInvoker)delegate
		{
			checkpn = checkPassnew.Checked;
			value = (int)numRatepassmew.Value;
			fakescreen = c_fakescreen.Checked;
			if (string.IsNullOrEmpty(NetworkHelper.currentCountry) && combCountry.Text.Length == 2)
			{
				NetworkHelper.currentCountry = combCountry.Text;
			}
		});
		if (newdevice || (checkpn && num <= (float)value))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Getting old device info...";
			});
			if (listDeviceGeneral.Count == 0)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "List Old Device is Empty...";
					checkPassnew.Checked = false;
					getNewonServer = true;
				});
			}
			else
			{
				passnewtime++;
				getNewonServer = false;
			}
		}
		try
		{
			if (getNewonServer)
			{
				double minver = 12.0;
				double maxver = 12.4;
				try
				{
					combMinVer.Invoke((MethodInvoker)delegate
					{
						minver = double.Parse(combMinVer.Text);
						maxver = double.Parse(combMaxVer.Text);
					});
				}
				catch
				{
				}
				string value2 = "";
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				if (cbiPadModel.Checked || cbiPhoneModel.Checked)
				{
					if (cbiPadModel.Checked)
					{
						list.Add("iPad");
					}
					if (cbiPhoneModel.Checked)
					{
						list.Add("iPhone");
					}
					value2 = list.OrderBy((string s) => Guid.NewGuid()).First();
				}
				string text = "";
				new Encryptor();
				new Decryptor();
				List<double> list3 = ios_fake;
				List<double> list4 = new List<double>();
				foreach (double item in list3)
				{
					if (item >= minver && item <= maxver)
					{
						list4.Add(item);
					}
				}
				text = list4.OrderBy((double s) => Guid.NewGuid()).First().ToString();
				if (text.Length == 2)
				{
					text += ".0";
				}
				NameValueCollection nameValueCollection = new NameValueCollection();
				nameValueCollection.Add("Model", DeviceInfo.DeviceModel);
				nameValueCollection.Add("Serial", DeviceInfo.SerialNumber);
				nameValueCollection.Add("FakeVersion", text);
				nameValueCollection.Add("FakeType", value2);
				string address = serverhost1 + "corona.php";
				while (true)
				{
					try
					{
						byte[] bytes;
						using (WebClient webClient = new WebClient())
						{
							webClient.Headers.Add("user-agent", privatekey9);
							bytes = webClient.UploadValues(address, nameValueCollection);
						}
						string encryptedBase = Encoding.UTF8.GetString(bytes);
						Decryptor decryptor = new Decryptor();
						string value3 = decryptor.Decrypt(decryptor.Decrypt(encryptedBase, privatekey9), DeviceInfo.SerialNumber);
						Random random = new Random();
						currentDeviceGeneral.DeviceIDFA = "random";
						currentDeviceGeneral.DeviceIDFV = "random";
						currentDeviceGeneral.IOPlatformUUID = "random";
						currentDeviceGeneral = JsonConvert.DeserializeObject<DeviceGeneral>(value3);
						currentDeviceGeneral.EthernetIPv4Address = NetworkHelper.randomLocalIpAddress();
						currentDeviceGeneral.EthernetIPv6Address = radomIpv6();
						currentDeviceGeneral.EthernetBSSID = randomMacAddressBSSID();
						currentDeviceGeneral.EthernetMacAddress = randomMacAddress();
						currentDeviceGeneral.BluetoothAddress = increMAC(currentDeviceGeneral.EthernetMacAddress);
						currentDeviceGeneral.EthernetSSID = RandomWifiName(6);
						currentDeviceGeneral.SerialNumber = randomSerial(currentDeviceGeneral.Year);
						currentDeviceGeneral.UniqueChipID = randomECID();
						currentDeviceGeneral.DeviceToken = randomDeviceToken();
						currentDeviceGeneral.DeviceUDID = generationUDID(currentDeviceGeneral.SerialNumber, currentDeviceGeneral.UniqueChipID, currentDeviceGeneral.EthernetMacAddress, currentDeviceGeneral.BluetoothAddress);
						currentDeviceGeneral.InverseDeviceID = hashS(currentDeviceGeneral.DeviceUDID);
						currentDeviceGeneral.FakeScreen = fakescreen.ToString();
						currentDeviceGeneral.ScreenBrightness = "0." + random.Next(300000, 999999);
						currentDeviceGeneral.SystemName = ((currentDeviceGeneral.ProductType.IndexOf("iPhone") >= 0) ? "iPhone OS" : "iPad OS");
						currentDeviceGeneral.DeviceType = ((currentDeviceGeneral.ProductType.IndexOf("iPhone") >= 0) ? "iPhone" : "iPad");
						currentDeviceGeneral.UserAgent = "Mozilla/5.0 (" + currentDeviceGeneral.DeviceType + "; CPU " + currentDeviceGeneral.DeviceType + " OS " + currentDeviceGeneral.OSVersion.Replace(".", "_") + " like Mac OS X) AppleWebKit/" + currentDeviceGeneral.UA_Webkit + " (KHTML, like Gecko) Version/" + currentDeviceGeneral.UA_Version + " Mobile/" + currentDeviceGeneral.UA_BuildVersion + " Safari/" + currentDeviceGeneral.UA_Safari;
						currentDeviceGeneral.WifiStrength = "0." + random.Next(300000, 999999);
					}
					catch
					{
						continue;
					}
					break;
				}
			}
			else
			{
				int index = new Random().Next(0, listDeviceGeneral.Count());
				currentDeviceGeneral = listDeviceGeneral.ElementAt(index);
				listDeviceGeneral.Remove(currentDeviceGeneral);
				string contents = JsonConvert.SerializeObject(listDeviceGeneral);
				string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa2.dat";
				File.WriteAllText(path, contents);
				label130.Invoke((MethodInvoker)delegate
				{
					label130.Text = "Count: " + listDeviceGeneral.Count;
				});
			}
			string plainText = "[" + JsonConvert.SerializeObject(currentDeviceGeneral) + "]";
			string text2 = Base64Encode(plainText);
			cmdResult.hpDeviceInfo = "";
			cmd.hpDeviceInfo(text2);
			DateTime now = DateTime.Now;
			while (string.IsNullOrEmpty(cmdResult.hpDeviceInfo) && !((DateTime.Now - now).TotalSeconds > 10.0))
			{
			}
			lbFakeDevice.Invoke((MethodInvoker)delegate
			{
				if (!string.IsNullOrEmpty(cmdResult.hpDeviceInfo))
				{
					lbFakeDevice.Text = currentDeviceGeneral.DeviceGeneration + " - " + currentDeviceGeneral.ProductType + " - " + currentDeviceGeneral.OSVersion;
				}
				else
				{
					lbFakeDevice.Text = "Fake device fail!";
				}
			});
			try
			{
				string[] array = cmdResult.hpDeviceInfo.Split(new string[1] { "||" }, StringSplitOptions.None);
				if (array.Length > 2)
				{
					currentDeviceGeneral.DeviceIDFA = array[0];
					currentDeviceGeneral.DeviceIDFV = array[1];
					currentDeviceGeneral.IOPlatformUUID = array[2];
				}
			}
			catch
			{
			}
			fakeLanIP();
		}
		catch
		{
			lbFakeDevice.Invoke((MethodInvoker)delegate
			{
				lbFakeDevice.Text = "Fake device fail!";
			});
		}
	}

	private void randominfo9(bool newdevice = false)
	{
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected O, but got Unknown
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Expected O, but got Unknown
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Getting new info...";
		});
		float num = (passnewtime + 1) * 100 / (runtime + 1);
		if (runtime == 0)
		{
			num = 0f;
		}
		bool checkpn = false;
		bool fakescreen = false;
		bool getNewonServer = true;
		bool hideIDFA = false;
		bool fake4g = false;
		int value = 0;
		string latitude_val = "";
		string longtitude_val = "";
		checkPassnew.Invoke((MethodInvoker)delegate
		{
			checkpn = checkPassnew.Checked;
			value = (int)numRatepassmew.Value;
			fake4g = c_fake4g.Checked;
			fakescreen = c_fakescreen.Checked;
			hideIDFA = cbHideIDFA.Checked;
			latitude_val = ((double)latitude.Value).ToString();
			longtitude_val = ((double)longtitude.Value).ToString();
			if (string.IsNullOrEmpty(NetworkHelper.currentCountry) && combCountry.Text.Length == 2)
			{
				NetworkHelper.currentCountry = combCountry.Text;
			}
		});
		if (newdevice || (checkpn && num <= (float)value))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Getting old device info...";
			});
			if (listDeviceGeneral.Count == 0)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "List Old Device is Empty...";
					checkPassnew.Checked = false;
					getNewonServer = true;
				});
			}
			else
			{
				passnewtime++;
				getNewonServer = false;
			}
		}
		try
		{
			double minver = 12.0;
			double maxver = 12.4;
			int indexMinver = 0;
			int indexMaxver = 0;
			try
			{
				combMinVer.Invoke((MethodInvoker)delegate
				{
					minver = double.Parse(combMinVer.Text);
					maxver = double.Parse(combMaxVer.Text);
					indexMinver = combMinVer.SelectedIndex;
					indexMaxver = combMaxVer.SelectedIndex;
				});
			}
			catch
			{
			}
			string value2 = "";
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (cbiPadModel.Checked || cbiPhoneModel.Checked)
			{
				if (cbiPadModel.Checked)
				{
					list.Add("iPad");
				}
				if (cbiPhoneModel.Checked)
				{
					list.Add("iPhone");
				}
				value2 = list.OrderBy((string s) => Guid.NewGuid()).First();
			}
			string versionFake = "";
			new Encryptor();
			new Decryptor();
			List<double> list3 = ios_fake;
			List<double> list4 = new List<double>();
			foreach (double item in list3)
			{
				if (item >= minver && item <= maxver)
				{
					list4.Add(item);
				}
			}
			if (list4.Count == 0)
			{
				for (int num2 = indexMinver; num2 <= indexMaxver; num2++)
				{
					list4.Add(list3[num2]);
				}
			}
			if (list4.Count == 0)
			{
				list4 = new List<double>
				{
					17.0, 17.1, 17.2, 17.3, 17.4, 17.5, 17.6, 17.7, 18.0, 18.1,
					18.2, 18.3, 18.4
				};
			}
			versionFake = list4.OrderBy((double s) => Guid.NewGuid()).First().ToString();
			if (versionFake.Length == 2)
			{
				versionFake += ".0";
			}
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Fake " + versionFake;
			});
			NameValueCollection reqparm = new NameValueCollection();
			reqparm.Add("Model", DeviceInfo.DeviceModel);
			reqparm.Add("Serial", DeviceInfo.SerialNumber);
			reqparm.Add("FakeVersion", versionFake);
			reqparm.Add("FakeType", value2);
			string text = serverhost1 + "corrona.php";
			if (portver == 2702)
			{
				text = serverhost1 + "corroona.php";
			}
			while (true)
			{
				try
				{
					HttpClient val = new HttpClient();
					string encryptedBase;
					try
					{
						FormUrlEncodedContent val2 = new FormUrlEncodedContent(reqparm.AllKeys.Select((string k) => new KeyValuePair<string, string>(k, reqparm[k])));
						HttpResponseMessage result = val.PostAsync(text, (HttpContent)(object)val2).Result;
						result.EnsureSuccessStatusCode();
						byte[] result2 = result.Content.ReadAsByteArrayAsync().Result;
						encryptedBase = Encoding.UTF8.GetString(result2);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					Decryptor decryptor = new Decryptor();
					string value3 = decryptor.Decrypt(decryptor.Decrypt(encryptedBase, privatekey9), DeviceInfo.SerialNumber);
					Random random = new Random();
					currentDeviceGeneral = JsonConvert.DeserializeObject<DeviceGeneral>(value3);
					currentDeviceGeneral.EthernetIPv4Address = NetworkHelper.randomLocalIpAddress();
					currentDeviceGeneral.EthernetIPv6Address = radomIpv6();
					currentDeviceGeneral.EthernetBSSID = randomMacAddressBSSID();
					currentDeviceGeneral.EthernetMacAddress = randomMacAddress();
					currentDeviceGeneral.BluetoothAddress = increMAC(currentDeviceGeneral.EthernetMacAddress);
					currentDeviceGeneral.EthernetSSID = RandomWifiName(6);
					currentDeviceGeneral.SerialNumber = randomSerial(currentDeviceGeneral.Year);
					currentDeviceGeneral.UniqueChipID = randomECID();
					currentDeviceGeneral.DeviceToken = randomDeviceToken();
					currentDeviceGeneral.DeviceUDID = generationUDID(currentDeviceGeneral.SerialNumber, currentDeviceGeneral.UniqueChipID, currentDeviceGeneral.EthernetMacAddress, currentDeviceGeneral.BluetoothAddress);
					currentDeviceGeneral.InverseDeviceID = hashS(currentDeviceGeneral.DeviceUDID);
					currentDeviceGeneral.FakeScreen = fakescreen.ToString();
					currentDeviceGeneral.ScreenBrightness = "0." + random.Next(300000, 999999);
					currentDeviceGeneral.SystemName = ((currentDeviceGeneral.ProductType.IndexOf("iPhone") >= 0) ? "iPhone OS" : "iPad OS");
					currentDeviceGeneral.DeviceType = ((currentDeviceGeneral.ProductType.IndexOf("iPhone") >= 0) ? "iPhone" : "iPad");
					currentDeviceGeneral.UserAgent = "Mozilla/5.0 (" + currentDeviceGeneral.DeviceType + "; CPU " + currentDeviceGeneral.DeviceType + " OS " + currentDeviceGeneral.OSVersion.Replace(".", "_") + " like Mac OS X) AppleWebKit/" + currentDeviceGeneral.UA_Webkit + " (KHTML, like Gecko) Version/" + currentDeviceGeneral.UA_Version + " Mobile/" + currentDeviceGeneral.UA_BuildVersion + " Safari/" + currentDeviceGeneral.UA_Safari;
					currentDeviceGeneral.WifiStrength = "0." + random.Next(300000, 999999);
					currentDeviceGeneral.ogirinal_os_version = versionFake;
				}
				catch
				{
					continue;
				}
				break;
			}
			NSDictionary nSDictionary = new NSDictionary();
			if (portver == 2702)
			{
				Random random2 = new Random();
				Carrier carrier = new Carrier();
				if (string.IsNullOrEmpty(NetworkHelper.currentCountry))
				{
					NetworkHelper.currentCountry = "VN";
				}
				List<Carrier> list5 = RunData.getInstance().carrierList.FindAll((Carrier x) => x.ISOCountryCode == NetworkHelper.currentCountry);
				if (list5.Count == 0)
				{
					list5 = RunData.getInstance().carrierList.FindAll((Carrier x) => x.ISOCountryCode.IndexOf(NetworkHelper.currentCountry) >= 0);
				}
				if (list5.Count > 0)
				{
					Random random3 = new Random();
					carrier = list5.ElementAt(random3.Next(0, list5.Count));
					cmd.changecarrier(carrier.CarrierName, carrier.mobileCountryCode, carrier.mobileCarrierCode, NetworkHelper.currentCountry.ToLower());
				}
				else
				{
					cmd.changecarrier("T-Mobile", "orig", "orig", "orig");
				}
				double num3 = 0.2;
				double num4 = 0.9999999999;
				nSDictionary.Add("BatteryPercent", (random2.NextDouble() * (num4 - num3) + num3).ToString());
				nSDictionary.Add("BluetoothAddress", currentDeviceGeneral.BluetoothAddress);
				nSDictionary.Add("CFNetworkVersion", currentDeviceGeneral.CFNetworkVersion);
				nSDictionary.Add("CarrierName", carrier.CarrierName);
				nSDictionary.Add("CellularIPv4Address", NetworkHelper.currentFakeIP);
				nSDictionary.Add("ChipID", random2.Next(10000, 99999).ToString());
				nSDictionary.Add("DarwinKernel", currentDeviceGeneral.DarwinKernel);
				nSDictionary.Add("DarwinRelease", currentDeviceGeneral.DarwinRelease);
				nSDictionary.Add("DeviceANumber", currentDeviceGeneral.DeviceANumber);
				nSDictionary.Add("DeviceGeneration", currentDeviceGeneral.DeviceGeneration);
				nSDictionary.Add("DeviceGraphicChip", currentDeviceGeneral.DeviceGraphicChip);
				nSDictionary.Add("DeviceIDFA", currentDeviceGeneral.DeviceIDFA);
				nSDictionary.Add("DeviceIDFV", currentDeviceGeneral.DeviceIDFV);
				nSDictionary.Add("DeviceModel", currentDeviceGeneral.DeviceModel);
				nSDictionary.Add("DeviceName", currentDeviceGeneral.DeviceName);
				nSDictionary.Add("DeviceScale", currentDeviceGeneral.DeviceScale);
				nSDictionary.Add("DeviceToken", currentDeviceGeneral.DeviceToken);
				nSDictionary.Add("DeviceType", currentDeviceGeneral.DeviceType);
				nSDictionary.Add("DeviceUDID", currentDeviceGeneral.DeviceUDID);
				nSDictionary.Add("EthernetBSSID", currentDeviceGeneral.EthernetBSSID);
				nSDictionary.Add("EthernetIPv4Address", currentDeviceGeneral.EthernetIPv4Address);
				nSDictionary.Add("EthernetIPv6Address", currentDeviceGeneral.EthernetIPv6Address);
				nSDictionary.Add("EthernetMacAddress", currentDeviceGeneral.EthernetMacAddress);
				nSDictionary.Add("EthernetSSID", currentDeviceGeneral.EthernetSSID);
				if (fake4g)
				{
					nSDictionary.Add("Fake4G", 1L);
					nSDictionary.Add("NetworkType", "4G");
					nSDictionary.Add("NetworkInterfaces", "Cellular");
				}
				else
				{
					nSDictionary.Add("Fake4G", 0L);
					nSDictionary.Add("NetworkType", "4G");
					nSDictionary.Add("NetworkInterfaces", "Wi-Fi");
				}
				nSDictionary.Add("FakeScreen", currentDeviceGeneral.FakeScreen);
				nSDictionary.Add("GPSEnable", 1L);
				nSDictionary.Add("GPSLatitude", latitude_val);
				nSDictionary.Add("GPSLongitude", longtitude_val);
				nSDictionary.Add("HardwareModel", currentDeviceGeneral.HardwareModel);
				nSDictionary.Add("HardwareProcessor", currentDeviceGeneral.HardwareProcessor);
				nSDictionary.Add("IOPlatformUUID", currentDeviceGeneral.IOPlatformUUID);
				nSDictionary.Add("ISOCountryCode", carrier.ISOCountryCode.ToLower());
				nSDictionary.Add("InverseDeviceID", currentDeviceGeneral.InverseDeviceID);
				nSDictionary.Add("MobileCountryCode", int.Parse(carrier.mobileCountryCode));
				nSDictionary.Add("MobileNetworkCode", int.Parse(carrier.mobileCarrierCode));
				nSDictionary.Add("OSBuildVersion", currentDeviceGeneral.OSBuildVersion);
				nSDictionary.Add("OSVersion", currentDeviceGeneral.OSVersion);
				nSDictionary.Add("ProductType", currentDeviceGeneral.ProductType);
				nSDictionary.Add("ProxyIP", "127.0.0.1");
				nSDictionary.Add("SafariShortVersion", currentDeviceGeneral.UA_Version);
				nSDictionary.Add("SafariVersion", currentDeviceGeneral.UA_Safari);
				nSDictionary.Add("ScreenBrightness", currentDeviceGeneral.ScreenBrightness);
				nSDictionary.Add("ScreenHeight", currentDeviceGeneral.ScreenHeight);
				nSDictionary.Add("ScreenWidth", currentDeviceGeneral.ScreenWidth);
				nSDictionary.Add("SerialNumber", currentDeviceGeneral.SerialNumber);
				nSDictionary.Add("SystemName", currentDeviceGeneral.SystemName);
				nSDictionary.Add("TimezoneName", "Asia/Tokyo");
				nSDictionary.Add("UniqueChipID", currentDeviceGeneral.UniqueChipID);
				nSDictionary.Add("UserAgent", currentDeviceGeneral.UserAgent);
				nSDictionary.Add("UserAgentApp", currentDeviceGeneral.UserAgent.Split(new string[1] { "Version" }, StringSplitOptions.None)[0].Trim() + " Mobile/15E148");
				nSDictionary.Add("WifiStrength", currentDeviceGeneral.WifiStrength);
				nSDictionary.Add("fakeIDFAiOS14", 1L);
				nSDictionary.Add("SaveLogs", "0");
				nSDictionary.Add("original_osbuildversion", "19H390");
				nSDictionary.Add("original_producttype", DeviceInfo.DeviceModel);
				nSDictionary.Add("original_version", DeviceInfo.DeviceOSVersion);
				nSDictionary.Add("ProxyEnable", "False");
				nSDictionary.Add("ProxyHost", ipAddressControl1.Text);
				nSDictionary.Add("ProxyPort", numericPort.Value.ToString());
				nSDictionary.Add("Referer", "");
			}
			string text2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "/com.kidsautopro.deviceinfo.plist";
			PropertyListParser.SaveAsXml(nSDictionary, new FileInfo(text2));
			string username = "root";
			string password = "alpine";
			string directory = "/private/var/mobile/Library/Preferences";
			int num5 = 0;
			using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
			{
				try
				{
					sftpClient.Connect();
					num5++;
					upfile(sftpClient, text2, directory, showpercent: false);
					sftpClient.Disconnect();
					lbFakeDevice.Invoke((MethodInvoker)delegate
					{
						lbFakeDevice.Text = currentDeviceGeneral.DeviceGeneration + " - " + currentDeviceGeneral.ProductType + " - " + currentDeviceGeneral.OSVersion;
						lbFakeDevice2.Text = currentDeviceGeneral.DeviceGeneration + " - " + currentDeviceGeneral.ProductType + " - " + currentDeviceGeneral.OSVersion;
					});
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.Message);
					lbFakeDevice.Invoke((MethodInvoker)delegate
					{
						lbFakeDevice.Text = "Fake device fail1!";
						lbFakeDevice2.Text = "Fake device fail1!";
					});
				}
			}
			try
			{
				File.Delete(text2);
			}
			catch
			{
			}
			fakeLanIP();
			Thread.Sleep(1000);
			fakeRegionInfo();
		}
		catch (Exception ex2)
		{
			lbFakeDevice.Invoke((MethodInvoker)delegate
			{
				lbFakeDevice.Text = "Fake device fail2!";
				lbFakeDevice2.Text = "Fake device fail2!";
			});
			Console.WriteLine(ex2.ToString());
		}
	}

	public string nameFormalFormat(string inString)
	{
		string text = string.Empty;
		string empty = string.Empty;
		try
		{
			if (string.IsNullOrEmpty(inString))
			{
				return string.Empty;
			}
			inString = inString.Trim();
			if (string.IsNullOrEmpty(inString))
			{
				return string.Empty;
			}
			char[] separator = new char[1] { ' ' };
			string[] array = inString.Split(separator);
			int num = 0;
			int num2 = 0;
			for (num = 0; num < array.Length; num++)
			{
				string text2 = array[num].Trim();
				num2 = text2.IndexOf("-");
				char[] array2 = text2.ToCharArray();
				if (array2.Length > 3)
				{
					text2 = ((!char.IsLower(array2[1]) || !char.IsUpper(array2[2])) ? (text2.Substring(0, 1).ToUpper() + text2.Substring(1).ToLower()) : (text2.Substring(0, 1).ToUpper() + text2.Substring(1, 1).ToLower() + text2.Substring(2, 1).ToUpper() + text2.Substring(3).ToLower()));
				}
				if (num2 > 0)
				{
					text2 = text2.Substring(0, num2 + 1) + text2.Substring(num2 + 1, 1).ToUpper() + text2.Substring(num2 + 2);
				}
				text = ((num <= 0) ? text2 : (text + " " + text2));
			}
		}
		catch (Exception ex)
		{
			text = inString;
			empty = ex.Message;
		}
		return text;
	}

	private void randominfo8idfa()
	{
		if (listOldDevice != null && listOldDevice.Count > 0)
		{
			Console.WriteLine("Get old device info");
			float minver = 10f;
			float maxver = 10f;
			try
			{
				combMinVer.Invoke((MethodInvoker)delegate
				{
					minver = float.Parse(combMinVer.Text);
					maxver = float.Parse(combMaxVer.Text);
				});
			}
			catch
			{
			}
			int index = new Random().Next(0, listOldDevice.Count());
			OldDevice oldDevice = listOldDevice.ElementAt(index);
			listOldDevice.RemoveAt(index);
			string contents = JsonConvert.SerializeObject(listOldDevice);
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa.dat";
			File.WriteAllText(path, contents);
			label130.Invoke((MethodInvoker)delegate
			{
				label130.Text = "Count: " + listOldDevice.Count;
			});
			float num = 0f;
			string[] array = oldDevice.version.Split('.');
			if (array.Length == 1)
			{
				num = float.Parse(array[0]);
			}
			else if (array.Length >= 2)
			{
				num = float.Parse(array[0] + "." + array[1]);
			}
			if (num < minver)
			{
				randominfo8idfa();
			}
			if (num > maxver)
			{
				randominfo8idfa();
			}
			DataDevice dataDevice = new DataDevice();
			dataDevice.model = oldDevice.model;
			dataDevice.version = oldDevice.version;
			dataDevice.build = oldDevice.build_version;
			dataDevice.build2 = oldDevice.build2;
			if (string.IsNullOrEmpty(dataDevice.build2))
			{
				dataDevice.build2 = oldDevice.build_version;
			}
			if (dataDevice.version.IndexOf("13") >= 0 || dataDevice.version.IndexOf("12.4") >= 0 || dataDevice.version.IndexOf("12.3") >= 0 || dataDevice.version.IndexOf("12.2") >= 0)
			{
				dataDevice.build2 = "15E148";
			}
			dataDevice.name = nameFormalFormat(oldDevice.name.Replace("_", " "));
			dataDevice.webkit = oldDevice.webkit;
			dataDevice.safari = oldDevice.safari;
			dataDevice.idfa = oldDevice.idfa;
			dataDevice.vendor = oldDevice.vendorid;
			dataDevice.bssid = randomMacAddressBSSID();
			dataDevice.ssid = RandomWifiName(6).ToUpper();
			Random random = new Random();
			dataDevice.brightness = "0." + random.Next(300000, 999999);
			dataDevice.wifiStrength = "0." + random.Next(300000, 999999);
			dataDevice.screen = "";
			string plainText = "[" + JsonConvert.SerializeObject(dataDevice) + "]";
			string text = Base64Encode(plainText);
			string text2 = changeOldInfo(text);
			bool fakescreen = false;
			c_fakescreen.Invoke((MethodInvoker)delegate
			{
				fakescreen = c_fakescreen.Checked;
			});
			if (text2 != "")
			{
				string[] array2 = text2.Split(new string[1] { "||" }, StringSplitOptions.None);
				try
				{
					string text3 = "";
					oldDevice.carrier = "";
					oldDevice.screen_size = "0|0|0";
					using (WebClient webClient = new WebClient())
					{
						text3 = webClient.DownloadString(serverhost1 + "getcarrier.php?country=" + NetworkHelper.currentCountry + "&model=iPhone" + array2[0]);
					}
					string[] array3 = text3.Split(new string[1] { "||" }, StringSplitOptions.None);
					if (text3 != "")
					{
						oldDevice.screen_size = array3[1];
						oldDevice.carrier = array3[0];
					}
				}
				catch
				{
				}
				if (fakescreen)
				{
					if (oldDevice.screen_size.Split('|').Count() > 2)
					{
						cmd.changescreen(enable: true, double.Parse(oldDevice.screen_size.Split('|')[0]), double.Parse(oldDevice.screen_size.Split('|')[1]), double.Parse(oldDevice.screen_size.Split('|')[2]));
					}
					else
					{
						cmd.changescreen(enable: false, 0.0, 0.0, 0.0);
					}
				}
				else
				{
					cmd.changescreen(enable: false, 0.0, 0.0, 0.0);
				}
			}
			fakeLanIP();
		}
		else
		{
			button28_Click_1(null, null);
			randominfo8idfa();
		}
	}

	private void fakeLanIP()
	{
		string ip = NetworkHelper.randomLocalIpAddress();
		cmd.changeLanIP(ip);
	}

	private string changeNewInfo(string text)
	{
		cmdResult.deviceInfo = "";
		cmd.changeNewInfo(text);
		DateTime now = DateTime.Now;
		while (cmdResult.deviceInfo == "")
		{
			Thread.Sleep(1000);
			if ((DateTime.Now - now).TotalSeconds > 20.0)
			{
				return "";
			}
		}
		return cmdResult.deviceInfo;
	}

	private string changeHPInfo(string text)
	{
		cmdResult.deviceInfo = "";
		cmd.hpDeviceInfo(text);
		DateTime now = DateTime.Now;
		while (cmdResult.deviceInfo == "")
		{
			Thread.Sleep(1000);
			if ((DateTime.Now - now).TotalSeconds > 20.0)
			{
				return "";
			}
		}
		return cmdResult.deviceInfo;
	}

	private string changeOldInfo(string text)
	{
		cmdResult.deviceInfo = "";
		cmd.changeOldInfo(text);
		DateTime now = DateTime.Now;
		while (cmdResult.deviceInfo == "")
		{
			Thread.Sleep(1000);
			if ((DateTime.Now - now).TotalSeconds > 20.0)
			{
				return "";
			}
		}
		return cmdResult.deviceInfo;
	}

	private void sendolddevice()
	{
		string network = "";
		string autoleadver = "";
		string country = NetworkHelper.currentCountry;
		cbNetworkSave.Invoke((MethodInvoker)delegate
		{
			if (!string.IsNullOrEmpty(country))
			{
				country = combCountry.Text;
			}
			network = cbNetworkSave.Text;
			autoleadver = l_autover.Text;
		});
		try
		{
			if (autoleadver.IndexOf("HpLead:3") >= 0)
			{
				List<DeviceGeneral> list = new List<DeviceGeneral>();
				string path = "C:\\AutoleadManager\\OldDevice\\" + network + "_" + currentDeviceGeneral.OSVersion.Split('.')[0] + "_" + country + "_ver3.txt";
				if (File.Exists(path))
				{
					list = JsonConvert.DeserializeObject<List<DeviceGeneral>>(File.ReadAllText(path));
				}
				list.Add(currentDeviceGeneral);
				try
				{
					File.WriteAllText(path, JsonConvert.SerializeObject(list));
					return;
				}
				catch
				{
					return;
				}
			}
			if (!string.IsNullOrEmpty(olddv.idfa) && olddv.version.IndexOf("10") < 0)
			{
				List<IDFABackup> list2 = new List<IDFABackup>();
				IDFABackup iDFABackup = new IDFABackup();
				iDFABackup.BuildVersion = olddv.build_version;
				iDFABackup.BuildVersion2 = olddv.build2;
				iDFABackup.CountryName = olddv.country;
				iDFABackup.DeviceModel = olddv.model;
				iDFABackup.DeviceName = olddv.name;
				iDFABackup.DeviceScreen = null;
				iDFABackup.DeviceType = olddv.type;
				iDFABackup.IDFA = olddv.idfa;
				iDFABackup.OSVersion = olddv.version;
				iDFABackup.Safari = olddv.safari;
				iDFABackup.Used = false;
				iDFABackup.VendorID = olddv.vendorid;
				iDFABackup.Webkit = olddv.webkit;
				string path2 = "C:\\AutoleadManager\\OldDevice\\" + network + "_" + olddv.version.Split('.')[0] + "-" + olddv.country + ".txt";
				if (File.Exists(path2))
				{
					list2 = JsonConvert.DeserializeObject<List<IDFABackup>>(File.ReadAllText(path2));
				}
				list2.Add(iDFABackup);
				try
				{
					File.WriteAllText(path2, JsonConvert.SerializeObject(list2));
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	public string GetUserAgent(string modelType, string iosversion, string build2, string safari, string webkit)
	{
		string text = iosversion.Split(new string[1] { "." }, StringSplitOptions.None)[0] + ".0";
		string text2 = "iPad";
		if (modelType.IndexOf("iPhone") != -1)
		{
			text2 = "iPhone";
		}
		return "Mozilla/5.0 (" + text2 + "| CPU " + text2 + " OS " + iosversion.Replace(".", "_") + " like Mac OS X) AppleWebKit/" + webkit + " (KHTML, like Gecko) Version/" + text + " Mobile/" + build2 + " Safari/" + safari;
	}

	private void reconnect()
	{
		Invoke((MethodInvoker)delegate
		{
			Text = DeviceIpControl.Text.Split(new string[1] { "." }, StringSplitOptions.None)[3] + " | " + numericPort.Value + " | Reconnecting";
			btConnect.Enabled = false;
		});
		int i;
		for (i = 6; i >= 0; i--)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Tự kết nối lại trong " + i + " giây";
				lblStatusMsg.Refresh();
			});
			Thread.Sleep(1000);
		}
		btConnect.Invoke((MethodInvoker)delegate
		{
			btConnect.Enabled = true;
			if (btConnect.Text == "Connect")
			{
				button2_Click(null, null);
			}
		});
	}

	private void recordPicture_Click(object sender, EventArgs e)
	{
		textBox3.Text = "Touch(" + textBox7.Text + "," + textBox8.Text + ")";
		if (btRecord.Text == "Stop Record")
		{
			double num = Math.Round((DateTime.Now - clicklast).TotalMilliseconds / 1000.0, 2);
			if (num < 1.0 && ((MouseEventArgs)e).X * trackBar1.Value == prevx && ((MouseEventArgs)e).Y * trackBar1.Value == prevy)
			{
				RichTextBox richTextBox = txtScriptSupport;
				richTextBox.Text = richTextBox.Text + "Touch(" + textBox7.Text + "," + textBox8.Text + ")";
			}
			else
			{
				string text = "swipe";
				RichTextBox richTextBox2 = txtScriptSupport;
				richTextBox2.Text = richTextBox2.Text + text + "(" + prevx + "," + prevy + "," + textBox7.Text + "," + textBox8.Text + "," + num + ")";
			}
			txtScriptSupport.Text += "\r\n";
			txtScriptSupport.Focus();
			txtScriptSupport.SelectionStart = txtScriptSupport.Text.Length;
			txtScriptSupport.ScrollToCaret();
			cmd.mouseup(((MouseEventArgs)e).X * trackBar1.Value, ((MouseEventArgs)e).Y * trackBar1.Value);
		}
	}

	private void recordPicture_MouseDown(object sender, MouseEventArgs e)
	{
		if (btRecord.Text == "Stop Record")
		{
			if (recordstep != 0)
			{
				RichTextBox richTextBox = txtScriptSupport;
				string text = richTextBox.Text;
				double num = Math.Round((DateTime.Now - recprev).TotalMilliseconds / 1000.0, 2);
				richTextBox.Text = text + "wait(" + (int)num + ")";
				txtScriptSupport.Text += "\r\n";
				txtScriptSupport.Focus();
				txtScriptSupport.SelectionStart = txtScriptSupport.Text.Length;
				txtScriptSupport.ScrollToCaret();
				recprev = DateTime.Now;
			}
			else
			{
				recprev = DateTime.Now;
			}
			cmd.mousedown(e.X * trackBar1.Value, e.Y * trackBar1.Value);
			prevx = Convert.ToInt32(textBox7.Text);
			prevy = Convert.ToInt32(textBox8.Text);
			clicklast = DateTime.Now;
			recordstep++;
		}
	}

	private void recordPicture_MouseMove(object sender, MouseEventArgs e)
	{
		TextBox textBox = textBox7;
		textBox.Text = (e.X * trackBar1.Value).ToString();
		TextBox textBox2 = textBox8;
		textBox2.Text = (e.Y * trackBar1.Value).ToString();
		if (btnEnableDisableMouse.Text == "Disable Mouse")
		{
			if (e.Button != MouseButtons.Left || btRecord.Text != "Stop Record")
			{
				cmd.movemouse(e.X * trackBar1.Value, e.Y * trackBar1.Value);
			}
			else
			{
				cmd.mousedown(e.X * trackBar1.Value, e.Y * trackBar1.Value);
			}
		}
	}

	private void Reset_Click(object sender, EventArgs e)
	{
		btStart.Invoke((MethodInvoker)delegate
		{
			passnewdevicetime.Text = "Passnew: 0";
			runoftime.Text = "Run: 0";
			backupoftime.Text = "Backup: 0";
			backuprate.Text = "Backup Rate: 0%";
			if (btStart.Text == "STOP")
			{
				btnStart_Click(null, null);
				btStart.Refresh();
			}
			if (btStart.Text == "RESUME")
			{
				foreach (object item in listView1.Items)
				{
					ListViewItem listViewItem = (ListViewItem)item;
					listViewItem.SubItems[0].ResetStyle();
					listViewItem.SubItems[1].ResetStyle();
					listViewItem.SubItems[2].ResetStyle();
					listViewItem.SubItems[3].ResetStyle();
					listViewItem.SubItems[4].ResetStyle();
					listView1.Refresh();
				}
				cmd.randomtouchstop();
				btStart.Text = "START";
				btStart.Refresh();
				ThreadManager.getInstance().tryStopThread("AutoLeadThread");
				enableAll();
				cmd.sendtext("{HOME}");
			}
		});
	}

	private void resetStyleListViewRRS()
	{
		listViewRRS.Invoke((MethodInvoker)delegate
		{
			foreach (object item in listViewRRS.Items)
			{
				ListViewItem listViewItem = (ListViewItem)item;
				listViewItem.SubItems[0].ResetStyle();
				listViewItem.SubItems[1].ResetStyle();
				listViewItem.SubItems[2].ResetStyle();
				listViewItem.SubItems[3].ResetStyle();
				listViewItem.SubItems[4].ResetStyle();
				listViewItem.SubItems[5].ResetStyle();
				listViewItem.SubItems[6].ResetStyle();
				listViewItem.SubItems[7].ResetStyle();
				listViewRRS.Refresh();
			}
		});
	}

	private void respringBtn_Click(object sender, EventArgs e)
	{
		cmd.resping();
	}

	private bool restoreRRSData(backup item)
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Restoring data....";
		});
		cmdResult.restore = false;
		cmd.restore(item.filename);
		DateTime now = DateTime.Now;
		int waitbackup = maxwait;
		btConnect.Invoke((MethodInvoker)delegate
		{
			waitbackup = (int)numMaxRestoreRRS.Value;
		});
		while (!cmdResult.restore)
		{
			Thread.Sleep(1000);
			if ((DateTime.Now - now).TotalSeconds > (double)waitbackup)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "restore rrs timeout";
				});
				return false;
			}
		}
		return true;
	}

	public void restorethread()
	{
		int lime = 0;
		backup _backup = new backup();
		bool noipcheck = false;
		File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\currentRRS.txt", "");
		try
		{
			listViewRRS.Invoke((MethodInvoker)delegate
			{
				noipcheck = cbNoIPCheck.Checked;
				lime = listViewRRS.Items.IndexOf(listViewRRS.SelectedItems[0]);
				_backup = listbackup.FirstOrDefault((backup x) => x.filename == listViewRRS.Items[lime].SubItems[7].Text);
				listViewRRS.SelectedItems[0].BackColor = Color.Yellow;
				foreach (object item in listViewRRS.Items)
				{
					((ListViewItem)item).SubItems[0].ResetStyle();
				}
				listViewRRS.Refresh();
			});
		}
		catch
		{
		}
		if (_backup == null)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "restore error 1";
			});
			return;
		}
		if (_backup.appList.Count == 0)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "restore error 2";
			});
			return;
		}
		if (string.IsNullOrEmpty(_backup.filename))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "restore error 3";
			});
			return;
		}
		wipeAppData(_backup.appList.ToList());
		if (!noipcheck)
		{
			if (portver == 2702)
			{
				cmd.GetIPAddress();
				getLocationInfoByIP(NetworkHelper.currentFakeIP);
			}
			btConnect.Invoke((MethodInvoker)delegate
			{
				if (cbFakeLanguage.Checked)
				{
					Console.WriteLine("Change Language");
					cmd.changelanguage(RunData.getInstance().listLanguageCode.FirstOrDefault((languagecode x) => x.langname == comFakeLanguage.Text).langcode);
				}
				if (!cbFakeTimezone.Checked)
				{
					changetimezone("orig");
				}
				else
				{
					Console.WriteLine("Change timezone");
					changetimezone(comFakeTimezone.Text);
				}
				if (cbFakeRegion.Checked)
				{
					Console.WriteLine("Fake Region");
					cmd.changeregion(RunData.getInstance().listCountryCodeiOS.FirstOrDefault((countrycodeiOS x) => x.countryname == comFakeRegion.Text).countrycode);
				}
				if (cbFakeGPS.Checked)
				{
					double num = 0.0;
					double num2 = 0.0;
					num = (double)latitude.Value;
					num2 = (double)longtitude.Value;
					cmd.fakeLocation(enable: true, num, num2);
				}
			});
		}
		cmdResult.restore = false;
		listViewRRS.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Restore file " + _backup.filename;
		});
		timer2.Enabled = false;
		cmd.restore(_backup.filename);
		DateTime now = DateTime.Now;
		int waitbackup = maxwait;
		btConnect.Invoke((MethodInvoker)delegate
		{
			waitbackup = (int)numMaxRestoreRRS.Value;
		});
		while (true)
		{
			if (!cmdResult.restore)
			{
				Thread.Sleep(1000);
				if ((DateTime.Now - now).TotalSeconds > (double)waitbackup)
				{
					listViewRRS.Items[lime].BackColor = Color.Red;
					lblStatusMsg.Text = "Backup timeout";
					break;
				}
				continue;
			}
			File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\currentRRS.txt", _backup.filename);
			listViewRRS.Invoke((MethodInvoker)delegate
			{
				listViewRRS.Items[lime].BackColor = Color.Lime;
				lblStatusMsg.Text = "App restored";
			});
			break;
		}
		button27.Invoke((MethodInvoker)delegate
		{
			timer2.Enabled = true;
			button27.Enabled = true;
		});
	}

	private void rrsdisableall()
	{
		button15.Enabled = false;
		button16.Enabled = false;
		button17.Enabled = false;
		bkreset.Enabled = false;
		button27.Enabled = false;
		button29.Enabled = false;
		button66.Enabled = false;
		button35.Enabled = false;
		button36.Enabled = false;
	}

	private void rssenableall()
	{
		button29.Enabled = true;
		button27.Enabled = true;
		button15.Enabled = true;
		button66.Enabled = true;
		button35.Enabled = true;
		button36.Enabled = true;
		button16.Enabled = button19.Text == "START";
		button17.Enabled = button19.Text == "START";
		bkreset.Enabled = button19.Text == "RESUME";
	}

	private void sameVip_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void savecheckedssh()
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\checkssh.dat";
		string text = "";
		foreach (object item in listViewRRS.Items)
		{
			ListViewItem listViewItem = (ListViewItem)item;
			if (listViewItem != null && listViewItem.Checked)
			{
				text += listViewItem.SubItems[7].Text;
				text += "\r\n";
			}
		}
		if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
		{
			Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
		}
		File.WriteAllText(path, text);
	}

	private void saveofferlist()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\offerlist.dat";
		string text = offerListItem.Count.ToString();
		foreach (offerItem item in offerListItem)
		{
			text += "\r\n";
			text += item.offerEnable;
			text += "||";
			text += item.offerName;
			text += "||";
			text += item.offerURL;
			text += "||";
			text += item.appName;
			text += "||";
			text += item.appID;
			text += "||";
			text += item.timeSleepBefore;
			text += "||";
			text += item.timeSleepBeforeRandom;
			text += "||";
			text += item.range1;
			text += "||";
			text += item.range2;
			text += "||";
			text += item.timeSleep;
			text += "||";
			text += item.offerReferer;
		}
		if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
		{
			Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
		}
		File.WriteAllText(path, text);
	}

	private void saveofferlistGlobal()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		string path = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\offerlist.dat";
		string text = offerListItemGlobal.Count.ToString();
		foreach (offerItem item in offerListItemGlobal)
		{
			text += "\r\n";
			text += item.offerEnable;
			text += "||";
			text += item.offerName;
			text += "||";
			text += item.offerURL;
			text += "||";
			text += item.appName;
			text += "||";
			text += item.appID;
			text += "||";
			text += item.timeSleepBefore;
			text += "||";
			text += item.timeSleepBeforeRandom;
			text += "||";
			text += item.range1;
			text += "||";
			text += item.range2;
			text += "||";
			text += item.timeSleep;
			text += "||";
			text += item.offerReferer;
		}
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		File.WriteAllText(path, text);
	}

	private void saveMicro()
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\micro.json";
		try
		{
			List<MicroleavesInfo> list = new List<MicroleavesInfo>();
			for (int i = 0; i < listMicroleaves.Items.Count; i++)
			{
				MicroleavesInfo item = listMicroleaves.Items[i] as MicroleavesInfo;
				list.Add(item);
			}
			string contents = JsonConvert.SerializeObject(list);
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	public void saverrsthread(ListViewItem currentSeletectItem)
	{
		backup now = listbackup.FirstOrDefault((backup x) => x.filename == currentSeletectItem.SubItems[7].Text);
		listViewRRS.Invoke((MethodInvoker)delegate
		{
			currentSeletectItem.BackColor = Color.Yellow;
		});
		string str = "";
		Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Saving RRS...";
			now.timemod = DateTime.Now;
			int num = now.runtime;
			now.runtime = num + 1;
			str = now.filename.Replace(".zip", "");
		});
		cmd.backupfull(string.Join(";", now.appList.ToArray()), now.filename.Replace(".zip", "").Replace(".plist", ""), textBox4.Text + "[]" + now.country, now.timemod.ToString("MM/dd/yyyy HH:mm:ss"), now.runtime.ToString());
		cmdResult.backup = false;
		DateTime now2 = DateTime.Now;
		int backupwait = maxwait;
		btConnect.Invoke((MethodInvoker)delegate
		{
			backupwait = (int)numMaxRestoreRRS.Value;
		});
		while (!cmdResult.backup)
		{
			Thread.Sleep(500);
			if ((DateTime.Now - now2).TotalSeconds > (double)backupwait)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Request timeout...";
					AutoClosingMessageBox.Show("Save RRS error! Please stop to prevent RRS lost", Text, 3000);
				});
				return;
			}
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			currentSeletectItem.SubItems[5].Text = textBox4.Text;
			currentSeletectItem.SubItems[2].Text = now.timemod.ToString("MM/dd/yyyy HH:mm:ss");
			currentSeletectItem.SubItems[3].Text = now.runtime.ToString();
			lblStatusMsg.Text = "Saved RRS";
			button29.Enabled = true;
			textBox4.Enabled = true;
			button29.Text = "Save";
			currentSeletectItem.BackColor = Color.Lime;
		});
	}

	private void savescripts()
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsRRS.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			if (listScriptRRS.Count > 0)
			{
				File.WriteAllText(path, JsonConvert.SerializeObject(listScriptRRS));
			}
		}
	}

	private void savescriptsAL()
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsAL.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			if (listScriptAL.Count > 0)
			{
				File.WriteAllText(path, JsonConvert.SerializeObject(listScriptAL));
			}
		}
	}

	private void savessh()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\ssh.dat";
		if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
		{
			Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
		}
		List<string> list = new List<string>();
		foreach (ssh item in listssh)
		{
			string[] array = new string[13]
			{
				item.IP, "||", item.username, "||", item.password, "||", item.country, "||", item.countrycode, "||",
				null, null, null
			};
			array[10] = item.used.ToString();
			array[11] = "||";
			array[12] = item.live;
			list.Add(string.Concat(array));
		}
		File.WriteAllText(path, string.Join("\r\n", list));
	}

	private void savevip72()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\vip72.dat";
		if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
		{
			Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
		}
		string text = "";
		foreach (vipaccount item in listvipacc)
		{
			text = text + item.username + "||" + item.password + "||" + item.token + "\r\n";
		}
		File.WriteAllText(path, new Encryptor().Encrypt(text, "z1Un44pKaSS$7Jcw"));
	}

	private void saveVip72Token(string user, string token)
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + "vip72\\tokens.txt";
		if (!File.Exists(path))
		{
			return;
		}
		string[] array = File.ReadAllLines(path);
		string text = ":" + user + ":" + token + ":\r\n";
		if (array.Count() != 1 || array[0] != "")
		{
			string text2 = "";
			bool flag = false;
			string[] array2 = array;
			foreach (string text3 in array2)
			{
				string[] array3 = text3.Split(new string[1] { ":" }, StringSplitOptions.None);
				if (array3.Count() == 4)
				{
					if (array3[1] != user)
					{
						text2 = string.Concat(text2, ":" + array3[1] + ":" + array3[2] + ":\r\n");
					}
					else
					{
						text2 += text;
						flag = true;
					}
				}
			}
			if (!flag)
			{
				text2 += text;
			}
			File.WriteAllText(path, text2);
		}
		else
		{
			File.WriteAllText(path, text);
		}
	}

	private void setDataListScriptAL(List<appDetail> appList)
	{
		listViewSlotAL.Items.Clear();
		listViewScriptAL.Items.Clear();
		listScriptAL.Clear();
		foreach (appDetail app in appList)
		{
			ListViewItem value = new ListViewItem(app.appName);
			listViewSlotAL.Items.Add(value);
			ScriptEntity item = new ScriptEntity(app.appID, app.appName);
			listScriptAL.Add(item);
		}
		loadScriptsAL();
	}

	private void setDataListScriptRRS(List<appDetail> appList)
	{
		listViewSlot.Items.Clear();
		listViewScript.Items.Clear();
		listScriptRRS.Clear();
		foreach (appDetail app in appList)
		{
			ListViewItem value = new ListViewItem(app.appID);
			listViewSlot.Items.Add(value);
			ScriptEntity item = new ScriptEntity(app.appID, app.appName);
			listScriptRRS.Add(item);
		}
		loadScriptsRRSApp();
	}

	private void setlistDataAppWipe(List<appDetail> appList)
	{
		listDataAppWipe.Items.Clear();
		foreach (appDetail app in appList)
		{
			listDataAppWipe.Items.Add(app);
		}
	}

	private void setProxy()
	{
		string autoleadver = "";
		combProxytool.Invoke((MethodInvoker)delegate
		{
			autoleadver = l_autover.Text;
			tempproxytool = combProxytool.Text;
		});
		if (!(tempproxytool != "Direct") || !(tempproxytool == "Shadowrocket"))
		{
			return;
		}
		string socks = ipAddressControl1.Text;
		if (autoleadver.IndexOf("HpLead:3") >= 0)
		{
			if (tempproxytool == "Microleaves" || tempproxytool == "Proxy SOCKS" || tempproxytool == "Proxy SOCKS 2" || tempproxytool == "Custom" || tempproxytool == "Proxy HTTPS")
			{
				cmd.setProxy(socks, (int)numericPort.Value, isSOCK5: false);
			}
			else
			{
				cmd.setProxy(socks, (int)numericPort.Value, isSOCK5: true);
			}
		}
		else
		{
			cmd.setProxy(socks, (int)numericPort.Value);
		}
		Thread.Sleep(2000);
		if (tempproxytool.ToLower().IndexOf("ssh") < 0 && tempproxytool.ToLower().IndexOf("vip72") < 0)
		{
		}
	}

	private string getbundleIdbyURL(string url)
	{
		url = url.Replace("itms-appss", "https");
		url = url.Replace("itms-apps", "https");
		string text = "http://checkip.kidsautoios.com/ip/index.php/api/getBid?id=" + HttpUtility.UrlEncode(url);
		if (debug)
		{
			Console.WriteLine(text);
		}
		string text2 = "";
		try
		{
			return new WebClient().DownloadString(text);
		}
		catch (Exception)
		{
			return "";
		}
	}

	private bool singleAutoLead(offerItem item)
	{
		bool result = true;
		string value = "";
		int lime = offerListItem.IndexOf(item);
		string region = "us";
		string bundleId = item.appID;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Running:" + listView1.Items[lime].Text;
			listView1.Items[lime].UseItemStyleForSubItems = false;
			listView1.Items[lime].SubItems[0].BackColor = Color.Lime;
			listView1.Items[lime].SubItems[1].BackColor = Color.Yellow;
			listView1.Refresh();
			if (combCountry.Text.Length == 2)
			{
				region = combCountry.Text.ToLower();
			}
			try
			{
				if (combProxytool.Text == "Vip72")
				{
					region = countryVipToCode.First((string s) => s.ToUpper().IndexOf(combCountry.Text.ToUpper()) >= 0).Split('|')[1];
				}
			}
			catch
			{
			}
		});
		cmd.setReferer("");
		bool checkwipefull = false;
		bool checksml = false;
		bool checkbundleIdentity = false;
		bool checkIPAppstore = false;
		bool checkSaveDevice = false;
		bool checkOldDevice = false;
		bool checkSkipOpenApp = false;
		checkAppWrong.Invoke((MethodInvoker)delegate
		{
			checkIPAppstore = cbCheckIPAppstore.Checked;
			checkSaveDevice = cbSaveDevice.Checked;
			checkOldDevice = checkPassnew.Checked;
			checkSkipOpenApp = cbSkipOpenApp.Checked;
		});
		if (checkIPAppstore)
		{
			NetworkHelper.currentFakeIP = checkCurrentFakeIP();
		}
		if (!openOfferLink(item))
		{
			return false;
		}
		if (noloadurl)
		{
			return true;
		}
		if (checkIPAppstore && checkCurrentFakeIP() != NetworkHelper.currentFakeIP)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "IP đã thay đổi";
			});
			return false;
		}
		if (checkSaveDevice && !checkOldDevice)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Try Save device";
			});
			new Thread((ThreadStart)delegate
			{
				sendolddevice();
			}).Start();
		}
		listView1.Invoke((MethodInvoker)delegate
		{
			listView1.Items[lime].SubItems[2].BackColor = Color.Lime;
			listView1.Items[lime].SubItems[3].BackColor = Color.Yellow;
			listView1.Refresh();
			checkbundleIdentity = checkAppWrong.Checked;
			checkwipefull = cbWipeFull.Checked;
			checksml = checkSmartLink.Checked;
		});
		if (checkbundleIdentity || checksml)
		{
			cmdResult.activeurlapp = "";
			DateTime now = DateTime.Now;
			while (cmdResult.activeurlapp == "")
			{
				if ((DateTime.Now - now).TotalSeconds > 20.0)
				{
					cmd.wipe("com.apple.mobilesafari");
					return false;
				}
				cmd.getactiveurl();
				Thread.Sleep(2000);
			}
			bundleId = Utils.getBundleIdentityByURL(cmdResult.activeurlapp, region).bundleId;
			if (string.IsNullOrEmpty(bundleId))
			{
				bundleId = getbundleIdbyURL(cmdResult.activeurlapp);
			}
			if (cmdResult.activeurlapp.IndexOf("apple.com") < 0 && bundleId.IndexOf("<div") >= 0)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Không nhận diện được ứng dụng";
				});
				return false;
			}
			if (checksml)
			{
				item.appID = bundleId;
			}
		}
		if (checksml)
		{
			listView1.Invoke((MethodInvoker)delegate
			{
				try
				{
					if (AppList.FindAll((appDetail s) => s.appID == bundleId).Count > 0)
					{
						listView1.Items[lime].SubItems[2].Text = AppList.FirstOrDefault((appDetail s) => s.appID == bundleId).appName;
					}
					else
					{
						listView1.Items[lime].SubItems[2].Text = bundleId;
					}
				}
				catch
				{
				}
				try
				{
					listView1.Items[lime].SubItems[4].Text = bundleId;
				}
				catch
				{
				}
			});
			refreshAppListAndWait();
			if (AppList.FindAll((appDetail s) => s.appID == bundleId).Count == 0 && !installApp(bundleId))
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Ứng dụng chưa được cài đặt";
				});
				return false;
			}
		}
		else if (bundleId != item.appID && checkbundleIdentity)
		{
			player.Play();
			AutoClosingMessageBox.Show("Ứng dụng không đúng", DeviceIpControl.Text + "_" + item.appName, 5000, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Ứng dụng không đúng";
			});
			return false;
		}
		if (checkwipefull && !checksml && !installApp(bundleId))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Lỗi cài app";
			});
			return false;
		}
		Random random = new Random();
		int num = random.Next(item.range1, item.range2);
		listView1.Invoke((MethodInvoker)delegate
		{
			listView1.Items[lime].SubItems[3].Text = num.ToString();
		});
		int i;
		for (i = 0; i < num; i++)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Sleeping for " + (num - i - 1) + " seconds";
			});
			Thread.Sleep(1000);
			if (itunesX.Value != -1m)
			{
				cmd.touch((double)itunesX.Value, (double)itunesY.Value);
			}
		}
		Thread.Sleep(2000);
		cmdResult.openApp = 0;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Opening Aplication...";
		});
		if (checkSkipOpenApp)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Skipped Opening the Aplication...";
			});
		}
		DateTime now2 = DateTime.Now;
		int num2 = 60;
		if (!checkSkipOpenApp)
		{
			while (cmdResult.openApp != 1)
			{
				cmd.openApp(bundleId);
				Thread.Sleep(1000);
				if (!((DateTime.Now - now2).TotalSeconds <= (double)num2))
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Open app timeouted";
					});
				}
			}
			Thread.Sleep(1000);
			if (cmdResult.openApp != 1)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Open app unknown error";
				});
				return false;
			}
			for (int num3 = 0; num3 < Convert.ToInt32(item.timeSleep); num3++)
			{
				Thread.Sleep(1000);
				int num4 = Convert.ToInt32(item.timeSleep) - num3;
				listView1.Invoke((MethodInvoker)delegate
				{
					listView1.Items[lime].SubItems[3].Text = num4.ToString();
					lblStatusMsg.Text = "Application is wait in " + num4 + " sec";
				});
			}
		}
		listView1.Invoke((MethodInvoker)delegate
		{
			listView1.Items[lime].SubItems[3].Text = "Opened";
			if (checkSkipOpenApp)
			{
				listView1.Items[lime].SubItems[3].Text = "Skipped";
			}
			listView1.Items[lime].SubItems[3].BackColor = Color.Lime;
			listView1.Items[lime].SubItems[4].BackColor = Color.Yellow;
			listView1.Items[lime].SubItems[4].Text = "Running";
			listView1.Refresh();
		});
		IEnumerable<ScriptEntity> source = listScriptAL;
		ScriptEntity scriptEntity = source.FirstOrDefault((ScriptEntity x) => x.scriptAppID == item.appID);
		if ((scriptEntity != null) & (scriptEntity.scriptDictionary.Keys.Count > 0))
		{
			Random random2 = new Random();
			if (scriptEntity.scriptKey == "Random")
			{
				value = scriptEntity.scriptDictionary.ElementAt(random2.Next(0, scriptEntity.scriptDictionary.Keys.Count)).Value;
			}
			else
			{
				value = scriptEntity.scriptDictionary[scriptEntity.scriptKey];
			}
		}
		else
		{
			txtScriptChungLead.Invoke((MethodInvoker)delegate
			{
				value = txtScriptChungLead.Text;
			});
		}
		try
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Run script";
			});
			excuteScript(value);
		}
		catch
		{
		}
		listView1.Invoke((MethodInvoker)delegate
		{
			listView1.Items[lime].SubItems[3].Text = item.timeSleep.ToString();
			listView1.Items[lime].SubItems[4].Text = bundleId;
			listView1.Items[lime].SubItems[4].BackColor = Color.Lime;
			listView1.Refresh();
		});
		for (int num5 = 0; num5 < 5; num5++)
		{
			Thread.Sleep(1000);
			int num6 = 5 - num5;
			listView1.Invoke((MethodInvoker)delegate
			{
				listView1.Items[lime].SubItems[3].Text = num6.ToString();
				lblStatusMsg.Text = "Application will be closed in " + num6 + " sec";
			});
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Close apps";
		});
		cmd.sendtext("{HOME}");
		Thread.Sleep(1000);
		cmd.close(bundleId);
		Thread.Sleep(3000);
		return result;
	}

	private bool SSHFakeIP()
	{
		InterfaceVip72 vip72Instance = getVip72Instance();
		vip72Instance.waitiotherVIP72();
		vip72Instance.clearIpWithPort((int)numericPort.Value);
		sshcommand.closebitvise((int)numericPort.Value);
		try
		{
			if (!bitproc.HasExited)
			{
				bitproc.Kill();
			}
		}
		catch (Exception)
		{
		}
		while (true)
		{
			string curcontry = "";
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				curcontry = combCountry.Text;
				lblStatusMsg.Text = "Checking SSH....";
			});
			ssh _getssh = listssh.FirstOrDefault((ssh x) => x.live != "dead" && !x.used && x.country == curcontry);
			if (_getssh == null)
			{
				if (!cbRefreshSSH.Checked || listssh.Count == 0)
				{
					break;
				}
				foreach (ssh item in listssh)
				{
					item.live = "alive";
					item.used = false;
				}
				_getssh = listssh.FirstOrDefault((ssh x) => x.live != "dead" && !x.used && x.country == curcontry);
			}
			Random random = new Random();
			int randomssh = random.Next(0, listssh.Count);
			while (listssh.ElementAt(randomssh).live == "dead" || listssh.ElementAt(randomssh).used || listssh.ElementAt(randomssh).country != curcontry)
			{
				randomssh = random.Next(0, listssh.Count);
			}
			_getssh = listssh.ElementAt(randomssh);
			_getssh.used = true;
			NetworkHelper.currentFakeIP = _getssh.IP;
			listView2.Invoke((MethodInvoker)delegate
			{
				listView2.Items[randomssh].BackColor = Color.Aqua;
				listView2.Refresh();
				savessh();
				ssh_uncheck.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
				ssh_used.Text = "Used:" + listssh.Count((ssh x) => x.used);
				ssh_live.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
				ss_dead.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
			});
			NetworkHelper.currentFakeIP = _getssh.IP;
			bool flag = sshcommand.SetSSH(_getssh.IP, _getssh.username, _getssh.password, ipAddressControl1.Text, numericPort.Value.ToString(), ref bitproc);
			if (flag)
			{
				return flag;
			}
			_getssh.live = "dead";
			listView2.Invoke((MethodInvoker)delegate
			{
				listView2.Items[listssh.IndexOf(_getssh)].BackColor = Color.Red;
				listView2.Refresh();
				savessh();
				ssh_uncheck.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
				ssh_used.Text = "Used:" + listssh.Count((ssh x) => x.used);
				ssh_live.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
				ss_dead.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
			});
		}
		MessageBox.Show("All SSH are used or dead, please update new SSH list!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
		return false;
	}

	private bool SSHServerFakeIp2()
	{
		string text = sshserver2;
		string country = "";
		getVip72Instance().clearIpWithPort((int)numericPort.Value);
		sshcommand.closebitvise((int)numericPort.Value);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Getting SSH from the server...";
			country = combCountry.Text;
		});
		while (true)
		{
			combCountry.Invoke((MethodInvoker)delegate
			{
				country = combCountry.Text;
			});
			string requestUriString = text + "/sshserver.php?country=" + country;
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.UserAgent = privatekey;
			try
			{
				Stream responseStream = httpWebRequest.GetResponse().GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream);
				string text2 = streamReader.ReadToEnd();
				if (text2 == "hetssh")
				{
					Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "SSh trên server đã hết, đang đợi ssh mới ...";
					});
					int i;
					for (i = 0; i < 10; i++)
					{
						Thread.Sleep(1000);
						Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "Đợi để lấy SSH trên server trong " + (10 - i) + " giây";
						});
					}
					continue;
				}
				string[] array = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
				if (array.Count() >= 4)
				{
					NetworkHelper.currentFakeIP = array[1];
					bool flag = sshcommand.SetSSH(array[1], array[2], array[3], ipAddressControl1.Text, numericPort.Value.ToString(), ref bitproc);
					if (flag)
					{
						return flag;
					}
				}
			}
			catch
			{
			}
		}
	}

	private string randomUA()
	{
		string text = "";
		try
		{
			List<string> list = new List<string>
			{
				"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/70.0.3538.77 Safari/537.36", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.36 (KHTML like Gecko) Chrome/44.0.2403.155 Safari/537.36", "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2228.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2227.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.3; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2226.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.4; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2225.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.3; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2225.0 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2224.3 Safari/537.36", "Mozilla/5.0 (Windows NT 10.0) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/40.0.2214.93 Safari/537.36", "Mozilla/5.0 (Windows NT 6.3; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/37.0.2049.0 Safari/537.36",
				"Mozilla/5.0 (Windows NT 4.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/37.0.2049.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/36.0.1985.67 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/36.0.1985.67 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/35.0.3319.102 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/35.0.2309.372 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/35.0.2117.157 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/34.0.1866.237 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/34.0.1847.116 Safari/537.36 Mozilla/5.0 (iPad; U; CPU OS 3_2 like Mac OS X; en-us) AppleWebKit/531.21.10 (KHTML, like Gecko) Version/4.0.4 Mobile/7B334b Safari/531.21.10", "Mozilla/5.0 (Windows NT 6.2; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/32.0.1667.0 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/31.0.1650.16 Safari/537.36",
				"Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/31.0.1623.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/30.0.1599.17 Safari/537.36", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/29.0.1547.62 Safari/537.36", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/29.0.1547.2 Safari/537.36", "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/28.0.1468.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.2) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/28.0.1467.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.2) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/28.0.1464.0 Safari/537.36", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/27.0.1500.55 Safari/537.36", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/27.0.1453.93 Safari/537.36", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/27.0.1453.93 Safari/537.36",
				"Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/27.0.1453.93 Safari/537.36", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/27.0.1453.93 Safari/537.36", "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/27.0.1453.90 Safari/537.36", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.17 (KHTML, like Gecko) Chrome/24.0.1312.60 Safari/537.17", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.15 (KHTML, like Gecko) Chrome/24.0.1295.0 Safari/537.15", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.14 (KHTML, like Gecko) Chrome/24.0.1292.0 Safari/537.14", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.13 (KHTML, like Gecko) Chrome/24.0.1290.1 Safari/537.13", "Mozilla/5.0 (Windows NT 6.2) AppleWebKit/537.13 (KHTML, like Gecko) Chrome/24.0.1290.1 Safari/537.13", "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.13 (KHTML, like Gecko) Chrome/24.0.1284.0 Safari/537.13", "Mozilla/5.0 (Windows NT 5.1) AppleWebKit/537.11 (KHTML, like Gecko) Chrome/23.0.1271.6 Safari/537.11",
				"Mozilla/5.0 (Windows NT 6.2) AppleWebKit/537.11 (KHTML, like Gecko) Chrome/23.0.1271.26 Safari/537.11", "Mozilla/5.0 (Windows NT 6.0) yi; AppleWebKit/345667.12221 (KHTML, like Gecko) Chrome/23.0.1271.26 Safari/453667.1221", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.11 (KHTML, like Gecko) Chrome/23.0.1271.17 Safari/537.11", "Mozilla/5.0 (Windows NT 6.2) AppleWebKit/537.4 (KHTML, like Gecko) Chrome/22.0.1229.94 Safari/537.4", "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.2 (KHTML, like Gecko) Chrome/22.0.1216.0 Safari/537.2", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/22.0.1207.1 Safari/537.1", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/536.6 (KHTML, like Gecko) Chrome/20.0.1092.0 Safari/536.6", "Mozilla/5.0 (Windows NT 6.2) AppleWebKit/536.6 (KHTML, like Gecko) Chrome/20.0.1090.0 Safari/536.6", "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/19.77.34.5 Safari/537.1"
			};
			Random random = new Random();
			return list[random.Next(list.Count)];
		}
		catch
		{
			return "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_10_1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2227.1 Safari/537.36";
		}
	}

	private void uploadSSHFile(string type, string country, string data)
	{
		try
		{
			using WebClient webClient = new WebClient();
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("type", type);
			nameValueCollection.Add("country", country);
			nameValueCollection.Add("data", data);
			byte[] bytes = webClient.UploadValues(sshserver2 + "upsshlive.php", "POST", nameValueCollection);
			string text = Encoding.UTF8.GetString(bytes);
		}
		catch
		{
		}
	}

	private bool SSHServerFakeIpOther(int type)
	{
		string country = "";
		getVip72Instance().clearIpWithPort((int)numericPort.Value);
		sshcommand.closebitvise((int)numericPort.Value);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Getting SSH from the server...";
		});
		while (true)
		{
			try
			{
				combCountry.Invoke((MethodInvoker)delegate
				{
					country = combCountry.Text;
				});
				string path = "C:\\AutoleadManager\\SSH\\" + country + "_" + type + ".txt";
				if (!File.Exists(path))
				{
					File.WriteAllText(path, "");
				}
				List<string> list = File.ReadAllLines(path).ToList();
				if (list.Count == 0)
				{
					using (WebClient webClient = new WebClient())
					{
						webClient.Headers.Add("User-Agent", randomUA());
						string text = "";
						if (type == 5)
						{
							string text2 = webClient.DownloadString(sshserver2 + "info/get.php?sub=info2").Split('|')[0];
							string address = "http://khuongssh.xyz/api.php?username=" + text2 + "&country=" + country + ".txt";
							text = webClient.DownloadString(address);
							uploadSSHFile("sshk", country, text.Replace("\r\n", "\n"));
						}
						if (type == 6)
						{
							string text3 = webClient.DownloadString(sshserver2 + "info/get.php?sub=info1").Split('|')[0];
							string address2 = "http://ssh.t-mmo.com/APIv3/?token=" + text3 + "&type=TXT&size=1000&code=" + country.ToUpper();
							text = webClient.DownloadString(address2);
							uploadSSHFile("sshs", country, text.Replace("\r\n", "\n"));
						}
						else
						{
							text = webClient.DownloadString(sshserver2 + "sshserverother.php?type=" + type + "&country=" + country);
						}
						if (!string.IsNullOrEmpty(text))
						{
							List<string> contents = (from s in text.Split('\n').ToList()
								where !string.IsNullOrWhiteSpace(s)
								select s).Distinct().ToList();
							File.WriteAllLines(path, contents);
						}
					}
					continue;
				}
				Process process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "SSHserver.exe";
				process.StartInfo.Arguments = country + " 1 " + type + " 0";
				process.Start();
				string text4 = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				list.Remove(text4);
				File.WriteAllLines(path, list.Where((string s) => !string.IsNullOrWhiteSpace(s)).Distinct().ToList());
				if (string.IsNullOrEmpty(text4))
				{
					continue;
				}
				string[] array = text4.Split(new string[1] { "|" }, StringSplitOptions.None);
				if (array.Length > 2)
				{
					NetworkHelper.currentFakeIP = array[1];
					bool flag = sshcommand.SetSSH(array[1], array[2], array[3], ipAddressControl1.Text, numericPort.Value.ToString(), ref bitproc);
					if (flag)
					{
						return flag;
					}
				}
			}
			catch
			{
			}
		}
	}

	private bool SSHServerFakeIpNew(string sshtype)
	{
		string text = sshserver2;
		string country = "";
		getVip72Instance().clearIpWithPort((int)numericPort.Value);
		sshcommand.closebitvise((int)numericPort.Value);
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Getting SSH from the server...";
		});
		while (true)
		{
			try
			{
				combCountry.Invoke((MethodInvoker)delegate
				{
					country = combCountry.Text;
				});
				Process process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "SSHserver.exe";
				process.StartInfo.Arguments = country + " 1 " + sshtype + " 0";
				process.Start();
				string text2 = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				if (!string.IsNullOrEmpty(text2))
				{
					if (text2 == "error.")
					{
						MessageBox.Show("Không thể dùng SSHServerNew");
						return false;
					}
					string[] array = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
					NetworkHelper.currentFakeIP = array[1];
					bool flag = sshcommand.SetSSH(array[1], array[2], array[3], ipAddressControl1.Text, numericPort.Value.ToString(), ref bitproc);
					if (flag)
					{
						return flag;
					}
				}
			}
			catch
			{
			}
		}
	}

	private void tabPage6_MouseClick(object sender, MouseEventArgs e)
	{
		listView5.Hide();
		textBox5.Hide();
	}

	private void textBox5_TextChanged(object sender, EventArgs e)
	{
		if (!(textBox5.Text != ""))
		{
			return;
		}
		listView5.Clear();
		List<string> list = RunData.getInstance().listTimeZone.Where((string x) => x.ToLower().Contains(textBox5.Text.ToLower())).ToList();
		foreach (string item in list)
		{
			listView5.Items.Add(new ListViewItem(item));
		}
	}

	private void textBoxScript_TextChanged(object sender, EventArgs e)
	{
		if (listViewScript.SelectedItems.Count <= 0 || !textBoxScript.Enabled)
		{
			return;
		}
		textBoxScript.Invoke((MethodInvoker)delegate
		{
			string key = listViewScript.SelectedItems[0].Text;
			ScriptEntity scriptEntity = listScriptRRS[listViewSlot.SelectedItems[0].Index];
			if (scriptEntity.scriptDictionary.ContainsKey(key))
			{
				scriptEntity.scriptDictionary.Remove(key);
			}
			scriptEntity.scriptDictionary.Add(key, textBoxScript.Text);
		});
		savescripts();
	}

	private void textBoxScriptAL_TextChanged(object sender, EventArgs e)
	{
		if (listViewScriptAL.SelectedItems.Count <= 0)
		{
			return;
		}
		textBoxScriptAL.Invoke((MethodInvoker)delegate
		{
			string key = listViewScriptAL.SelectedItems[0].Text;
			ScriptEntity scriptEntity = listScriptAL[listViewSlotAL.SelectedItems[0].Index];
			if (scriptEntity.scriptDictionary.ContainsKey(key))
			{
				scriptEntity.scriptDictionary.Remove(key);
			}
			scriptEntity.scriptDictionary.Add(key, textBoxScriptAL.Text);
		});
		savescriptsAL();
	}

	public void threadchangeIP()
	{
		bool flag = false;
		try
		{
			flag = fakeIP();
		}
		catch
		{
			flag = false;
		}
		if (!flag)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "IP change failed";
			});
		}
		else
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "IP changed...";
			});
		}
		btChangeIP.Invoke((MethodInvoker)delegate
		{
			btChangeIP.Text = "Change IP";
		});
	}

	private void threadgetbk()
	{
		ipcomment = new List<string>();
		Invoke((MethodInvoker)delegate
		{
			button15.Text = "Getting...";
			button15.Enabled = false;
		});
		cmdResult.getbackup = false;
		cmd.getbackup();
		DateTime now = DateTime.Now;
		while (!cmdResult.getbackup && (DateTime.Now - now).TotalSeconds <= 20.0)
		{
			Thread.Sleep(1000);
		}
		Invoke((MethodInvoker)delegate
		{
			button15.Text = "Get Backup list";
			button15.Enabled = true;
			button15.Refresh();
		});
		if (!cmdResult.getbackup)
		{
			Invoke((MethodInvoker)delegate
			{
				button15_Click(null, null);
			});
		}
		autogetrrslist = false;
	}

	private void threadsetsock()
	{
		string ipsocks = "";
		int port = 0;
		string autoleadver = "";
		label23.Invoke((MethodInvoker)delegate
		{
			autoleadver = l_autover.Text;
			label23.Text = "";
			ipsocks = ipAddressControl1.Text;
			port = (int)numericPort.Value;
		});
		cmdResult.changeport = false;
		combProxytool.Invoke((MethodInvoker)delegate
		{
			tempproxytool = combProxytool.Text;
		});
		if (tempproxytool != "Direct")
		{
			if (autoleadver.IndexOf("HpLead:3") >= 0)
			{
				if (tempproxytool == "Microleaves" || tempproxytool == "Proxy SOCKS" || tempproxytool == "Proxy SOCKS 2" || tempproxytool == "Proxy HTTPS" || tempproxytool == "Custom" || tempproxytool == "Tinsoftsv")
				{
					cmd.setProxy(ipsocks, port, isSOCK5: false);
				}
				else
				{
					cmd.setProxy(ipsocks, port, isSOCK5: true);
				}
			}
			else
			{
				cmd.setProxy(ipsocks, port);
			}
			Thread.Sleep(2000);
		}
		DateTime now = DateTime.Now;
		while (!cmdResult.changeport)
		{
			Thread.Sleep(1000);
			if ((DateTime.Now - now).TotalSeconds > 20.0)
			{
				label23.Invoke((MethodInvoker)delegate
				{
					label23.Text = "Set proxy fail";
				});
				threadsetsock();
				return;
			}
		}
		btProxyApply.Invoke((MethodInvoker)delegate
		{
			btProxyApply.Text = "Disable Proxy";
			btProxyApply.BackColor = Color.Red;
		});
		label23.Invoke((MethodInvoker)delegate
		{
			label23.Text = "Set proxy done";
		});
	}

	private void tryToBackup(string appid)
	{
		try
		{
			bool checkbk = false;
			int value = 0;
			cbUseBackup.Invoke((MethodInvoker)delegate
			{
				checkbk = cbUseBackup.Checked;
				value = (int)numBackupRate.Value;
			});
			float num = (backuptime + 1) * 100 / (runtime + 1);
			if (runtime == 0)
			{
				num = 0f;
			}
			if (checkbk && num <= (float)value)
			{
				string commenttext = "";
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Backing Up the application...";
					commenttext = Regex.Replace(comment.Text, "[^0-9a-zA-Z]+", ",");
					if (cbSaveIpOnCmt.Checked)
					{
						commenttext = commenttext + " IP:" + NetworkHelper.currentFakeIP;
					}
					if (cbSaveIdfaOnCmt.Checked)
					{
						commenttext = commenttext + " IDFA:" + currentDeviceGeneral.DeviceIDFA;
					}
					string currentCountry = combCountry.Text;
					if (string.IsNullOrEmpty(currentCountry))
					{
						currentCountry = NetworkHelper.currentCountry;
					}
					commenttext = commenttext + "[]" + currentCountry;
				});
				string filename = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
				cmd.backupfull(appid, filename, commenttext, "", "0");
				cmdResult.backup = false;
				DateTime now = DateTime.Now;
				int waitbackup = maxwait;
				btConnect.Invoke((MethodInvoker)delegate
				{
					waitbackup = (int)numMaxRestoreRRS.Value;
				});
				while (!cmdResult.backup)
				{
					Thread.Sleep(1000);
					if ((DateTime.Now - now).TotalSeconds > (double)waitbackup)
					{
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "Backup timeout";
						});
						break;
					}
				}
				if (cmdResult.backup)
				{
					backuptime++;
				}
			}
		}
		catch
		{
		}
		savecomment = "";
	}

	private void uninstallApp2(string appBundleId)
	{
		int time = 300;
		numMaxWipeData.Invoke((MethodInvoker)delegate
		{
			time = (int)numMaxWipeData.Value;
		});
		if (appBundleId.StartsWith("com.apple"))
		{
			return;
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Uninstall app: " + appBundleId;
		});
		cmd.uninstallapp(appBundleId);
		cmdResult.removeapp = false;
		DateTime now = DateTime.Now;
		while (!cmdResult.removeapp)
		{
			Thread.Sleep(3000);
			if ((DateTime.Now - now).TotalSeconds > (double)time)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = string.Concat("App Uninstall Timeout!");
				});
				break;
			}
		}
		if (cmdResult.installapp)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = string.Concat("App Uninstall success!");
			});
		}
	}

	private void uninstallApp(string appBundleId)
	{
		if (!appBundleId.StartsWith("com.apple"))
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Uninstall app: " + appBundleId;
			});
			cmd.uninstallapp(appBundleId);
			cmdResult.removeapp = false;
			DateTime now = DateTime.Now;
			while (!cmdResult.removeapp && (DateTime.Now - now).TotalSeconds <= 300.0)
			{
				Thread.Sleep(1000);
			}
		}
	}

	private bool installApp(string appBundleId)
	{
		int time = 300;
		numMaxWipeData.Invoke((MethodInvoker)delegate
		{
			time = (int)numMaxWipeData.Value;
		});
		if (!appBundleId.StartsWith("com.apple"))
		{
			cmd.installapp(appBundleId);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Installing app: " + appBundleId;
			});
			DateTime now = DateTime.Now;
			cmdResult.installapp = false;
			while (!cmdResult.installapp)
			{
				Thread.Sleep(3000);
				if ((DateTime.Now - now).TotalSeconds > (double)time)
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = string.Concat("App Install Timeout!");
					});
					break;
				}
			}
			if (cmdResult.installapp)
			{
				if (AppList.FindAll((appDetail s) => s.appID == appBundleId).Count == 0)
				{
					appDetail appDetail2 = new appDetail();
					appDetail2.appID = appBundleId;
					appDetail2.appName = "Newly installed app";
					AppList.Add(appDetail2);
				}
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = string.Concat("App Install success!");
				});
			}
			return cmdResult.installapp;
		}
		return false;
	}

	private void updateRunBackupLabel()
	{
		try
		{
			Invoke((MethodInvoker)delegate
			{
				passnewdevicetime.Text = "Passnew: " + passnewtime;
				runoftime.Text = "Run: " + runtime;
				backupoftime.Text = "Backup: " + backuptime;
				if (runtime == 0)
				{
					backuprate.Text = "Backup Rate: 0%";
				}
				else
				{
					backuprate.Text = "Backup Rate: " + Math.Round((double)backuptime / (double)runtime * 100.0, 2) + "%";
				}
			});
		}
		catch
		{
		}
	}

	private bool Vip72FakeIp()
	{
		MethodInvoker methodInvoker = null;
		MethodInvoker methodInvoker2 = null;
		MethodInvoker methodInvoker3 = null;
		bool flag = false;
		vipaccount red = null;
		try
		{
			sshcommand.closebitvise((int)numericPort.Value);
			if (!bitproc.HasExited)
			{
				bitproc.Kill();
			}
		}
		catch
		{
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Đang đợi Để sử dụng Vip72...";
		});
		InterfaceVip72 vip72Instance = getVip72Instance();
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Getting Vip72 IP...";
		});
		while (true)
		{
			bool flag2 = true;
			while (true)
			{
				red = chooseVip72Account();
				if (red != null)
				{
					ListView listView = listViewVip72;
					MethodInvoker methodInvoker4 = methodInvoker;
					if (methodInvoker4 == null)
					{
						MethodInvoker methodInvoker5 = delegate
						{
							listViewVip72.Items[listvipacc.IndexOf(red)].BackColor = Color.Yellow;
							listViewVip72.Refresh();
						};
						MethodInvoker methodInvoker6 = methodInvoker5;
						methodInvoker = methodInvoker5;
						methodInvoker4 = methodInvoker6;
					}
					listView.Invoke(methodInvoker4);
					if (!vip72Instance.vip72login(red.username, red.password, (int)numericPort.Value))
					{
						break;
					}
					ListView listView2 = listViewVip72;
					MethodInvoker methodInvoker7 = methodInvoker3;
					if (methodInvoker7 == null)
					{
						MethodInvoker methodInvoker8 = delegate
						{
							listViewVip72.Items[listvipacc.IndexOf(red)].BackColor = Color.Lime;
							listViewVip72.Refresh();
						};
						MethodInvoker methodInvoker6 = methodInvoker8;
						methodInvoker3 = methodInvoker8;
						methodInvoker7 = methodInvoker6;
					}
					listView2.Invoke(methodInvoker7);
					while (true)
					{
						string text = "";
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							text = combCountry.Text;
						});
						if (vip72Instance.getip(text))
						{
							string text2 = vip72Instance.clickip((int)numericPort.Value);
							if (text2 == "not running")
							{
								flag = false;
							}
							else
							{
								if (text2 == "no IP" || text2 == "dead")
								{
									continue;
								}
								if (text2 == "limited")
								{
									red.limited = true;
									listViewVip72.Items[listvipacc.IndexOf(red)].BackColor = Color.Red;
									listViewVip72.Refresh();
									break;
								}
								if (!(text2 != "maximum"))
								{
									vip72Instance.clearip();
									continue;
								}
								if (text2 == "timeout")
								{
									break;
								}
								if (!NetworkHelper.validateIP(text2))
								{
									continue;
								}
								NetworkHelper.currentFakeIP = text2;
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
						return flag;
					}
					continue;
				}
				MessageBox.Show("All vip72 are limited or there is no account, Please add other Vip72 account to use", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Vip72 account is out";
				});
				return false;
			}
			red.limited = true;
			vip72Instance.killVipProcess();
			Thread.Sleep(5000);
			ListView listView3 = listViewVip72;
			MethodInvoker methodInvoker9 = methodInvoker2;
			if (methodInvoker9 == null)
			{
				MethodInvoker methodInvoker10 = delegate
				{
					lblStatusMsg.Text = "Vip acc: " + red.username + " login failed";
					listViewVip72.Items[listvipacc.IndexOf(red)].BackColor = Color.Red;
					listViewVip72.Refresh();
				};
				MethodInvoker methodInvoker6 = methodInvoker10;
				methodInvoker2 = methodInvoker10;
				methodInvoker9 = methodInvoker6;
			}
			listView3.Invoke(methodInvoker9);
		}
	}

	private void vipdelete_Click(object sender, EventArgs e)
	{
		if (listViewVip72.SelectedItems.Count > 0)
		{
			for (int num = listViewVip72.SelectedItems.Count - 1; num >= 0; num--)
			{
				listvipacc.RemoveAt(listViewVip72.SelectedItems[num].Index);
				listViewVip72.Items.Remove(listViewVip72.SelectedItems[num]);
			}
		}
		savevip72();
	}

	private bool wipeAppData(List<string> appBundleList)
	{
		if (appBundleList == null)
		{
			appBundleList = new List<string> { "com.apple.mobilesafari" };
			foreach (appDetail app in AppList)
			{
				appBundleList.Add(app.appID);
			}
		}
		cmd.sendtext("{HOME}");
		cmd.close("all");
		Thread.Sleep(1000);
		string str = string.Join(";", appBundleList.Distinct().ToList());
		cmdResult.wipe = false;
		int num = (int)numMaxWipeData.Value;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Wiping Application: " + str;
		});
		cmd.wipe(str);
		DateTime now = DateTime.Now;
		cmdResult.wipe = false;
		while (!cmdResult.wipe)
		{
			Thread.Sleep(1000);
			if ((DateTime.Now - now).TotalSeconds > (double)num)
			{
				return false;
			}
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Wipe Finished";
		});
		return true;
	}

	public void wipethread()
	{
		string item = "";
		string autoleadver = "";
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			autoleadver = l_autover.Text;
			item = AppList[wipecombo.SelectedIndex].appID;
		});
		if (!(item != ""))
		{
			return;
		}
		try
		{
			List<string> appBundleList = new List<string> { item, "com.apple.mobilesafari" };
			if (autoleadver.IndexOf("HpLead:3") >= 0)
			{
				randominfo9();
			}
			else
			{
				randominfo8();
			}
			wipeAppData(appBundleList);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Wipe Finished";
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private void getnewport()
	{
		string country = "";
		string proxytoo = "";
		int currentport = 0;
		ipAddressControl1.Invoke((MethodInvoker)delegate
		{
			country = combCountry.Text;
			proxytoo = combProxytool.Text;
			currentport = (int)numericPort.Value;
		});
		string ipsocks = NetworkHelper.getLocalIpAddress();
		int newport = TryGetUnusedPort();
		if (proxytoo == "Luminati")
		{
			List<Process> list = Process.GetProcesses().ToList();
			list = list.FindAll((Process s) => s.ProcessName.ToLower().IndexOf("autolead") >= 0);
			List<int> list2 = new List<int>();
			foreach (Process item2 in list)
			{
				if (!string.IsNullOrEmpty(item2.MainWindowTitle))
				{
					list2.Add(int.Parse(item2.MainWindowTitle.Split('|')[1].Trim()));
				}
			}
			try
			{
				Process process = new Process();
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.FileName = "curl.exe";
				process.StartInfo.Arguments = "-X GET \"http://127.0.0.1:22999/api/proxies_running\" -H \"accept: application/json\"";
				process.Start();
				string value = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				List<LuminatiPort> list3 = JsonConvert.DeserializeObject<List<LuminatiPort>>(value);
				if (list3.Count == 0)
				{
					MessageBox.Show("Chưa mở port luminati");
				}
				else
				{
					List<int> list4 = new List<int>();
					foreach (LuminatiPort item3 in list3)
					{
						if (!list2.Contains(item3.port))
						{
							list4.Add(item3.port);
						}
					}
					if (list4.Count == 0)
					{
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "Port luminati đã sử dụng hết";
						});
					}
					else
					{
						int index = new Random().Next(0, list4.Count);
						newport = list4[index];
						changeCountryLumiPort(country);
					}
				}
			}
			catch
			{
				MessageBox.Show("Kiểm tra lại port luminati");
			}
		}
		else if (proxytoo == "Microleaves")
		{
			List<Process> list5 = Process.GetProcesses().ToList();
			list5 = list5.FindAll((Process s) => s.ProcessName.ToLower().IndexOf("autolead") >= 0);
			List<int> list6 = new List<int>();
			foreach (Process item4 in list5)
			{
				if (!string.IsNullOrEmpty(item4.MainWindowTitle))
				{
					try
					{
						list6.Add(int.Parse(item4.MainWindowTitle.Replace(" ", "").Split('|')[1].Trim()));
					}
					catch
					{
					}
				}
			}
			try
			{
				list6.Remove(currentport);
			}
			catch
			{
			}
			try
			{
				List<string> list7 = new List<string>();
				foreach (DataGridViewRow item5 in (IEnumerable)dataMicro.Rows)
				{
					int item = int.Parse(item5.Cells[1].Value.ToString());
					string text = item5.Cells[0].Value.ToString();
					string text2 = item5.Cells[2].Value.ToString();
					if (!list6.Contains(item) && (text2 == country || country == "Random"))
					{
						list7.Add(text + ":" + item + ":" + text2);
					}
				}
				if (list7.Count == 0)
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Port microleaves đã sử dụng hết";
					});
				}
				else
				{
					int index2 = new Random().Next(0, list7.Count);
					ipsocks = list7[index2].Split(':')[0];
					newport = int.Parse(list7[index2].Split(':')[1]);
				}
			}
			catch
			{
				MessageBox.Show("Kiểm tra lại port microleaves");
			}
		}
		else
		{
			newport = TryGetUnusedPort();
		}
		ipAddressControl1.Invoke((MethodInvoker)delegate
		{
			ipAddressControl1.Text = ipsocks;
		});
		numericPort.Invoke((MethodInvoker)delegate
		{
			numericPort.Value = newport;
		});
		Invoke((MethodInvoker)delegate
		{
			string[] array = Text.Split(new string[1] { "|" }, StringSplitOptions.None);
			if (array.Length >= 3)
			{
				Text = array[0].Trim() + " | " + numericPort.Value + " | " + array[2].Trim();
			}
		});
	}

	private void button18_Click(object sender, EventArgs e)
	{
		if (combProxytool.Text == "Proxy SOCKS" || combProxytool.Text == "Proxy SOCKS 2" || combProxytool.Text == "Proxy HTTPS" || combProxytool.Text == "Custom")
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\customProxy.txt";
			if (File.Exists(path))
			{
				string text = File.ReadAllText(path);
				string text2 = text.Split(':')[0];
				ipAddressControl1.Text = text2;
				numericPort.Value = int.Parse(text.Split(':')[1]);
			}
		}
		else
		{
			getnewport();
		}
	}

	private int TryGetUnusedPort()
	{
		try
		{
			int port = new Random().Next(1000, 65535);
			if (IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any((IPEndPoint x) => x.Port == port))
			{
				TryGetUnusedPort();
			}
			return port;
		}
		catch
		{
			return 0;
		}
	}

	private void button13_Click(object sender, EventArgs e)
	{
		string autoleadver = l_autover.Text;
		new Thread((ThreadStart)delegate
		{
			try
			{
				cmd.sendtext("{HOME}");
				Thread.Sleep(2000);
				cmd.sendtext("{HOME}");
				cmd.close("all");
				if (autoleadver.IndexOf("HpLead:3") >= 0)
				{
					randominfo9();
				}
				else
				{
					randominfo8();
				}
				cmd.wipe("com.apple.mobilesafari");
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Finished";
				});
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}).Start();
	}

	private void comboTextFile_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			txtRandomFromFile.Text = "Randomfromfiledel(" + comboTextFile.Text + ")";
			string text = File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + "\\TextFile\\" + comboTextFile.Text);
			txtFileContent.Text = text;
			if (comboTextFile.Text == "iplist.txt")
			{
				btQuickConnect.Visible = true;
				txtRandomFromFile.Visible = false;
				label25.Text = "Mỗi dòng là 1 ip device";
			}
			else
			{
				btQuickConnect.Visible = false;
				txtRandomFromFile.Visible = true;
				label25.Text = "";
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void btSaveTextFile_Click(object sender, EventArgs e)
	{
		try
		{
			string contents = txtFileContent.Text;
			File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "\\TextFile\\" + comboTextFile.Text, contents);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void scriptMenuToolStripMenuItem_Click(object sender, EventArgs e)
	{
		bool flag = btRecord.Text == "Stop Record";
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		string str = toolStripMenuItem.Text;
		new Thread((ThreadStart)delegate
		{
			if (flag && str != "")
			{
				txtScriptSupport.Invoke((MethodInvoker)delegate
				{
					txtScriptSupport.Text = txtScriptSupport.Text + str + "\r\n";
					txtScriptSupport.Focus();
					txtScriptSupport.SelectionStart = txtScriptSupport.Text.Length;
					txtScriptSupport.ScrollToCaret();
				});
				excuteEachScript(str);
			}
		}).Start();
	}

	private void button26_Click(object sender, EventArgs e)
	{
		List<MicroleavesInfo> listMicro = new List<MicroleavesInfo>();
		listMicroleaves.Invoke((MethodInvoker)delegate
		{
			for (int i = 0; i < listMicroleaves.Items.Count; i++)
			{
				MicroleavesInfo item = listMicroleaves.Items[i] as MicroleavesInfo;
				listMicro.Add(item);
			}
		});
		dataMicro.Rows.Clear();
		new Thread((ThreadStart)delegate
		{
			dataMicro.Invoke((MethodInvoker)delegate
			{
				try
				{
					foreach (MicroleavesInfo item2 in listMicro)
					{
						try
						{
							string path = "C:\\AutoleadManager\\micro\\" + item2.member + "_proxies.json";
							if (File.Exists(path))
							{
								string value = File.ReadAllText(path);
								ResponseMicro responseMicro = JsonConvert.DeserializeObject<ResponseMicro>(value);
								foreach (string datum in responseMicro.data)
								{
									string[] array = datum.Split(':');
									dataMicro.Rows.Add(array[0], array[1], "", item2.member);
								}
							}
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
				getCountryPortMicro();
				btConnectMicro.Enabled = true;
			});
		}).Start();
	}

	private void getCountryPortMicro()
	{
		List<MicroleavesInfo> listMicro = new List<MicroleavesInfo>();
		listMicroleaves.Invoke((MethodInvoker)delegate
		{
			for (int i = 0; i < listMicroleaves.Items.Count; i++)
			{
				MicroleavesInfo item = listMicroleaves.Items[i] as MicroleavesInfo;
				listMicro.Add(item);
			}
		});
		try
		{
			foreach (MicroleavesInfo mi in listMicro)
			{
				try
				{
					string path = "C:\\AutoleadManager\\micro\\" + mi.member + "_geo.json";
					if (!File.Exists(path))
					{
						continue;
					}
					string value = File.ReadAllText(path);
					ResponseMicro res = JsonConvert.DeserializeObject<ResponseMicro>(value);
					if (!(res.code == "200"))
					{
						continue;
					}
					if (res.advanced_geo.Count == 0)
					{
						dataMicro.Invoke((MethodInvoker)delegate
						{
							foreach (DataGridViewRow item2 in (IEnumerable)dataMicro.Rows)
							{
								if (item2.Cells[3].Value.ToString() == mi.member)
								{
									item2.Cells[2].Value = res.data[0].ToUpper();
								}
							}
						});
						continue;
					}
					foreach (string item3 in res.advanced_geo)
					{
						try
						{
							string[] array = item3.Split(':');
							if (array.Length <= 2)
							{
								continue;
							}
							for (int num = int.Parse(array[0]); num <= int.Parse(array[1]); num++)
							{
								try
								{
									string geo2 = array[2];
									string port = num.ToString();
									dataMicro.Invoke((MethodInvoker)delegate
									{
										DataGridViewRow dataGridViewRow = (from DataGridViewRow r in dataMicro.Rows
											where r.Cells[1].Value.ToString() == port && r.Cells[3].Value.ToString() == mi.member
											select r).First();
										dataGridViewRow.Cells[2].Value = geo2.ToUpper();
									});
								}
								catch
								{
								}
							}
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private string getZipcode()
	{
		string text = "";
		if (!string.IsNullOrEmpty(NetworkHelper.currentFakeIP))
		{
			try
			{
				using (WebClient webClient = new WebClient())
				{
					string text2 = webClient.DownloadString("http://ip-api.com/json/" + NetworkHelper.currentFakeIP);
					JObject jObject = new JObject();
					if (!string.IsNullOrEmpty(text2))
					{
						jObject = JObject.Parse(text2);
					}
					text = jObject["zip"].ToString();
				}
				if (string.IsNullOrEmpty(text))
				{
					using WebClient webClient2 = new WebClient();
					string text3 = webClient2.DownloadString("http://api.ipinfodb.com/v3/ip-city/?key=6e1886bdfd0311b40e9538c7b86c032bba70980a07b0d94f5e3334a90f5adf6e&format=json&ip=" + NetworkHelper.currentFakeIP);
					JObject jObject2 = new JObject();
					if (!string.IsNullOrEmpty(text3))
					{
						jObject2 = JObject.Parse(text3);
					}
					text = jObject2["zipCode"].ToString();
				}
			}
			catch
			{
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			Random random = new Random();
			text = new string((from s in Enumerable.Repeat("1234567890", 5)
				select s[random.Next(s.Length)]).ToArray());
		}
		return text;
	}

	private void button28_Click(object sender, EventArgs e)
	{
		foreach (DataGridViewRow item in (IEnumerable)dataMicro.Rows)
		{
			item.Cells[2].Value = "";
		}
		getCountryPortMicro();
	}

	private void label36_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			viewCurrentFakeIP();
		}).Start();
	}

	private void button33_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(txtMicroMember.Text))
		{
			MicroleavesInfo microleavesInfo = new MicroleavesInfo();
			microleavesInfo.member = txtMicroMember.Text.Trim();
			microleavesInfo.token = txtMicroToken.Text.Trim();
			for (int i = 0; i < listMicroleaves.Items.Count; i++)
			{
				MicroleavesInfo microleavesInfo2 = listMicroleaves.Items[i] as MicroleavesInfo;
				if (microleavesInfo.member == microleavesInfo2.member)
				{
					return;
				}
			}
			listMicroleaves.Items.Add(microleavesInfo);
			saveMicro();
			return;
		}
		string[] lines = txtMicroToken.Lines;
		foreach (string text in lines)
		{
			try
			{
				MicroleavesInfo microleavesInfo3 = new MicroleavesInfo();
				microleavesInfo3.member = text.Split('|')[0].Trim();
				microleavesInfo3.token = text.Split('|')[1].Trim();
				for (int k = 0; k < listMicroleaves.Items.Count; k++)
				{
					MicroleavesInfo microleavesInfo4 = listMicroleaves.Items[k] as MicroleavesInfo;
					if (microleavesInfo3.member == microleavesInfo4.member)
					{
						return;
					}
				}
				listMicroleaves.Items.Add(microleavesInfo3);
			}
			catch
			{
			}
		}
		txtMicroToken.Text = "";
		saveMicro();
	}

	private void button32_Click(object sender, EventArgs e)
	{
		try
		{
			listMicroleaves.Items.RemoveAt(listMicroleaves.SelectedIndex);
			saveMicro();
		}
		catch
		{
		}
	}

	private void listMicroleaves_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			MicroleavesInfo microleavesInfo = listMicroleaves.SelectedItem as MicroleavesInfo;
			txtMicroMember.Text = microleavesInfo.member;
			txtMicroToken.Text = microleavesInfo.token;
		}
		catch
		{
		}
	}

	private void btSplitSSH_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		List<string> list = richTextBox1.Lines.ToList();
		list = list.FindAll((string s) => !string.IsNullOrEmpty(s));
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		string text2 = "C:\\" + "AutoleadManager" + "\\listSSH\\";
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		int num = 0;
		int num2 = int.Parse(lbSSHDevice.Text.Trim().Replace("SSH per Device: ", ""));
		foreach (DataGridViewRow item in (IEnumerable)dataAutoleadWin2.Rows)
		{
			if ((bool)item.Cells["colCheck2"].Value)
			{
				string text3 = item.Cells["colDevice2"].Value.ToString();
				string path = text + text3;
				if (checkRemoveOldSSH.Checked)
				{
					File.WriteAllText(path, "splitssh1");
				}
				else
				{
					File.WriteAllText(path, "splitssh0");
				}
				List<string> list2 = new List<string>();
				for (int num3 = num; num3 < num2 + num; num3++)
				{
					try
					{
						if (num3 >= list.Count)
						{
							break;
						}
						list2.Add(list[num3]);
						continue;
					}
					catch
					{
						continue;
					}
				}
				File.WriteAllText(text2 + text3, string.Join("\r\n", list2));
			}
			num = num + 1 + num2;
		}
	}

	private void dataAutoleadWin2_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		dataAutoleadWin2.CurrentCell = dataAutoleadWin2.Rows[e.RowIndex].Cells[1];
		richTextBox1_TextChanged(null, null);
	}

	private void richTextBox1_TextChanged(object sender, EventArgs e)
	{
		List<string> list = richTextBox1.Lines.ToList();
		list = list.FindAll((string s) => !string.IsNullOrEmpty(s));
		lbTotalSplitSSH.Text = "Total: " + list.Count;
		int num = 0;
		foreach (DataGridViewRow item in (IEnumerable)dataAutoleadWin2.Rows)
		{
			if ((bool)item.Cells["colCheck2"].Value)
			{
				num++;
			}
		}
		lbSplit.Text = "Split: " + num;
		if (num > 0)
		{
			lbSSHDevice.Text = "SSH per Device: " + (int)Math.Round((double)(list.Count / num));
		}
		else
		{
			lbSSHDevice.Text = "SSH per Device: " + 0;
		}
	}

	private void tabControl3_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Contact.SelectedTab.Text == "ExSetting")
		{
			dataWin1.Rows.Clear();
			List<Process> list = Process.GetProcesses().ToList();
			list = list.FindAll((Process s) => s.ProcessName.ToLower().IndexOf("autolead") >= 0 && s.MainWindowTitle.ToLower().IndexOf("disconnected") < 0);
			{
				foreach (Process item in list)
				{
					string name = item.MainWindowTitle.Split('|')[0].Trim();
					DataGridViewRow dataGridViewRow = dataWin1.Rows.Cast<DataGridViewRow>().FirstOrDefault((DataGridViewRow r) => r.Cells[0].Value.ToString() == name);
					if (dataGridViewRow == null && !string.IsNullOrEmpty(name))
					{
						dataWin1.Rows.Add(true, name);
					}
				}
				return;
			}
		}
		if (Contact.SelectedTab.Name == "tabRRS")
		{
			if (DeviceInfo.SerialNumber != null && button15.Enabled && autogetrrslist)
			{
				button15_Click(null, null);
			}
			return;
		}
		if (tabControl3.SelectedTab.Name == "tabRRSManager")
		{
			List<Process> list2 = Process.GetProcesses().ToList();
			list2 = list2.FindAll((Process s) => s.ProcessName.ToLower().IndexOf("autolead") >= 0 && s.MainWindowTitle.ToLower().IndexOf("disconnected") < 0);
			{
				foreach (Process item2 in list2)
				{
					string name2 = item2.MainWindowTitle.Split('|')[0].Trim();
					DataGridViewRow dataGridViewRow2 = dataAutoleadWin.Rows.Cast<DataGridViewRow>().FirstOrDefault((DataGridViewRow r) => r.Cells[0].Value.ToString() == name2);
					if (dataGridViewRow2 == null && !string.IsNullOrEmpty(name2))
					{
						dataAutoleadWin.Rows.Add(name2, "-", "-", "-", true);
					}
				}
				return;
			}
		}
		if (tabControl3.SelectedTab.Name == "tabAutoleadManager")
		{
			List<Process> list3 = Process.GetProcesses().ToList();
			list3 = list3.FindAll((Process s) => s.ProcessName.ToLower().IndexOf("autolead") >= 0 && s.MainWindowTitle.ToLower().IndexOf("disconnected") < 0);
			{
				foreach (Process item3 in list3)
				{
					string name3 = item3.MainWindowTitle.Split('|')[0].Trim();
					DataGridViewRow dataGridViewRow3 = dataWinAutolead.Rows.Cast<DataGridViewRow>().FirstOrDefault((DataGridViewRow r) => r.Cells[1].Value.ToString() == name3);
					if (dataGridViewRow3 == null && !string.IsNullOrEmpty(name3))
					{
						dataWinAutolead.Rows.Add(true, name3);
					}
				}
				return;
			}
		}
		if (tabControl3.SelectedTab.Name == "tabSplit")
		{
			List<Process> list4 = Process.GetProcesses().ToList();
			list4 = list4.FindAll((Process s) => s.ProcessName.ToLower().IndexOf("autolead") >= 0 && s.MainWindowTitle.ToLower().IndexOf("disconnected") < 0);
			{
				foreach (Process item4 in list4)
				{
					string name4 = item4.MainWindowTitle.Split('|')[0].Trim();
					DataGridViewRow dataGridViewRow4 = dataAutoleadWin2.Rows.Cast<DataGridViewRow>().FirstOrDefault((DataGridViewRow r) => r.Cells[1].Value.ToString() == name4);
					if (dataGridViewRow4 == null && !string.IsNullOrEmpty(name4))
					{
						dataAutoleadWin2.Rows.Add(true, name4);
					}
				}
				return;
			}
		}
		if (tabControl3.SelectedTab.Name == "tabSelectRRS")
		{
			List<Process> list5 = Process.GetProcesses().ToList();
			list5 = list5.FindAll((Process s) => s.ProcessName.ToLower().IndexOf("autolead") >= 0 && s.MainWindowTitle.ToLower().IndexOf("disconnected") < 0);
			{
				foreach (Process item5 in list5)
				{
					string name5 = item5.MainWindowTitle.Split('|')[0].Trim();
					DataGridViewRow dataGridViewRow5 = dataWinAutolead2.Rows.Cast<DataGridViewRow>().FirstOrDefault((DataGridViewRow r) => r.Cells[1].Value.ToString() == name5);
					if (dataGridViewRow5 == null && !string.IsNullOrEmpty(name5))
					{
						dataWinAutolead2.Rows.Add(true, name5);
					}
				}
				return;
			}
		}
		if (!(tabControl3.SelectedTab.Name == "tabWipeSetting"))
		{
			return;
		}
		string path = "C:\\AutoleadManager\\LeadWipeApps.txt";
		string path2 = "C:\\AutoleadManager\\RRSWipeApps.txt";
		listLeadWipeApps.Items.Clear();
		listRRSWipeApps.Items.Clear();
		if (File.Exists(path))
		{
			List<string> list6 = File.ReadAllLines(path).ToList();
			foreach (string item6 in list6)
			{
				if (!string.IsNullOrEmpty(item6))
				{
					listLeadWipeApps.Items.Add(item6);
				}
			}
		}
		if (!File.Exists(path2))
		{
			return;
		}
		List<string> list7 = File.ReadAllLines(path2).ToList();
		foreach (string item7 in list7)
		{
			if (!string.IsNullOrEmpty(item7))
			{
				listRRSWipeApps.Items.Add(item7);
			}
		}
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		try
		{
			if (Text.ToLower().IndexOf("disconnected") >= 0)
			{
				return;
			}
			string text = Text.Split('|')[0].Trim();
			string text2 = "C:\\" + "AutoleadManager";
			string path = text2 + "\\cmd\\" + text;
			if (!File.Exists(path))
			{
				return;
			}
			string text3 = File.ReadAllText(path);
			string text4 = "";
			if (text3.Split('|').Count() > 1)
			{
				text4 = text3.Split('|')[1];
				text3 = text3.Split('|')[0];
			}
			File.Delete(path);
			switch (text3)
			{
			case "rrs":
				runRSSLead();
				break;
			case "delrrs":
				removeRRS0Lead(text4);
				break;
			case "splitssh1":
				splitSSH();
				break;
			case "splitssh0":
				splitSSH(removeold: false);
				break;
			case "setofferlist":
				btnImportOfferList();
				break;
			case "setssh":
				btnImportSSH();
				break;
			case "setvip72":
				btnImportVip72();
				break;
			case "setother":
				btnImportOtherSetting();
				break;
			case "setmicro":
				btnImportMicro();
				break;
			case "setotherproxy":
				btnImportOtherProxy();
				break;
			case "setall":
				try
				{
					btnImportOfferList();
				}
				catch
				{
				}
				try
				{
					btnImportSSH();
				}
				catch
				{
				}
				try
				{
					btnImportVip72();
				}
				catch
				{
				}
				try
				{
					btnImportMicro();
				}
				catch
				{
				}
				try
				{
					btnImportOtherSetting();
					break;
				}
				catch
				{
					break;
				}
			case "startall":
				Contact.SelectedIndex = 0;
				if (btStart.Text == "START" || btStart.Text == "RESUME")
				{
					btnStart_Click(null, null);
				}
				break;
			case "stopall":
				Contact.SelectedIndex = 0;
				if (btStart.Text == "STOP")
				{
					btnStart_Click(null, null);
				}
				break;
			case "resetall":
				Contact.SelectedIndex = 0;
				if (btReset.Enabled)
				{
					Reset_Click(null, null);
				}
				break;
			case "stoprrsall":
				Contact.SelectedIndex = 2;
				if (button19.Text == "STOP")
				{
					button19_Click(null, null);
				}
				break;
			case "resetrrsall":
				Contact.SelectedIndex = 2;
				if (bkreset.Enabled)
				{
					bkreset_Click(null, null);
				}
				break;
			case "startallglobal":
				if (btStart.Text == "STOP")
				{
					btnStart_Click(null, null);
				}
				if (bkreset.Enabled)
				{
					bkreset_Click(null, null);
				}
				btnImportOfferList();
				btnImportOtherSetting();
				Contact.SelectedIndex = 0;
				if (btStart.Text == "START" || btStart.Text == "RESUME")
				{
					btnStart_Click(null, null);
				}
				break;
			case "startselectrrs":
				autoselectRRS(text4);
				break;
			case "delselectrrs":
				autoselectRRS("5");
				break;
			case "selectrrs":
				autoselectRRS("6");
				break;
			case "updatelistapps":
				btnRefreshApp_Click(null, null);
				break;
			case "installapp":
				uploadandInstall(text4);
				break;
			case "runlead":
				runLeadFromTest(text4);
				break;
			}
		}
		catch
		{
		}
	}

	private void runLeadFromTest(string value)
	{
		try
		{
			string[] array = value.Split(';');
			string offerURL = array[0];
			string appid = array[1];
			string text = array[2];
			int num = int.Parse(array[3]);
			if (btStart.Text == "STOP")
			{
				btnStart_Click(null, null);
				Reset_Click(null, null);
			}
			if (combCountry.Items.Count > 0)
			{
				try
				{
					combCountry.Text = text.ToUpper();
				}
				catch
				{
				}
			}
			if (num > 0)
			{
				cbLimitRunTime.Checked = true;
				numCountRun.Value = num;
			}
			else
			{
				cbLimitRunTime.Checked = false;
				numCountRun.Value = 0m;
			}
			button6_Click(null, null);
			string text2 = "";
			try
			{
				text2 = AppList.FindAll((appDetail a) => a.appID == appid)[0].appName;
			}
			catch
			{
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "Test";
			}
			offerItem offerItem2 = new offerItem();
			offerItem2.appID = appid;
			offerItem2.appName = text2;
			offerItem2.offerEnable = true;
			offerItem2.offerName = "Test";
			offerItem2.offerReferer = "https://google.com";
			offerItem2.offerURL = offerURL;
			offerItem2.range1 = 5;
			offerItem2.range2 = 6;
			offerItem2.timeSleep = 7;
			offerItem2.timeSleepBefore = 8;
			offerItem2.timeSleepBeforeRandom = false;
			offerListItem.Add(offerItem2);
			saveofferlist();
			loadofferlist();
			if (btStart.Text == "STOP")
			{
				btnStart_Click(null, null);
				Reset_Click(null, null);
			}
			btnStart_Click(null, null);
		}
		catch
		{
		}
	}

	private void splitSSH(bool removeold = true)
	{
		try
		{
			string text = "C:\\" + "AutoleadManager" + "\\listSSH\\";
			if (Text.ToLower().IndexOf("disconnected") >= 0)
			{
				return;
			}
			string path = text + "\\" + Text.Split('|')[0].Trim();
			string value = File.ReadAllText(path);
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			if (removeold)
			{
				button22_Click(null, null);
			}
			importssh(value);
			savessh();
			ssh_uncheck.Invoke((MethodInvoker)delegate
			{
				Label label = ssh_uncheck;
				label.Text = "Uncheck:" + listssh.Count((ssh x) => x.live == "uncheck");
				Label label2 = ssh_used;
				label2.Text = "Used:" + listssh.Count((ssh x) => x.used);
				Label label3 = ssh_live;
				label3.Text = "Live:" + listssh.Count((ssh x) => x.live == "alive");
				Label label4 = ss_dead;
				label4.Text = "Dead:" + listssh.Count((ssh x) => x.live == "dead");
			});
		}
		catch
		{
		}
	}

	private void removeRRS0Lead(string day)
	{
		try
		{
			Contact.SelectedIndex = 2;
			string text = Text.Split('|')[0].Trim();
			string text2 = "C:\\" + "AutoleadManager";
			string path = text2 + "\\listRRS\\" + text + "_del.dat";
			string value = File.ReadAllText(path);
			string text3 = "";
			string text4 = "||";
			List<string> list = JsonConvert.DeserializeObject<List<string>>(value);
			foreach (string item in list)
			{
				text3 += item.Split('|')[0];
				text3 += text4;
			}
			if (day.IndexOf("yes") >= 0)
			{
				for (int i = 0; i < listViewRRS.Items.Count; i++)
				{
					string rrsname = listViewRRS.Items[i].SubItems[7].Text;
					if (list.FindAll((string s) => s.IndexOf(rrsname) >= 0).Count > 0)
					{
						listViewRRS.Items[i].Checked = true;
					}
					else
					{
						listViewRRS.Items[i].Checked = false;
					}
				}
			}
			else
			{
				cmd.deletebackup(text3);
				button15_Click(null, null);
			}
		}
		catch
		{
		}
	}

	private void runRSSLead(bool firstRRS = false)
	{
		try
		{
			btnImportRRSSetting();
			if (combProxytool.Text.ToLower().IndexOf("ssh") >= 0 || combProxytool.Text.ToLower().IndexOf("vip72") >= 0)
			{
				setProxy();
			}
			else if (combProxytool.Text == "Direct")
			{
				combCountry.Items.Clear();
				try
				{
					cmd.disableProxy();
					btProxyApply.Text = "Enable Proxy";
					btProxyApply.BackColor = Color.Aqua;
					label23.Invoke((MethodInvoker)delegate
					{
						label23.Text = "No Proxy";
					});
				}
				catch
				{
				}
			}
			Contact.SelectedIndex = 2;
			Thread.Sleep(2000);
			if (button15.Enabled)
			{
				for (int num = 0; num < listViewRRS.Items.Count; num++)
				{
					listViewRRS.Items[num].Checked = true;
				}
				if (button19.Text == "START")
				{
					button19_Click(null, null);
				}
			}
		}
		catch
		{
		}
	}

	private void button2_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		string contents = "delrrs|" + daycheckrrs + "_no";
		DialogResult dialogResult = MessageBox.Show("Kiểm tra lại RRS xóa?", "RRS Manager", MessageBoxButtons.YesNo);
		if (dialogResult == DialogResult.Yes)
		{
			contents = "delrrs|" + daycheckrrs + "_yes";
		}
		foreach (DataGridViewRow item in (IEnumerable)dataAutoleadWin.Rows)
		{
			if ((bool)item.Cells["colCheck"].Value)
			{
				string path = text + item.Cells[0].Value;
				File.WriteAllText(path, contents);
			}
		}
	}

	private void button3_Click_1(object sender, EventArgs e)
	{
		string contents = "rrs";
		cbCheckCountryRRS.Checked = false;
		if (checkRRSSSHServer.Checked)
		{
			combProxytool.Text = "SSHServerNew";
			cbCheckCountryRRS.Checked = true;
		}
		else if (checkRRSSSHLocal.Checked)
		{
			combProxytool.Text = "SSH";
			cbCheckCountryRRS.Checked = true;
		}
		else if (checkRRSDirect.Checked)
		{
			combProxytool.Text = "Direct";
		}
		btnExportRRSSetting();
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataAutoleadWin.Rows)
		{
			if ((bool)item.Cells["colCheck"].Value)
			{
				string path = text + item.Cells[0].Value;
				File.WriteAllText(path, contents);
			}
		}
	}

	private void btnExportRRSSetting()
	{
		string sourceFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxy.ini";
		string destFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxy.ini";
		string sourceFileName2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\rrs.ini";
		string destFileName2 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\rrs.ini";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
			File.Copy(sourceFileName2, destFileName2, overwrite: true);
		}
		catch
		{
		}
	}

	private void btnImportRRSSetting()
	{
		string destFileName = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxy.ini";
		string sourceFileName = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\proxy.ini";
		string destFileName2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\rrs.ini";
		string sourceFileName2 = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\rrs.ini";
		if (!Directory.Exists("C:\\" + "AutoleadManager\\" + "GlobalSetting"))
		{
			Directory.CreateDirectory("C:\\" + "AutoleadManager\\" + "GlobalSetting");
		}
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
			File.Copy(sourceFileName2, destFileName2, overwrite: true);
		}
		catch
		{
		}
		loadProxySetting();
		loadRRSSetting();
	}

	private void button1_Click_1(object sender, EventArgs e)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		try
		{
			string text = "";
			List<SiteData> list = new List<SiteData>();
			List<SiteData> list2 = new List<SiteData>();
			if (string.IsNullOrEmpty(txtDomainRRS.Text))
			{
				MessageBox.Show("Chưa điền domain");
				return;
			}
			SiteData siteData = new SiteData();
			siteData.url = "http://" + txtDomainRRS.Text;
			list.Add(siteData);
			List<string> listip = new List<string>();
			string text2 = "C:\\" + "AutoleadManager";
			string path = text2 + "\\iplead.json";
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
			foreach (SiteData item in list)
			{
				try
				{
					HttpClient val = new HttpClient();
					try
					{
						DateTime dateTime = DateTime.Now.AddDays(1.0);
						string text3 = string.Format("{0}/api/leadipnew?from={1}&to={2}", item.url, dateTime.AddDays(-1 * (int)numLimitRRS.Value).ToString("yyyy-MM-dd"), dateTime.ToString("yyyy-MM-dd"));
						if (debug)
						{
							Console.WriteLine(text3);
						}
						string result = val.GetStringAsync(text3).Result;
						List<string> collection = JsonConvert.DeserializeObject<List<string>>(result);
						listip.AddRange(collection);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch
				{
					MessageBox.Show("Cannot connect get IP from server");
					return;
				}
			}
			lbTotalRRSIP.Text = "Tổng IP: " + listip.Count;
			if (listip.Count <= 0)
			{
				return;
			}
			text = JsonConvert.SerializeObject(listip);
			File.WriteAllText(path, text);
			daycheckrrs = (int)numLimitRRS.Value;
			int oldDayRRS = (int)numOldRRSDay.Value;
			foreach (DataGridViewRow row in (IEnumerable)dataAutoleadWin.Rows)
			{
				new Thread((ThreadStart)delegate
				{
					checkRRS(row, listip, daycheckrrs, oldDayRRS);
				}).Start();
			}
		}
		catch
		{
		}
	}

	private void checkRRS(DataGridViewRow row, List<string> listIP, int dayLimit, int oldDay)
	{
		try
		{
			if (debug)
			{
				Console.WriteLine(dayLimit);
			}
			string text = "C:\\" + "AutoleadManager";
			Process process = new Process();
			string text2 = row.Cells[0].Value.ToString();
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.WorkingDirectory = text;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.CreateNoWindow = true;
			process.StartInfo.FileName = "RRSManager\\checkRRS.exe";
			process.StartInfo.Arguments = row.Cells[0].Value.ToString();
			process.Start();
			process.WaitForExit();
			string path = text + "\\listRRS\\" + text2 + "_rrs.dat";
			string path2 = text + "\\listRRS\\" + text2 + "_del.dat";
			string value = File.ReadAllText(path);
			List<string> list = JsonConvert.DeserializeObject<List<string>>(value);
			List<string> rrsDay = new List<string>();
			List<string> rrsdel = new List<string>();
			string s = DateTime.Now.ToString("dd/MM/yyyy 00:00:00");
			DateTime dateTime = DateTime.ParseExact(s, "dd/MM/yyyy hh:mm:ss", CultureInfo.InvariantCulture).AddDays(-1 * dayLimit);
			if (debug)
			{
				Console.WriteLine("Last date: " + dateTime.ToString());
			}
			DateTime dateTime2 = DateTime.ParseExact(s, "dd/MM/yyyy hh:mm:ss", CultureInfo.InvariantCulture).AddDays(-1 * oldDay);
			if (debug)
			{
				Console.WriteLine("Old date: " + dateTime2.ToString());
			}
			foreach (string s2 in list)
			{
				string ip = s2.Split('|')[0];
				DateTime dateTime3 = DateTime.ParseExact(s2.Split('|')[1] + " 00:00:00", "dd/MM/yyyy hh:mm:ss", CultureInfo.InvariantCulture);
				string item = s2.Split('|')[2];
				if (dateTime3 < dateTime2)
				{
					rrsDay.Add(s2);
					rrsdel.Add(item);
				}
				else
				{
					if (!(dateTime3 >= dateTime) || ip.IndexOf("127.0.0.1") >= 0)
					{
						continue;
					}
					if (listIP[0].Split('|').Count() > 1)
					{
						rrsDay.Add(s2);
						if (listIP.FindAll((string x) => ip.ToUpper().IndexOf(x.Split('|')[0].ToUpper()) >= 0 && x.Split('|')[1] == s2.Split('|')[1]).Count == 0)
						{
							rrsdel.Add(item);
						}
					}
					else
					{
						rrsDay.Add(s2);
						if (listIP.FindAll((string x) => ip.ToUpper().IndexOf(x.ToUpper()) >= 0).Count == 0)
						{
							rrsdel.Add(item);
						}
					}
				}
			}
			int num = list.Intersect(listIP).Count();
			dataAutoleadWin.Invoke((MethodInvoker)delegate
			{
				row.Cells[1].Value = rrsDay.Count;
				row.Cells[2].Value = rrsDay.Count - rrsdel.Count;
				row.Cells[3].Value = rrsdel.Count;
			});
			value = JsonConvert.SerializeObject(rrsdel);
			File.WriteAllText(path2, value);
			if (text2 == Text.Split('|')[0].Trim())
			{
				Contact.SelectedIndex = 3;
			}
		}
		catch
		{
		}
	}

	private void loadProxySetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxy.ini";
			if (File.Exists(text))
			{
				FileIniDataParser fileIniDataParser = new FileIniDataParser();
				IniData iniData = fileIniDataParser.ReadFile(text);
				try
				{
					combProxytool.SelectedIndex = 0;
				}
				catch
				{
				}
				try
				{
					combProxytoolAfterRRS.SelectedIndex = int.Parse(iniData["Proxy"]["ProxyAfterRRS"].ToString());
				}
				catch
				{
				}
				try
				{
					combCountry.SelectedIndex = 0;
				}
				catch
				{
				}
				try
				{
					cbRefreshSSH.Checked = bool.Parse(iniData["Proxy"]["RefreshSSH"].ToString());
				}
				catch
				{
				}
				try
				{
					cbAutoDelProxy.Checked = bool.Parse(iniData["Proxy"]["AutoDelProxy"].ToString());
				}
				catch
				{
				}
				try
				{
					cbProxyChangeTT.Checked = bool.Parse(iniData["Proxy"]["ProxyChangeTT"].ToString());
				}
				catch
				{
				}
				try
				{
					cbAdvancedMicro.Checked = bool.Parse(iniData["Proxy"]["AdvancedMicro"].ToString());
				}
				catch
				{
				}
				try
				{
					numAddminMicro.Value = new decimal(double.Parse(iniData["Proxy"]["MinutesMicroleaves"].ToString()));
				}
				catch
				{
				}
				try
				{
					numAddminMicro2.Value = new decimal(double.Parse(iniData["Proxy"]["MinutesMicroleaves2"].ToString()));
				}
				catch
				{
				}
				try
				{
					cbisSock5.Checked = bool.Parse(iniData["Proxy"]["isSOCK5"].ToString());
				}
				catch
				{
				}
				try
				{
					tempproxytool = combProxytool.Text;
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private void loadAutoleadSetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\autolead.ini";
			if (File.Exists(text))
			{
				FileIniDataParser fileIniDataParser = new FileIniDataParser();
				IniData iniData = fileIniDataParser.ReadFile(text);
				try
				{
					cbSaveIpOnCmt.Checked = bool.Parse(iniData["Autolead"]["SaveIpOnCmt"]);
				}
				catch
				{
				}
				try
				{
					cbSaveIdfaOnCmt.Checked = bool.Parse(iniData["Autolead"]["SaveIdfaOnCmt"]);
				}
				catch
				{
				}
				try
				{
					cbWipeFull.Checked = bool.Parse(iniData["Autolead"]["FullWipe"]);
				}
				catch
				{
				}
				try
				{
					cbUseBackup.Checked = bool.Parse(iniData["Autolead"]["UseBackup"]);
				}
				catch
				{
				}
				try
				{
					cbLimitRunTime.Checked = bool.Parse(iniData["Autolead"]["LimitRunTime"]);
				}
				catch
				{
				}
				try
				{
					numBackupRate.Value = int.Parse(iniData["Autolead"]["BackupRate"]);
				}
				catch
				{
				}
				try
				{
					numCountRun.Value = int.Parse(iniData["Autolead"]["CountRun"]);
				}
				catch
				{
				}
				try
				{
					itunesX.Value = int.Parse(iniData["Autolead"]["itunesX"]);
				}
				catch
				{
				}
				try
				{
					itunesY.Value = int.Parse(iniData["Autolead"]["itunesY"]);
				}
				catch
				{
				}
				try
				{
					safariX.Value = int.Parse(iniData["Autolead"]["safariX"]);
				}
				catch
				{
				}
				try
				{
					safariY.Value = int.Parse(iniData["Autolead"]["safariY"]);
				}
				catch
				{
				}
				try
				{
					checkIDFA.Checked = bool.Parse(iniData["Autolead"]["checkIDFA"]);
				}
				catch
				{
				}
				try
				{
					checkSmartLink.Checked = bool.Parse(iniData["Autolead"]["checkSmartLink"]);
				}
				catch
				{
				}
				try
				{
					txtIDFAParam.Text = iniData["Autolead"]["IDFAParam"].ToString();
				}
				catch
				{
				}
				try
				{
					checkPassnew.Checked = bool.Parse(iniData["Autolead"]["Passnew"]);
				}
				catch
				{
				}
				try
				{
					numRatepassmew.Value = int.Parse(iniData["Autolead"]["Passnewrate"]);
				}
				catch
				{
				}
				try
				{
					safariX3.Value = int.Parse(iniData["Autolead"]["safariX3"]);
				}
				catch
				{
				}
				try
				{
					safariY3.Value = int.Parse(iniData["Autolead"]["safariY3"]);
				}
				catch
				{
				}
				try
				{
					cbSaveDevice.Checked = bool.Parse(iniData["Autolead"]["SaveDevice"]);
				}
				catch
				{
				}
				try
				{
					cbCheckIPAppstore.Checked = bool.Parse(iniData["Autolead"]["CheckIPAppstore"]);
				}
				catch
				{
				}
				try
				{
					checkAutoStart.Checked = bool.Parse(iniData["Autolead"]["CheckAutoStart"]);
				}
				catch
				{
				}
				try
				{
					checkAutoStop.Checked = bool.Parse(iniData["Autolead"]["CheckAutoStop"]);
				}
				catch
				{
				}
				try
				{
					txtTimeStart.Text = iniData["Autolead"]["TimeAutoStart"];
				}
				catch
				{
				}
				try
				{
					txtTimeStop.Text = iniData["Autolead"]["TimeAutoStop"];
				}
				catch
				{
				}
				try
				{
					cbSkipOpenApp.Checked = bool.Parse(iniData["Autolead"]["SkipOpenApp"]);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private void loadRRSSetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\rrs.ini";
			if (File.Exists(text))
			{
				FileIniDataParser fileIniDataParser = new FileIniDataParser();
				IniData iniData = fileIniDataParser.ReadFile(text);
				try
				{
					cbRRSThenLead.Checked = bool.Parse(iniData["RRS"]["RRSThenLead"]);
				}
				catch
				{
				}
				try
				{
					cbRandomRRS.Checked = bool.Parse(iniData["RRS"]["RandomRRS"]);
				}
				catch
				{
				}
				try
				{
					cbUseScriptRRS.Checked = bool.Parse(iniData["RRS"]["UseScriptRRS"]);
				}
				catch
				{
				}
				try
				{
					cbCheckCountryRRS.Checked = bool.Parse(iniData["RRS"]["RRSUsingSSH"]);
				}
				catch
				{
				}
				try
				{
					cbRRSLoop.Checked = bool.Parse(iniData["RRS"]["RRSLoop"]);
				}
				catch
				{
				}
				try
				{
					cbRRSRandomScript.Checked = bool.Parse(iniData["RRS"]["RRSRandomScript"]);
				}
				catch
				{
				}
				try
				{
					numRRSTimeWait.Value = int.Parse(iniData["RRS"]["RRSTimeWait"]);
				}
				catch
				{
				}
				try
				{
					numRRSLoop.Value = int.Parse(iniData["RRS"]["RRSLoopNum"]);
				}
				catch
				{
				}
				try
				{
					numScriptPerDay.Value = int.Parse(iniData["RRS"]["RRSScriptPerDay"]);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private void loadDeviceSetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			combProxytool.SelectedIndex = 0;
			combCountry.SelectedIndex = 0;
			txtUrl.Text = "http://118.70.190.153:8005/setclip.php?serial=" + DeviceInfo.SerialNumber;
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\device.ini";
			if (File.Exists(text))
			{
				FileIniDataParser fileIniDataParser = new FileIniDataParser();
				IniData iniData = fileIniDataParser.ReadFile(text);
				try
				{
					cbiPhoneModel.Checked = true;
				}
				catch
				{
				}
				try
				{
					cbiPadModel.Checked = false;
				}
				catch
				{
				}
				try
				{
					c_fakescreen.Checked = false;
				}
				catch
				{
				}
				try
				{
					cbLeadWipeApps.Checked = true;
				}
				catch
				{
				}
				try
				{
					cbRRSWipeApps.Checked = true;
				}
				catch
				{
				}
				try
				{
					cbAutoFixMouse.Checked = false;
				}
				catch
				{
				}
				try
				{
					combMinVer.Text = "16.0";
				}
				catch
				{
				}
				try
				{
					combMaxVer.Text = "18.4";
				}
				catch
				{
				}
				try
				{
					cbNetworkSave.Text = "";
				}
				catch
				{
				}
				try
				{
					cbHideIDFA.Checked = false;
				}
				catch
				{
				}
				try
				{
					c_fake4g.Checked = true;
				}
				catch
				{
				}
			}
			if (combMinVer.Text == "")
			{
				combMinVer.SelectedIndex = 0;
			}
			if (!Directory.Exists("C:\\AutoleadManager\\OldDevice"))
			{
				Directory.CreateDirectory("C:\\AutoleadManager\\OldDevice");
			}
		}
		catch
		{
		}
	}

	private void loadIDFABackup()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		string autoleadver = "";
		l_autover.Invoke((MethodInvoker)delegate
		{
			autoleadver = l_autover.Text;
		});
		try
		{
			if (autoleadver.IndexOf("HpLead:3") >= 0)
			{
				string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa2.dat";
				if (File.Exists(path))
				{
					string value = File.ReadAllText(path);
					listDeviceGeneral = JsonConvert.DeserializeObject<List<DeviceGeneral>>(value);
					label130.Invoke((MethodInvoker)delegate
					{
						label130.Text = "Count: " + listDeviceGeneral.Count;
					});
				}
				return;
			}
			string path2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa.dat";
			if (File.Exists(path2))
			{
				string value2 = File.ReadAllText(path2);
				listOldDevice = JsonConvert.DeserializeObject<List<OldDevice>>(value2);
				label130.Invoke((MethodInvoker)delegate
				{
					label130.Text = "Count: " + listOldDevice.Count;
				});
			}
		}
		catch
		{
		}
	}

	private void loadOtherSetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\setting.ini";
			if (File.Exists(text))
			{
				FileIniDataParser fileIniDataParser = new FileIniDataParser();
				IniData iniData = fileIniDataParser.ReadFile(text);
				try
				{
					txtUrl.Text = iniData["Support"]["Url"].ToString();
				}
				catch
				{
				}
				try
				{
					cbFakeTimezone.Checked = bool.Parse(iniData["Setting"]["FakeTimezone"]);
				}
				catch
				{
				}
				try
				{
					cbFakeCarrier.Checked = bool.Parse(iniData["Setting"]["FakeCarrier"]);
				}
				catch
				{
				}
				try
				{
					cbCustomCountry.Checked = bool.Parse(iniData["Setting"]["CustomCountry"]);
				}
				catch
				{
				}
				try
				{
					cbFakeLanguage.Checked = bool.Parse(iniData["Setting"]["FakeLanguage"]);
				}
				catch
				{
				}
				try
				{
					cbFakeRegion.Checked = bool.Parse(iniData["Setting"]["FakeRegion"]);
				}
				catch
				{
				}
				try
				{
					cbFakeGPS.Checked = bool.Parse(iniData["Setting"]["FakeGPS"]);
				}
				catch
				{
				}
				try
				{
					comFakeLanguage.SelectedIndex = int.Parse(iniData["Setting"]["comFakeLanguage"].ToString());
				}
				catch
				{
				}
				try
				{
					comFakeCountry.SelectedIndex = int.Parse(iniData["Setting"]["comFakeCountry"].ToString());
				}
				catch
				{
				}
				try
				{
					comFakeRegion.SelectedIndex = int.Parse(iniData["Setting"]["comFakeRegion"].ToString());
				}
				catch
				{
				}
				try
				{
					comFakeTimezone.Text = iniData["Setting"]["comFakeTimezone"].ToString();
				}
				catch
				{
				}
				try
				{
					cbAutoFakeLocation.Checked = bool.Parse(iniData["Setting"]["AutoFakeLocation"]);
				}
				catch
				{
				}
				try
				{
					numMaxLoadUrl.Value = int.Parse(iniData["Setting"]["numMaxLoadUrl"].ToString());
				}
				catch
				{
				}
				try
				{
					numMaxWipeData.Value = int.Parse(iniData["Setting"]["numMaxWipeData"].ToString());
				}
				catch
				{
				}
				try
				{
					numMaxRestoreRRS.Value = int.Parse(iniData["Setting"]["numMaxRestoreRRS"].ToString());
				}
				catch
				{
				}
				try
				{
					numLimitWrong.Value = int.Parse(iniData["Setting"]["numLimitWrong"].ToString());
				}
				catch
				{
				}
				try
				{
					checkStopWhenWrong.Checked = bool.Parse(iniData["Setting"]["checkStopWhenWrong"].ToString());
				}
				catch
				{
				}
				try
				{
					checkAppWrong.Checked = bool.Parse(iniData["Setting"]["checkAppWrong"].ToString());
				}
				catch
				{
					cbAutoFakeLocation.Checked = true;
				}
			}
			string path = "C:\\" + "AutoleadManager" + "\\selectrrspercent.dat";
			if (File.Exists(text))
			{
				List<int> list = JsonConvert.DeserializeObject<List<int>>(File.ReadAllText(path));
				if (list.Count == 60)
				{
					RRS1min.Value = list[0];
					RRS1max.Value = list[1];
					RRS2min.Value = list[2];
					RRS2max.Value = list[3];
					RRS3min.Value = list[4];
					RRS3max.Value = list[5];
					RRS4min.Value = list[6];
					RRS4max.Value = list[7];
					RRS5min.Value = list[8];
					RRS5max.Value = list[9];
					RRS6min.Value = list[10];
					RRS6max.Value = list[11];
					RRS7min.Value = list[12];
					RRS7max.Value = list[13];
					RRS8min.Value = list[14];
					RRS8max.Value = list[15];
					RRS9min.Value = list[16];
					RRS9max.Value = list[17];
					RRS10min.Value = list[18];
					RRS10max.Value = list[19];
					RRS11min.Value = list[20];
					RRS11max.Value = list[21];
					RRS12min.Value = list[22];
					RRS12max.Value = list[23];
					RRS13min.Value = list[24];
					RRS13max.Value = list[25];
					RRS14min.Value = list[26];
					RRS14max.Value = list[27];
					RRS15min.Value = list[28];
					RRS15max.Value = list[29];
					RRS16min.Value = list[30];
					RRS16max.Value = list[31];
					RRS17min.Value = list[32];
					RRS17max.Value = list[33];
					RRS18min.Value = list[34];
					RRS18max.Value = list[35];
					RRS19min.Value = list[36];
					RRS19max.Value = list[37];
					RRS20min.Value = list[38];
					RRS20max.Value = list[39];
					RRS21min.Value = list[40];
					RRS21max.Value = list[41];
					RRS22min.Value = list[42];
					RRS22max.Value = list[43];
					RRS23min.Value = list[44];
					RRS23max.Value = list[45];
					RRS24min.Value = list[46];
					RRS24max.Value = list[47];
					RRS25min.Value = list[48];
					RRS25max.Value = list[49];
					RRS26min.Value = list[50];
					RRS26max.Value = list[51];
					RRS27min.Value = list[52];
					RRS27max.Value = list[53];
					RRS28min.Value = list[54];
					RRS28max.Value = list[55];
					RRS29min.Value = list[56];
					RRS29max.Value = list[57];
					RRS30min.Value = list[58];
					RRS30max.Value = list[59];
				}
			}
			TabAutoRRSInit();
		}
		catch
		{
		}
	}

	private void TabAutoRRSInit()
	{
		listRRSmin.Add(RRS1min);
		listRRSmin.Add(RRS2min);
		listRRSmin.Add(RRS3min);
		listRRSmin.Add(RRS4min);
		listRRSmin.Add(RRS5min);
		listRRSmin.Add(RRS6min);
		listRRSmin.Add(RRS7min);
		listRRSmin.Add(RRS8min);
		listRRSmin.Add(RRS9min);
		listRRSmin.Add(RRS10min);
		listRRSmax.Add(RRS1max);
		listRRSmax.Add(RRS2max);
		listRRSmax.Add(RRS3max);
		listRRSmax.Add(RRS4max);
		listRRSmax.Add(RRS5max);
		listRRSmax.Add(RRS6max);
		listRRSmax.Add(RRS7max);
		listRRSmax.Add(RRS8max);
		listRRSmax.Add(RRS9max);
		listRRSmax.Add(RRS10max);
	}

	private void cbAutoFakeLocation_CheckedChanged(object sender, EventArgs e)
	{
		comFakeCountry.Enabled = cbCustomCountry.Checked && !cbAutoFakeLocation.Checked;
		comFakeRegion.Enabled = cbFakeRegion.Checked && !cbAutoFakeLocation.Checked;
		Label label = comFakeTimezone;
		NumericUpDown numericUpDown = longtitude;
		bool enabled = !cbAutoFakeLocation.Checked;
		latitude.Enabled = enabled;
		numericUpDown.Enabled = enabled;
		label.Enabled = enabled;
		if (cbAutoFakeLocation.Checked)
		{
			cbAutoFakeLocation.Checked = true;
			cbFakeTimezone.Checked = true;
			cbFakeCarrier.Checked = true;
			cbCustomCountry.Checked = true;
			cbFakeRegion.Checked = true;
			cbFakeGPS.Checked = true;
		}
		saveOtherSetting();
	}

	private void saveProxySetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = "";
			FileIniDataParser fileIniDataParser = new FileIniDataParser();
			IniData iniData = new IniData();
			text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxy.ini";
			if (!File.Exists(text))
			{
				File.Create(text);
			}
			iniData = new IniData();
			iniData["Proxy"]["Type"] = combProxytool.SelectedIndex.ToString();
			iniData["Proxy"]["Country"] = combCountry.SelectedIndex.ToString();
			iniData["Proxy"]["RefreshSSH"] = cbRefreshSSH.Checked.ToString();
			iniData["Proxy"]["AutoDelProxy"] = cbAutoDelProxy.Checked.ToString();
			iniData["Proxy"]["ProxyChangeTT"] = cbProxyChangeTT.Checked.ToString();
			iniData["Proxy"]["AdvancedMicro"] = cbAdvancedMicro.Checked.ToString();
			iniData["Proxy"]["MinutesMicroleaves"] = ((double)numAddminMicro.Value).ToString();
			iniData["Proxy"]["MinutesMicroleaves2"] = ((double)numAddminMicro2.Value).ToString();
			iniData["Proxy"]["isSOCK5"] = cbisSock5.Checked.ToString();
			iniData["Proxy"]["ProxyAfterRRS"] = combProxytoolAfterRRS.SelectedIndex.ToString();
			fileIniDataParser.WriteFile(text, iniData);
		}
		catch
		{
		}
	}

	private void saveAutoleadSetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\autolead.ini";
			if (!File.Exists(text))
			{
				File.Create(text);
			}
			FileIniDataParser fileIniDataParser = new FileIniDataParser();
			IniData iniData = new IniData();
			iniData["Autolead"]["SaveIpOnCmt"] = cbSaveIpOnCmt.Checked.ToString();
			iniData["Autolead"]["SaveIdfaOnCmt"] = cbSaveIdfaOnCmt.Checked.ToString();
			iniData["Autolead"]["FullWipe"] = cbWipeFull.Checked.ToString();
			iniData["Autolead"]["UseBackup"] = cbUseBackup.Checked.ToString();
			iniData["Autolead"]["LimitRunTime"] = cbLimitRunTime.Checked.ToString();
			iniData["Autolead"]["BackupRate"] = numBackupRate.Value.ToString();
			iniData["Autolead"]["CountRun"] = numCountRun.Value.ToString();
			iniData["Autolead"]["itunesX"] = itunesX.Value.ToString();
			iniData["Autolead"]["itunesY"] = itunesY.Value.ToString();
			iniData["Autolead"]["safariX"] = safariX.Value.ToString();
			iniData["Autolead"]["safariY"] = safariY.Value.ToString();
			iniData["Autolead"]["checkIDFA"] = checkIDFA.Checked.ToString();
			iniData["Autolead"]["checkSmartLink"] = checkSmartLink.Checked.ToString();
			iniData["Autolead"]["IDFAParam"] = txtIDFAParam.Text.ToString();
			iniData["Autolead"]["Passnew"] = checkPassnew.Checked.ToString();
			iniData["Autolead"]["Pasnewrate"] = numRatepassmew.Value.ToString();
			iniData["Autolead"]["safariX3"] = safariX3.Value.ToString();
			iniData["Autolead"]["safariY3"] = safariY3.Value.ToString();
			iniData["Autolead"]["SaveDevice"] = cbSaveDevice.Checked.ToString();
			iniData["Autolead"]["CheckIPAppstore"] = cbCheckIPAppstore.Checked.ToString();
			iniData["Autolead"]["CheckAutoStart"] = checkAutoStart.Checked.ToString();
			iniData["Autolead"]["CheckAutoStop"] = checkAutoStop.Checked.ToString();
			iniData["Autolead"]["TimeAutoStart"] = txtTimeStart.Text.ToString();
			iniData["Autolead"]["TimeAutoStop"] = txtTimeStop.Text.ToString();
			iniData["Autolead"]["SkipOpenApp"] = cbSkipOpenApp.Checked.ToString();
			fileIniDataParser.WriteFile(text, iniData);
		}
		catch
		{
		}
	}

	private void saveRRSSetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = "";
			FileIniDataParser fileIniDataParser = new FileIniDataParser();
			IniData iniData = new IniData();
			text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\rrs.ini";
			if (!File.Exists(text))
			{
				File.Create(text);
			}
			iniData = new IniData();
			iniData["RRS"]["RRSThenLead"] = cbRRSThenLead.Checked.ToString();
			iniData["RRS"]["RandomRRS"] = cbRandomRRS.Checked.ToString();
			iniData["RRS"]["UseScriptRRS"] = cbUseScriptRRS.Checked.ToString();
			iniData["RRS"]["RRSUsingSSH"] = cbCheckCountryRRS.Checked.ToString();
			iniData["RRS"]["RRSLoop"] = cbRRSLoop.Checked.ToString();
			iniData["RRS"]["RRSRandomScript"] = cbRRSRandomScript.Checked.ToString();
			iniData["RRS"]["RRSTimeWait"] = numRRSTimeWait.Value.ToString();
			iniData["RRS"]["RRSLoopNum"] = numRRSLoop.Value.ToString();
			iniData["RRS"]["RRSScriptPerDay"] = numScriptPerDay.Value.ToString();
			fileIniDataParser.WriteFile(text, iniData);
		}
		catch
		{
		}
	}

	private void saveDeviceSetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = "";
			FileIniDataParser fileIniDataParser = new FileIniDataParser();
			IniData iniData = new IniData();
			text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\device.ini";
			if (!File.Exists(text))
			{
				File.Create(text);
			}
			iniData = new IniData();
			try
			{
				iniData["Setting"]["iPhoneModel"] = cbiPhoneModel.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["iPadModel"] = cbiPadModel.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["MinVersionFake"] = combMinVer.Text.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["MaxVersionFake"] = combMaxVer.Text.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["FakeScreen"] = c_fakescreen.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["LeadWipeApps"] = cbLeadWipeApps.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["RRSWipeApps"] = cbRRSWipeApps.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["AutoFixMouse"] = cbAutoFixMouse.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["NetworkSave"] = cbNetworkSave.Text.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["IOS14HideIDFA"] = cbHideIDFA.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["Fake4G"] = c_fake4g.Checked.ToString();
			}
			catch
			{
			}
			fileIniDataParser.WriteFile(text, iniData);
		}
		catch
		{
		}
	}

	private void saveOtherSetting()
	{
		if (DeviceInfo.SerialNumber == null)
		{
			return;
		}
		try
		{
			string text = "";
			FileIniDataParser fileIniDataParser = new FileIniDataParser();
			IniData iniData = new IniData();
			text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\setting.ini";
			if (!File.Exists(text))
			{
				File.Create(text);
			}
			iniData = new IniData();
			try
			{
				iniData["Support"]["Url"] = txtUrl.Text.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["AutoFakeLocation"] = cbAutoFakeLocation.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["FakeTimezone"] = cbFakeTimezone.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["FakeCarrier"] = cbFakeCarrier.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["CustomCountry"] = cbCustomCountry.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["FakeLanguage"] = cbFakeLanguage.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["FakeRegion"] = cbFakeRegion.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["FakeGPS"] = cbFakeGPS.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["comFakeLanguage"] = comFakeLanguage.SelectedIndex.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["comFakeCountry"] = comFakeCountry.SelectedIndex.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["comFakeRegion"] = comFakeRegion.SelectedIndex.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["comFakeTimezone"] = comFakeTimezone.Text;
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["numMaxLoadUrl"] = numMaxLoadUrl.Value.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["numMaxWipeData"] = numMaxWipeData.Value.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["numMaxRestoreRRS"] = numMaxRestoreRRS.Value.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["numLimitWrong"] = numLimitWrong.Value.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["checkStopWhenWrong"] = checkStopWhenWrong.Checked.ToString();
			}
			catch
			{
			}
			try
			{
				iniData["Setting"]["checkAppWrong"] = checkAppWrong.Checked.ToString();
			}
			catch
			{
			}
			fileIniDataParser.WriteFile(text, iniData);
		}
		catch
		{
		}
	}

	private void cbFakeTimezone_CheckedChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void comFakeTimezone_TextChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void cbFakeCarrier_CheckedChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void cbCustomCountry_CheckedChanged(object sender, EventArgs e)
	{
		comFakeCountry.Enabled = cbCustomCountry.Checked && !cbAutoFakeLocation.Checked;
		saveOtherSetting();
	}

	private void comFakeCountry_SelectedIndexChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void cbFakeLanguage_CheckedChanged(object sender, EventArgs e)
	{
		comFakeLanguage.Enabled = cbFakeLanguage.Checked && !cbAutoFakeLocation.Checked;
		saveOtherSetting();
	}

	private void comFakeLanguage_SelectedIndexChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void cbFakeRegion_CheckedChanged(object sender, EventArgs e)
	{
		comFakeRegion.Enabled = cbFakeRegion.Checked && !cbAutoFakeLocation.Checked;
		saveOtherSetting();
	}

	private void comFakeRegion_SelectedIndexChanged(object sender, EventArgs e)
	{
		comFakeCountry.Text = comFakeRegion.Text;
		List<languagecode> listLanguageCode = RunData.getInstance().listLanguageCode;
		List<countrycodeiOS> countrycodeiOs = RunData.getInstance().listCountryCodeiOS;
		comFakeLanguage.Text = listLanguageCode.FirstOrDefault((languagecode x) => x.langcode == countrycodeiOs.FirstOrDefault((countrycodeiOS y) => y.countryname == comFakeRegion.Text).languageCode).langname;
		comFakeLanguage.Refresh();
	}

	private void cbFakeGPS_CheckedChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void cbiPhoneModel_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void cbiPadModel_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void cbRRSThenLead_CheckedChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void cbRandomRRS_CheckedChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void cbUseScriptRRS_CheckedChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void cbRRSUsingSSH_CheckedChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void cbRRSLoop_CheckedChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void cbRRSRandomScript_CheckedChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void numRRSTimeWait_ValueChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void cbSaveIpOnCmt_CheckedChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void cbWipeFull_CheckedChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void cbUseBackup_CheckedChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void numBackupRate_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void cbLimitRunTime_CheckedChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void numCountRun_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void safariX_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void safariY_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void itunesX_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void itunesY_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void numCountRun_ValueChanged_1(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void checkSmartLink_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (checkSmartLink.Checked)
			{
				string text = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\appstore.lua";
				string text2 = "";
				if (DeviceInfo.DeviceOSVersion.IndexOf("13.") >= 0)
				{
					text2 = "ios13.txt";
				}
				else if (DeviceInfo.DeviceOSVersion.IndexOf("14.") >= 0)
				{
					text2 = "ios14.txt";
				}
				else if (DeviceInfo.DeviceOSVersion.IndexOf("12.") >= 0)
				{
					text2 = "ios12.txt";
				}
				if (!string.IsNullOrEmpty(text2))
				{
					using (WebClient webClient = new WebClient())
					{
						string contents = webClient.DownloadString(serverhost1 + "appstore/" + text2);
						File.WriteAllText(text, contents);
					}
					string username = "root";
					string password = "alpine";
					string directory = "/private/var/mobile/Library/AutoTouch/Scripts";
					using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
					{
						try
						{
							sftpClient.Connect();
							upfile(sftpClient, text, directory, showpercent: false);
							sftpClient.Disconnect();
						}
						catch
						{
						}
					}
					File.Delete(text);
				}
			}
		}
		catch
		{
		}
		saveAutoleadSetting();
	}

	private void checkIDFA_CheckedChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void txtIDFAParam_TextChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void txtUrl_TextChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void cbRefreshSSH_CheckedChanged(object sender, EventArgs e)
	{
		saveProxySetting();
	}

	private void numMaxLoadUrl_ValueChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void numMaxWipeData_ValueChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void numMaxRestoreRRS_ValueChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void checkBox4_CheckedChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void checkAppWrong_CheckedChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void numericUpDown5_ValueChanged(object sender, EventArgs e)
	{
		saveOtherSetting();
	}

	private void button48_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		btnExportOfferList();
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "setofferlist");
			}
		}
	}

	private void button49_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		btnExportSSH();
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "setssh");
			}
		}
	}

	private void button50_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		btnExportVip72();
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "setvip72");
			}
		}
	}

	private void button51_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		btnExportOtherSetting();
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "setother");
			}
		}
	}

	private void button4_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		btnExportMicro();
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "setmicro");
			}
		}
	}

	private void button7_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "rrs");
			}
		}
	}

	private void button5_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "stoprrsall");
			}
		}
	}

	private void button6_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "resetrrsall");
			}
		}
	}

	private void button10_Click(object sender, EventArgs e)
	{
		if (listView3.SelectedItems.Count > 0)
		{
			int index = listView3.Items.IndexOf(listView3.SelectedItems[0]);
			offerListItemGlobal.RemoveAt(index);
			listView3.Items[index].Remove();
			saveofferlistGlobal();
		}
	}

	private void button9_Click(object sender, EventArgs e)
	{
		offerListItemGlobal.Clear();
		listView3.Items.Clear();
		saveofferlistGlobal();
	}

	private void button11_Click_1(object sender, EventArgs e)
	{
		if (listView3.SelectedItems.Count > 0)
		{
			int index = listView3.Items.IndexOf(listView3.SelectedItems[0]);
			offerItem formData = offerListItemGlobal.ElementAt(index);
			optionformGlobal.setFormData(formData);
			optionformGlobal.ShowDialog();
		}
	}

	private void button12_Click(object sender, EventArgs e)
	{
		optionformGlobal.resetFormData();
		optionformGlobal.ShowDialog();
	}

	private void listView3_ItemCheck(object sender, ItemCheckEventArgs e)
	{
		ListViewItem listViewItem = listView3.Items[e.Index];
		if (e.NewValue == CheckState.Checked)
		{
			offerListItemGlobal.ElementAt(e.Index).offerEnable = true;
		}
		else if (e.NewValue == CheckState.Unchecked)
		{
			offerListItemGlobal.ElementAt(e.Index).offerEnable = false;
		}
		saveofferlistGlobal();
	}

	private void button21_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWinAutolead.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "startallglobal");
			}
		}
	}

	private void button18_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWinAutolead.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "stopall");
			}
		}
	}

	private void button20_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWinAutolead.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "resetall");
			}
		}
	}

	private void listView3_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			ListViewItem listViewItem = listView3.SelectedItems[0];
			offerItem offerItem2 = offerListItemGlobal.ElementAt(listViewItem.Index);
			txtOffNameGl.Text = offerItem2.offerName;
			checkOffEnableGl.Checked = offerItem2.offerEnable;
			txtOffUrlGl.Text = offerItem2.offerURL;
			txtOffRefGl.Text = offerItem2.offerReferer;
			checkOffRandomGl.Checked = offerItem2.timeSleepBeforeRandom;
			numOffTime1Gl.Value = offerItem2.timeSleepBefore;
			numOffTime2Gl.Value = offerItem2.range1;
			numOffTime3Gl.Value = offerItem2.range2;
			numOffTime4Gl.Value = offerItem2.timeSleep;
			combOffAppGl.Text = offerItem2.appName;
			txtOffPackageGl.Text = offerItem2.appID;
		}
		catch
		{
		}
	}

	private void button23_Click_1(object sender, EventArgs e)
	{
		offerItem offerItem2 = new offerItem();
		offerItem2.offerName = txtOffNameGl.Text;
		offerItem2.offerEnable = checkOffEnableGl.Checked;
		offerItem2.offerURL = txtOffUrlGl.Text;
		offerItem2.timeSleepBeforeRandom = checkOffRandomGl.Checked;
		offerItem2.offerReferer = txtOffRefGl.Text;
		offerItem2.timeSleepBefore = (int)numOffTime1Gl.Value;
		offerItem2.range1 = (int)numOffTime2Gl.Value;
		offerItem2.range2 = (int)numOffTime3Gl.Value;
		offerItem2.timeSleep = (int)numOffTime4Gl.Value;
		offerItem2.appName = combOffAppGl.Text;
		offerItem2.appID = txtOffPackageGl.Text;
		bool flag = false;
		foreach (offerItem item in offerListItemGlobal)
		{
			if (item.offerName == offerItem2.offerName)
			{
				flag = true;
				item.offerEnable = offerItem2.offerEnable;
				item.offerURL = offerItem2.offerURL;
				item.offerReferer = offerItem2.offerReferer;
				item.timeSleepBeforeRandom = offerItem2.timeSleepBeforeRandom;
				item.timeSleepBefore = offerItem2.timeSleepBefore;
				item.range1 = offerItem2.range1;
				item.range2 = offerItem2.range2;
				item.timeSleep = offerItem2.timeSleep;
				item.appName = offerItem2.appName;
				item.appID = offerItem2.appID;
			}
		}
		if (!flag)
		{
			offerListItemGlobal.Add(offerItem2);
		}
		saveofferlistGlobal();
		loadofferlistGlobal();
	}

	private void combOffAppGl_SelectedIndexChanged(object sender, EventArgs e)
	{
		appDetail appDetail2 = combOffAppGl.SelectedItem as appDetail;
		txtOffPackageGl.Text = appDetail2.appID;
	}

	private void checkPassnew_CheckedChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void numRatepassmew_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void button26_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Text Files (.txt)|*.txt|All Files (*.*)|*.*",
				FilterIndex = 1,
				Multiselect = true
			};
			if (DialogResult.OK != openFileDialog.ShowDialog())
			{
				return;
			}
			List<string> listIP = File.ReadAllLines(openFileDialog.FileName).ToList();
			listIP = listIP.Where((string s) => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
			string text = "C:\\" + "AutoleadManager";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = text + "\\iplead.json";
			File.Delete(path);
			lbTotalRRSIP.Text = "Tổng IP: " + listIP.Count;
			string contents = JsonConvert.SerializeObject(listIP);
			File.WriteAllText(path, contents);
			daycheckrrs = (int)numLimitRRS.Value;
			int dayOld = (int)numOldRRSDay.Value;
			foreach (DataGridViewRow row in (IEnumerable)dataAutoleadWin.Rows)
			{
				new Thread((ThreadStart)delegate
				{
					checkRRS(row, listIP, daycheckrrs, dayOld);
				}).Start();
			}
		}
		catch
		{
		}
	}

	private void button60_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		List<int> list = new List<int>();
		list.Add((int)RRS1min.Value);
		list.Add((int)RRS1max.Value);
		list.Add((int)RRS2min.Value);
		list.Add((int)RRS2max.Value);
		list.Add((int)RRS3min.Value);
		list.Add((int)RRS3max.Value);
		list.Add((int)RRS4min.Value);
		list.Add((int)RRS4max.Value);
		list.Add((int)RRS5min.Value);
		list.Add((int)RRS5max.Value);
		list.Add((int)RRS6min.Value);
		list.Add((int)RRS6max.Value);
		list.Add((int)RRS7min.Value);
		list.Add((int)RRS7max.Value);
		list.Add((int)RRS8min.Value);
		list.Add((int)RRS8max.Value);
		list.Add((int)RRS9min.Value);
		list.Add((int)RRS9max.Value);
		list.Add((int)RRS10min.Value);
		list.Add((int)RRS10max.Value);
		list.Add((int)RRS11min.Value);
		list.Add((int)RRS11max.Value);
		list.Add((int)RRS12min.Value);
		list.Add((int)RRS12max.Value);
		list.Add((int)RRS13min.Value);
		list.Add((int)RRS13max.Value);
		list.Add((int)RRS14min.Value);
		list.Add((int)RRS14max.Value);
		list.Add((int)RRS15min.Value);
		list.Add((int)RRS15max.Value);
		list.Add((int)RRS16min.Value);
		list.Add((int)RRS16max.Value);
		list.Add((int)RRS17min.Value);
		list.Add((int)RRS17max.Value);
		list.Add((int)RRS18min.Value);
		list.Add((int)RRS18max.Value);
		list.Add((int)RRS19min.Value);
		list.Add((int)RRS19max.Value);
		list.Add((int)RRS20min.Value);
		list.Add((int)RRS20max.Value);
		list.Add((int)RRS21min.Value);
		list.Add((int)RRS21max.Value);
		list.Add((int)RRS22min.Value);
		list.Add((int)RRS22max.Value);
		list.Add((int)RRS23min.Value);
		list.Add((int)RRS23max.Value);
		list.Add((int)RRS24min.Value);
		list.Add((int)RRS24max.Value);
		list.Add((int)RRS25min.Value);
		list.Add((int)RRS25max.Value);
		list.Add((int)RRS26min.Value);
		list.Add((int)RRS26max.Value);
		list.Add((int)RRS27min.Value);
		list.Add((int)RRS27max.Value);
		list.Add((int)RRS28min.Value);
		list.Add((int)RRS28max.Value);
		list.Add((int)RRS29min.Value);
		list.Add((int)RRS29max.Value);
		list.Add((int)RRS30min.Value);
		list.Add((int)RRS30max.Value);
		string contents = JsonConvert.SerializeObject(list);
		string path = "C:\\" + "AutoleadManager" + "\\selectrrspercent.dat";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.WriteAllText(path, contents);
		string text = "startselectrrs";
		text = "startselectrrs|" + combProxytoolRRS2.Text;
		string text2 = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWinAutolead2.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				path = text2 + item.Cells[1].Value;
				File.WriteAllText(path, text);
			}
		}
	}

	private void tabPage14_Click(object sender, EventArgs e)
	{
	}

	private void autoselectRRS(string typeproxy = "")
	{
		List<int> list = new List<int>();
		string path = "C:\\" + "AutoleadManager" + "\\selectrrspercent.dat";
		if (!File.Exists(path))
		{
			return;
		}
		if (!string.IsNullOrEmpty(typeproxy) && typeproxy != "5" && typeproxy != "6")
		{
			combProxytool.Text = typeproxy;
			try
			{
				if (btProxyApply.BackColor == Color.Aqua)
				{
					button23_Click(null, null);
				}
			}
			catch
			{
			}
			if (typeproxy.IndexOf("SSH") >= 0)
			{
				cbCheckCountryRRS.Checked = true;
			}
		}
		list = JsonConvert.DeserializeObject<List<int>>(File.ReadAllText(path));
		for (int i = 0; i < listViewRRS.Items.Count; i++)
		{
			listViewRRS.Items[i].Checked = false;
		}
		List<backup> list2 = listbackup.DeepClone();
		List<backup> list3 = new List<backup>();
		for (int j = 0; j < 30; j++)
		{
			try
			{
				int num = Utils.randomNumberBetween(list[j * 2], list[j * 2 + 1]);
				if (num <= 0)
				{
					continue;
				}
				DateTime day = DateTime.Now.AddDays(j * -1);
				List<backup> list4 = list2.FindAll((backup s) => s.timecreate.ToString("yyyy_MM_dd").IndexOf(day.ToString("yyyy_MM_dd")) == 0).ToList();
				list4.OrderBy((backup _) => Guid.NewGuid());
				int num2 = 1;
				try
				{
					num2 = (int)Math.Round((double)list4.Count * (double)num / 100.0, MidpointRounding.AwayFromZero);
					if (num2 < 1 && list4.Count > 0 && num > 0)
					{
						num2 = 1;
					}
				}
				catch
				{
				}
				for (int num3 = 0; num3 < num2; num3++)
				{
					int index = Utils.randomNumberBetween(0, list4.Count);
					list3.Add(list4[index]);
					list4.RemoveAt(index);
				}
			}
			catch
			{
			}
		}
		int l;
		for (l = 0; l < listViewRRS.Items.Count; l++)
		{
			try
			{
				if (list3.FindAll((backup x) => x.filename == listViewRRS.Items[l].SubItems[7].Text).Count > 0)
				{
					listViewRRS.Items[l].Checked = true;
				}
			}
			catch
			{
			}
		}
		Contact.SelectedIndex = 2;
		if (typeproxy == "5")
		{
			button16_Click(null, null);
		}
		else if (typeproxy != "6" && button19.Text == "START")
		{
			button19_Click(null, null);
		}
	}

	private void randomSelectRRS_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void txtScriptChungLead_TextChanged(object sender, EventArgs e)
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungLead.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			File.WriteAllText(path, txtScriptChungLead.Text);
		}
	}

	private void txtScriptChungRRS_TextChanged(object sender, EventArgs e)
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsChungRRS.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			File.WriteAllText(path, txtScriptChungRRS.Text);
		}
	}

	private void txtScriptSupport_TextChanged(object sender, EventArgs e)
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptsTest.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			File.WriteAllText(path, txtScriptSupport.Text);
		}
	}

	private void ipAddressControl1_TextChanged(object sender, EventArgs e)
	{
		if ((combProxytool.Text == "Proxy SOCKS" || combProxytool.Text == "Proxy SOCKS 2" || combProxytool.Text == "Proxy HTTPS" || combProxytool.Text == "Custom") && DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\customProxy.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			string text = "";
			text = ipAddressControl1.Text + ":" + numericPort.Value;
			if (!string.IsNullOrEmpty(text))
			{
				File.WriteAllText(path, text);
			}
		}
	}

	private void tabAutolead_Click(object sender, EventArgs e)
	{
	}

	private void button28_Click_1(object sender, EventArgs e)
	{
		List<string> list = new List<string>();
		double d = double.Parse(combMinVer.Text);
		double d2 = double.Parse(combMaxVer.Text);
		for (int i = (int)Math.Floor(d); i <= (int)Math.Floor(d2); i++)
		{
			list.Add(i.ToString());
		}
		List<string> list2 = new List<string>();
		if (cbiPadModel.Checked)
		{
			list2.Add("iPad");
		}
		if (cbiPhoneModel.Checked)
		{
			list2.Add("iPhone");
		}
		string type = list2.OrderBy((string s) => Guid.NewGuid()).First();
		loadIDFAonServer(string.Join(",", list), type);
	}

	private void loadIDFAonServer(string versions, string type)
	{
		string country = "";
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Getting old device on server...";
			country = combCountry.Text;
		});
		if (country == "")
		{
			country = "VN";
		}
		else if (country.Length > 2)
		{
			country = countryVipToCode.First((string s) => s.ToUpper().IndexOf(country.ToUpper()) >= 0).Split('|')[1];
		}
		using (WebClient webClient = new WebClient())
		{
			string address = serverolddevice + "/getdevice2.php?country=" + country.ToUpper() + "&version=" + versions + "&type=" + type;
			string value = webClient.DownloadString(address);
			listOldDevice = JsonConvert.DeserializeObject<List<OldDevice>>(value);
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Done";
		});
		label130.Invoke((MethodInvoker)delegate
		{
			label130.Text = "Count: " + listOldDevice.Count;
		});
		string contents = JsonConvert.SerializeObject(listOldDevice);
		string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa.dat";
		File.WriteAllText(path, contents);
	}

	private void btnAutoSelectRRS_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < listViewRRS.Items.Count; i++)
		{
			listViewRRS.Items[i].Checked = false;
		}
		List<backup> list = listbackup.DeepClone();
		foreach (backup item in list)
		{
			TimeSpan timeSpan = ((!((TimeZoneInfo)cbRRSTimeZone.SelectedItem).IsDaylightSavingTime(DateTime.Now) || !((TimeZoneInfo)cbRRSTimeZone.SelectedItem).SupportsDaylightSavingTime) ? (((TimeZoneInfo)cbRRSTimeZone.SelectedItem).BaseUtcOffset - TimeZoneInfo.Local.BaseUtcOffset) : (((TimeZoneInfo)cbRRSTimeZone.SelectedItem).BaseUtcOffset - TimeZoneInfo.Local.BaseUtcOffset + TimeSpan.FromHours(1.0)));
			item.timecreate += timeSpan;
			item.timemod += timeSpan;
		}
		int j;
		for (j = 0; j < 10; j++)
		{
			int num = Utils.randomNumberBetween((int)listRRSmin[j].Value, (int)listRRSmax[j].Value);
			List<backup> list2 = list.Where((backup x) => !(x.timecreate.Date == DateTime.Now.Date - TimeSpan.FromDays(j))).ToList();
			int num2 = (int)Math.Round((double)list2.Count * (double)num / 100.0, MidpointRounding.AwayFromZero);
			List<backup> list3 = new List<backup>();
			if (randomSelectRRS.Checked)
			{
				for (int num3 = 0; num3 < num2; num3++)
				{
					int index = Utils.randomNumberBetween(0, list2.Count);
					list3.Add(list2[index]);
					list2.RemoveAt(index);
				}
			}
			else
			{
				list3 = list2.Take(num2).ToList();
			}
			foreach (backup item2 in list3)
			{
				for (int num4 = 0; num4 < listViewRRS.Items.Count; num4++)
				{
					if (listViewRRS.Items[num4].SubItems[7].Text == item2.filename)
					{
						listViewRRS.Items[num4].Checked = true;
					}
				}
			}
		}
		savecheckedssh();
	}

	private void txtDomainRRS_TextChanged(object sender, EventArgs e)
	{
		Settings.Default.domainrrs = txtDomainRRS.Text;
		Settings.Default.Save();
	}

	private void checkBox3_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void radioButton1_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void radioButton2_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void textBox1_TextChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void button32_Click_1(object sender, EventArgs e)
	{
		try
		{
			listMicroleaves.Items.Clear();
			saveMicro();
		}
		catch
		{
		}
	}

	private void button33_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		List<int> list = new List<int>();
		list.Add((int)RRS1min.Value);
		list.Add((int)RRS1max.Value);
		list.Add((int)RRS2min.Value);
		list.Add((int)RRS2max.Value);
		list.Add((int)RRS3min.Value);
		list.Add((int)RRS3max.Value);
		list.Add((int)RRS4min.Value);
		list.Add((int)RRS4max.Value);
		list.Add((int)RRS5min.Value);
		list.Add((int)RRS5max.Value);
		list.Add((int)RRS6min.Value);
		list.Add((int)RRS6max.Value);
		list.Add((int)RRS7min.Value);
		list.Add((int)RRS7max.Value);
		list.Add((int)RRS8min.Value);
		list.Add((int)RRS8max.Value);
		list.Add((int)RRS9min.Value);
		list.Add((int)RRS9max.Value);
		list.Add((int)RRS10min.Value);
		list.Add((int)RRS10max.Value);
		list.Add((int)RRS11min.Value);
		list.Add((int)RRS11max.Value);
		list.Add((int)RRS12min.Value);
		list.Add((int)RRS12max.Value);
		list.Add((int)RRS13min.Value);
		list.Add((int)RRS13max.Value);
		list.Add((int)RRS14min.Value);
		list.Add((int)RRS14max.Value);
		list.Add((int)RRS15min.Value);
		list.Add((int)RRS15max.Value);
		list.Add((int)RRS16min.Value);
		list.Add((int)RRS16max.Value);
		list.Add((int)RRS17min.Value);
		list.Add((int)RRS17max.Value);
		list.Add((int)RRS18min.Value);
		list.Add((int)RRS18max.Value);
		list.Add((int)RRS19min.Value);
		list.Add((int)RRS19max.Value);
		list.Add((int)RRS20min.Value);
		list.Add((int)RRS20max.Value);
		list.Add((int)RRS21min.Value);
		list.Add((int)RRS21max.Value);
		list.Add((int)RRS22min.Value);
		list.Add((int)RRS22max.Value);
		list.Add((int)RRS23min.Value);
		list.Add((int)RRS23max.Value);
		list.Add((int)RRS24min.Value);
		list.Add((int)RRS24max.Value);
		list.Add((int)RRS25min.Value);
		list.Add((int)RRS25max.Value);
		list.Add((int)RRS26min.Value);
		list.Add((int)RRS26max.Value);
		list.Add((int)RRS27min.Value);
		list.Add((int)RRS27max.Value);
		list.Add((int)RRS28min.Value);
		list.Add((int)RRS28max.Value);
		list.Add((int)RRS29min.Value);
		list.Add((int)RRS29max.Value);
		list.Add((int)RRS30min.Value);
		list.Add((int)RRS30max.Value);
		string contents = JsonConvert.SerializeObject(list);
		string path = "C:\\" + "AutoleadManager" + "\\selectrrspercent.dat";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.WriteAllText(path, contents);
		string contents2 = "delselectrrs";
		if (Control.ModifierKeys == Keys.Control)
		{
			contents2 = "selectrrs";
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWinAutolead2.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				path = text + item.Cells[1].Value;
				File.WriteAllText(path, contents2);
			}
		}
	}

	private void button34_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			fixmouse(sendCursor: true);
		}).Start();
	}

	private void fixmouse(bool sendCursor = false)
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Restarting Mouse Support...";
		});
		cmdResult.resetMouseSupport = false;
		cmd.ResetMouseSupport();
		DateTime now = DateTime.Now;
		while (!cmdResult.resetMouseSupport)
		{
			Thread.Sleep(500);
			if ((DateTime.Now - now).TotalSeconds > 30.0)
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Restart Mouse Support Fail";
				});
				break;
			}
		}
		if (sendCursor)
		{
			changeMouseCursor();
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Restart Mouse Support Done";
		});
	}

	private void changeMouseCursor()
	{
		string username = "root";
		string password = "alpine";
		string directory = "/System/Library/CoreServices/SpringBoard.app";
		button36.Invoke((MethodInvoker)delegate
		{
			button36.Enabled = false;
		});
		using SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password);
		try
		{
			sftpClient.Connect();
			List<string> list = new List<string>();
			list.Add("SpringBoard\\MousePointer.png");
			list.Add("SpringBoard\\MousePointer@2x.png");
			foreach (string item in list)
			{
				upfile(sftpClient, item, directory);
			}
			sftpClient.Disconnect();
		}
		catch (Exception ex)
		{
			if (debug)
			{
				Console.WriteLine("Import::An exception has been caught " + ex.ToString());
			}
		}
	}

	public static string FindBinaryValue(string data, string key)
	{
		string pattern = Regex.Escape(key) + "\0/\0(.*?)\0";
		Match match = Regex.Match(data, pattern, RegexOptions.Singleline);
		if (match.Success && match.Groups.Count > 1)
		{
			return match.Groups[1].Value;
		}
		return null;
	}

	private string clearCacheTiktok()
	{
		string text = "";
		try
		{
			string commandText = "find /private/var/mobile/Containers/Data/Application -name \".com.apple.mobile_container_manager.metadata.plist\" -exec sh -c 'grep -a -q \"com.ss.iphone.ugc.tiktok.lite\" \"$1\" && dirname \"$1\"' _ {} \\;";
			string username = "root";
			string password = "alpine";
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Clear Cache Tiktok!";
			});
			string host = DeviceIpControl.Text;
			try
			{
				ConnectionInfo connectionInfo = new ConnectionInfo(host, 22, username, new PasswordAuthenticationMethod(username, password));
				using SshClient sshClient = new SshClient(connectionInfo);
				sshClient.Connect();
				SshCommand sshCommand = sshClient.CreateCommand(commandText);
				text = sshCommand.Execute();
				string text2 = text.Trim();
				List<string> list = new List<string>
				{
					"rm -rf " + text2 + "/Documents/CampaignRootFolder/*",
					"rm -rf " + text2 + "/Documents/aweIMStickerPackage/*",
					"rm -rf " + text2 + "/Documents/com.bytedance.ies/*",
					"rm -rf " + text2 + "/Documents/com.bytedance.ies-effects-test/*",
					"rm -rf " + text2 + "/Library/Caches/*",
					"rm -rf " + text2 + "/Library/alog/*",
					"rm -rf " + text2 + "/tmp/*",
					"rm -rf " + text2 + "/Library/Application Support/gurd_cache/*",
					"rm -rf " + text2 + "/Documents/*/AWEOfflineVideoRootStorageDomain",
					"rm -rf " + text2 + "/Library/Heimdallr/heimdallr.db",
					"rm -rf " + text2 + "/Library/Heimdallr/heimdallr.db-shm",
					"rm -rf " + text2 + "/Library/Heimdallr/heimdallr.db-wal"
				};
				foreach (string item in list)
				{
					sshCommand = sshClient.CreateCommand(item);
					text = sshCommand.Execute();
				}
			}
			catch
			{
			}
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Clear Cache Tiktok done!";
			});
		}
		catch
		{
		}
		return text;
	}

	private string getAppData()
	{
		string phong = "";
		combPhong.Invoke((MethodInvoker)delegate
		{
			try
			{
				phong = combPhong.Text;
			}
			catch
			{
			}
		});
		if (string.IsNullOrEmpty(phong))
		{
			lbWithdraw.Invoke((MethodInvoker)delegate
			{
				lbWithdraw.Text = "Chưa chọn phòng!";
			});
			return "";
		}
		string text = "";
		try
		{
			string commandText = "find /private/var/mobile/Containers/Data/Application -name \".com.apple.mobile_container_manager.metadata.plist\" -exec sh -c 'grep -a -q \"com.ss.iphone.ugc.tiktok.lite\" \"$1\" && dirname \"$1\"' _ {} \\;";
			string username = "root";
			string password = "alpine";
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Get AppData!";
			});
			string host = DeviceIpControl.Text;
			try
			{
				ConnectionInfo connectionInfo = new ConnectionInfo(host, 22, username, new PasswordAuthenticationMethod(username, password));
				using SshClient sshClient = new SshClient(connectionInfo);
				sshClient.Connect();
				SshCommand sshCommand = sshClient.CreateCommand(commandText);
				text = sshCommand.Execute();
				string text2 = text.Trim();
				lbWithdraw.Invoke((MethodInvoker)delegate
				{
					lbWithdraw.Text = "Get Cookies!";
				});
				sshCommand = sshClient.CreateCommand("cat " + text2 + "/Library/Cookies/Cookies.binarycookies");
				text = sshCommand.Execute();
				List<string> list = new List<string>
				{
					"passport_csrf_token", "passport_csrf_token_default", "d_ticket", "multi_sids", "sessionid", "sessionid_ss", "sid_guard", "sid_tt", "tt_session_tlb_tag", "uid_tt",
					"uid_tt_ss", "tt-target-idc-sign", "msToken", "install_id", "ttreq", "store-idc", "store-country-sign", "store-country-code", "store-country-code-src", "tt-target-idc",
					"odin_tt"
				};
				List<string> list2 = new List<string>();
				foreach (string item in list)
				{
					string text3 = FindBinaryValue(text, item);
					if (!string.IsNullOrEmpty(text3))
					{
						list2.Add(item.Trim() + "=" + text3.Trim());
					}
				}
				string cookie = string.Join(";", list2);
				Console.WriteLine("cookies: " + string.Join(";", list2));
				sshCommand = sshClient.CreateCommand("ls " + text2 + "/Documents");
				text = sshCommand.Execute();
				string[] array = text.Split('\n');
				lbWithdraw.Invoke((MethodInvoker)delegate
				{
					lbWithdraw.Text = "Get User Id!";
				});
				string text4 = "";
				string[] array2 = array;
				foreach (string text5 in array2)
				{
					string text6 = text5.Trim();
					if (Regex.IsMatch(text6, "^[0-9]+$"))
					{
						text4 = text6.Trim();
					}
				}
				Console.WriteLine("userId: " + text4);
				string cache = "";
				if (File.Exists("Caches/" + text4 + ".cache"))
				{
					cache = File.ReadAllText("Caches/" + text4 + ".cache");
				}
				lbWithdraw.Invoke((MethodInvoker)delegate
				{
					lbWithdraw.Text = "Get Cashier Url!";
				});
				sshCommand = sshClient.CreateCommand("cat " + text2 + "/Library/tracker_v3.sqlite-wal");
				text = sshCommand.Execute();
				List<string> list3 = new List<string>();
				string pattern = "https:\\/\\/cashier-sg\\.pipopay\\.com\\/pipo_fe\\/virtual_goods\\/gift-card\\?[^\"'\\s]+";
				MatchCollection matchCollection = Regex.Matches(HttpUtility.UrlDecode(text), pattern);
				foreach (Match item2 in matchCollection)
				{
					string value = item2.Value;
					if (value.Contains("fp_scene_tn") && value.Contains("fp_token") && value.Contains("order_id"))
					{
						list3.Add(value);
					}
				}
				if (list3.Count == 0)
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						txtBalance.Text = "";
						txtLinkGift.Text = "";
						lblStatusMsg.Text = "Get AppData Fail!";
					});
				}
				else
				{
					string text7 = list3.Last();
					Console.WriteLine(text7);
					lbWithdraw.Invoke((MethodInvoker)delegate
					{
						lbWithdraw.Text = "Process Withdraw!";
					});
					var (linkGift, balance) = Withdraw.ProcessWithdraw(phong, cookie, text4, cache, text7);
					sshClient.Disconnect();
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						txtBalance.Text = balance.ToString();
						txtLinkGift.Text = linkGift.ToString();
						lblStatusMsg.Text = "Get AppData Done!";
						lbWithdraw.Text = "Done!";
					});
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				Console.WriteLine(ex.Message.ToString());
				MessageBox.Show("Không thể khởi động lại thiết bị", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Get AppData failed!";
				});
			}
		}
		catch
		{
		}
		return text;
	}

	private void Respring(string deviceIP = "")
	{
		string username = "root";
		string password = "alpine";
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Respring!";
		});
		string text = deviceIP;
		if (string.IsNullOrEmpty(text))
		{
			text = DeviceIpControl.Text;
		}
		try
		{
			ConnectionInfo connectionInfo = new ConnectionInfo(text, 22, username, new PasswordAuthenticationMethod(username, password));
			using SshClient sshClient = new SshClient(connectionInfo);
			sshClient.Connect();
			SshCommand sshCommand = sshClient.CreateCommand("killall -9 SpringBoard");
			string str = sshCommand.Execute();
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Respring: " + str;
			});
			sshClient.Disconnect();
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
			Console.WriteLine(ex.Message.ToString());
			MessageBox.Show("Không thể khởi động lại thiết bị", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Respring failed!";
			});
		}
	}

	private void ReloadDaemon(string deviceIP = "")
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Reload Daemon...";
		});
		string status = "Re-Load";
		string DeviceSingleIP = deviceIP;
		if (string.IsNullOrEmpty(DeviceSingleIP))
		{
			DeviceSingleIP = DeviceIpControl.Text;
		}
		string TextCode = "launchctl load -w /Library/LaunchDaemons/com.kidsautopro.kidsdaemon.plist";
		if (!NetworkHelper.validateIP(DeviceSingleIP))
		{
			return;
		}
		Thread ThreadUnload = new Thread((ThreadStart)delegate
		{
			Terminal2(DeviceSingleIP, TextCode, 500, status);
		});
		Invoke((MethodInvoker)delegate
		{
			ThreadUnload.Start();
			while (ThreadUnload.IsAlive)
			{
				Thread.Sleep(200);
				Application.DoEvents();
			}
		});
	}

	private void UnloadDaemon(string deviceIP = "")
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Unloading Daemon...";
		});
		string status = "Unload";
		string DeviceSingleIP = deviceIP;
		if (string.IsNullOrEmpty(DeviceSingleIP))
		{
			DeviceSingleIP = DeviceIpControl.Text;
		}
		string TextCode = "launchctl unload -w /Library/LaunchDaemons/com.kidsautopro.kidsdaemon.plist";
		if (!NetworkHelper.validateIP(DeviceSingleIP))
		{
			return;
		}
		Thread ThreadUnload = new Thread((ThreadStart)delegate
		{
			Terminal2(DeviceSingleIP, TextCode, 500, status);
		});
		Invoke((MethodInvoker)delegate
		{
			ThreadUnload.Start();
			while (ThreadUnload.IsAlive)
			{
				Thread.Sleep(200);
				Application.DoEvents();
			}
		});
	}

	private bool removeRRS(string file)
	{
		try
		{
			WinSCP.Session session = getSession(DeviceIpControl.Text, "root", "alpine", 22);
			if (session.FileExists("/private/var/mobile/Library/KidsAutoRRS/" + file + ".plist"))
			{
				CommandExecutionResult value = session.ExecuteCommand("rm -f /private/var/mobile/Library/KidsAutoRRS/" + file + ".plist");
				Console.WriteLine(value);
			}
			if (session.FileExists("/private/var/mobile/Library/KidsAutoRRS/" + file + ".tgz"))
			{
				CommandExecutionResult commandExecutionResult = session.ExecuteCommand("rm -f /private/var/mobile/Library/KidsAutoRRS/" + file + ".tgz");
			}
			session.Close();
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			return false;
		}
		return true;
	}

	private void Terminal2(string Host, string FunctionText, int Wait, string Action)
	{
		string host = "";
		string username = "root";
		string password = "alpine";
		try
		{
			host = Host;
			ConnectionInfo connectionInfo = new ConnectionInfo(host, 22, username, new PasswordAuthenticationMethod(username, password));
			using SshClient sshClient = new SshClient(connectionInfo);
			Console.WriteLine("Host:: " + host);
			try
			{
				DateTime now = DateTime.Now;
				sshClient.Connect();
				if (!((DateTime.Now - now).TotalSeconds <= 9.0))
				{
					return;
				}
				if (Action == "Install")
				{
					Console.WriteLine("Terminal Code result=" + FunctionText);
					SshCommand sshCommand = sshClient.CreateCommand(FunctionText);
					string text = sshCommand.Execute();
					Console.WriteLine("Terminal Code result=" + text);
					Thread.Sleep(Wait);
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Install Deb on iDevice IP: " + host + " Success.";
					});
				}
				if (Action == "Unload" || Action == "Re-Load")
				{
					SshCommand sshCommand2 = sshClient.CreateCommand(FunctionText);
					string text2 = sshCommand2.Execute();
					Console.WriteLine("Terminal Code result=" + text2);
					Thread.Sleep(Wait);
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = ((Action == "Unload") ? ("Unload tool on iDevice IP: " + host + " Success.") : ("Re-Load tool on iDevice IP: " + host + " Success."));
					});
				}
				if (Action == "Send-Command")
				{
					SshCommand sshCommand3 = sshClient.CreateCommand(FunctionText);
					string text3 = sshCommand3.Execute();
					Thread.Sleep(Wait);
					Console.WriteLine("Send cmd: " + FunctionText);
				}
				sshClient.Disconnect();
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private void button35_Click(object sender, EventArgs e)
	{
		List<string> rrsExport = new List<string>();
		switch (MessageBox.Show("Export All RRS?\n[Yes] Export All\n[No] Export Selected RRS", "Alert!", MessageBoxButtons.YesNoCancel))
		{
		case DialogResult.No:
		{
			for (int i = 0; i < listViewRRS.Items.Count; i++)
			{
				try
				{
					if (listViewRRS.Items[i].Checked)
					{
						rrsExport.Add(listViewRRS.Items[i].SubItems[7].Text);
						Console.WriteLine(listViewRRS.Items[i].SubItems[7].Text.Split('.')[0]);
					}
				}
				catch
				{
				}
			}
			break;
		}
		case DialogResult.Cancel:
			return;
		}
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		DialogResult dialogResult = folderBrowserDialog.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			string folderName = folderBrowserDialog.SelectedPath;
			new Thread((ThreadStart)delegate
			{
				exportRRS(folderName, rrsExport);
			}).Start();
		}
	}

	private void exportRRS(string folder, List<string> rrsExport = null)
	{
		string username = "root";
		string password = "alpine";
		string directory = "/private/var/mobile/Library/KidsAutoRRS";
		button35.Invoke((MethodInvoker)delegate
		{
			button35.Enabled = false;
		});
		using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
		{
			try
			{
				sftpClient.Connect();
				exportRRSfile(sftpClient, directory, folder, A_3: false, rrsExport);
				sftpClient.Disconnect();
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Export RRS Done!";
				});
			}
			catch (Exception ex)
			{
				if (debug)
				{
					Console.WriteLine("ExportRSS::An exception has been caught " + ex.ToString());
				}
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Export RRS Error!";
				});
			}
		}
		button35.Invoke((MethodInvoker)delegate
		{
			button35.Enabled = true;
			button35.Text = "Export RRS";
		});
	}

	private void exportRRSfile(SftpClient ftp, string directory, string folder, bool A_3 = false, List<string> rrsExport = null)
	{
		IEnumerable<SftpFile> enumerable = ftp.ListDirectory(directory);
		int count1 = 0;
		int count2 = enumerable.Count();
		foreach (SftpFile item in enumerable)
		{
			if (debug)
			{
				Console.WriteLine("File name: {0}", item.Name);
			}
		}
		foreach (SftpFile item2 in enumerable)
		{
			bool flag = item2.Name == "." || item2.Name == "..";
			Console.WriteLine(item2.Name);
			if (rrsExport.Count > 0 && string.Join(",", rrsExport).IndexOf(item2.Name.Split('.')[0]) < 0)
			{
				continue;
			}
			Console.WriteLine(item2.Name);
			if (flag)
			{
				count2--;
				continue;
			}
			count1++;
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				button35.Text = $"Export: {count1}/{count2}";
			});
			if (!item2.IsDirectory && !item2.IsSymbolicLink)
			{
				downfile(ftp, item2, folder);
			}
			else if (item2.IsSymbolicLink)
			{
				if (debug)
				{
					Console.WriteLine("Symbolic link ignored: {0}", item2.FullName);
				}
			}
			else if (item2.Name != "." && item2.Name != "..")
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(Path.Combine(folder, item2.Name));
				if (A_3)
				{
					exportRRSfile(ftp, item2.FullName, directoryInfo.FullName);
				}
			}
		}
	}

	private void downfile(SftpClient ftp, SftpFile file, string directory, bool showpercent = true)
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
		});
		using Stream output = File.OpenWrite(Path.Combine(directory, file.Name));
		SftpFileAttributes attributes = ftp.GetAttributes(file.FullName);
		rrsExFile = file.Name;
		rrsExSize = (int)attributes.Size;
		if (showpercent)
		{
			ftp.DownloadFile(file.FullName, output, exportPercent);
		}
		else
		{
			ftp.DownloadFile(file.FullName, output);
		}
	}

	private void exportPercent(ulong A_0)
	{
		double percent = (int)A_0 * 100 / rrsExSize;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = $"Exporting File: {rrsExFile} - {percent}%";
		});
	}

	private void importPercent(ulong A_0)
	{
		double percent = (int)A_0 * 100 / rrsExSize;
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = $"Import File: {rrsExFile} - {percent}%";
		});
	}

	private void importRRS(List<string> files)
	{
		string username = "root";
		string password = "alpine";
		string directory = "/private/var/mobile/Library/KidsAutoRRS";
		int count1 = 0;
		int count2 = files.Count;
		button36.Invoke((MethodInvoker)delegate
		{
			button36.Enabled = false;
		});
		using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
		{
			try
			{
				sftpClient.Connect();
				foreach (string file in files)
				{
					count1++;
					upfile(sftpClient, file, directory);
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						button36.Text = $"Import: {count1}/{count2}";
					});
				}
				sftpClient.Disconnect();
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Import RRS done!";
				});
			}
			catch (Exception ex)
			{
				if (debug)
				{
					Console.WriteLine("Import RRS::An exception has been caught " + ex.ToString());
				}
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Import RRS Error!";
				});
			}
		}
		button36.Invoke((MethodInvoker)delegate
		{
			button36.Enabled = true;
			button36.Text = "Import RRS";
		});
	}

	private void upfile(SftpClient ftp, string file, string directory, bool showpercent = true)
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
		});
		rrsExFile = Path.GetFileName(file);
		using FileStream fileStream = new FileStream(file, FileMode.Open);
		rrsExSize = (int)fileStream.Length;
		ftp.ChangeDirectory(directory);
		ftp.BufferSize = 4096u;
		if (showpercent)
		{
			ftp.UploadFile(fileStream, Path.GetFileName(file), importPercent);
		}
		else
		{
			ftp.UploadFile(fileStream, Path.GetFileName(file));
		}
		fileStream.Close();
	}

	private void button36_Click(object sender, EventArgs e)
	{
		List<string> files = new List<string>();
		using (OpenFileDialog openFileDialog = new OpenFileDialog())
		{
			openFileDialog.Multiselect = true;
			openFileDialog.Filter = "RRS file | *.plist";
			openFileDialog.ShowDialog();
			string[] fileNames = openFileDialog.FileNames;
			foreach (string text in fileNames)
			{
				if (File.Exists(text) && File.Exists(text.Replace(".plist", ".tgz")))
				{
					files.Add(text);
					files.Add(text.Replace(".plist", ".tgz"));
				}
			}
		}
		new Thread((ThreadStart)delegate
		{
			importRRS(files);
		}).Start();
	}

	private void combMinVer_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			double num = double.Parse(combMinVer.Text.ToString());
			double num2 = double.Parse(combMaxVer.Text.ToString());
			if (num > num2)
			{
				combMaxVer.Text = combMinVer.Text;
			}
		}
		catch
		{
			combMaxVer.SelectedIndex = combMaxVer.Items.Count - 1;
		}
		saveDeviceSetting();
	}

	private void listViewAppFolders_DoubleClick_1(object sender, EventArgs e)
	{
		textBox10.Text = textBox10.Text + listViewAppFolders.SelectedItems[0].Text + "/";
		btnGetSubFolder_Click(null, null);
	}

	private void timer2_Tick(object sender, EventArgs e)
	{
		if (combProxytool.Text == "Microleaves")
		{
			getCountryPortMicro();
		}
	}

	private void c_fakescreen_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void btQuickConnect_Click(object sender, EventArgs e)
	{
		if (!(comboTextFile.Text == "iplist.txt"))
		{
			return;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(Application.ExecutablePath);
		Process[] processesByName = Process.GetProcessesByName(fileNameWithoutExtension);
		List<string> listdeviceconnected = new List<string>();
		Process[] array = processesByName;
		for (int i = 0; i < array.Length; i++)
		{
			string mainWindowTitle = array[i].MainWindowTitle;
			if (mainWindowTitle != "")
			{
				listdeviceconnected.Add(mainWindowTitle.Split(new string[1] { "|" }, StringSplitOptions.None)[0]);
			}
		}
		List<string> listipdevice = txtFileContent.Lines.ToList();
		listipdevice = listipdevice.Where((string s) => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
		new Thread((ThreadStart)delegate
		{
			foreach (string item in listipdevice)
			{
				if (!string.IsNullOrEmpty(item))
				{
					string[] array2 = item.Split(new string[1] { "." }, StringSplitOptions.None);
					if (array2.Length == 4 && string.Join(",", listdeviceconnected).IndexOf(array2[3].Split(':')[0]) < 0 && NetworkHelper.validateIP(item.Split(':')[0]))
					{
						Process process = new Process();
						process.StartInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "\\" + Path.GetFileName(Application.ExecutablePath);
						process.StartInfo.WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory;
						process.StartInfo.Arguments = item.Trim();
						process.Start();
						Thread.Sleep(500);
					}
				}
				Thread.Sleep(1000);
			}
		}).Start();
	}

	private void button38_Click(object sender, EventArgs e)
	{
		Contact.SelectedIndex = 8;
		comboTextFile.Text = "iplist.txt";
	}

	private void checkBox1_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void checkBox3_CheckedChanged_1(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void button39_Click(object sender, EventArgs e)
	{
		appDetail appDetail2 = listDataAppWipe.SelectedItem as appDetail;
		listLeadWipeApps.Items.Add(appDetail2.appName + "|" + appDetail2.appID);
		string path = "C:\\AutoleadManager\\LeadWipeApps.txt";
		List<string> list = new List<string>();
		foreach (object item in listLeadWipeApps.Items)
		{
			list.Add(item.ToString());
		}
		File.WriteAllLines(path, list.ToArray());
	}

	private void button40_Click(object sender, EventArgs e)
	{
		listLeadWipeApps.Items.RemoveAt(listLeadWipeApps.SelectedIndex);
		string path = "C:\\AutoleadManager\\LeadWipeApps.txt";
		List<string> list = new List<string>();
		foreach (object item in listLeadWipeApps.Items)
		{
			list.Add(item.ToString());
		}
		File.WriteAllLines(path, list.ToArray());
	}

	private void button41_Click_1(object sender, EventArgs e)
	{
		appDetail appDetail2 = listDataAppWipe.SelectedItem as appDetail;
		listRRSWipeApps.Items.Add(appDetail2.appName + "|" + appDetail2.appID);
		string path = "C:\\AutoleadManager\\RRSWipeApps.txt";
		List<string> list = new List<string>();
		foreach (object item in listRRSWipeApps.Items)
		{
			list.Add(item.ToString());
		}
		File.WriteAllLines(path, list.ToArray());
	}

	private void button42_Click(object sender, EventArgs e)
	{
		listRRSWipeApps.Items.RemoveAt(listRRSWipeApps.SelectedIndex);
		string path = "C:\\AutoleadManager\\RRSWipeApps.txt";
		List<string> list = new List<string>();
		foreach (object item in listRRSWipeApps.Items)
		{
			list.Add(item.ToString());
		}
		File.WriteAllLines(path, list.ToArray());
	}

	private void button43_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			string path = "C:\\AutoleadManager\\LeadWipeApps.txt";
			if (File.Exists(path))
			{
				List<string> list = new List<string>();
				List<string> list2 = File.ReadAllLines(path).ToList();
				foreach (string line in list2)
				{
					try
					{
						if (AppList.FindAll((appDetail s) => s.appID == line.Split('|')[1]).Count > 0)
						{
							list.Add(line.Split('|')[1]);
						}
					}
					catch
					{
					}
				}
				wipeAppData(list);
			}
		}).Start();
	}

	private void button44_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			string path = "C:\\AutoleadManager\\RRSWipeApps.txt";
			if (File.Exists(path))
			{
				List<string> list = new List<string>();
				List<string> list2 = File.ReadAllLines(path).ToList();
				foreach (string line in list2)
				{
					try
					{
						if (AppList.FindAll((appDetail s) => s.appID == line.Split('|')[1]).Count > 0)
						{
							list.Add(line.Split('|')[1]);
						}
					}
					catch
					{
					}
				}
				wipeAppData(list);
			}
		}).Start();
	}

	private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			double num = double.Parse(combMinVer.Text.ToString());
			double num2 = double.Parse(combMaxVer.Text.ToString());
			if (num > num2)
			{
				combMaxVer.Text = combMinVer.Text;
			}
		}
		catch
		{
			combMaxVer.SelectedIndex = combMaxVer.Items.Count - 1;
		}
		saveDeviceSetting();
	}

	private void oldRRS_CheckedChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void numLimitRRS_ValueChanged(object sender, EventArgs e)
	{
		string path = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\numLimitRRS.dat";
		File.WriteAllText(path, numLimitRRS.Value.ToString());
		string s = DateTime.Now.ToString("dd/MM/yyyy 00:00:00");
		DateTime dateTime = DateTime.ParseExact(s, "dd/MM/yyyy hh:mm:ss", CultureInfo.InvariantCulture).AddDays(-1 * (int)numLimitRRS.Value);
		lbDayLimit.Text = "Last: " + dateTime.ToString("dd/MM/yyyy HH:mm:ss");
	}

	private void numOldRRSDay_ValueChanged(object sender, EventArgs e)
	{
		string path = "C:\\" + "AutoleadManager\\" + "GlobalSetting\\numOldRRSDay.dat";
		File.WriteAllText(path, numOldRRSDay.Value.ToString());
		string s = DateTime.Now.ToString("dd/MM/yyyy 00:00:00");
		DateTime dateTime = DateTime.ParseExact(s, "dd/MM/yyyy hh:mm:ss", CultureInfo.InvariantCulture).AddDays(-1 * (int)numOldRRSDay.Value);
		lbDayOld.Text = "Old: " + dateTime.ToString("dd/MM/yyyy HH:mm:ss");
	}

	private void cbAutoFixMouse_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void numRRSLoop_ValueChanged(object sender, EventArgs e)
	{
		saveRRSSetting();
	}

	private void numScriptPerDay_ValueChanged(object sender, EventArgs e)
	{
		textBoxScript.Enabled = false;
		int num = (int)numScriptPerDay.Value;
		if (num > 0)
		{
			int num2 = 1;
			int num3 = 1;
			string text = "";
			for (int i = 0; i < listViewScript.Items.Count; i++)
			{
				text = text + listViewScript.Items[i].Text.Split('|')[0].Trim() + " | Day " + num2 + "-" + num3 + "\r\n";
				num3++;
				if (num3 > num)
				{
					num2++;
					num3 = 1;
				}
			}
			textBoxScript.Text = text;
		}
		else
		{
			textBoxScript.Text = "";
		}
		saveRRSSetting();
	}

	private void button46_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Txt files (*.txt)|*.txt";
		openFileDialog.FilterIndex = 0;
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		try
		{
			string fileName = openFileDialog.FileName;
			string value = File.ReadAllText(fileName);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Importing...";
			});
			string autoleadver = "";
			l_autover.Invoke((MethodInvoker)delegate
			{
				autoleadver = l_autover.Text;
			});
			try
			{
				if (autoleadver.IndexOf("HpLead:3") >= 0)
				{
					listDeviceGeneral = JsonConvert.DeserializeObject<List<DeviceGeneral>>(value);
					label130.Invoke((MethodInvoker)delegate
					{
						label130.Text = "Count: " + listDeviceGeneral.Count;
					});
					string contents = JsonConvert.SerializeObject(listDeviceGeneral);
					string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa2.dat";
					File.WriteAllText(path, contents);
				}
				else
				{
					List<IDFABackup> list = JsonConvert.DeserializeObject<List<IDFABackup>>(value);
					listOldDevice = new List<OldDevice>();
					foreach (IDFABackup item in list)
					{
						OldDevice oldDevice = new OldDevice();
						oldDevice.build2 = item.BuildVersion;
						oldDevice.build_version = item.BuildVersion;
						oldDevice.carrier = "";
						oldDevice.country = item.CountryName;
						oldDevice.idfa = item.IDFA;
						oldDevice.mac = randomMacAddress();
						oldDevice.blu = increMAC(oldDevice.mac);
						oldDevice.model = item.DeviceModel;
						oldDevice.name = item.DeviceName;
						oldDevice.safari = item.Safari;
						oldDevice.screen_size = "0|0|0";
						oldDevice.type = item.DeviceType;
						oldDevice.vendorid = item.VendorID;
						oldDevice.version = item.OSVersion;
						oldDevice.webkit = item.Webkit;
						listOldDevice.Add(oldDevice);
					}
					label130.Invoke((MethodInvoker)delegate
					{
						label130.Text = "Count: " + listOldDevice.Count;
					});
					string contents2 = JsonConvert.SerializeObject(listOldDevice);
					string path2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\idfa.dat";
					File.WriteAllText(path2, contents2);
				}
			}
			catch
			{
			}
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Done";
			});
		}
		catch
		{
		}
	}

	private void button55_Click(object sender, EventArgs e)
	{
		string autoleadver = l_autover.Text;
		if (listOldDevice.Count <= 0 && listDeviceGeneral.Count <= 0)
		{
			return;
		}
		new Thread((ThreadStart)delegate
		{
			cmd.sendtext("{HOME}");
			cmd.close("all");
			if (autoleadver.IndexOf("HpLead:3") >= 0)
			{
				randominfo9();
			}
			else
			{
				randominfo8idfa();
			}
			cmd.wipe("com.apple.mobilesafari");
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Finished";
			});
		}).Start();
	}

	private void safariX3_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void safariY3_ValueChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void cbAutoDelProxy_CheckedChanged(object sender, EventArgs e)
	{
		saveProxySetting();
	}

	private void txtHttpsProxy_TextChanged(object sender, EventArgs e)
	{
		saveProxies();
	}

	private void saveProxies()
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesSock.dat";
			string proxies = "";
			txtSockProxy.Invoke((MethodInvoker)delegate
			{
				proxies = txtSockProxy.Text;
			});
			File.WriteAllText(path, proxies);
			string path2 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesSock2.dat";
			string proxies2 = "";
			txtSockProxy.Invoke((MethodInvoker)delegate
			{
				proxies2 = txtSockProxy2.Text;
			});
			File.WriteAllText(path2, proxies2);
			string path3 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesTinsoft.dat";
			string proxies3 = "";
			tbAPIKeyTinsoft.Invoke((MethodInvoker)delegate
			{
				proxies3 = tbAPIKeyTinsoft.Text;
			});
			File.WriteAllText(path3, proxies3);
			string path4 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\bypassDomains.dat";
			string proxies4 = "";
			tbAPIKeyTinsoft.Invoke((MethodInvoker)delegate
			{
				proxies4 = txtByassDomain.Text;
			});
			File.WriteAllText(path4, proxies4);
			string path5 = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\proxiesScript.dat";
			string contents = "";
			txtScriptProxy.Invoke((MethodInvoker)delegate
			{
				proxies = txtScriptProxy.Text;
			});
			File.WriteAllText(path5, contents);
		}
	}

	private void txtSockProxy_TextChanged(object sender, EventArgs e)
	{
		saveProxies();
	}

	private void checkSaveDevice_CheckedChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void cbAdvancedMicro_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void threadmicroadvanced()
	{
		int num = passnewtime;
		int num2 = backuptime;
		int num3 = runtime;
		btnStart_Click(null, null);
		DateTime now = DateTime.Now;
		cmdResult.frontAppByID = "";
		cmd.getfront();
		while (true)
		{
			Thread.Sleep(5000);
			if (cmdResult.frontAppByID != "" && cmdResult.frontAppByID != "com.apple.mobilesafari")
			{
				break;
			}
			if ((DateTime.Now - now).TotalSeconds > 20.0)
			{
				if (cmdResult.frontAppByID == "")
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Get front app timeout";
					});
				}
				if (cmdResult.frontAppByID != "")
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Skip safari detected";
					});
				}
				break;
			}
			cmd.getfront();
		}
		if (!string.IsNullOrEmpty(cmdResult.frontAppByID) && cmdResult.frontAppByID != "com.apple.mobilesafari" && cmdResult.frontAppByID != "com.apple.AppStore")
		{
			tryToBackup(cmdResult.frontAppByID);
			num2++;
			num3++;
		}
		Reset_Click(null, null);
		btnStart_Click(null, null);
		passnewtime = num;
		backuptime = num2;
		runtime = num3;
		updateRunBackupLabel();
	}

	private void numAddminMicro_ValueChanged(object sender, EventArgs e)
	{
		saveProxySetting();
	}

	private void numAddminMicro2_ValueChanged(object sender, EventArgs e)
	{
		saveProxySetting();
	}

	private void label26_Click(object sender, EventArgs e)
	{
		try
		{
			int index = listViewRRS.Items.IndexOf(listViewRRS.SelectedItems[0]);
			string name = listViewRRS.Items[index].SubItems[7].Text;
			DateTime now = DateTime.Now;
			backup backup2 = listbackup.FirstOrDefault((backup s) => s.filename == name);
			backup2.comment = "a";
			cmd.savecomment(backup2.filename.Replace(".plist", ""), "a[]" + backup2.country + "[]" + backup2.timemod.ToString("MM/dd/yyyy HH:mm:ss"));
			listViewRRS.Items[index].SubItems[5].Text = "a";
			listViewRRS.Items[index].SubItems[2].Text = now.ToString("MM/dd/yyyy HH:mm:ss");
		}
		catch
		{
			MessageBox.Show("Lỗi save comment");
		}
	}

	private void button56_Click(object sender, EventArgs e)
	{
		int index = listViewRRS.Items.IndexOf(listViewRRS.SelectedItems[0]);
		string name = listViewRRS.Items[index].SubItems[7].Text;
		if (listViewRRS.Items[index].BackColor == Color.Yellow)
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Đợi qua lượt rrs";
			});
			DateTime now = DateTime.Now;
			backup backup2 = listbackup.FirstOrDefault((backup s) => s.filename == name);
			backup2.comment = "del";
			cmd.savecomment(backup2.filename.Replace(".plist", ""), "del[]" + backup2.country + "[]" + backup2.timemod.ToString("MM/dd/yyyy HH:mm:ss"));
			listViewRRS.Items[index].SubItems[5].Text = "del";
		}
		else
		{
			if (!(name == lbRRSFile.Text))
			{
				return;
			}
			DialogResult dialogResult = MessageBox.Show("Xóa " + lbRRSFile.Text, "Del RRS", MessageBoxButtons.YesNo);
			if (dialogResult == DialogResult.Yes)
			{
				cmd.deletebackup(name);
				listbackup.RemoveAll((backup x) => x.filename == listViewRRS.Items[index].SubItems[7].Text);
				listViewRRS.Items.Remove(listViewRRS.Items[index]);
			}
		}
	}

	private void txtScriptURL1_TextChanged(object sender, EventArgs e)
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL1.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			File.WriteAllText(path, txtScriptURL1.Text);
		}
	}

	private void txtScriptURL2_TextChanged(object sender, EventArgs e)
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptURL2.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			File.WriteAllText(path, txtScriptURL2.Text);
		}
	}

	private void txtScriptAppstore_Leave(object sender, EventArgs e)
	{
		if (DeviceInfo.SerialNumber != null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber + "\\scriptAppstore.txt";
			if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber))
			{
				Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + DeviceInfo.SerialNumber);
			}
			File.WriteAllText(path, txtScriptAppstore.Text);
		}
	}

	private void button65_Click_1(object sender, EventArgs e)
	{
		btnAutoSelectRRS_Click(null, null);
	}

	private void label70_Click(object sender, EventArgs e)
	{
		Process.Start("C:\\AutoleadManager\\OldDevice");
	}

	private void checkBox1_CheckedChanged_2(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private string generationUDID(string serial, string ecid, string wifiMac, string bluetoothMac)
	{
		return hashS(serial + Convert.ToInt64(ecid, 16) + wifiMac.ToLower() + bluetoothMac.ToLower());
	}

	private string randomSerial(string letter4)
	{
		List<string> list = new List<string>
		{
			"C34", "C35", "C36", "C37", "C38", "C39", "C6K", "C76", "C77", "C78",
			"C79", "C7J", "C7K", "C8Q", "DNP", "DNQ", "DNR", "DNT", "DNV", "DQG",
			"DX3", "DX4", "DX5", "DX6", "DX7", "DX9", "F17", "F18", "F19", "F2L",
			"F2M", "F2N", "F2Q", "F4G", "F4H", "F4J", "F4K", "F4L", "F4R", "F6W",
			"F71", "F72", "F73", "F74", "F75", "F76", "F77", "F78", "F79", "F93",
			"F94", "F95", "F96", "F97", "FCC", "FCH", "FDD", "FDM", "FDN", "FDP",
			"FFM", "FFN", "FFP", "FFQ", "FFR", "FK1", "FK2", "FK3", "FK4", "FK5",
			"FK6", "FK7", "FK8", "FKR", "FNM", "FNN", "FP4", "FP5", "FP6", "FP7",
			"FP8", "FRD", "FRG", "FVM", "FY1", "GC2", "GC3"
		};
		List<string> list2 = new List<string>
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "C",
			"D", "F", "G", "H", "J", "K", "L", "M", "N", "P",
			"Q", "R", "T", "V", "W", "X", "Y"
		};
		Random random = new Random();
		string text = list[random.Next(0, list.Count)] + letter4;
		for (int i = 0; i < 8; i++)
		{
			text += list2[random.Next(0, list2.Count)];
		}
		return text;
	}

	private string randomECID()
	{
		Random random = new Random();
		int num = random.Next(12, 21);
		string text = "";
		for (int i = 0; i < 64; i++)
		{
			text = ((i >= num) ? (text + random.Next(0, 2)) : (text + 0));
		}
		return BinaryStringToHexString(text);
	}

	public string BinaryStringToHexString(string binary)
	{
		if (string.IsNullOrEmpty(binary))
		{
			return binary;
		}
		StringBuilder stringBuilder = new StringBuilder(binary.Length / 8 + 1);
		if (binary.Length % 8 != 0)
		{
			binary = binary.PadLeft((binary.Length / 8 + 1) * 8, '0');
		}
		for (int i = 0; i < binary.Length; i += 8)
		{
			string value = binary.Substring(i, 8);
			stringBuilder.AppendFormat("{0:X2}", Convert.ToByte(value, 2));
		}
		return stringBuilder.ToString();
	}

	private string increMAC(string mac)
	{
		List<string> list = mac.Split(':').ToList();
		int num = int.Parse(list[list.Count - 2] + list[list.Count - 1], NumberStyles.HexNumber);
		string text = (num + 1).ToString("x");
		list[list.Count - 2] = text.Substring(0, 2);
		list[list.Count - 1] = text.Substring(2, 2);
		return string.Join(":", list);
	}

	private string randomMacAddressBSSID()
	{
		Random random = new Random();
		byte[] array = new byte[6];
		random.NextBytes(array);
		array[0] = 2;
		string text = string.Concat(array.Select((byte x) => string.Format("{0}:", x.ToString("x2"))).ToArray());
		return text.TrimEnd(':');
	}

	private string randomMacAddress()
	{
		Random random = new Random();
		byte[] array = new byte[6];
		random.NextBytes(array);
		array[0] = 2;
		string text = string.Concat(array.Select((byte x) => string.Format("{0}:", x.ToString("x2"))).ToArray());
		return text.TrimEnd(':');
	}

	private string RandomWifiName(int length)
	{
		List<string> list = new List<string> { "TP-Link_", "Linksys_", "TP-Link ", "Linksys" };
		Random random = new Random();
		return list[random.Next(0, list.Count)] + new string((from s in Enumerable.Repeat("ABCDEF0123456789", length)
			select s[random.Next(s.Length)]).ToArray());
	}

	private string idfaGen()
	{
		string text = "A,B,C,D,E,F,0,1,2,3,4,5,6,7,8,9";
		string[] array = text.Split(',');
		Random random = new Random();
		string text2 = "";
		for (int i = 0; i < 8; i++)
		{
			text2 += array[random.Next(array.Length)];
		}
		text2 += "-";
		for (int j = 0; j < 4; j++)
		{
			text2 += array[random.Next(array.Length)];
		}
		text2 += "-4";
		for (int k = 0; k < 3; k++)
		{
			text2 += array[random.Next(array.Length)];
		}
		text2 += "-";
		for (int l = 0; l < 4; l++)
		{
			text2 += array[random.Next(array.Length)];
		}
		text2 += "-";
		for (int m = 0; m < 12; m++)
		{
			text2 += array[random.Next(array.Length)];
		}
		return text2;
	}

	private string randomIP()
	{
		byte[] array = new byte[4];
		new Random().NextBytes(array);
		IPAddress iPAddress = new IPAddress(array);
		return iPAddress.ToString();
	}

	private string radomIpv6()
	{
		byte[] array = new byte[16];
		new Random().NextBytes(array);
		IPAddress iPAddress = new IPAddress(array);
		return iPAddress.ToString();
	}

	private string randomDeviceToken()
	{
		string text = "A,B,C,D,E,F,0,1,2,3,4,5,6,7,8,9";
		string[] array = text.Split(',');
		Random random = new Random();
		string text2 = "";
		for (int i = 0; i < 16; i++)
		{
			text2 += array[random.Next(array.Length)];
		}
		return text2;
	}

	private string randomMLBSN()
	{
		string text = "A,B,C,D,E,F,G,H,I,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,0,1,2,3,4,5,6,7,8,9";
		string[] array = text.Split(',');
		Random random = new Random();
		string text2 = "";
		for (int i = 0; i < 17; i++)
		{
			text2 += array[random.Next(array.Length)];
		}
		return text2;
	}

	private string genICCID()
	{
		string text = "0,1,2,3,4,5,6,7,8,9";
		string[] array = text.Split(',');
		Random random = new Random();
		string text2 = "8901410327042160";
		for (int i = 0; i < 4; i++)
		{
			text2 += array[random.Next(array.Length)];
		}
		return text2;
	}

	private string genIMSI()
	{
		string text = "3104101,3131100,3131301,3102600,3102605,3102605,3102401,3101200,2040400,3101508,3115800,2040438,3160101,3113700,2040438,3134500,3102600,3114801,3104500,3114800,2040400,3115801,3160100,3160101,4401020,4402081,4405081,3104101,4405181,4405130,4411030,4400130,4402081,3027204,3027203,3026103,3026104,3022200,3032200,3023703,3023704,3027800,3024901,3025001,3026601,2342091,2342073,2341590,2343343,2343320,2343091,2341091,2341022,2342044";
		string[] array = text.Split(',');
		Random random = new Random();
		return array[random.Next(array.Length)];
	}

	private string genMEID()
	{
		string text = "A,B,C,D,E,F,0,1,2,3,4,5,6,7,8,9";
		string[] array = text.Split(',');
		Random random = new Random();
		string text2 = "";
		for (int i = 0; i < 14; i++)
		{
			text2 += array[random.Next(array.Length)];
		}
		return text2;
	}

	private string genIMEI()
	{
		string text = "0,1,2,3,4,5,6,7,8,9";
		string[] array = text.Split(',');
		Random random = new Random();
		string text2 = "";
		for (int i = 0; i < 15; i++)
		{
			text2 += array[random.Next(array.Length)];
		}
		return text2;
	}

	private void installTweak()
	{
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Install Tweak";
		});
		string text = Path.GetTempPath() + "\\file.zip";
		string text2 = Path.GetTempPath() + "\\filedeb";
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		string pass = "";
		using (WebClient webClient = new WebClient())
		{
			webClient.DownloadFile(serverhost1 + "pro/tweak", text);
			pass = webClient.DownloadString(serverhost1 + "pro/install");
		}
		unzip(text, pass, text2);
		DirectoryInfo directoryInfo = new DirectoryInfo(text2);
		string username = "root";
		string password = "alpine";
		string directory = "/Library/MobileSubstrate/DynamicLibraries";
		using (SftpClient sftpClient = new SftpClient(DeviceIpControl.Text, username, password))
		{
			try
			{
				sftpClient.Connect();
				FileInfo[] files = directoryInfo.GetFiles("*.*");
				foreach (FileInfo fileInfo in files)
				{
					fileInfo.MoveTo(fileInfo.FullName.Replace("tw", "device_info"));
					upfile(sftpClient, fileInfo.FullName, directory, showpercent: false);
					File.Delete(fileInfo.FullName);
				}
				sftpClient.Disconnect();
			}
			catch (Exception ex)
			{
				MessageBox.Show("An exception has been caught " + ex.ToString());
			}
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Install done";
		});
	}

	private void unzip(string path, string pass, string extract)
	{
		try
		{
			using ZipFile zipFile = new ZipFile(path);
			zipFile.Password = pass;
			zipFile.ExtractAll(extract);
		}
		catch
		{
		}
		File.Delete(path);
	}

	private void comboBox1_TextChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void installDeb()
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("Serial", DeviceInfo.SerialNumber);
		string text = serverhost1 + "installtwco.php";
		if (debug)
		{
			Console.WriteLine(text);
		}
		byte[] bytes;
		using (WebClient webClient = new WebClient())
		{
			webClient.Headers.Add("user-agent", privatekey9);
			bytes = webClient.UploadValues(text, nameValueCollection);
		}
		string encryptedBase = Encoding.UTF8.GetString(bytes);
		Decryptor decryptor = new Decryptor();
		encryptedBase = decryptor.Decrypt(encryptedBase, privatekey9);
		List<string> list = new List<string>();
		list.Add(encryptedBase);
		string deviceip = "";
		DeviceIpControl.Invoke((MethodInvoker)delegate
		{
			deviceip = DeviceIpControl.Text;
		});
		emptyDir("files");
		clean();
		getOptions();
		session = getSession(deviceip, "root", "alpine", 22);
		getJailbreakSpecificOptions(session);
		foreach (string item in list)
		{
			clean();
			if (item.Contains(".deb") && rc)
			{
				string text2 = Path.GetTempPath() + "\\file.deb";
				using (WebClient webClient2 = new WebClient())
				{
					webClient2.DownloadFile(item, text2);
				}
				if (!File.Exists(text2))
				{
					return;
				}
				string text3 = CalculateMD5Hash(text2) + ".deb";
				if (!session.FileExists("/tweakinstaller"))
				{
					session.CreateDirectory("/tweakinstaller");
				}
				session.PutFiles(text2, "/tweakinstaller/" + text3);
				CommandExecutionResult commandExecutionResult = session.ExecuteCommand("dpkg -i /tweakinstaller/" + text3);
				session.RemoveFiles("/tweakinstaller/" + text3);
				if (commandExecutionResult.IsSuccess)
				{
					log("Installed tweak");
				}
				else
				{
					log(commandExecutionResult.ErrorOutput);
				}
			}
		}
		if (convert)
		{
			convertTweaks();
		}
		getFiles();
		installFiles(session);
		MessageBox.Show("Install done");
	}

	public void convertTweaks()
	{
		log("Converting to electra tweak format");
		createDirIfDoesntExist("files\\bootstrap");
		createDirIfDoesntExist("files\\bootstrap\\Library");
		if (Directory.Exists("files\\Library\\MobileSubstrate\\"))
		{
			if (verbose)
			{
				log("Found MobileSubstrate");
			}
			createDirIfDoesntExist("files\\usr\\lib\\SBInject");
			string[] files = Directory.GetFiles("files\\Library\\MobileSubstrate\\DynamicLibraries\\");
			foreach (string text in files)
			{
				if (verbose)
				{
					log("Moving Substrate file " + text + " to SBInject");
				}
				File.Move(text, "files\\usr\\lib\\SBInject\\" + new FileInfo(text).Name);
			}
			string[] directories = Directory.GetDirectories("files\\Library\\MobileSubstrate\\DynamicLibraries\\");
			foreach (string text2 in directories)
			{
				if (verbose)
				{
					log("Moving Substrate dir " + text2 + " to SBInject");
				}
				Directory.Move(text2, "files\\usr\\lib\\SBInject\\" + new DirectoryInfo(text2).Name);
			}
			Directory.Delete("files\\Library\\MobileSubstrate", recursive: true);
			if (verbose)
			{
				log("Deleted MobileSubstrate folder");
			}
		}
		moveDirIfPresent("files\\Library\\Themes\\", "files\\bootstrap\\Library\\Themes\\");
		moveDirIfPresent("files\\Library\\LaunchDaemons\\", "files\\bootstrap\\Library\\LaunchDaemons\\");
		moveDirIfPresent("files\\Library\\PreferenceBundles\\", "files\\bootstrap\\Library\\PreferenceBundles\\");
		moveDirIfPresent("files\\Library\\PreferenceLoader\\", "files\\bootstrap\\Library\\PreferenceLoader\\");
	}

	public void moveDirIfPresent(string source, string dest, string parent = null, bool verbose = false)
	{
		if (!Directory.Exists(source))
		{
			return;
		}
		if (verbose)
		{
			log("Found " + source);
		}
		if (parent != null)
		{
			createDirIfDoesntExist(parent);
			if (verbose)
			{
				log("Created " + parent);
			}
		}
		FileSystem.MoveDirectory(source, dest, overwrite: true);
		if (verbose)
		{
			log("Moved " + source + " to " + dest);
		}
	}

	public void getFiles()
	{
		if (verbose)
		{
			log("Getting all files");
		}
		crawler = new Crawler(Environment.CurrentDirectory + "\\files");
		crawler.Remove("DS_STORE");
	}

	public string CalculateMD5Hash(string input)
	{
		MD5 mD = MD5.Create();
		byte[] bytes = Encoding.ASCII.GetBytes(input);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("X2"));
		}
		return stringBuilder.ToString();
	}

	public void getJailbreakSpecificOptions(WinSCP.Session session)
	{
		if (session.FileExists("/usr/lib/SBInject") && !session.FileExists("/electra"))
		{
			if (verbose)
			{
				log("You're running Electa (non RC build). I'll convert tweaks to that format & add entitlements to applications");
			}
			convert = true;
			if (!session.FileExists("/bootstrap/Library/Themes"))
			{
				session.CreateDirectory("/bootstrap/Library/Themes");
				session.ExecuteCommand("touch /bootstrap/Library/Themes/dont-delete");
				log("Themes folder missing. Touching /bootstrap/Library/Themes/dont-delete to prevent this in future");
			}
			jtool = true;
		}
		if (session.FileExists("/usr/bin/dpkg"))
		{
			if (!session.FileExists("/var/lib/dpkg/updates"))
			{
				session.CreateDirectory("/var/lib/dpkg/updates");
				log("Fixed dpkg");
			}
			dont_del_empty_dirs = true;
			rc = true;
		}
		if (session.FileExists("/jb/"))
		{
			if (verbose)
			{
				log("You're running LibreiOS. I'll add entitlements to applications");
			}
			jtool = true;
		}
	}

	public WinSCP.Session getSession(string ip, string user, string password, int port)
	{
		SessionOptions sessionOptions = new SessionOptions
		{
			Protocol = Protocol.Sftp,
			HostName = ip,
			UserName = user,
			Password = password,
			PortNumber = port,
			GiveUpSecurityAndAcceptAnySshHostKey = true
		};
		WinSCP.Session session = new WinSCP.Session();
		try
		{
			session.Open(sessionOptions);
		}
		catch (SessionRemoteException ex)
		{
			if (ex.ToString().Contains("refused"))
			{
				MessageBox.Show("Error: SSH Connection Refused\nAre you jailbroken?\nHave you entered your devices IP and port correctly?");
			}
			else if (ex.ToString().Contains("Access denied"))
			{
				MessageBox.Show("Error: SSH Connection Refused due to incorrect credentials. Are you sure you typed your password correctly?");
			}
			else
			{
				if (!ex.ToString().Contains("Cannot initialize SFTP protocol"))
				{
					Clipboard.SetText(ex.ToString());
					MessageBox.Show("Unknown Error. Please use the big red bug report link and include some form of crash report. Error report copying to clipboard.");
					throw ex;
				}
				MessageBox.Show("Error: SFTP not available. Make sure you have sftp installed by default. For Yalu or Meridian, please install \"SCP and SFTP for dropbear\" by coolstar. For LibreIOS, make sure SFTP is moved to /usr/bin/.");
			}
			Environment.Exit(0);
		}
		return session;
	}

	public void getOptions()
	{
		skip = (File.Exists("skip.list") ? File.ReadAllLines("skip.list").ToList() : new List<string>());
	}

	private void log(string text)
	{
		if (debug)
		{
			Console.WriteLine(text);
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = text;
		});
	}

	public string convert_path(string i, bool unix = false)
	{
		if (!unix)
		{
			return i.Replace("\\", "/");
		}
		return i.Replace("\\", "/").Replace(" ", "\\ ").Replace("(", "\\(")
			.Replace(")", "\\)")
			.Replace("'", "\\'")
			.Replace("@", "\\@");
	}

	public void createDirIfDoesntExist(string path, bool verbose = false)
	{
		if (!Directory.Exists(path))
		{
			if (verbose)
			{
				log("Creating directory " + path);
			}
			Directory.CreateDirectory(path);
			if (verbose)
			{
				log("Created directory " + path);
			}
		}
		else if (verbose)
		{
			log("No need to create " + path + " as it already exists");
		}
	}

	public void deleteIfExists(string path, bool verbose = false)
	{
		if (verbose)
		{
			log("Searching for " + path);
		}
		if (File.Exists(path))
		{
			if (verbose)
			{
				log("Deleting " + path);
			}
			File.Delete(path);
			if (verbose)
			{
				log("Deleted " + path);
			}
		}
	}

	public void emptyDir(string path, bool verbose = false)
	{
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
			if (verbose)
			{
				log("Deleted " + path);
			}
		}
		Directory.CreateDirectory(path);
		if (verbose)
		{
			log("Created directory " + path);
		}
	}

	public void clean()
	{
		deleteIfExists("JMWCrypto.dll");
		emptyDir("temp");
		deleteIfExists("data.tar");
		deleteIfExists("control.tar");
		deleteIfExists("control");
		deleteIfExists("postinst");
		deleteIfExists("prerm");
		deleteIfExists("postrm");
	}

	public void finish(WinSCP.Session session)
	{
		if (uicache)
		{
			log("Running uicache (may take up to 30 seconds)");
			session.ExecuteCommand("uicache");
		}
		log("Respringing...");
		session.ExecuteCommand("killall -9 SpringBoard");
		session.Close();
	}

	private void button30_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string installFile = cbFileInstall.Text;
		string path = "C:\\" + "AutoleadManager" + "\\cmd\\";
		int max_device = (int)numDeviceImport.Value;
		new Thread((ThreadStart)delegate
		{
			List<List<string>> list = new List<List<string>>();
			List<string> list2 = new List<string>();
			foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
			{
				if ((bool)item.Cells[0].Value)
				{
					list2.Add(item.Cells[1].Value.ToString());
					if (list2.Count >= max_device)
					{
						list.Add(list2);
						list2 = new List<string>();
					}
				}
			}
			list.Add(list2);
			foreach (List<string> item2 in list)
			{
				uploadToip(installFile, item2);
				foreach (string item3 in item2)
				{
					string path2 = path + item3;
					File.WriteAllText(path2, "installapp|" + installFile);
				}
			}
		}).Start();
	}

	private void button45_Click(object sender, EventArgs e)
	{
		listViewAppProtected.Items.Clear();
		cmd.getAllProtectData();
	}

	private void cbHideIDFA_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void tbAPIKeyTinsoft_TextChanged(object sender, EventArgs e)
	{
		saveProxies();
	}

	private void button57_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		btnExportOtherProxy();
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "setotherproxy");
			}
		}
	}

	private void button58_Click_1(object sender, EventArgs e)
	{
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if (NetworkHelper.validateIP(DeviceIpControl.Text))
			{
				string[] array = DeviceIpControl.Text.Split('.');
				if ((bool)item.Cells[0].Value)
				{
					ReloadDaemon(array[0] + "." + array[1] + "." + array[2] + "." + item.Cells[1].Value.ToString());
				}
			}
		}
	}

	private void button59_Click(object sender, EventArgs e)
	{
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if (NetworkHelper.validateIP(DeviceIpControl.Text))
			{
				string[] array = DeviceIpControl.Text.Split('.');
				if ((bool)item.Cells[0].Value)
				{
					Respring(array[0] + "." + array[1] + "." + array[2] + "." + item.Cells[1].Value.ToString());
				}
			}
		}
	}

	private string Terminal(string Host, string FunctionText, int Wait, string Action)
	{
		string host = "";
		string username = "root";
		string password = "alpine";
		string text = "";
		try
		{
			host = Host;
			ConnectionInfo connectionInfo = new ConnectionInfo(host, 22, username, new PasswordAuthenticationMethod(username, password));
			using SshClient sshClient = new SshClient(connectionInfo);
			try
			{
				DateTime now = DateTime.Now;
				sshClient.Connect();
				if ((DateTime.Now - now).TotalSeconds <= 9.0)
				{
					if (Action == "Install")
					{
						SshCommand sshCommand = sshClient.CreateCommand(FunctionText);
						text = sshCommand.Execute();
						Thread.Sleep(Wait);
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = "Install Deb on iDevice IP: " + host + " Success.";
						});
					}
					if (Action == "Unload" || Action == "Re-Load")
					{
						SshCommand sshCommand2 = sshClient.CreateCommand(FunctionText);
						text = sshCommand2.Execute();
						Thread.Sleep(Wait);
						lblStatusMsg.Invoke((MethodInvoker)delegate
						{
							lblStatusMsg.Text = ((Action == "Unload") ? ("Unload tool on iDevice IP: " + host + " Success.") : ("Re-Load tool on iDevice IP: " + host + " Success."));
						});
					}
					if (Action == "Send-Command")
					{
						SshCommand sshCommand3 = sshClient.CreateCommand(FunctionText);
						text = sshCommand3.Execute();
						Thread.Sleep(Wait);
					}
					if (Action == "Remove")
					{
						SshCommand sshCommand4 = sshClient.CreateCommand(FunctionText);
						string text2 = sshCommand4.Execute();
						Thread.Sleep(Wait);
						if (text2 == "")
						{
							MessageBox.Show("Có lỗi xảy ra khi Remove Tools trên Thiết bị: " + host + ", vui lòng Kiểm tra lại!!!", Application.ProductName, MessageBoxButtons.OK);
						}
						else
						{
							text = text2;
							lblStatusMsg.Invoke((MethodInvoker)delegate
							{
								lblStatusMsg.Text = "Remove Tool on iDevice IP: " + host + " Success.";
							});
						}
					}
					sshClient.Disconnect();
				}
			}
			catch
			{
				AutoClosingMessageBox.Show("Có lỗi xảy ra trên Thiết bị: " + host + ", vui lòng Kiểm tra lại!!!", Application.ProductName, 3000);
			}
		}
		catch
		{
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = "Lỗi khi thực thi lệnh trên Thiết bị: " + host + " !!!";
			});
			AutoClosingMessageBox.Show("Có lỗi xảy ra trên Thiết bị: " + host + ", vui lòng Kiểm tra lại!!!", Application.ProductName, 3000);
		}
		Console.WriteLine("Terminal Result: " + text);
		return text;
	}

	private void rdtouchx1y1touchx2y2touchx3y3ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		bool flag = btRecord.Text == "Stop Record";
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		string str = toolStripMenuItem.Text;
		new Thread((ThreadStart)delegate
		{
			if (flag && str != "")
			{
				txtScriptSupport.Invoke((MethodInvoker)delegate
				{
					txtScriptSupport.Text = txtScriptSupport.Text + str + "\r\n";
					txtScriptSupport.Focus();
					txtScriptSupport.SelectionStart = txtScriptSupport.Text.Length;
					txtScriptSupport.ScrollToCaret();
				});
			}
		}).Start();
	}

	private void rdsendabcsendxyzToolStripMenuItem_Click(object sender, EventArgs e)
	{
		bool flag = btRecord.Text == "Stop Record";
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		string str = toolStripMenuItem.Text;
		new Thread((ThreadStart)delegate
		{
			if (flag && str != "")
			{
				txtScriptSupport.Invoke((MethodInvoker)delegate
				{
					txtScriptSupport.Text = txtScriptSupport.Text + str + "\r\n";
					txtScriptSupport.Focus();
					txtScriptSupport.SelectionStart = txtScriptSupport.Text.Length;
					txtScriptSupport.ScrollToCaret();
				});
			}
		}).Start();
	}

	private void c_fake4g_CheckedChanged(object sender, EventArgs e)
	{
		saveDeviceSetting();
	}

	private void button30_Click_2(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = "C:\\" + "AutoleadManager" + "\\cmd\\";
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if ((bool)item.Cells[0].Value)
			{
				string path = text + item.Cells[1].Value;
				File.WriteAllText(path, "updatelistapps");
			}
		}
	}

	private void button61_Click(object sender, EventArgs e)
	{
		saveProxies();
	}

	private void wipecombo_SelectedIndexChanged(object sender, EventArgs e)
	{
		appDetail appDetail2 = wipecombo.SelectedItem as appDetail;
		txtGetData.Text = appDetail2.appName + " - " + appDetail2.appID;
	}

	private bool checkInstallFile(string appID)
	{
		string host = DeviceIpControl.Text;
		string functionText = "ls /var/mobile/Media/Applications/";
		string action = "Send-Command";
		string input = Terminal(host, functionText, 1000, action);
		string[] array = Regex.Split(input, "\r\n|\r|\n");
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.IndexOf(appID) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private void btExportInstall_Click(object sender, EventArgs e)
	{
		appDetail app2 = wipecombo.SelectedItem as appDetail;
		if (app2.appID.IndexOf("com.apple") >= 0)
		{
			MessageBox.Show("Không thể Export App mặc định iOS!");
			return;
		}
		string DeviceSingleIP = DeviceIpControl.Text;
		new Thread((ThreadStart)delegate
		{
			string script = "wipeapp('" + app2.appID + "')";
			excuteScript(script);
			WinSCP.Session session = getSession(DeviceIpControl.Text, "root", "alpine", 22);
			if (!session.FileExists("/private/var/mobile/Media/Applications"))
			{
				session.CreateDirectory("/private/var/mobile/Media/Applications");
			}
			session.ExecuteCommand("ipainstaller -b " + app2.appID + " -o /private/var/mobile/Media/Applications/" + app2.appID);
			session.Close();
			string directory = "/var/mobile/Media/Applications/";
			string functionText = "ls /var/mobile/Media/Applications/";
			string action = "Send-Command";
			string input = Terminal(DeviceSingleIP, functionText, 1000, action);
			string[] array = Regex.Split(input, "\r\n|\r|\n");
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.IndexOf(app2.appID) >= 0)
				{
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Exporting...!";
					});
					string destination = AppDomain.CurrentDomain.BaseDirectory + "InstallApp\\";
					exportFile(DeviceSingleIP, directory, text, destination);
					lblStatusMsg.Invoke((MethodInvoker)delegate
					{
						lblStatusMsg.Text = "Export done!";
					});
					break;
				}
			}
		}).Start();
	}

	private void exportFile(string DeviceSingleIP, string directory, string filename, string destination)
	{
		string username = "root";
		string password = "alpine";
		using SftpClient sftpClient = new SftpClient(DeviceSingleIP, username, password);
		try
		{
			sftpClient.Connect();
			IEnumerable<SftpFile> source = sftpClient.ListDirectory(directory);
			SftpFile file = source.First((SftpFile s) => s.Name.IndexOf(filename) >= 0);
			downfile(sftpClient, file, destination, showpercent: false);
			sftpClient.Disconnect();
		}
		catch
		{
		}
	}

	private void importFile(string directory, string fileinfo, string ip = "")
	{
		string username = "root";
		string password = "alpine";
		string text = DeviceIpControl.Text;
		if (!string.IsNullOrEmpty(ip))
		{
			Console.WriteLine("ImportFile to " + text);
			text = ip;
		}
		using SftpClient sftpClient = new SftpClient(text, username, password);
		try
		{
			sftpClient.Connect();
			upfile(sftpClient, fileinfo, directory, showpercent: false);
			sftpClient.Disconnect();
		}
		catch
		{
		}
	}

	private void uploadToip(string filename, List<string> list_id_ip)
	{
		if (debug)
		{
			Console.WriteLine("Upload " + filename + " to " + string.Join("-", list_id_ip));
		}
		string text = AppDomain.CurrentDomain.BaseDirectory + "InstallApp\\";
		string directory = "/var/mobile/Media/Applications/";
		string text2 = filename.Replace("al_v", "").Split('_')[0];
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Sending install file to " + string.Join("-", list_id_ip);
		});
		foreach (string item in list_id_ip)
		{
			string[] array = DeviceIpControl.Text.Split('.');
			importFile(directory, text + filename, array[0] + "." + array[1] + "." + array[2] + "." + item);
		}
		lblStatusMsg.Invoke((MethodInvoker)delegate
		{
			lblStatusMsg.Text = "Send file to " + string.Join("-", list_id_ip) + " success";
		});
	}

	private void uploadandInstall(string filename)
	{
		string text = AppDomain.CurrentDomain.BaseDirectory + "InstallApp\\";
		new Thread((ThreadStart)delegate
		{
			string text2 = filename.Replace("al_v", "").Split('_')[0];
			WinSCP.Session session = getSession(DeviceIpControl.Text, "root", "alpine", 22);
			if (!session.FileExists("/private/var/mobile/Media/Applications"))
			{
				session.CreateDirectory("/private/var/mobile/Media/Applications");
			}
			CommandExecutionResult commandExecutionResult = session.ExecuteCommand("ipainstaller -d /private/var/mobile/Media/Applications/" + text2);
			session.Close();
			string[] lines = commandExecutionResult.Output.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
			lblStatusMsg.Invoke((MethodInvoker)delegate
			{
				lblStatusMsg.Text = lines[lines.Length - 1];
			});
			refreshAppListAndWait();
		}).Start();
	}

	private void cbFileInstall_Click(object sender, EventArgs e)
	{
		cbFileInstall.Items.Clear();
		string path = AppDomain.CurrentDomain.BaseDirectory + "InstallApp\\";
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		FileInfo[] files = directoryInfo.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo item in array)
		{
			cbFileInstall.Items.Add(item);
		}
	}

	private void button62_Click(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") < 0)
		{
			string installFile = cbFileInstall.Text;
			string path = "C:\\" + "AutoleadManager" + "\\cmd\\";
			string[] ip = DeviceIpControl.Text.Split('.');
			new Thread((ThreadStart)delegate
			{
				List<string> list_id_ip = new List<string> { ip[3] };
				uploadToip(installFile, list_id_ip);
				string path2 = path + ip[3];
				File.WriteAllText(path2, "installapp|" + installFile);
			}).Start();
		}
	}

	private void button62_Click_1(object sender, EventArgs e)
	{
		if (Text.ToLower().IndexOf("disconnected") >= 0)
		{
			return;
		}
		string text = DeviceIpControl.Text;
		string[] array = text.Split('.');
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if (!(bool)item.Cells[0].Value)
			{
				continue;
			}
			string text2 = array[0] + "." + array[1] + "." + array[2] + "." + item.Cells[1].Value.ToString();
			Console.WriteLine(text2);
			using WebClient webClient = new WebClient();
			try
			{
				string text3 = webClient.DownloadString("http://" + text2 + ":8080/control/start_playing?path=/offshadowrocket.lua");
			}
			catch
			{
			}
		}
	}

	private void checkBox1_CheckedChanged_4(object sender, EventArgs e)
	{
	}

	private void checkBox2_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void textBox1_TextChanged_1(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void textBox2_TextChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void timer4_Tick(object sender, EventArgs e)
	{
		if (checkAutoStart.Checked && btStart.Text != "STOP" && DateTime.Now.ToString("HH:mm") == txtTimeStart.Text)
		{
			btnStart_Click(null, null);
		}
		if (checkAutoStop.Checked && btStart.Text == "STOP" && DateTime.Now.ToString("HH:mm") == txtTimeStop.Text)
		{
			btnStart_Click(null, null);
			Reset_Click(null, null);
		}
	}

	private void checkBox1_CheckedChanged_5(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void button63_Click(object sender, EventArgs e)
	{
		foreach (DataGridViewRow item in (IEnumerable)dataWin1.Rows)
		{
			if (NetworkHelper.validateIP(DeviceIpControl.Text))
			{
				string[] array = DeviceIpControl.Text.Split('.');
				if ((bool)item.Cells[0].Value)
				{
					UnloadDaemon(array[0] + "." + array[1] + "." + array[2] + "." + item.Cells[1].Value.ToString());
				}
			}
		}
	}

	private void txtScriptProxy_TextChanged(object sender, EventArgs e)
	{
		saveProxies();
	}

	private void cbProxyChangeTT_CheckedChanged(object sender, EventArgs e)
	{
		saveProxySetting();
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		combVer.SelectedIndex = 0;
	}

	private void combVer_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (combVer.SelectedIndex == 0)
		{
			portver = 2702;
		}
		else if (combVer.SelectedIndex == 1)
		{
			portver = 2702;
		}
		else
		{
			portver = 2702;
		}
	}

	private void cbisSock5_CheckedChanged(object sender, EventArgs e)
	{
		saveProxySetting();
	}

	private void btClearInstallFile_Click(object sender, EventArgs e)
	{
		WinSCP.Session session = getSession(DeviceIpControl.Text, "root", "alpine", 22);
		if (!session.FileExists("/private/var/mobile/Media/Applications"))
		{
			session.CreateDirectory("/private/var/mobile/Media/Applications");
		}
		CommandExecutionResult commandExecutionResult = session.ExecuteCommand("rm -rf /private/var/mobile/Media/Applications/*");
		session.Close();
	}

	private void txtSockProxy2_TextChanged(object sender, EventArgs e)
	{
		saveProxies();
	}

	private void cbSkipOpenApp_CheckedChanged(object sender, EventArgs e)
	{
		saveAutoleadSetting();
	}

	private void combProxytoolAfterRRS_SelectedIndexChanged(object sender, EventArgs e)
	{
		saveProxySetting();
	}

	private void btGetClipboard_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			try
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Getting Clipboard...";
				});
				txtDeviceClipboard2.Invoke((MethodInvoker)delegate
				{
					txtDeviceClipboard2.Text = "";
				});
				cmdResult.clipboard = "";
				string text = "http://118.70.190.153:8005/sendclip.php?serial=" + deviceinfo.Serial + "&get=1";
				HttpClient val = new HttpClient();
				try
				{
					HttpResponseMessage result = val.GetAsync(text).GetAwaiter().GetResult();
					cmdResult.clipboard = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				}
				catch
				{
					cmdResult.clipboard = "";
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				if (string.IsNullOrEmpty(cmdResult.clipboard) || cmdResult.clipboard == "<empty>")
				{
					cmdResult.clipboard = "";
					cmd.getclipboard();
					DateTime now = DateTime.Now;
					while (string.IsNullOrEmpty(cmdResult.clipboard))
					{
						if ((DateTime.Now - now).TotalSeconds > 5.0)
						{
							lblStatusMsg.Invoke((MethodInvoker)delegate
							{
								lblStatusMsg.Text = "Get Clipboard timeout";
							});
							break;
						}
						Thread.Sleep(1000);
					}
				}
				txtDeviceClipboard2.Invoke((MethodInvoker)delegate
				{
					txtDeviceClipboard2.Text = cmdResult.clipboard;
				});
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Get Clipboard done";
				});
			}
			catch
			{
				lblStatusMsg.Invoke((MethodInvoker)delegate
				{
					lblStatusMsg.Text = "Get Clipboard error";
				});
			}
		}).Start();
	}

	private void button37_Click(object sender, EventArgs e)
	{
		try
		{
			cmdResult.sendtext = false;
			string text = txtSendText.Text;
			cmd.sendtext(text);
		}
		catch
		{
		}
	}

	private void button64_Click(object sender, EventArgs e)
	{
		try
		{
			cmdResult.sendtext = false;
			string text = txtSendText.Text;
			cmd.SendFull(text);
		}
		catch
		{
		}
	}

	private void btVNC_Click(object sender, EventArgs e)
	{
		if (myVncControl1.Client != null)
		{
			myVncControl1.Client.Close();
			myVncControl1.Client = null;
			myVncControl1.BackgroundImage = null;
			btVNC.BackgroundImage = Resources.VNC2;
		}
		else
		{
			btVNC.BackgroundImage = Resources.VNC1;
			connectVNC();
		}
	}

	private void button67_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			getAppData();
		}).Start();
	}

	private void timer2_Tick_1(object sender, EventArgs e)
	{
		clearCacheTiktok();
	}

	private void button68_Click(object sender, EventArgs e)
	{
		clearCacheTiktok();
	}

	public void installFiles(WinSCP.Session session)
	{
		if (session.FileExists("/entitlements.ent"))
		{
			session.RemoveFiles("/entitlements.ent");
			if (verbose)
			{
				log("Removed old entitlements file from the device");
			}
		}
		createDirIfDoesntExist("backup");
		if (Directory.Exists("files\\Applications") && jtool)
		{
			File.Copy("entitlements.ent", "files\\entitlements.ent", overwrite: true);
			if (verbose)
			{
				log("Entitlements needed. Copying entitlements file");
			}
		}
		if (Directory.Exists("files\\Applications\\electra.app"))
		{
			if (verbose)
			{
				log("please no");
			}
			DialogResult dialogResult = MessageBox.Show("Please do not try this");
			Environment.Exit(0);
		}
		if (verbose)
		{
			log("Creating directory list");
		}
		string[] directories = Directory.GetDirectories("files", "*", System.IO.SearchOption.AllDirectories);
		if (verbose)
		{
			log("Got list. Creating backup folders");
		}
		string[] array = directories;
		foreach (string text in array)
		{
			if (!Directory.Exists("backup\\" + text.Replace("files\\", "\\")))
			{
				Directory.CreateDirectory("backup\\" + text.Replace("files\\", "\\"));
			}
		}
		log("Preparing to install");
		if (verbose)
		{
			log("Creating local file list");
		}
		List<string> local = new List<string>();
		crawler.Files.ForEach(delegate(string i2)
		{
			local.Add(convert_path(i2));
		});
		if (verbose)
		{
			log("Creating remote file list");
		}
		List<string> list = new List<string>();
		string[] directories2 = Directory.GetDirectories("files");
		foreach (string path in directories2)
		{
			string name = new DirectoryInfo(path).Name;
			if (name == "System")
			{
				log("This tweak may take longer than usual to process (45 second max)");
			}
			session.ExecuteCommand("find /" + name + " > ~/files.list");
			session.GetFiles("/var/root/files.list", "files.list");
			string[] array2 = File.ReadAllLines("files.list");
			foreach (string item in array2)
			{
				list.Add(item);
			}
			File.Delete("files.list");
		}
		List<string> list2 = new List<string>();
		foreach (string item2 in local)
		{
			if (list.Contains(item2))
			{
				list2.Add(item2);
			}
		}
		bool flag = false;
		foreach (string item3 in list2)
		{
			bool flag2 = false;
			if (!flag)
			{
				if (verbose)
				{
					log(convert_path(item3) + " already exists");
				}
				DialogResult dialogResult2 = MessageBox.Show("Do you want to backup and overwrite?", "Question", MessageBoxButtons.YesNo);
				if (dialogResult2 == DialogResult.Yes)
				{
					flag2 = true;
				}
				else
				{
					flag2 = true;
					flag = true;
				}
			}
			else
			{
				flag2 = true;
			}
			if (!flag2)
			{
				if (verbose)
				{
					log("Skipping file " + item3);
				}
				File.Delete("files\\" + item3);
				if (!skip.Contains(item3))
				{
					skip.Add(item3);
				}
			}
			session.GetFiles(convert_path(item3), "backup\\" + item3.Replace("/", "\\"));
		}
		log("Installing");
		string[] directories3 = Directory.GetDirectories("files");
		foreach (string text2 in directories3)
		{
			if (verbose)
			{
				log("Installing directory " + text2);
			}
			session.PutFiles(text2, "/");
		}
		string[] files = Directory.GetFiles("files");
		foreach (string text3 in files)
		{
			if (verbose)
			{
				log("Installing file " + text3);
			}
			session.PutFiles(text3, "/");
		}
		File.WriteAllLines("skip.list", skip);
		if (Directory.Exists("files\\Applications") && jtool)
		{
			if (verbose)
			{
				log("Entitlements needed");
			}
			session.PutFiles("entitlements.ent", "/");
			if (verbose)
			{
				log("Sending entitlements");
			}
			log("Signing applications");
			string[] directories4 = Directory.GetDirectories("files\\Applications\\");
			foreach (string app2 in directories4)
			{
				uicache = true;
				if (verbose)
				{
					log("Signing " + convert_path(app2.Replace("files\\", "\\")));
				}
				crawler = new Crawler(app2);
				crawler.Files.ForEach(delegate(string text4)
				{
					bool flag3 = false;
					if (new FileInfo(text4).Name.Split('.').Length < 2)
					{
						flag3 = true;
					}
					if (!flag3 && text4.Split('.').Last() == "dylib")
					{
						flag3 = true;
					}
					text4 = convert_path(text4);
					if (File.Exists(app2 + "\\skip-signing"))
					{
						flag3 = false;
						if (verbose)
						{
							log("Skipped Signing " + text4);
						}
					}
					if (flag3 && !dont_sign)
					{
						session.ExecuteCommand("jtool -e arch -arch arm64 " + convert_path(app2.Replace("files\\", "\\")) + text4);
						session.ExecuteCommand("mv " + convert_path(app2.Replace("files\\", "\\")) + text4 + ".arch_arm64 " + convert_path(app2.Replace("files\\", "\\")) + text4);
						session.ExecuteCommand("jtool --sign --ent /entitlements.ent --inplace " + convert_path(app2.Replace("files\\", "\\")) + text4);
						if (verbose)
						{
							log("Signed " + convert_path(app2.Replace("files\\", "\\")) + text4);
						}
					}
				});
				crawler = new Crawler("files");
				crawler.Files.ForEach(delegate(string text4)
				{
					session.ExecuteCommand("chmod 777 " + convert_path(text4.Replace("\\files", "")));
				});
			}
		}
		if (File.Exists("postinst"))
		{
			if (verbose)
			{
				log("Running postinst script");
			}
			session.PutFiles("postinst", "script");
			session.ExecuteCommand("./script && rm script");
		}
		clean();
		finish(session);
		log("Done");
	}
}
