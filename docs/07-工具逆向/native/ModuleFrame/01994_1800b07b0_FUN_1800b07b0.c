
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800b07b0(longlong *param_1)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  bool bVar6;
  longlong lVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  int iVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong *plVar14;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined8 *local_90;
  longlong *local_88;
  longlong *local_80;
  longlong *local_78;
  undefined8 local_70;
  longlong local_68 [2];
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_70 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  local_88 = param_1;
  iVar10 = FUN_1800da550(param_1[5],20000);
  if (iVar10 != 0) {
    plVar12 = param_1 + 4;
    local_80 = plVar12;
    do {
      iVar10 = _Mtx_lock(plVar12);
      if (iVar10 != 0) {
        std::_Throw_C_error(iVar10);
      }
      plVar13 = (longlong *)*param_1;
      plVar14 = (longlong *)*plVar13;
      local_78 = plVar13;
      if (plVar14 != plVar13) {
        do {
          plVar5 = local_88;
          puVar3 = (undefined8 *)plVar14[5];
          puVar4 = (undefined8 *)*puVar3;
          param_1 = local_88;
          plVar12 = local_80;
          while (local_88 = param_1, local_80 = plVar12, puVar4 != puVar3) {
            plVar12 = *(longlong **)puVar4[5];
            if (plVar12 != (longlong *)puVar4[5]) {
              do {
                if (((char)plVar12[4] == '\0') &&
                   (_ftime64_s(local_68), 0x1e < (ulonglong)(local_68[0] - plVar12[5]))) {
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
                  plVar13 = DAT_1802b2240;
                  lVar7 = DAT_1802b2238;
                  if (DAT_1802b2240 != (longlong *)0x0) {
                    LOCK();
                    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                    UNLOCK();
                  }
                  if (lVar7 == 0) {
                    if (plVar13 != (longlong *)0x0) {
                      LOCK();
                      plVar9 = plVar13 + 1;
                      *(int *)plVar9 = (int)*plVar9 + -1;
                      UNLOCK();
                      if ((int)*plVar9 == 0) {
                        (**(code **)*plVar13)(plVar13);
                        LOCK();
                        piVar1 = (int *)((longlong)plVar13 + 0xc);
                        *piVar1 = *piVar1 + -1;
                        UNLOCK();
                        if (*piVar1 == 0) {
                          (**(code **)(*plVar13 + 8))(plVar13);
                        }
                      }
                    }
                    bVar6 = false;
                  }
                  else {
                    bVar6 = *(int *)(lVar7 + 0x40) < 1;
                    if (plVar13 != (longlong *)0x0) {
                      LOCK();
                      plVar9 = plVar13 + 1;
                      *(int *)plVar9 = (int)*plVar9 + -1;
                      UNLOCK();
                      if ((int)*plVar9 == 0) {
                        (**(code **)*plVar13)(plVar13);
                        LOCK();
                        piVar1 = (int *)((longlong)plVar13 + 0xc);
                        *piVar1 = *piVar1 + -1;
                        UNLOCK();
                        if (*piVar1 == 0) {
                          (**(code **)(*plVar13 + 8))(plVar13);
                        }
                      }
                    }
                  }
                  if (bVar6) {
                    puVar11 = (undefined8 *)FUN_18008f870(local_58,plVar12[2]);
                    if (0xf < (ulonglong)puVar11[3]) {
                      puVar11 = (undefined8 *)*puVar11;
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
                    local_98 = 0x10b;
                    local_90 = puVar11;
                    FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] Free system memory addr=%s",
                                  "CMemoryPoolForProcess::DoFreeUnbusyMemoryWork");
                    if (0xf < local_40) {
                      operator_delete(local_58[0]);
                    }
                  }
                  puVar11 = *(undefined8 **)(plVar12[2] + -8);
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
                  plVar13 = DAT_1802b2240;
                  lVar7 = DAT_1802b2238;
                  if (DAT_1802b2240 != (longlong *)0x0) {
                    LOCK();
                    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                    UNLOCK();
                  }
                  if (lVar7 == 0) {
                    if (plVar13 != (longlong *)0x0) {
                      LOCK();
                      plVar9 = plVar13 + 1;
                      *(int *)plVar9 = (int)*plVar9 + -1;
                      UNLOCK();
                      if ((int)*plVar9 == 0) {
                        (**(code **)*plVar13)(plVar13);
                        LOCK();
                        piVar1 = (int *)((longlong)plVar13 + 0xc);
                        *piVar1 = *piVar1 + -1;
                        UNLOCK();
                        if (*piVar1 == 0) {
                          (**(code **)(*plVar13 + 8))(plVar13);
                        }
                      }
                    }
                  }
                  else {
                    iVar10 = *(int *)(lVar7 + 0x40);
                    if (plVar13 != (longlong *)0x0) {
                      LOCK();
                      plVar9 = plVar13 + 1;
                      *(int *)plVar9 = (int)*plVar9 + -1;
                      UNLOCK();
                      if ((int)*plVar9 == 0) {
                        (**(code **)*plVar13)(plVar13);
                        LOCK();
                        piVar1 = (int *)((longlong)plVar13 + 0xc);
                        *piVar1 = *piVar1 + -1;
                        UNLOCK();
                        if (*piVar1 == 0) {
                          (**(code **)(*plVar13 + 8))(plVar13);
                        }
                      }
                    }
                    if (iVar10 < 2) {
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
                      local_98 = 0x29;
                      local_90 = puVar11;
                      FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Free addr 0x%llx","AlgCommon_MemFree")
                      ;
                    }
                  }
                  free(puVar11);
                  FUN_1800b1190(plVar5 + 2,plVar12 + 2);
                  plVar13 = (longlong *)*plVar12;
                  *(longlong **)plVar12[1] = plVar13;
                  *(longlong *)(*plVar12 + 8) = plVar12[1];
                  puVar4[6] = puVar4[6] + -1;
                  operator_delete(plVar12);
                }
                else {
                  plVar13 = (longlong *)*plVar12;
                }
                plVar12 = plVar13;
              } while (plVar13 != (longlong *)puVar4[5]);
            }
            plVar13 = local_78;
            param_1 = local_88;
            plVar12 = local_80;
            if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
              puVar11 = (undefined8 *)puVar4[2];
              if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
                cVar2 = *(char *)((longlong)*puVar11 + 0x19);
                puVar4 = puVar11;
                puVar11 = (undefined8 *)*puVar11;
                while (cVar2 == '\0') {
                  cVar2 = *(char *)((longlong)*puVar11 + 0x19);
                  puVar4 = puVar11;
                  puVar11 = (undefined8 *)*puVar11;
                }
              }
              else {
                cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
                puVar8 = (undefined8 *)puVar4[1];
                puVar11 = puVar4;
                while ((puVar4 = puVar8, cVar2 == '\0' && (puVar11 == (undefined8 *)puVar4[2]))) {
                  cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
                  puVar8 = (undefined8 *)puVar4[1];
                  puVar11 = puVar4;
                }
              }
            }
          }
          if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
            plVar5 = (longlong *)plVar14[2];
            if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
              cVar2 = *(char *)(*plVar5 + 0x19);
              plVar14 = plVar5;
              plVar5 = (longlong *)*plVar5;
              while (cVar2 == '\0') {
                cVar2 = *(char *)(*plVar5 + 0x19);
                plVar14 = plVar5;
                plVar5 = (longlong *)*plVar5;
              }
            }
            else {
              cVar2 = *(char *)(plVar14[1] + 0x19);
              plVar9 = (longlong *)plVar14[1];
              plVar5 = plVar14;
              while ((plVar14 = plVar9, cVar2 == '\0' && (plVar5 == (longlong *)plVar14[2]))) {
                cVar2 = *(char *)(plVar14[1] + 0x19);
                plVar9 = (longlong *)plVar14[1];
                plVar5 = plVar14;
              }
            }
          }
        } while (plVar14 != plVar13);
      }
      iVar10 = _Mtx_unlock(plVar12);
      if (iVar10 != 0) {
        std::_Throw_C_error(iVar10);
      }
      iVar10 = FUN_1800da550(param_1[5],20000);
    } while (iVar10 != 0);
  }
  return;
}

