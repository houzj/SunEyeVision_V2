
undefined8 FUN_1800eb370(longlong param_1,undefined4 param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  ulonglong local_res8;
  undefined4 local_res10 [2];
  ulonglong *local_res18;
  undefined8 *local_res20;
  
  local_res10[0] = param_2;
  plVar5 = (longlong *)FUN_1800eb690(param_1 + 0x58,local_res10);
  puVar2 = (undefined8 *)*plVar5;
  puVar3 = (undefined8 *)*puVar2;
  while (puVar3 != puVar2) {
    puVar4 = *(undefined8 **)(param_1 + 0x38);
    local_res8 = puVar3[4];
    cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
    puVar9 = puVar4;
    puVar8 = (undefined8 *)puVar4[1];
    while (cVar1 == '\0') {
      if ((ulonglong)puVar8[4] < local_res8) {
        puVar6 = (undefined8 *)puVar8[2];
        puVar8 = puVar9;
      }
      else {
        puVar6 = (undefined8 *)*puVar8;
      }
      puVar9 = puVar8;
      puVar8 = puVar6;
      cVar1 = *(char *)((longlong)puVar6 + 0x19);
    }
    if ((puVar9 == puVar4) || (local_res8 < (ulonglong)puVar9[4])) {
      local_res18 = &local_res8;
      lVar7 = FUN_1800b4c40(param_1 + 0x38,puVar4,&local_res18);
      FUN_180091f80(param_1 + 0x38,&local_res20,puVar9,lVar7 + 0x20,lVar7);
      puVar9 = local_res20;
    }
    FUN_1800c9ad0(puVar9[5]);
    FUN_1800b4b30(param_1 + 0x38,&local_res8);
    if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
      puVar4 = (undefined8 *)puVar3[2];
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar4 + 0x19);
        puVar3 = puVar4;
        puVar4 = (undefined8 *)*puVar4;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar4 + 0x19);
          puVar3 = puVar4;
          puVar4 = (undefined8 *)*puVar4;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar9 = (undefined8 *)puVar3[1];
        puVar4 = puVar3;
        while ((puVar3 = puVar9, cVar1 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
          cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar9 = (undefined8 *)puVar3[1];
          puVar4 = puVar3;
        }
      }
    }
  }
  FUN_1800eb720(param_1 + 0x58,local_res10);
  FUN_1800eb4f0(param_1 + 0x48,local_res10);
  return 0;
}

