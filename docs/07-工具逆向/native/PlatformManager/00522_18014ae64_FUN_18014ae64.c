
undefined8 FUN_18014ae64(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  uint uVar1;
  longlong lVar2;
  undefined8 uVar3;
  int iVar4;
  
  uVar1 = *(uint *)(param_1 + 0x38);
  lVar2 = *(longlong *)(param_1 + 0x10);
  if ((uVar1 & 0x800) != 0) {
    *(undefined8 *)(param_1 + 200) = param_3;
  }
  if ((uVar1 >> 9 & 1) == 0) {
    uVar3 = 0x12;
  }
  else if ((uVar1 >> 8 & 1) == 0) {
    if ((uVar1 >> 0x19 & 1) != 0) {
      *(uint *)(param_1 + 0x38) = uVar1 | 0x800;
      iVar4 = *(int *)(param_1 + 100);
      *(int *)(param_1 + 100) = iVar4 + 1;
      if (((iVar4 == 0) && ((uVar1 & 0x40) == 0)) &&
         (*(uint *)(param_1 + 0x38) = uVar1 | 0x840, (uVar1 & 0x20) != 0)) {
        *(int *)(lVar2 + 0x10) = *(int *)(lVar2 + 0x10) + 1;
      }
      iVar4 = 0;
      *(undefined8 *)(param_1 + 200) = param_3;
      if (0 < *(int *)(param_1 + 0xf0)) {
        do {
          FUN_18014ac98(lVar2,param_1,(longlong)iVar4 * 0x60 + *(longlong *)(param_1 + 0xf8),
                        iVar4 == 0);
          iVar4 = iVar4 + 1;
        } while (iVar4 < *(int *)(param_1 + 0xf0));
      }
      return 0;
    }
    uVar3 = 0x21;
  }
  else {
    uVar3 = 0x13;
  }
  FUN_180148670(lVar2,uVar3);
  return 0xffffffff;
}

