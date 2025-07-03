import { Component, OnInit,ViewChild, ElementRef, PipeTransform ,ViewContainerRef} from '@angular/core';
import { Router } from '@angular/router';
import {Pipe} from '@angular/core';
import { Observable } from 'rxjs/Observable';
import 'rxjs/Rx';
import {HTTPService} from '../../services/http.service';
import { MessageService } from '../../common/message.service';
import {Constants} from '../../common/Constants';
import { ToastsManager } from 'ng2-toastr/ng2-toastr';


declare var $:any;

@Component({
  selector: 'app-invoicelist',
  templateUrl: 'invoicelist.component.html',
  providers: [HTTPService,MessageService],
  styles:[' .table th,.table td { padding: 0.25rem;']
})

@Pipe({ name: 'searchfilter' })

export class InvoicelistComponent implements OnInit {

  public invoiceList : any =[];
  public userDetail : any;
  public constants: Constants;
  public messageType:any;
  public parameterType : any;
  public spinnerVisible : any = false;
  public filterQuery:any;
  public filterCustomerName:any;
  public filterDivision:any;
  public filterSalesExecutive:any;
  public filterYear:any=new Date().getFullYear();
  public InvoiceFilter={};
  public Filter={};
  public  minDate:Date = new Date();
  public maxDate:Date
  public InvoicePaidDate:any;
  public modelData:any={};
  public InvoiceData:any={};
  private invoiceDownloadLink : any;
  public InvoicePath:any;
  public baseURL:any;
  public InvoiceFile:any;
  public invoiceYearList : any =[];
  public filterFlag: any;
  public filterPaid: any;
  public filterMonth:any;
  public MonthData: any[];
  invoiceListCopy: any[];
  constructor(private _httpService: HTTPService, private _router: Router,private messageService: MessageService,public toastr: ToastsManager, vcr: ViewContainerRef) {
    this.toastr.setRootViewContainerRef(vcr);
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
    this.parameterType = this.constants.ParameterType;
    this.baseURL=_httpService.baseURL;
  }


