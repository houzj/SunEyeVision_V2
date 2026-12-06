
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806da830(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined1 *puVar6;
  uint uVar7;
  undefined1 auStack_1d8 [32];
  undefined8 uStack_1b8;
  undefined1 auStack_1a8 [4];
  uint uStack_1a4;
  undefined *puStack_1a0;
  undefined8 uStack_198;
  undefined **ppuStack_190;
  undefined **ppuStack_188;
  undefined8 uStack_170;
  undefined8 *puStack_168;
  undefined1 uStack_160;
  undefined7 uStack_15f;
  ulonglong uStack_150;
  ulonglong uStack_148;
  undefined1 uStack_140;
  undefined7 uStack_13f;
  undefined8 uStack_130;
  ulonglong uStack_128;
  undefined *puStack_120;
  undefined1 uStack_118;
  undefined7 uStack_117;
  undefined8 uStack_108;
  ulonglong uStack_100;
  undefined1 uStack_f8;
  undefined7 uStack_f7;
  undefined8 uStack_e8;
  ulonglong uStack_e0;
  undefined8 auStack_c0 [3];
  ulonglong uStack_a8;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_170 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1d8;
  uVar7 = 0;
  uStack_1a4 = 0;
  if ((*(uint *)(param_1[2] + 0x10) >> 6 & 1) == 0) {
    uVar2 = FUN_1805fb7b0(auStack_c0,&UNK_180767208,param_2[1]);
    uVar2 = FUN_180583260(&uStack_f8,uVar2,&UNK_1807676f8);
    uVar2 = FUN_1806c0350(&uStack_140,uVar2,*param_2);
    uVar2 = FUN_180583260(&uStack_68,uVar2,&UNK_1807676b0);
    uVar2 = FUN_1806c0350(&uStack_88,uVar2,*param_2);
    uStack_1b8 = FUN_180583260(&uStack_160,uVar2,&UNK_1807676a0);
    FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
    if (0xf < uStack_148) {
      func_0x000180745cac(CONCAT71(uStack_15f,uStack_160));
    }
    uStack_148 = 0xf;
    uStack_150 = 0;
    uStack_160 = 0;
    if (0xf < uStack_70) {
      func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88 = 0;
    if (0xf < uStack_50) {
      func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    if (0xf < uStack_128) {
      func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
    }
    uStack_128 = 0xf;
    uStack_130 = 0;
    uStack_140 = 0;
    if (0xf < uStack_e0) {
      func_0x000180745cac(CONCAT71(uStack_f7,uStack_f8));
    }
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    uStack_f8 = 0;
    if (0xf < uStack_a8) {
      func_0x000180745cac(auStack_c0[0]);
    }
  }
  else {
    plVar3 = (longlong *)(**(code **)(param_1[3] + 8))(param_1 + 3,param_2[0xd]);
    puVar4 = (undefined8 *)(**(code **)(*plVar3 + 0x18))(plVar3);
    puStack_168 = puVar4;
    if (puVar4 == (undefined8 *)0x0) {
      auStack_1a8[0] = 0;
      uVar2 = FUN_1806d38c0(param_2,auStack_c0);
      uStack_1a4 = 1;
      uVar5 = func_0x0001806e5510(&uStack_f8,3,&UNK_1807655f8,0x1808);
      uVar7 = 3;
      uStack_1a4 = 3;
      uVar5 = FUN_1806e5700(uVar5,&UNK_180767738);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180767760);
      uVar2 = FUN_1806e5640(uVar5,uVar2);
      func_0x0001806e5630(auStack_1a8,uVar2);
    }
    if ((uVar7 & 2) != 0) {
      uVar7 = uVar7 & 0xfffffffd;
      uStack_1a4 = uVar7;
      FUN_1806e55d0(&uStack_f8);
    }
    if (((uVar7 & 1) != 0) && (uVar7 = uVar7 & 0xfffffffe, 0xf < uStack_a8)) {
      func_0x000180745cac(auStack_c0[0]);
    }
    puStack_120 = &UNK_180767680;
    uStack_100 = 0xf;
    uStack_108 = 0;
    uStack_118 = 0;
    puStack_1a0 = &UNK_180767668;
    uStack_198 = *param_1;
    func_0x00018071f920(&ppuStack_190);
    ppuStack_190 = &puStack_120;
    ppuStack_188 = &puStack_1a0;
    cVar1 = FUN_180723d70(&ppuStack_190,*(undefined8 *)(param_1[2] + 0x58),puVar4);
    if (cVar1 == '\0') {
      uVar2 = FUN_1805fb7b0(auStack_c0,&UNK_180767788,*param_2);
      uVar2 = FUN_180583260(&uStack_140,uVar2,&UNK_180767784);
      uStack_1b8 = FUN_1806c0350(&uStack_f8,uVar2,&uStack_118);
      FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < uStack_e0) {
        func_0x000180745cac(CONCAT71(uStack_f7,uStack_f8));
      }
      uStack_e0 = 0xf;
      uStack_e8 = 0;
      uStack_f8 = 0;
      if (0xf < uStack_128) {
        func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
      }
      uStack_128 = 0xf;
      uStack_130 = 0;
      uStack_140 = 0;
      if (0xf < uStack_a8) {
        func_0x000180745cac(auStack_c0[0]);
      }
    }
    else {
      uStack_148 = 0xf;
      uStack_150 = 0;
      uStack_160 = 0;
      FUN_1806f6200(puVar4,&uStack_160);
      if (*(int *)((longlong)param_2 + 0x3c) == 0xb) {
        uVar2 = FUN_1806f67c0(param_3,*(undefined4 *)(param_2 + 7));
        FUN_180577f30(uVar2,&uStack_160,0,0xffffffffffffffff);
      }
      else {
        if (*(int *)((longlong)param_2 + 0x3c) != 10) {
          auStack_1a8[0] = 0;
          uVar2 = func_0x0001806e5510(auStack_c0,3,&UNK_1807655f8,0x181c);
          uVar7 = uVar7 | 4;
          uStack_1a4 = uVar7;
          uVar2 = FUN_1806e5700(uVar2,&UNK_1807677b0);
          func_0x0001806e5630(auStack_1a8,uVar2);
        }
        if ((uVar7 & 4) != 0) {
          FUN_1806e55d0(auStack_c0);
        }
        uVar2 = FUN_1806f66c0(param_3,*(undefined4 *)(param_2 + 7));
        puVar6 = &uStack_160;
        if (0xf < uStack_148) {
          puVar6 = (undefined1 *)CONCAT71(uStack_15f,uStack_160);
        }
        FUN_1806f6fb0(uVar2,puVar6,uStack_150 & 0xffffffff);
      }
      if (0xf < uStack_148) {
        func_0x000180745cac(CONCAT71(uStack_15f,uStack_160));
      }
      uStack_148 = 0xf;
      uStack_150 = 0;
      uStack_160 = 0;
    }
    func_0x000180149b20(&ppuStack_190);
    func_0x00018071fb50(&puStack_1a0);
    if (0xf < uStack_100) {
      func_0x000180745cac(CONCAT71(uStack_117,uStack_118));
    }
    uStack_100 = 0xf;
    uStack_108 = 0;
    uStack_118 = 0;
    func_0x000180728d20(&puStack_120);
    if (puVar4 != (undefined8 *)0x0) {
      (**(code **)*puVar4)(puVar4,1);
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1d8);
  return;
}

