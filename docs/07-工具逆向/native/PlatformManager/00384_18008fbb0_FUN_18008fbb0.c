
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18008fbb0(undefined4 param_1,undefined4 param_2,longlong param_3)

{
  undefined *puVar1;
  undefined8 uVar2;
  uint uVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined *apuStack_d0 [4];
  undefined *puStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined *puStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined *puStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined *puStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined *puStack_30;
  uint uStack_24;
  undefined8 uStack_20;
  undefined4 uStack_18;
  undefined4 uStack_14;
  longlong lStack_10;
  
  apuStack_d0[0] = &UNK_18008fbd3;
  uStack_18 = param_1;
  uStack_14 = param_2;
  lStack_10 = param_3;
  uStack_20 = FUN_180001d3c();
  uStack_24 = 0;
  if ((*(byte *)(lStack_10 + 6) & 1) != 0) {
    apuStack_d0[0] = &UNK_18008fc09;
    uVar3 = FUN_180090070(uStack_14,*(undefined4 *)(lStack_10 + 0x22));
    uStack_24 = uVar3 | uStack_24;
  }
  if ((*(byte *)(lStack_10 + 6) & 4) != 0) {
    apuStack_d0[0] = &UNK_18008fc42;
    uVar3 = FUN_1800900d0(uStack_14,*(undefined4 *)(lStack_10 + 0x42),
                          *(undefined4 *)(lStack_10 + 0x26));
    uStack_24 = uVar3 | uStack_24;
  }
  if (((*(byte *)(lStack_10 + 6) & 8) != 0) && (*(int *)(lStack_10 + 0x46) == 0)) {
    uStack_24 = uStack_24 | 4;
  }
  if (uStack_24 == 0) {
    puStack_30 = &UNK_1807c431d;
    apuStack_d0[0] = &UNK_18008fc9d;
    uStack_38 = FUN_180001cb0(0);
    uStack_40 = 0x10;
    puStack_b0 = &UNK_18008fcb8;
    lVar4 = FUN_180746640();
    lVar4 = -lVar4;
    *(undefined **)((longlong)apuStack_d0 + lVar4) = &UNK_18008fcd1;
    uVar5 = func_0x000180090170(&UNK_1807c430f,(longlong)&uStack_a8 + lVar4);
    uVar2 = uStack_20;
    uVar7 = uStack_38;
    *(undefined **)((longlong)apuStack_d0 + lVar4) = &UNK_18008fce9;
    FUN_180001c38(uVar2,uVar5,uVar7);
    *(undefined **)((longlong)&puStack_b0 + lVar4) = &UNK_18008fcf6;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)apuStack_d0 + lVar6 + lVar4) = &UNK_18008fd0f;
    uVar7 = func_0x000180090170(&UNK_1807c4316,(longlong)&uStack_a8 + lVar6 + lVar4);
    *(undefined **)((longlong)apuStack_d0 + lVar6 + lVar4) = &UNK_18008fd17;
    uStack_48 = FUN_180001ce4(uVar7);
    uVar7 = uStack_40;
    *(undefined **)((longlong)&puStack_b0 + lVar6 + lVar4) = &UNK_18008fd2b;
    lVar8 = FUN_180746640(uVar7);
    puVar1 = puStack_30;
    lVar8 = -lVar8;
    *(undefined **)((longlong)apuStack_d0 + lVar8 + lVar6 + lVar4) = &UNK_18008fd41;
    uVar5 = func_0x000180090170(puVar1,(longlong)&uStack_a8 + lVar8 + lVar6 + lVar4);
    uVar2 = uStack_20;
    uVar7 = uStack_48;
    *(undefined **)((longlong)apuStack_d0 + lVar8 + lVar6 + lVar4) = &UNK_18008fd59;
    FUN_180001c38(uVar2,uVar5,uVar7);
  }
  else if (uStack_24 == 1) {
    puStack_50 = &UNK_1807c431d;
    apuStack_d0[0] = &UNK_18008fd88;
    uStack_58 = FUN_180001cb0(_UNK_180776608);
    uStack_60 = 0x10;
    puStack_b0 = &UNK_18008fda3;
    lVar4 = FUN_180746640();
    lVar4 = -lVar4;
    *(undefined **)((longlong)apuStack_d0 + lVar4) = &UNK_18008fdbc;
    uVar5 = func_0x000180090170(&UNK_1807c430f,(longlong)&uStack_a8 + lVar4);
    uVar2 = uStack_20;
    uVar7 = uStack_58;
    *(undefined **)((longlong)apuStack_d0 + lVar4) = &UNK_18008fdd4;
    FUN_180001c38(uVar2,uVar5,uVar7);
    *(undefined **)((longlong)&puStack_b0 + lVar4) = &UNK_18008fde1;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)apuStack_d0 + lVar6 + lVar4) = &UNK_18008fdfa;
    uVar7 = func_0x000180090170(&UNK_1807c4325,(longlong)&uStack_a8 + lVar6 + lVar4);
    *(undefined **)((longlong)apuStack_d0 + lVar6 + lVar4) = &UNK_18008fe02;
    uStack_68 = FUN_180001ce4(uVar7);
    uVar7 = uStack_60;
    *(undefined **)((longlong)&puStack_b0 + lVar6 + lVar4) = &UNK_18008fe16;
    lVar8 = FUN_180746640(uVar7);
    puVar1 = puStack_50;
    lVar8 = -lVar8;
    *(undefined **)((longlong)apuStack_d0 + lVar8 + lVar6 + lVar4) = &UNK_18008fe2c;
    uVar5 = func_0x000180090170(puVar1,(longlong)&uStack_a8 + lVar8 + lVar6 + lVar4);
    uVar2 = uStack_20;
    uVar7 = uStack_68;
    *(undefined **)((longlong)apuStack_d0 + lVar8 + lVar6 + lVar4) = &UNK_18008fe44;
    FUN_180001c38(uVar2,uVar5,uVar7);
  }
  else if ((uStack_24 & 2) == 0) {
    if ((uStack_24 & 4) != 0) {
      puStack_90 = &UNK_1807c431d;
      apuStack_d0[0] = &UNK_18008ff68;
      uStack_98 = FUN_180001cb0(_UNK_1807c3f40);
      uStack_a0 = 0x10;
      puStack_b0 = &UNK_18008ff83;
      lVar4 = FUN_180746640();
      lVar4 = -lVar4;
      *(undefined **)((longlong)apuStack_d0 + lVar4) = &UNK_18008ff9c;
      uVar5 = func_0x000180090170(&UNK_1807c430f,(longlong)&uStack_a8 + lVar4);
      uVar2 = uStack_20;
      uVar7 = uStack_98;
      *(undefined **)((longlong)apuStack_d0 + lVar4) = &UNK_18008ffb4;
      FUN_180001c38(uVar2,uVar5,uVar7);
      *(undefined **)((longlong)&puStack_b0 + lVar4) = &UNK_18008ffc1;
      lVar6 = FUN_180746640();
      lVar6 = -lVar6;
      *(undefined **)((longlong)apuStack_d0 + lVar6 + lVar4) = &UNK_18008ffda;
      uVar7 = func_0x000180090170(&UNK_1807c4338,(longlong)&uStack_a8 + lVar6 + lVar4);
      *(undefined **)((longlong)apuStack_d0 + lVar6 + lVar4) = &UNK_18008ffe2;
      uStack_a8 = FUN_180001ce4(uVar7);
      uVar7 = uStack_a0;
      *(undefined **)((longlong)&puStack_b0 + lVar6 + lVar4) = &UNK_18008fff6;
      lVar8 = FUN_180746640(uVar7);
      puVar1 = puStack_90;
      lVar8 = -lVar8;
      *(undefined **)((longlong)apuStack_d0 + lVar8 + lVar6 + lVar4) = &UNK_18009000c;
      uVar5 = func_0x000180090170(puVar1,(longlong)&uStack_a8 + lVar8 + lVar6 + lVar4);
      uVar2 = uStack_20;
      uVar7 = uStack_a8;
      *(undefined **)((longlong)apuStack_d0 + lVar8 + lVar6 + lVar4) = &UNK_180090024;
      FUN_180001c38(uVar2,uVar5,uVar7);
    }
  }
  else {
    puStack_70 = &UNK_1807c431d;
    apuStack_d0[0] = &UNK_18008fe78;
    uStack_78 = FUN_180001cb0(_UNK_1807c3f48);
    uStack_80 = 0x10;
    puStack_b0 = &UNK_18008fe93;
    lVar4 = FUN_180746640();
    lVar4 = -lVar4;
    *(undefined **)((longlong)apuStack_d0 + lVar4) = &UNK_18008feac;
    uVar5 = func_0x000180090170(&UNK_1807c430f,(longlong)&uStack_a8 + lVar4);
    uVar2 = uStack_20;
    uVar7 = uStack_78;
    *(undefined **)((longlong)apuStack_d0 + lVar4) = &UNK_18008fec4;
    FUN_180001c38(uVar2,uVar5,uVar7);
    *(undefined **)((longlong)&puStack_b0 + lVar4) = &UNK_18008fed1;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)apuStack_d0 + lVar6 + lVar4) = &UNK_18008feea;
    uVar7 = func_0x000180090170(&UNK_1807c4331,(longlong)&uStack_a8 + lVar6 + lVar4);
    *(undefined **)((longlong)apuStack_d0 + lVar6 + lVar4) = &UNK_18008fef2;
    uStack_88 = FUN_180001ce4(uVar7);
    uVar7 = uStack_80;
    *(undefined **)((longlong)&puStack_b0 + lVar6 + lVar4) = &UNK_18008ff06;
    lVar8 = FUN_180746640(uVar7);
    puVar1 = puStack_70;
    lVar8 = -lVar8;
    *(undefined **)((longlong)apuStack_d0 + lVar8 + lVar6 + lVar4) = &UNK_18008ff1c;
    uVar5 = func_0x000180090170(puVar1,(longlong)&uStack_a8 + lVar8 + lVar6 + lVar4);
    uVar2 = uStack_20;
    uVar7 = uStack_88;
    *(undefined **)((longlong)apuStack_d0 + lVar8 + lVar6 + lVar4) = &UNK_18008ff34;
    FUN_180001c38(uVar2,uVar5,uVar7);
  }
  return uStack_20;
}

