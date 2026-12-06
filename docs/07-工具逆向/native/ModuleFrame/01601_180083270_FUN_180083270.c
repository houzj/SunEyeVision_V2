
void FUN_180083270(longlong param_1,undefined8 param_2)

{
  float fVar1;
  float fVar2;
  float fVar3;
  int *piVar4;
  float *pfVar5;
  char cVar6;
  int *piVar7;
  int *piVar8;
  longlong lVar9;
  undefined8 uVar10;
  int *piVar11;
  int local_res10 [4];
  int *local_res20;
  undefined8 in_stack_ffffffffffffff98;
  undefined4 uVar12;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  local_res10[0] = (int)param_2;
  if (DAT_1802b229e == '\0') {
    piVar4 = *(int **)(param_1 + 8);
    cVar6 = *(char *)((longlong)*(int **)(piVar4 + 2) + 0x19);
    local_res20 = piVar4;
    piVar11 = *(int **)(piVar4 + 2);
    while (cVar6 == '\0') {
      if (piVar11[8] < local_res10[0]) {
        piVar7 = *(int **)(piVar11 + 4);
        piVar11 = local_res20;
      }
      else {
        piVar7 = *(int **)piVar11;
      }
      local_res20 = piVar11;
      piVar11 = piVar7;
      cVar6 = *(char *)((longlong)piVar7 + 0x19);
    }
    if ((local_res20 == piVar4) || (local_res10[0] < local_res20[8])) {
      local_res20 = piVar4;
    }
    if (local_res20 != piVar4) {
      cVar6 = *(char *)((longlong)*(int **)(piVar4 + 2) + 0x19);
      piVar11 = piVar4;
      piVar7 = *(int **)(piVar4 + 2);
      while (cVar6 == '\0') {
        if (piVar7[8] < local_res10[0]) {
          piVar8 = *(int **)(piVar7 + 4);
          piVar7 = piVar11;
        }
        else {
          piVar8 = *(int **)piVar7;
        }
        piVar11 = piVar7;
        piVar7 = piVar8;
        cVar6 = *(char *)((longlong)piVar8 + 0x19);
      }
      if ((piVar11 == piVar4) || (local_res10[0] < piVar11[8])) {
        local_res20 = local_res10;
        lVar9 = FUN_180085750(param_1 + 8,param_2,&local_res20);
        FUN_180085790(param_1 + 8,&local_res20,piVar11,lVar9 + 0x20,lVar9);
        uVar12 = (undefined4)((ulonglong)lVar9 >> 0x20);
        piVar11 = local_res20;
      }
      FUN_180083a70();
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        pfVar5 = *(float **)(piVar11 + 10);
        fVar1 = pfVar5[2];
        fVar2 = *pfVar5;
        fVar3 = pfVar5[1];
        uVar10 = FUN_18001db50();
        FUN_180015b40(uVar10,0,
                      "[%s@%d] #[Time statistics]# Procedure[%d] (max=%.3fms, min=%.3fms, avg=%.3fms, execute count=%d)"
                      ,"CFrameRuntimeInfo::InsertProcedureeTime",CONCAT44(uVar12,0x25),
                      local_res10[0],(double)fVar3,(double)fVar2,(double)fVar1,
                      *(undefined8 *)(pfVar5 + 4));
      }
    }
  }
  return;
}

