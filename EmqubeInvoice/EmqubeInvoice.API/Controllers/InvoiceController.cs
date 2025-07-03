using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Net.Http;
using System.Web.Http;

using EmqubeInvoice.Interface;
using EmqubeInvoice.Entity;
using EmqubeInvoice.BL;
using System.Web.Http.Cors;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using System.IO;
using iTextSharp.text.html.simpleparser;
using WebApplication2.Models;
using emQubeLibrary;

namespace EmqubeInvoice.API.Controllers
{

    //[EnableCors(origins: "http://localhost:4200", headers: "*", methods: "*")]
    public class InvoiceController : ApiController
    {
        public IInvoiceService iInvoice { get; set; }
        public ICommonService iCommon { get; set; }
        //        [HttpPost]
        //        public IList<ProductModel> GetProducts()
        //        {
        //            iInvoice = new InvoiceService();
        //            IList<ProductModel> lstGetProduct = new List<ProductModel>();
        //            lstGetProduct = iInvoice.GetProducts();
        //            return lstGetProduct;
        //        }

        [HttpPost]
        public IList<CustomerListModel> GetCustomerList([FromBody] int? customerId)
        {
            iInvoice = new InvoiceService();
            IList<CustomerListModel> lstGetCustomers = new List<CustomerListModel>();
            lstGetCustomers = iInvoice.GetCustomerList(customerId);
            return lstGetCustomers;
        }

        [HttpPost]
        public CustomerModel GetCustomer([FromBody] int? customerId)
        {
            iInvoice = new InvoiceService();
            var getCustomers = new CustomerModel();
            getCustomers = iInvoice.GetCustomer(customerId);
            return getCustomers;
        }

        [HttpPost]
        public InvoiceMessage AddCustomer([FromBody]CustomerModel customerModel)
        {
            InvoiceMessage message = null;
            try
            {
                iInvoice = new InvoiceService();
                iInvoice.AddCustomer(customerModel);
                var commonService = new EmqubeCommonService();
                var error = commonService.GetMessage(3);
                message = new InvoiceMessage()
                {
                    Code = error.MsgId,
                    MessageTypeValue = error.MessageTypeValue,
                    Text = error.ErrorMessageText
                };
            }
            catch (Exception ex)
            {
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }

            return message;

        }




        [HttpPost]
        public InvoiceMessage AddPayment([FromBody] PaymentModel paymentModel)
        {

            InvoiceMessage message = null;
            try
            {
                iInvoice = new InvoiceService();
                iInvoice.AddPayment(paymentModel);
                var commonService = new EmqubeCommonService();
                var error = commonService.GetMessage(3);

                message = new InvoiceMessage()
                {
                    Code = error.MsgId,
                    MessageTypeValue = error.MessageTypeValue,
                    Text = error.ErrorMessageText
                };
            }
            catch (Exception ex)
            {
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }

            return message;
        }

        [HttpPost]
        public IList<InvoiceModel> GetInvoicesList([FromBody] int? TaxInvoiceId)
        {
            iInvoice = new InvoiceService();
            IList<InvoiceModel> lstGetCustomers = new List<InvoiceModel>();
            lstGetCustomers = iInvoice.GetInvoices(TaxInvoiceId);
            return lstGetCustomers;
        }




        [HttpPost]
        public List<int?> getInvoiceYear()
        {
            iInvoice = new InvoiceService();
            List<int?> lstGetCustomers = new List<int?>();
            lstGetCustomers = iInvoice.getInvoiceYear();
            return lstGetCustomers;
        }
        [HttpPost]
        public IList<QuoteModel> GetQuotesList([FromBody] int? TaxInvoiceId)
        {
            iInvoice = new InvoiceService();
            IList<QuoteModel> lstGetCustomers = new List<QuoteModel>();
            lstGetCustomers = iInvoice.GetQuotes(TaxInvoiceId);
            return lstGetCustomers;
        }
        [HttpPost]
        public IList<InvoiceListModel> GetInvoiceList()
        {
            iInvoice = new InvoiceService();
            IList<InvoiceListModel> lstGetCustomers = new List<InvoiceListModel>();
            lstGetCustomers = iInvoice.GetInvoiceList();
            return lstGetCustomers;
        }
        [HttpPost]
        public IList<QuoteListModel> GetQuoteList()
        {
            iInvoice = new InvoiceService();
            IList<QuoteListModel> lstGetQuoteList = new List<QuoteListModel>();
            lstGetQuoteList = iInvoice.GetQuoteList();
            return lstGetQuoteList;
        }
        [HttpPost]
        public IList<QuoteRevisionModel> getQuoteRevisions([FromBody] int? TaxInvoiceId)
        {
            iInvoice = new InvoiceService();
            IList<QuoteRevisionModel> lstGetCustomers = new List<QuoteRevisionModel>();
            lstGetCustomers = iInvoice.getQuoteRevisions(TaxInvoiceId);
            return lstGetCustomers;
        }
        

        [HttpPost]
        public InvoiceMessage AddUpdateInvoive([FromBody]InvoiceModel invoiceModel)
        {
            InvoiceMessage message = null;
            try
            {
                iInvoice = new InvoiceService();
                InvoiceModel invoiceData = iInvoice.AddUpdateInvoice(invoiceModel);
                var commonService = new EmqubeCommonService();
                var error = commonService.GetMessage(3);
                message = new InvoiceMessage()
                {
                    Code = error.MsgId,
                    MessageTypeValue = error.MessageTypeValue,
                    Text = error.ErrorMessageText
                };
            }
            catch (Exception ex)
            {
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }

            return message;
        }

        [HttpPost]
        public InvoiceMessage AddUpdateQuote([FromBody]QuoteModel invoiceModel)
        {
            InvoiceMessage message = null;
            try
            {
                iInvoice = new InvoiceService();
                QuoteModel invoiceData = iInvoice.AddUpdateQuote(invoiceModel);
                var commonService = new EmqubeCommonService();
                var error = commonService.GetMessage(3);
                message = new InvoiceMessage()
                {
                    Code = error.MsgId,
                    MessageTypeValue = error.MessageTypeValue,
                    Text = error.ErrorMessageText
                };
            }
            catch (Exception ex)
            {
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }

            return message;
        }

        

