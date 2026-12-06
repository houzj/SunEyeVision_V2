
void FUN_1800d5b00(longlong param_1,int param_2,ulonglong param_3)

{
  int *piVar1;
  int *piVar2;
  char cVar3;
  DWORD DVar4;
  int *piVar5;
  longlong lVar6;
  undefined8 uVar7;
  int *piVar8;
  int *local_res8;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar9;
  int local_18 [2];
  ulonglong local_10;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  piVar1 = *(int **)(param_1 + 0x20);
  cVar3 = *(char *)((longlong)*(int **)(piVar1 + 2) + 0x19);
  piVar8 = piVar1;
  piVar2 = *(int **)(piVar1 + 2);
  while (cVar3 == '\0') {
    if ((piVar2[8] < param_2) || ((piVar2[8] <= param_2 && (*(ulonglong *)(piVar2 + 10) < param_3)))
       ) {
      piVar5 = *(int **)(piVar2 + 4);
    }
    else {
      piVar5 = *(int **)piVar2;
      piVar8 = piVar2;
    }
    piVar2 = piVar5;
    cVar3 = *(char *)((longlong)piVar5 + 0x19);
  }
  local_res8 = piVar1;
  if (((piVar8 != piVar1) && (piVar8[8] <= param_2)) &&
     ((piVar8[8] < param_2 || (*(ulonglong *)(piVar8 + 10) <= param_3)))) {
    local_res8 = piVar8;
  }
  if (local_res8 != piVar1) {
    cVar3 = *(char *)((longlong)*(int **)(piVar1 + 2) + 0x19);
    piVar8 = piVar1;
    piVar2 = *(int **)(piVar1 + 2);
    while (cVar3 == '\0') {
      if ((piVar2[8] < param_2) ||
         ((piVar2[8] <= param_2 && (*(ulonglong *)(piVar2 + 10) < param_3)))) {
        piVar5 = *(int **)(piVar2 + 4);
      }
      else {
        piVar5 = *(int **)piVar2;
        piVar8 = piVar2;
      }
      piVar2 = piVar5;
      cVar3 = *(char *)((longlong)piVar5 + 0x19);
    }
    local_18[0] = param_2;
    local_10 = param_3;
    if (((piVar8 == piVar1) || (param_2 < piVar8[8])) ||
       ((param_2 <= piVar8[8] && (param_3 < *(ulonglong *)(piVar8 + 10))))) {
      local_res8 = local_18;
      lVar6 = FUN_1800d7140(param_1 + 0x20,piVar1,&local_res8);
      FUN_1800d7180(param_1 + 0x20,&local_res8,piVar8,lVar6 + 0x20,lVar6);
      uVar9 = (undefined4)((ulonglong)lVar6 >> 0x20);
      piVar8 = local_res8;
    }
    DVar4 = WaitForSingleObject(*(HANDLE *)(piVar8 + 0xc),60000);
    if (((DVar4 & 0xffffff7f) != 0) &&
       (((DVar4 == 0x102 || (DVar4 = GetLastError(), DVar4 != 0)) &&
        (cVar3 = FUN_18001dbc0(4), cVar3 != '\0')))) {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,
                    "[%s@%d] Wait for dispatching module result to finish failed, module id=%d, cache id=%d"
                    ,"CModuleRstDispatcher::WaitDispatchFinished",CONCAT44(uVar9,0x1f5),param_2,
                    param_3);
    }
  }
  return;
}

