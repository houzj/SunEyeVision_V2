
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f2b50(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  bool bVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined8 *puVar10;
  undefined1 auStack_298 [32];
  longlong *plStack_278;
  undefined8 uStack_270;
  undefined8 *puStack_268;
  undefined8 uStack_260;
  undefined8 uStack_258;
  char acStack_248 [512];
  ulonglong uStack_48;
  longlong lVar9;
  
  uStack_258 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_298;
  if (*(longlong *)(param_2 + 8) != 0) {
    lVar8 = 0;
    uStack_260 = 0;
    puStack_268 = (undefined8 *)FUN_18058c5d0(param_1,0,0);
    FUN_1805d6880(param_1,param_2,&puStack_268);
    acStack_248[0] = '\0';
    func_0x000180746610(acStack_248 + 1,0,0x1ff);
    _snprintf(acStack_248,0x1ff,&UNK_1807db430,1);
    if (acStack_248[0] != '\0') {
      lVar9 = -1;
      do {
        lVar8 = lVar9 + 1;
        lVar5 = lVar9 + 1;
        lVar9 = lVar8;
      } while (acStack_248[lVar5] != '\0');
    }
    FUN_180577de0(param_3,acStack_248,lVar8);
    puVar10 = puStack_268;
    bVar4 = false;
    for (puVar7 = (undefined8 *)*puStack_268; puVar7 != puVar10; puVar7 = (undefined8 *)*puVar7) {
      plStack_278 = (longlong *)0x0;
      uStack_270 = 0;
      plStack_278 = (longlong *)FUN_1805a1950(&plStack_278,0,0);
      (**(code **)(*(longlong *)puVar7[2] + 0xa8))();
      plVar6 = (longlong *)*plStack_278;
      if (plVar6 != plStack_278) {
        do {
          if (bVar4) {
            FUN_180581e20(param_3,&UNK_1807cc60c);
          }
          else {
            bVar4 = true;
          }
          FUN_180581d00(param_3,plVar6 + 2,0,0xffffffffffffffff);
          plVar6 = (longlong *)*plVar6;
        } while (plVar6 != plStack_278);
      }
      plVar6 = (longlong *)*plStack_278;
      *plStack_278 = (longlong)plStack_278;
      plStack_278[1] = (longlong)plStack_278;
      uStack_270 = 0;
      if (plVar6 != plStack_278) {
        do {
          plVar2 = (longlong *)*plVar6;
          if (0xf < (ulonglong)plVar6[5]) {
            __3_YAXPEAX_Z(plVar6[2]);
          }
          plVar6[5] = 0xf;
          plVar6[4] = 0;
          *(undefined1 *)(plVar6 + 2) = 0;
          __3_YAXPEAX_Z(plVar6);
          plVar6 = plVar2;
        } while (plVar2 != plStack_278);
      }
      __3_YAXPEAX_Z();
    }
    puVar7 = (undefined8 *)*puVar10;
    *puVar10 = puVar10;
    puVar10[1] = puVar10;
    if (puVar7 != puVar10) {
      do {
        puVar3 = (undefined8 *)*puVar7;
        plVar6 = (longlong *)puVar7[3];
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar6 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar10 = puStack_268;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar1 = (int *)((longlong)plVar6 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            puVar10 = puStack_268;
            if (*piVar1 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
              puVar10 = puStack_268;
            }
          }
        }
        __3_YAXPEAX_Z(puVar7);
        puVar7 = puVar3;
      } while (puVar3 != puVar10);
    }
    __3_YAXPEAX_Z(puVar10);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_298);
  return;
}

