
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057d2a0(undefined8 param_1,undefined8 *param_2,undefined8 param_3,short *param_4,
                  undefined8 param_5,longlong param_6)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined1 *puVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined2 *puVar8;
  longlong lVar9;
  undefined1 auStack_168 [32];
  undefined4 uStack_148;
  undefined8 uStack_140;
  undefined4 uStack_138;
  undefined8 uStack_130;
  undefined4 uStack_128;
  undefined4 uStack_120;
  undefined4 uStack_118;
  undefined4 uStack_110;
  undefined4 uStack_108;
  undefined4 uStack_100;
  longlong lStack_f8;
  undefined4 uStack_f0;
  undefined4 uStack_e8;
  undefined4 uStack_e0;
  undefined4 uStack_d8;
  int iStack_c8;
  undefined4 uStack_c4;
  undefined4 uStack_c0;
  undefined4 uStack_bc;
  undefined4 uStack_b8;
  undefined4 uStack_b4;
  int aiStack_b0 [2];
  longlong lStack_a8;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined2 uStack_78;
  undefined6 uStack_76;
  ulonglong uStack_68;
  ulonglong uStack_60;
  undefined1 auStack_58 [40];
  ulonglong uStack_30;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  lVar9 = 0;
  uStack_c4 = 0;
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  FUN_180577de0(&uStack_98,&UNK_1807c90ad,0);
  puVar4 = (undefined1 *)FUN_18057b6b0();
  if (&uStack_98 != puVar4) {
    if (0xf < uStack_80) {
      __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
    }
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    FUN_180581c90(&uStack_98,puVar4);
  }
  if (0xf < uStack_60) {
    __3_YAXPEAX_Z(CONCAT62(uStack_76,uStack_78));
  }
  lVar5 = func_0x000180745d3c(0x40000,0x180878bb9);
  lStack_a8 = lVar5;
  if (lVar5 == 0) {
    if (0xf < uStack_80) {
      __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
    }
    goto code_r0x00018057da51;
  }
  func_0x000180746610(lVar5,0,0x40000);
  if (param_6 == 0) {
    puVar4 = &uStack_98;
    if (0xf < uStack_80) {
      puVar4 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
    }
    uStack_d8 = 1;
    uStack_e0 = 0x800;
    uStack_e8 = 0x24;
    uStack_f0 = 0;
    lStack_f8 = 0;
    uStack_100 = 0;
    uStack_108 = 8;
    uStack_110 = 0xfffffff1;
    uStack_118 = 0;
    uStack_120 = 0;
    uStack_128 = 8;
    uStack_130 = 0;
    uStack_138 = 0;
    uStack_140 = 0;
    uStack_148 = 0;
    iVar2 = FUN_1807392c0(*param_2,puVar4,auStack_58,0);
    iStack_c8 = iVar2;
    if (iVar2 != 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_140 = CONCAT44(uStack_140._4_4_,iVar2);
        uStack_148 = 0x9eb;
        FUN_18057a4b0(uVar6,4,&UNK_1807c9660,&UNK_1807c9640);
      }
      iStack_c8 = -0x1ffffdff;
      uStack_b8 = 0xe0000201;
      func_0x0001807464e2(&uStack_b8,&UNK_18084e2c8);
      goto code_r0x00018057d4f8;
    }
code_r0x00018057d749:
    uStack_60 = 7;
    uStack_68 = 0;
    uStack_78 = 0;
    if (*param_4 != 0) {
      lVar9 = -1;
      do {
        lVar9 = lVar9 + 1;
      } while (param_4[lVar9] != 0);
    }
    FUN_180582c10(&uStack_78,param_4,lVar9);
    if (0x104 < uStack_68) {
      cVar1 = FUN_18057a5b0(3);
      if (cVar1 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_148 = 0xa14;
        FUN_18057a4b0(uVar6,3,&UNK_1807c96c8,&UNK_1807c9640);
      }
      FUN_180582640(&uStack_78);
    }
    puVar8 = &uStack_78;
    if (7 < uStack_60) {
      puVar8 = (undefined2 *)CONCAT62(uStack_76,uStack_78);
    }
    lVar9 = _wfopen(puVar8,&UNK_1807c96fc);
    if (lVar9 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = GetLastError();
        uVar6 = FUN_18057a310();
        uStack_140 = CONCAT44(uStack_140._4_4_,uVar3);
        uStack_148 = 0xa27;
        FUN_18057a4b0(uVar6,4,&UNK_1807c9708,&UNK_1807c9640);
      }
      iStack_c8 = -0x1ffffdfd;
      uStack_c0 = 0xe0000203;
      func_0x0001807464e2(&uStack_c0,&UNK_18084e2c8);
    }
    while( true ) {
      uVar3 = fread(lVar5,1,0x40000,lVar9);
      iVar2 = ferror(lVar9);
      if (iVar2 != 0) break;
      iStack_c8 = FUN_180739850(*param_2,lVar5,uVar3);
      if (iStack_c8 != 0) {
        iVar2 = FUN_180581400();
        iStack_c8 = iVar2;
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_140 = CONCAT44(uStack_140._4_4_,iVar2);
          uStack_148 = 0xa3a;
          FUN_18057a4b0(uVar6,4,&UNK_1807c9768,&UNK_1807c9640);
        }
        goto code_r0x00018057d96e;
      }
      iVar2 = feof(lVar9);
      if (iVar2 != 0) goto code_r0x00018057d96e;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = GetLastError();
      uVar6 = FUN_18057a310();
      uStack_140 = CONCAT44(uStack_140._4_4_,uVar3);
      uStack_148 = 0xa31;
      FUN_18057a4b0(uVar6,4,&UNK_1807c9730,&UNK_1807c9640);
    }
    iStack_c8 = -0x1ffffdfc;
