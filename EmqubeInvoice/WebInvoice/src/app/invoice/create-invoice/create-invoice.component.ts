import { Component, OnInit,ViewChild, ElementRef, PipeTransform,ViewContainerRef } from '@angular/core';
import { Router,ActivatedRoute,Params } from '@angular/router';
import {Pipe} from '@angular/core';
import { Observable } from 'rxjs/Observable';
import 'rxjs/Rx';
import {HTTPService} from '../../services/http.service';
import { ModalDirective } from 'ng2-bootstrap/modal/modal.component';
import { MessageService } from '../../common/message.service';
import {Constants} from '../../common/Constants';
import { ToastsManager } from 'ng2-toastr/ng2-toastr';
import {TinyEditorComponent} from '../../tiny-editor/tiny-editor.component';




declare var $:any;


@Component({
  selector: 'app-invoice',
  templateUrl: './create-invoice.component.html',
  providers: [HTTPService,MessageService],
})

@Pipe({ name: 'searchfilter' })





export class CreateInvoiceComponent implements OnInit {


    invoiceId:any;
    isInvoiceEdit:boolean = false;
    editInvoiceDetailData = [];
    public constants: Constants;
    public messageType:any;
    public parameterType:any;
    public CurrencyList:any;
    public spinnerVisible : boolean = false;
    public CustomerList :any =[];
    public customerNames :any =[];
    public VATTypeList :any =[];
    public PaymentTermList :any =[];
    public InvoiceTypeList :any =[];
    public BusinessDivisionList:any=[];
    public SalesExecutiveList:any=[];
    public stateList :any =[];
    public AccountLedgerList :any=[];
    public UOMList :any=[];
    public ProductList :any=[];
    public VATCodeList :any=[];
    public RateList :any=[];
    public SimplifiedDiscountRateList :any=[];
    public SimplifiedVATCodeList :any=[];
    public SelectedProductList :any=[];
    public TaxSummaryList :any=[];
    public AggPreTax:any=0;
    public AggPreTaxinWrods:any;
    public AggTax:any=0;
    public AggTaxinWrods:any;
    public AggTotal:any=0;
    public AggTotalinWrods:any;
    public AggDiscount:any=0;
    public AggDiscountinWrods:any;
    public AggPreTaxUAE:any=0;
    public AggTaxUAE:any=0;
    public AggTotalUAE:any=0;
    public AggDiscountUAE:any=0;
    public converter = require('number-to-words');
    public convertTotalinWrods:any;
    public InvoiceData:any={};
    public InvoiceTempData:any={};
    public selectedCustomer:any='Select Customer';
    public userDetails:any={}
    public QuoteDetails:any=[]
    public baseURL:any;
    public InvoicePath:any;
    public InvoiceFile:any;
    public customerItem:any;
    public minDate:Date;
    public maxDate:Date  = new Date();
    public minDateDelivery:Date;
    public maxDateDelivery:Date  = new Date();
    public minDatePayment:Date=new Date();
    public maxDatePayment:Date =new Date();
    public QuoteId:any;
    public invoiceIdcopy:any;
    public CopyInvoiceId:any;
    IsEditable: any;
  roleId: any;
//    public bsRangeValue: any = [new Date(2017, 7, 4), new Date(2017, 7, 20)];

  constructor(private _httpService: HTTPService,private messageService: MessageService,public toastr: ToastsManager, vcr: ViewContainerRef, private activatedRoute: ActivatedRoute ,private _router: Router) {
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
    this.parameterType=this.constants.ParameterType;
    this.baseURL=_httpService.baseURL;
    this.toastr.setRootViewContainerRef(vcr);
  }


public showPopup(){
    $('#invoicePageModal').modal('show');
}

  ngOnInit(){
    this.InvoicePath=this.baseURL+"/Documents/Invoice/";
    this.userDetails = JSON.parse(localStorage.getItem("userDetails"));
    this.roleId = this.userDetails.RoleId;
    this.minDate =new Date(2017, 5, 10);
    this.InvoiceData.InvoiceDate=  new Date();
    this.InvoiceData.IsCancel=false
    $("#PaymentDate").attr("autocomplete", "off");
    this.getCustomers();
    this.getCurrencies();
    this.GetPaymentTerms();
    this.GetInvoiceType();
    this.getVatType();
    this.getBusinessDivision();
    this.getSalesExecutiveList();
    this.getState();
    this.getAccountLedger();
    this.getUOM();
    this.getVATCode();
    this.getProducts();
    this.getRates();

    this.InvoiceData.TaxInvoiceId  = localStorage.getItem("invoiceId");
    this.invoiceIdcopy = localStorage.getItem("invoiceIdcopy");
    this.IsEditable  = localStorage.getItem("IsEditable");
    this.SelectedProductList.push({ProductId:"0",ProductDescription:"",UOMId:"0",Quantity:"1",Rate:"0",Discount:"",ParameterValue:"0",VatCodeId:"1",Amount:"0",selectedProduct:'Select Product',PreTaxAmount:"0",TaxAmount:"0"});
    if(this.InvoiceData.TaxInvoiceId != null && this.InvoiceData.TaxInvoiceId !="null" && this.InvoiceData.TaxInvoiceId != "" && this.InvoiceData.TaxInvoiceId != undefined)
    {  debugger;
       this.spinnerVisible = true;
        setTimeout(() =>  this.getInvoice(), 3000);
    }else{
        this.InvoiceData={};
        //this.InvoiceData.FooterText="<html><body><h1>My  Heading</h1><p>My first paragraph.</p></body> </html>";
        this.AggPreTax=0;
        this.AggPreTaxinWrods='';
        this.AggTax=0;
        this.AggTaxinWrods='';
        this.AggTotal=0;
        this.AggTotalinWrods='';
        this.AggDiscount=0;
        this.AggDiscountinWrods='';
        this.AggPreTaxUAE=0;
        this.AggTaxUAE=0;
        this.AggTotalUAE=0;
        this.AggDiscountUAE=0;
        this.convertTotalinWrods='';
        this.selectedCustomer='Select Customer';
        this.SelectedProductList=[];
        this.InvoiceData.IsCancel=false
        this.SelectedProductList.push({ProductId:"0",ProductDescription:"",UOMId:"0",Quantity:"1",Rate:"0",Discount:"",ParameterValue:"0",VatCodeId:"1",Amount:"0",selectedProduct:'Select Product',PreTaxAmount:"0",TaxAmount:"0"});
        }


        var firstItem = {
            ProductNotes:"",
            Quantity:"",
            Rate:"",
            Discount:"",
            VAT:"",
            Amount:""
        };

      //  this.editInvoiceDetailData.push(firstItem);

    }

   customerData = [
       {
        CustomerId:'',
        CustomerName:'',
        CustomerAddress:'',
        Phone:'',
        FAX:'',
        ContactPerson:'',
        Mobile:'',
        Email:'',
        Web:'',
        Remark:'',
        Active:''
       }
   ]

   executiveData = [
       {
           ExecutiveId:'',
           ExecutiveName:''
       }
   ]

   currencyData = [
       {
           CurrencyId:'',
           CurrencyName:'',
           ConversionRate:'',
           Active:''
       }
   ]

    productData = [
       {
        ProductId:'',
        ProductName:'',
        ProductType:'',
        PurchaseRate:'',
        SellingRate:'',
        ProductNotes:'',
        Active:'',
        Default:''
       }
   ]


   invoiceDetailData = [
   ]

   invoiceDetailModel = {
        InvoiceDetailId:'',
        InvoiceId:'',
        ProductID:'',
        ProductNotes:'',
        Quantity:'',
        Rate:'',
        Amount:'',
        LineNo:''
   }



   parameterTypeData = [
       {
        ParameterTypeId:'',
        ParameterTypeText:''
       }
   ]

productNames = [];
executiveNames = [];
currencyNames = [];
parameterNames = [];
parameterTypeNames = [];
productTypeNames = [];
divisionNames = [];

private invoiceProductItem= {
    Amount: '',
    Invoice:'',
     InvoiceDetailId: '',
     InvoiceId:'',
     LineNo:'',
     Product: '',
     ProductID: '',
     Quantity:'',
     Rate: '',
     ProductNotes: '',

 }


