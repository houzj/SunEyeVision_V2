
void FUN_18008d0f0(ulonglong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  
  puVar3 = (undefined8 *)param_1[1];
  if ((param_2 < puVar3) && (puVar1 = (undefined8 *)*param_1, puVar1 <= param_2)) {
    if (puVar3 == (undefined8 *)param_1[2]) {
      FUN_18008d520(param_1);
    }
    puVar1 = (undefined8 *)(*param_1 + (((longlong)param_2 - (longlong)puVar1) / 0x28) * 0x28);
    puVar3 = (undefined8 *)param_1[1];
    if (puVar3 == (undefined8 *)0x0) goto LAB_18008d198;
    uVar2 = puVar1[1];
    *puVar3 = *puVar1;
    puVar3[1] = uVar2;
    uVar2 = puVar1[3];
    puVar3[2] = puVar1[2];
    puVar3[3] = uVar2;
    uVar4 = (undefined4)puVar1[4];
    uVar5 = (undefined4)((ulonglong)puVar1[4] >> 0x20);
  }
  else {
    if (puVar3 == (undefined8 *)param_1[2]) {
      FUN_18008d520(param_1);
    }
    puVar3 = (undefined8 *)param_1[1];
    if (puVar3 == (undefined8 *)0x0) goto LAB_18008d198;
    uVar2 = param_2[1];
    *puVar3 = *param_2;
    puVar3[1] = uVar2;
    uVar2 = param_2[3];
    puVar3[2] = param_2[2];
    puVar3[3] = uVar2;
    uVar4 = (undefined4)param_2[4];
    uVar5 = (undefined4)((ulonglong)param_2[4] >> 0x20);
  }
  puVar3[4] = CONCAT44(uVar5,uVar4);
LAB_18008d198:
  param_1[1] = param_1[1] + 0x28;
  return;
}

