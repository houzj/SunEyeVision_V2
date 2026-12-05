
undefined8 FUN_180006ea0(longlong param_1,undefined1 *param_2)

{
  int iVar1;
  uint uVar2;
  
  uVar2 = 0;
  iVar1 = (*pcRam0000000180853620)(*(undefined8 *)(param_1 + 0x18));
  if (iVar1 != 0x100) {
    do {
      *param_2 = 0;
      uVar2 = uVar2 + 1;
      param_2 = param_2 + 1;
      iVar1 = (*pcRam0000000180853620)(*(undefined8 *)(param_1 + 0x18));
    } while (uVar2 < 0x100U - iVar1);
  }
  (*pcRam0000000180853628)(*(undefined8 *)(param_1 + 0x18),param_2);
  return 0;
}