 public dt:Date = new Date();
 private value:any = ['Athens'];
 private selectedCustomerAddress:any = '';
 private selectedCustomerContactPerson:any = '';
 private selectedCustomerId:any = [];
 private selectedCurrencyId:any = [];

 private selectedExecutiveId:any = [];
 private selectedDivisionId:any = [];
 private selectedProductId:any = [];
 private quantity:any = [];
 private rate:any = [];
 private finalAmount : any;
 private invoiceDownloadLink : any;

 public SetRate(){
     if(this.InvoiceData.CurrencyId!=0)
     {
     let CurrencyItem=this.CurrencyList.filter((item) => item.CurrencyId == this.InvoiceData.CurrencyId)[0];
    this.InvoiceData.ConversionRate = CurrencyItem.ConversionRate.trim();
    this.InvoiceData.CurrencySymbol=CurrencyItem.CurrencySymbol.trim();
    }
    else{
    this.InvoiceData.ConversionRate="";
    this.InvoiceData.CurrencySymbol="";
    }
    if(this.InvoiceData.isInvoiceEdit == true || (this.SelectedProductList[0].ProductId!=0 && this.SelectedProductList[0].ProductId!=undefined))
    setTimeout(() => this.CalculateTaxAmount(), 1000);

  }




 public getVatType()
 {
         this._httpService.ajaxPost('Common/GetParameters',this.parameterType.VATTAX).subscribe(
              data=>{
               if(data["Error"] == null)
               {
                   this.InvoiceData.VATType=2;
                this.VATTypeList = data["ParameterList"];
               }  else{
                 this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
               }
         } ,
         (error: any) => {

           this.messageService.showMessage('Some error occured.',this.messageType.Error);
         });
 }


 divisionData = [

   ]

   productTypeData = [
       {
        ParameterId:'',
        ParameterTypeId:'',
        Text:'',
        ParameterValue:'',
        DisplayOrder:'',
        Visibility:''
       }
   ]

 invoiceData = {
     InvoiceId:'',
      InvoiceNo:'',
      RFQ:'',
      DivisionId:'',
      ExecId:'',
      InvoiceDate:'',
      CustomerId:'',
      CurrencyId:'',
      InvoiceAmount:0,
      FinalAmount:0,
      Narration:'',
      PaymentTerms:''
   }

selectCustomerNameText = [];
selectCurrencyText = [];
selectDivisionText = [];
selectExecutiveText = [];
 selectProductText = [];

 public addOneRow(){

    var firstItem = {
        ProductNotes:"",
        Quantity:"",
        Rate:"",
        Discount:"",
        VAT:"",
        Amount:""
    };
    this.SelectedProductList.push({ProductId:"0",ProductDescription:"",UOMId:"0",Quantity:"1",Rate:"0",Discount:"",ParameterValue:"0",VatCodeId:"1",Amount:"0",selectedProduct:'Select Product',PreTaxAmount:"0",TaxAmount:"0"});
    //this.editInvoiceDetailData.push(firstItem);
   // this.InvoiceData.IsCancel=false
 }
 public ResetVATData(prm1:any){
        if(prm1=="1")
        {
            if(this.InvoiceData.VATType==2 && this.InvoiceData.IsTaxInclusive==true )
            this.InvoiceData.VATType=1;
        }
        if(prm1=="0")
        {
            if(this.InvoiceData.VATType==2 && this.InvoiceData.IsTaxInclusive==true )
            this.InvoiceData.IsTaxInclusive=false;
        }
        for(let Product of this.SelectedProductList){
            Product.VatCodeId="1";
            Product.Discount="";
            Product.ParameterValue="0";
         }
         this.CalculateTaxAmount();
 }

