
undefined8 FUN_18014bdf0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  int iVar2;
  uint uVar3;
  longlong lVar4;
  
  iVar2 = *(int *)(param_1 + 100);
  *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x100;
  uVar3 = *(uint *)(param_1 + 0x38);
  lVar4 = *(longlong *)(param_1 + 0x10);
  *(int *)(param_1 + 100) = iVar2 + 1;
  if (((iVar2 == 0) && ((uVar3 & 0x40) == 0)) &&
     (*(uint *)(param_1 + 0x38) = uVar3 | 0x40, (uVar3 & 0x20) != 0)) {
    piVar1 = (int *)(lVar4 + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  *(undefined8 *)(param_1 + 0x50) = param_3;
  *(undefined8 *)(param_1 + 0x58) = param_4;
  *(undefined8 *)(param_1 + 0x48) = param_2;
  if ((*(uint *)(param_1 + 0x38) & 0x20000) == 0) {
    FUN_18014bc44(lVar4,param_1);
  }
  return 0;
}

