import { FilterType } from "../Constant/OtherConst";

export interface FilterOption {
    label: string;
    value: string | number | boolean;
  }
  
  export interface FilterField {
    key: string;
    label: string;
    type: FilterType.TEXT | FilterType.DATERANGE | FilterType.SELECT | FilterType.DATE | FilterType.TOGGLE;
    placeholder?: string;
    description?: string;
    defaultValue?: any;
    options?: FilterOption[];
  }
  
  export interface FilterChangeEvent {
    key: string;
    value: any;
  }
  export const enum LeaveStatus{
    Approved = 'Approved',
    Pending = 'Pending',
    Rejected ='Rejected',
    Cancelled = 'Cancelled'
  }
  