 public GetEditorComponent(event)
 {
    this.InvoiceData.FooterText=event;
    //setTimeout(() => this.InvoiceData.FooterText=event, 2000);
 }
 public CalculateTaxAmount():boolean
 {
   if(this.InvoiceData.IsCancel==false){
         let isValid:boolean = true;
    if (this.InvoiceData.VATType==0 || this.InvoiceData.VATType==undefined )
    {
        this.spinnerVisible = false;
        this.messageService.showMessage('Please select VAT type.',this.messageType.Error);
        isValid = false;
        return;
    }
    else{
      for(let Product of this.SelectedProductList){
        if (Product.ProductId==0 || Product.ProductId==undefined )
        {
            this.spinnerVisible = false;
            this.messageService.showMessage('Please select Product.',this.messageType.Error);
            isValid = false;
            return;
        }
        if (Product.Quantity=="" || Product.Quantity==undefined )
        {
            this.spinnerVisible = false;
            this.messageService.showMessage('Please select product quantity.',this.messageType.Error);
            isValid = false;
            return;
        }
        if (Product.Rate=="" || Product.Rate==undefined )
        {
            if(Product.Rate!=0)
            {
            this.spinnerVisible = false;
            this.messageService.showMessage('Please select product rate.',this.messageType.Error);
            isValid = false;
            return;
        }
        }

        if(this.InvoiceData.IsTaxInclusive!=true  && this.InvoiceData.VATType==2)
        {
            if (Product.VatCodeId=="0" || Product.VatCodeId==undefined )
            {
                this.spinnerVisible = false;
                this.messageService.showMessage('Please select VAT.',this.messageType.Error);
                isValid = false;
                return;
            }
        Product.VatRate=this.VATCodeList.filter((item) => item.VatCodeId== Product.VatCodeId)[0].VATRate;
        Product.VATCodeName=this.VATCodeList.filter((item) => item.VatCodeId== Product.VatCodeId)[0].VATCodeName.trim();
        }
        else{
        Product.VatRate=0;
        }
        let Discount:any=0;
        let VAT:any=0;

            let Amount:any=(Product.Quantity*Product.Rate);
            if(this.InvoiceData.IsTaxInclusive==true  || this.InvoiceData.VATType==1)
            {
                if (this.InvoiceData.SimplifiedVATCodeId=="0" || this.InvoiceData.SimplifiedVATCodeId==undefined )
                {
                    this.spinnerVisible = false;
                    this.messageService.showMessage('Please select common VAT.',this.messageType.Error);
                    isValid = false;
                    return;
                }
                // else{
                //     Product.VatCodeId=this.InvoiceData.SimplifiedVATCodeId;
                //     Product.VatRate=this.SimplifiedVATCodeList.filter((item) => item.VatCodeId== this.InvoiceData.SimplifiedVATCodeId)[0].VATRate;
                //     Product.VATCodeName=this.SimplifiedVATCodeList.filter((item) => item.VatCodeId== this.InvoiceData.SimplifiedVATCodeId)[0].VATCodeName.trim();
                // }

                // if (this.InvoiceData.SimplifiedDiscountRateId!="0" && this.InvoiceData.SimplifiedDiscountRateId!=undefined )
                // {
                //     Product.ParameterValue=this.InvoiceData.SimplifiedDiscountRateId;
                //     Product.Discount=this.InvoiceData.SimplifiedDiscount;
                // }
            }
            if(Product.ParameterValue=="1")
            {
            Discount=Amount*(Product.Discount/100);
            Amount=Amount-Discount;
            VAT=Amount*(Product.VatRate/100);
            }
            else
            {
            Discount=Product.Discount;
            Amount=Amount-Discount;
            VAT=Amount*(Product.VatRate/100);
            }
            Product.PreTaxAmount=Amount.toFixed(2);
            Product.TaxAmount=VAT.toFixed(2);
            Product.PreTax=Amount.toFixed(2);
            Product.Tax=VAT.toFixed(2);
            Product.Amount=Amount+VAT;
            Product.Amount= Product.Amount.toFixed(2);
            Product.ProductDiscountRate=Product.ParameterValue;
            Product.ProductDiscountAmount=Product.Discount;
        }

        let VATSummaryList:any;
        let counter:any=0;
        this.TaxSummaryList=[];
        // Calculate the Tax sub totals by VAT

        if(this.InvoiceData.IsTaxInclusive==true  || this.InvoiceData.VATType==1){
            VATSummaryList=this.SelectedProductList;
            if(VATSummaryList.length>0)
            {
            this.TaxSummaryList.push({'Id':counter,VATCode:VATSummaryList[0].VATCodeName,'PreTax':"0",'Tax':"0","Total":"0"})
            counter=counter+1;
            for(let SummaryItem of VATSummaryList){
                this.TaxSummaryList[counter-1].PreTax=((+this.TaxSummaryList[counter-1].PreTax)+(+SummaryItem.PreTax)).toFixed(2);
                this.TaxSummaryList[counter-1].Tax=((+this.TaxSummaryList[counter-1].Tax)+(+SummaryItem.Tax)).toFixed(2);
                this.TaxSummaryList[counter-1].Total=((+this.TaxSummaryList[counter-1].Total)+(+SummaryItem.Amount)).toFixed(2);
                }
            }
           }
    else{
       for(let VATCode of this.VATCodeList){
            VATSummaryList=this.SelectedProductList.filter((item) => item.VatCodeId == VATCode.VatCodeId);
        if(VATSummaryList.length>0)
        {
        this.TaxSummaryList.push({'Id':counter,VATCodeId:VATCode.VatCodeId,VATCode:VATSummaryList[0].VATCodeName,VATRate:VATSummaryList[0].VATRate,'PreTax':"0",'Tax':"0","Total":"0"})
        counter=counter+1;
        for(let SummaryItem of VATSummaryList){
            this.TaxSummaryList[counter-1].PreTax=((+this.TaxSummaryList[counter-1].PreTax)+(+SummaryItem.PreTax)).toFixed(2);
            this.TaxSummaryList[counter-1].Tax=((+this.TaxSummaryList[counter-1].Tax)+(+SummaryItem.Tax)).toFixed(2);
            this.TaxSummaryList[counter-1].Total=((+this.TaxSummaryList[counter-1].Total)+(+SummaryItem.Amount)).toFixed(2);
            }
        }
       }
    }

       this.AggPreTax=0;
       this.AggTax=0;
       this.AggTotal=0;
       // Simplified Sum
       let SimplifiedTaxRate:any;
       this.AggDiscount=0;

       if(this.InvoiceData.IsTaxInclusive==true  || this.InvoiceData.VATType==1){
        if (this.InvoiceData.SimplifiedVATCodeId=="0" || this.InvoiceData.SimplifiedVATCodeId==undefined )
        {
            this.spinnerVisible = false;
            this.messageService.showMessage('Please select common VAT.',this.messageType.Error);
            isValid = false;
            return;
        }
        else{
            SimplifiedTaxRate=this.SimplifiedVATCodeList.filter((item) => item.VatCodeId== this.InvoiceData.SimplifiedVATCodeId)[0].VATRate;
        }
        for(let TaxSummary of this.TaxSummaryList){
            if(this.InvoiceData.IsTaxInclusive==true)
            {
             this.AggTotal=(+this.AggTotal)+(+TaxSummary.Total).toFixed(2);
            }
            else{
             this.AggPreTax=((+this.AggPreTax)+(+TaxSummary.Total)).toFixed(2);
            }
         }

        if (this.InvoiceData.SimplifiedDiscountRateId!="0" && this.InvoiceData.SimplifiedDiscountRateId!=undefined )
        {
            if(this.InvoiceData.SimplifiedDiscountRateId==1){
                if(this.InvoiceData.IsTaxInclusive==true)
            {
                this.AggDiscount=(this.AggTotal*(this.InvoiceData.SimplifiedDiscount/100)).toFixed(2);
            }else{
                this.AggDiscount=(this.AggPreTax*(this.InvoiceData.SimplifiedDiscount/100)).toFixed(2);
            }
            }else{
                this.AggDiscount=(this.InvoiceData.SimplifiedDiscount).toFixed(2);
            }
        }
                if(this.InvoiceData.IsTaxInclusive==true)
                {
                    this.AggPreTax=(((+this.AggTotal)-(+this.AggDiscount))/(1+(+SimplifiedTaxRate/100))).toFixed(2);
                    this.AggTax=(this.AggPreTax*(SimplifiedTaxRate/100)).toFixed(2);
                    //this.AggPreTax= ((+this.AggTotal)-(+this.AggTax)).toFixed(2);
                }
                else{
                    this.AggPreTax=((+this.AggPreTax)-(+this.AggDiscount)).toFixed(2);
                    this.AggTax=(this.AggPreTax*(SimplifiedTaxRate/100)).toFixed(2);
                    this.AggTotal= ((+this.AggPreTax)+(+this.AggTax)).toFixed(2);
                }
        }
    else{
        for(let TaxSummary of this.TaxSummaryList){
        this.AggPreTax=(+this.AggPreTax)+(+TaxSummary.PreTax);
        this.AggTax=(+this.AggTax)+(+TaxSummary.Tax);
        this.AggTotal=(+this.AggTotal)+(+TaxSummary.Total);
        this.AggPreTax=(+this.AggPreTax).toFixed(2);
        this.AggTax=(+this.AggTax).toFixed(2);
        this.AggDiscount=(+this.AggDiscount).toFixed(2);
        this.AggTotal=(+this.AggTotal).toFixed(2);
        }
     }
     //this.TaxSummaryList.push({'Id':this.TaxSummaryList.length-1,VATCode:'','PreTax':this.AggPreTax,'Tax':this.AggTax,"Total":this.AggTotal})

      }
      if(this.InvoiceData.CurrencyId == null||this.InvoiceData.CurrencyId =="0" || this.InvoiceData.CurrencyId==undefined)
      {
        this.messageService.showMessage('Plesae select Currency',this.messageType.Error);
        isValid = false;
          return;
      }

        this.AggPreTaxUAE=(this.AggPreTax*this.InvoiceData.ConversionRate).toFixed(2);
        this.AggDiscountUAE=(this.AggDiscount*this.InvoiceData.ConversionRate).toFixed(2);
        this.AggTaxUAE=(this.AggTax*this.InvoiceData.ConversionRate).toFixed(2);
        this.AggTotalUAE=(this.AggTotal*this.InvoiceData.ConversionRate).toFixed(2);


     this.AggPreTaxinWrods=this.converter.toWords(this.AggPreTax);
      this.AggPreTax= this.AggPreTax
      this.AggTaxinWrods=this.converter.toWords(this.AggTax);
      this.AggTax=this.AggTax;
      this.AggTotalinWrods=this.converter.toWords(this.AggTotal);
      this.AggTotal=this.AggTotal;
      this.AggDiscountUAE=this.AggDiscount;
      this.InvoiceData.PreTaxTotal=this.AggPreTax;
      this.InvoiceData.TotalVAT=this.AggTax;
      this.InvoiceData.InvoiceTotal=this.AggTotal;
      this.InvoiceData.PreTaxTotal=this.AggPreTax;

      if(this.TaxSummaryList.filter((item) => item.VatCodeId== "1")!=null && (this.TaxSummaryList.filter((item) => item.VatCodeId== "1"))[0]!=undefined)
      {
        this.InvoiceData.PreTaxStdTotal=(this.TaxSummaryList.filter((item) => item.VatCodeId== "1"))[0].PreTax;
      }
      if(this.TaxSummaryList.filter((item) => item.VatCodeId== "2")!=null && (this.TaxSummaryList.filter((item) => item.VatCodeId== "2"))[0]!=undefined)
      {
        this.InvoiceData.PreTaxZeroTotal=(this.TaxSummaryList.filter((item) => item.VatCodeId== "2"))[0].PreTax;
      }
      if(this.TaxSummaryList.filter((item) => item.VatCodeId== "3")!=null && (this.TaxSummaryList.filter((item) => item.VatCodeId== "3"))[0]!=undefined)
      {
        this.InvoiceData.PreTaxExemptTotal=(this.TaxSummaryList.filter((item) => item.VatCodeId== "3"))[0].PreTax;
      }

      this.InvoiceData.ProductList=this.SelectedProductList;
      return isValid;
    }
 }

