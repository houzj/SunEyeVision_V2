
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064cc70(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  short sVar1;
  int iVar2;
  short *psVar3;
  undefined *puVar4;
  char cVar5;
  longlong lVar6;
  uint uVar7;
  uint uVar8;
  undefined1 auStack_2e8 [32];
  undefined1 uStack_2c8;
  char cStack_2c7;
  undefined8 uStack_2c0;
  undefined *puStack_2b8;
  longlong lStack_2b0;
  undefined4 uStack_2a8;
  undefined4 uStack_2a4;
  undefined **ppuStack_2a0;
  undefined4 uStack_298;
  char cStack_294;
  undefined4 uStack_290;
  undefined4 uStack_28c;
  undefined4 uStack_288;
  undefined4 uStack_284;
  undefined1 uStack_280;
  undefined1 uStack_27f;
  undefined2 uStack_27e;
  undefined8 uStack_278;
  undefined *puStack_268;
  undefined1 *puStack_260;
  longlong lStack_258;
  undefined8 uStack_250;
  undefined1 auStack_248 [512];
  ulonglong uStack_48;
  
  uVar8 = (uint)((ulonglong)param_2 >> 0x20);
  uVar7 = (uint)param_2;
  uStack_278 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2e8;
  uStack_2c8 = *(undefined1 *)((longlong)param_3 + 0x11);
  cStack_2c7 = '\0';
  func_0x000180587ca0(uStack_2c8,&uStack_2c8);
  cVar5 = '\0';
  iVar2 = _ldsign(uVar7);
  if (iVar2 == 0) {
    if (((*(byte *)(param_3 + 2) & 1) != 0) && (cVar5 = ' ', (*(byte *)(param_3 + 2) & 2) != 0)) {
      cVar5 = '+';
    }
  }
  else {
    cVar5 = '-';
    uVar7 = uVar7 ^ _UNK_1807ee890;
    uVar8 = uVar8 ^ _UNK_1807ee894;
  }
  uStack_2a8 = *(undefined4 *)param_3;
  uStack_2a4 = *(undefined4 *)((longlong)param_3 + 4);
  ppuStack_2a0 = (undefined **)param_3[1];
  uStack_298 = *(undefined4 *)(param_3 + 2);
  uStack_2c0 = CONCAT44(uVar8,uVar7);
  lStack_2b0 = param_1;
  cStack_294 = cVar5;
  sVar1 = _ldtest(&uStack_2c0);
  if (sVar1 == 2) {
    puVar4 = &UNK_1807ca22c;
    puStack_2b8 = &UNK_1807ca230;
  }
  else {
    uStack_2c0 = CONCAT44(uVar8,uVar7);
    sVar1 = _ldtest(&uStack_2c0);
    if (sVar1 != 1) {
      lStack_258 = 0;
      puStack_268 = &UNK_1807c9060;
      puStack_260 = auStack_248;
      uStack_250 = 500;
      uStack_290 = *(undefined4 *)param_3;
      uStack_28c = *(undefined4 *)((longlong)param_3 + 4);
      uStack_288 = *(undefined4 *)(param_3 + 1);
      uStack_284 = *(undefined4 *)((longlong)param_3 + 0xc);
      uStack_280 = (undefined1)*(undefined4 *)(param_3 + 2);
      uStack_27e = (undefined2)((uint)*(undefined4 *)(param_3 + 2) >> 0x10);
      uStack_27f = uStack_2c8;
      FUN_180588010(uVar7,&puStack_268,
                    CONCAT26(uStack_27e,
                             CONCAT15(uStack_2c8,*(undefined5 *)((longlong)param_3 + 0xc))));
      lVar6 = lStack_258;
      uStack_2c0 = *param_3;
      iVar2 = *(int *)(param_3 + 1);
      if (iVar2 == 4) {
        if (cVar5 != '\0') {
          psVar3 = (short *)FUN_18064bd30(param_1,1);
          *psVar3 = (short)cVar5;
          cVar5 = '\0';
          if ((int)uStack_2c0 != 0) {
            uStack_2c0 = CONCAT44(uStack_2c0._4_4_,(int)uStack_2c0 + -1);
          }
        }
        puStack_2b8 = (undefined *)CONCAT44(puStack_2b8._4_4_,2);
      }
      else {
        if (iVar2 == 0) {
          iVar2 = 2;
        }
        puStack_2b8 = (undefined *)CONCAT44(puStack_2b8._4_4_,iVar2);
        if (cVar5 != '\0') {
          lVar6 = lStack_258 + 1;
        }
      }
      uStack_2a8 = CONCAT31(uStack_2a8._1_3_,cVar5);
      ppuStack_2a0 = &puStack_268;
      lStack_2b0 = lVar6;
      FUN_18064dcb0(param_1,&uStack_2c0,&lStack_2b0);
      puStack_268 = &UNK_1807c9060;
      if (puStack_260 != auStack_248) {
        __3_YAXPEAX_Z();
      }
      goto code_r0x00018064ce6c;
    }
    puVar4 = &UNK_1807ca234;
    puStack_2b8 = &UNK_1807ca238;
  }
  uStack_2c0 = CONCAT71(uStack_2c0._1_7_,cVar5);
  if (cStack_2c7 != '\0') {
    puStack_2b8 = puVar4;
  }
  FUN_18064e070(param_1,&uStack_2a8,&uStack_2c0);
code_r0x00018064ce6c:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2e8);
  return;
}

