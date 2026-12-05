
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057b460(undefined8 param_1,undefined8 *param_2,longlong param_3)

{
  short sVar1;
  undefined1 auVar2 [16];
  longlong lVar3;
  int iVar4;
  undefined8 uVar5;
  short *psVar6;
  short *psVar7;
  longlong lVar8;
  undefined1 auStack_d8 [32];
  short *psStack_b8;
  int iStack_b0;
  undefined8 *puStack_a8;
  undefined4 uStack_a0;
  undefined8 uStack_98;
  undefined2 uStack_90;
  undefined6 uStack_8e;
  longlong lStack_80;
  ulonglong uStack_78;
  undefined2 auStack_70 [8];
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined2 auStack_50 [8];
  undefined8 uStack_40;
  undefined8 uStack_38;
  ulonglong uStack_30;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uStack_a0 = 0;
  puStack_a8 = param_2;
  if (param_3 == 0) {
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    FUN_180582c10(param_2,&UNK_1807c92c0);
  }
  else {
    uStack_78 = 7;
    lStack_80 = 0;
    uStack_90 = 0;
    FUN_180582c10(&uStack_90,&UNK_1807c92c0,0);
    iStack_b0 = 0;
    psStack_b8 = (short *)0x0;
    lVar8 = -1;
    iVar4 = MultiByteToWideChar(0xfde9,0,param_3,0xffffffff);
    if (iVar4 == 0) {
      uStack_58 = 7;
      uStack_60 = 0;
      auStack_70[0] = 0;
      FUN_180582500(auStack_70,&uStack_90,0,0xffffffffffffffff);
      func_0x0001807464e2(auStack_70,&UNK_18084e2e8);
    }
    auVar2._8_8_ = 0;
    auVar2._0_8_ = (longlong)iVar4;
    uVar5 = SUB168(ZEXT816(2) * auVar2,0);
    if (SUB168(ZEXT816(2) * auVar2,8) != 0) {
      uVar5 = 0xffffffffffffffff;
    }
    psVar6 = (short *)func_0x000180745d3c(uVar5,0x180878bb9);
    psVar7 = psVar6;
    if (psVar6 == (short *)0x0) {
      uStack_38 = 7;
      uStack_40 = 0;
      auStack_50[0] = 0;
      FUN_180582500(auStack_50,&uStack_90,0,0xffffffffffffffff);
      psVar7 = (short *)func_0x0001807464e2(auStack_50,&UNK_18084e2e8);
    }
    psStack_b8 = psVar7;
    iStack_b0 = iVar4;
    MultiByteToWideChar(0xfde9,0,param_3,0xffffffff);
    psVar6[(longlong)iVar4 - 1] = 0;
    sVar1 = *psVar6;
    lVar3 = 0;
    while (sVar1 != 0) {
      lVar8 = lVar8 + 1;
      lVar3 = lVar8;
      sVar1 = psVar6[lVar8];
    }
    FUN_180582c10(&uStack_90,psVar6,lVar3);
    ___V_YAXPEAX_Z(psVar6);
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    if (uStack_78 < 8) {
      if (lStack_80 + 1 != 0) {
        memmove(param_2,&uStack_90,(lStack_80 + 1) * 2);
      }
    }
    else {
      *param_2 = CONCAT62(uStack_8e,uStack_90);
    }
    param_2[2] = lStack_80;
    param_2[3] = uStack_78;
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_d8);
  return;
}