            [HttpPost]
        public string GenerateQuote([FromBody] int? TaxInvoiceId)
        {
            try
            {
                iInvoice = new InvoiceService();
                IList<InvoiceModel> lstGetCustomers = new List<InvoiceModel>();
                string FileName = iInvoice.GenerateQuote(TaxInvoiceId ?? 0);
                return FileName;
            }

            catch (Exception Ex)
            {
                ErrorLoging.LogErrorInLogFile(Ex);
                return Ex.ToString();

            }
        }


              [HttpPost]
        public IList<QuoteModel> getCustomerQuote([FromBody] int? CustomerId)
        {

            IList<QuoteModel> lstGetCustomers = new List<QuoteModel>();

            try
            {
                iInvoice = new InvoiceService();
                lstGetCustomers = iInvoice.getCustomerQuote(CustomerId);
                return lstGetCustomers;
            }

            catch (Exception Ex)
            {
                ErrorLoging.LogErrorInLogFile(Ex);
               
            }
            return lstGetCustomers;
        }

        [HttpPost]
        public string GenerateInvoice([FromBody] int? TaxInvoiceId)
        {
            try
            {
                iInvoice = new InvoiceService();
                IList<InvoiceModel> lstGetCustomers = new List<InvoiceModel>();
                string FileName = iInvoice.GenerateInvoice(TaxInvoiceId ?? 0);
                return FileName;
            }

            catch (Exception Ex)
            {
                ErrorLoging.LogErrorInLogFile(Ex);
                return Ex.ToString();

            }
        }

        //        [HttpPost]
        //        public IList<ExecutiveModel> GetExecutives()
        //        {
        //            iInvoice = new InvoiceService();
        //            IList<ExecutiveModel> lstGetExecutives = new List<ExecutiveModel>();
        //            lstGetExecutives = iInvoice.GetExecutives();
        //            return lstGetExecutives;
        //        }

        //        [HttpPost]
        //        public IList<CurrencyModel> GetCurrencies()
        //        {
        //            iInvoice = new InvoiceService();
        //            IList<CurrencyModel> lstGetCurrency = new List<CurrencyModel>();
        //            lstGetCurrency = iInvoice.GetCurrencies();
        //            return lstGetCurrency;
        //        }

        //        [HttpPost]
        //        public IList<ParameterModel> GetParameters()
        //        {
        //            iInvoice = new InvoiceService();
        //            IList<ParameterModel> lstGetParameter = new List<ParameterModel>();
        //            lstGetParameter = iInvoice.GetParameters();
        //            return lstGetParameter;
        //        }

        //        [HttpPost]
        //        public IList<ParameterTypeModel> GetParameterTypes()
        //        {
        //            iInvoice = new InvoiceService();
        //            IList<ParameterTypeModel> lstGetParameterType = new List<ParameterTypeModel>();
        //            lstGetParameterType = iInvoice.GetParameterTypes();
        //            return lstGetParameterType;
        //        }

        //        [HttpPost]
        //        public IList<InvoiceModel> GetInvoices()
        //        {
        //            iInvoice = new InvoiceService();
        //            IList<InvoiceModel> lstGetInvoice = new List<InvoiceModel>();
        //            lstGetInvoice = iInvoice.GetInvoices();
        //            return lstGetInvoice;
        //        }

        //        [HttpPost]
        //        public IList<InvoiceDetailModel> GetInvoiceDetail([FromBody] short invoiceId)
        //        {
        //            iInvoice = new InvoiceService();
        //            IList<InvoiceDetailModel> lstGetInvoiceDetails = new List<InvoiceDetailModel>();
        //            lstGetInvoiceDetails = iInvoice.GetInvoiceDetails(invoiceId);
        //            return lstGetInvoiceDetails;
        //        }


        //        [HttpPost]
        //        public InvoiceModel GetInvoice([FromBody] short invoiceId)
        //        {
        //            iInvoice = new InvoiceService();
        //            InvoiceModel invoiceModel = new InvoiceModel();
        //            invoiceModel = iInvoice.GetInvoice(invoiceId);

        //            return invoiceModel;
        //        }

        //        [HttpPost]
        //        public CustomerModel GetCustomer([FromBody] short customerId)
        //        {
        //            iInvoice = new InvoiceService();
        //            CustomerModel customerModel = new CustomerModel();
        //            customerModel = iInvoice.GetCustomer(customerId);

        //            return customerModel;
        //        }

        //        [HttpPost]
        //        public CurrencyModel GetCurrency([FromBody] short currencyId)
        //        {
        //            iInvoice = new InvoiceService();
        //            CurrencyModel currencyModel = new CurrencyModel();
        //            currencyModel = iInvoice.GetCurrency(currencyId);

        //            return currencyModel;
        //        }


        //        [HttpPost]
        //        public string GetNewInvoiceNo()
        //        {
        //            string newInvoiceNo;

        //            iInvoice = new InvoiceService();
        //            newInvoiceNo = iInvoice.GetNewInvoiceNo();

        //            return newInvoiceNo;

        //        }




        //        [HttpPost]
        //        public void AddExecutive([FromBody]ExecutiveModel executiveModel)
        //        {
        //            iInvoice = new InvoiceService();

        //            iInvoice.AddExecutive(executiveModel);

        //        }


        //        [HttpPost]
        //        public void AddProduct([FromBody]ProductModel productModel)
        //        {
        //            iInvoice = new InvoiceService();

        //            iInvoice.AddProduct(productModel);

        //        }





        //        [HttpPost]
        //        public short AddInvoice([FromBody]InvoiceModel invoiceModel)
        //        {
        //            iInvoice = new InvoiceService();

        //            short invoiceId = iInvoice.AddInvoice(invoiceModel);

        //            return invoiceId;
        //        }

        //        [HttpPost]
        //        public void AddInvoiceDetails([FromBody]InvoiceDetailModel invoiceDetailModel)
        //        {
        //            iInvoice = new InvoiceService();

