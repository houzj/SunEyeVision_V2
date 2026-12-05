
undefined8 FUN_1801853c0(longlong param_1)

{
  int iVar1;
  longlong lStack_18;
  longlong lStack_10;
  longlong lStack_8;
  
  lStack_18 = 0;
  lStack_10 = param_1;
  lStack_8 = param_1;
  while (iVar1 = FUN_180002ee0(*(undefined4 *)(lStack_10 + 0x50)), iVar1 != 1) {
    iVar1 = func_0x000180002d14(lStack_10 + 0x20);
    if (iVar1 == 0) {
      while (iVar1 = func_0x000180002d0c(lStack_10 + 0x40,1,0), iVar1 == 1) {
        Sleep(0);
      }
      iVar1 = FUN_180185520(lStack_10 + 0x28,&lStack_18);
      func_0x000180002d04(lStack_10 + 0x40,0);
      if (iVar1 == 0) {
        (**(code **)(lStack_10 + 0x18))(*(undefined4 *)(lStack_18 + 4),lStack_18 + 8);
        func_0x00018074608e(lStack_18);
        lStack_18 = 0;
      }
    }
  }
  FUN_180002e90(*(undefined8 *)(lStack_10 + 0x48),*(undefined4 *)(lStack_10 + 0x50),2);
  return 0;
}