 public deleteInvoiceProduct(index){
    this.SelectedProductList.splice(index,1);
    this.CalculateTaxAmount();
    // this.editInvoiceDetailData.splice(index,1);
 }

public editInvoiceProduct(item:any){


    this.invoiceProductItem.ProductID = item.ProductID;
    this.invoiceProductItem.Quantity = item.Quantity;
    this.invoiceProductItem.Rate = item.Rate;
    this.invoiceProductItem.Amount = item.Amount;
    this.invoiceProductItem.ProductNotes = item.ProductNotes;
    this.invoiceProductItem.InvoiceDetailId = item.InvoiceDetailId;
    this.invoiceProductItem.LineNo = item.LineNo;
    this.invoiceProductItem.InvoiceId = item.InvoiceId;



    for(var i = 0 ; i < this.productData.length ; i++){

        if(this.productData[i].ProductId == this.invoiceProductItem.ProductID){
            this.invoiceProductItem.Product = this.productData[i].ProductName;
            this.selectProductText = [this.productData[i].ProductName];
        }
    }


    for(var p = 0 ; p < this.invoiceDetailData.length;p++){
        if(this.invoiceDetailData[p].InvoiceDetailId == item.InvoiceDetailId){

            this.invoiceDetailData.splice(p, 1);

        }
    }

};


 public getInvoice(){
     if(this.InvoiceData.TaxInvoiceId!=null){
        this.spinnerVisible = true;
         this._httpService.ajaxPost('Invoice/GetInvoicesList',this.InvoiceData.TaxInvoiceId).subscribe(
            data=>{
                    this.InvoiceData = data[0];
                    this.InvoiceData.isInvoiceEdit = true;
                    if(this.InvoiceData.InvoiceTotal==0&&this.InvoiceData.PreTaxTotal== 0&&this.InvoiceData.TotalVAT==0)
                    {
                      this.InvoiceData.IsCancel=true;
                    }else{
                      this.InvoiceData.IsCancel=false;
                    }
                  this.GetEditorComponent( this.InvoiceData.FooterText);
                    this.customerItem={id:this.InvoiceData.CustomerId,text:this.InvoiceData.CustomerName};
                    this.selectedCustomer=this.InvoiceData.CustomerName;
                    this.InvoiceData.Customer=this.customerItem;
                   this.InvoiceData.AttentionOf= this.InvoiceData.AttentionOf;
                   this.InvoiceData.BillingAddress= this.InvoiceData.BillingAddress;
                   //setTimeout(() =>  this.selectCustomer(this.customerItem), 500);
                   if(this.InvoiceData.InvoiceDate != null)
                   this.InvoiceData.InvoiceDate=new Date(this.InvoiceData.InvoiceDate);
                  if(this.InvoiceData.DeliveryDate != null)
                   this.InvoiceData.DeliveryDate=new Date(this.InvoiceData.DeliveryDate);
                   if(this.InvoiceData.PaymentRecdDate != null)
                   this.InvoiceData.PaymentRecdDate=new Date(this.InvoiceData.PaymentRecdDate);


                   this.minDate=this.InvoiceData.InvoiceDate;
                   if( this.CustomerList!=null &&  this.CustomerList!=undefined)
                   setTimeout(() =>  this.selectCustomer(this.customerItem), 1000);
                   //this.selectCustomer(this.customerItem);
                    this.InvoiceData.InvoiceType=this.InvoiceData.ITypeValue;
                    this.InvoiceData.VATType=this.InvoiceData.VTypeValue;
                    this.InvoiceData.CurrencyId=this.InvoiceData.CurrencyId;
                   // alert(this.InvoiceData.IsTaxInclusive);
                    this.SelectedProductList=data[0].ProductList;
                    if(this.ProductList.length>0 && this.ProductList!=undefined)
                    {
                    for(let Product of this.SelectedProductList){
                        let productItem={id:Product.ProductId,text:Product.ProductName,ProductDescription:Product.ProductDescription};
                       Product.VatCodeId=Product.VATCodeId;
                        Product.selectedProduct=productItem.text;
                        //this.selectProduct(productItem,productItem);
                        setTimeout(() =>   this.selectProduct(productItem,productItem), 1000);
                        if(Product.ProductDiscountRate!="0" && Product.ProductDiscountRate!=null){
                            Product.Discount=Product.ProductDiscountRate;
                            Product.ParameterValue=1;
                        }
                        else if(Product.ProductDiscountAmount!="0" && Product.ProductDiscountAmount!=null){
                            Product.Discount=Product.ProductDiscountAmount;
                            Product.ParameterValue=2;
                        }
                        else
                        {
                            Product.Discount=0;
                            Product.ParameterValue=0;
                        }

                     }
                     if(this.CurrencyList.length>0 && this.CurrencyList!=undefined){
                        setTimeout(() =>  this.SetRate(), 1500);
                       // this.CalculateTaxAmount();
                     }
                    }
                   if( this.invoiceIdcopy=="1")
                    {
                      debugger
                      this.InvoiceData.TaxInvoiceId=null;
                      this.InvoiceData.InvoiceNumber=null;
                      this.InvoiceData.PaymentRecdDate=null;
                      this.InvoiceData.DeliveryDate=null;
                    }

                    setTimeout(() =>    this.spinnerVisible = false, 1000);

             } ,
             (error: any) => {
               this.spinnerVisible = false;
               this.messageService.showMessage('Some error occured.',this.messageType.Error);
             });
     }

 }

 public getInvoiceDetail(){
        if(this.invoiceId!=null){
         this._httpService.ajaxPost('Invoice/GetInvoiceDetail',this.invoiceId).subscribe(
                 data=>{

                    for(var i = 0 ; i < data.length ; i++){


                        this.invoiceDetailData.push(data[i]);

                    }

            } ,
            (error: any) => {

            });
        }
 }

public isInvoiceFormValid(){
    this.spinnerVisible = true;
     let isValid:boolean = true;
     let CalculateStatus:boolean=false;

     if(this.InvoiceData.CustomerId == null || this.InvoiceData.CustomerId =="" || this.InvoiceData.CustomerId =="0" || this.InvoiceData.CustomerId==undefined)
      {
        this.messageService.showMessage('Plesae select a product',this.messageType.Error);
          isValid = false;
      }
    //   if(this.InvoiceData.LPONumber == null || this.InvoiceData.LPONumber =="" || this.InvoiceData.LPONumber==undefined)
    //   {
    //     this.messageService.showMessage('Plesae select LPO Number/Customer Ref',this.messageType.Error);
    //     isValid = false;
    //   }
    //   if(this.InvoiceData.AttentionOf == null || this.InvoiceData.AttentionOf =="" || this.InvoiceData.AttentionOf==undefined)
    //   {
    //     this.messageService.showMessage('Plesae enter Attention',this.messageType.Error);
    //     isValid = false;
    //   }
      if(this.InvoiceData.InvoiceDate == null || this.InvoiceData.InvoiceDate =="" || this.InvoiceData.InvoiceDate==undefined)
      {
        this.messageService.showMessage('Plesae select date',this.messageType.Error);
          isValid = false;
      }
      if(this.InvoiceData.CurrencyId == null || this.InvoiceData.CurrencyId =="0" || this.InvoiceData.CurrencyId==undefined)
      {
        this.messageService.showMessage('Plesae select currency',this.messageType.Error);
          isValid = false;
      }
      if(this.InvoiceData.PaymentTermId == null || this.InvoiceData.PaymentTermId =="0" || this.InvoiceData.PaymentTermId==undefined)
      {
        this.messageService.showMessage('Plesae select payment term',this.messageType.Error);
          isValid = false;
      }

      if(this.InvoiceData.InvoiceType == null || this.InvoiceData.InvoiceType =="0" || this.InvoiceData.InvoiceType==undefined)
      {
        this.messageService.showMessage('Plesae select invoice type',this.messageType.Error);
          isValid = false;
      }

      if(this.InvoiceData.SalesExecutiveId== null || this.InvoiceData.SalesExecutiveId =="0" || this.InvoiceData.SalesExecutiveId =="0")
      {
        this.messageService.showMessage('Plesae select a Executive',this.messageType.Error);
          isValid = false;
      }
      if(this.InvoiceData.BusinessDivisionId == null || this.InvoiceData.BusinessDivisionId =="0" || this.InvoiceData.BusinessDivisionId==undefined)
      {
        this.messageService.showMessage('Plesae select a Division',this.messageType.Error);
          isValid = false;
      }
      if(this.InvoiceData.VATType == null || this.InvoiceData.VATType =="" || this.InvoiceData.VATType==undefined)
      {
        this.messageService.showMessage('Plesae select VAT type',this.messageType.Error);
           isValid = false;
      }
      if(this.InvoiceData.AccountLedgerId == null || this.InvoiceData.AccountLedgerId =="0" || this.InvoiceData.AccountLedgerId==undefined)
      {
        this.messageService.showMessage('Plesae select Sales A/c',this.messageType.Error);
          isValid = false;
      }
    //   if(this.InvoiceData.DeliveryDate == null || this.InvoiceData.DeliveryDate =="" || this.InvoiceData.DeliveryDate==undefined)
    //   {
    //     this.messageService.showMessage('Plesae select delivery date',this.messageType.Error);
    //       isValid = false;
    //   }
    //   if(this.InvoiceData.PaymentRecdDate == null || this.InvoiceData.PaymentRecdDate =="" || this.InvoiceData.PaymentRecdDate==undefined)
    //   {
    //     this.messageService.showMessage('Plesae select payment date',this.messageType.Error);
    //       isValid = false;
    //   }
      if(this.InvoiceData.PlaceOfSupply == null || this.InvoiceData.PlaceOfSupply =="0" || this.InvoiceData.PlaceOfSupply==undefined)
      {
        this.messageService.showMessage('Plesae select place of supply',this.messageType.Error);
          isValid = false;
      }

      if(this.SelectedProductList == null || this.SelectedProductList.length <= 0) {
        this.messageService.showMessage('Plesae add products for the invoice',this.messageType.Error);
          isValid = false;
      }
      if(this.InvoiceData.FooterText == null || this.InvoiceData.FooterText =="" || this.InvoiceData.FooterText==undefined)
      {
        this.messageService.showMessage('Plesae fill terms & conditions',this.messageType.Error);
           isValid = false;
      }
      else
      {
          CalculateStatus=this.CalculateTaxAmount();
      };
      if(isValid==true)
      isValid=CalculateStatus;
      this.spinnerVisible = false;
     return isValid;
 }