        //            iInvoice.AddInvoiceDetails(invoiceDetailModel);

        //        }


        //        [HttpPost]
        //        public void UpdateInvoiceDetails([FromBody]InvoiceDetailModel invoiceDetailModel, [FromBody] bool isDeleted)
        //        {
        //            iInvoice = new InvoiceService();

        //            iInvoice.UpdateInvoiceDetails(invoiceDetailModel, isDeleted);

        //        }



        //        [HttpPost]
        //        public string generatePDF([FromBody] short invoiceId)
        //        {

        //            invoiceId = 1427;

        //            iInvoice = new InvoiceService();

        //            InvoiceModel invoiceM = GetInvoice(invoiceId);
        //            IList<InvoiceDetailModel> invoiceDetailM = GetInvoiceDetail(invoiceId);


        //            if (invoiceM.CustomerId == null)
        //                invoiceM.CustomerId = 0;

        //            CustomerModel customerM = GetCustomer((short)invoiceM.CustomerId);

        //            CurrencyModel currencyM = GetCurrency((short)invoiceM.CurrencyId);



        //            //  string mDoc_Path = HelperManager.GetTagValue("Config.xml", "Document");
        //            //  string fullPath = mDoc_Path + "TestatorData" + caseId + ".pdf";
        //            long milliseconds = DateTimeOffset.Now.Ticks;
        //            string fullPath = HttpContext.Current.Server.MapPath("~/App_Data/"+ milliseconds +"invoice.pdf");


        //            var doc = new Document(PageSize.A4);
        //            try
        //            {
        //                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(fullPath, FileMode.Create));
        //                var mainTitleFont = FontFactory.GetFont("Arial", 18, Font.BOLD);
        //                var titleFont = FontFactory.GetFont("Arial", 16, Font.BOLD);
        //                var subTitleFont = FontFactory.GetFont("Arial", 14, Font.BOLD);
        //                var boldTableFont = FontFactory.GetFont("Arial", 10, Font.BOLD);
        //                var bodyFont = FontFactory.GetFont("Arial", 10, Font.NORMAL);
        //                Rectangle pageSize = writer.PageSize;
        //                BaseColor TabelHeaderBackGroundColor = WebColors.GetRGBColor("#EEEEEE");

        //                doc.Open();

        //                #region Top table
        //                PdfPTable headertable = new PdfPTable(1);
        //                headertable.WidthPercentage = 100;
        //                headertable.DefaultCell.Border = Rectangle.NO_BORDER;
        //                iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(HttpContext.Current.Server.MapPath("~/assets/emqube_logo.png"));
        //                logo.ScaleToFit(113, 42);
        //                headertable.SpacingAfter = 20;

        //                {
        //                    PdfPCell pdfCelllogo = new PdfPCell(logo);
        //                    pdfCelllogo.Border = Rectangle.NO_BORDER;
        //                    pdfCelllogo.HorizontalAlignment = 2;
        //                    headertable.AddCell(pdfCelllogo);

        //                }

        //                doc.Add(headertable);
        //                #endregion

        //                #region Invoice

        //                PdfPTable invoiceDetailTable = new PdfPTable(3);
        //                invoiceDetailTable.WidthPercentage = 100;
        //                invoiceDetailTable.SpacingAfter = 20;

        //                PdfPCell invoiceTitle = new PdfPCell(new Phrase("Invoice", mainTitleFont));
        //                invoiceTitle.VerticalAlignment = 1;
        //                invoiceTitle.Padding = 5;
        //                invoiceTitle.Colspan = 3;
        //                invoiceTitle.BorderColor = new BaseColor(System.Drawing.Color.Black);
        //                invoiceTitle.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
        //                invoiceTitle.BackgroundColor = TabelHeaderBackGroundColor;
        //                invoiceDetailTable.AddCell(invoiceTitle);



        //                PdfPCell invoiceAddressDetail = new PdfPCell();
        //                invoiceAddressDetail.BorderColor = new BaseColor(System.Drawing.Color.Black);
        //                invoiceAddressDetail.Colspan = 2;
        //                PdfPTable addressTable = new PdfPTable(1);
        //                addressTable.WidthPercentage = 100;
        //                PdfPCell addCell1 = new PdfPCell(new Phrase("Bill To", bodyFont));
        //                addCell1.Colspan = 1;
        //                addCell1.Border = 0;
        //                addressTable.AddCell(addCell1);

        //                PdfPCell addCell2 = new PdfPCell(new Phrase(customerM.CustomerName, bodyFont));
        //                addCell2.Colspan = 1;
        //                addCell2.Border = 0;
        //                addressTable.AddCell(addCell2);

        //                PdfPCell addCell3 = new PdfPCell(new Phrase(customerM.CustomerAddress, bodyFont));
        //                addCell3.Colspan = 1;
        //                addCell3.Border = 0;
        //                addressTable.AddCell(addCell3);


        //                addressTable.DefaultCell.Border = Rectangle.NO_BORDER;
        //                invoiceAddressDetail.AddElement(addressTable);

        //                invoiceDetailTable.AddCell(invoiceAddressDetail);

        //                PdfPCell dateDetail = new PdfPCell();

        //                dateDetail.BorderColor = new BaseColor(System.Drawing.Color.Black);
        //                dateDetail.Colspan = 1;
        //                PdfPTable dateTable = new PdfPTable(1);
        //                dateTable.WidthPercentage = 100;
        //                dateTable.DefaultCell.Border = Rectangle.NO_BORDER;
        //                dateTable.DefaultCell.Padding = 3;

        //                PdfPCell dateCell1 = new PdfPCell(new Phrase("No.: " + invoiceM.InvoiceNo, bodyFont));
        //                dateCell1.Colspan = 1;
        //                dateCell1.Border = 0;
        //                dateTable.AddCell(dateCell1);

        //                PdfPCell dateCell2 = new PdfPCell(new Phrase("Date: " + invoiceM.InvoiceDate, bodyFont));
        //                dateCell2.Colspan = 1;
        //                dateCell2.Border = 0;
        //                dateTable.AddCell(dateCell2);


