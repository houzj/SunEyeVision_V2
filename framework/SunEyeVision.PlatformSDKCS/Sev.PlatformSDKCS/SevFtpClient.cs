using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// FTP 客户端（原厂 <c>IMVS_Ftp*</c> 系列入口的托管实现）。
///
/// 原厂这组入口在原生层转调内部 FTP 实现（<c>IMVS_FtpRemoteList</c> → <c>FTP_RemoteList</c>），
/// 本产品不引用原生库，按标准 FTP 协议（RFC 959，被动模式）自行实现，命令与语义按原厂签名对齐。
/// 未逐函数对照原厂内部实现，差异登记在对照表：列表文本格式与详情字段按 LIST 输出解析，
/// 待原厂实机对照后校准。
///
/// 会话按进程单例保存（原厂按 handle；单进程只有一个主句柄）。
/// </summary>
internal sealed class SevFtpClient
{
	private const int DefaultPort = 21;

	private string _host;

	private int _port = DefaultPort;

	private string _user;

	private string _password;

	private TcpClient _control;

	private StreamReader _reader;

	private StreamWriter _writer;

	internal bool IsConnected => _control != null && _control.Connected;

	/// <summary>建立 FTP 会话（原厂 IMVS_FtpInit）。连接失败返回 false，不抛异常。</summary>
	internal bool Connect(string host, uint port, string user, string password)
	{
		Close();
		if (string.IsNullOrWhiteSpace(host))
		{
			return false;
		}
		try
		{
			_host = host.Trim();
			_port = port == 0u ? DefaultPort : (int)port;
			_user = user ?? string.Empty;
			_password = password ?? string.Empty;
			_control = new TcpClient();
			_control.Connect(_host, _port);
			_control.ReceiveTimeout = 15000;
			_control.SendTimeout = 15000;
			Stream stream = _control.GetStream();
			_reader = new StreamReader(stream, Encoding.UTF8, false, 4096, leaveOpen: false);
			_writer = new StreamWriter(stream, new UTF8Encoding(false), 4096, leaveOpen: false) { NewLine = "\r\n", AutoFlush = true };
			if (!Expect(ReadReply(), 220))
			{
				Close();
				return false;
			}
			// 账号为空时走匿名登录。
			string userReply = SendCommand("USER " + (_user.Length == 0 ? "anonymous" : _user));
			int userCode = ParseCode(userReply);
			if (userCode == 331)
			{
				int passCode = ParseCode(SendCommand("PASS " + _password));
				if (passCode != 230 && passCode != 202)
				{
					Close();
					return false;
				}
			}
			else if (userCode != 230)
			{
				Close();
				return false;
			}
			// 二进制模式：上传下载按原始字节。
			ParseCode(SendCommand("TYPE I"));
			return true;
		}
		catch (Exception)
		{
			Close();
			return false;
		}
	}

	/// <summary>关闭会话（原厂 IMVS_FtpDeInit）。</summary>
	internal void Close()
	{
		try
		{
			if (_writer != null)
			{
				_writer.WriteLine("QUIT");
				_writer.Flush();
			}
		}
		catch (Exception)
		{
		}
		try
		{
			_reader?.Dispose();
		}
		catch (Exception)
		{
		}
		try
		{
			_writer?.Dispose();
		}
		catch (Exception)
		{
		}
		try
		{
			_control?.Close();
		}
		catch (Exception)
		{
		}
		_reader = null;
		_writer = null;
		_control = null;
	}

