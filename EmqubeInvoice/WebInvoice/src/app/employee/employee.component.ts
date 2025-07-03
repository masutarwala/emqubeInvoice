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
  templateUrl: 'employee.component.html',
  providers: [HTTPService,MessageService]
})

@Pipe({ name: 'searchfilter' })

export class EmployeeComponent implements OnInit {
  
  stateList: any[];
  modalData: any = {};
  countryList: any;
  roleList: any[];
  departmentList: any[];
  userTypeList: any[];
  IsActive :any;
  public constants: Constants;
  public messageType:any;
  public parameterType : any;
  public spinnerVisible : any = false; 
  public userDetail : any;
  public employeeList : any =[];
  public employeeFilterList : any =[];
  constructor(private _httpService: HTTPService,private messageService: MessageService,public toastr: ToastsManager, vcr: ViewContainerRef) { 
    this.toastr.setRootViewContainerRef(vcr);
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
    this.parameterType = this.constants.ParameterType;
    this.IsActive =true;
  }

  
  ngOnInit(){
     this.userDetail = JSON.parse(localStorage.getItem("userDetails"));     
      this.getUsers();     
      this.getCountry();
      this.getDepartment();
      this.getRole();
      this.getUserType();
  } 

  public getUsers()
    {
      
            this._httpService.ajaxPost('Common/GetEmployeeList',null).subscribe(
                 data=>{                  
                   this.employeeList = data;   
                   this.employeeFilterList=this.employeeFilterList=this.employeeList.filter(x=>x.IsActive==1)
            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            }); 
    }

    filterEmployee(){
      if(this.IsActive=="true")
      this.employeeFilterList=this.employeeList.filter(x=>x.IsActive==1)
      else
      this.employeeFilterList=this.employeeList.filter(x=>x.IsActive==0)
    }
    public getUserType()
    {
      
            this._httpService.ajaxPost('Common/GetParameters',this.parameterType.UserType).subscribe(
                 data=>{                        
                   if( data["Error"] == null)
                   {            
                    this.userTypeList = data["ParameterList"];   
                   }else{
                    this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                   }   
            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            }); 
    }
    public getDepartment()
    {
      
            this._httpService.ajaxPost('Common/GetParameters',this.parameterType.Department).subscribe(
                 data=>{
                   if( data["Error"] == null)
                   {            
                    this.departmentList = data["ParameterList"];   
                   }else{
                    this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);
                   }        
            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            }); 
    }

    public  isValid(email) {
      var re = /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
      return re.test(String(email).toLowerCase());
  }
    public getRole()
    {
      
            this._httpService.ajaxPost('Common/GetRoleList',null).subscribe(
                 data=>{                  
                   this.roleList = data;      
            } ,
            (error: any) => {
              this.spinnerVisible = false;
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
            }); 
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

    public getStateList()
    {    
          if(this.modalData.CountryId ==null || this.modalData.CountryId =="null")
          {
          this.modalData.StateId == null;
          this.stateList =[];
          }
          else{
            this._httpService.ajaxPost('Common/GetState',this.modalData.CountryId).subscribe(
                 data=>{ 
                  if(data["Error"] == null)
                  {                                    
                   this.stateList = data["StateList"];                   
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

  public addNewItem  (modalComp: any)
  {
    this.modalData = {};
    this.modalData.StateId = null;
    this.modalData.CountryId = null;
    this.modalData.UserTypeValue = null;
    this.modalData.DepartmentValue = null;
    this.modalData.RoleId = null; 
    this.modalData.IsActive = null;
   
        
    
    modalComp.show();
   
  }

  public editItem  (modalComp: any, item: any)
  {
    this.modalData = item;
    if(item.CountryId != null && item.CountryId != 0)
    this.getStateList();
 
    modalComp.show();
  }

  public addEditEmployee(modalComp : any)
  {
    debugger;
    if(this.isEmployeeFormValid())
    { 
     this.spinnerVisible = true;          
      this.modalData.LoggedInUserId = this.userDetail.ProfileId;
      this._httpService.ajaxPost('Common/AddUpdateEmployee',this.modalData).subscribe(
                 data=>{
                  this.messageService.showMessage(data["Text"],data["MessageTypeValue"].toString());
                   if(data["MessageTypeValue"] == 1){
                     this.getUsers();
                     modalComp.hide();
                   }                    
                    this.spinnerVisible = false;       
           } ,
           (error: any) => {
             this.spinnerVisible = false;
             this.messageService.showMessage('Some error occured.',this.messageType.Error);
           });
 
    }  
    
  }
  isEmployeeFormValid(): any {
    let isValid:boolean = true;
    
         if( this.modalData.FirstName == null || this.modalData.FirstName == "" || this.modalData.FirstName == undefined)
          {
            this.messageService.showMessage('Plesae enter name',this.messageType.Warning);
              isValid = false;
          }
          else if( this.modalData.LastName == null || this.modalData.LastName == "" || this.modalData.LastName == undefined)
          {
            this.messageService.showMessage('Plesae enter last name',this.messageType.Warning);
              isValid = false;
          }else if( this.modalData.Email == null || this.modalData.Email == "" || this.modalData.Email == undefined)
          {
            this.messageService.showMessage('Plesae enter email',this.messageType.Warning);
              isValid = false;
          }
          else if(!this.isValid(this.modalData.Email))
          {
            this.messageService.showMessage('Plesae enter email in correct format',this.messageType.Warning);
              isValid = false;
          }
          else if( this.modalData.UserTypeValue == null || this.modalData.UserTypeValue == "" || this.modalData.UserTypeValue == undefined)
          {
            this.messageService.showMessage('Plesae select user type',this.messageType.Warning);
              isValid = false;
          }
          else if(this.modalData.SiteAccess && ( this.modalData.RoleId == null || this.modalData.RoleId == "" || this.modalData.RoleId == undefined))
          {
            this.messageService.showMessage('Plesae select role',this.messageType.Warning);
              isValid = false;
          }else if((this.modalData.SiteAccess) && ( this.modalData.IsActive == null || this.modalData.IsActive == "null" || this.modalData.IsActive == undefined ))
          {
            // || this.modalData.IsActive == ""
            this.messageService.showMessage('Plesae select status',this.messageType.Warning);
              isValid = false;
          }else if(  (this.modalData.SiteAccess) && (this.modalData.UserName == null || this.modalData.UserName == "null" || this.modalData.UserName == undefined|| this.modalData.UserName.length == 0) )
          {
            // || this.modalData.IsActive == ""
            this.messageService.showMessage('Plesae Enter UserName',this.messageType.Warning);
              isValid = false;
          }else if((this.modalData.SiteAccess) &&(this.modalData.Password == null || this.modalData.Password == "null" || this.modalData.Password == undefined|| this.modalData.Password.length ==0) )
          {
            // || this.modalData.IsActive == ""
            this.messageService.showMessage('Plesae Enter PassWord',this.messageType.Warning);
              isValid = false;
          }
         return isValid;
  }
}



