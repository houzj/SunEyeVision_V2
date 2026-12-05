
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8
FUN_1800b3ab0(longlong param_1,undefined4 param_2,ulonglong param_3,undefined4 param_4,
             ulonglong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  void *_Memory;
  undefined8 *puVar4;
  code *pcVar5;
  bool bVar6;
  int iVar7;
  longlong *plVar8;
  longlong lVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 uVar15;
  undefined4 extraout_XMM0_Da;
  undefined4 local_res20 [2];
  undefined8 *local_90;
  longlong local_88;
  undefined8 local_80;
  ulonglong local_78;
  ulonglong local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  
  local_80 = 0xfffffffffffffffe;
  local_88 = param_1 + 0x18;
  local_res20[0] = param_4;
  iVar7 = _Mtx_lock();
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  bVar6 = false;
  plVar8 = (longlong *)FUN_1800b1320(param_1,local_res20);
  uVar15 = 0;
  plVar3 = (longlong *)*plVar8;
  plVar11 = (longlong *)*plVar3;
  if (plVar11 == plVar3) {
LAB_1800b3b5a:
    if ((ulonglong)(longlong)*(int *)(param_1 + 0x10) <= (ulonglong)plVar8[1]) {
      for (plVar3 = *(longlong **)*plVar8; plVar3 != (longlong *)*plVar8;
          plVar3 = (longlong *)*plVar3) {
        if ((char)plVar3[4] == '\0') {
          _Memory = *(void **)(plVar3[2] + -8);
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
          lVar10 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar10 == 0) {
            if (plVar11 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar11 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar11)(plVar11);
                LOCK();
                piVar2 = (int *)((longlong)plVar11 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar11 + 8))(plVar11);
                }
              }
            }
          }
          else {
            iVar7 = *(int *)(lVar10 + 0x40);
            if (plVar11 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar11 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar11)(plVar11);
                LOCK();
                piVar2 = (int *)((longlong)plVar11 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar11 + 8))(plVar11);
                }
              }
            }
            if (iVar7 < 2) {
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
              FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Free addr 0x%llx","AlgCommon_MemFree",0x29,
                            _Memory);
            }
          }
          free(_Memory);
          *(longlong *)plVar3[1] = *plVar3;
          *(longlong *)(*plVar3 + 8) = plVar3[1];
          plVar8[1] = plVar8[1] + -1;
          operator_delete(plVar3);
          break;
        }
      }
    }
    if ((ulonglong)(longlong)*(int *)(param_1 + 0x10) <= (ulonglong)plVar8[1]) {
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
      plVar3 = DAT_1802b2240;
      lVar10 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar10 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar11 = plVar3 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
      }
      else {
        iVar7 = *(int *)(lVar10 + 0x40);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar11 = plVar3 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
        if (iVar7 < 5) {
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
          FUN_180015b40(&DAT_1802b2230,4,
                        "[%s@%d] Memory block list size exceeded limit, current limit size is %d",
                        "CMemoryPoolForThread::AllocateMemory",0x3d,*(undefined4 *)(param_1 + 0x10))
          ;
        }
      }
      FUN_1800b4540(param_1);
      uVar15 = 0xe000001a;
      goto LAB_1800b412d;
    }
    local_70 = 0;
    local_68 = 0;
    local_60 = 0;
    local_58 = 0;
    local_78 = FUN_1800af690(param_3,local_res20[0]);
    if (local_78 == 0) {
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
      plVar3 = DAT_1802b2240;
      lVar10 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar10 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar11 = plVar3 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
      }
      else {
        iVar7 = *(int *)(lVar10 + 0x40);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar11 = plVar3 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
        if (iVar7 < 5) {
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
          FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Allocate memory failed",
                        "CMemoryPoolForThread::AllocateMemory",0x48);
        }
      }
      uVar15 = 0xe0000003;
      goto LAB_1800b412d;
    }
    *param_5 = local_78;
    local_68 = CONCAT71(local_68._1_7_,1);
    lVar10 = *plVar8;
    local_70 = param_3;
    lVar9 = FUN_1800b2710(extraout_XMM0_Da,lVar10,*(undefined8 *)(lVar10 + 8),&local_78);
    if (plVar8[1] == 0x492492492492491) {
      std::_Xlength_error("list<T> too long");
      pcVar5 = (code *)swi(3);
      uVar15 = (*pcVar5)();
      return uVar15;
    }
    plVar8[1] = plVar8[1] + 1;
    *(longlong *)(lVar10 + 8) = lVar9;
    **(longlong **)(lVar9 + 8) = lVar9;
    FUN_1800b1970(plVar8);
  }
  else {
    do {
      if (((char)plVar11[4] == '\0') && (param_3 <= (ulonglong)plVar11[3])) {
        *param_5 = plVar11[2];
        *(undefined1 *)(plVar11 + 4) = 1;
        bVar6 = true;
      }
      plVar11 = (longlong *)*plVar11;
    } while (plVar11 != plVar3);
    if (!bVar6) goto LAB_1800b3b5a;
  }
  puVar4 = *(undefined8 **)(param_1 + 0x20);
  puVar14 = puVar4;
  if (*(char *)((longlong)puVar4[1] + 0x19) == '\0') {
    puVar12 = (undefined8 *)puVar4[1];
    do {
      if ((ulonglong)puVar12[4] < *param_5) {
        puVar13 = (undefined8 *)puVar12[2];
      }
      else {
        puVar13 = (undefined8 *)*puVar12;
        puVar14 = puVar12;
      }
      puVar12 = puVar13;
    } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
  }
  if ((puVar14 == puVar4) || (*param_5 < (ulonglong)puVar14[4])) {
    lVar10 = FUN_1800b21b0(param_1 + 0x20);
    FUN_1800b21f0(param_1 + 0x20,&local_90,puVar14,lVar10 + 0x20,lVar10);
    puVar14 = local_90;
  }
  *(undefined4 *)(puVar14 + 5) = param_2;
LAB_1800b412d:
  iVar7 = _Mtx_unlock(local_88);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return uVar15;
}

