
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180119690(longlong param_1,undefined4 param_2,undefined8 *param_3)

{
  int *piVar1;
  undefined4 uVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong lVar9;
  longlong lVar11;
  undefined1 auStack_238 [32];
  undefined4 local_218 [2];
  longlong local_210;
  longlong *plStack_208;
  longlong local_200;
  longlong *local_1f8;
  longlong local_1f0;
  undefined1 local_1e8 [8];
  longlong *local_1e0;
  undefined1 local_1d8 [8];
  longlong *local_1d0;
  undefined8 local_1c8;
  undefined1 local_1c0 [8];
  longlong *local_1b8;
  undefined1 local_1b0;
  undefined7 uStack_1af;
  undefined8 local_1a0;
  ulonglong local_198;
  void *local_190 [3];
  ulonglong local_178;
  void *local_170 [3];
  ulonglong local_158;
  char local_148 [256];
  ulonglong local_48;
  longlong lVar10;
  
  local_1c8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_238;
  lVar9 = 0;
  param_3[2] = 0;
  puVar4 = param_3;
  if (0xf < (ulonglong)param_3[3]) {
    puVar4 = (undefined8 *)*param_3;
  }
  *(undefined1 *)puVar4 = 0;
  local_218[0] = param_2;
  local_1f0 = param_1;
  FUN_18010ab20(param_1,&local_200,param_2);
  if (local_200 != 0) {
    puVar4 = (undefined8 *)FUN_18001ec90(local_200,local_170);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    FUN_18011bda0(local_148,"[%d,%s]",local_218[0],puVar4);
    if (0xf < local_158) {
      operator_delete(local_170[0]);
    }
    if (local_148[0] != '\0') {
      lVar10 = -1;
      do {
        lVar9 = lVar10 + 1;
        lVar11 = lVar10 + 1;
        lVar10 = lVar9;
      } while (local_148[lVar11] != '\0');
    }
    FUN_18001f5e0(param_3,local_148,lVar9);
    plVar5 = (longlong *)FUN_18011b290(param_1 + 0x90,local_218);
    puVar4 = (undefined8 *)*plVar5;
    for (puVar3 = (undefined8 *)*puVar4; puVar3 != puVar4; puVar3 = (undefined8 *)*puVar3) {
      uVar2 = *(undefined4 *)(puVar3 + 2);
      plVar6 = (longlong *)FUN_18010ab20(param_1,local_1e8,uVar2);
      plVar5 = local_1f8;
      local_210 = 0;
      if (&local_210 == plVar6) {
        plVar8 = (longlong *)0x0;
      }
      else {
        plVar8 = (longlong *)plVar6[1];
        plVar6[1] = 0;
        local_210 = *plVar6;
        *plVar6 = 0;
      }
      plStack_208 = local_1f8;
      local_200 = local_210;
      if (local_1f8 != (longlong *)0x0) {
        LOCK();
        plVar6 = local_1f8 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          puVar7 = (undefined8 *)*local_1f8;
          local_1f8 = plVar8;
          (*(code *)*puVar7)(plVar5);
          LOCK();
          piVar1 = (int *)((longlong)plVar5 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar8 = local_1f8;
          if (*piVar1 == 0) {
            (**(code **)(*plStack_208 + 8))();
            plVar8 = local_1f8;
          }
        }
      }
      local_1f8 = plVar8;
      plVar5 = local_1e0;
      if (local_1e0 != (longlong *)0x0) {
        LOCK();
        plVar6 = local_1e0 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*local_1e0)(local_1e0);
          LOCK();
          piVar1 = (int *)((longlong)plVar5 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (local_210 == 0) {
        plVar6 = (longlong *)FUN_180108f30(param_1,local_1d8,uVar2);
        plVar5 = local_1d0;
        lVar9 = *plVar6;
        if (local_1d0 != (longlong *)0x0) {
          LOCK();
          plVar6 = local_1d0 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 == 0) {
            (**(code **)*local_1d0)(local_1d0);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
        param_1 = local_1f0;
        if (lVar9 != 0) {
          puVar7 = (undefined8 *)FUN_180108f30(local_1f0,local_1c0,uVar2);
          puVar7 = (undefined8 *)FUN_1800dcef0(*puVar7,&local_1b0);
          if (0xf < (ulonglong)puVar7[3]) {
            puVar7 = (undefined8 *)*puVar7;
          }
          FUN_18011bda0(local_148,", [%d,%s]",uVar2,puVar7);
          if (0xf < local_198) {
            operator_delete((void *)CONCAT71(uStack_1af,local_1b0));
          }
          plVar5 = local_1b8;
          local_198 = 0xf;
          local_1a0 = 0;
          local_1b0 = 0;
          if (local_1b8 != (longlong *)0x0) {
            LOCK();
            plVar6 = local_1b8 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            UNLOCK();
            if ((int)*plVar6 == 0) {
              (**(code **)*local_1b8)(local_1b8);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
          if (local_148[0] == '\0') {
            lVar11 = 0;
          }
          else {
            lVar9 = -1;
            do {
              lVar11 = lVar9 + 1;
              lVar10 = lVar9 + 1;
              lVar9 = lVar11;
            } while (local_148[lVar10] != '\0');
          }
          goto LAB_1801199aa;
        }
      }
      else {
        puVar7 = (undefined8 *)FUN_18001ec90(local_210,local_190);
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        FUN_18011bda0(local_148,", [%d,%s]",uVar2,puVar7);
        if (0xf < local_178) {
          operator_delete(local_190[0]);
        }
        if (local_148[0] == '\0') {
          lVar11 = 0;
        }
        else {
          lVar9 = -1;
          do {
            lVar11 = lVar9 + 1;
            lVar10 = lVar9 + 1;
            lVar9 = lVar11;
          } while (local_148[lVar10] != '\0');
        }
LAB_1801199aa:
        FUN_18001f5e0(param_3,local_148,lVar11);
      }
    }
  }
  plVar5 = local_1f8;
  if (local_1f8 != (longlong *)0x0) {
    LOCK();
    plVar6 = local_1f8 + 1;
    *(int *)plVar6 = (int)*plVar6 + -1;
    UNLOCK();
    if ((int)*plVar6 == 0) {
      (**(code **)*local_1f8)(local_1f8);
      LOCK();
      piVar1 = (int *)((longlong)plVar5 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_1f8 + 8))();
      }
    }
  }
  return;
}

