
ulonglong FUN_1800e1080(longlong param_1)

{
  double dVar1;
  BOOL BVar2;
  ulonglong in_RAX;
  LARGE_INTEGER local_res8;
  LARGE_INTEGER local_res10 [3];
  
  if (*(int *)(param_1 + 0x170) == 0) {
    return in_RAX & 0xffffffffffffff00;
  }
  BVar2 = QueryPerformanceFrequency(local_res10);
  dVar1 = 0.0;
  if (BVar2 != 0) {
    BVar2 = QueryPerformanceCounter(&local_res8);
    dVar1 = 0.0;
    if (BVar2 != 0) {
      dVar1 = ((double)local_res8.QuadPart / (double)local_res10[0].QuadPart) * DAT_18023a738;
    }
  }
  return (ulonglong)((double)*(int *)(param_1 + 0x170) < dVar1 - *(double *)(param_1 + 0x178));
}