 public isProductFormValid(){


     let isValid:boolean = true;

     if(this.InvoiceData.CustomerId == null||this.InvoiceData.CustomerId =="")
      {
          alert('Plesae select a product');
          isValid = false;
      }
      if(this.InvoiceData.LPONumber == null||this.InvoiceData.LPONumber =="")
      {
          alert('Plesae select LPO Number/Customer Ref');
          isValid = false;
      }
      if(this.InvoiceData.AttentionOf == null||this.InvoiceData.AttentionOf =="")
      {
          alert('Plesae enter Attention');
          isValid = false;
      }



      if(this.invoiceProductItem.Rate == null||this.invoiceProductItem.Rate =="" )
      {
          alert('Plesae enter a valid rate');
          isValid = false;
      }

      if(this.invoiceProductItem.ProductNotes == null||this.invoiceProductItem.ProductNotes =="")
      {
          alert('Plesae enter Notes');
          isValid = false;
      }


        return isValid;
     }





    public getProductList()
    {
            this._httpService.ajaxPost('Invoice/GetProducts',null).subscribe(
                 data=>{

                    this.productData = data;

                    for(var i = 0 ; i < data.length ; i++){
                        this.productNames.push({id:i,text:data[i]['ProductName']});
                    }

                     this.productNames = this.productNames.slice();

            } ,
            (error: any) => {

            });
    }
    public setCustomerAddress(){
        let Customer:any=this.CustomerList.filter((item) => item.CustomerId == this.InvoiceData.CustomerId)[0];
        if(Customer.Address!=undefined)
        this.InvoiceData.BillingAddress =Customer.Address.trim();
        if(Customer.FirstName!=undefined && Customer.LastName!=undefined)
        this.InvoiceData.AttentionOf =Customer.FirstName.trim()+' '+Customer.LastName.trim();
        if(Customer.VATNo!=undefined && Customer.VATNo!=null)
        this.InvoiceData.CustomerVATNo =Customer.VATNo.trim();
        else
        this.InvoiceData.CustomerVATNo ="";
    }

    public getCustomers()
    {

        this.InvoiceData.CustomerId="0";
        this.InvoiceData.BillingAddress="";
        this._httpService.ajaxPost('Invoice/GetCustomerList',null).subscribe(
            data=>{
             if(data["Error"] == null)
             {
              this.CustomerList = data;
              if(this.customerItem!=null && this.customerItem!=undefined)
              this.selectCustomer(this.customerItem);

              if(this.InvoiceData.TaxInvoiceId == null)
              this.InvoiceData.FooterText=data[0].TermsandConditions;
              for(var i = 0 ; i < data.length ; i++){
                this.customerNames.push({id:data[i]['CustomerId'],text:data[i]['CustomerName']});

            }
             this.customerNames = this.customerNames.slice();
            }  else{
               this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
             }
       } ,
       (error: any) => {
         this.messageService.showMessage('Some error occured.',this.messageType.Error);
       });

    }