        //                dateDetail.AddElement(dateTable);

        //                invoiceDetailTable.AddCell(dateDetail);

        //                PdfPCell attnDetail = new PdfPCell(new Phrase("Attn: " + customerM.ContactPerson, bodyFont));
        //                attnDetail.BorderColor = new BaseColor(System.Drawing.Color.Black);
        //                attnDetail.Padding = 3;
        //                attnDetail.Colspan = 2;
        //                invoiceDetailTable.AddCell(attnDetail);

        //                PdfPCell attnBlankDetail = new PdfPCell(new Phrase("", bodyFont));
        //                attnBlankDetail.Padding = 3;
        //                attnBlankDetail.BorderColor = new BaseColor(System.Drawing.Color.Black);
        //                attnBlankDetail.Colspan = 1;
        //                invoiceDetailTable.AddCell(attnBlankDetail);





        //                doc.Add(invoiceDetailTable);
        //                #endregion

        //                #region product Table
        //                PdfPTable itemTable = new PdfPTable(4);

        //                itemTable.HorizontalAlignment = 0;
        //                itemTable.WidthPercentage = 100;
        //                itemTable.SetWidths(new float[] { 10, 55, 15, 20 });  // then set the column's __relative__ widths
        //                itemTable.DefaultCell.Border = Rectangle.BOX;
        //                PdfPCell cell1 = new PdfPCell(new Phrase("Sr. No.", boldTableFont));
        //                cell1.BackgroundColor = TabelHeaderBackGroundColor;
        //                cell1.HorizontalAlignment = Element.ALIGN_CENTER;
        //                itemTable.AddCell(cell1);
        //                PdfPCell cell2 = new PdfPCell(new Phrase("Description", boldTableFont));
        //                cell2.Colspan = 2;
        //                cell2.BackgroundColor = TabelHeaderBackGroundColor;
        //                cell2.HorizontalAlignment = 0;
        //                itemTable.AddCell(cell2);
        //                PdfPCell cell3 = new PdfPCell(new Phrase("Amount", boldTableFont));
        //                cell3.BackgroundColor = TabelHeaderBackGroundColor;
        //                cell3.HorizontalAlignment = Element.ALIGN_CENTER;
        //                itemTable.AddCell(cell3);
        //                //foreach (DataRow row in dt.Rows)
        //                for (var k = 0; k < invoiceDetailM.Count; k++)
        //                {
        //                    PdfPCell numberCell = new PdfPCell(new Phrase((k + 1).ToString(), bodyFont));
        //                    numberCell.HorizontalAlignment = 1;
        //                    numberCell.PaddingLeft = 10f;

        //                    itemTable.AddCell(numberCell);

        //                    var _phrase = new Phrase();
        //                    _phrase.Add(new Chunk(invoiceDetailM[k].ProductNotes, bodyFont));
        //                    PdfPCell descCell = new PdfPCell(_phrase);
        //                    descCell.Colspan = 2;
        //                    descCell.HorizontalAlignment = 0;
        //                    descCell.PaddingLeft = 10f;

        //                    itemTable.AddCell(descCell);


        //                    int productAmt = (int)invoiceDetailM[k].Quantity * (int)invoiceDetailM[k].Rate;

        //                    var _amtphrase = new Phrase();
        //                    _amtphrase.Add(new Chunk(productAmt.ToString(), bodyFont));
        //                    PdfPCell amountCell = new PdfPCell(_amtphrase);
        //                    amountCell.HorizontalAlignment = 1;
        //                    amountCell.PaddingLeft = 10f;
        //                    itemTable.AddCell(amountCell);

        //                }

        //                if (invoiceDetailM.Count < 9) {
        //                    int cellCount = 9 - invoiceDetailM.Count;
        //                    for (var i = 0; i < cellCount; i++)
        //                    {
        //                        PdfPCell numberCell = new PdfPCell(new Phrase((" "), bodyFont));
        //                        numberCell.HorizontalAlignment = 1;
        //                        numberCell.PaddingLeft = 10f;

        //                        itemTable.AddCell(numberCell);

        //                        PdfPCell descCell = new PdfPCell(new Phrase((" "), bodyFont));
        //                        descCell.Colspan = 2;
        //                        descCell.HorizontalAlignment = 0;
        //                        descCell.PaddingLeft = 10f;

        //                        itemTable.AddCell(descCell);

        //                        PdfPCell amountCell = new PdfPCell(new Phrase((" "), bodyFont));
        //                        amountCell.HorizontalAlignment = 1;
        //                        amountCell.PaddingLeft = 10f;

        //                        itemTable.AddCell(amountCell);

        //                    }

        //                }




        //                PdfPCell grossAmtCell1 = new PdfPCell(new Phrase(""));
        //                grossAmtCell1.Border = Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER;
        //                itemTable.AddCell(grossAmtCell1);
        //                PdfPCell grossAmtStrCell = new PdfPCell(new Phrase("Item Total", boldTableFont));
        //                grossAmtStrCell.Colspan = 2;
        //                grossAmtStrCell.Border = Rectangle.TOP_BORDER;   //Rectangle.NO_BORDER; //Rectangle.TOP_BORDER;
        //                grossAmtStrCell.HorizontalAlignment = 2;
        //                itemTable.AddCell(grossAmtStrCell);

        //                PdfPCell grossAmtCell = new PdfPCell(new Phrase(invoiceM.InvoiceAmount.ToString(), boldTableFont));
        //                grossAmtCell.HorizontalAlignment = 1;
        //                itemTable.AddCell(grossAmtCell);

        //                string strAmt = "";
        //                    if (invoiceM.InvoiceAmount != null) {
        //                    int amt = (int)invoiceM.InvoiceAmount;
        //                    strAmt = amt.ToString(); }
        //                else {
        //                    strAmt = "0";
        //                }
        //                strAmt = IntegerToWords(strAmt);

        //                PdfPCell totalAmtCell1 = new PdfPCell(new Phrase(currencyM.CurrencyName + " " + strAmt, boldTableFont));
        //                totalAmtCell1.MinimumHeight = 30f;
        //                totalAmtCell1.VerticalAlignment = 1;
        //                totalAmtCell1.Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER;
        //                totalAmtCell1.Colspan = 2;

