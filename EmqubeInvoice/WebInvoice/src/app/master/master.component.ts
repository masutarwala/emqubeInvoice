import { Component, OnInit,ViewChild, ElementRef, PipeTransform,ViewContainerRef } from '@angular/core';
import { Router,ActivatedRoute } from '@angular/router';
import {Pipe} from '@angular/core';
import { Observable } from 'rxjs/Observable';
import 'rxjs/Rx';
import {HTTPService} from '../services/http.service';
import { MessageService } from '../common/message.service';
import {Constants} from '../common/Constants';
import { ToastsManager } from 'ng2-toastr/ng2-toastr';
import { HAMMER_GESTURE_CONFIG } from '@angular/platform-browser/src/dom/events/hammer_gestures';
declare var jquery:any;

declare var $:any;

@Component({
  selector: 'app-product',
  templateUrl: 'master.component.html',
  providers: [HTTPService,MessageService],
})

@Pipe({ name: 'searchfilter' })

export class MasterComponent implements OnInit {
  public spinnerVisible : any = true;
  public constants: Constants;
  public messageType:any;
  public metaData : any =[];
  public metaDataItem :any =[];
  public tableData = {    MetaDataId : 0}
  public title :any ="";
  public filterQuery:any;
  public filterParam:any;
  constructor(private _httpService: HTTPService,private messageService: MessageService,public toastr: ToastsManager, vcr: ViewContainerRef,private route:ActivatedRoute) { 
    this.toastr.setRootViewContainerRef(vcr);
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
    
  }
  
  ngOnInit(){
    debugger
    this.route.params.subscribe( params =>{
     this.tableData.MetaDataId =  params['id'];
     this.title = params['name']  ;
     this.getMetaData();        
    }
  );
          
}

 
 addEditMasterData(modalComp:any){
   debugger;
    if(this.isMasterFormValid())
    {    
      var parameter = { "MetaDataId":this.tableData.MetaDataId,
                         "Data":this.metaDataItem
                      }
      debugger;
    this._httpService.ajaxPost('Common/AddUpdateMetaData',parameter).subscribe(
      data=>{
        if(data["MessageTypeValue"] == 1){
          this.getMetaData();
          modalComp.hide();
        }
         this.messageService.showMessage(data["Text"],data["MessageTypeValue"].toString());
         
      },
    (error: any) => {
      this.spinnerVisible = false;
      this.messageService.showMessage('Some error occured.',this.messageType.Error);
    });
    }else{  
      this.messageService.showMessage('Please enter all mandatory fields marked in (*).',this.messageType.Warning);
    }
  
 }

 public isMasterFormValid(){
   let isValid:boolean = true;
     this.metaDataItem.forEach(element => {
       if(element.IsMandatory && element.FieldValue == null)
       {
          isValid= false;         
       }
    });
     return isValid;

 }

  public getMetaData()
    {      
      this.spinnerVisible = true;      
      var metadata ={ metaDataId:this.tableData.MetaDataId}
            this._httpService.ajaxPost('Common/GetMetaDataList',metadata).subscribe(
                 data=>{                    
                    this.metaData = data; 
                    this.spinnerVisible = false;                         
            } ,
            (error: any) => {
              this.messageService.showMessage('Some error occured.',this.messageType.Error);
              this.spinnerVisible = false;      
            }); 
    } 

  
 editItem(item:any,modalComp:any){   
        var primaryKey = "";
        if(item != null && item != ""){
           primaryKey =  item.Id;
        }
  
       var formData = {
          "MetaDataId" : this.tableData.MetaDataId,
          "PrimaryKey" : primaryKey
        }
        this.spinnerVisible = true;      
         this._httpService.ajaxPost('Common/GetMetaData',formData).subscribe(
                   data=>{
                     debugger;                  
                      if(data["Error"] == null)
                      {                                    
                       this.metaDataItem = data["MetaData"];                                          
                      }  else{
                        this.messageService.showMessage(data["Error"].Text,data["Error"].MessageTypeValue);           
                      }   
                      this.spinnerVisible = false;      
                      modalComp.show() ;                   
                   } ,
              (error: any) => {
                this.spinnerVisible = false;      
                this.messageService.showMessage("Some error occured.",this.messageType.Error); 
              });
      }
  

      DeleteMetaData(item:any,modalComp:any){   
        var primaryKey = "";
        if(item != null && item != ""){
           primaryKey =  item.Id;
        }
  
       var formData = {
          "MetaDataId" : this.tableData.MetaDataId,
          "PrimaryKey" : primaryKey
        }
        this.spinnerVisible = true;      
         this._httpService.ajaxPost('Common/DeleteMetaData',formData).subscribe(
                   data=>{
                    if(data["MessageTypeValue"] == 1||data["MessageTypeValue"] == 3){
                      this.getMetaData();
                    
                    }
                     this.messageService.showMessage(data["Text"],data["MessageTypeValue"].toString());
                     
                  },
                (error: any) => {
                  this.spinnerVisible = false;
                  this.messageService.showMessage('Some error occured.',this.messageType.Error);
                });
                }
     
public onCheckboxChange(item)
{
  if(item.FieldValue == "True" || item.FieldValue == true)
  item.FieldValue = false;
  else
  item.FieldValue = true;
}
}
