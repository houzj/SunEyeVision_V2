
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f16f0(undefined8 param_1,int param_2,int param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  bool bVar4;
  longlong lVar5;
  char cVar6;
  longlong *plVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong lVar11;
  undefined1 auStack_2b8 [32];
  undefined4 uStack_298;
  int iStack_290;
  longlong *plStack_288;
  undefined8 uStack_280;
  longlong *plStack_278;
  longlong lStack_270;
  undefined8 uStack_268;
  char acStack_258 [512];
  ulonglong uStack_58;
  longlong lVar12;
  
  uStack_268 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_2b8;
  lVar11 = 0;
  lStack_270 = 0;
  plVar7 = (longlong *)FUN_18058c5d0(param_1,0,0);
  plStack_278 = plVar7;
  if (param_2 == 1) {
    FUN_1805f0da0(param_1,param_3,&plStack_278);
  }
  else {
    if (param_2 != 0x14) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18057a310();
        uStack_298 = 0x2211;
        iStack_290 = param_2;
        FUN_18057a4b0(uVar8,4,&UNK_1807db350,&UNK_1807db438);
      }
      goto code_r0x0001805f196e;
    }
    FUN_1805f0ef0(param_1,param_3,&plStack_278);
  }
  acStack_258[0] = '\0';
  func_0x000180746610(acStack_258 + 1,0,0x1ff);
  _snprintf(acStack_258,0x1ff,&UNK_1807db430,1);
  if (acStack_258[0] != '\0') {
    lVar12 = -1;
    do {
      lVar11 = lVar12 + 1;
      lVar5 = lVar12 + 1;
      lVar12 = lVar11;
    } while (acStack_258[lVar5] != '\0');
  }
  FUN_180577de0(param_4,acStack_258,lVar11);
  plVar7 = plStack_278;
  if (lStack_270 == 0) {
    cVar6 = FUN_18057a5b0(2);
    plVar7 = plStack_278;
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_298 = 0x221d;
      iStack_290 = param_3;
      FUN_18057a4b0(uVar8,2,&UNK_1807db410,&UNK_1807db438);
      plVar7 = plStack_278;
    }
  }
  else {
    bVar4 = false;
    for (plVar10 = (longlong *)*plStack_278; plVar10 != plVar7; plVar10 = (longlong *)*plVar10) {
      plStack_288 = (longlong *)0x0;
      uStack_280 = 0;
      plStack_288 = (longlong *)FUN_1805a1950(&plStack_288,0,0);
      (**(code **)(*(longlong *)plVar10[2] + 0xa8))();
      plVar9 = (longlong *)*plStack_288;
      if (plVar9 != plStack_288) {
        do {
          if (bVar4) {
            FUN_180581e20(param_4,&UNK_1807cc60c);
          }
          else {
            bVar4 = true;
          }
          FUN_180581d00(param_4,plVar9 + 2,0,0xffffffffffffffff);
          plVar9 = (longlong *)*plVar9;
        } while (plVar9 != plStack_288);
      }
      plVar9 = (longlong *)*plStack_288;
      *plStack_288 = (longlong)plStack_288;
      plStack_288[1] = (longlong)plStack_288;
      uStack_280 = 0;
      if (plVar9 != plStack_288) {
        do {
          plVar3 = (longlong *)*plVar9;
          if (0xf < (ulonglong)plVar9[5]) {
            __3_YAXPEAX_Z(plVar9[2]);
          }
          plVar9[5] = 0xf;
          plVar9[4] = 0;
          *(undefined1 *)(plVar9 + 2) = 0;
          __3_YAXPEAX_Z(plVar9);
          plVar9 = plVar3;
        } while (plVar3 != plStack_288);
      }
      __3_YAXPEAX_Z();
    }
  }
code_r0x0001805f196e:
  plVar10 = (longlong *)*plVar7;
  *plVar7 = (longlong)plVar7;
  plVar7[1] = (longlong)plVar7;
  if (plVar10 != plVar7) {
    do {
      plVar9 = (longlong *)*plVar10;
      plVar3 = (longlong *)plVar10[3];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar7 = plStack_278;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar7 = plStack_278;
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            plVar7 = plStack_278;
          }
        }
      }
      __3_YAXPEAX_Z(plVar10);
      plVar10 = plVar9;
    } while (plVar9 != plVar7);
  }
  __3_YAXPEAX_Z(plVar7);
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_2b8);
  return;
}

