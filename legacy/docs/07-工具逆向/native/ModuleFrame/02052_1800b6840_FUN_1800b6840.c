
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800b6840(longlong param_1,int param_2)

{
  int *piVar1;
  longlong *plVar2;
  double dVar3;
  double dVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  undefined8 uVar12;
  bool bVar13;
  undefined1 auStack_108 [32];
  undefined4 local_e8;
  int local_e0;
  undefined8 *local_d8;
  undefined8 *local_d0;
  int local_c8 [2];
  int local_c0 [2];
  longlong local_b8;
  undefined8 local_b0;
  undefined1 local_a8 [8];
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  ulonglong local_60;
  
  local_b0 = 0xfffffffffffffffe;
  local_60 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_b8 = param_1 + 0x38;
  local_c0[0] = param_2;
  iVar8 = _Mtx_lock();
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  if ((DAT_1802b4158 & 1) == 0) {
    DAT_1802b4158 = DAT_1802b4158 | 1;
    FUN_1800e88e0();
    atexit(thunk_FUN_18008ef40);
  }
  local_c8[0] = param_2;
  FUN_180085560(&DAT_1802b41d8,local_c8);
  FUN_1800eb4f0(&DAT_1802b41e8,local_c8);
  FUN_180085560(&DAT_1802b41f8,local_c8);
  uVar12 = 0;
  cVar7 = FUN_18001dbc0(2);
  if (cVar7 != '\0') {
    uVar9 = FUN_18001db50();
    local_e8 = 0xf4;
    local_e0 = param_2;
    FUN_180015b40(uVar9,2,"[%s@%d] Unload module[%d] begin","CModuleLoader::Unload");
  }
  plVar11 = (longlong *)**(longlong **)(param_1 + 8);
  bVar13 = plVar11 == *(longlong **)(param_1 + 8);
  do {
    if (bVar13) {
LAB_1800b6b87:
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
      plVar11 = DAT_1802b2240;
      lVar5 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar5 == 0) {
        if (plVar11 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar11 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar11)(plVar11);
            LOCK();
            piVar1 = (int *)((longlong)plVar11 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar11 + 8))(plVar11);
            }
          }
        }
      }
      else {
        iVar8 = *(int *)(lVar5 + 0x40);
        if (plVar11 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar11 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar11)(plVar11);
            LOCK();
            piVar1 = (int *)((longlong)plVar11 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar11 + 8))(plVar11);
            }
          }
        }
        if (iVar8 < 3) {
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
          local_e0 = local_c0[0];
          local_e8 = 0x135;
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Unload module[%d] finish","CModuleLoader::Unload")
          ;
        }
      }
      iVar8 = _Mtx_unlock(local_b8);
      if (iVar8 != 0) {
        std::_Throw_C_error(iVar8);
      }
      return uVar12;
    }
    piVar1 = (int *)plVar11[4];
    if ((piVar1 != (int *)0x0) && (*piVar1 == param_2)) {
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        puVar10 = (undefined8 *)FUN_18008f870(local_a0,piVar1);
        if (0xf < (ulonglong)puVar10[3]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        uVar9 = FUN_18001db50();
        local_e8 = 0xff;
        local_e0 = param_2;
        local_d8 = puVar10;
        FUN_180015b40(uVar9,0,"[%s@%d] Unload module id=%d, handle=%s","CModuleLoader::Unload");
        if (0xf < local_88) {
          operator_delete(local_a0[0]);
        }
      }
      if (plVar11[5] != 0) {
        if (piVar1[1] != -0x1ffffff0) {
          cVar7 = FUN_18001dbc0(2);
          if (cVar7 != '\0') {
            uVar9 = FUN_18001db50();
            local_e8 = 0x106;
            local_e0 = param_2;
            FUN_180015b40(uVar9,2,"[%s@%d] Call user implemented destroymodule for module[%d]",
                          "CModuleLoader::Unload");
          }
          dVar4 = (double)FUN_18008f940();
          (**(code **)(plVar11[5] + 0x18))(piVar1,*(undefined8 *)(plVar11[5] + 8));
          dVar3 = (double)FUN_18008f940();
          cVar7 = FUN_18001dbc0(2);
          if (cVar7 != '\0') {
            puVar10 = (undefined8 *)(plVar11[5] + 0x20);
            if (7 < *(ulonglong *)(plVar11[5] + 0x38)) {
              puVar10 = (undefined8 *)*puVar10;
            }
            local_d0 = (undefined8 *)FUN_1800dab80(local_80,puVar10);
            if (0xf < (ulonglong)local_d0[3]) {
              local_d0 = (undefined8 *)*local_d0;
            }
            uVar9 = FUN_18001db50();
            local_e8 = 0x125;
            local_e0 = param_2;
            local_d8 = (undefined8 *)(dVar3 - dVar4);
            FUN_180015b40(uVar9,2,"[%s@%d] Destroy module[%d] finish, destroy: %.3fms, name[%s]",
                          "CModuleLoader::Unload");
            if (0xf < local_68) {
              operator_delete(local_80[0]);
            }
          }
        }
        operator_delete(piVar1);
        FUN_18006fb40(param_1 + 8,local_a8,plVar11);
        FUN_1800b7ae0(param_1 + 0x18,local_c0);
        goto LAB_1800b6b87;
      }
      uVar12 = 0xe0000018;
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        uVar9 = FUN_18001db50();
        local_e8 = 0x131;
        FUN_180015b40(uVar9,4,"[%s@%d] Data error, user module info should not be null",
                      "CModuleLoader::Unload");
      }
    }
    if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
      plVar2 = (longlong *)plVar11[2];
      if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
        cVar7 = *(char *)(*plVar2 + 0x19);
        plVar11 = plVar2;
        plVar2 = (longlong *)*plVar2;
        while (cVar7 == '\0') {
          cVar7 = *(char *)(*plVar2 + 0x19);
          plVar11 = plVar2;
          plVar2 = (longlong *)*plVar2;
        }
      }
      else {
        cVar7 = *(char *)(plVar11[1] + 0x19);
        plVar6 = (longlong *)plVar11[1];
        plVar2 = plVar11;
        while ((plVar11 = plVar6, cVar7 == '\0' && (plVar2 == (longlong *)plVar11[2]))) {
          cVar7 = *(char *)(plVar11[1] + 0x19);
          plVar6 = (longlong *)plVar11[1];
          plVar2 = plVar11;
        }
      }
    }
    bVar13 = plVar11 == *(longlong **)(param_1 + 8);
  } while( true );
}