        //                itemTable.AddCell(totalAmtCell1);

        //                PdfPCell totalAmtStrCell = new PdfPCell(new Phrase("Grand Total", boldTableFont));
        //                totalAmtStrCell.MinimumHeight = 30f;
        //                totalAmtStrCell.VerticalAlignment = 1;
        //                totalAmtStrCell.Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER;

        //                totalAmtStrCell.HorizontalAlignment = 2;
        //                itemTable.AddCell(totalAmtStrCell);
        //                PdfPCell totalAmtCell = new PdfPCell(new Phrase(invoiceM.InvoiceAmount.ToString(), boldTableFont));
        //                totalAmtCell.MinimumHeight = 30f;
        //                totalAmtCell.HorizontalAlignment = 1;
        //                totalAmtCell.VerticalAlignment = 1;
        //                itemTable.AddCell(totalAmtCell);


        //                doc.Add(itemTable);


        //                #endregion

        //                #region terms area

        //                PdfPTable termsTable = new PdfPTable(4);
        //                termsTable.WidthPercentage = 100;

        //                PdfPCell termsLabel = new PdfPCell(new Phrase("Terms & Condition:", boldTableFont));
        //                termsLabel.Border = Rectangle.TOP_BORDER | Rectangle.LEFT_BORDER;
        //                termsLabel.Colspan = 1;
        //                termsTable.AddCell(termsLabel);



        //                string phraseTerm;
        //                if (invoiceM.PaymentTerms == null || invoiceM.PaymentTerms == "")
        //                {
        //                    phraseTerm = "This is a computer generated invoice and does not need any signature or seal.";
        //                }
        //                else
        //                {
        //                    phraseTerm = invoiceM.PaymentTerms;
        //                }

        //                PdfPCell termsText = new PdfPCell(new Phrase(phraseTerm, bodyFont));
        //                termsText.Border = Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER;
        //                termsText.Colspan = 3;
        //                termsText.VerticalAlignment = 2;
        //                termsTable.AddCell(termsText);

        //                PdfPCell payTermsLabel = new PdfPCell(new Phrase("Payment Terms:", boldTableFont));
        //                payTermsLabel.Border = Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER;
        //                payTermsLabel.Colspan = 1;
        //                termsTable.AddCell(payTermsLabel);


        //                string payPhraseTerm;
        //                if (invoiceM.Narration == null || invoiceM.Narration == "")
        //                {
        //                    payPhraseTerm = " ";
        //                }
        //                else
        //                {
        //                    payPhraseTerm = invoiceM.Narration;
        //                }

        //                PdfPCell payTermsText = new PdfPCell(new Phrase(payPhraseTerm, bodyFont));
        //                payTermsText.Border = Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER;
        //                payTermsText.Colspan = 3;
        //                termsTable.AddCell(payTermsText);

        //                doc.Add(termsTable);
        //                #endregion

        //                #region company detail
        //                PdfPTable companyDetailTable = new PdfPTable(2);
        //                companyDetailTable.WidthPercentage = 100;
        //                companyDetailTable.SpacingAfter = 10;

        //                PdfPCell footCellLeft1 = new PdfPCell(new Phrase("In Favour of: emQube LLC", bodyFont));
        //                footCellLeft1.Colspan = 1;
        //                footCellLeft1.PaddingTop = 10;
        //                footCellLeft1.Border = Rectangle.LEFT_BORDER;
        //                footCellLeft1.PaddingLeft = 3;
        //                companyDetailTable.AddCell(footCellLeft1);

        //                PdfPCell footCellRight1 = new PdfPCell(new Phrase("", bodyFont));
        //                footCellRight1.Colspan = 1;
        //                footCellRight1.PaddingTop = 10;
        //                footCellRight1.PaddingRight = 3;
        //                footCellRight1.Border = Rectangle.RIGHT_BORDER;
        //                companyDetailTable.AddCell(footCellRight1);

        //                PdfPCell footCellLeft2 = new PdfPCell(new Phrase("Remit to: EMQUBE LLC", bodyFont));
        //                footCellLeft2.Colspan = 1;
        //                footCellLeft2.PaddingLeft = 3;
        //                footCellLeft2.Border = Rectangle.LEFT_BORDER;
        //                companyDetailTable.AddCell(footCellLeft2);

        //                PdfPCell footCellRight2 = new PdfPCell(new Phrase("", bodyFont));
        //                footCellRight2.Colspan = 1;
        //                footCellRight2.PaddingRight = 3;
        //                footCellRight2.Border = Rectangle.RIGHT_BORDER;
        //                companyDetailTable.AddCell(footCellRight2);

        //                PdfPCell footCellLeft3 = new PdfPCell(new Phrase("A/C NO: 101 1105257001", bodyFont));
        //                footCellLeft3.Colspan = 1;
        //                footCellLeft3.PaddingLeft = 3;
        //                footCellLeft3.Border = Rectangle.LEFT_BORDER;
        //                companyDetailTable.AddCell(footCellLeft3);

        //                PdfPCell footCellRight3 = new PdfPCell(new Phrase("", bodyFont));
        //                footCellRight3.Colspan = 1;
        //                footCellRight3.PaddingRight = 3;
        //                footCellRight3.Border = Rectangle.RIGHT_BORDER;
        //                companyDetailTable.AddCell(footCellRight3);

        //                PdfPCell footCellLeft4 = new PdfPCell(new Phrase("Emirates NBD, AL RAS BRANCH, DUBAI UAE", bodyFont));
        //                footCellLeft4.Colspan = 1;
        //                footCellLeft4.PaddingLeft = 3;
        //                footCellLeft4.Border = Rectangle.LEFT_BORDER;
        //                companyDetailTable.AddCell(footCellLeft4);

        //                PdfPCell footCellRight4 = new PdfPCell(new Phrase("Mohammed Sutarwala", bodyFont));
        //                footCellRight4.Colspan = 1;
        //                footCellRight4.PaddingRight = 3;
        //                footCellRight4.HorizontalAlignment = 2;
        //                footCellRight4.Border = Rectangle.RIGHT_BORDER;
        //                companyDetailTable.AddCell(footCellRight4);

