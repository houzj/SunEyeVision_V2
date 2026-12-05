
void FUN_1800d3b10(longlong param_1,int param_2,ulonglong param_3,int *param_4)

{
  int *piVar1;
  int *piVar2;
  char cVar3;
  BOOL BVar4;
  HANDLE pvVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  longlong lVar8;
  int *piVar9;
  int *piVar10;
  int *local_res8;
  undefined8 in_stack_ffffffffffffffa8;
  undefined4 uVar11;
  int local_40 [2];
  ulonglong local_38;
  undefined1 local_30 [24];
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  FUN_1801e5810();
  piVar1 = *(int **)(param_1 + 0x30);
  cVar3 = *(char *)((longlong)*(int **)(piVar1 + 2) + 0x19);
  piVar10 = piVar1;
  piVar2 = *(int **)(piVar1 + 2);
  while (cVar3 == '\0') {
    if ((piVar2[8] < param_2) || ((piVar2[8] <= param_2 && (*(ulonglong *)(piVar2 + 10) < param_3)))
       ) {
      piVar9 = *(int **)(piVar2 + 4);
    }
    else {
      piVar9 = *(int **)piVar2;
      piVar10 = piVar2;
    }
    piVar2 = piVar9;
    cVar3 = *(char *)((longlong)piVar9 + 0x19);
  }
  local_res8 = piVar1;
  if (((piVar10 != piVar1) && (piVar10[8] <= param_2)) &&
     ((piVar10[8] < param_2 || (*(ulonglong *)(piVar10 + 10) <= param_3)))) {
    local_res8 = piVar10;
  }
  local_40[0] = param_2;
  local_38 = param_3;
  if (local_res8 == piVar1) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    if (pvVar5 == (HANDLE)0x0) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar7 = FUN_18001db50();
        FUN_180015b40(uVar7,4,"[%s@%d] Create event failed, just ignore",
                      "CModuleRstDispatcher::DispatchProcedureStatus",CONCAT44(uVar11,0x88));
      }
    }
    else {
      puVar6 = (undefined8 *)FUN_1800d66a0(param_1 + 0x30,local_40);
      *puVar6 = pvVar5;
    }
  }
  else {
    puVar6 = (undefined8 *)FUN_1800d66a0(param_1 + 0x30,local_40);
    BVar4 = ResetEvent((HANDLE)*puVar6);
    if (BVar4 == 0) {
      GetLastError();
    }
  }
  piVar1 = *(int **)(param_1 + 0x80);
  cVar3 = *(char *)((longlong)*(int **)(piVar1 + 2) + 0x19);
  piVar10 = piVar1;
  piVar2 = *(int **)(piVar1 + 2);
  while (cVar3 == '\0') {
    if ((piVar2[8] < local_40[0]) ||
       ((piVar2[8] <= local_40[0] && (*(ulonglong *)(piVar2 + 10) < local_38)))) {
      piVar9 = *(int **)(piVar2 + 4);
    }
    else {
      piVar9 = *(int **)piVar2;
      piVar10 = piVar2;
    }
    piVar2 = piVar9;
    cVar3 = *(char *)((longlong)piVar9 + 0x19);
  }
  if (((piVar10 == piVar1) || (local_40[0] < piVar10[8])) ||
     ((local_40[0] <= piVar10[8] && (local_38 < *(ulonglong *)(piVar10 + 10))))) {
    local_res8 = local_40;
    lVar8 = FUN_1800d7b00(param_1 + 0x80);
    FUN_1800d7b40(param_1 + 0x80,&local_res8,piVar10,lVar8 + 0x20,lVar8);
    piVar10 = local_res8;
  }
  if (piVar10 + 0xc != param_4) {
    FUN_180006470(piVar10 + 0xc,param_4,0,0xffffffffffffffff);
  }
  FUN_1800d6ec0(param_1 + 0x90,local_30);
  BVar4 = SetEvent(*(HANDLE *)(param_1 + 0x10));
  if (BVar4 == 0) {
    GetLastError();
  }
  FUN_1801e5770(param_1);
  return;
}

