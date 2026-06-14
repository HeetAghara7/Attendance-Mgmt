export interface SelectOption {
  label: string;
  value: number | string;
}
export class DateFilterOptions {
  static readonly MONTHS: SelectOption[] = [
    { label: 'January', value: 1 },
    { label: 'February', value: 2 },
    { label: 'March', value: 3 },
    { label: 'April', value: 4 },
    { label: 'May', value: 5 },
    { label: 'June', value: 6 },
    { label: 'July', value: 7 },
    { label: 'August', value: 8 },
    { label: 'September', value: 9 },
    { label: 'October', value: 10 },
    { label: 'November', value: 11 },
    { label: 'December', value: 12 },
  ];

  static getYears(): SelectOption[] {
    const years: SelectOption[] = [];
    const currentYear = new Date().getFullYear();

    for (let year = currentYear; year >= 2022; year--) {
      years.push({
        label: year.toString(),
        value: year,
      });
    }

    return years;
  }
}
export class LeaveStatusOptions {
  static readonly STATUS = [
    { label: 'Pending', value: 0 },
    { label: 'Approved', value: 1 },
    { label: 'Rejected', value: 2 },
    { label: 'Cancelled' , value:3}
  ];
}
export interface UserFilter {
  status: string;  
}
