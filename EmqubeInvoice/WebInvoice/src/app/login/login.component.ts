import {
  NgModule,
  Component,
  OnInit,
  ViewChild,
  ElementRef,
  PipeTransform,
  ViewContainerRef,
} from "@angular/core";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { Pipe } from "@angular/core";
import { Observable } from "rxjs/Observable";
import "rxjs/Rx";
import { HTTPService } from "../services/http.service";
import { SelectModule } from "ng2-select";
import { HttpModule } from "@angular/http";
import { ModalModule } from "ng2-bootstrap/modal";
import { ModalDirective } from "ng2-bootstrap/modal/modal.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { TextMaskModule } from "angular2-text-mask";
import { Http, Headers } from "@angular/http";
import { MessageService } from "../common/message.service";
import { Constants } from "../common/Constants";
import { ToastsManager } from "ng2-toastr/ng2-toastr";
import { CommonService } from "../services/common.service";
import { Cookie } from "ng2-cookies/ng2-cookies";

@Component({
  templateUrl: "login.component.html",
  providers: [HTTPService, MessageService, CommonService],
})
export class LoginComponent implements OnInit {
  errorMessage: any;

  public constants: Constants;
  public messageType: any;
  public isCentralLogin: boolean = false;
  constructor(
    private _httpService: HTTPService,
    private _router: Router,
    private messageService: MessageService,
    private activatedRoute: ActivatedRoute,
    public toastr: ToastsManager,
    vcr: ViewContainerRef,
    private _myIPService: CommonService,
    private http: Http,
  ) {
    this.toastr.setRootViewContainerRef(vcr);
    this.constants = new Constants();
    this.messageType = this.constants.messageType;
    this.getIP();
  }

  public spinnerVisible: any = false;
  ngOnInit(): void {
    this.isCentralLogin = this._httpService.isCentralLogin;

    this.activatedRoute.queryParams.subscribe((params) => {
      var code = params["code"];

      if (code && this.isCentralLogin) {
        console.log("SSO Code:", code);

        let headers = new Headers();
        headers.append("Content-Type", "application/json");

        let body = {
          code: code,
          clientId: "invoice_client",
          clientSecret: "$2a$12$haeoldlprc2",
        };

        this.http
          .post(this._httpService.centralApiUrl + "/sso/validate-code", body, {
            headers: headers,
          })
          .map((res) => res.json())
          .subscribe(
            (result) => {
              console.log("SSO", result);
              this.goLogin_cdb(result.user.email);
            },
            (err) => {
              console.error("SSO Login Failed", err);
              // window.location.href = this._httpService.centralBaseUrl;
            },
          );
      } else {
        let centralLogin = false;
        const cookieValue = JSON.parse(Cookie.get("centralLogin")) || false;
        if (cookieValue && this.isCentralLogin) {
          centralLogin = cookieValue == true;
          if (centralLogin == true && typeof window !== "undefined") {
            window.location.href = this._httpService.centralBaseUrl;
          }
        }
      }
    });
  }

  public LoginModel = {
    UserName: "",
    Password: "",
    IPAddress: "",
  };

  getIP() {
    this._myIPService.getIP().subscribe(
      (IPDetails) => {
        this.LoginModel.IPAddress = IPDetails["ip"];
      },
      (error) => (this.errorMessage = <any>error),
    );
  }
  public getLogin() {
    if (this.LoginModel.UserName == "") {
      this.messageService.showMessage(
        "Please enter username.",
        this.messageType.Warning,
      );
    } else if (this.LoginModel.Password == "")
      this.messageService.showMessage(
        "Please enter password.",
        this.messageType.Warning,
      );
    else {
      if (this.isCentralLogin) {
        this.getUserByUsername(this.LoginModel.UserName).subscribe(
          (userId) => {
            if (userId) {
              console.log("Central user found:", userId);
              Cookie.set("centralLogin", "true");
              window.location.href = this._httpService.centralBaseUrl;
            } else {
              this.normalLogin();
            }
          },
          (err) => {
            console.log("Central user not found");
            this.normalLogin();
          },
        );
      } else {
        this.normalLogin();
      }
    }
  }

  normalLogin() {
    this.spinnerVisible = true;

    this._httpService.ajaxPost("Common/GetLogin", this.LoginModel).subscribe(
      (data) => {
        if (data["Error"] == null) {
          localStorage.setItem("userDetails", JSON.stringify(data["Login"]));
          this._router.navigate(["invoicelist"]);
        } else {
          this.messageService.showMessage(
            data["Error"].Text,
            data["Error"].MessageTypeValue,
          );
        }
        this.spinnerVisible = false;
      },
      (error: any) => {
        this.spinnerVisible = false;
        this.messageService.showMessage(
          "Some error occured.",
          this.messageType.Error,
        );
      },
    );
  }

  public goLogin_cdb(username) {
    if (username) {
      this.spinnerVisible = true;
      this._httpService
        .ajaxPost("Common/GetLoginCDB", { UserName: username })
        .subscribe(
          (data) => {
             if (data["Error"] == null) {
              
                localStorage.setItem(
                  "userDetails",
                  JSON.stringify(data["Login"]),
                );

                this._router.navigate(["invoicelist"]);
                Cookie.set("centralLogin", "true");
            } else {
              this.messageService.showMessage(
                "error|Wrong UserName or Password",
                this.messageType.Warning,
              );
              // if (typeof window !== "undefined") {
              //   window.location.href = this._httpService.centralBaseUrl;
              // }
            }
          },
          (err) => {
            this.spinnerVisible = false;
            this.messageService.showMessage(
              `login failed, ${err}`,
              this.messageType.globalError,
            );

            // if (typeof window !== "undefined") {
              //   window.location.href = this._httpService.centralBaseUrl;
              // }
          },
        );
    }
  }

  getUserByUsername(username: string) {
    console.log(
      `${this._httpService.centralApiUrl}/users/by-username/${username}`,
    );
    const headers = new Headers({
      "x-api-secret": "44dee6bd5cc6172e17775a4f0b7",
    });

    return this.http.get(
      `${this._httpService.centralApiUrl}/users/by-username/${username}`,
      { headers },
    );
  }
}
