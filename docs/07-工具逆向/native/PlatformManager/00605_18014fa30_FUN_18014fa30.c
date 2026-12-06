
undefined8 FUN_18014fa30(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  longlong *plVar2;
  uint uVar3;
  longlong lVar4;
  undefined8 uVar5;
  
  lVar4 = *(longlong *)(param_1 + 0x10);
  if ((*(byte *)(param_1 + 0x38) & 0x10) != 0) {
    FUN_18014f7c4(lVar4 + 0x60,param_1);
  }
  *(undefined8 *)(param_1 + 0x78) = param_2;
  uVar5 = func_0x00018014fa20(*(undefined8 *)(lVar4 + 0x48),param_3);
  *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x10;
  *(undefined8 *)(param_1 + 0x68) = param_4;
  *(undefined8 *)(param_1 + 0x60) = uVar5;
  uVar3 = *(uint *)(param_1 + 0x38);
  if (((uVar3 & 0x40) == 0) && (*(uint *)(param_1 + 0x38) = uVar3 | 0x40, (uVar3 & 0x20) != 0)) {
    piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  *(undefined8 *)(param_1 + 0x70) = *(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0xb8);
  plVar2 = (longlong *)(*(longlong *)(param_1 + 0x10) + 0xb8);
  *plVar2 = *plVar2 + 1;
  FUN_18014f90c(lVar4 + 0x60,param_1);
  return 0;
}

