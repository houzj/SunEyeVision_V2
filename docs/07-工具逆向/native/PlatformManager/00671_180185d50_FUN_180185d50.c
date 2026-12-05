
undefined4 FUN_180185d50(longlong param_1,int param_2)

{
  int iVar1;
  undefined4 uStack_4;
  
  if (param_1 == 0) {
    uStack_4 = 2;
  }
  else {
    if (param_2 != 0) {
      FUN_180146510(param_1);
      FUN_180146570(param_1);
    }
    FUN_180002e90(*(undefined8 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x50),1);
    FUN_1801857b0(param_1);
    func_0x000180003010(*(undefined8 *)(param_1 + 0x48),0xffffffff,0);
    FUN_180002fe0(*(undefined8 *)(param_1 + 0x48));
    *(undefined8 *)(param_1 + 0x48) = 0;
    FUN_180002cb8(param_1 + 0x20);
    while( true ) {
      iVar1 = func_0x000180002d0c(param_1 + 0x40,1,0);
      if (iVar1 != 1) break;
      Sleep(0);
    }
    FUN_180185ec0(param_1 + 0x28);
    func_0x000180002d04(param_1 + 0x40,0);
    func_0x00018074608e(param_1);
    uStack_4 = 0;
  }
  return uStack_4;
}