        //                PdfPCell footCellLeft5 = new PdfPCell(new Phrase("IBAN No: AE430260001011105257001", bodyFont));
        //                footCellLeft5.Colspan = 1;
        //                footCellLeft5.PaddingBottom = 10;
        //                footCellLeft5.PaddingLeft = 3;
        //                footCellLeft5.Border = Rectangle.BOTTOM_BORDER | Rectangle.LEFT_BORDER;
        //                companyDetailTable.AddCell(footCellLeft5);

        //                PdfPCell footCellRight5 = new PdfPCell(new Phrase("Authorized Signatory", bodyFont));
        //                footCellRight5.Colspan = 1;
        //                footCellRight5.PaddingRight = 3;
        //                footCellRight5.HorizontalAlignment = 2;
        //                footCellRight5.PaddingBottom = 10;
        //                footCellRight5.Border = Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER;
        //                companyDetailTable.AddCell(footCellRight5);



        //                doc.Add(companyDetailTable);
        //                #endregion



        //                #region footer
        //                PdfPTable footerTable = new PdfPTable(1);
        //                footerTable.WidthPercentage = 100;
        //                footerTable.SpacingAfter = 10;
        //                footerTable.DefaultCell.Border = Rectangle.NO_BORDER;

        //                PdfPCell nameCell = new PdfPCell(new Phrase("emQube LLC", boldTableFont));
        //                nameCell.Border = Rectangle.NO_BORDER;
        //                nameCell.HorizontalAlignment = 1;
        //                footerTable.AddCell(nameCell);

        //                PdfPCell addressCell = new PdfPCell(new Phrase("P.O. Box - 111248, Dubai, UAE",bodyFont));
        //                addressCell.Border = Rectangle.NO_BORDER;
        //                addressCell.HorizontalAlignment = 1;
        //                footerTable.AddCell(addressCell);

        //                PdfPCell address2Cell = new PdfPCell(new Phrase("#603 Khaleej Centre, Al Rolla Street, Bur Dubai. Tel: +971 4 3593570. www.emqube.com", bodyFont));
        //                address2Cell.Border = Rectangle.NO_BORDER;
        //                address2Cell.HorizontalAlignment = 1;
        //                footerTable.AddCell(address2Cell);

        //                footerTable.TotalWidth = doc.PageSize.Width - doc.LeftMargin;


        //                footerTable.WriteSelectedRows(0, -1, 0, 60,
        //                       writer.DirectContent);


        //                //doc.Add(footerTable);
        //                #endregion



        //                doc.Close();


        //                PdfReader reader = new PdfReader(fullPath);
        //                int count = reader.NumberOfPages;

        //                Rectangle mediabox = reader.GetPageSize(1);
        //                float pdfsize = 0;
        //                for (int p = 1; p <= count; p++) {
        //                    pdfsize = pdfsize + ((mediabox.Height) * count);
        //                }


        //                return fullPath;
        //            }
        //            catch (Exception e)
        //            {
        //                if (doc != null)
        //                    doc.Close();
        //            }


        //            return "";

        //        }

        //        public string IntegerToWords(string rawnumber)
        //        {
        //            int inputNum = 0;
        //            int dig1, dig2, dig3, level = 0, lasttwo, threeDigits;
        //            string dollars, cents;
        //            try
        //            {
        //                string[] Splits = new string[2];
        //                Splits = rawnumber.Split('.');   //notice that it is ' and not "
        //                inputNum = Convert.ToInt32(Splits[0]);

        //                //get inputNum as an int

        //                //dollars = Convert.ToString(inputNum);
        //                dollars = "";
        //                cents = Splits[1];
        //                if (cents.Length == 1)
        //                {
        //                    cents += "0";   // 12.5 is twelve and 50/100, not twelve and 5/100
        //                }
        //            }
        //            catch
        //            {
        //                cents = "00";
        //                inputNum = Convert.ToInt32(rawnumber);
        //                dollars = "";
        //                //dollars = Convert.ToString(rawnumber);
        //            }

        //            string x = "";

        //            //they had zero for ones and tens but that gave ninety zero for 90
        //            string[] ones = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "nineteen" };
        //            string[] tens = { "", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
        //            string[] thou = { "", "Thousand", "Million", "Billion", "Trillion", "Quadrillion", "Quintillion" };

        //            bool isNegative = false;
        //            if (inputNum < 0)
        //            {
        //                isNegative = true;
        //                inputNum *= -1;
        //            }
        //            if (inputNum == 0)
        //            {
        //                return "zero Only";
        //            }

        //            string s = inputNum.ToString();

        //            //for (int t = 0; t < 5; t++)
        //            while (s.Length > 0)
        //            {
        //                if (s.Length > 0)
        //                {
        //                    //Get the three rightmost characters
        //                    x = (s.Length < 3) ? s : s.Substring(s.Length - 3, 3);

        //                    // Separate the three digits
        //                    threeDigits = int.Parse(x);
        //                    lasttwo = threeDigits % 100;
        //                    dig1 = threeDigits / 100;
        //                    dig2 = lasttwo / 10;
        //                    dig3 = (threeDigits % 10);


        //                    // append a "thousand" where appropriate
        //                    if (level > 0 && dig1 + dig2 + dig3 > 0)
        //                    {
        //                        dollars = thou[level] + " " + dollars;
        //                        dollars = dollars.Trim();
        //                    }

        //                    // check that the last two digits is not a zero
        //                    if (lasttwo > 0)
        //                    {
        //                        if (lasttwo < 20)
        //                        {
        //                            // if less than 20, use "ones" only
        //                            dollars = ones[lasttwo] + " " + dollars;
        //                        }
        //                        else
        //                        {
        //                            // otherwise, use both "tens" and "ones" array
        //                            dollars = tens[dig2] + " " + ones[dig3] + " " + dollars;
        //                        }
        //                        if (s.Length < 3)
        //                        {
        //                            if (isNegative) { dollars = "negative " + dollars; }
        //                            return dollars + " Only";
        //                        }
        //                    }

