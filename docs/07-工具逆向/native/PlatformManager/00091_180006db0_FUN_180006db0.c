
undefined8 FUN_180006db0(undefined8 *param_1,undefined1 *param_2)

{
  int iVar1;
  uint uVar2;
  undefined8 uStackX_8;
  
  FUN_180012f40(&uStackX_8,0);
  (*pcRam00000001808536d0)(param_1[2],*param_1,param_1[1],uStackX_8);
  uVar2 = 0;
  iVar1 = (*pcRam0000000180853620)(uStackX_8);
  if (iVar1 != 0x100) {
    do {
      *param_2 = 0;
      uVar2 = uVar2 + 1;
      param_2 = param_2 + 1;
      iVar1 = (*pcRam0000000180853620)(uStackX_8);
    } while (uVar2 < 0x100U - iVar1);
  }
  (*pcRam0000000180853628)(uStackX_8,param_2);
  FUN_180012fb4(uStackX_8,0);
  return 0;
}

