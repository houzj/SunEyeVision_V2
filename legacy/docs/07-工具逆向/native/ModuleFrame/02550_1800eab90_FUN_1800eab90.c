
ulonglong FUN_1800eab90(longlong param_1,ulonglong param_2)

{
  char cVar1;
  ulonglong *puVar2;
  ulonglong *puVar3;
  longlong lVar4;
  ulonglong *puVar5;
  ulonglong *puVar6;
  ulonglong *local_res8;
  ulonglong local_res10;
  
  puVar2 = *(ulonglong **)(param_1 + 0x38);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_res8 = puVar2;
  puVar6 = (ulonglong *)puVar2[1];
  while (cVar1 == '\0') {
    if (puVar6[4] < param_2) {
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
  if ((local_res8 == puVar2) || (param_2 < local_res8[4])) {
    local_res8 = puVar2;
  }
  if (local_res8 != puVar2) {
    cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
    puVar6 = puVar2;
    puVar5 = (ulonglong *)puVar2[1];
    while (cVar1 == '\0') {
      if (puVar5[4] < param_2) {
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
    if ((puVar6 == puVar2) || (local_res8 = puVar6, param_2 < puVar6[4])) {
      local_res8 = &local_res10;
      local_res10 = param_2;
      lVar4 = FUN_1800b4c40(param_1 + 0x38,param_2,&local_res8);
      FUN_180091f80(param_1 + 0x38,&local_res8,puVar6,lVar4 + 0x20,lVar4);
    }
    return local_res8[5];
  }
  return 0;
}

