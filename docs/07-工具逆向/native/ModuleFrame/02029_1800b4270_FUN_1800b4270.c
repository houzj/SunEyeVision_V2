
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800b4270(longlong *param_1)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  void *_Memory;
  longlong *plVar9;
  longlong *plVar10;
  longlong lVar11;
  
  puVar5 = (undefined8 *)*param_1;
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
        plVar2 = DAT_1802b2240;
        lVar11 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar11 == 0) {
          if (plVar2 != (longlong *)0x0) {
            LOCK();
            plVar10 = plVar2 + 1;
            *(int *)plVar10 = (int)*plVar10 + -1;
            UNLOCK();
            if ((int)*plVar10 == 0) {
              (**(code **)*plVar2)(plVar2);
              LOCK();
              piVar1 = (int *)((longlong)plVar2 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar2 + 8))(plVar2);
              }
            }
          }
        }
        else {
          iVar4 = *(int *)(lVar11 + 0x40);
          if (plVar2 != (longlong *)0x0) {
            LOCK();
            plVar10 = plVar2 + 1;
            *(int *)plVar10 = (int)*plVar10 + -1;
            UNLOCK();
            if ((int)*plVar10 == 0) {
              (**(code **)*plVar2)(plVar2);
              LOCK();
              piVar1 = (int *)((longlong)plVar2 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar2 + 8))(plVar2);
              }
            }
          }
          if (iVar4 < 2) {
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
        cVar3 = *(char *)((longlong)*puVar7 + 0x19);
        puVar6 = puVar7;
        puVar7 = (undefined8 *)*puVar7;
        while (cVar3 == '\0') {
          cVar3 = *(char *)((longlong)*puVar7 + 0x19);
          puVar6 = puVar7;
          puVar7 = (undefined8 *)*puVar7;
        }
      }
      else {
        cVar3 = *(char *)((longlong)puVar6[1] + 0x19);
        puVar8 = (undefined8 *)puVar6[1];
        puVar7 = puVar6;
        while ((puVar6 = puVar8, cVar3 == '\0' && (puVar7 == (undefined8 *)puVar6[2]))) {
          cVar3 = *(char *)((longlong)puVar6[1] + 0x19);
          puVar8 = (undefined8 *)puVar6[1];
          puVar7 = puVar6;
        }
      }
    }
  }
  FUN_1800b3990(param_1,*(undefined8 *)(*param_1 + 8));
  *(longlong *)(*param_1 + 8) = *param_1;
  plVar2 = param_1 + 4;
  *(longlong *)*param_1 = *param_1;
  *(longlong *)(*param_1 + 0x10) = *param_1;
  param_1[1] = 0;
  cVar3 = *(char *)((longlong)*(longlong **)(*plVar2 + 8) + 0x19);
  plVar10 = *(longlong **)(*plVar2 + 8);
  while (cVar3 == '\0') {
    FUN_18003c700(plVar2,plVar10[2]);
    plVar9 = (longlong *)*plVar10;
    operator_delete(plVar10);
    plVar10 = plVar9;
    cVar3 = *(char *)((longlong)plVar9 + 0x19);
  }
  *(longlong *)(*plVar2 + 8) = *plVar2;
  *(longlong *)*plVar2 = *plVar2;
  *(longlong *)(*plVar2 + 0x10) = *plVar2;
  param_1[5] = 0;
  return;
}

