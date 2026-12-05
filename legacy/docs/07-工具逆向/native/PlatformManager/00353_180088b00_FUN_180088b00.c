
undefined4 FUN_180088b00(undefined8 param_1,undefined4 *param_2)

{
  longlong lVar1;
  undefined *puVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined1 *puVar10;
  undefined1 *puVar11;
  undefined *apuStack_90 [4];
  undefined *puStack_70;
  undefined1 auStack_68 [8];
  undefined *puStack_60;
  undefined *puStack_58;
  undefined *puStack_50;
  undefined *puStack_48;
  undefined *puStack_40;
  undefined *puStack_38;
  longlong lStack_30;
  longlong lStack_28;
  undefined4 uStack_1c;
  undefined8 uStack_18;
  undefined4 *puStack_10;
  
  uStack_1c = 0xffffffff;
  lStack_28 = 0;
  lStack_30 = 0;
  apuStack_90[0] = &UNK_180088b36;
  uStack_18 = param_1;
  puStack_10 = param_2;
  lStack_28 = func_0x0001800024d0(param_1);
  puVar11 = auStack_68;
  if (lStack_28 == 0) goto code_r0x000180088dcc;
  puStack_38 = &UNK_1807c3f71;
  puStack_70 = &UNK_180088b63;
  lVar5 = FUN_180746640();
  puVar2 = puStack_38;
  lVar5 = -lVar5;
  *(undefined **)((longlong)apuStack_90 + lVar5) = &UNK_180088b79;
  uVar6 = func_0x000180090170(puVar2,auStack_68 + lVar5);
  lVar9 = lStack_28;
  *(undefined **)((longlong)apuStack_90 + lVar5) = &UNK_180088b8d;
  lStack_30 = FUN_180001bbc(lVar9,uVar6);
  puVar11 = auStack_68 + lVar5;
  lVar9 = lVar5 + -0x68;
  if (lStack_30 == 0) goto code_r0x000180088dcc;
  puStack_40 = &UNK_1807c3fd1;
  *(undefined **)(auStack_68 + lVar5 + -8) = &UNK_180088bba;
  lVar7 = FUN_180746640();
  puVar2 = puStack_40;
  lVar7 = -lVar7;
  lVar1 = lVar7 + lVar9;
  puVar11 = auStack_68 + lVar7 + lVar5;
  *(undefined **)((longlong)apuStack_90 + lVar7 + lVar5) = &UNK_180088bd0;
  uVar8 = func_0x000180090170(puVar2,auStack_68 + lVar7 + lVar5);
  uVar6 = *(undefined8 *)(lStack_30 + 0x20);
  *(undefined **)((longlong)apuStack_90 + lVar7 + lVar5) = &UNK_180088be8;
  iVar4 = func_0x0001807466d6(uVar6,uVar8);
  if (iVar4 != 0) goto code_r0x000180088dcc;
  puStack_48 = &UNK_1807c3fef;
  *(undefined **)(auStack_68 + lVar7 + lVar5 + -8) = &UNK_180088c0a;
  lVar5 = FUN_180746640();
  puVar2 = puStack_48;
  lVar5 = -lVar5;
  *(undefined **)((longlong)apuStack_90 + lVar5 + lVar7 + lVar9 + 0x68) = &UNK_180088c20;
  uVar6 = func_0x000180090170(puVar2,auStack_68 + lVar5 + lVar7 + lVar9 + 0x68);
  lVar3 = lStack_28;
  *(undefined **)((longlong)apuStack_90 + lVar5 + lVar7 + lVar9 + 0x68) = &UNK_180088c34;
  lStack_30 = FUN_180001bbc(lVar3,uVar6);
  puVar11 = auStack_68 + lVar5 + lVar7 + lVar9 + 0x68;
  if ((lStack_30 == 0) ||
     (puVar11 = auStack_68 + lVar5 + lVar7 + lVar9 + 0x68, *(longlong *)(lStack_30 + 0x20) == 0)) {
code_r0x000180088cb5:
    puVar10 = puVar11;
    if ((lStack_30 != 0) && (*(longlong *)(lStack_30 + 0x20) != 0)) {
      puStack_58 = &UNK_1807c4006;
      *(undefined **)(puVar11 + -8) = &UNK_180088ce4;
      lVar5 = FUN_180746640();
      puVar2 = puStack_58;
      lVar5 = -lVar5;
      puVar10 = puVar11 + lVar5;
      *(undefined **)(puVar11 + lVar5 + -0x28) = &UNK_180088cfa;
      uVar8 = func_0x000180090170(puVar2,(longlong)puVar11 + lVar5);
      uVar6 = *(undefined8 *)(lStack_30 + 0x20);
      *(undefined **)(puVar11 + lVar5 + -0x28) = &UNK_180088d12;
      iVar4 = func_0x0001807466d6(uVar6,uVar8);
      if (iVar4 == 0) {
        *puStack_10 = 2;
        puVar11 = puVar11 + lVar5;
        goto code_r0x000180088dbb;
      }
    }
    puVar11 = puVar10;
    if ((lStack_30 != 0) && (*(longlong *)(lStack_30 + 0x20) != 0)) {
      puStack_60 = &UNK_1807c4011;
      *(undefined **)(puVar10 + -8) = &UNK_180088d5d;
      lVar5 = FUN_180746640();
      puVar2 = puStack_60;
      lVar5 = -lVar5;
      puVar11 = puVar10 + lVar5;
      *(undefined **)(puVar10 + lVar5 + -0x28) = &UNK_180088d73;
      uVar8 = func_0x000180090170(puVar2,(longlong)puVar10 + lVar5);
      uVar6 = *(undefined8 *)(lStack_30 + 0x20);
      *(undefined **)(puVar10 + lVar5 + -0x28) = &UNK_180088d8b;
      iVar4 = func_0x0001807466d6(uVar6,uVar8);
      if (iVar4 == 0) {
        *puStack_10 = 3;
        puVar11 = puVar10 + lVar5;
        goto code_r0x000180088dbb;
      }
    }
    *puStack_10 = 0;
  }
  else {
    puStack_50 = &UNK_1807c3ffa;
    *(undefined **)(auStack_68 + lVar5 + lVar7 + lVar9 + 0x60) = &UNK_180088c6b;
    lVar9 = FUN_180746640();
    puVar2 = puStack_50;
    lVar9 = -lVar9;
    puVar11 = auStack_68 + lVar9 + lVar5 + lVar1 + 0x68;
    *(undefined **)((longlong)apuStack_90 + lVar9 + lVar5 + lVar1 + 0x68) = &UNK_180088c81;
    uVar8 = func_0x000180090170(puVar2,auStack_68 + lVar9 + lVar5 + lVar1 + 0x68);
    uVar6 = *(undefined8 *)(lStack_30 + 0x20);
    *(undefined **)((longlong)apuStack_90 + lVar9 + lVar5 + lVar1 + 0x68) = &UNK_180088c99;
    iVar4 = func_0x0001807466d6(uVar6,uVar8);
    if (iVar4 != 0) goto code_r0x000180088cb5;
    *puStack_10 = 1;
    puVar11 = auStack_68 + lVar9 + lVar5 + lVar1 + 0x68;
  }
code_r0x000180088dbb:
  uStack_1c = 0;
code_r0x000180088dcc:
  lVar5 = lStack_28;
  if (lStack_28 != 0) {
    *(undefined **)(puVar11 + -0x28) = &UNK_180088de4;
    FUN_180001158(lVar5);
  }
  return uStack_1c;
}

