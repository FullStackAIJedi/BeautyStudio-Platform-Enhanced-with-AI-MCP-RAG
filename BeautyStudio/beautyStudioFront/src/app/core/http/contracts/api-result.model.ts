export interface ApiResult {
  succeeded: boolean;
  errors: string[];
}

export type ApiResultOf<TData> =
  | {
      succeeded: true;
      errors: [];
      data: TData;
    }
  | {
      succeeded: false;
      errors: string[];
      data?: null;
    };
