
void FUN_1806fe9f0(longlong *param_1,longlong *param_2,undefined8 *param_3,ulonglong param_4,
                  undefined8 *param_5)

{
  longlong lVar1;
  longlong *plVar2;
  code *pcVar3;
  undefined1 uVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  longlong lVar9;
  longlong lVar10;
  longlong lVar11;
  longlong *plStackX_8;
  longlong *plStackX_10;
  undefined8 *puStackX_18;
  longlong lStackX_20;
  undefined1 auStack_40 [8];
  
  lVar5 = *param_1;
  lVar10 = (longlong)param_3 - lVar5;
  plStackX_10 = param_2;
  if (param_4 != 0) {
    lVar11 = param_1[1];
    plStackX_8 = param_1;
    puStackX_18 = param_3;
    if ((ulonglong)(param_1[2] - lVar11 >> 3) < param_4) {
      lVar11 = lVar11 - lVar5 >> 3;
      if (-lVar11 - 1U < param_4) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      uVar8 = param_4 + lVar11;
      uVar6 = param_1[2] - lVar5 >> 3;
      if (-(uVar6 >> 1) - 1 < uVar6) {
        uVar6 = 0;
      }
      else {
        uVar6 = uVar6 + (uVar6 >> 1);
      }
      if (uVar6 < uVar8) {
        uVar6 = uVar8;
      }
      lVar5 = uVar6 * 8;
      if (param_1[3] == 0) {
        lVar11 = malloc(lVar5);
      }
      else {
        lVar11 = FUN_1806f8e70(param_1[3],lVar5);
        param_3 = puStackX_18;
      }
      lVar9 = (longlong)param_3 - *param_1 >> 3;
      lStackX_20 = lVar11;
      FUN_1806fed70(param_1,lVar11 + lVar9 * 8,param_4,param_5);
      FUN_1806f99a0(*param_1,puStackX_18,lVar11,auStack_40,0,puStackX_18._0_1_);
      FUN_1806f99a0(puStackX_18,param_1[1],lVar11 + (lVar9 + param_4) * 8,auStack_40,0,
                    puStackX_18._0_1_);
      lVar9 = *param_1;
      lVar1 = param_1[1];
      if ((lVar9 != 0) && (param_1[3] == 0)) {
        free();
      }
      param_1[2] = lVar5 + lVar11;
      param_1[1] = lVar11 + (param_4 + (lVar1 - lVar9 >> 3)) * 8;
      *param_1 = lVar11;
    }
    else {
      uVar6 = 0;
      plVar2 = (longlong *)*param_5;
      puStackX_18._0_1_ = SUB81(param_3,0);
      if ((ulonglong)(lVar11 - (longlong)param_3 >> 3) < param_4) {
        lStackX_20 = param_4 * 8;
        plStackX_8 = plVar2;
        uVar4 = puStackX_18._0_1_;
        FUN_1806f99a0(param_3,lVar11,param_3 + param_4,auStack_40,0,uVar4,0xfffffffffffffffe);
        FUN_1806f9970(param_1[1],param_4 - (param_1[1] - (longlong)puStackX_18 >> 3),&plStackX_8,
                      auStack_40,0,puStackX_18._0_1_);
        param_1[1] = param_1[1] + lStackX_20;
        uVar8 = (ulonglong)((param_1[1] - lStackX_20) + (7 - (longlong)puStackX_18)) >> 3;
        if ((undefined8 *)(param_1[1] - lStackX_20) < puStackX_18) {
          uVar8 = uVar6;
        }
        if (uVar8 != 0) {
          do {
            *puStackX_18 = plVar2;
            puStackX_18 = puStackX_18 + 1;
            uVar6 = uVar6 + 1;
          } while (uVar6 != uVar8);
        }
      }
      else {
        puVar7 = (undefined8 *)(lVar11 + param_4 * -8);
        uVar4 = puStackX_18._0_1_;
        lVar5 = FUN_1806f99a0(puVar7,lVar11,lVar11,&plStackX_8,0,uVar4,0xfffffffffffffffe);
        param_1[1] = lVar5;
        if (puStackX_18 != puVar7) {
          lVar11 = lVar11 - (longlong)puVar7;
          do {
            puVar7 = puVar7 + -1;
            *(undefined8 *)((longlong)puVar7 + lVar11) = *puVar7;
          } while (puStackX_18 != puVar7);
        }
        puVar7 = puStackX_18;
        if (puStackX_18 != puStackX_18 + param_4) {
          do {
            *puVar7 = plVar2;
            puVar7 = puVar7 + 1;
          } while (puVar7 != puStackX_18 + param_4);
        }
      }
    }
  }
  *plStackX_10 = *param_1 + (lVar10 >> 3) * 8;
  return;
}

