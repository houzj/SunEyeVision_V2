
void FUN_180658460(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  undefined1 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  if (0xf < *(ulonglong *)(param_2 + 0x28)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x10));
  }
  *(undefined8 *)(param_2 + 0x28) = 0xf;
  *(undefined8 *)(param_2 + 0x20) = 0;
  *(undefined1 *)(param_2 + 0x10) = 0;
  puVar1 = (undefined1 *)(param_2 + 0x10);
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(param_2 + 0x28) = 0xf;
    *(undefined8 *)(param_2 + 0x20) = 0;
    *puVar1 = 0;
    FUN_180577f30(puVar1,param_3,0,0xffffffffffffffff,uVar2,puVar1);
  }
  return;
}

