
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18065cc90(undefined8 param_1,longlong *param_2,longlong param_3,undefined4 param_4,
                  undefined4 param_5,undefined4 param_6,longlong *param_7)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined1 *puVar4;
  longlong lVar5;
  code *pcVar6;
  undefined8 *puVar7;
  char cVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined8 **ppuVar12;
  undefined8 *puVar13;
  ulonglong uVar14;
  uint uVar15;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar17;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  longlong lStack_180;
  longlong lStack_178;
  int aiStack_168 [2];
  undefined8 *puStack_160;
  longlong lStack_158;
  undefined *puStack_150;
  undefined4 uStack_148;
  longlong *plStack_140;
  undefined8 *puStack_138;
  undefined8 *puStack_130;
  undefined8 uStack_128;
  undefined1 auStack_120 [24];
  undefined8 uStack_108;
  undefined4 uStack_100;
  undefined4 uStack_fc;
  undefined4 uStack_f8;
  int iStack_f4;
  undefined1 auStack_f0 [16];
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined1 auStack_d0 [16];
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined1 auStack_b0 [16];
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined1 auStack_90 [16];
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined1 auStack_70 [16];
  undefined8 uStack_60;
  undefined8 uStack_58;
  ulonglong uStack_48;
  ulonglong uVar16;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uVar14 = 0;
  aiStack_168[0] = 0;
  uStack_d8 = 0xf;
  uStack_e0 = 0;
  auStack_f0[0] = 0;
  uStack_b8 = 0xf;
  uStack_c0 = 0;
  auStack_d0[0] = 0;
  uStack_98 = 0xf;
  uStack_a0 = 0;
  auStack_b0[0] = 0;
  uStack_78 = 0xf;
  uStack_80 = 0;
  auStack_90[0] = 0;
  uStack_58 = 0xf;
  uStack_60 = 0;
  auStack_70[0] = 0;
  uStack_108 = 0;
  uStack_100 = 0;
  iStack_f4 = -1;
  uStack_148 = param_4;
  plStack_140 = param_2;
  FUN_180577de0(auStack_f0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_d0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_b0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_90,&UNK_1807c90ad,0);
  uStack_fc = 1;
  uStack_f8 = 1;
  FUN_180577de0(auStack_70,&UNK_1807c90ad,0);
  puStack_160 = (undefined8 *)0x0;
  lStack_158 = 0;
  puStack_160 = (undefined8 *)FUN_180596d80(&puStack_160);
  puStack_150 = &UNK_1807ea4f0;
  uVar16 = uVar14;
  if (0 < *(int *)(param_3 + 0x20)) {
    do {
      lVar2 = *(longlong *)(*(longlong *)(param_3 + 0x28) + 8 + uVar14);
      iVar1 = *(int *)(lVar2 + 0x18);
      uStack_188 = CONCAT31(uStack_188._1_3_,uRam000000018087934f);
      aiStack_168[0] = iVar1;
      FUN_1805b34b0(&puStack_160,auStack_120,0,aiStack_168);
      puVar3 = (undefined8 *)*param_2;
      cVar8 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar7 = puVar3;
      puVar13 = (undefined8 *)puVar3[1];
      while (cVar8 == '\0') {
        if (*(int *)((longlong)puVar13 + 0x1c) < iVar1) {
          puVar11 = (undefined8 *)puVar13[2];
          puVar13 = puVar7;
        }
        else {
          puVar11 = (undefined8 *)*puVar13;
        }
        puVar7 = puVar13;
        puVar13 = puVar11;
        cVar8 = *(char *)((longlong)puVar11 + 0x19);
      }
      if ((puVar7 == puVar3) || (iVar1 < *(int *)((longlong)puVar7 + 0x1c))) {
        puStack_138 = puVar3;
        ppuVar12 = &puStack_138;
      }
      else {
        puStack_130 = puVar7;
        ppuVar12 = &puStack_130;
      }
      if (puVar3 == *ppuVar12) {
        cVar8 = FUN_18057a5b0(4);
        if (cVar8 != '\0') {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          lStack_180 = CONCAT44(lStack_180._4_4_,iVar1);
          uStack_188 = 0x3ba;
          FUN_18057a4b0(0x180879360,4,&UNK_1807e6b18,&UNK_1807e6af0);
        }
        goto code_r0x00018065d19f;
      }
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      cVar8 = FUN_1806982f0(0x1808f6a10,iVar1);
      if (cVar8 != '\0') {
        cVar8 = FUN_18057a5b0(4);
        if (cVar8 != '\0') {
          uVar10 = FUN_18057a310();
          lStack_180 = CONCAT44(lStack_180._4_4_,iVar1);
          uStack_188 = 0x3c0;
          FUN_18057a4b0(uVar10,4,&UNK_1807e6608,&UNK_1807e6af0);
        }
        goto code_r0x00018065d19f;
      }
      uStack_100 = param_6;
      uStack_108 = CONCAT44(uStack_108._4_4_,*(undefined4 *)(lVar2 + 0x1c));
      uStack_f8 = 1;
      uStack_fc = *(undefined4 *)(*(longlong *)(*(longlong *)(param_3 + 0x28) + 8 + uVar14) + 0x40);
      puVar4 = *(undefined1 **)(*(longlong *)(*(longlong *)(param_3 + 0x28) + 8 + uVar14) + 0x28);
      uVar17 = extraout_XMM0_Da;
      iStack_f4 = iVar1;
      if (auStack_d0 != puVar4) {
        uVar17 = FUN_180577f30(auStack_d0,puVar4,0,0xffffffffffffffff);
      }
      puVar4 = *(undefined1 **)(*(longlong *)(*(longlong *)(param_3 + 0x28) + 8 + uVar14) + 0x20);
      if (auStack_f0 != puVar4) {
        uVar17 = FUN_180577f30(auStack_f0,puVar4,0,0xffffffffffffffff);
      }
      puVar4 = *(undefined1 **)(*(longlong *)(*(longlong *)(param_3 + 0x28) + 8 + uVar14) + 0x30);
      if (auStack_70 != puVar4) {
        uVar17 = FUN_180577f30(auStack_70,puVar4,0,0xffffffffffffffff);
      }
      lVar5 = *param_7;
      lVar9 = FUN_1805a3050(uVar17,lVar5,*(undefined8 *)(lVar5 + 8),&uStack_108);
      if (param_7[1] == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar6 = (code *)swi(3);
        (*pcVar6)();
        return;
      }
      param_7[1] = param_7[1] + 1;
      *(longlong *)(lVar5 + 8) = lVar9;
      **(longlong **)(lVar9 + 8) = lVar9;
      if (*(int *)(lVar2 + 0x1c) - 3U < 6) {
        cVar8 = FUN_18069f130(&puStack_150,auStack_d0);
        if (cVar8 != '\0') {
          cVar8 = FUN_18057a5b0(4);
          if (cVar8 != '\0') {
            uVar10 = FUN_18057a310();
            lStack_180 = CONCAT44(lStack_180._4_4_,iVar1);
            uStack_188 = 0x3d3;
            FUN_18057a4b0(uVar10,4,&UNK_1807e67e0,&UNK_1807e6af0);
          }
          goto code_r0x00018065d19f;
        }
      }
      else {
        cVar8 = FUN_18069cab0(&puStack_150,uStack_148,param_5,auStack_d0);
        if (cVar8 != '\0') {
          cVar8 = FUN_18057a5b0(4);
          if (cVar8 != '\0') {
            uVar10 = FUN_18057a310();
            lStack_180 = CONCAT44(lStack_180._4_4_,iVar1);
            uStack_188 = 0x3db;
            FUN_18057a4b0(uVar10,4,&UNK_1807e66e0,&UNK_1807e6af0);
          }
          goto code_r0x00018065d19f;
        }
      }
      uVar15 = (int)uVar16 + 1;
      uVar16 = (ulonglong)uVar15;
      uVar14 = uVar14 + 8;
      param_2 = plStack_140;
    } while ((int)uVar15 < *(int *)(param_3 + 0x20));
  }
  if ((param_2[1] != lStack_158) && (cVar8 = FUN_18057a5b0(4), lVar2 = lStack_158, cVar8 != '\0')) {
    lVar5 = param_2[1];
    uVar10 = FUN_18057a310();
    lStack_178 = lVar2;
    uStack_188 = 0x3e4;
    lStack_180 = lVar5;
    FUN_18057a4b0(uVar10,4,&UNK_1807e6b50,&UNK_1807e6af0);
  }
code_r0x00018065d19f:
  puStack_150 = &UNK_1807ea080;
  FUN_180596730(&puStack_160,&puStack_138,*puStack_160,puStack_160);
  __3_YAXPEAX_Z(puStack_160);
  FUN_18059dba0(&uStack_108);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

