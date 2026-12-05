
undefined8 * FUN_1800eaf20(longlong param_1,undefined8 *param_2,ulonglong param_3)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 **ppuVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *local_res8;
  undefined8 *local_res20;
  undefined4 uVar9;
  
  puVar2 = *(undefined8 **)(param_1 + 0x68);
  uVar9 = 0;
  cVar4 = *(char *)((longlong)puVar2[1] + 0x19);
  puVar3 = puVar2;
  puVar8 = (undefined8 *)puVar2[1];
  while (cVar4 == '\0') {
    if ((ulonglong)puVar8[4] < param_3) {
      puVar5 = (undefined8 *)puVar8[2];
      puVar8 = puVar3;
    }
    else {
      puVar5 = (undefined8 *)*puVar8;
    }
    puVar3 = puVar8;
    puVar8 = puVar5;
    cVar4 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((puVar3 == puVar2) || (param_3 < (ulonglong)puVar3[4])) {
    local_res20 = puVar2;
    ppuVar6 = &local_res20;
  }
  else {
    local_res8 = puVar3;
    ppuVar6 = &local_res8;
  }
  puVar3 = *ppuVar6;
  if (puVar3 != puVar2) {
    *param_2 = 0;
    param_2[1] = 0;
    uVar7 = puVar3[5];
    if (puVar3[6] != 0) {
      LOCK();
      piVar1 = (int *)(puVar3[6] + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180015c40(param_2,uVar7);
    return param_2;
  }
  cVar4 = FUN_18001dbc0(4);
  if (cVar4 != '\0') {
    uVar7 = FUN_18001db50();
    FUN_180015b40(uVar7,4,"[%s@%d] Can not find any dup procecure match cacheId=%d",
                  "CReentrantObjMgr::GetDupProcedureFromCacheId",0x19b,param_3,uVar9);
  }
  *param_2 = 0;
  param_2[1] = 0;
  return param_2;
}

