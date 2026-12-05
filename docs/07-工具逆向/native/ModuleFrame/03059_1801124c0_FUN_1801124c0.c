
bool FUN_1801124c0(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  char cVar1;
  ulonglong *puVar2;
  ulonglong *puVar3;
  longlong lVar4;
  ulonglong *puVar5;
  ulonglong *puVar6;
  ulonglong *local_res8;
  int local_res10 [2];
  undefined4 local_res18 [2];
  
  local_res10[0] = (int)param_2;
  puVar2 = *(ulonglong **)(param_1 + 0x50);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_res8 = puVar2;
  puVar6 = (ulonglong *)puVar2[1];
  while (cVar1 == '\0') {
    if ((int)puVar6[4] < local_res10[0]) {
      puVar5 = (ulonglong *)puVar6[2];
      puVar6 = local_res8;
    }
    else {
      puVar5 = (ulonglong *)*puVar6;
    }
    local_res8 = puVar6;
    puVar6 = puVar5;
    cVar1 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((local_res8 == puVar2) || (local_res10[0] < (int)local_res8[4])) {
    local_res8 = puVar2;
  }
  if (local_res8 != puVar2) {
    cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
    puVar6 = puVar2;
    puVar5 = (ulonglong *)puVar2[1];
    while (cVar1 == '\0') {
      if ((int)puVar5[4] < local_res10[0]) {
        puVar3 = (ulonglong *)puVar5[2];
        puVar5 = puVar6;
      }
      else {
        puVar3 = (ulonglong *)*puVar5;
      }
      puVar6 = puVar5;
      puVar5 = puVar3;
      cVar1 = *(char *)((longlong)puVar3 + 0x19);
    }
    local_res18[0] = param_3;
    if ((puVar6 == puVar2) || (local_res10[0] < (int)puVar6[4])) {
      local_res8 = (ulonglong *)local_res10;
      lVar4 = FUN_18009f6e0(param_1 + 0x50,param_2,&local_res8);
      FUN_18009f760(param_1 + 0x50,&local_res8,puVar6,lVar4 + 0x20,lVar4);
      puVar6 = local_res8;
    }
    lVar4 = FUN_18007ca20(puVar6 + 5,local_res18);
    return lVar4 != 0;
  }
  return false;
}

