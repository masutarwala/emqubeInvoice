import { Component, OnInit,ViewContainerRef } from '@angular/core';
import { Router } from '@angular/router';
import {HTTPService} from '../services/http.service';
import { MessageService } from '../common/message.service';
import {Constants} from '../common/Constants';
import { ToastsManager } from 'ng2-toastr/ng2-toastr';
import * as moment from 'moment';
import { Cookie } from "ng2-cookies/ng2-cookies";
// import { unescape } from 'querystring';
declare function unescape(s:string): string;
@Component({
  selector: 'app-dashboard',
  templateUrl: './full-layout.component.html',
  providers: [HTTPService,MessageService]
})

export class FullLayoutComponent implements OnInit {
  public constants: Constants;
  public userDetail: any={};
  public messageType: any;
  public menuList: any[] = [{ParentMenu : {},Childmenu:[]}];



  constructor( private _router: Router,private _httpService: HTTPService,private messageService: MessageService,public toastr: ToastsManager, vcr: ViewContainerRef) {

    this.toastr.setRootViewContainerRef(vcr);
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
   }

  public disabled:boolean = false;
  public status:{isopen:boolean} = {isopen: false};

  public toggled(open:boolean):void {
    console.log('Dropdown is now: ', open);
  }

  public toggleDropdown($event:MouseEvent):void {
    $event.preventDefault();
    $event.stopPropagation();
    this.status.isopen = !this.status.isopen;
  }

  public logOff ()
  {
    localStorage.removeItem('userDetails');
    this._router.navigate(['login']);
  }
  
   public logOutCDB() {
    localStorage.clear();

    let centralLogin = false;
    const cookieValue = JSON.parse(Cookie.get("centralLogin")) || false;
    if (this._httpService.isCentralLogin && cookieValue) {
      centralLogin = cookieValue == true;
    }
    if (centralLogin) {
      if (typeof window !== "undefined") {
        window.location.href = this._httpService.centralBaseUrl;
        return;
      }
    }
    this._router.navigate(["/login"]);
  }

  ChangePassword(){
    this._router.navigate(['ChangePassword']);
  }
  ngOnInit() {
    debugger
    this.userDetail = JSON.parse(localStorage.getItem("userDetails"));
    const local = moment.utc(this.userDetail.LastLogin).local().format();

    this.userDetail.LastLogin = new Date(local).toLocaleString();
    this.getSiteUserMenu();
  }
  public getSiteUserMenu() {
    this._httpService.ajaxPost('Common/GetSiteuserMenuList',this.userDetail.RoleId).subscribe(
      data=>{
        this.menuList = data;
 } ,
 (error: any) => {
   this.messageService.showMessage('Some error occured.',this.messageType.Error);
 });
  }

  public onMenuClick(item)
  {
    if(item.PageUrl.indexOf('master') != -1)
    {
      var data = item.PageUrl.split(',');
      this._router.navigate([data[0],{id:data[1],name:data[2]}]);
    }
   else
    this._router.navigate([item.PageUrl]);
  }
}
