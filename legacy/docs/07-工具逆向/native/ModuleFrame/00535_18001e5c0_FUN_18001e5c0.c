
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18001e5c0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  int *piVar7;
  longlong *plVar8;
  longlong lVar9;
  int iVar10;
  undefined1 auStack_168 [32];
  undefined4 local_148;
  undefined4 local_140;
  longlong *local_138;
  uint local_130;
  longlong local_128;
  undefined8 local_120;
  undefined1 local_118;
  undefined7 uStack_117;
  undefined8 local_108;
  ulonglong local_100;
  undefined1 local_f8;
  undefined7 uStack_f7;
  undefined8 local_e8;
  ulonglong local_e0;
  undefined1 local_d8;
  undefined7 uStack_d7;
  undefined8 local_c8;
  ulonglong local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  void *local_58;
  ulonglong local_40;
  ulonglong local_38;
  
  local_120 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  cVar3 = FUN_18001dbc0(1);
  if (cVar3 != '\0') {
    local_138 = (longlong *)FUN_18008f870(local_78,*(undefined4 *)(param_1 + 0x58));
    if (0xf < (ulonglong)local_138[3]) {
      local_138 = (longlong *)*local_138;
    }
    uVar5 = FUN_18001db50();
    local_130 = *(uint *)(param_1 + 0x24);
    local_140 = *(undefined4 *)(param_1 + 0x2c);
    local_148 = 0xdd;
    FUN_180015b40(uVar5,1,"[%s@%d] [Module %d] execute type flag: %s, dependent number: %d",
                  "CAbstractModuleNode::CanExecute");
    if (0xf < local_60) {
      operator_delete(local_78[0]);
    }
  }
  local_100 = 0xf;
  local_108 = 0;
  local_118 = 0;
  FUN_180006300(&local_118,&DAT_18021cf35,0);
  iVar10 = 0;
  lVar9 = param_1 + 0x40;
  local_128 = lVar9;
  iVar4 = _Mtx_lock(lVar9);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  piVar7 = *(int **)(param_1 + 0x60);
  iVar4 = 0;
  if (piVar7 != *(int **)(param_1 + 0x68)) {
    do {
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
      plVar8 = DAT_1802b2240;
      lVar9 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar9 == 0) {
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
            }
          }
        }
        iVar10 = 6;
      }
      else {
        iVar10 = *(int *)(lVar9 + 0x40);
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
            }
          }
        }
      }
      if (iVar10 < 2) {
        uVar5 = FUN_18001ebb0();
        uVar6 = FUN_18008f870(&local_d8,*piVar7);
        uVar6 = FUN_18001f730(&local_98,uVar6,&DAT_18021d244);
        uVar5 = FUN_18001f4b0(&local_f8,uVar6,uVar5);
        uVar5 = FUN_18001f730(&local_b8,uVar5,&DAT_18021d240);
        FUN_18001f7a0(&local_118,uVar5,0,0xffffffffffffffff);
        if (0xf < local_a0) {
          operator_delete((void *)CONCAT71(uStack_b7,local_b8));
        }
        local_a0 = 0xf;
        local_a8 = 0;
        local_b8 = 0;
        if (0xf < local_e0) {
          operator_delete((void *)CONCAT71(uStack_f7,local_f8));
        }
        local_e0 = 0xf;
        local_e8 = 0;
        local_f8 = 0;
        if (0xf < local_80) {
          operator_delete((void *)CONCAT71(uStack_97,local_98));
        }
        local_80 = 0xf;
        local_88 = 0;
        local_98 = 0;
        if (0xf < local_c0) {
          operator_delete((void *)CONCAT71(uStack_d7,local_d8));
        }
        local_c0 = 0xf;
        local_c8 = 0;
        local_d8 = 0;
        if (0xf < local_40) {
          operator_delete(local_58);
        }
      }
      iVar10 = iVar4;
      if (*piVar7 == 4) {
        iVar10 = iVar4 + 1;
      }
      piVar7 = piVar7 + 1;
      lVar9 = local_128;
      iVar4 = iVar10;
    } while (piVar7 != *(int **)(param_1 + 0x68));
  }
  iVar4 = _Mtx_unlock(lVar9);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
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
  plVar8 = DAT_1802b2240;
  lVar9 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar9 == 0) {
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar8 + 1;
      lVar9 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar9 == 1) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar7 = (int *)((longlong)plVar8 + 0xc);
        *piVar7 = *piVar7 + -1;
        UNLOCK();
        if (*piVar7 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
  }
  else {
    iVar4 = *(int *)(lVar9 + 0x40);
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar8 + 1;
      lVar9 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar9 == 1) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar7 = (int *)((longlong)plVar8 + 0xc);
        *piVar7 = *piVar7 + -1;
        UNLOCK();
        if (*piVar7 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
    if (iVar4 < 2) {
      plVar8 = (longlong *)&local_118;
      if (0xf < local_100) {
        plVar8 = (longlong *)CONCAT71(uStack_117,local_118);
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
      local_130 = (uint)*(byte *)(param_1 + 0x81);
      local_140 = *(undefined4 *)(param_1 + 0x2c);
      local_148 = 0xf4;
      local_138 = plVar8;
      FUN_180015b40(&DAT_1802b2230,1,
                    "[%s@%d] [Module %d] execute type flag array: %s branch ignore=%d",
                    "CAbstractModuleNode::CanExecute");
    }
  }
  if (((DAT_1802a66bc < 6) && (*(char *)(param_1 + 0x81) != '\0')) ||
     ((0 < *(int *)(param_1 + 0x24) && (*(int *)(param_1 + 0x24) <= iVar10)))) {
    uVar5 = 0;
  }
  else {
    uVar5 = 1;
  }
  if (0xf < local_100) {
    operator_delete((void *)CONCAT71(uStack_117,local_118));
  }
  return uVar5;
}

