
void FUN_1800835d0(longlong param_1,undefined8 param_2)

{
  float fVar1;
  float fVar2;
  float fVar3;
  int *piVar4;
  char cVar5;
  int *piVar6;
  int *piVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined8 uVar10;
  int *piVar11;
  int local_res10 [6];
  undefined8 in_stack_ffffffffffffff88;
  undefined4 uVar12;
  int *local_48 [8];
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
  local_res10[0] = (int)param_2;
  if (DAT_1802b229e == '\0') {
    piVar4 = *(int **)(param_1 + 0x18);
    param_1 = param_1 + 0x18;
    cVar5 = *(char *)((longlong)*(int **)(piVar4 + 2) + 0x19);
    local_48[0] = piVar4;
    piVar11 = *(int **)(piVar4 + 2);
    while (cVar5 == '\0') {
      if (piVar11[8] < local_res10[0]) {
        piVar6 = *(int **)(piVar11 + 4);
        piVar11 = local_48[0];
      }
      else {
        piVar6 = *(int **)piVar11;
      }
      local_48[0] = piVar11;
      piVar11 = piVar6;
      cVar5 = *(char *)((longlong)piVar6 + 0x19);
    }
    if ((local_48[0] == piVar4) || (local_res10[0] < local_48[0][8])) {
      local_48[0] = piVar4;
    }
    if (local_48[0] != piVar4) {
      cVar5 = *(char *)((longlong)*(int **)(piVar4 + 2) + 0x19);
      piVar11 = piVar4;
      piVar6 = *(int **)(piVar4 + 2);
      while (cVar5 == '\0') {
        if (piVar6[8] < local_res10[0]) {
          piVar7 = *(int **)(piVar6 + 4);
          piVar6 = piVar11;
        }
        else {
          piVar7 = *(int **)piVar6;
        }
        piVar11 = piVar6;
        piVar6 = piVar7;
        cVar5 = *(char *)((longlong)piVar7 + 0x19);
      }
      if ((piVar11 == piVar4) || (local_res10[0] < piVar11[8])) {
        local_48[0] = local_res10;
        lVar8 = FUN_180085750(param_1,param_2,local_48);
        FUN_180085790(param_1,local_48,piVar11,lVar8 + 0x20,lVar8);
        uVar12 = (undefined4)((ulonglong)lVar8 >> 0x20);
      }
      FUN_180083a70();
      FUN_1800854d0(param_1,local_res10);
      FUN_180083a70();
      plVar9 = (longlong *)FUN_1800854d0(param_1,local_res10);
      lVar8 = *plVar9;
      cVar5 = FUN_18001dbc0(0);
      if (cVar5 != '\0') {
        fVar1 = *(float *)(lVar8 + 0x48);
        fVar2 = *(float *)(lVar8 + 0x40);
        fVar3 = *(float *)(lVar8 + 0x44);
        uVar10 = FUN_18001db50();
        FUN_180015b40(uVar10,0,
                      "[%s@%d] #[Time statistics]# Module[%d] (max=%.3fms, min=%.3fms, avg=%.3fms, execute count=%d)"
                      ,"CFrameRuntimeInfo::InsertModuleTime",CONCAT44(uVar12,0x46),local_res10[0],
                      (double)fVar3,(double)fVar2,(double)fVar1,*(undefined8 *)(lVar8 + 0x50));
      }
    }
  }
  return;
}

