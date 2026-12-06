
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800cead0(longlong param_1,undefined4 param_2,undefined4 param_3)

{
  int *piVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  double dVar6;
  double dVar7;
  longlong lVar8;
  BOOL BVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong *plVar12;
  LARGE_INTEGER local_res8;
  undefined4 local_res10 [2];
  LARGE_INTEGER local_res20;
  undefined8 in_stack_ffffffffffffff68;
  undefined4 uVar13;
  LARGE_INTEGER local_68;
  LARGE_INTEGER local_60;
  undefined8 local_58;
  undefined1 local_50 [40];
  
  local_res10[0] = param_2;
  BVar9 = QueryPerformanceFrequency(&local_res20);
  dVar7 = 0.0;
  if ((BVar9 != 0) && (BVar9 = QueryPerformanceCounter(&local_res8), dVar7 = 0.0, BVar9 != 0)) {
    dVar7 = ((double)local_res8.QuadPart / (double)local_res20.QuadPart) * DAT_18023a738;
  }
  lVar10 = FUN_1800cf7a0(param_1 + 0x98,local_res10);
  puVar3 = *(undefined8 **)(lVar10 + 0x10);
  for (puVar4 = (undefined8 *)*puVar3;
      uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20), puVar4 != puVar3;
      puVar4 = (undefined8 *)*puVar4) {
    plVar11 = puVar4 + 2;
    if (0xf < (ulonglong)puVar4[5]) {
      plVar11 = (longlong *)*plVar11;
    }
    FUN_1800cee00(param_1,plVar11,param_3);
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
  plVar11 = DAT_1802b2240;
  lVar8 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar8 == 0) {
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar12 = plVar11 + 1;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)*plVar12 == 0) {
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
    iVar2 = *(int *)(lVar8 + 0x40);
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar12 = plVar11 + 1;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)*plVar12 == 0) {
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
    if (iVar2 < 2) {
      BVar9 = QueryPerformanceFrequency(&local_60);
      dVar6 = 0.0;
      if ((BVar9 != 0) && (BVar9 = QueryPerformanceCounter(&local_68), dVar6 = 0.0, BVar9 != 0)) {
        dVar6 = ((double)local_68.QuadPart / (double)local_60.QuadPart) * DAT_18023a738;
      }
      uVar5 = *(undefined8 *)(lVar10 + 0x18);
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
      FUN_180015b40(&DAT_1802b2230,1,
                    "[%s@%d] Procedure %d write execute count %d, image size %d, use time %lf",
                    "CModuleRstCache::WriteSharedMemCount",CONCAT44(uVar13,0x62a),local_res10[0],
                    param_3,uVar5,dVar6 - dVar7);
    }
  }
  plVar11 = *(longlong **)(lVar10 + 0x10);
  plVar12 = (longlong *)*plVar11;
  *plVar11 = (longlong)plVar11;
  *(longlong *)(*(longlong *)(lVar10 + 0x10) + 8) = *(longlong *)(lVar10 + 0x10);
  *(undefined8 *)(lVar10 + 0x18) = 0;
  if (plVar12 != *(longlong **)(lVar10 + 0x10)) {
    do {
      plVar11 = (longlong *)*plVar12;
      if (0xf < (ulonglong)plVar12[5]) {
        operator_delete((void *)plVar12[2]);
      }
      plVar12[5] = 0xf;
      plVar12[4] = 0;
      *(undefined1 *)(plVar12 + 2) = 0;
      operator_delete(plVar12);
      plVar12 = plVar11;
    } while (plVar11 != (longlong *)*(longlong *)(lVar10 + 0x10));
  }
  local_58 = *(undefined8 *)(lVar10 + 0x10);
  *(undefined8 *)(lVar10 + 0x28) = *(undefined8 *)(lVar10 + 0x20);
  FUN_1800d0b40(lVar10 + 0x20,local_50,*(undefined8 *)(lVar10 + 0x20),0x10,&local_58);
  *(undefined8 *)(lVar10 + 0x38) = 7;
  *(undefined8 *)(lVar10 + 0x40) = 8;
  return;
}

