
int FUN_18008ba90(undefined8 param_1,undefined4 param_2,undefined8 *param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  undefined8 **ppuVar14;
  undefined4 uVar15;
  undefined8 *local_50;
  undefined8 local_48;
  undefined8 *local_40;
  undefined8 local_38;
  longlong *local_30;
  undefined8 local_28;
  
  FUN_18001ee90(param_3);
  local_48 = 0;
  local_50 = (undefined8 *)FUN_18001f150();
  local_28 = 0;
  local_30 = (longlong *)FUN_18001f150();
  local_38 = 0;
  local_40 = (undefined8 *)FUN_18001f150();
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  ppuVar14 = &local_40;
  iVar7 = FUN_180115850(&DAT_1802b2890,param_2,&local_50,&local_30,ppuVar14);
  puVar10 = local_40;
  puVar11 = local_50;
  uVar15 = (undefined4)((ulonglong)ppuVar14 >> 0x20);
  if (iVar7 == 0) {
    FUN_18001f1b0(param_3,*param_3,*local_50,local_50);
    FUN_18001f1b0(param_3,*param_3,*puVar10,puVar10);
    iVar7 = 0;
  }
  else {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Error occured when get module list from procedure, id=%d",
                    "CGenSolutionDesc::GetNodeListInProcedure",CONCAT44(uVar15,0x3ca),param_2);
    }
  }
  puVar12 = (undefined8 *)*puVar10;
  *puVar10 = puVar10;
  puVar10[1] = puVar10;
  if (puVar12 != puVar10) {
    do {
      puVar3 = (undefined8 *)*puVar12;
      plVar13 = (longlong *)puVar12[3];
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar9 = plVar13 + 1;
        *(int *)plVar9 = (int)*plVar9 + -1;
        UNLOCK();
        puVar10 = local_40;
        if ((int)*plVar9 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          puVar10 = local_40;
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
            puVar10 = local_40;
          }
        }
      }
      operator_delete(puVar12);
      puVar11 = local_50;
      puVar12 = puVar3;
    } while (puVar3 != puVar10);
  }
  operator_delete(puVar10);
  plVar13 = (longlong *)*local_30;
  *local_30 = (longlong)local_30;
  local_30[1] = (longlong)local_30;
  plVar9 = local_30;
  if (plVar13 != local_30) {
    do {
      plVar4 = (longlong *)*plVar13;
      plVar5 = (longlong *)plVar13[3];
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar5 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar9 = local_30;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar1 = (int *)((longlong)plVar5 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar9 = local_30;
          if (*piVar1 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
            plVar9 = local_30;
          }
        }
      }
      operator_delete(plVar13);
      puVar11 = local_50;
      plVar13 = plVar4;
    } while (plVar4 != plVar9);
  }
  operator_delete(plVar9);
  puVar10 = (undefined8 *)*puVar11;
  *puVar11 = puVar11;
  puVar11[1] = puVar11;
  if (puVar10 != puVar11) {
    do {
      puVar12 = (undefined8 *)*puVar10;
      plVar13 = (longlong *)puVar10[3];
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar9 = plVar13 + 1;
        *(int *)plVar9 = (int)*plVar9 + -1;
        UNLOCK();
        puVar11 = local_50;
        if ((int)*plVar9 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          puVar11 = local_50;
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
            puVar11 = local_50;
          }
        }
      }
      operator_delete(puVar10);
      puVar10 = puVar12;
    } while (puVar12 != puVar11);
  }
  operator_delete(puVar11);
  return iVar7;
}

