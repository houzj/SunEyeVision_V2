
void FUN_1800d3830(longlong param_1,int param_2,int param_3,ulonglong param_4)

{
  longlong lVar1;
  code *pcVar2;
  undefined8 *puVar3;
  char cVar4;
  BOOL BVar5;
  HANDLE pvVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined8 uVar9;
  int *piVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *local_res8;
  int local_60 [2];
  ulonglong local_58;
  int local_50 [2];
  ulonglong local_48;
  undefined1 local_40 [24];
  
  FUN_1801e5810();
  puVar7 = *(undefined8 **)(param_1 + 0x20);
  cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
  puVar12 = puVar7;
  puVar3 = (undefined8 *)puVar7[1];
  while (cVar4 == '\0') {
    if ((*(int *)(puVar3 + 4) < param_3) ||
       ((*(int *)(puVar3 + 4) <= param_3 && ((ulonglong)puVar3[5] < param_4)))) {
      puVar11 = (undefined8 *)puVar3[2];
    }
    else {
      puVar11 = (undefined8 *)*puVar3;
      puVar12 = puVar3;
    }
    puVar3 = puVar11;
    cVar4 = *(char *)((longlong)puVar11 + 0x19);
  }
  local_res8 = puVar7;
  if (((puVar12 != puVar7) && (*(int *)(puVar12 + 4) <= param_3)) &&
     ((*(int *)(puVar12 + 4) < param_3 || ((ulonglong)puVar12[5] <= param_4)))) {
    local_res8 = puVar12;
  }
  local_60[0] = param_2;
  local_58 = param_4;
  local_50[0] = param_3;
  local_48 = param_4;
  if (local_res8 == puVar7) {
    pvVar6 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    if (pvVar6 == (HANDLE)0x0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18001db50();
        FUN_180015b40(uVar9,4,"[%s@%d] Create event failed, just ignore",
                      "CModuleRstDispatcher::DispatchModuleRst",0x51);
      }
    }
    else {
      puVar7 = (undefined8 *)FUN_1800d66a0(param_1 + 0x20,local_50);
      *puVar7 = pvVar6;
    }
  }
  else {
    puVar7 = (undefined8 *)FUN_1800d66a0(param_1 + 0x20,local_50);
    BVar5 = ResetEvent((HANDLE)*puVar7);
    if (BVar5 == 0) {
      GetLastError();
    }
  }
  puVar7 = *(undefined8 **)(param_1 + 0x30);
  cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
  puVar12 = puVar7;
  puVar3 = (undefined8 *)puVar7[1];
  while (cVar4 == '\0') {
    if ((*(int *)(puVar3 + 4) < local_60[0]) ||
       ((*(int *)(puVar3 + 4) <= local_60[0] && ((ulonglong)puVar3[5] < local_58)))) {
      puVar11 = (undefined8 *)puVar3[2];
    }
    else {
      puVar11 = (undefined8 *)*puVar3;
      puVar12 = puVar3;
    }
    puVar3 = puVar11;
    cVar4 = *(char *)((longlong)puVar11 + 0x19);
  }
  local_res8 = puVar7;
  if (((puVar12 != puVar7) && (*(int *)(puVar12 + 4) <= local_60[0])) &&
     ((*(int *)(puVar12 + 4) < local_60[0] || ((ulonglong)puVar12[5] <= local_58)))) {
    local_res8 = puVar12;
  }
  if (local_res8 == puVar7) {
    pvVar6 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    if (pvVar6 == (HANDLE)0x0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18001db50();
        FUN_180015b40(uVar9,4,"[%s@%d] Create event failed, just ignore",
                      "CModuleRstDispatcher::DispatchModuleRst",100);
      }
    }
    else {
      puVar7 = (undefined8 *)FUN_1800d66a0(param_1 + 0x30,local_60);
      *puVar7 = pvVar6;
    }
  }
  else {
    puVar7 = (undefined8 *)FUN_1800d66a0(param_1 + 0x30,local_60);
    BVar5 = ResetEvent((HANDLE)*puVar7);
    if (BVar5 == 0) {
      GetLastError();
    }
  }
  lVar1 = *(longlong *)(param_1 + 0x50);
  lVar8 = FUN_1800d7430();
  if (*(longlong *)(param_1 + 0x58) == 0x7fffffffffffffe) {
    std::_Xlength_error("list<T> too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  *(longlong *)(param_1 + 0x58) = *(longlong *)(param_1 + 0x58) + 1;
  *(longlong *)(lVar1 + 8) = lVar8;
  **(longlong **)(lVar8 + 8) = lVar8;
  uVar9 = FUN_1800d6810(param_1 + 0x60,local_60);
  FUN_1800d7030(uVar9,local_40);
  piVar10 = (int *)FUN_1800d68d0(param_1 + 0x70,local_50);
  *piVar10 = local_60[0];
  *(ulonglong *)(piVar10 + 2) = local_58;
  BVar5 = SetEvent(*(HANDLE *)(param_1 + 0x10));
  if (BVar5 == 0) {
    GetLastError();
  }
  FUN_1801e5770(param_1);
  return;
}

