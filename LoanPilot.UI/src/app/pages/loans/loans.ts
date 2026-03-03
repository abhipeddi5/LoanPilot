import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { LoanApplication, LoanService } from '../../services/loan';
import { FormsModule } from '@angular/forms';
@Component({
  selector: 'app-loans',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './loans.html',
  styleUrl: './loans.css'
})
export class LoansComponent implements OnInit {
  loans: LoanApplication[] = [];

  model: LoanApplication = {
    applicantName: '',
    income: 0,
    loanAmount: 0
  };

  constructor(private loanService: LoanService) {}

 ngOnInit(): void {
  this.loanService.getAll().subscribe(res => {
    console.log('API Response:', res);
    this.loans = res;
  });
}

  load() {
    this.loanService.getAll().subscribe(res => (this.loans = res));
  }

  create() {
    if (!this.model.applicantName || this.model.income <= 0 || this.model.loanAmount <= 0) {
      alert('Please enter valid values.');
      return;
    }

    this.loanService.create({ ...this.model, status: 'Draft' }).subscribe(() => {
      this.model = { applicantName: '', income: 0, loanAmount: 0 };
      this.load();
    });
  }
}