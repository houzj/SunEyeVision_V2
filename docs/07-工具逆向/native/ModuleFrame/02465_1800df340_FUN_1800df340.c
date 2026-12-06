
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800df340(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  undefined4 *puVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined1 auVar8 [16];
  undefined4 uVar9;
  undefined4 uVar10;
  undefined4 uVar11;
  longlong *plVar12;
  char cVar13;
  __uint64 _Var14;
  void *pvVar15;
  undefined8 uVar16;
  int iVar17;
  char *pcVar18;
  ulonglong uVar19;
  ulonglong uVar20;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined4 local_a0;
  char *local_98;
  undefined8 *local_90;
  uint local_88;
  ulonglong local_80;
  undefined8 *local_78;
  longlong *local_70;
  undefined8 local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  local_80 = *(ulonglong *)(param_1 + 0x120);
  if (local_80 != 0) {
    iVar17 = (int)local_80;
    if ((*(int *)(param_1 + 0x148) < iVar17) && (*(void **)(param_1 + 0x140) != (void *)0x0)) {
      operator_delete__(*(void **)(param_1 + 0x140));
      *(undefined8 *)(param_1 + 0x140) = 0;
      *(undefined4 *)(param_1 + 0x13c) = 0;
      *(undefined4 *)(param_1 + 0x138) = 0xffffffff;
      *(undefined4 *)(param_1 + 0x148) = 0;
    }
    uVar19 = 0;
    if (*(longlong *)(param_1 + 0x140) == 0) {
      auVar8._8_8_ = 0;
      auVar8._0_8_ = (longlong)iVar17;
      _Var14 = SUB168(ZEXT816(0x28) * auVar8,0);
      if (SUB168(ZEXT816(0x28) * auVar8,8) != 0) {
        _Var14 = 0xffffffffffffffff;
      }
      pvVar15 = operator_new(_Var14);
      *(void **)(param_1 + 0x140) = pvVar15;
      *(int *)(param_1 + 0x148) = iVar17;
    }
    *(undefined4 *)(param_1 + 0x13c) = 0;
    *(undefined4 *)(param_1 + 0x138) = *(undefined4 *)(param_1 + 0x50);
    local_88 = 0;
    puVar5 = *(undefined8 **)(param_1 + 0x118);
    uVar20 = uVar19;
    for (puVar6 = (undefined8 *)*puVar5; puVar6 != puVar5; puVar6 = (undefined8 *)*puVar6) {
      if (puVar6[2] != 0) {
        local_68 = 0;
        uStack_60 = 0;
        if (puVar6[3] != 0) {
          LOCK();
          piVar1 = (int *)(puVar6[3] + 8);
          *piVar1 = *piVar1 + 1;
          UNLOCK();
        }
        FUN_180015c40(&local_68);
        FUN_1800dfdc0(param_1,&local_68,0,
                      *(longlong *)(param_1 + 0x140) + (longlong)(int)uVar19 * 0x28);
        local_80 = CONCAT44(local_80._4_4_,*(undefined4 *)(puVar6[2] + 0x2c));
        if ((DAT_1802b3d98 & 1) == 0) {
          DAT_1802b3d98 = DAT_1802b3d98 | 1;
          FUN_1800d8ff0();
          atexit((_func_5014 *)&LAB_180203090);
        }
        lVar7 = *(longlong *)(param_1 + 0x140);
        FUN_1800d9740(&DAT_1802b3da0,&local_78,local_80 & 0xffffffff);
        plVar12 = local_70;
        if (local_78 != (undefined8 *)0x0) {
          uVar16 = ((undefined8 *)(lVar7 + uVar20))[1];
          *local_78 = *(undefined8 *)(lVar7 + uVar20);
          local_78[1] = uVar16;
          puVar3 = (undefined4 *)(lVar7 + 0x10 + uVar20);
          uVar9 = puVar3[1];
          uVar10 = puVar3[2];
          uVar11 = puVar3[3];
          *(undefined4 *)(local_78 + 2) = *puVar3;
          *(undefined4 *)((longlong)local_78 + 0x14) = uVar9;
          *(undefined4 *)(local_78 + 3) = uVar10;
          *(undefined4 *)((longlong)local_78 + 0x1c) = uVar11;
          local_78[4] = *(undefined8 *)(lVar7 + 0x20 + uVar20);
        }
        if (local_70 != (longlong *)0x0) {
          LOCK();
          plVar2 = local_70 + 1;
          lVar7 = *plVar2;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)lVar7 == 1) {
            (**(code **)*local_70)(local_70);
            LOCK();
            piVar1 = (int *)((longlong)plVar12 + 0xc);
            iVar17 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar17 == 1) {
              (**(code **)(*local_70 + 8))();
            }
          }
        }
        local_88 = local_88 + 1;
        uVar19 = (ulonglong)local_88;
        uVar20 = uVar20 + 0x28;
        *(int *)(param_1 + 0x13c) = *(int *)(param_1 + 0x13c) + 1;
      }
    }
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      _DAT_1802b2230 = 1;
      DAT_1802b2238 = 0;
      DAT_1802b2240 = (longlong *)0x0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      _DAT_1802b2270 = 0;
      atexit(thunk_FUN_18001da80);
    }
    plVar12 = DAT_1802b2240;
    lVar7 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar7 == 0) {
      if (plVar12 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar12 + 1;
        lVar7 = *plVar2;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)lVar7 == 1) {
          (**(code **)*plVar12)(plVar12);
          LOCK();
          piVar1 = (int *)((longlong)plVar12 + 0xc);
          iVar17 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar17 == 1) {
            (**(code **)(*plVar12 + 8))(plVar12);
          }
        }
      }
    }
    else {
      iVar17 = *(int *)(lVar7 + 0x40);
      if (plVar12 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar12 + 1;
        lVar7 = *plVar2;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)lVar7 == 1) {
          (**(code **)*plVar12)(plVar12);
          LOCK();
          piVar1 = (int *)((longlong)plVar12 + 0xc);
          iVar4 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar4 == 1) {
            (**(code **)(*plVar12 + 8))(plVar12);
          }
        }
      }
      if ((iVar17 == 0) && (cVar13 = FUN_18001dbc0(0), cVar13 != '\0')) {
        local_90 = (undefined8 *)FUN_180108040(&local_50,param_1 + 0x138);
        if (0xf < (ulonglong)local_90[3]) {
          local_90 = (undefined8 *)*local_90;
        }
        pcVar18 = "false";
        if (*(char *)(param_1 + 400) != '\0') {
          pcVar18 = "true";
        }
        uVar16 = FUN_18001db50();
        local_a0 = *(undefined4 *)(param_1 + 0x50);
        local_a8 = 0x35a;
        local_98 = pcVar18;
        FUN_180015b40(uVar16,0,"[%s@%d] Report module state for procedure[%d, %s], %s",
                      "CProcedure::ReportModuleState");
        if (0xf < local_38) {
          operator_delete((void *)CONCAT71(uStack_4f,local_50));
        }
        local_38 = 0xf;
        local_40 = 0;
        local_50 = 0;
      }
    }
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6258)(0xe,param_1 + 0x138,DAT_1802b2180);
    }
  }
  return;
}

