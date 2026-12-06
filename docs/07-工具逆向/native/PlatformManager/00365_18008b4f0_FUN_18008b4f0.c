
longlong FUN_18008b4f0(undefined8 param_1,undefined8 param_2)

{
  int iVar1;
  undefined8 uStack_8;
  
  iVar1 = func_0x00018074668e(param_1);
  uStack_8 = func_0x000180746094((longlong)(iVar1 << 1));
  if (uStack_8 == 0) {
    uStack_8 = 0;
  }
  else {
    func_0x000180746610(uStack_8,0,(longlong)(iVar1 << 1));
    iVar1 = FUN_180002794(param_1,iVar1,uStack_8,iVar1 << 1,param_2);
    if (iVar1 != 0) {
      func_0x00018074608e(uStack_8);
      uStack_8 = 0;
    }
  }
  return uStack_8;
}

