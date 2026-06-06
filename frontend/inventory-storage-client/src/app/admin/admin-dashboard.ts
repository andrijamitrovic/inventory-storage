import { ChangeDetectorRef, Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { Staff } from './staff/staff.models';
import { StaffService } from './staff/staff.service';

@Component({
  selector: 'app-admin-dashboard',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatDividerModule,
    MatFormFieldModule,
    MatInputModule,
    MatListModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.scss'
})
export class AdminDashboard implements OnInit {
  private readonly formBuilder = inject(NonNullableFormBuilder);
  private readonly staffService = inject(StaffService);

  staff = signal<Staff[]>([]);
  isLoading = signal(false);
  isSubmitting = signal(false);
  errorMessage = signal('');

  form = this.formBuilder.group({
    fullName: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  ngOnInit(): void {
    this.loadStaff();
  }

  loadStaff(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.staffService.getStaff().subscribe({
      next: (staff) => {
        this.staff.set(staff);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load staff users.');
        this.isLoading.set(false);
      }
    });
  }

  createStaff(): void {
    if (this.form.invalid || this.isSubmitting()) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');

    this.staffService.createStaff(this.form.getRawValue()).subscribe({
      next: (createdStaff) => {
        this.staff.update((currentStaff) =>
          [...currentStaff, createdStaff].sort((first, second) =>
            first.fullName.localeCompare(second.fullName)
          )
        );
        this.form.reset();
        this.isSubmitting.set(false);
      },
      error: (error) => {
        const message = Array.isArray(error.error)
          ? error.error.join(' ')
          : 'Could not create staff user.';

        this.errorMessage.set(message);
        this.isSubmitting.set(false);
      }
    });
  }
}