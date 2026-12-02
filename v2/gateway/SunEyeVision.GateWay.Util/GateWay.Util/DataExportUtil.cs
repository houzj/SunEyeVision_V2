using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;

namespace SunEyeVision.GateWay.Util;

public class DataExportUtil
{
	public static bool SaveListViewToExcelFile(ListView listView)
	{
		Microsoft.Office.Interop.Excel.Application application = null;
		try
		{
			application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
		}
		catch (Exception ex)
		{
			throw new Exception("创建Excel错误:" + ex.Message);
		}
		if (application.Application.Workbooks.Add(Type.Missing) != null)
		{
			int num = 1;
			int num2 = 1;
			for (int i = 0; i < listView.Columns.Count; i++)
			{
				application.Cells[num, num2 + i] = listView.Columns[i].Text;
			}
			num = 2;
			for (int j = 0; j < listView.Items.Count; j++)
			{
				ListViewItem listViewItem = listView.Items[j];
				for (int k = 0; k < listView.Columns.Count; k++)
				{
					if (!listViewItem.SubItems[k].Text.Equals("-"))
					{
						application.Cells[num + j, num2 + k] = listViewItem.SubItems[k].Text;
					}
				}
			}
			application.Columns.AutoFit();
			application.Visible = true;
			return true;
		}
		return false;
	}

	public static bool SaveListViewToTxtFile(ListView listView, string filename)
	{
		TextWriter textWriter = null;
		try
		{
			if (File.Exists(filename))
			{
				File.Delete(filename);
			}
			textWriter = File.CreateText(filename);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < listView.Columns.Count; i++)
			{
				try
				{
					stringBuilder.Append(listView.Columns[i].Text.PadRight(15, ' ')).Append("\t");
				}
				catch
				{
				}
			}
			stringBuilder.Append("\r\n");
			for (int j = 0; j < listView.Items.Count; j++)
			{
				try
				{
					for (int k = 0; k < listView.Columns.Count; k++)
					{
						stringBuilder.Append(listView.Items[j].SubItems[k].Text.PadRight(15, ' ')).Append("\t");
					}
				}
				catch
				{
				}
				stringBuilder.Append("\r\n");
			}
			textWriter.Write(stringBuilder.ToString());
			textWriter.Flush();
		}
		catch (Exception)
		{
			return false;
		}
		finally
		{
			textWriter?.Close();
		}
		return true;
	}

	public static bool SaveListViewToExcelFile(ListView listView, string filename)
	{
		StreamWriter streamWriter = new StreamWriter(filename);
		int num = 0;
		int num2 = 1;
		streamWriter.Write("<xml version> <Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"  xmlns:o=\"urn:schemas-microsoft-com:office:office\"  xmlns:x=\"urn:schemas-    microsoft-com:office:excel\"  xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">  <Styles>  <Style ss:ID=\"Default\" ss:Name=\"Normal\">  <Alignment ss:Vertical=\"Bottom\"/>  <Borders/>  <Font/>  <Interior/>  <NumberFormat/>  <Protection/>  </Style>  <Style ss:ID=\"BoldColumn\">  <Font x:Family=\"宋体\" ss:Bold=\"0\"/>  </Style>  <Style     ss:ID=\"StringLiteral\">  <NumberFormat ss:Format=\"@\"/>  </Style>  <Style ss:ID=\"Decimal\">  <NumberFormat ss:Format=\"0.00\"/>  </Style>  <Style ss:ID=\"Integer\">  <NumberFormat ss:Format=\"0\"/>  </Style>  <Style ss:ID=\"DateLiteral\">  <NumberFormat ss:Format=\"yyyy-MM-dd HH:mm:ss\"/>  </Style>  </Styles>  ");
		streamWriter.Write("<Worksheet ss:Name=\"Sheet" + num2 + "\">");
		streamWriter.Write("<Table ss:DefaultColumnWidth=\"90\">");
		streamWriter.Write("<Row>");
		for (int i = 0; i < listView.Columns.Count; i++)
		{
			streamWriter.Write("<Cell ss:StyleID=\"BoldColumn\"><Data ss:Type=\"String\">");
			streamWriter.Write(listView.Columns[i].Text);
			streamWriter.Write("</Data></Cell>");
		}
		streamWriter.Write("</Row>");
		for (int j = 0; j < listView.Items.Count; j++)
		{
			num++;
			if (num == 64000)
			{
				num = 0;
				num2++;
				streamWriter.Write("</Table>");
				streamWriter.Write(" </Worksheet>");
				streamWriter.Write("<Worksheet ss:Name=\"Sheet" + num2 + "\">");
				streamWriter.Write("<Table>");
			}
			streamWriter.Write("<Row>");
			ListViewItem listViewItem = listView.Items[j];
			for (int k = 0; k < listView.Columns.Count; k++)
			{
				string text = listViewItem.SubItems[k].Text;
				text = text.Trim();
				text = text.Replace("&", "&");
				text = text.Replace(">", ">");
				text = text.Replace("<", "<");
				streamWriter.Write("<Cell ss:StyleID=\"StringLiteral\"><Data ss:Type=\"String\">");
				streamWriter.Write(text);
				streamWriter.Write("</Data></Cell>");
			}
			streamWriter.Write("</Row>");
		}
		streamWriter.Write("</Table>");
		streamWriter.Write(" </Worksheet>");
		streamWriter.Write("</Workbook>");
		streamWriter.Close();
		return true;
	}
}
