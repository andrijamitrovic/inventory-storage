import { inject, Injectable } from "@angular/core";
import { environment } from "../../../environments/environment";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { CreateStaffRequest, Staff } from "./staff.models";

@Injectable({
    providedIn: 'root'
})
export class StaffService {
  private readonly apiUrl = `${environment.apiBaseUrl}/admin/staff`;
  private readonly http = inject(HttpClient);

  getStaff(): Observable<Staff[]> {
    return this.http.get<Staff[]>(this.apiUrl);
  }

  createStaff(request: CreateStaffRequest): Observable<Staff> {
    return this.http.post<Staff>(this.apiUrl, request);
  }
}