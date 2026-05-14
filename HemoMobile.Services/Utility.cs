/*----------------------------------------------------------------
// Copyright (C) 2013 苏州麦迪斯顿医疗科技有限公司
// 描述：通用验证、Datatable处理、身份证号码验证、字符处理类、XML转DataTable、DataTable转XML
// 创建时间：2013-03-12
// 创建者：刘超
//  
// 修改时间：
// 修改人：
// 修改描述：
//
// 修改时间：
// 修改人：
// 修改描述：
----------------------------------------------------------------*/
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;
using HemoMobile.SeedWork.Log;
using System.Globalization;

namespace HemoMobile.Services
{
    public class Utility
    {
        /// <summary>
        /// 特殊的XML字符数组对象
        /// </summary>
        private readonly static string[] SPECIAL_XML_STRING = new string[] { "&", "<", ">", "'", @"""" };

        /// <summary>
        /// 特殊的XML字符替换后的字符数组对象
        /// </summary>
        private readonly static string[] SPECIAL_XML_STRING_REPLACED = new string[] { "&amp;", "&lt;", "&gt;", "&apos;", @"&quot;" };

        #region 字符拆分
        public static string[] Split(string value, char key)
        {
            return value.Split(new char[] { key }, StringSplitOptions.RemoveEmptyEntries);
        }
        #endregion

        #region 整型数据验证
        public static bool IsInt(string value)
        {
            int result;

            return int.TryParse(value, out result);
        }

        public static double CDouble(string value)
        {
            double result;

            double.TryParse(value, out result);

            return result;
        }
        #endregion

        #region Bool安全转换
        public static bool CBool(string value)
        {
            bool result;

            if (bool.TryParse(value, out result))
                return result;

            return false;
        }
        #endregion

        #region 整型安全转换
        public static int CInt(string value)
        {
            int result;

            if (int.TryParse(value, out result))
                return result;

            return 0;
        }
        #endregion

        #region 日期安全转换
        public static DateTime CDate(string value)
        {
            DateTime result;

            if (DateTime.TryParse(value, out result))
                return result;

            return DateTime.MinValue;
            //return DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.CurrentCulture);
        }
        #endregion

        #region Decimal安全转换
        public static decimal CDecimal(string value)
        {
            decimal result;

            if (decimal.TryParse(value, out result))
                return result;

            return result;
        }

        #endregion

        #region 验证中文字符串
        public static bool IsChineseChars(string source)
        {
            return Regex.IsMatch(source, @"^[\u4e00-\u9fa5]{0,}$", RegexOptions.IgnoreCase);
        }
        #endregion

        #region 验证邮箱验证邮箱
        /// <summary>
        /// 验证邮箱
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsEmail(string source)
        {
            return Regex.IsMatch(source, @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", RegexOptions.IgnoreCase);
        }
        #endregion

        #region 验证网址
        /// <summary>
        /// 验证网址
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsUrl(string source)
        {
            return Regex.IsMatch(source, @"^(((file|gopher|news|nntp|telnet|http|ftp|https|ftps|sftp)://)|(www\.))+(([a-zA-Z0-9\._-]+\.[a-zA-Z]{2,6})|([0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}))(/[a-zA-Z0-9\&amp;%_\./-~-]*)?$", RegexOptions.IgnoreCase);
        }
        #endregion

        #region 验证日期
        /// <summary>
        /// 验证日期
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsDateTime(string source)
        {
            try
            {
                DateTime time = Convert.ToDateTime(source);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 验证手机号
        /// <summary>
        /// 验证手机号
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsMobile(string source)
        {
            return Regex.IsMatch(source, @"^1[35]\d{9}$", RegexOptions.IgnoreCase);
        }
        #endregion

        #region 验证IP
        /// <summary>
        /// 验证IP
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsIP(string source)
        {
            return Regex.IsMatch(source, @"^(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9])\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[0-9])$", RegexOptions.IgnoreCase);
        }
        #endregion

        #region 验证身份证是否有效
        /**/
        /// <summary>
        /// 验证身份证是否有效
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public static bool IsIDCard(string Id)
        {
            if (Id.Length == 18)
            {
                bool check = IsIDCard18(Id);
                return check;
            }
            else if (Id.Length == 15)
            {
                bool check = IsIDCard15(Id);
                return check;
            }
            else
            {
                return false;
            }
        }

        public static bool IsIDCard18(string Id)
        {
            long n = 0;
            if (long.TryParse(Id.Remove(17), out n) == false || n < Math.Pow(10, 16) || long.TryParse(Id.Replace('x', '0').Replace('X', '0'), out n) == false)
            {
                return false;//数字验证
            }
            string address = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
            if (address.IndexOf(Id.Remove(2)) == -1)
            {
                return false;//省份验证
            }
            string birth = Id.Substring(6, 8).Insert(6, "-").Insert(4, "-");
            DateTime time = new DateTime();
            if (DateTime.TryParse(birth, out time) == false)
            {
                return false;//生日验证
            }
            string[] arrVarifyCode = ("1,0,x,9,8,7,6,5,4,3,2").Split(',');
            string[] Wi = ("7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2").Split(',');
            char[] Ai = Id.Remove(17).ToCharArray();
            int sum = 0;
            for (int i = 0; i < 17; i++)
            {
                sum += int.Parse(Wi[i]) * int.Parse(Ai[i].ToString());
            }
            int y = -1;
            Math.DivRem(sum, 11, out y);
            if (arrVarifyCode[y] != Id.Substring(17, 1).ToLower())
            {
                return false;//校验码验证
            }
            return true;//符合GB11643-1999标准
        }

        public static bool IsIDCard15(string Id)
        {
            long n = 0;
            if (long.TryParse(Id, out n) == false || n < Math.Pow(10, 14))
            {
                return false;//数字验证
            }
            string address = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
            if (address.IndexOf(Id.Remove(2)) == -1)
            {
                return false;//省份验证
            }
            string birth = Id.Substring(6, 6).Insert(4, "-").Insert(2, "-");
            DateTime time = new DateTime();
            if (DateTime.TryParse(birth, out time) == false)
            {
                return false;//生日验证
            }
            return true;//符合15位身份证标准
        }
        #endregion

        #region 看字符串的长度是不是在限定数之间 一个中文为两个字符
        /// <summary>
        /// 看字符串的长度是不是在限定数之间 一个中文为两个字符
        /// </summary>
        /// <param name="source">字符串</param>
        /// <param name="begin">大于等于</param>
        /// <param name="end">小于等于</param>
        /// <returns></returns>
        public static bool IsLengthStr(string source, int begin, int end)
        {
            int length = Regex.Replace(source, @"[^\x00-\xff]", "OK").Length;
            if ((length <= begin) && (length >= end))
            {
                return false;
            }
            return true;
        }
        #endregion

        #region 是不是中国电话，格式010-85849685
        /// <summary>
        /// 是不是中国电话，格式010-85849685
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsTel(string source)
        {
            return Regex.IsMatch(source, @"^\d{3,4}-?\d{6,8}$", RegexOptions.IgnoreCase);
        }
        #endregion

        #region 邮政编码 6个数字
        /// <summary>
        /// 邮政编码 6个数字
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsPostCode(string source)
        {
            return Regex.IsMatch(source, @"^\d{6}$", RegexOptions.IgnoreCase);
        }
        #endregion

        #region DataTable处理,抽取自表并按条件排序

        /// <summary>
        /// 对一个DataTable筛选排序，抽出子表
        /// </summary>
        /// <param name="pDt">源表</param>
        /// <param name="pStrSelect">查询条件</param>
        /// <returns>返回子表</returns>
        public static System.Data.DataTable GetSubTable(System.Data.DataTable pDt, string pStrSelect)
        {
            LogHelper.Logger.LogDebug("查询条件" + pStrSelect);

            return GetSubTable(pDt, pStrSelect, null);
        }
        /// <summary>
        /// 对一个DataTable筛选排序，抽出子表
        /// </summary>
        /// <param name="pDt">源表</param>
        /// <param name="pStrSelect">查询条件</param>
        /// <param name="pStrSort">排序字段</param>
        /// <returns>返回子表</returns>
        public static System.Data.DataTable GetSubTable(System.Data.DataTable pDt, string pStrSelect, string pStrSort)
        {
            System.Data.DataTable dtRet = null;
            if (pDt != null)
            {
                dtRet = GetSubTable(pDt, pStrSelect, pStrSort, pDt.TableName);
            }
            return dtRet;
        }

        /// <summary>
        /// 对一个DataTable筛选排序，抽出子表
        /// </summary>
        /// <param name="pDt">源表</param>
        /// <param name="pStrSelect">查询条件</param>
        /// <param name="pStrSort">排序字段</param>
        /// <param name="pTableName">表名</param>
        /// <returns>返回子表</returns>
        public static System.Data.DataTable GetSubTable(System.Data.DataTable pDt, string pStrSelect, string pStrSort, string pTableName)
        {
            try
            {
                System.Data.DataTable retDt = null;
                if (pDt != null)
                {
                    System.Data.DataRow[] drRows = pDt.Select(pStrSelect, pStrSort);
                    if (drRows != null && drRows.Length > 0)
                    {
                        retDt = GetDataTableFromDataRow(drRows);
                    }
                    else
                    {
                        retDt = pDt.Clone();
                    }
                    retDt.TableName = pTableName;
                }
                return retDt;
            }
            catch (System.Exception ex)
            {
                //子表抽出失败！
                throw new System.Exception("子表抽出失败!", ex);
            }
        }

        /// <summary>
        /// 依据指定的DataRow集合，生成一个DataTable
        /// </summary>
        /// <param name="pDataRowCollection">指定的DataRow集合</param>
        /// <returns>获取的DataTable</returns>
        public static System.Data.DataTable GetDataTableFromDataRow(System.Data.DataRowCollection pDataRowCollection)
        {
            //提高效率
            System.Data.DataTable dtRet = null;
            if (pDataRowCollection != null && pDataRowCollection.Count > 0)
            {
                dtRet = pDataRowCollection[0].Table.Clone();
                dtRet.BeginLoadData();
                foreach (System.Data.DataRow drRow in pDataRowCollection)
                {
                    dtRet.ImportRow(drRow);
                }
                dtRet.EndLoadData();
            }
            return dtRet;
        }

        /// <summary>
        /// 依据指定的DataRow，生成一个DataTable
        /// </summary>
        /// <param name="pDataRow">指定的DataRow</param>
        /// <returns>获取的DataTable</returns>
        public static System.Data.DataTable GetDataTableFromDataRow(System.Data.DataRow pDataRow)
        {
            return GetDataTableFromDataRow(new System.Data.DataRow[] { pDataRow });
        }

        /// <summary>
        /// 依据指定的DataRow数组，生成一个DataTable
        /// </summary>
        /// <param name="pDataRows">指定的DataRow数组</param>
        /// <returns>获取的DataTable</returns>
        public static System.Data.DataTable GetDataTableFromDataRow(System.Data.DataRow[] pDataRows)
        {
            System.Data.DataTable dtRet = null;
            if (pDataRows != null && pDataRows.Length > 0)
            {
                dtRet = pDataRows[0].Table.Clone();
                dtRet.BeginLoadData();
                foreach (System.Data.DataRow drRow in pDataRows)
                {
                    dtRet.ImportRow(drRow);
                }
                dtRet.EndLoadData();
            }
            return dtRet;
        }

        #endregion

        #region DataTable转XML     XML转DataTable
        /// <summary>
        /// 将DataTable转化为XML字符串
        /// </summary>
        /// <param name="inDt">传入DataTable（带TableName）</param>
        /// <returns>返回XML字符串</returns>
        public static string Transfer_DataTable_To_XML(System.Data.DataTable inDt)
        {
            return Transfer_DataTable_To_XML(inDt, true);
        }
        /// <summary>
        /// 将DataTable转化为XML字符串
        /// </summary>
        /// <param name="inDt">传入DataTable（带TableName）</param>
        /// <param name="pIsWithoutSchema">是否带Schema结构</param>
        /// <returns>返回XML字符串</returns>
        public static string Transfer_DataTable_To_XML(System.Data.DataTable inDt, bool pIsWithoutSchema)
        {
            string rtnXML = "";
            if (inDt != null && inDt.Rows.Count > 0)
            {
                System.Xml.XmlDocument xmlDom = new System.Xml.XmlDocument();
                System.Data.DataSet xmlDS = new System.Data.DataSet("XMLInfo");
                xmlDS.Tables.Add(inDt.Copy());
                System.IO.StringWriter sw2 = new System.IO.StringWriter();
                if (pIsWithoutSchema)
                {
                    xmlDS.WriteXml(sw2, System.Data.XmlWriteMode.WriteSchema);
                }
                else
                {
                    xmlDS.WriteXml(sw2);
                }
                xmlDom.LoadXml(sw2.ToString());
                rtnXML = xmlDom.InnerXml;
            }
            return rtnXML;
        }
        /// <summary>
        /// 读取数据表的架构XML
        /// </summary>
        /// <param name="pDt"></param>
        /// <returns></returns>
        public static string GetDataTableStruture(System.Data.DataTable pDt)
        {
            string rtnXML = "";
            if (pDt.Rows.Count > 0)
            {
                pDt.Rows.Clear();
            }
            System.Xml.XmlDocument xmlDom = new System.Xml.XmlDocument();
            System.Data.DataSet xmlDS = new System.Data.DataSet("XMLInfo");
            xmlDS.Tables.Add(pDt.Copy());
            System.IO.StringWriter sw2 = new System.IO.StringWriter();
            xmlDS.WriteXml(sw2, System.Data.XmlWriteMode.WriteSchema);
            xmlDom.LoadXml(sw2.ToString());
            rtnXML = xmlDom.InnerXml;
            return rtnXML;
        }

        /// <summary>
        /// 将DataTable转化为XML字符串（将每列值都做为行属性处理）
        /// </summary>
        /// <param name="inDt"></param>
        /// <returns></returns>
        public static string Transfer_DataTable_To_LineXML(System.Data.DataTable inDt)
        {
            string rtnXML = string.Empty;
            StringBuilder sbXML = new StringBuilder();
            if (inDt != null && inDt.Rows.Count > 0)
            {
                sbXML.Append("<root>");
                for (int i = 0; i < inDt.Rows.Count; i++)
                {
                    sbXML.Append("<").Append(inDt.TableName);
                    for (int j = 0; j < inDt.Columns.Count; j++)
                    {
                        if (!string.IsNullOrEmpty(inDt.Rows[i][j].ToString().Trim()))
                        {
                            sbXML.Append(" ").Append(inDt.Columns[j].ColumnName).Append("=\"").Append(GetXMLValue(inDt.Rows[i][j].ToString()).Trim()).Append("\"");
                        }
                    }
                    sbXML.Append(" />");
                }
                sbXML.Append("</root>");
                rtnXML = sbXML.ToString();
            }
            return rtnXML;
        }
        /// <summary>
        /// 将DataTable转化为XML字符串（将每列值都做为行属性处理）
        /// </summary>
        /// <param name="inDt"></param>
        /// <returns></returns>
        public static string Transfer_DataRow_To_LineXML(System.Data.DataTable inDt)
        {
            string rtnXML = string.Empty;
            StringBuilder sbXML = new StringBuilder();
            if (inDt != null && inDt.Rows.Count > 0)
            {
                sbXML.Append("<root>");
                for (int i = 0; i < inDt.Rows.Count; i++)
                {
                    sbXML.Append("<").Append(inDt.TableName);
                    for (int j = 0; j < inDt.Columns.Count; j++)
                    {
                        if (!string.IsNullOrEmpty(inDt.Rows[i][j].ToString().Trim()))
                        {
                            sbXML.Append(" ").Append(inDt.Columns[j].ColumnName).Append("=\"").Append(inDt.Rows[i][j].ToString().Trim()).Append("\"");
                        }
                    }
                    sbXML.Append(" />");
                }
                sbXML.Append("</root>");
                rtnXML = sbXML.ToString();
            }
            return rtnXML;
        }

        /// <summary>
        /// 将DataTable转化为简化版XML字符串
        /// </summary>
        /// <param name="inDt">数据表</param>
        /// <returns></returns>
        public static string[] Transfer_DataTable_To_SimpleXML(System.Data.DataTable inDt)
        {
            return Transfer_DataTable_To_SimpleXML(inDt, false);
        }

        /// <summary>
        /// 将DataTable转化为简化版XML字符串
        /// </summary>
        /// <param name="inDt">数据表</param>
        /// <param name="pIsUnAuto">是否手动</param>
        /// <returns></returns>
        public static string[] Transfer_DataTable_To_SimpleXML(System.Data.DataTable inDt, bool pIsUnAuto)
        {
            string[] rtnArr = new string[] { "", "" };
            System.Data.DataTable pDt = new DataTable(inDt.TableName);
            if (inDt.Columns.Count > 0)
            {
                string strColumns = "";
                for (int i = 0; i < inDt.Columns.Count; i++)
                {
                    strColumns += "<A" + inDt.Columns[i].ColumnName.ToLower() + ">C" + (i + 1).ToString() + "</A" + inDt.Columns[i].ColumnName.ToLower() + ">";
                    inDt.Columns[i].ColumnName = "C" + (i + 1).ToString();
                    if (inDt.Columns[i].DataType == System.Type.GetType("System.DateTime"))
                    {
                        pDt.Columns.Add(inDt.Columns[i].ColumnName, System.Type.GetType("System.String"));
                    }
                    else
                    {
                        pDt.Columns.Add(inDt.Columns[i].ColumnName, inDt.Columns[i].DataType);
                    }
                }
                rtnArr[1] = strColumns;
                //复制表格
                for (int i = 0; i < inDt.Rows.Count; i++)
                {
                    DataRow drNew = pDt.NewRow();
                    for (int j = 0; j < inDt.Columns.Count; j++)
                    {
                        if (inDt.Columns[j].DataType == System.Type.GetType("System.DateTime"))
                        {
                            if (!string.IsNullOrEmpty(inDt.Rows[i][j].ToString()))
                            {
                                drNew[j] = CDate(inDt.Rows[i][j].ToString()).ToShortDateString();
                            }
                        }
                        else
                        {
                            drNew[j] = inDt.Rows[i][j];
                        }
                    }
                    pDt.Rows.Add(drNew);
                }
            }
            if (pIsUnAuto)
            {
                rtnArr[0] = Transfer_DataTable_To_XML_NoAuto(pDt);
            }
            else
            {
                rtnArr[0] = Transfer_DataTable_To_XML(pDt, false);
            }
            pDt.Dispose();
            inDt.Dispose();
            return rtnArr;
        }

        /// <summary>
        /// 手动拼接 将DataTable转化为XML字符串
        /// </summary>
        /// <param name="pDt"></param>
        /// <returns></returns>
        public static string Transfer_DataTable_To_XML_NoAuto(DataTable pDt)
        {
            string rtnXML = string.Empty;
            if (pDt != null && pDt.Rows.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("<XMLInfo>");
                for (int i = 0; i < pDt.Rows.Count; i++)
                {
                    sb.Append("<" + pDt.TableName + ">");
                    for (int j = 0; j < pDt.Columns.Count; j++)
                    {
                        if (string.IsNullOrEmpty(pDt.Rows[i][j].ToString()))
                        {
                            sb.Append("<").Append(pDt.Columns[j].ColumnName).Append(" />");
                        }
                        else
                        {
                            string strVal = pDt.Rows[i][j].ToString();
                            sb.Append("<").Append(pDt.Columns[j].ColumnName).Append(">");
                            if (strVal.Contains("<") || strVal.Contains(">") || strVal.Contains("&") || strVal.Contains("%"))
                            {
                                sb.Append("<![CDATA[");
                                sb.Append(strVal);
                                sb.Append("]]>");
                            }
                            else
                            {
                                sb.Append(strVal);
                            }
                            sb.Append("</").Append(pDt.Columns[j].ColumnName).Append(">");
                        }
                    }
                    sb.Append("</" + pDt.TableName + ">");
                }
                sb.Append("</XMLInfo>");
                rtnXML = sb.ToString();
            }
            return rtnXML;
        }

        /// <summary>
        /// 将XML字符串转化为DataTable
        /// </summary>
        /// <param name="xmlStr">传入XML字符串</param>
        /// <returns>返回DataTable</returns>
        public static System.Data.DataTable Transfer_XML_To_DataTable(string xmlStr)
        {
            System.Data.DataTable rtnDT = null;
            if (!string.IsNullOrEmpty(xmlStr))
            {
                try
                {
                    System.IO.StringReader sr = new System.IO.StringReader(xmlStr);
                    System.Data.DataSet loadDt = new System.Data.DataSet();
                    //loadDt.ReadXml(sr, System.Data.XmlReadMode.ReadSchema);
                    if (loadDt == null || loadDt.Tables.Count == 0)
                    {
                        loadDt.ReadXml(sr);
                    }
                    if (loadDt.Tables.Count == 1)
                    {
                        rtnDT = loadDt.Tables[0].Copy();
                    }
                }
                catch (System.Exception ex)
                {
                    throw ex;
                }
            }
            return rtnDT;
        }

        /// <summary>
        /// 转换Dataset到xml字符串
        /// </summary>
        /// <param name="inDs"></param>
        /// <returns></returns>
        public static string Transfer_DataSet_To_XML(System.Data.DataSet inDs)
        {
            string rtnXML = "";
            if (inDs != null && inDs.Tables.Count > 0)
            {
                if (string.IsNullOrEmpty(inDs.DataSetName)) inDs.DataSetName = "XMLInfo";
                System.IO.StringWriter sw2 = new System.IO.StringWriter();
                inDs.WriteXml(sw2, System.Data.XmlWriteMode.WriteSchema);
                rtnXML = sw2.ToString();
            }
            return rtnXML;
        }

        /// <summary>
        /// 转换XML到DataSet
        /// </summary>
        /// <param name="pXMLStr"></param>
        /// <returns></returns>
        public static DataSet Transfer_XML_To_DataSet(string pXMLStr)
        {
            System.Data.DataSet rtnDs = new DataSet();
            if (!string.IsNullOrEmpty(pXMLStr))
            {
                try
                {
                    System.IO.StringReader sr = new System.IO.StringReader(pXMLStr);
                    rtnDs.ReadXml(sr, System.Data.XmlReadMode.ReadSchema);
                    if (rtnDs == null || rtnDs.Tables.Count == 0)
                    {
                        rtnDs.ReadXml(sr);
                    }
                }
                catch (System.Exception ex)
                {
                    throw ex;
                }
            }
            return rtnDs;
        }

        /// <summary>
        /// 获取的电话号码类型
        /// </summary>
        /// <param name="pPhoneNumber">电话号码</param>
        /// <returns>0 为手机号码  1为电话号码</returns>
        public static string GetTelType(string pPhoneNumber)
        {
            string strRet = "1";
            string[] strTemp = pPhoneNumber.Split('-');
            if (strTemp.Length >= 2)
            {
                pPhoneNumber = strTemp[1];
            }
            if (pPhoneNumber.Length >= 11)
            {
                strRet = "0";
            }
            return strRet;
        }

        /// <summary>
        /// 依据指定的值，获取XML对应字符串
        /// </summary>
        /// <param name="pValue">指定的值</param>
        /// <returns>获取的XML对应字符串</returns>
        public static string GetXMLValue(string pValue)
        {
            string strRet = pValue;
            if (!System.String.IsNullOrEmpty(pValue))
            {
                if (SPECIAL_XML_STRING != null && SPECIAL_XML_STRING.Length > 0 && SPECIAL_XML_STRING_REPLACED != null && SPECIAL_XML_STRING_REPLACED.Length > 0)
                {
                    for (int i = 0; i < SPECIAL_XML_STRING.Length; i++)
                    {
                        if (!System.String.IsNullOrEmpty(SPECIAL_XML_STRING[i]) && pValue.Contains(SPECIAL_XML_STRING[i]) && SPECIAL_XML_STRING_REPLACED.Length > i)
                        {
                            strRet = strRet.Replace(SPECIAL_XML_STRING[i], SPECIAL_XML_STRING_REPLACED[i]);
                        }
                    }
                }
            }
            return strRet;
        }
        #endregion

        #region [加密方法]
        /// <summary>
        /// 加密方法
        /// </summary>
        /// <param name="Source">待加密的串</param>
        /// <returns>经过加密的串</returns>
        public static string Encrypto(string Source)
        {
            byte[] bt = UTF8Encoding.UTF8.GetBytes(Source);//UTF8需要对Text的引用
            MD5CryptoServiceProvider objMD5;
            objMD5 = new MD5CryptoServiceProvider();
            byte[] output = objMD5.ComputeHash(bt);

            string[] password = BitConverter.ToString(output).Split(new char[] { '-' });
            string returnValue = "";
            for (int index = 0; index < password.Length; index++)
                returnValue += password[index];
            returnValue = returnValue.ToUpper();
            return returnValue;
        }
        #endregion

        #region 根据出生日期计算年龄
        public static int GetAge(string pBirthday)
        {
            int result = 0;
            if (pBirthday.Length > 0)
            {
                int m_Y1 = DateTime.Parse(pBirthday).Year;
                int m_Y2 = DateTime.Now.Year;
                int m_Age = m_Y2 - m_Y1;
                result = m_Age;
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 获取星期一的日期
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static DateTime GetMonday(DateTime dt)
        {
            if (dt.DayOfWeek == DayOfWeek.Sunday)
                return dt.AddDays(-6);
            else
                return dt.AddDays(1 - (int)dt.DayOfWeek);
        }

        /// <summary>
        /// 构造并返回班次Datatable
        /// </summary>
        /// <returns></returns>
        public static DataTable GetBanCi()
        {
            DataTable dtBANCI = new DataTable();
            dtBANCI.Columns.Add(new DataColumn("ITEM_ID"));
            dtBANCI.Columns.Add(new DataColumn("ITEM_NAME"));

            DataRow row = dtBANCI.NewRow();
            row["ITEM_ID"] = "0";
            row["ITEM_NAME"] = " 全部";
            dtBANCI.Rows.Add(row);

            row = dtBANCI.NewRow();
            row["ITEM_ID"] = "1";
            row["ITEM_NAME"] = "上午";
            dtBANCI.Rows.Add(row);

            row = dtBANCI.NewRow();
            row["ITEM_ID"] = "2";
            row["ITEM_NAME"] = "下午";
            dtBANCI.Rows.Add(row);

            row = dtBANCI.NewRow();
            row["ITEM_ID"] = "3";
            row["ITEM_NAME"] = "晚班";
            dtBANCI.Rows.Add(row);

            row = dtBANCI.NewRow();
            row["ITEM_ID"] = "4";
            row["ITEM_NAME"] = "急诊";
            dtBANCI.Rows.Add(row);
            return dtBANCI;
        }

        /// <summary>
        /// 通过分钟计算小时
        /// </summary>
        /// <param name="pMinute">分钟</param>
        /// <returns></returns>
        public static string GetHoursByMinute(string pMinute)
        {
            decimal Minute = CDecimal(pMinute) / 60;
            return Minute.ToString();
        }

        /// <summary>
        /// 通过小时计算分钟
        /// </summary>
        /// <param name="pMinute">分钟</param>
        /// <returns></returns>
        public static string GetMinuteByHours(string pHours)
        {
            decimal Hours = CDecimal(pHours) * 60;
            return Hours.ToString();
        }

        #region dataTable转换成Json带返回是否成功标记
        public static string DataTableToJsonBySuccess(DataTable dt)
        {
            StringBuilder jsonBuilder = new StringBuilder();
            if (dt != null && dt.Rows.Count > 0)
            {

                jsonBuilder.Append("{\"SUCCESS\":\"TRUE\",\"");
                jsonBuilder.Append(dt.TableName);
                jsonBuilder.Append("\":[");
                // jsonBuilder.Append("[");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    jsonBuilder.Append("{");
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        jsonBuilder.Append("\"");
                        jsonBuilder.Append(dt.Columns[j].ColumnName);
                        jsonBuilder.Append("\":\"");
                        if (dt.Columns[j].DataType == Type.GetType("System.Int32") || dt.Columns[j].DataType == Type.GetType("System.Decimal") || dt.Columns[j].DataType == Type.GetType("System.Double"))
                        {
                            if (string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                            {
                                jsonBuilder.Append("0");
                            }
                            else
                            {
                                jsonBuilder.Append(dt.Rows[i][j].ToString());
                            }
                        }
                        //else if (dt.Columns[j].DataType == Type.GetType("System.DateTime"))
                        //{
                        //    jsonBuilder.Append(((DateTime)dt.Rows[i][j]).ToString("yyyy/MM/dd HH:mm"));
                        //}
                        else
                        {
                            jsonBuilder.Append(dt.Rows[i][j].ToString());
                        }
                        jsonBuilder.Append("\",");
                    }
                    jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
                    jsonBuilder.Append("},");
                }
                jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
                jsonBuilder.Append("]");
                jsonBuilder.Append("}");
            }
            else
            {
                return "{\"SUCCESS\":\"FALSE\"}";
            }
            return jsonBuilder.ToString();
        }

        public static string DataTableToJsonBySuccess(DataTable dt, bool formateDateTime)
        {
            StringBuilder jsonBuilder = new StringBuilder();
            if (dt != null && dt.Rows.Count > 0)
            {

                jsonBuilder.Append("{\"SUCCESS\":\"TRUE\",\"");
                jsonBuilder.Append(dt.TableName);
                jsonBuilder.Append("\":[");
                // jsonBuilder.Append("[");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    jsonBuilder.Append("{");
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        jsonBuilder.Append("\"");
                        jsonBuilder.Append(dt.Columns[j].ColumnName);
                        jsonBuilder.Append("\":\"");                       

                        if (dt.Columns[j].DataType == Type.GetType("System.Int32") || dt.Columns[j].DataType == Type.GetType("System.Decimal") || dt.Columns[j].DataType == Type.GetType("System.Double"))
                        {
                            if (string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                            {
                                jsonBuilder.Append("0");
                            }
                            else
                            {
                                jsonBuilder.Append(dt.Rows[i][j].ToString());
                            }
                        }    
                        else if(formateDateTime && dt.Columns[j].DataType == Type.GetType("System.DateTime"))
                        {
                            jsonBuilder.Append(((DateTime)dt.Rows[i][j]).ToString("yyyy/M/d HH:mm:ss"));
                        }
                        else
                        {
                            jsonBuilder.Append(dt.Rows[i][j].ToString());
                        }
                        jsonBuilder.Append("\",");
                    }
                    jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
                    jsonBuilder.Append("},");
                }
                jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
                jsonBuilder.Append("]");
                jsonBuilder.Append("}");
            }
            else
            {
                return "{\"SUCCESS\":\"FALSE\"}";
            }
            return jsonBuilder.ToString();
        }
        #endregion

        #region dataTable转换成Json格式
        /// <summary>  
        /// dataTable转换成Json格式  
        /// </summary>  
        /// <param name="dt"></param>  
        /// <returns></returns>  
        public static string DataTableToJson(DataTable dt)
        {
            StringBuilder jsonBuilder = new StringBuilder();
            jsonBuilder.Append("{\"");
            jsonBuilder.Append(dt.TableName);
            jsonBuilder.Append("\":[");
            //    jsonBuilder.Append("[");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                jsonBuilder.Append("{");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    jsonBuilder.Append("\"");
                    jsonBuilder.Append(dt.Columns[j].ColumnName);
                    jsonBuilder.Append("\":\"");
                    jsonBuilder.Append(dt.Rows[i][j].ToString());
                    jsonBuilder.Append("\",");
                }
                jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
                jsonBuilder.Append("},");
            }
            jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
            jsonBuilder.Append("]");
            jsonBuilder.Append("}");
            return jsonBuilder.ToString();
        }

        #endregion dataTable转换成Json格式

        #region dataTable转换成xml
        /// <summary> 
        /// 序列化DataTable 
        /// </summary> 
        /// <param name="pDt">包含数据的DataTable</param> 
        /// <returns>序列化的DataTable</returns> 
        public static string DataTableToXml(DataTable pDt)
        {
            StringBuilder sb = new StringBuilder();
            XmlWriter writer = XmlWriter.Create(sb);
            XmlSerializer serializer = new XmlSerializer(typeof(DataTable));
            serializer.Serialize(writer, pDt);
            writer.Close();
            return sb.ToString();
        }
        #endregion dataTable转换成xml

        #region dataTable转换成object
        public static List<T> ConvertTableToObject<T>(DataTable t) where T : new()
        {
            List<T> list = new List<T>();
            foreach (DataRow row in t.Rows)
            {
                T obj = ConvertToObject<T>(row);
                list.Add(obj);
            }

            return list;
        }

        /// <summary>  
        /// 将DataRow转换成object  
        /// </summary>  
        /// <typeparam name="T"></typeparam>  
        /// <param name="row"></param>  
        /// <returns></returns>  
        public static T ConvertToObject<T>(DataRow row) where T : new()
        {
            object obj = new T();
            if (row != null)
            {
                DataTable t = row.Table;
                GetObject(t.Columns, row, obj);
            }
            if (obj != null && obj is T)
                return (T)obj;
            else
                return default(T);

        }

        /// <summary>
        /// 根据dr类型得到对象类型
        /// </summary>
        /// <param name="cols"></param>
        /// <param name="dr"></param>
        /// <param name="obj"></param>
        private static void GetObject(DataColumnCollection cols, DataRow dr, Object obj)
        {
            Type t = obj.GetType();

            PropertyInfo[] props = t.GetProperties();
            foreach (PropertyInfo pro in props)
            {
                if (cols.Contains(pro.Name))
                {
                    pro.SetValue(obj,
                        dr[pro.Name] == DBNull.Value ? null : dr[pro.Name],
                        null);
                }
            }
        }
        #endregion dataTable转换成object

        #region 字符串转换成Json带是否成功标记

        /// <summary>
        /// 字符串转换成Json带是否成功标记
        /// </summary>
        /// <param name="result"></param>
        /// <param name="success"></param>
        /// <returns></returns>
        public static string StringToJsonBySuccess(string result, bool success)
        {
            if (success)
            {
                result = "{\"SUCCESS\":\"TRUE\",\"DATA\":\"" + result + "\"}";
            }
            else
            {
                result = "{\"SUCCESS\":\"FALSE\"}";
            }
            return result;
        }

        #endregion
    }
}
