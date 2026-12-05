
undefined8 * FUN_1800b4890(longlong *param_1,undefined8 *param_2,ulonglong param_3)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 **ppuVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *local_res8;
  ulonglong local_res18;
  undefined8 *local_res20;
  ulonglong *local_30;
  undefined8 *local_28 [2];
  
  local_res18 = param_3;
  puVar3 = (undefined8 *)*param_1;
  puVar9 = (undefined8 *)puVar3[1];
  cVar2 = *(char *)((longlong)puVar9 + 0x19);
  puVar5 = puVar3;
  puVar8 = puVar9;
  while (cVar2 == '\0') {
    if ((ulonglong)puVar8[4] < param_3) {
      puVar10 = (undefined8 *)puVar8[2];
      puVar8 = puVar5;
    }
    else {
      puVar10 = (undefined8 *)*puVar8;
    }
    puVar5 = puVar8;
    puVar8 = puVar10;
    cVar2 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar5 == puVar3) || (param_3 < (ulonglong)puVar5[4])) {
    local_res20 = puVar3;
    ppuVar7 = &local_res20;
  }
  else {
    local_res8 = puVar5;
    ppuVar7 = &local_res8;
  }
  if (*ppuVar7 == puVar3) {
    *param_2 = 0;
    param_2[1] = 0;
    return param_2;
  }
  cVar2 = *(char *)((longlong)puVar9 + 0x19);
  puVar8 = puVar3;
  while (cVar2 == '\0') {
    if ((ulonglong)puVar9[4] < param_3) {
      puVar10 = (undefined8 *)puVar9[2];
      puVar9 = puVar8;
    }
    else {
      puVar10 = (undefined8 *)*puVar9;
    }
    puVar8 = puVar9;
    puVar9 = puVar10;
    cVar2 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar8 == puVar3) || (param_3 < (ulonglong)puVar8[4])) {
    local_30 = &local_res18;
    lVar6 = FUN_1800b4c40(param_1,puVar5,&local_30);
    FUN_180091f80(param_1,local_28,puVar8,lVar6 + 0x20,lVar6);
    puVar8 = local_28[0];
  }
  *param_2 = 0;
  param_2[1] = 0;
  uVar4 = puVar8[5];
  if (puVar8[6] != 0) {
    LOCK();
    piVar1 = (int *)(puVar8[6] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_2,uVar4);
  return param_2;
}

