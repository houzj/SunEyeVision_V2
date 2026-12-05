
longlong FUN_18008b430(undefined8 param_1,int param_2)

{
  int iVar1;
  int iStack_c;
  longlong lStack_8;
  
  iStack_c = param_2;
  lStack_8 = func_0x0001807466ac(2,(longlong)param_2);
  if (lStack_8 == 0) {
    lStack_8 = 0;
  }
  else {
    iVar1 = FUN_180002580(param_1,iStack_c,lStack_8,iStack_c << 1,&iStack_c);
    if (iVar1 != 0) {
      func_0x00018074608e(lStack_8);
      lStack_8 = 0;
    }
  }
  return lStack_8;
}