        //                    // if a hundreds part is there, translate it
        //                    if (dig1 > 0)
        //                    {
        //                        dollars = ones[dig1] + " Hundred " + dollars;
        //                        s = (s.Length - 3) > 0 ? s.Substring(0, s.Length - 3) : "";
        //                        level++;
        //                    }
        //                }
        //            }
        //            if (isNegative) { dollars = "negative " + dollars; }
        //            return dollars + "Only";
        //        }


        //        public string generatePDFfromHTML() {

        //            //Create a byte array that will eventually hold our final PDF
        //            Byte[] bytes;

        //            //Boilerplate iTextSharp setup here
        //            //Create a stream that we can write to, in this case a MemoryStream
        //            using (var ms = new MemoryStream())
        //            {

        //                //Create an iTextSharp Document which is an abstraction of a PDF but **NOT** a PDF
        //                using (var doc = new Document())
        //                {

        //                    //Create a writer that's bound to our PDF abstraction and our stream
        //                    using (var writer = PdfWriter.GetInstance(doc, ms))
        //                    {

        //                        //Open the document for writing
        //                        doc.Open();

        //                        //Our sample HTML and CSS


        //                        var example_html = "<div class=\"invoice-box\">" +
        //"        <table cellpadding=\"0\" cellspacing=\"0\">" +
        //"            <tr class=\"top\">" +
        //"                <td colspan=\"2\">" +
        //"                    <table>" +
        //"                        <tr>" +
        //"                            <td class=\"title\">" +
        //"                                <img src=\"https://www.sparksuite.com/images/logo.png\" style=\"width:100%; max-width:300px;\"></img>" +
        //"                            </td>" +
        //"                            " +
        //"                            <td>" +
        //"                                Invoice #: 123<br/>" +
        //"                                Created: January 1, 2015<br/>" +
        //"                                Due: February 1, 2015" +
        //"                            </td>" +
        //"                        </tr>" +
        //"                    </table>" +
        //"                </td>" +
        //"            </tr>" +
        //"            " +
        //"            <tr class=\"information\">" +
        //"                <td colspan=\"2\">" +
        //"                    <table>" +
        //"                        <tr>" +
        //"                            <td>" +
        //"                                Sparksuite, Inc.<br/>" +
        //"                                12345 Sunny Road<br/>" +
        //"                                Sunnyville, CA 12345" +
        //"                            </td>" +
        //"                            " +
        //"                            <td>" +
        //"                                Acme Corp.<br/>" +
        //"                                John Doe<br/>" +
        //"                                john@example.com" +
        //"                            </td>" +
        //"                        </tr>" +
        //"                    </table>" +
        //"                </td>" +
        //"            </tr>" +
        //"            " +
        //"            <tr class=\"heading\">" +
        //"                <td>" +
        //"                    Payment Method" +
        //"                </td>" +
        //"                " +
        //"                <td>" +
        //"                    Check #" +
        //"                </td>" +
        //"            </tr>" +
        //"            " +
        //"            <tr class=\"details\">" +
        //"                <td>" +
        //"                    Check" +
        //"                </td>" +
        //"                " +
        //"                <td>" +
        //"                    1000" +
        //"                </td>" +
        //"            </tr>" +
        //"            " +
        //"            <tr class=\"heading\">" +
        //"                <td>" +
        //"                    Item" +
        //"                </td>" +
        //"                " +
        //"                <td>" +
        //"                    Price" +
        //"                </td>" +
        //"            </tr>" +
        //"            " +
        //"            <tr class=\"item\">" +
        //"                <td>" +
        //"                    Website design" +
        //"                </td>" +
        //"                " +
        //"                <td>" +
        //"                    $300.00" +
        //"                </td>" +
        //"            </tr>" +
        //"            " +
        //"            <tr class=\"item\">" +
        //"                <td>" +
        //"                    Hosting (3 months)" +
        //"                </td>" +
        //"                " +
        //"                <td>" +
        //"                    $75.00" +
        //"                </td>" +
        //"            </tr>" +
        //"            " +
        //"            <tr class=\"item last\">" +
        //"                <td>" +
        //"                    Domain name (1 year)" +
        //"                </td>" +
        //"                " +
        //"                <td>" +
        //"                    $10.00" +
        //"                </td>" +
        //"            </tr>" +
        //"            " +
        //"            <tr class=\"total\">" +
        //"                <td></td>" +
        //"                " +
        //"                <td>" +
        //"                   Total: $385.00" +
        //"                </td>" +
        //"            </tr>" +
        //"        </table>" +
        //"    </div>";
        //                        var example_css = ".invoice-box{max-width: 800px; margin: auto; padding: 30px; border: 1px solid #eee; box-shadow: 0 0 10px rgba(0, 0, 0, .15); font-size: 16px; line-height: 24px; font-family: 'Helvetica Neue', 'Helvetica', Helvetica, Arial, sans-serif; color: #555;}.invoice-box table{width: 100%; line-height: inherit; text-align: left;}.invoice-box table td{padding: 5px; vertical-align: top;}.invoice-box table tr td:nth-child(2){text-align: right;}.invoice-box table tr.top table td{padding-bottom: 20px;}.invoice-box table tr.top table td.title{font-size: 45px; line-height: 45px; color: #333;}.invoice-box table tr.information table td{padding-bottom: 40px;}.invoice-box table tr.heading td{background: #eee; border-bottom: 1px solid #ddd; font-weight: bold;}.invoice-box table tr.details td{padding-bottom: 20px;}.invoice-box table tr.item td{border-bottom: 1px solid #eee;}.invoice-box table tr.item.last td{border-bottom: none;}.invoice-box table tr.total td:nth-child(2){border-top: 2px solid #eee; font-weight: bold;}@media only screen and (max-width: 600px){.invoice-box table tr.top table td{width: 100%; display: block; text-align: center;}.invoice-box table tr.information table td{width: 100%; display: block; text-align: center;}}/** RTL **/ .rtl{direction: rtl; font-family: Tahoma, 'Helvetica Neue', 'Helvetica', Helvetica, Arial, sans-serif;}.rtl table{text-align: right;}.rtl table tr td:nth-child(2){text-align: left;}";

