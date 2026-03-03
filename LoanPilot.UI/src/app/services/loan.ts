import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';




export interface LoanApplication {
  id?: string;
  applicantName: string;
  income: number;
  loanAmount: number;
  status?: string;
  createdOn?: string;
}

@Injectable({ providedIn: 'root' })
export class LoanService {
  private baseUrl = '/api/Loans';

  constructor(private http: HttpClient) {}

  getAll(): Observable<LoanApplication[]> {
    return this.http.get<LoanApplication[]>(this.baseUrl);
  }

  create(payload: LoanApplication): Observable<LoanApplication> {
    return this.http.post<LoanApplication>(this.baseUrl, payload);
  }
}