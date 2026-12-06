
undefined8 FUN_180165730(longlong param_1)

{
  longlong lVar1;
  int iVar2;
  undefined8 uVar3;
  
  iVar2 = FUN_1801658a0();
  if (iVar2 != 0) {
    return 0xfffffffe;
  }
  lVar1 = *(longlong *)(param_1 + 0x28);
  *(undefined8 *)(lVar1 + 0x34) = 0;
  *(undefined4 *)(lVar1 + 0x3c) = 0;
  uVar3 = FUN_180165810();
  return uVar3;
}

