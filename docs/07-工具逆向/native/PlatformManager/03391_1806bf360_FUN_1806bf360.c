
void FUN_1806bf360(longlong *param_1,longlong *param_2,longlong *param_3,ulonglong param_4,
                  longlong *param_5)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  undefined1 uVar4;
  longlong lVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong *plVar8;
  longlong lVar9;
  undefined1 auStackX_8 [8];
  longlong *plStackX_10;
  longlong *plStackX_18;
  longlong lStackX_20;
  
  lVar1 = *param_1;
  plStackX_10 = param_2;
  if (param_4 != 0) {
    lVar9 = param_1[1];
    plStackX_18 = param_3;
    if ((ulonglong)(param_1[2] - lVar9 >> 3) < param_4) {
      lVar9 = lVar9 - lVar1 >> 3;
      if (0x1fffffffffffffffU - lVar9 < param_4) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      uVar7 = lVar9 + param_4;
      uVar6 = param_1[2] - lVar1 >> 3;
      if (0x1fffffffffffffff - (uVar6 >> 1) < uVar6) {
        uVar6 = 0;
      }
      else {
        uVar6 = uVar6 + (uVar6 >> 1);
      }
      if (uVar6 < uVar7) {
        uVar6 = uVar7;
      }
      lStackX_20 = 0;
      if ((uVar6 != 0) &&
         ((0x1fffffffffffffff < uVar6 ||
          (lStackX_20 = func_0x000180745d1e(uVar6 * 8), lStackX_20 == 0)))) {
        __Xbad_alloc_std__YAXXZ();
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      lVar5 = lStackX_20;
      lVar9 = (longlong)plStackX_18 - *param_1 >> 3;
      FUN_1806ba940(lStackX_20 + lVar9 * 8,param_4,param_5,auStackX_8,0,plStackX_18._0_1_);
      FUN_1806ba9a0(*param_1,plStackX_18,lVar5,auStackX_8,0,plStackX_18._0_1_);
      FUN_1806ba9a0(plStackX_18,param_1[1],lVar5 + (lVar9 + param_4) * 8,auStackX_8,0,
                    plStackX_18._0_1_);
      lVar9 = *param_1;
      lVar2 = param_1[1];
      if (lVar9 != 0) {
        func_0x000180745cac();
      }
      param_1[2] = lVar5 + uVar6 * 8;
      param_1[1] = lVar5 + (param_4 + (lVar2 - lVar9 >> 3)) * 8;
      *param_1 = lVar5;
    }
    else {
      uVar7 = 0;
      lVar2 = *param_5;
      plStackX_18._0_1_ = SUB81(param_3,0);
      if ((ulonglong)(lVar9 - (longlong)param_3 >> 3) < param_4) {
        lVar5 = param_4 * 8;
        uVar4 = plStackX_18._0_1_;
        lStackX_20 = lVar2;
        FUN_1806ba9a0(param_3,lVar9,param_3 + param_4,auStackX_8,0,uVar4,lVar5,0xfffffffffffffffe);
        FUN_1806ba940(param_1[1],param_4 - (param_1[1] - (longlong)plStackX_18 >> 3),&lStackX_20,
                      auStackX_8,0,plStackX_18._0_1_);
        param_1[1] = param_1[1] + lVar5;
        uVar6 = (ulonglong)((param_1[1] - lVar5) + (7 - (longlong)plStackX_18)) >> 3;
        if ((longlong *)(param_1[1] - lVar5) < plStackX_18) {
          uVar6 = uVar7;
        }
        if (uVar6 != 0) {
          do {
            *plStackX_18 = lVar2;
            plStackX_18 = plStackX_18 + 1;
            uVar7 = uVar7 + 1;
          } while (uVar7 != uVar6);
        }
      }
      else {
        plVar8 = (longlong *)(lVar9 + param_4 * -8);
        uVar4 = plStackX_18._0_1_;
        lVar5 = FUN_1806ba9a0(plVar8,lVar9,lVar9,auStackX_8,0,uVar4);
        param_1[1] = lVar5;
        if (plStackX_18 != plVar8) {
          lVar9 = lVar9 - (longlong)plVar8;
          do {
            plVar8 = plVar8 + -1;
            *(longlong *)((longlong)plVar8 + lVar9) = *plVar8;
          } while (plStackX_18 != plVar8);
        }
        plVar8 = plStackX_18;
        if (plStackX_18 != plStackX_18 + param_4) {
          do {
            *plVar8 = lVar2;
            plVar8 = plVar8 + 1;
          } while (plVar8 != plStackX_18 + param_4);
        }
      }
    }
  }
  *plStackX_10 = *param_1 + ((longlong)param_3 - lVar1 >> 3) * 8;
  return;
}

