
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d9a10(longlong param_1,undefined4 *param_2,char *param_3,int param_4)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  char *pcVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined4 *puVar12;
  uint uVar13;
  undefined1 auStack_d8 [32];
  int iStack_b8;
  uint uStack_b4;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined8 auStack_80 [3];
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uStack_b4 = 0;
  iStack_b8 = param_4;
  cVar4 = FUN_1806de490(param_1,param_3);
  uVar3 = uRam000000018085cddc;
  uVar2 = uRam000000018085cdd8;
  uVar1 = uRam000000018085cdd4;
  if (cVar4 == '\0') {
    *param_2 = uRam000000018085cdd0;
    param_2[1] = uVar1;
    param_2[2] = uVar2;
    param_2[3] = uVar3;
  }
  else {
    pcVar5 = param_3;
    if (0xf < *(ulonglong *)(param_3 + 0x18)) {
      pcVar5 = *(char **)param_3;
    }
    if (*pcVar5 == '.') {
      uVar6 = FUN_1805815f0(param_3,&uStack_a0,1);
      uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar6);
      if (0xf < uStack_88) {
        func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
      }
      uStack_88 = 0xf;
      uStack_90 = 0;
      uStack_a0 = 0;
    }
    else {
      uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),param_3);
    }
    lVar7 = FUN_180581560(uVar6,0x2e,0xffffffffffffffff);
    if (lVar7 == -1) {
      lVar9 = FUN_180571340();
      uStack_b0 = uVar6;
    }
    else {
      uVar8 = FUN_1805815f0(uVar6,&uStack_60,0,lVar7);
      lVar9 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar8);
      if (0xf < uStack_48) {
        func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
      }
      uStack_48 = 0xf;
      uStack_50 = 0;
      uStack_60 = 0;
      uVar8 = FUN_1805815f0(uVar6,auStack_80,lVar7 + 1,0xffffffffffffffff);
      uStack_b0 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar8);
      if (0xf < uStack_68) {
        func_0x000180745cac(auStack_80[0]);
      }
    }
    uVar8 = FUN_180583670(auStack_80,uVar6,&UNK_180765af8);
    lVar7 = FUN_1806d9dd0(param_1,uVar8);
    if (0xf < uStack_68) {
      func_0x000180745cac(auStack_80[0]);
    }
    *(longlong *)(lVar7 + 8) = lVar9;
    if (iStack_b8 == 1) {
      *(undefined4 *)(lVar7 + 0x58) = 1;
      puVar10 = (undefined8 *)FUN_1806ca010(*(undefined8 *)(param_1 + 8),0x38);
      *(undefined8 **)(lVar7 + 0x60) = puVar10;
      puVar10[3] = 0;
      puVar10[4] = 0;
      puVar10[5] = 0;
      puVar10[6] = 0;
      puVar10[1] = uVar6;
      *puVar10 = uStack_b0;
      puVar10[2] = lVar7;
      uVar6 = FUN_1807189e0();
      puVar10[4] = uVar6;
      *(undefined1 *)(puVar10 + 5) = 1;
      if (0xf < *(ulonglong *)(param_3 + 0x18)) {
        param_3 = *(char **)param_3;
      }
      *(bool *)((longlong)puVar10 + 0x29) = *param_3 != '.';
      *(undefined4 *)((longlong)puVar10 + 0x2c) = 1;
      puVar11 = (undefined8 *)FUN_1806ca010(*(undefined8 *)(param_1 + 8),0x28);
      puVar10[6] = puVar11;
      *puVar11 = 0;
      puVar11[1] = 0;
      puVar11[2] = 0;
      puVar11[3] = 0;
      puVar11[4] = 0;
      uStack_88 = 0xf;
      uStack_90 = 0;
      uStack_a0 = 0;
      FUN_180577de0(&uStack_a0,&UNK_180765b10,0x11);
      uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),&uStack_a0);
      *puVar11 = uVar6;
      if (0xf < uStack_88) {
        func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
      }
      if (*(longlong *)(lVar9 + 0x10) == 0) {
        uVar6 = *puVar11;
        uVar13 = uStack_b4;
      }
      else {
        uVar6 = FUN_180583670(auStack_80,lVar9,&UNK_180765b28);
        uVar13 = 1;
        uStack_b4 = 1;
        uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar6);
      }
      puVar11[1] = uVar6;
      if (((uVar13 & 1) != 0) && (0xf < uStack_68)) {
        func_0x000180745cac(auStack_80[0]);
      }
      *(undefined4 *)(puVar11 + 2) = 0;
      puVar11[3] = puVar10;
      uVar6 = FUN_180718a10();
      puVar11[4] = uVar6;
      *param_2 = 4;
    }
    else {
      *(undefined4 *)(lVar7 + 0x48) = 1;
      puVar10 = (undefined8 *)FUN_1806ca010(*(undefined8 *)(param_1 + 8),0xa8);
      *(undefined8 **)(lVar7 + 0x50) = puVar10;
      func_0x000180746610(puVar10,0,0xa8);
      puVar10[1] = uVar6;
      *puVar10 = uStack_b0;
      puVar10[2] = lVar7;
      uVar6 = FUN_180718aa0();
      puVar10[4] = uVar6;
      *(undefined1 *)(puVar10 + 5) = 1;
      if (0xf < *(ulonglong *)(param_3 + 0x18)) {
        param_3 = *(char **)param_3;
      }
      *(bool *)((longlong)puVar10 + 0x29) = *param_3 != '.';
      if (iStack_b8 == 2) {
        *(undefined4 *)(puVar10 + 0xd) = 1;
        puVar12 = (undefined4 *)FUN_1806ca010(*(undefined8 *)(param_1 + 8),8);
        puVar10[0xe] = puVar12;
        *puVar12 = 1;
        *(undefined4 *)(puVar10[0xe] + 4) = 0x20000000;
      }
      *param_2 = 1;
    }
    *(undefined8 **)(param_2 + 2) = puVar10;
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}

