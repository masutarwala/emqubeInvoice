import { Component, OnInit,ViewChild, ElementRef, PipeTransform,ViewContainerRef } from '@angular/core';
import { Router } from '@angular/router';
import {Pipe} from '@angular/core';
import { Observable } from 'rxjs/Observable';
import 'rxjs/Rx';
import {HTTPService} from '../services/http.service';
import { MessageService } from '../common/message.service';
import {Constants} from '../common/Constants';
import { ToastsManager } from 'ng2-toastr/ng2-toastr';

declare var $:any;

@Component({
  templateUrl: 'customer.component.html',
  providers: [HTTPService,MessageService]
})

@Pipe({ name: 'searchfilter' })

export class CustomerComponent implements OnInit {
  currencyList: any[];

  public shippingAddress : any =true;
  public filterQuery = '';
  public constants: Constants;
  public messageType:any;
  public spinnerVisible : any = false;
  public billingStateList :any =[];
  public shippingStateList :any =[];
  public countryList :any[];
  public userDetail : any;
  public modalData : any ={};
  public customerData : any =[];
  constructor(private _httpService: HTTPService,private messageService: MessageService,public toastr: ToastsManager, vcr: ViewContainerRef) {
    this.toastr.setRootViewContainerRef(vcr);
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
  }


  ngOnInit(){
     this.userDetail = JSON.parse(localStorage.getItem("userDetails"));
      this.getCustomers();
      this.getCountry();
      this.modalData.BillingAddress ={};
      this.modalData.ShippingAddress = {};
      this.getCurrencies();
  }

