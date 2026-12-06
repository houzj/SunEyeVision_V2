
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800b9c50(undefined8 param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  double dVar4;
  double dVar5;
  double dVar6;
  double dVar7;
  char cVar8;
  BOOL BVar9;
  int iVar10;
  longlong *plVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined1 *puVar15;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_178 [32];
  undefined4 local_158;
  undefined4 local_150;
  undefined8 *local_148;
  undefined8 *local_140;
  double local_138;
  undefined4 local_128;
  undefined4 local_124;
  LARGE_INTEGER local_120;
  undefined8 local_118;
  longlong *plStack_110;
  LARGE_INTEGER local_108;
  LARGE_INTEGER local_100;
  LARGE_INTEGER local_f8;
  undefined8 local_f0;
  undefined1 local_e8 [16];
  longlong *local_d8;
  undefined1 local_d0;
  undefined7 uStack_cf;
  undefined8 local_c0;
  ulonglong local_b8;
  void *local_b0 [3];
  ulonglong local_98;
  void *local_90 [3];
  ulonglong local_78;
  ulonglong local_70;
  
  local_f0 = 0xfffffffffffffffe;
  local_70 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  if (DAT_1802b229e == '\0') {
    if ((DAT_1802b40c4 & 1) == 0) {
      DAT_1802b40c4 = DAT_1802b40c4 | 1;
      FUN_1800bd270();
      atexit((_func_5014 *)&LAB_1802033c0);
    }
    plVar11 = (longlong *)FUN_1800bec10(&DAT_1802b40d0,param_2);
    if (plVar11[1] != 0) {
      local_128 = 0xffffffff;
      local_b8 = 0xf;
      iVar10 = 0;
      local_c0 = 0;
      local_d0 = 0;
      FUN_180006300(&local_d0,&DAT_18021cf35,0);
      dVar7 = DAT_18023a738;
      dVar6 = DAT_18023a708;
      local_124 = 0;
      local_118 = 0;
      plStack_110 = (longlong *)0x0;
      puVar14 = (undefined8 *)*plVar11;
      puVar3 = (undefined8 *)*puVar14;
      do {
        if (puVar3 == puVar14) {
LAB_1800b9f80:
          plVar11 = plStack_110;
          if (plStack_110 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_110 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_110)(plStack_110);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
          if (local_b8 < 0x10) {
            return iVar10;
          }
          operator_delete((void *)CONCAT71(uStack_cf,local_d0));
          return iVar10;
        }
        local_128 = *(undefined4 *)(puVar3 + 9);
        if ((undefined8 *)&local_d0 != puVar3 + 5) {
          FUN_180006470(&local_d0,puVar3 + 5,0,0xffffffffffffffff);
        }
        local_124 = *(undefined4 *)(puVar3 + 4);
        FUN_18007dd70(&local_118,puVar3 + 2);
        BVar9 = QueryPerformanceFrequency(&local_108);
        dVar5 = 0.0;
        if ((BVar9 != 0) && (BVar9 = QueryPerformanceCounter(&local_f8), dVar5 = 0.0, BVar9 != 0)) {
          dVar5 = ((double)local_f8.QuadPart / (double)local_108.QuadPart) * dVar7;
        }
        uVar12 = FUN_1800bd180(local_e8,&local_124,&local_118);
        iVar10 = FUN_1800ba000(extraout_XMM0_Da,local_128,&local_d0,uVar12);
        plVar11 = local_d8;
        if (local_d8 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_d8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_d8)(local_d8);
            LOCK();
            piVar2 = (int *)((longlong)plVar11 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar11 + 8))(plVar11);
            }
          }
        }
        if (iVar10 != 0) {
          cVar8 = FUN_18001dbc0(4);
          if (cVar8 != '\0') {
            puVar14 = (undefined8 *)FUN_18008f870(local_90,iVar10);
            if (0xf < (ulonglong)puVar14[3]) {
              puVar14 = (undefined8 *)*puVar14;
            }
            puVar15 = &local_d0;
            if (0xf < local_b8) {
              puVar15 = (undefined1 *)CONCAT71(uStack_cf,local_d0);
            }
            uVar12 = FUN_18001db50();
            local_150 = local_128;
            local_158 = 0x2b;
            local_148 = (undefined8 *)puVar15;
            local_140 = puVar14;
            FUN_180015b40(uVar12,4,"[%s@%d] Set module[%d] running param[%s] failed, error code=%s",
                          "CModuleParamBindingHandler::ProcessModuleParamBindings");
            if (0xf < local_78) {
              operator_delete(local_90[0]);
            }
          }
          goto LAB_1800b9f80;
        }
        BVar9 = QueryPerformanceFrequency(&local_120);
        dVar4 = 0.0;
        if ((BVar9 != 0) && (BVar9 = QueryPerformanceCounter(&local_100), dVar4 = 0.0, BVar9 != 0))
        {
          dVar4 = ((double)local_100.QuadPart / (double)local_120.QuadPart) * dVar7;
        }
        if ((dVar6 < dVar4 - dVar5) && (cVar8 = FUN_18001dbc0(3), cVar8 != '\0')) {
          puVar13 = (undefined8 *)FUN_18008f870(local_b0,0);
          if (0xf < (ulonglong)puVar13[3]) {
            puVar13 = (undefined8 *)*puVar13;
          }
          puVar15 = &local_d0;
          if (0xf < local_b8) {
            puVar15 = (undefined1 *)CONCAT71(uStack_cf,local_d0);
          }
          uVar12 = FUN_18001db50();
          local_150 = local_128;
          local_158 = 0x31;
          local_148 = (undefined8 *)puVar15;
          local_140 = puVar13;
          local_138 = dVar4 - dVar5;
          FUN_180015b40(uVar12,3,
                        "[%s@%d] Set module[%d] running param[%s] timeout, error code=%s, time = %lf"
                        ,"CModuleParamBindingHandler::ProcessModuleParamBindings");
          if (0xf < local_98) {
            operator_delete(local_b0[0]);
          }
        }
        puVar3 = (undefined8 *)*puVar3;
      } while( true );
    }
  }
  return 0;
}

