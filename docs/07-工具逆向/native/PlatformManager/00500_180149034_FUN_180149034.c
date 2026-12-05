
void FUN_180149034(undefined4 param_1)

{
  longlong alStackX_18 [2];
  
  alStackX_18[0] = 0;
  FormatMessageA(0x1300,0,param_1,0x400,alStackX_18,0,0);
  if (alStackX_18[0] != 0) {
    LocalFree();
  }
  uRam0000000000000000 = 0xff;
  func_0x0001807466e8();
  return;
}