    public getExecutives()
    {
            this._httpService.ajaxPost('Invoice/GetExecutives',null).subscribe(
                 data=>{
                     this.executiveData = data;
                    for(var i = 0 ; i < data.length ; i++){
                        this.executiveNames.push({id:i,text:data[i]['ExecutiveName']});
                    }
                     this.executiveNames = this.executiveNames.slice();
                        } ,
            (error: any) => {
        this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
    }

    public getCurrencies()
    {
        this._httpService.ajaxPost('Invoice/GetCurrencyList',null).subscribe(
            data=>{
             if(data["Error"] == null)
             {
                 this.InvoiceData.CurrencyId="0";
                 this.InvoiceData.ConversionRate="";
              this.CurrencyList = data;
              this.InvoiceData.UAECurrencySymbol=this.CurrencyList.filter((item) => item.CurrencyId == 1)[0].CurrencySymbol.trim();
              if(this.InvoiceData.isInvoiceEdit == true)
              {
              this.SetRate();
            }
             }  else{
              this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
             }
       } ,
       (error: any) => {
          this.messageService.showMessage('Some error occured.',this.messageType.Error);
       });
    }
    public getBusinessDivision()
    {
        this._httpService.ajaxPost('Invoice/GetBusinessDivisionList',null).subscribe(
            data=>{
             if(data["Error"] == null)
             {
                 this.InvoiceData.BusinessDivisionId="0";
              this.BusinessDivisionList = data;
             }  else{
               this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
             }
       } ,
       (error: any) => {
         this.messageService.showMessage('Some error occured.',this.messageType.Error);
       });
    }

    public getSalesExecutiveList()
    {
        var salesExecutivedataPrm = {SalesExecutiveId :null,ProfileId:null,ReportingTo :null };
        this._httpService.ajaxPost('Invoice/GetSalesExecutiveList',salesExecutivedataPrm).subscribe(
            data=>{
             if(data["Error"] == null)
             {
                 this.InvoiceData.SalesExecutiveId="0";
              this.SalesExecutiveList = data;
             }  else{
               this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
             }
       } ,
       (error: any) => {
         this.messageService.showMessage('Some error occured.',this.messageType.Error);
       });
    }
    public getState()
    {
            this._httpService.ajaxPost('Common/GetState',null).subscribe(
                 data=>{
                  if(data["Error"] == null)
                  {
                       this.InvoiceData.PlaceOfSupply=0;
                   this.stateList = data["StateList"];
                 }  else{
                     this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                  }
            } ,
            (error: any) => {
             this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
    }

    public getAccountLedger()
    {
        this._httpService.ajaxPost('Invoice/GetAccountLedgerList',null).subscribe(
            data=>{
             if(data["Error"] == null)
             {
                 this.InvoiceData.AccountLedgerId=1;
              this.AccountLedgerList = data;
             }  else{
               this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
             }
       } ,
       (error: any) => {
         this.messageService.showMessage('Some error occured.',this.messageType.Error);
       });
    }

    public getUOM()
    {
       this._httpService.ajaxPost('Invoice/GetUOMList',null).subscribe(
            data=>{
             if(data["Error"] == null)
             {
                 this.InvoiceData.UOMId="0";
              this.UOMList = data;
             }  else{
              this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
             }
       } ,
       (error: any) => {
          this.messageService.showMessage('Some error occured.',this.messageType.Error);
       });
    }

    public getVATCode()
    {
        this._httpService.ajaxPost('Invoice/GetVATCodeList',null).subscribe(
            data=>{
             if(data["Error"] == null)
             {
                 this.InvoiceData.VATCodeId="0";
                 this.InvoiceData.SimplifiedVATCodeId="1";
              this.VATCodeList = data;
               this.SimplifiedVATCodeList = data;
            }  else{
               this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
             }
       } ,
       (error: any) => {
         this.messageService.showMessage('Some error occured.',this.messageType.Error);
       });
    }


    public GetPaymentTerms()
    {
        this._httpService.ajaxPost('Common/GetPaymentTerm',this.parameterType.PaymentTerms).subscribe(
            data=>{
                if(data["Error"] == null)
                {
                    this.InvoiceData.PaymentTermId=4;
                 this.PaymentTermList = data["PaymentTermList"];
               }  else{
                  this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                }
          } ,
          (error: any) => {
           this.messageService.showMessage('Some error occured.',this.messageType.Error);
          });
    }

    public GetInvoiceType()
    {
        this._httpService.ajaxPost('Common/GetParameters',this.parameterType.InvoiceType).subscribe(
            data=>{
                if(data["Error"] == null)
                {
                this.InvoiceData.InvoiceType=1;
                 this.InvoiceTypeList = data["ParameterList"];
                }  else{
                  this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                }
          } ,
          (error: any) => {
             this.messageService.showMessage('Some error occured.',this.messageType.Error);
          });
    }

    public getProducts()
    {
       var productataPrm = {ProductId :null,ProductType:null,CategoryId :null,VATCode:null };
        this._httpService.ajaxPost('Invoice/GetProductList',productataPrm).subscribe(
            data=>{
             if(data["Error"] == null)
             {
                 this.InvoiceData.ProductId="0";
              this.ProductList = data;
              for(var i = 0 ; i < data.length ; i++){
                this.productNames.push({id:data[i]['ProductId'],text:data[i]['ProductName']});
            }
            if(this.SelectedProductList!=undefined && this.SelectedProductList.length>0)
            {
            for(let Product of this.SelectedProductList){
                let productItem={id:Product.ProductId,text:Product.ProductName,ProductDescription:Product.ProductDescription};
               Product.VatCodeId=Product.VatCodeId;
                Product.selectedProduct=productItem.text;
                this.selectProduct(productItem,productItem);
                //setTimeout(() =>   this.selectProduct(productItem,productItem), 500);
                if(Product.ProductDiscountRate!="0" && Product.ProductDiscountRate!=null){
                    Product.Discount=Product.ProductDiscountRate;
                    Product.ParameterValue=1;
                }
                else if(Product.ProductDiscountAmount!="0" && Product.ProductDiscountAmount!=null){
                    Product.Discount=Product.ProductDiscountAmount;
                    Product.ParameterValue=2;
                }
                else
                {
                    Product.Discount=0;
                    Product.ParameterValue=0;
                }

             }
            }
            // if(this.InvoiceData.isInvoiceEdit==true && this.SelectedProductList[0].ProductId!=null && this.SelectedProductList[0].ProductId!=undefined){
            // for(let Product of this.SelectedProductList){
            //     let productItem={id:Product.ProductId,text:Product.ProductName,ProductDescription:Product.ProductDescription};
            //     Product.selectedProduct=productItem.text;
            //     this.selectProduct(productItem,productItem);
            //     Product.VatCodeId=Product.VATCodeId;
            //     if(Product.ProductDiscountRate!="0" && Product.ProductDiscountRate!=null){
            //         Product.Discount=Product.ProductDiscountRate;
            //         Product.ParameterValue=1;
            //     }
            //     else if(Product.ProductDiscountAmount!="0" && Product.ProductDiscountAmount!=null){
            //         Product.Discount=Product.ProductDiscountAmount;
            //         Product.ParameterValue=2;
            //     }
            //     else
            //     {
            //         Product.Discount=0;
            //         Product.ParameterValue=0;
            //     }
            //  }
            // }

             this.productNames = this.productNames.slice();
             }  else{
              this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
             }
       } ,
       (error: any) => {
         this.messageService.showMessage('Some error occured.',this.messageType.Error);
       });
    }

    public getRates()
    {
        this._httpService.ajaxPost('Common/GetParameters',this.parameterType.RateType).subscribe(
            data=>{
                if(data["Error"] == null)
                {
                    this.InvoiceData.SimplifiedDiscountRateId="0";
                    this.InvoiceData.RateId="0";
                 this.RateList = data["ParameterList"];
                 this.SimplifiedDiscountRateList = data["ParameterList"];
               }  else{
                  this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                }
          } ,
          (error: any) => {
           this.messageService.showMessage('Some error occured.',this.messageType.Error);
          });
    }

    public getParamters()
    {
           this._httpService.ajaxPost('Invoice/GetParameters',null).subscribe(
                 data=>{
                  if(data["Error"] == null)
                  {
                   this.VATTypeList = data;
                  }  else{
                    this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                  }
            } ,
            (error: any) => {
             this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
    }

    public getParameterTypes()
    {
            this._httpService.ajaxPost('Invoice/GetParameterTypes',null).subscribe(
                 data=>{
                      this.parameterTypeData = data;
                    for(var i = 0 ; i < data.length ; i++){
                        this.parameterTypeNames.push({id:i,text:data[i]['ParameterTypeText']});
                    }
                     this.parameterTypeNames = this.parameterTypeNames.slice();
             } ,
            (error: any) => {
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
    }


    cancelInvoice(modelcomp:any,cancel){
                     modelcomp.show();
     //   this.addUpdateInvoice(cancel)

    }

    public addUpdateInvoice(cancel)
    {


        if(this.isInvoiceFormValid()){


          if(cancel==true ){



  this.InvoiceData.DiscountAmount= 0;
  this.InvoiceData.InvoiceDiscountRate= 0;
  this.InvoiceData.InvoiceTotal= "0";
  this.InvoiceData.PreTaxExemptTotal= 0;
  this.InvoiceData.PreTaxStdTotal= 0;
  this.InvoiceData.PreTaxTotal= "0";
  this.InvoiceData.PreTaxZeroTotal= 0;
  this.InvoiceData.SimplifiedDiscount= 0;
  this.InvoiceData.SimplifiedDiscountRateId= 0;
  this.InvoiceData.SimplifiedVATCodeId= 0;
  this.InvoiceData.TotalVAT="0";
 this.InvoiceData.ProductList.forEach(element => {

    element.Amount= "0";
  element.Discount= 0;
  element.PreTax= "0";
  element.PreTaxAmount= "0";
  element.ProductDiscountAmount= 0;
  element.ProductDiscountRate= 0;
  element.PurchaseRate=0;
  element.SellRate= 0;
  element.SimplifiedDiscount= 0;
  element.Tax = "0";
  element.TaxAmount= "0";
  element.TotalAmount= 0;
  element.TotalTaxableAmount= 0;
  element.TotalVATAmount= 0;

 });

        }
            this.spinnerVisible = true;
            this.InvoiceData.CreatedBy =1;//this.userDetails.ProfileId;
            if( this.invoiceIdcopy=="1")
            {
                    debugger
                    this.InvoiceData.TaxInvoiceId=0;

                    this.InvoiceData.InvoiceNumber=null;
                    for(let Product of this.InvoiceData.ProductList){
                     Product.TaxInvoiceId=0;
                     Product.TAXInvoiceDetailId=0
                                        }

                  }
             if(this.InvoiceData.InvoiceDate != null)
                  this.InvoiceData.InvoiceDateString= this.InvoiceData.InvoiceDate.getDate() + "/" + (this.InvoiceData.InvoiceDate.getMonth() + 1) + "/" + this.InvoiceData.InvoiceDate.getFullYear()
            if(this.InvoiceData.DeliveryDate != null)
                  this.InvoiceData.DeliveryDateString= this.InvoiceData.DeliveryDate.getDate() + "/" + (this.InvoiceData.DeliveryDate.getMonth() + 1) + "/" + this.InvoiceData.DeliveryDate.getFullYear()
                  if(this.InvoiceData.PaymentRecdDate != null)
                  this.InvoiceData.PaymentRecdDateString= this.InvoiceData.PaymentRecdDate.getDate() + "/" + (this.InvoiceData.PaymentRecdDate.getMonth() + 1) + "/" + this.InvoiceData.PaymentRecdDate.getFullYear()

            this._httpService.ajaxPost('Invoice/AddUpdateInvoive',this.InvoiceData).subscribe(
                data=>{
                    if(data["MessageTypeValue"] == 1){
                      //this.getInvoice();
                    }
                     this.messageService.showMessage(data["Text"],data["MessageTypeValue"].toString());
                     this.spinnerVisible = false;
                     localStorage.setItem("invoiceId", null);
                     localStorage.setItem("invoiceIdcopy", null);
                     setTimeout(() => this._router.navigate(['invoicelist']), 1500);
            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
        }
    }


    public updateInvoiceDetails(invoiceId)
    {


        for(var i = 0 ; i < this.invoiceDetailData.length ; i++){

            var invoiceDetailObject = {
                InvoiceId : invoiceId,
                InvoiceDetailId : this.invoiceDetailData[i].InvoiceDetailId,
                ProductID: this.invoiceDetailData[i].ProductID,
                ProductNotes: this.invoiceDetailData[i].ProductNotes,
                Quantity: this.invoiceDetailData[i].Quantity,
                Rate: this.invoiceDetailData[i].Rate,
                Amount : this.invoiceDetailData[i].Amount,
                LineNo : this.invoiceDetailData[i].LineNo

            };

            var dataToSend = {
                invoiceDetailModel : invoiceDetailObject,
                isDeleted : false
            };

            this._httpService.ajaxPost('Invoice/UpdateInvoiceDetails',dataToSend).subscribe(
                 data=>{

                      alert("invoice saved to db");

            } ,
            (error: any) => {

            });

            }

           // this.generatePdf(invoiceId);
    }

    public addInvoiceDetails(invoiceId)
    {

        for(var i = 0 ; i < this.invoiceDetailData.length ; i++){

            var invoiceDetailObject = {
                InvoiceId : invoiceId,
                InvoiceDetailId : this.invoiceDetailData[i].InvoiceDetailId,
                ProductID: this.invoiceDetailData[i].ProductID,
                ProductNotes: this.invoiceDetailData[i].ProductNotes,
                Quantity: this.invoiceDetailData[i].Quantity,
                Rate: this.invoiceDetailData[i].Rate,
                Amount : this.invoiceDetailData[i].Amount,
                LineNo : this.invoiceDetailData[i].LineNo

            };

            this._httpService.ajaxPost('Invoice/AddInvoiceDetails',invoiceDetailObject).subscribe(
                 data=>{

                      alert("invoice saved to db");

            } ,
            (error: any) => {

            });

            }

            //this.generatePdf(this.invoiceId);
    }



  private opened:boolean = false;

 public getDate():number {
    return this.dt && this.dt.getTime() || new Date().getTime();
  }

  public today():void {
    this.dt = new Date();
  }

  public disabled(date:Date, mode:string):boolean {
    return ( mode === 'day' && ( date.getDay() === 0 || date.getDay() === 6 ) );
  }

  public open():void {
    this.opened = !this.opened;
  }

  public clearDate():void {
    this.dt = void 0;
  }

  public toggleMin():void {
    this.dt = new Date(this.minDate.valueOf());
  }

  public SetPaymentDate(){
    if(this.InvoiceData.InvoiceDate == null || this.InvoiceData.InvoiceDate =="" || this.InvoiceData.InvoiceDate==undefined)
      {
        this.messageService.showMessage('Plesae select date',this.messageType.Error);
        this.InvoiceData.PaymentTermId=0;
          return;
      }
      if(this.InvoiceData.PaymentTermId!=0)
      {
        let paymentTerm:any=this.PaymentTermList.filter((item) => item.PaymentTermId == this.InvoiceData.PaymentTermId)[0];
        this.InvoiceData.PaymentRecdDate= new Date(JSON.parse(JSON.stringify(this.InvoiceData.InvoiceDate)));
        this.minDatePayment=new Date(this.InvoiceData.InvoiceDate);
        this.InvoiceData.PaymentRecdDate=new Date(this.InvoiceData.PaymentRecdDate.setDate(this.InvoiceData.PaymentRecdDate.getDate()+paymentTerm.NoOfDays));
        this.maxDatePayment=new Date(this.InvoiceData.PaymentRecdDate);
      }
      else{
          this.InvoiceData.PaymentRecdDate="";
      }
  }
  public GetQuotes(value:any):void{
    this.InvoiceData.CustomerId = value.id;
    this._httpService.ajaxPost('Invoice/getCustomerQuote',this.InvoiceData.CustomerId).subscribe(
      data=>{
          //alert("pdf generated");
          debugger
          this.QuoteDetails = data;


} ,
(error: any) => {

});
  }
 public selectCustomer(value:any):void {
   debugger
    this.InvoiceData.CustomerId = value.id;
    if(this.CustomerList!=null && this.CustomerList!=undefined)
    {
    let Customer:any=this.CustomerList.filter((item) => item.CustomerId == value.id)[0];
    if(this.InvoiceData.isInvoiceEdit!=true||  this.invoiceIdcopy=="1"){

      if(this.invoiceIdcopy=="1"){
        this.InvoiceData.AttentionOf =null;

        this.InvoiceData.CustomerVATNo=null;
        this.InvoiceData.CurrencyId=null;
        this.InvoiceData.ConversionRate=null;
        this.InvoiceData.CurrencySymbol=null;
        this.InvoiceData.PlaceOfSupply=null;

        this.InvoiceData.PlaceOfSupply=null;
      }
    this.InvoiceData.BillingAddress =Customer.Address.trim();
    if(Customer.FirstName!=null && Customer.FirstName!=undefined)
    this.InvoiceData.AttentionOf =Customer.FirstName.trim()+' '+Customer.LastName.trim();
    if(Customer.VATNo!=null && Customer.VATNo!=undefined)
    this.InvoiceData.CustomerVATNo=Customer.VATNo.trim();
    this.InvoiceData.CurrencyId=Customer.CurrencyId;
    this.InvoiceData.ConversionRate=Customer.ConversionRate;
    this.InvoiceData.CurrencySymbol=Customer.CurrencySymbol;
    this.InvoiceData.PlaceOfSupply=Customer.StateId;
    if(Customer.CountryId!=null && Customer.CountryId!=undefined && Customer.CountryId==1)
    this.InvoiceData.PlaceOfSupply=Customer.StateId;
    else
    this.InvoiceData.PlaceOfSupply=0;
    this.InvoiceData.InvoiceDate=  new Date();
    if(Customer.InvoiceStartDate!=null && Customer.InvoiceStartDate!=undefined && Customer.InvoiceStartDate!="")
    this.minDate=new Date(Customer.InvoiceStartDate);
    else
    this.minDate=new Date();

    this.maxDate=new Date();
    if(Customer.VATNo!=null)
    this.InvoiceData.CustomerVATNo =Customer.VATNo.trim();
    else
    this.InvoiceData.CustomerVATNo ="";
    }

   }

  }
  public selectExecutive(value:any):void {
    console.log('Selected value is: ', value);
    this.selectedExecutiveId =  this.executiveData[value.id].ExecutiveId;

    this.invoiceData.ExecId = this.executiveData[value.id].ExecutiveId;
  }

  public selectDivision(value:any):void {
    console.log('Selected value is: ', value);
    this.selectedDivisionId =  this.divisionData[value.id].ParameterId;

    this.invoiceData.DivisionId = this.divisionData[value.id].ParameterId;
  }

  public selectCurrency(value:any):void {
    console.log('Selected value is: ', value);
    this.selectedCurrencyId =  this.currencyData[value.id].CurrencyId;
    this.InvoiceData.ConversionRate = this.currencyData[value.id].ConversionRate;

    this.invoiceData.CurrencyId = this.currencyData[value.id].CurrencyId;
  }


  public selectProduct(value:any,value1:any):void {
    debugger
    value.selectedCustomer='Select Product';
    value1.ProductId=value.id;
    if(this.ProductList!=null && this.ProductList!=undefined && value.id!="0")
    {
    this.invoiceProductItem.Product =this.ProductList.filter((item) => item.ProductId == value.id)[0].ProductName.trim();
    this.invoiceProductItem.ProductID = value.id;
    this.selectedProductId =  value.id;
    if(this.InvoiceData.isInvoiceEdit !=true){
        let productItem=this.ProductList.filter((item) => item.ProductId == value.id)[0];
        if(productItem.ProductDescription!=null && productItem.ProductDescription!=undefined)
        value1.ProductDescription=productItem.ProductDescription.trim();
        if(productItem.UOM!=null && productItem.UOM!=undefined)
        value1.UOMId=this.ProductList.filter((item) => item.ProductId == value.id)[0].UOM;
        else
        value1.UOMId=0;
        }
        else{
            value1.ProductDescription=value.ProductDescription;
        }
    }

  }


public backtolist(){
    this._router.navigate(['invoicelist']);
}
  public selected(value:any):void {
    console.log('Selected value is: ', value);
  }

  public removed(value:any):void {
    console.log('Removed value is: ', value);
  }

  public refreshValue(value:any):void {
    this.value = value;
  }

  public itemsToString(value:Array<any> = []):string {
    return value
      .map((item:any) => {
        return item.text;
      }).join(',');
  }

public udpateProductAmount(){

    if(this.invoiceProductItem.Quantity != null && this.invoiceProductItem.Rate != null)
    this.invoiceProductItem.Amount = (parseInt(this.invoiceProductItem.Quantity) *  parseInt(this.invoiceProductItem.Rate)).toString();
}

  public addProductToBill()
    {
        if(this.isProductFormValid())
        {

            let invoiceItem = this.invoiceProductItem;
            let enteredProduct = invoiceItem.Product;
            let enteredInvoiceDetailId = invoiceItem.InvoiceDetailId;
            let enteredProductId = invoiceItem.ProductID;
            let enteredQuantity = invoiceItem.Quantity;
            let enteredRate = invoiceItem.Rate;
            let enteredAmount = invoiceItem.Amount;
            let enteredNotes = invoiceItem.ProductNotes;

            this.invoiceDetailData.push({Product:enteredProduct,
                InvoiceDetailId:enteredInvoiceDetailId,
                ProductId:enteredProductId,
                Quantity:enteredQuantity,
                Rate:enteredRate,
                Amount:parseInt(enteredQuantity) * parseInt(enteredRate),
                ProductNotes:enteredNotes
            });

            this.invoiceProductItem.Product = "";
            this.invoiceProductItem.ProductID = "";
            this.invoiceProductItem.Quantity = "";
            this.invoiceProductItem.Rate = "";
            this.invoiceProductItem.ProductNotes = "";
            this.invoiceProductItem.Amount = null;

            if(this.invoiceData.InvoiceAmount == undefined)this.invoiceData.InvoiceAmount=0;
            if(this.invoiceData.FinalAmount == undefined)this.invoiceData.FinalAmount=0;
            this.invoiceData.InvoiceAmount = this.invoiceData.InvoiceAmount + (parseInt(enteredQuantity) * parseInt(enteredRate));
            this.invoiceData.FinalAmount = this.invoiceData.InvoiceAmount + (parseInt(enteredQuantity) * parseInt(enteredRate));
        }
        else{

        }
    }



public printdiv(){

    var printContents = document.getElementById('invoicebody').innerHTML;
  var popupWin = window.open('', '_blank', 'width=300,height=300');
  popupWin.document.open();
  popupWin.document.write('<html><head><link rel="stylesheet" type="text/css" href="assets/css/style.css" /></head><body onload="window.print()">' + printContents + '</body></html>');
  popupWin.document.close();
}

public generatePdf(){

    this._httpService.ajaxPost('Invoice/GenerateInvoice',this.InvoiceData.TaxInvoiceId).subscribe(
                data=>{
                    //alert("pdf generated");
                    this.invoiceDownloadLink = data;
                    this.InvoiceFile=data;
                    let sdfsdf = this.invoiceDownloadLink;

                    window.open(this.InvoicePath+this.InvoiceFile);
        } ,
        (error: any) => {

        });
}

public GetQuote(){
  if(this.QuoteId !=null&&this.QuoteId !=0 &&this.QuoteId !="0" ){
    debugger
     this.spinnerVisible = true;
      this._httpService.ajaxPost('Invoice/GetQuotesList',this.QuoteId ).subscribe(
         data=>{
                 this.InvoiceTempData = data[0];
                 this.InvoiceData.isInvoiceEdit = true;
                 this.InvoiceData.FooterText=this.InvoiceTempData.FooterText;
                 this.InvoiceData.CurrencyId=this.InvoiceTempData.CurrencyId;
                 this.InvoiceData.CustomerVATNo=this.InvoiceTempData.CustomerVATNo;
                 this.InvoiceData.LPONumber=this.InvoiceTempData.LPONumber;
                 this.InvoiceData.ConversionRate=this.InvoiceTempData.ConversionRate;
                 this.InvoiceData.PaymentTermId=this.InvoiceTempData.PaymentTermId;
                 this.InvoiceData.InvoiceType=this.InvoiceTempData.ITypeValue;
                 this.InvoiceData.SalesExecutiveId=this.InvoiceTempData.SalesExecutiveId;
                 this.InvoiceData.BusinessDivisionId=this.InvoiceTempData.BusinessDivisionId;
                 this.InvoiceData.PlaceOfSupply=this.InvoiceTempData.PlaceOfSupply;
                // this.VatCodeId



                 this.GetEditorComponent( this.InvoiceData.FooterText);

                 //this.minDate=new Date(this.InvoiceData.QuoteDate);
                 debugger
               //  this.InvoiceData.VATType=this.InvoiceData.VTypeValue;

                 this.SelectedProductList=data[0].ProductList;

                 if(this.SelectedProductList!=null&& this.SelectedProductList!=undefined)
               { if(this.ProductList.length>0 && this.ProductList!=undefined)
                 {
                 for(let Product of this.SelectedProductList){
                     let productItem={id:Product.ProductId,text:Product.ProductName,ProductDescription:Product.ProductDescription};
                    Product.VatCodeId=Product.VATCodeId;
                     Product.selectedProduct=productItem.text;
                     setTimeout(() =>   this.selectProduct(productItem,productItem), 1000);
                     if(Product.ProductDiscountRate!="0" && Product.ProductDiscountRate!=null){
                         Product.Discount=Product.ProductDiscountRate;
                         Product.ParameterValue=1;
                     }
                     else if(Product.ProductDiscountAmount!="0" && Product.ProductDiscountAmount!=null){
                         Product.Discount=Product.ProductDiscountAmount;
                         Product.ParameterValue=2;
                     }
                     else
                     {
                         Product.Discount=0;
                         Product.ParameterValue=0;
                     }

                  }
                  if(this.CurrencyList.length>0 && this.CurrencyList!=undefined){
                     setTimeout(() =>  this.SetRate(), 1500);
                    }
                 }
               }
               else{
                 this.SelectedProductList=[];
               }
                 setTimeout(() =>    this.spinnerVisible = false, 1000);
           } ,
          (error: any) => {
            this.spinnerVisible = false;
            this.messageService.showMessage('Some error occured.',this.messageType.Error);
          });
  }

}

public gotoInvoiceCopy(modalComp:any,prmInvoiceId){
  debugger
  modalComp.show();

  this.CopyInvoiceId = JSON.parse(JSON.stringify(prmInvoiceId));
  this.IsEditable  = 1;
 }

 public CopyItem(modalComp:any){
  this.InvoiceData.TaxInvoiceId=this.CopyInvoiceId
  this.invoiceIdcopy="1";
    if(this.InvoiceData.TaxInvoiceId != null && this.InvoiceData.TaxInvoiceId !="null" && this.InvoiceData.TaxInvoiceId != "" && this.InvoiceData.TaxInvoiceId != undefined)
    {
       this.getInvoice();
    }
    if( this.invoiceIdcopy=="1")
    { this.spinnerVisible =true;
      this.InvoiceData.TaxInvoiceId=null;
      this.InvoiceData.InvoiceNumber=null;
      this.InvoiceData.InvoiceDate =null;
      this.InvoiceData.DeliveryDate =null;
      this.InvoiceData.PaymentRecdDate=null;
      this.spinnerVisible =false;
      this.IsEditable  = 1;
    }
    modalComp.hide();
 }
 public cancelItem(modalComp:any){

      modalComp.show();
 }


}