        //                        /**************************************************
        //                         * Example #1                                     *
        //                         *                                                *
        //                         * Use the built-in HTMLWorker to parse the HTML. *
        //                         * Only inline CSS is supported.                  *
        //                         * ************************************************/

        //                        //Create a new HTMLWorker bound to our document
        //                        using (var htmlWorker = new iTextSharp.text.html.simpleparser.HTMLWorker(doc))
        //                        {

        //                            //HTMLWorker doesn't read a string directly but instead needs a TextReader (which StringReader subclasses)
        //                            using (var sr = new StringReader(example_html))
        //                            {

        //                                //Parse the HTML
        //                                htmlWorker.Parse(sr);
        //                            }
        //                        }

        //                        /**************************************************
        //                         * Example #2                                     *
        //                         *                                                *
        //                         * Use the XMLWorker to parse the HTML.           *
        //                         * Only inline CSS and absolutely linked          *
        //                         * CSS is supported                               *
        //                         * ************************************************/

        //                        //XMLWorker also reads from a TextReader and not directly from a string
        //                        using (var srHtml = new StringReader(example_html))
        //                        {

        //                            //Parse the HTML
        //                            iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, doc, srHtml);
        //                        }

        //                        /**************************************************
        //                         * Example #3                                     *
        //                         *                                                *
        //                         * Use the XMLWorker to parse HTML and CSS        *
        //                         * ************************************************/

        //                        //In order to read CSS as a string we need to switch to a different constructor
        //                        //that takes Streams instead of TextReaders.
        //                        //Below we convert the strings into UTF8 byte array and wrap those in MemoryStreams
        //                        using (var msCss = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(example_css)))
        //                        {
        //                            using (var msHtml = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(example_html)))
        //                            {

        //                                //Parse the HTML
        //                                iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, doc, msHtml, msCss);
        //                            }
        //                        }


        //                        doc.Close();
        //                    }
        //                }

        //                //After all of the PDF "stuff" above is done and closed but **before** we
        //                //close the MemoryStream, grab all of the active bytes from the stream
        //                bytes = ms.ToArray();
        //            }

        //            //Now we just need to do something with those bytes.
        //            //Here I'm writing them to disk but if you were in ASP.Net you might Response.BinaryWrite() them.
        //            //You could also write the bytes to a database in a varbinary() column (but please don't) or you
        //            //could pass them to another function for further PDF processing.

        //            long milliseconds = DateTimeOffset.Now.Ticks;
        //            string fullPath = HttpContext.Current.Server.MapPath("~/App_Data/" + milliseconds + "invoice.pdf");

        //            var testFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "test.pdf");


        //            System.IO.File.WriteAllBytes(fullPath, bytes);


        //            return fullPath;
        //        }

        [HttpPost]
        public IList<CurrencyModel> GetCurrencyList()
        {
            iCommon = new EmqubeInvoice.BL.CommonService();
            IList<CurrencyModel> lstCurrencyList = new List<CurrencyModel>();
            lstCurrencyList = iCommon.GetCurrencyList();
            return lstCurrencyList;
        }
        [HttpPost]
        public IList<BusinessDivisionModel> GetBusinessDivisionList()
        {
            iCommon = new EmqubeInvoice.BL.CommonService();
            IList<BusinessDivisionModel> BusinessDivisionList = new List<BusinessDivisionModel>();
            BusinessDivisionList = iCommon.GetBusinessDivisionList().Where(c => c.IsActive == true).ToList();
            BusinessDivisionModel FirstItem = new BusinessDivisionModel();
            return BusinessDivisionList;
        }
        [HttpPost]
        public IList<SalesExecutiveModel> GetSalesExecutiveList(SalesExecutiveModel salesExecutivedataPrm)
        {
            iCommon = new EmqubeInvoice.BL.CommonService();
            IList<SalesExecutiveModel> SalesExecutiveList = new List<SalesExecutiveModel>();
            SalesExecutiveList = iCommon.GetSalesExecutive(salesExecutivedataPrm.SalesExecutiveId, salesExecutivedataPrm.ProfileId, salesExecutivedataPrm.ReportingTo).ToList();
            return SalesExecutiveList;
        }
        [HttpPost]
        public IList<AccountLedgerModel> GetAccountLedgerList()
        {
            iCommon = new EmqubeInvoice.BL.CommonService();
            IList<AccountLedgerModel> AccountLedgerList = new List<AccountLedgerModel>();
            AccountLedgerList = iCommon.GetAccountLedgerList().ToList();
            return AccountLedgerList;
        }
        [HttpPost]
        public IList<UOMModel> GetUOMList()
        {
            iCommon = new EmqubeInvoice.BL.CommonService();
            IList<UOMModel> UOMList = new List<UOMModel>();
            UOMList = iCommon.GetUOMList().ToList();
            return UOMList;
        }
        [HttpPost]
        public IList<VATCodeModel> GetVATCodeList()
        {
            iCommon = new EmqubeInvoice.BL.CommonService();
            IList<VATCodeModel> VATCodeList = new List<VATCodeModel>();
            VATCodeList = iCommon.GetVATCodeList().ToList();
            return VATCodeList;
        }
        [HttpPost]
        public IList<ProductModel> GetProductList(ProductModel productPrm)
        {
            iCommon = new EmqubeInvoice.BL.CommonService();
            IList<ProductModel> ProductList = new List<ProductModel>();
            ProductList = iCommon.GetProductList(productPrm.ProductId, productPrm.ProductType, productPrm.CategoryId, productPrm.VATCode).ToList();
            return ProductList;
        }
        //[HttpPost]
        //public IList<MonthDataModel> getInvoiceMonth()
        //{
        //    iInvoice = new InvoiceService();
        //    IList<MonthDataModel> MonthList = new List<MonthDataModel>();
        //    MonthList = iInvoice.getInvoiceMonth().ToList();
        //    return MonthList;
        //}

      

    }
}
