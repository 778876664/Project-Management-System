export interface ApiResponse<T> {
  succeeded: boolean;
  status: {
    code: number;
    text: string;
  };
  data: T;
}
