
undefined1 * FUN_1806b71c0(undefined1 *param_1)

{
  undefined4 in_XMM0_Da;
  undefined4 uVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  uVar1 = 0;
  if ((uRam0000000180976960 & 1) == 0) {
    uRam0000000180976960 = uRam0000000180976960 | 1;
    if ((uRam00000001809767c0 & 1) == 0) {
      uRam00000001809767c0 = uRam00000001809767c0 | 1;
      uRam00000001809767a8 = 7;
      uRam00000001809767a0 = 0;
      uRam0000000180976790 = 0;
      uRam00000001809767b0 = 0;
      uRam00000001809767b8 = 0;
      in_XMM0_Da = FUN_180745c88(&UNK_18075ee10);
    }
    FUN_180644980(in_XMM0_Da,0x180976968);
    FUN_180745c88(FUN_18075fb80);
  }
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180577f30(param_1,0x180976968,0,0xffffffffffffffff,uVar1,uVar2);
  return param_1;
}

