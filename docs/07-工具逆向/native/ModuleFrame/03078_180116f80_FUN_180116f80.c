
ulonglong FUN_180116f80(longlong param_1,undefined8 param_2,int param_3)

{
  char cVar1;
  ulonglong *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  byte bVar5;
  ulonglong *puVar6;
  longlong lVar7;
  longlong *plVar8;
  ulonglong *puVar9;
  ulonglong *puVar10;
  int local_res10 [2];
  ulonglong *local_res20;
  
  local_res10[0] = (int)param_2;
  puVar2 = *(ulonglong **)(param_1 + 0x50);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_res20 = puVar2;
  puVar10 = (ulonglong *)puVar2[1];
  while (cVar1 == '\0') {
    if ((int)puVar10[4] < local_res10[0]) {
      puVar9 = (ulonglong *)puVar10[2];
      puVar10 = local_res20;
    }
    else {
      puVar9 = (ulonglong *)*puVar10;
    }
    local_res20 = puVar10;
    puVar10 = puVar9;
    cVar1 = *(char *)((longlong)puVar9 + 0x19);
  }
  if ((local_res20 == puVar2) || (local_res10[0] < (int)local_res20[4])) {
    local_res20 = puVar2;
  }
  if (local_res20 == puVar2) {
    return (ulonglong)puVar2 & 0xffffffffffffff00;
  }
  bVar5 = 0;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  puVar10 = puVar2;
  puVar9 = (ulonglong *)puVar2[1];
  while (cVar1 == '\0') {
    if ((int)puVar9[4] < local_res10[0]) {
      puVar6 = (ulonglong *)puVar9[2];
      puVar9 = puVar10;
    }
    else {
      puVar6 = (ulonglong *)*puVar9;
    }
    puVar10 = puVar9;
    puVar9 = puVar6;
    cVar1 = *(char *)((longlong)puVar6 + 0x19);
  }
  if ((puVar10 == puVar2) || (local_res10[0] < (int)puVar10[4])) {
    local_res20 = (ulonglong *)local_res10;
    lVar7 = FUN_18009f6e0(param_1 + 0x50,param_2,&local_res20);
    FUN_18009f760(param_1 + 0x50,&local_res20,puVar10,lVar7 + 0x20,lVar7);
    puVar10 = local_res20;
  }
  plVar8 = *(longlong **)puVar10[5];
  if (plVar8 != (longlong *)puVar10[5]) {
    do {
      if (*(int *)((longlong)plVar8 + 0x1c) == param_3) {
        bVar5 = 1;
        break;
      }
      bVar5 = FUN_180116f80(param_1,*(int *)((longlong)plVar8 + 0x1c),param_3);
      if (bVar5 != 0) break;
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar8 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar8 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar8[1] + 0x19);
          plVar4 = (longlong *)plVar8[1];
          plVar3 = plVar8;
          while ((plVar8 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar8[2]))) {
            cVar1 = *(char *)(plVar8[1] + 0x19);
            plVar4 = (longlong *)plVar8[1];
            plVar3 = plVar8;
          }
        }
      }
    } while (plVar8 != (longlong *)puVar10[5]);
  }
  return (ulonglong)bVar5;
}

