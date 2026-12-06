
undefined8 *
FUN_180075290(longlong param_1,undefined8 *param_2,undefined8 *param_3,undefined8 param_4)

{
  undefined8 uVar1;
  longlong lVar2;
  byte *pbVar3;
  undefined4 uVar4;
  undefined4 local_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  
  *(undefined4 *)(param_1 + 0x30) = 0;
  *(undefined8 *)(param_1 + 0x38) = 0;
  pbVar3 = (byte *)*param_3;
  while ((*pbVar3 < 0x21 && ((0x100002600U >> ((longlong)(char)*pbVar3 & 0x3fU) & 1) != 0))) {
    pbVar3 = pbVar3 + 1;
  }
  local_20 = SUB84(pbVar3,0);
  uStack_1c = (undefined4)((ulonglong)pbVar3 >> 0x20);
  uStack_18 = (undefined4)param_3[1];
  uStack_14 = (undefined4)((ulonglong)param_3[1] >> 0x20);
  *(undefined4 *)param_3 = local_20;
  *(undefined4 *)((longlong)param_3 + 4) = uStack_1c;
  *(undefined4 *)(param_3 + 1) = uStack_18;
  *(undefined4 *)((longlong)param_3 + 0xc) = uStack_14;
  if (*(int *)(param_1 + 0x30) != 0) goto LAB_180075350;
  if (*(char *)*param_3 == '\0') {
    lVar2 = (longlong)*param_3 - param_3[1];
    *(undefined4 *)(param_1 + 0x30) = 1;
  }
  else {
    uVar4 = FUN_180076870(param_1,param_3,param_4,param_4,0xfffffffffffffffe);
    if (*(int *)(param_1 + 0x30) != 0) goto LAB_180075350;
    FUN_180076820(uVar4,param_3);
    if ((*(int *)(param_1 + 0x30) != 0) || (*(char *)*param_3 == '\0')) goto LAB_180075350;
    lVar2 = (longlong)*param_3 - param_3[1];
    *(undefined4 *)(param_1 + 0x30) = 2;
  }
  *(longlong *)(param_1 + 0x38) = lVar2;
LAB_180075350:
  uVar1 = *(undefined8 *)(param_1 + 0x38);
  *param_2 = *(undefined8 *)(param_1 + 0x30);
  param_2[1] = uVar1;
  *(undefined8 *)(param_1 + 0x18) = *(undefined8 *)(param_1 + 0x10);
  return param_2;
}

