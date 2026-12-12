export interface EmployeePickerConfig {
  width?: string;
  listHeight?: string;
  border?: string;
  borderRadius?: string;
  backgroundColor?: string;
  textColor?: string;
  fontSize?: string;
  avatarSize?: string;
  triggerHeight?: string;
  searchBackgroundColor?: string;
  searchTextColor?: string;
  rowHoverColor?: string;
  dropdownShadow?: string;
}

export const DEFAULT_EMPLOYEE_PICKER_CONFIG: Required<EmployeePickerConfig> = {
  width: '320px',
  listHeight: '280px',
  border: '1px solid #d1d5db',
  borderRadius: '8px',
  backgroundColor: '#ffffff',
  textColor: '#222222',
  fontSize: '14px',
  avatarSize: '40px',
  triggerHeight: '42px',
  searchBackgroundColor: '#ffffff',
  searchTextColor: '#222222',
  rowHoverColor: '#f1f5f9',
  dropdownShadow: '0 5px 18px rgba(0,0,0,0.12)',
};
