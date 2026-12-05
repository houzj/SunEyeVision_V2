
uint FUN_180163ad0(longlong *param_1,void *param_2,uint param_3)

{
  uint uVar1;
  undefined4 uVar2;
  uint uVar3;
  
  uVar1 = *(uint *)(param_1 + 1);
  uVar3 = uVar1;
  if (param_3 < uVar1) {
    uVar3 = param_3;
  }
  if (uVar3 == 0) {
    return 0;
  }
  *(uint *)(param_1 + 1) = uVar1 - uVar3;
  memcpy(param_2,(void *)*param_1,(ulonglong)uVar3);
  if (*(int *)(param_1[5] + 0x2c) == 1) {
    uVar2 = FUN_1801659e0(*(undefined4 *)((longlong)param_1 + 0x4c),param_2,uVar3);
  }
  else {
    if (*(int *)(param_1[5] + 0x2c) != 2) goto LAB_180163b53;
    uVar2 = FUN_180161270(*(undefined4 *)((longlong)param_1 + 0x4c),param_2,uVar3);
  }
  *(undefined4 *)((longlong)param_1 + 0x4c) = uVar2;
LAB_180163b53:
  *param_1 = *param_1 + (ulonglong)uVar3;
  *(int *)((longlong)param_1 + 0xc) = *(int *)((longlong)param_1 + 0xc) + uVar3;
  return uVar3;
}

