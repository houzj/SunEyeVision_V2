
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805cac30(undefined8 param_1,longlong param_2,longlong *param_3)

{
  code *pcVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 *puVar6;
  longlong lVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined *puStack_80;
  undefined8 uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  if (param_2 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_88 = 0x9b1;
      FUN_18057a4b0(uVar4,4,&UNK_1807d3480,&UNK_1807d3370);
    }
    goto code_r0x0001805caec2;
  }
  lVar5 = FUN_1806ac6c0(param_2,&UNK_1807d3308);
  if (lVar5 == 0) goto code_r0x0001805caec2;
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  FUN_180577de0(&uStack_70,&UNK_1807c90ad,0);
  for (plVar9 = *(longlong **)(lVar5 + 0x28); plVar9 != (longlong *)0x0;
      plVar9 = (longlong *)plVar9[9]) {
    lVar5 = (**(code **)(*plVar9 + 0x30))(plVar9);
    if (lVar5 != 0) {
      lVar5 = (**(code **)(*plVar9 + 0x30))(plVar9);
      if (lVar5 != 0) goto code_r0x0001805cad42;
      break;
    }
  }
  goto code_r0x0001805caead;
  while( true ) {
    puVar6 = (undefined1 *)FUN_1806ab400(auStack_50);
    if (&uStack_70 != puVar6) {
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
      }
      uStack_58 = 0xf;
      uStack_60 = 0;
      uStack_70 = 0;
      FUN_180581c90(&uStack_70,puVar6);
    }
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(auStack_50[0]);
    }
    lVar8 = *param_3;
    lVar7 = FUN_1805a2d50(param_3,lVar8,*(undefined8 *)(lVar8 + 8),&uStack_70);
    if (param_3[1] == 0x555555555555554) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar1 = (code *)swi(3);
      (*pcVar1)();
      return;
    }
    param_3[1] = param_3[1] + 1;
    *(longlong *)(lVar8 + 8) = lVar7;
    **(longlong **)(lVar7 + 8) = lVar7;
    plVar9 = *(longlong **)(lVar5 + 0x48);
    while( true ) {
      if (plVar9 == (longlong *)0x0) goto code_r0x0001805caead;
      lVar5 = (**(code **)(*plVar9 + 0x30))(plVar9);
      if (lVar5 != 0) break;
      plVar9 = (longlong *)plVar9[9];
    }
    lVar5 = (**(code **)(*plVar9 + 0x30))(plVar9);
    if (lVar5 == 0) break;
code_r0x0001805cad42:
    lVar8 = *(longlong *)(lVar5 + 0x88);
    while( true ) {
      if (lVar8 == lVar5 + 0x50) goto code_r0x0001805cae57;
      iVar3 = func_0x0001807466d6(*(longlong *)(lVar8 + 0x20) + 0x10,&UNK_1807d1ef0);
      if (iVar3 == 0) break;
      lVar8 = *(longlong *)(lVar8 + 0x38);
    }
    if (*(longlong *)(lVar8 + 0x28) == -0x10) {
code_r0x0001805cae57:
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_80 = &UNK_1807d1ef0;
        uStack_88 = 0x9c3;
        FUN_18057a4b0(uVar4,4,&UNK_1807d3448,&UNK_1807d3370);
      }
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
      }
      goto code_r0x0001805caec2;
    }
  }
code_r0x0001805caead:
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
  }
code_r0x0001805caec2:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_a8);
  return;
}

