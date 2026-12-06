
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180046b90(undefined8 param_1,int param_2,longlong *param_3)

{
  int *piVar1;
  longlong **pplVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 **ppuVar9;
  longlong lVar10;
  longlong *extraout_RAX;
  longlong *plVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  undefined8 uVar14;
  undefined1 auStack_e8 [32];
  undefined4 local_c8;
  int local_c0;
  undefined8 *local_b8;
  undefined1 local_a8;
  longlong *local_a0;
  undefined8 local_98;
  longlong local_90;
  longlong *local_88;
  longlong local_80;
  longlong *local_78;
  undefined8 *local_70;
  undefined8 *local_68;
  undefined8 local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  FUN_18001ee90(param_3);
  local_a0 = (longlong *)0x0;
  local_98 = 0;
  local_a0 = (longlong *)FUN_180079120(&local_a0);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_90,param_2);
  plVar11 = local_88;
  if (local_90 == 0) {
    if (local_88 != (longlong *)0x0) {
      LOCK();
      plVar13 = local_88 + 1;
      *(int *)plVar13 = (int)*plVar13 + -1;
      UNLOCK();
      if ((int)*plVar13 == 0) {
        (**(code **)*local_88)(local_88);
        LOCK();
        piVar1 = (int *)((longlong)plVar11 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_88 + 8))();
        }
      }
    }
    cVar5 = FUN_18001dbc0(4);
    uVar14 = 0xe0000302;
    plVar11 = local_a0;
    if (cVar5 != '\0') {
      local_b8 = (undefined8 *)FUN_18008f870(local_58,0xe0000302);
      if (0xf < (ulonglong)local_b8[3]) {
        local_b8 = (undefined8 *)*local_b8;
      }
      uVar6 = FUN_18001db50();
      local_c8 = 0x6ae;
      local_c0 = param_2;
      FUN_180015b40(uVar6,4,"[%s@%d] Get next module list failed, moduleId=%d, return code: %s",
                    "CControlDelegate::GetNextModuleList");
      plVar11 = local_a0;
      if (0xf < local_40) {
        operator_delete(local_58[0]);
        plVar11 = local_a0;
      }
    }
    goto LAB_180046ea4;
  }
  if (local_88 != (longlong *)0x0) {
    LOCK();
    plVar13 = local_88 + 1;
    *(int *)plVar13 = (int)*plVar13 + -1;
    UNLOCK();
    if ((int)*plVar13 == 0) {
      (**(code **)*local_88)(local_88);
      LOCK();
      piVar1 = (int *)((longlong)plVar11 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_88 + 8))();
      }
    }
  }
  puVar7 = (undefined8 *)DAT_1802b28f0[1];
  puVar12 = DAT_1802b28f0;
  if (*(char *)((longlong)DAT_1802b28f0[1] + 0x19) == '\0') {
    do {
      if (*(int *)(puVar7 + 4) < param_2) {
        puVar8 = (undefined8 *)puVar7[2];
      }
      else {
        puVar8 = (undefined8 *)*puVar7;
        puVar12 = puVar7;
      }
      puVar7 = puVar8;
    } while (*(char *)((longlong)puVar8 + 0x19) == '\0');
    if ((puVar12 == DAT_1802b28f0) || (param_2 < *(int *)(puVar12 + 4))) goto LAB_180046d3b;
    local_68 = puVar12;
    ppuVar9 = &local_68;
  }
  else {
LAB_180046d3b:
    local_70 = DAT_1802b28f0;
    ppuVar9 = &local_70;
  }
  if ((*ppuVar9 != DAT_1802b28f0) && (pplVar2 = (longlong **)(*ppuVar9 + 5), &local_a0 != pplVar2))
  {
    FUN_180070280(&local_a0);
    local_a8 = 0;
    FUN_180077c20(&local_a0,pplVar2,0);
  }
  plVar13 = (longlong *)*local_a0;
  plVar11 = local_a0;
  if (plVar13 != local_a0) {
    do {
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_18010ab20(&DAT_1802b2890,&local_80,*(undefined4 *)((longlong)plVar13 + 0x1c));
      if (local_80 != 0) {
        lVar4 = *param_3;
        lVar10 = FUN_18001f260();
        if (param_3[1] == 0x7fffffffffffffe) {
          std::_Xlength_error("list<T> too long");
          plVar11 = extraout_RAX;
          break;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar4 + 8) = lVar10;
        **(longlong **)(lVar10 + 8) = lVar10;
      }
      plVar11 = local_78;
      if (local_78 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_78 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*local_78)(local_78);
          LOCK();
          piVar1 = (int *)((longlong)plVar11 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_78 + 8))();
          }
        }
      }
      if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
        plVar11 = (longlong *)plVar13[2];
        if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
          cVar5 = *(char *)(*plVar11 + 0x19);
          plVar13 = plVar11;
          plVar11 = (longlong *)*plVar11;
          while (cVar5 == '\0') {
            cVar5 = *(char *)(*plVar11 + 0x19);
            plVar13 = plVar11;
            plVar11 = (longlong *)*plVar11;
          }
        }
        else {
          cVar5 = *(char *)(plVar13[1] + 0x19);
          plVar3 = (longlong *)plVar13[1];
          plVar11 = plVar13;
          while ((plVar13 = plVar3, cVar5 == '\0' && (plVar11 == (longlong *)plVar13[2]))) {
            cVar5 = *(char *)(plVar13[1] + 0x19);
            plVar3 = (longlong *)plVar13[1];
            plVar11 = plVar13;
          }
        }
      }
      plVar11 = local_a0;
    } while (plVar13 != local_a0);
  }
  uVar14 = 0;
LAB_180046ea4:
  cVar5 = *(char *)(plVar11[1] + 0x19);
  plVar13 = (longlong *)plVar11[1];
  while (cVar5 == '\0') {
    FUN_18003c700(&local_a0,plVar13[2]);
    plVar11 = (longlong *)*plVar13;
    operator_delete(plVar13);
    cVar5 = *(char *)((longlong)plVar11 + 0x19);
    plVar13 = plVar11;
    plVar11 = local_a0;
  }
  plVar11[1] = (longlong)plVar11;
  *local_a0 = (longlong)local_a0;
  local_a0[2] = (longlong)local_a0;
  local_98 = 0;
  operator_delete(local_a0);
  return uVar14;
}

