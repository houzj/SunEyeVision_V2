
longlong FUN_18008b5c0(undefined8 param_1,int param_2)

{
  int iVar1;
  int iStack_2c;
  longlong lStack_28;
  longlong lStack_20;
  undefined8 uStack_18;
  int iStack_c;
  longlong lStack_8;
  
  lStack_20 = 0;
  lStack_28 = 0;
  iStack_2c = 0;
  uStack_18 = param_1;
  iStack_c = param_2;
  lStack_20 = func_0x0001807466ac(5,(longlong)param_2);
  if (lStack_20 == 0) {
    lStack_8 = 0;
  }
  else {
    iVar1 = FUN_180002580(uStack_18,iStack_c,lStack_20,iStack_c << 1,&iStack_2c);
    if (iVar1 == 0) {
      iStack_2c = func_0x00018074668e(lStack_20);
      lStack_28 = func_0x0001807466ac(5,(longlong)iStack_2c);
      if (lStack_28 == 0) {
        func_0x00018074608e(lStack_20);
        return 0;
      }
      FUN_1800903d4(lStack_20,lStack_28);
    }
    func_0x00018074608e(lStack_20);
    lStack_8 = lStack_28;
  }
  return lStack_8;
}