code_r0x00018057d96e:
    func_0x000180738c00(*param_2);
    if (lVar9 != 0) {
      fclose(lVar9);
    }
    if (7 < uStack_60) {
      __3_YAXPEAX_Z(CONCAT62(uStack_76,uStack_78));
    }
    if (lVar5 != 0) {
      ___V_YAXPEAX_Z(lVar5);
    }
    if (0xf < uStack_80) {
      __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
    }
  }
  else {
code_r0x00018057d4f8:
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (*(char *)(param_6 + lVar7) != '\0');
    if (lVar7 == 0) {
      puVar4 = &uStack_98;
      if (0xf < uStack_80) {
        puVar4 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
      }
      uStack_d8 = 1;
      uStack_e0 = 0x800;
      uStack_e8 = 0x24;
      uStack_f0 = 0;
      lStack_f8 = 0;
      uStack_100 = 0;
      uStack_108 = 8;
      uStack_110 = 0xfffffff1;
      uStack_118 = 0;
      uStack_120 = 0;
      uStack_128 = 8;
      uStack_130 = 0;
      uStack_138 = 0;
      uStack_140 = 0;
      uStack_148 = 0;
      iVar2 = FUN_1807392c0(*param_2,puVar4,auStack_58,0);
      iStack_c8 = iVar2;
      if (iVar2 == 0) goto code_r0x00018057d749;
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_140 = CONCAT44(uStack_140._4_4_,iVar2);
        uStack_148 = 0x9f8;
        FUN_18057a4b0(uVar6,4,&UNK_1807c9660,&UNK_1807c9640);
      }
      iStack_c8 = -0x1ffffdff;
      uStack_b4 = 0xe0000201;
      func_0x0001807464e2(&uStack_b4,&UNK_18084e2c8);
    }
    if (param_4 == (short *)0x0) {
      iStack_c8 = -0x1fffffff;
    }
    else {
      iStack_c8 = FUN_18057e220(param_4,lVar5,&uStack_c4);
      if (iStack_c8 == 0) {
        puVar4 = &uStack_98;
        if (0xf < uStack_80) {
          puVar4 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
        }
        uStack_d8 = 1;
        uStack_e0 = 0x800;
        uStack_e8 = 0x24;
        uStack_f0 = uStack_c4;
        lStack_f8 = param_6;
        uStack_100 = 0;
        uStack_108 = 8;
        uStack_110 = 0xfffffff1;
        uStack_118 = 0;
        uStack_120 = 0;
        uStack_128 = 8;
        uStack_130 = 0;
        uStack_138 = 0;
        uStack_140 = 0;
        uStack_148 = 0;
        iVar2 = FUN_1807392c0(*param_2,puVar4,auStack_58,0);
        iStack_c8 = iVar2;
        if (iVar2 != 0) {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 != '\0') {
            uVar6 = FUN_18057a310();
            uStack_140 = CONCAT44(uStack_140._4_4_,iVar2);
            uStack_148 = 0xa0a;
            FUN_18057a4b0(uVar6,4,&UNK_1807c9660,&UNK_1807c9640);
          }
          iStack_c8 = -0x1ffffdff;
          uStack_bc = 0xe0000201;
          func_0x0001807464e2(&uStack_bc,&UNK_18084e2c8);
        }
        goto code_r0x00018057d749;
      }
    }
    iVar2 = iStack_c8;
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_140 = CONCAT44(uStack_140._4_4_,iVar2);
      uStack_148 = 0xa02;
      FUN_18057a4b0(uVar6,4,&UNK_1807c9698,&UNK_1807c9640);
    }
    aiStack_b0[0] = iVar2;
    func_0x0001807464e2(aiStack_b0,&UNK_18084e2c8);
    if (0xf < uStack_80) {
      __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
    }
  }
code_r0x00018057da51:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_168);
  return;
}

