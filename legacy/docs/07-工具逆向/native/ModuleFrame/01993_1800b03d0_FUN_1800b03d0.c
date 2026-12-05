
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800b03d0(longlong *param_1)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  void *_Memory;
  longlong *plVar9;
  longlong *plVar10;
  longlong lVar11;
  int iVar12;
  undefined1 local_res20 [8];
  
  iVar12 = _Mtx_lock(param_1 + 4);
  if (iVar12 != 0) {
    std::_Throw_C_error(iVar12);
  }
  puVar3 = (undefined8 *)*param_1;
  puVar4 = (undefined8 *)*puVar3;
  while (puVar4 != puVar3) {
    puVar5 = (undefined8 *)puVar4[5];
    puVar6 = (undefined8 *)*puVar5;
    while (puVar6 != puVar5) {
      puVar7 = (undefined8 *)puVar6[5];
      for (puVar8 = (undefined8 *)*puVar7; puVar8 != puVar7; puVar8 = (undefined8 *)*puVar8) {
        if (puVar8[2] != 0) {
          _Memory = *(void **)(puVar8[2] + -8);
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
          plVar10 = DAT_1802b2240;
          lVar11 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar11 == 0) {
            if (plVar10 != (longlong *)0x0) {
              LOCK();
              plVar9 = plVar10 + 1;
              *(int *)plVar9 = (int)*plVar9 + -1;
              UNLOCK();
              if ((int)*plVar9 == 0) {
                (**(code **)*plVar10)(plVar10);
                LOCK();
                piVar1 = (int *)((longlong)plVar10 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar10 + 8))(plVar10);
                }
              }
            }
          }
          else {
            iVar12 = *(int *)(lVar11 + 0x40);
            if (plVar10 != (longlong *)0x0) {
              LOCK();
              plVar9 = plVar10 + 1;
              *(int *)plVar9 = (int)*plVar9 + -1;
              UNLOCK();
              if ((int)*plVar9 == 0) {
                (**(code **)*plVar10)(plVar10);
                LOCK();
                piVar1 = (int *)((longlong)plVar10 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar10 + 8))(plVar10);
                }
              }
            }
            if (iVar12 < 2) {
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
        }
      }
      if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
        puVar7 = (undefined8 *)puVar6[2];
        if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
          cVar2 = *(char *)((longlong)*puVar7 + 0x19);
          puVar6 = puVar7;
          puVar7 = (undefined8 *)*puVar7;
          while (cVar2 == '\0') {
            cVar2 = *(char *)((longlong)*puVar7 + 0x19);
            puVar6 = puVar7;
            puVar7 = (undefined8 *)*puVar7;
          }
        }
        else {
          cVar2 = *(char *)((longlong)puVar6[1] + 0x19);
          puVar8 = (undefined8 *)puVar6[1];
          puVar7 = puVar6;
          while ((puVar6 = puVar8, cVar2 == '\0' && (puVar7 == (undefined8 *)puVar6[2]))) {
            cVar2 = *(char *)((longlong)puVar6[1] + 0x19);
            puVar8 = (undefined8 *)puVar6[1];
            puVar7 = puVar6;
          }
        }
      }
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar5 = (undefined8 *)puVar4[2];
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        cVar2 = *(char *)((longlong)*puVar5 + 0x19);
        puVar4 = puVar5;
        puVar5 = (undefined8 *)*puVar5;
        while (cVar2 == '\0') {
          cVar2 = *(char *)((longlong)*puVar5 + 0x19);
          puVar4 = puVar5;
          puVar5 = (undefined8 *)*puVar5;
        }
      }
      else {
        cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar6 = (undefined8 *)puVar4[1];
        puVar5 = puVar4;
        while ((puVar4 = puVar6, cVar2 == '\0' && (puVar5 == (undefined8 *)puVar4[2]))) {
          cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar6 = (undefined8 *)puVar4[1];
          puVar5 = puVar4;
        }
      }
    }
  }
  cVar2 = *(char *)((longlong)*(longlong **)(*param_1 + 8) + 0x19);
  plVar10 = *(longlong **)(*param_1 + 8);
  while (cVar2 == '\0') {
    FUN_1800b13b0(param_1,plVar10[2]);
    plVar9 = (longlong *)*plVar10;
    FUN_1800b34c0(plVar10 + 5,local_res20,*(undefined8 *)plVar10[5],(undefined8 *)plVar10[5]);
    operator_delete((void *)plVar10[5]);
    operator_delete(plVar10);
    plVar10 = plVar9;
    cVar2 = *(char *)((longlong)plVar9 + 0x19);
  }
  *(longlong *)(*param_1 + 8) = *param_1;
  *(longlong *)*param_1 = *param_1;
  *(longlong *)(*param_1 + 0x10) = *param_1;
  param_1[1] = 0;
  cVar2 = *(char *)((longlong)*(longlong **)(param_1[2] + 8) + 0x19);
  plVar10 = *(longlong **)(param_1[2] + 8);
  while (cVar2 == '\0') {
    FUN_18003c700(param_1 + 2,plVar10[2]);
    plVar9 = (longlong *)*plVar10;
    operator_delete(plVar10);
    plVar10 = plVar9;
    cVar2 = *(char *)((longlong)plVar9 + 0x19);
  }
  *(longlong *)(param_1[2] + 8) = param_1[2];
  *(longlong *)param_1[2] = param_1[2];
  *(longlong *)(param_1[2] + 0x10) = param_1[2];
  param_1[3] = 0;
  iVar12 = _Mtx_unlock(param_1 + 4);
  if (iVar12 != 0) {
    std::_Throw_C_error(iVar12);
  }
  return;
}

