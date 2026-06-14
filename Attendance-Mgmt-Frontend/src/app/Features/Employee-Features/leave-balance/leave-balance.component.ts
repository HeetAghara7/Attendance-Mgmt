import { Component } from '@angular/core';
import { Leavebalanceservice } from './service/leavebalanceservice';
import { LeaveBalance, LeaveBalanceResponse } from '../../Manager-Features/leavebalance/service/leavebalanceservice';
import { ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Toasterservice } from '../../../Core/Service/toaster-service';

@Component({
  selector: 'app-leave-balance',
  imports: [ReactiveFormsModule,CommonModule],
  templateUrl: './leave-balance.component.html',
  styleUrl: './leave-balance.component.css',
})
export class LeaveBalanceComponent {
  constructor(private leavebalanceservice:Leavebalanceservice , private toasterservice : Toasterservice ){}

  ngOnInit(): void {
    this.loadleavebalance();
  }

  balance : LeaveBalance [] =[];

  loadleavebalance()
  {
    this.leavebalanceservice.getLeaveBalance().subscribe({
      next : (res) =>{
        this.balance = res.data?? [] ;
      },
      error : (err) =>{
        this.toasterservice.error(err.error.message);
      }
    })
  }
}
