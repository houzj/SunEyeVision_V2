
uint FUN_18073e030(longlong *param_1,undefined8 param_2,uint param_3)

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
  func_0x000180746604(param_2,*param_1,uVar3);
  if (*(int *)(param_1[5] + 0x2c) == 1) {
    uVar2 = func_0x00018073e130(*(undefined4 *)((longlong)param_1 + 0x4c),param_2,uVar3);
  }
  else {
    if (*(int *)(param_1[5] + 0x2c) != 2) goto code_r0x00018073e0b3;
    uVar2 = func_0x0001807399c0(*(undefined4 *)((longlong)param_1 + 0x4c),param_2,uVar3);
  }
  *(undefined4 *)((longlong)param_1 + 0x4c) = uVar2;
code_r0x00018073e0b3:
  *param_1 = *param_1 + (ulonglong)uVar3;
  *(int *)((longlong)param_1 + 0xc) = *(int *)((longlong)param_1 + 0xc) + uVar3;
  return uVar3;
}

