
double FUN_18008f940(void)

{
  BOOL BVar1;
  LARGE_INTEGER local_res8;
  LARGE_INTEGER local_res10 [3];
  
  BVar1 = QueryPerformanceFrequency(local_res10);
  if ((BVar1 != 0) && (BVar1 = QueryPerformanceCounter(&local_res8), BVar1 != 0)) {
    return ((double)local_res8.QuadPart / (double)local_res10[0].QuadPart) * DAT_18023a738;
  }
  return 0.0;
}

