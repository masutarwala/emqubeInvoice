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
  templateUrl: 'ChangePassword.component.html',
  providers: [HTTPService,MessageService]
})

@Pipe({ name: 'searchfilter' })

export class ChangePasswordComponent implements OnInit {
  
 
  
  constants: Constants;
  public passwordModel: any = {};
  userDetail: any;
  public showLoader = false;
  public isChangePasswordFormSubmitted = false;
  public messageType: any;
  public parameterType: any;

  constructor(private _httpService: HTTPService,private messageService: MessageService,public toastr: ToastsManager, vcr: ViewContainerRef, private _router: Router) { 
    this.toastr.setRootViewContainerRef(vcr);
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
    this.parameterType = this.constants.ParameterType;
  
  }

  
  ngOnInit(){
    this.userDetail = JSON.parse(localStorage.getItem("userDetails"));  
    this.passwordModel = { 'userId': this.userDetail.ProfileId };
   } 

  
  

  SavePassword(form: any) {
    debugger
      this.isChangePasswordFormSubmitted = true;
      if (form.form.valid) {
        if( this.IspasswordMismatch()){
          this.showLoader = true;
          this._httpService.ajaxPost("Common/ChangePassword", this.passwordModel).subscribe(
              data => {
                this.messageService.showMessage(data["Text"],data["MessageTypeValue"].toString());
                if(data["MessageTypeValue"] == 1){
                 
                  this._router.navigate(['invoicelist']);
                
                }       
              },
              err => {
                  this.showLoader = false;
                  this.messageService.showMessage('Some error occured.',this.messageType.Error);
              },
              () => {
                  console.log("completed");
                  this.showLoader = false;
              }
          );
      }
     else{
        this.messageService.showMessage('New password and confirm password should be same.',this.messageType.Error);
      }
  }}

  IspasswordMismatch() {
  {
          if (this.passwordModel.NewPassword == this.passwordModel.ConfirmPassword) {
              return true;
               }
          else {
              return false;
          }
      }
  

}


}