	/// <summary>下载单个文件（原厂 IMVS_FtpDownloadFile）。</summary>
	internal bool DownloadFile(string localFile, string remoteFile, bool overwrite)
	{
		if (!IsConnected || string.IsNullOrEmpty(localFile) || string.IsNullOrEmpty(remoteFile))
		{
			return false;
		}
		if (!overwrite && File.Exists(localFile))
		{
			return false;
		}
		try
		{
			string directory = Path.GetDirectoryName(localFile);
			if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
			{
				Directory.CreateDirectory(directory);
			}
			using TcpClient data = OpenPassiveData(out bool pasv);
			if (!pasv)
			{
				return false;
			}
			int code = ParseCode(SendCommand("RETR " + remoteFile));
			if (code != 150 && code != 125)
			{
				data.Close();
				return false;
			}
			using (Stream dataStream = data.GetStream())
			using (FileStream output = new FileStream(localFile, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				dataStream.CopyTo(output);
			}
			return Expect(ReadReply(), 226);
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>下载目录（原厂 IMVS_FtpDownloadDir），按 NLST 列出的名称递归。</summary>
	internal bool DownloadDir(string localDir, string remoteDir, bool overwrite)
	{
		if (!IsConnected || string.IsNullOrEmpty(localDir) || string.IsNullOrEmpty(remoteDir))
		{
			return false;
		}
		try
		{
			if (!Directory.Exists(localDir))
			{
				Directory.CreateDirectory(localDir);
			}
			foreach (string name in ListNames(remoteDir))
			{
				if (name == "." || name == "..")
				{
					continue;
				}
				string remoteChild = JoinRemote(remoteDir, name);
				string localChild = Path.Combine(localDir, Path.GetFileName(name.TrimEnd('/')));
				if (!DownloadFile(localChild, remoteChild, overwrite))
				{
					// 下载失败可能因为它是目录：尝试递归。
					DownloadDir(localChild, remoteChild, overwrite);
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>上传单个文件（原厂 IMVS_FtpUploadFile）。</summary>
	internal bool UploadFile(string localFile, string remoteFile, bool createDir, bool overwrite)
	{
		if (!IsConnected || string.IsNullOrEmpty(localFile) || string.IsNullOrEmpty(remoteFile) || !File.Exists(localFile))
		{
			return false;
		}
		if (!overwrite && Exists(remoteFile))
		{
			return false;
		}
		try
		{
			if (createDir)
			{
				string remoteDir = RemoteDirectory(remoteFile);
				if (!string.IsNullOrEmpty(remoteDir))
				{
					EnsureDirectory(remoteDir);
				}
			}
			using TcpClient data = OpenPassiveData(out bool pasv);
			if (!pasv)
			{
				return false;
			}
			int code = ParseCode(SendCommand("STOR " + remoteFile));
			if (code != 150 && code != 125)
			{
				data.Close();
				return false;
			}
			using (Stream dataStream = data.GetStream())
			using (FileStream input = new FileStream(localFile, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				input.CopyTo(dataStream);
			}
			return Expect(ReadReply(), 226);
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>上传目录（原厂 IMVS_FtpUploadDir）。</summary>
	internal bool UploadDir(string localDir, string remoteDir, bool overwrite)
	{
		if (!IsConnected || string.IsNullOrEmpty(localDir) || string.IsNullOrEmpty(remoteDir) || !Directory.Exists(localDir))
		{
			return false;
		}
		try
		{
			EnsureDirectory(remoteDir);
			foreach (string file in Directory.GetFiles(localDir))
			{
				UploadFile(file, JoinRemote(remoteDir, Path.GetFileName(file)), createDir: true, overwrite);
			}
			foreach (string dir in Directory.GetDirectories(localDir))
			{
				UploadDir(dir, JoinRemote(remoteDir, Path.GetFileName(dir)), overwrite);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>远端文件是否存在（原厂 IMVS_FtpCheckFileName）。</summary>
	internal bool Exists(string remoteFile)
	{
		if (!IsConnected || string.IsNullOrEmpty(remoteFile))
		{
			return false;
		}
		try
		{
			int size = ParseCode(SendCommand("SIZE " + remoteFile));
			if (size == 213)
			{
				return true;
			}
			// 目录不支持 SIZE，退回列表判定。
			string directory = RemoteDirectory(remoteFile);
			string name = Path.GetFileName(remoteFile);
			foreach (string item in ListNames(directory))
			{
				if (string.Equals(Path.GetFileName(item.TrimEnd('/')), name, StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>创建远端目录（原厂 IMVS_FtpCreateDir），逐级创建。</summary>
	internal bool MakeDirectory(string remoteDir)
	{
		if (!IsConnected || string.IsNullOrEmpty(remoteDir))
		{
			return false;
		}
		try
		{
			EnsureDirectory(remoteDir);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>删除远端文件（原厂 IMVS_FtpRemoveFile）。</summary>
	internal bool DeleteFile(string remoteFile)
	{
		if (!IsConnected || string.IsNullOrEmpty(remoteFile))
		{
			return false;
		}
		try
		{
			int code = ParseCode(SendCommand("DELE " + remoteFile));
			return code == 250 || code == 200;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>删除远端目录（原厂 IMVS_FtpRemoveDir）。</summary>
	internal bool RemoveDirectory(string remoteDir)
	{
		if (!IsConnected || string.IsNullOrEmpty(remoteDir))
		{
			return false;
		}
		try
		{
			int code = ParseCode(SendCommand("RMD " + remoteDir));
			return code == 250 || code == 200;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>重命名远端文件或目录（原厂 IMVS_FtpRename）。</summary>
	internal bool Rename(string oldName, string newName)
	{
		if (!IsConnected || string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName))
		{
			return false;
		}
		try
		{
			if (ParseCode(SendCommand("RNFR " + oldName)) != 350)
			{
				return false;
			}
			int code = ParseCode(SendCommand("RNTO " + newName));
			return code == 250 || code == 200;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>列远端目录名称（原厂 IMVS_FtpRemoteList 的 bOnlyName 分支）。</summary>
	internal List<string> ListNames(string remoteDir)
	{
		List<string> names = new List<string>();
		if (!IsConnected)
		{
			return names;
		}
		try
		{
			using TcpClient data = OpenPassiveData(out bool pasv);
			if (!pasv)
			{
				return names;
			}
			string target = string.IsNullOrEmpty(remoteDir) ? string.Empty : " " + remoteDir;
			int code = ParseCode(SendCommand("NLST" + target));
			if (code != 150 && code != 125)
			{
				data.Close();
				return names;
			}
			using (Stream dataStream = data.GetStream())
			using (StreamReader reader = new StreamReader(dataStream, Encoding.UTF8))
			{
				string line;
				while ((line = reader.ReadLine()) != null)
				{
					if (line.Length > 0)
					{
						names.Add(line.Trim());
					}
				}
			}
			ReadReply();
			return names;
		}
		catch (Exception)
		{
			return names;
		}
	}

	/// <summary>列远端目录详情（原厂 IMVS_FtpRemoteFileList，按 LIST 输出解析）。</summary>
	internal List<ImvsSdkDefine.FTP_REMOTE_FILE_INFO> ListDetails(string remoteDir)
	{
		List<ImvsSdkDefine.FTP_REMOTE_FILE_INFO> items = new List<ImvsSdkDefine.FTP_REMOTE_FILE_INFO>();
		if (!IsConnected)
		{
			return items;
		}
		try
		{
			using TcpClient data = OpenPassiveData(out bool pasv);
			if (!pasv)
			{
				return items;
			}
			string target = string.IsNullOrEmpty(remoteDir) ? string.Empty : " " + remoteDir;
			int code = ParseCode(SendCommand("LIST" + target));
			if (code != 150 && code != 125)
			{
				data.Close();
				return items;
			}
			using (Stream dataStream = data.GetStream())
			using (StreamReader reader = new StreamReader(dataStream, Encoding.UTF8))
			{
				string line;
				while ((line = reader.ReadLine()) != null)
				{
					ImvsSdkDefine.FTP_REMOTE_FILE_INFO? parsed = ParseListLine(line);
					if (parsed.HasValue)
					{
						items.Add(parsed.Value);
					}
				}
			}
			ReadReply();
			return items;
		}
		catch (Exception)
		{
			return items;
		}
	}

	/// <summary>解析 Unix 风格 LIST 行（权限 / 链接数 / 用户 / 组 / 大小 / 时间 / 名称）。</summary>
	private static ImvsSdkDefine.FTP_REMOTE_FILE_INFO? ParseListLine(string line)
	{
		if (string.IsNullOrWhiteSpace(line))
		{
			return null;
		}
		string[] parts = line.Split(new[] { ' ' }, 9, StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length < 9)
		{
			// 只给名称的行（部分服务器），其余字段留空。
			return new ImvsSdkDefine.FTP_REMOTE_FILE_INFO
			{
				FilePermission = new byte[255],
				FileUser = new byte[255],
				FileGroup = new byte[255],
				FileTime = new byte[255],
				FileName = Fixed(line, 255)
			};
		}
		int size = 0;
		int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out size);
		int links = 0;
		int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out links);
		return new ImvsSdkDefine.FTP_REMOTE_FILE_INFO
		{
			FilePermission = Fixed(parts[0], 255),
			cFileHardLink = links,
			FileUser = Fixed(parts[2], 255),
			FileGroup = Fixed(parts[3], 255),
			FileSize = size,
			FileTime = Fixed(parts[5] + " " + parts[6] + " " + parts[7], 255),
			FileName = Fixed(parts[8], 255)
		};
	}

	private static byte[] Fixed(string text, int length)
	{
		byte[] buffer = new byte[length];
		byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
		Array.Copy(bytes, buffer, Math.Min(bytes.Length, length - 1));
		return buffer;
	}

	private void EnsureDirectory(string remoteDir)
	{
		if (string.IsNullOrEmpty(remoteDir) || remoteDir == "/")
		{
			return;
		}
		string current = remoteDir.StartsWith("/") ? "/" : string.Empty;
		foreach (string part in remoteDir.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries))
		{
			current = current.Length == 0 ? part : current.TrimEnd('/') + "/" + part;
			int code = ParseCode(SendCommand("MKD " + current));
			// 257 = 创建成功；550 = 已存在或不允许，继续由后续命令暴露。
			if (code != 257 && code != 550 && code != 521)
			{
				return;
			}
		}
	}

	private static string RemoteDirectory(string remotePath)
	{
		int index = remotePath.LastIndexOf('/');
		return index <= 0 ? string.Empty : remotePath.Substring(0, index);
	}

	private static string JoinRemote(string directory, string name)
	{
		if (string.IsNullOrEmpty(directory))
		{
			return name;
		}
		return directory.TrimEnd('/') + "/" + name;
	}

	/// <summary>进入被动模式并连接数据端口。</summary>
	private TcpClient OpenPassiveData(out bool success)
	{
		success = false;
		string reply = SendCommand("PASV");
		if (ParseCode(reply) != 227)
		{
			return null;
		}
		int open = reply.IndexOf('(');
		int close = reply.IndexOf(')');
		if (open < 0 || close <= open)
		{
			return null;
		}
		string[] parts = reply.Substring(open + 1, close - open - 1).Split(',');
		if (parts.Length != 6)
		{
			return null;
		}
		if (!int.TryParse(parts[4], out int portHigh) || !int.TryParse(parts[5], out int portLow))
		{
			return null;
		}
		string host = _host;
		// 部分服务器 PASV 返回的是内网地址；与命令通道不同时用控制连接的对端地址。
		if (!string.Equals(parts[0] + "." + parts[1] + "." + parts[2] + "." + parts[3], _host, StringComparison.Ordinal)
			&& _control?.Client?.RemoteEndPoint is System.Net.IPEndPoint endpoint)
		{
			host = endpoint.Address.ToString();
		}
		TcpClient data = new TcpClient();
		data.Connect(host, portHigh * 256 + portLow);
		success = true;
		return data;
	}

	private string SendCommand(string command)
	{
		if (_writer == null)
		{
			return string.Empty;
		}
		_writer.WriteLine(command);
		_writer.Flush();
		return ReadReply();
	}

	/// <summary>读一条响应，兼容多行（<c>123-</c> 开头直到 <c>123 </c>）。</summary>
	private string ReadReply()
	{
		if (_reader == null)
		{
			return string.Empty;
		}
		string first = _reader.ReadLine() ?? string.Empty;
		if (first.Length < 4 || first[3] != '-')
		{
			return first;
		}
		string prefix = first.Substring(0, 3) + " ";
		StringBuilder builder = new StringBuilder(first);
		while (true)
		{
			string line = _reader.ReadLine();
			if (line == null)
			{
				break;
			}
			builder.Append('\n').Append(line);
			if (line.StartsWith(prefix, StringComparison.Ordinal))
			{
				break;
			}
		}
		return builder.ToString();
	}

	private static bool Expect(string reply, int code)
	{
		return ParseCode(reply) == code;
	}

	private static int ParseCode(string reply)
	{
		if (string.IsNullOrEmpty(reply) || reply.Length < 3)
		{
			return -1;
		}
		return int.TryParse(reply.Substring(0, 3), out int code) ? code : -1;
	}
}