  public getCustomers()
    {

            this._httpService.ajaxPost('Invoice/GetCustomerList',null).subscribe(
                 data=>{
                   this.customerData = data;

            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
    }

    public getBillingState()
    {
          if(this.modalData.BillingAddress.CountryId == 0)
          {
          this.modalData.BillingAddress.StateId == 0;
          this.billingStateList =[];
          }
          else{
            this._httpService.ajaxPost('Common/GetState',this.modalData.BillingAddress.CountryId).subscribe(
                 data=>{
                  if(data["Error"] == null)
                  {
                   this.billingStateList = data["StateList"];
                  }  else{
                    this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                  }
            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
          }
    }
    public getShippingState()
    {
      if(this.modalData.ShippingAddress.CountryId == 0)
      {
      this.modalData.ShippingAddress.StateId == 0;
      this.shippingStateList =[];
      }
      else{
            this._httpService.ajaxPost('Common/GetState',this.modalData.ShippingAddress.CountryId).subscribe(
                 data=>{
                  if(data["Error"] == null)
                  {
                   this.shippingStateList = data["StateList"];
                  }  else{
                    this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                  }
            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
          }
    }

    public getCountry()
    {
            this._httpService.ajaxPost('Common/GetCountry').subscribe(
                 data=>{
                  if(data["Error"] == null)
                  {
                   this.countryList = data["CountryList"];
                  }  else{
                    this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                  }
            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            });
    }

 public addEditCustomer(modalComp:any){
debugger
   if(this.isCustomerFormValid())
   {
    this.spinnerVisible = true;
     this.modalData.SiteUserId = this.userDetail.ProfileId;
     this.modalData.CustomerTypeValue = 2;
     this._httpService.ajaxPost('Invoice/AddCustomer',this.modalData).subscribe(
                data=>{
                  if(data["MessageTypeValue"] == 1){
                    this.getCustomers();
                    modalComp.hide();
                  }
                   this.messageService.showMessage(data["Text"],data["MessageTypeValue"].toString());
                   this.spinnerVisible = false;
          } ,
          (error: any) => {
            this.spinnerVisible = false;
            this.messageService.showMessage('Some error occured.',this.messageType.Error);
          });

   }

 }

 public isCustomerFormValid(){
     let isValid:boolean = true;
debugger
     if(this.modalData.CustomerName == null || this.modalData.CustomerName == "" || this.modalData.CustomerCode == undefined)
      {
        this.messageService.showMessage('Plesae enter customer name',this.messageType.Warning);
          isValid = false;
      }
      else if(this.modalData.BillingAddress.Address == null || this.modalData.BillingAddress.Address == undefined || this.modalData.BillingAddress.Address == "")
      {
        this.messageService.showMessage('Plesae enter Billing Address',this.messageType.Warning);
          isValid = false;
      }
      else if(this.modalData.BillingAddress.CountryId == null || this.modalData.BillingAddress.CountryId == undefined || this.modalData.BillingAddress.CountryId == ""  || this.modalData.BillingAddress.CountryId == 0)
      {
        this.messageService.showMessage('Plesae enter Billing Country',this.messageType.Warning);
          isValid = false;
      }
      else if(this.modalData.CurrencyId == null || this.modalData.CurrencyId == "" || this.modalData.CurrencyId == undefined || this.modalData.CurrencyId == "null")
      {
        this.messageService.showMessage('Plesae enter Currency',this.messageType.Warning);
          isValid = false;
      }
      else if(this.modalData.FirstName == null || this.modalData.FirstName == "" || this.modalData.FirstName == undefined)
      {
        this.messageService.showMessage('Plesae enter Contact Person Name',this.messageType.Warning);
          isValid = false;
      }
      else if( ( this.modalData.VATEligible == true)&&( this.modalData.VATNo == null || this.modalData.VATNo == "" || this.modalData.VATNo == undefined))
      {
        this.messageService.showMessage('Plesae enter VAT No',this.messageType.Warning);
          isValid = false;
      }
       else if(this.modalData.IsIndividual == false && ( this.modalData.CustomerCode == null || this.modalData.CustomerCode == "" || this.modalData.CustomerCode == undefined))
      {
        this.messageService.showMessage('Plesae enter customer code',this.messageType.Warning);
          isValid = false;
      }
      else if(this.shippingAddress == false && (this.modalData.ShippingAddress.Address == null || this.modalData.ShippingAddress.Address == undefined || this.modalData.ShippingAddress.Address == ""))
      {
        this.messageService.showMessage('Plesae enter Billing Address',this.messageType.Warning);
          isValid = false;
      }
     return isValid;
 }
 public getCurrencies()
 {
     this._httpService.ajaxPost('Invoice/GetCurrencyList',null).subscribe(
         data=>{
          if(data["Error"] == null)
          {
           this.currencyList = data;
          }  else{
            this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
          }
    } ,
    (error: any) => {
      this.spinnerVisible = false;
      this.messageService.showMessage('Some error occured.',this.messageType.Error);
    });
 }
public onCheckBoxChange ()
{
  if(this.shippingAddress)
  this.modalData.ShippingAddress =Object.assign({}, this.modalData.BillingAddress);
  this.modalData.ShippingAddress.AddressId = 0;
  if(this.modalData.ShippingAddress.CountryId != 0 && this.modalData.ShippingAddress.CountryId != null)
  this.getShippingState();
}

 public addNewItem(modalComp:any,Iscustomer){
   modalComp.show();
   this.modalData.CustomerId = "";
   this.modalData.CustomerName = "";
   this.modalData.FirstName = "";
   this.modalData.LastName = "";
   this.modalData.Designation = "";
   this.modalData.CustomerAddress = "";
   this.modalData.Phone = "";
   this.modalData.FAX = "";
   this.modalData.Mobile = "";
   this.modalData.Email = "";
   this.modalData.Website = "";
   this.modalData.Remark = "";
   this.modalData.IsActive = true;
   this.modalData.IsIndividual =false;
   this.modalData.BillingAddress ={};
   this.modalData.BillingAddress.StateId =0;
   this.modalData.BillingAddress.CountryId = 0;
   this.modalData.ShippingAddress ={};
   this.modalData.ShippingAddress.StateId =0;
   this.modalData.ShippingAddress.CountryId = 0;
   this.modalData.CustomerCode ="";
   this.modalData.CurrencyId ="null";
   this.shippingAddress = true;
   this.modalData.IsProspect=false;
   this.modalData.Prospect=false;
   this.modalData.VATEligible=false;
 }

 public editItem(modalComp:any,item:any){
  this.shippingAddress = false;
   this._httpService.ajaxPost('Invoice/GetCustomer',item.CustomerId).subscribe(
    data=>{
      this.modalData = data;
      if(this.modalData.BillingAddress.CountryId != 0 && this.modalData.BillingAddress.CountryId != null )
      this.getBillingState();

      if(this.modalData.ShippingAddress.CountryId != 0 && this.modalData.ShippingAddress.CountryId != null )
      this.getShippingState();
      if(this.modalData.IsProspect==true)
           this.modalData.Prospect=true;
      modalComp.show();
     } ,
    (error: any) => {
      this.spinnerVisible = false;
      this.messageService.showMessage('Some error occured.',this.messageType.Error);
    });
 }


}
