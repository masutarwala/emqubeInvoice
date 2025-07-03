import { Component, OnInit,ViewChild, ElementRef, PipeTransform } from '@angular/core';
import { Router } from '@angular/router';
import {Pipe} from '@angular/core';
import { Observable } from 'rxjs/Observable';
import 'rxjs/Rx';
import {HTTPService} from '../services/http.service';


declare var $:any;

@Component({
  selector: 'app-executive',
  templateUrl: 'executive.component.html',
  providers: [HTTPService],
})

@Pipe({ name: 'searchfilter' })

export class ExecutiveComponent implements OnInit {
 
  

  constructor(private _httpService: HTTPService) { 
  }

  
  ngOnInit(){
      this.getExecutives();
}


   executiveData = [
       {
           ExecutiveId:'',
           ExecutiveName:''
       }
   ]

    public modalData = {
           ExecutiveId:"",
           ExecutiveName:""
       };

executiveNames = [];

 private value:any = [''];


 private selectedExecutiveId:any = [];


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

            }); 
    }

    
 addEditExecutive(modalComp:any){
   debugger;
   if(this.modalData.ExecutiveName  != null && this.modalData.ExecutiveName != "")
   {
     
          let executiveData = {
            ExecutiveName:this.modalData.ExecutiveName,
            ExecutiveId:this.modalData.ExecutiveId
          }
          
           this._httpService.ajaxPost('Invoice/AddExecutive',executiveData).subscribe(
              data=>{
                  alert("executive saved");
                  this.modalData.ExecutiveName = "";
                  debugger;
                  this.getExecutives();
            } ,
            (error: any) => {

            });

     
            modalComp.hide();
        

   }else{
     alert("Please enter Executive name");
   }
 }

public addNewItem(modalComp:any){
   modalComp.show();
   this.modalData.ExecutiveId = "";
   this.modalData.ExecutiveName = "";
 }



 public editItem(modalComp:any,item:any){
   modalComp.show();
   this.modalData.ExecutiveId = item.ExecutiveId;
   this.modalData.ExecutiveName = item.ExecutiveName;

   debugger;
 }
  
 public selectCustomer(value:any):void {
    console.log('Selected value is: ', value);
    this.selectedExecutiveId = this.executiveData[value.id].ExecutiveId;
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

}