  ngOnInit(){
    this.InvoicePath=this.baseURL+"/Documents/Invoice/";
    this.filterYear=new Date().getFullYear();
    this.filterPaid =0;
    this.filterMonth =new Date().getMonth()+1
    this.Filter = {  'filterCustomerName':this.filterCustomerName,'filterDivision':this.filterDivision,'filterSalesExecutive':this.filterSalesExecutive,'filterYear':this.filterYear,'filterQuery':this.filterQuery };

    this.InvoiceFilter={InvoiceNumber:"",CustomerName:"",DivisionName:""};
    this.userDetail = JSON.parse(localStorage.getItem("userDetail"));
    localStorage.setItem("invoiceId", null);
      this.getInvoiceList();
      this.getInvoiceyear();
      // this.getInvoiceMonth();
      this.InvoiceData.PaymentRecdDate="";
      $("#PaymentDate").attr("autocomplete", "off");
      this.filterFlag=JSON.parse(localStorage.getItem('InvoiceFilters'));
      if(this.filterFlag!=null && typeof this.filterFlag != 'undefined'){
        this.Filter=JSON.parse(localStorage.getItem('InvoiceFilters'));
        this.filterCustomerName=this.Filter['filterCustomerName'];
        this.filterDivision=this.Filter['filterDivision'];
        this.filterSalesExecutive=this.Filter['filterSalesExecutive'];

        this.filterYear= this.Filter['filterYear'];
        this.filterPaid=this.Filter['filterPaid'];
        this.filterQuery=this.Filter['filterQuery'];
        this.filterMonth=this.Filter['filterMonth'];


      }

        localStorage.removeItem("InvoiceFilters")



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




 private value:any = [''];


 private selectedExecutiveId:any = [];

public gotoInvoive(prmInvoiceId){
  debugger
  var item = null;
  var IsEditable = 1;
  if(prmInvoiceId != null)
  {
     item = this.invoiceListCopy.filter(item =>item.TaxInvoiceId== prmInvoiceId)[0];
     IsEditable = item.IsEditable;
  }
  localStorage.setItem("invoiceId", prmInvoiceId);
  localStorage.setItem("IsEditable", IsEditable.toString());
  localStorage.setItem("invoiceIdcopy",null);
  this._router.navigate(['createinvoice']);
  this.setFilters();
}

public getInvoiceyear(){
  //this.spinnerVisible=true;
  this._httpService.ajaxPost('Invoice/getInvoiceYear').subscribe(
    data=>{
      debugger
      this.invoiceYearList = data;

    //  this.spinnerVisible=false;
} ,
(error: any) => {
 //this.spinnerVisible = false;
 this.messageService.showMessage('Some error occured.',this.messageType.Error);
});
}
public gotoInvoiceCopy(prmInvoiceId){

    localStorage.setItem("invoiceId", prmInvoiceId);
    localStorage.setItem("invoiceIdcopy","1");
    this._router.navigate(['createinvoice']);
    this.setFilters();
 }


 public addNewItem(modalComp:any,item:any){
   this.InvoiceData=item;
   // this.InvoiceData.TaxInvoiceId=item.TaxInvoiceId;
    //this.InvoiceData.PayemntRecdDate= item.PaymentRecdDate;
    //this.InvoiceData.InvoiceDate=item.InvoiceDate
    if(this.InvoiceData.PaymentRecdDate != null)
    this.InvoiceData.PayemntRecdDate= new Date(this.InvoiceData.InvoiceDate);
    this.minDate=new Date(this.InvoiceData.InvoiceDate);

  this.maxDate=new Date();
    modalComp.show();
  //$("#PaymentDate").datepicker("update", $(this).attr("enddate"));
 }


 public clearFilter() {

   this.filterQuery="";
   this.filterCustomerName="";
   this.filterDivision="";
   this.filterSalesExecutive="";
   this.filterYear=new Date().getFullYear();
   this.filterPaid ="0";
   this.filterMonth =new Date().getMonth()+1;

}

setFilters() {

  this.Filter = {  'filterCustomerName':this.filterCustomerName,'filterDivision':this.filterDivision,'filterSalesExecutive':this.filterSalesExecutive,'filterYear':this.filterYear,'filterPaid':this.filterPaid,'filterQuery':this.filterQuery,'filterMonth':this.filterMonth };
  localStorage.setItem("InvoiceFilters",JSON.stringify(this.Filter));
}

 public getInvoiceList()
    {
      this.spinnerVisible=true;
      this._httpService.ajaxPost('Invoice/GetInvoiceList').subscribe(
        data=>{
          this.invoiceList = data;
          this.invoiceListCopy = JSON.parse(JSON.stringify(data)) ;
          if(this.filterYear.toString() !="0")
          this.invoiceList=this.invoiceListCopy.filter(item =>item.InvoiceDateString.toLowerCase().indexOf(this.filterYear.toString()) > -1)

          this.spinnerVisible=false;
   } ,
   (error: any) => {
     this.spinnerVisible = false;
     this.messageService.showMessage('Some error occured.',this.messageType.Error);
   });
            // this._httpService.ajaxPost('Invoice/GetInvoices',null).subscribe(
            //      data=>{

            //           for(var i=0;i<data.length;i++){

            //             this.invoiceData.push({
            //               InvoiceId:data[i].InvoiceId,
            //               InvoiceNo:data[i].InvoiceNo,
            //               RFQ:data[i].RFQ,
            //               DivisionId:data[i].DivisionId,
            //               ExecId:data[i].ExecId,
            //               InvoiceDate:data[i].InvoiceDate,
            //               CustomerId:data[i].CustomerId,
            //               CustomerName:data[i].CustomerId,
            //               CurrencyId:data[i].CurrencyId,
            //               InvoiceAmount:data[i].InvoiceAmount,
            //               FinalAmount:data[i].FinalAmount,
            //               Narration:data[i].Narration,
            //               PaymentTerms:data[i].PaymentTerms
            //             });

            //             for(var k=0;k<this.customerData.length;k++){

            //               if(this.invoiceData[i].CustomerId == this.customerData[k].CustomerId){
            //                 this.invoiceData[i].CustomerName = this.customerData[k].CustomerName;
            //                 console.log(this.invoiceData[i]);
            //                 break;
            //               }

            //             }

            //             console.log(this.invoiceData);

            //         }

            // } ,
            // (error: any) => {

            // });
    }

    public generatePdf(TaxInvoiceId){

      this._httpService.ajaxPost('Invoice/GenerateInvoice',TaxInvoiceId).subscribe(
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
  public getCustomers()
    {
            this._httpService.ajaxPost('Invoice/GetCustomers',null).subscribe(
                 data=>{

                   this.customerData = data;

                   this.getInvoiceList();

            } ,
            (error: any) => {
                  this.getInvoiceList();
            });
    }

    // public getInvoiceMonth()
    // {
    //         this._httpService.ajaxPost('Invoice/getInvoiceMonth',null).subscribe(
    //              data=>{

    //                this.MonthData = data;



    //         } ,
    //         (error: any) => {
    //           this.messageService.showMessage('Some error occured.',this.messageType.Error);
    //         });
    // }

    public addPayment(InvoiceData,modalComp:any)
    {

      if(this.InvoiceData.PaymentRecdDate != null)
      this.InvoiceData.PaymentRecdDateString= this.InvoiceData.PaymentRecdDate.getDate() + "/" + (this.InvoiceData.PaymentRecdDate.getMonth() + 1) + "/" + this.InvoiceData.PaymentRecdDate.getFullYear()

      debugger
this._httpService.ajaxPost('Invoice/AddPayment', this.InvoiceData).subscribe(
                 data=>{

                   if(data["MessageTypeValue"] == 1){
                      //this.getInvoice();
                    }
                     this.messageService.showMessage(data["Text"],data["MessageTypeValue"].toString());

                    this.getInvoiceList();
                    modalComp.hide();
                     this.spinnerVisible = false;

            } ,
            (error: any) => {

              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
        }

        changeYear(){
          if(this.filterYear.toString() !="0")
          this.invoiceList=this.invoiceListCopy.filter(item =>item.InvoiceDateString.toLowerCase().indexOf(this.filterYear.toString()) > -1)


        }
    }
