import { NgModule,Component, OnInit,ViewChild, ElementRef, PipeTransform,ViewContainerRef } from '@angular/core';
import { Router } from '@angular/router';
import {Pipe} from '@angular/core';
import { Observable } from 'rxjs/Observable';
import 'rxjs/Rx';
import {HTTPService} from '../services/http.service';
import { SelectModule } from 'ng2-select';
import { HttpModule } from '@angular/http';
import { ModalModule } from 'ng2-bootstrap/modal';
import { ModalDirective } from 'ng2-bootstrap/modal/modal.component';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TextMaskModule } from 'angular2-text-mask'; 
import { MessageService } from '../common/message.service';
import {Constants} from '../common/Constants';
import { ToastsManager } from 'ng2-toastr/ng2-toastr';
import {CommonService} from '../services/common.service';
@Component({
  templateUrl: 'login.component.html',
  providers: [HTTPService,MessageService,CommonService]
})
export class LoginComponent implements OnInit {
  errorMessage: any;  

  public constants: Constants;
  public messageType:any;
  constructor( private _httpService: HTTPService,private _router: Router,private messageService: MessageService,
    public toastr: ToastsManager, vcr: ViewContainerRef,private _myIPService : CommonService) {
    this.toastr.setRootViewContainerRef(vcr);
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
    this.getIP();
   }

  public spinnerVisible : any = false;
  ngOnInit(): void {
   
  }

  public LoginModel = {
    UserName:"",
    Password:"",
    IPAddress:""
  }; 
  
  getIP() {     ;
    this._myIPService.getIP() .subscribe(
       IPDetails => { this.LoginModel.IPAddress = IPDetails["ip"]; }, 
       error => this.errorMessage = <any>error );
  } 
  public getLogin()
  {   debugger 
    if(this.LoginModel.UserName == "")
    {
      this.messageService.showMessage("Please enter username.",this.messageType.Warning);    
    }
    else   
     if(this.LoginModel.Password == "")
     this.messageService.showMessage("Please enter password.",this.messageType.Warning);
    else
    {
    this.spinnerVisible = true;
    
    
    this._httpService.ajaxPost('Common/GetLogin',this.LoginModel).subscribe(
      data=>{  
          if(data["Error"] == null)
          {
            localStorage.setItem("userDetails", JSON.stringify(data["Login"]));
            this._router.navigate(['invoicelist']);
          }  else{
            this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);           
          } 
         this.spinnerVisible = false;
        },
      (error: any) => {
        this.spinnerVisible = false;
        this.messageService.showMessage('Some error occured.',this.messageType.Error);   
      });
    }
}

}