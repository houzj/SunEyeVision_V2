
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f29d0(undefined8 *param_1,longlong *param_2)

{
  byte bVar1;
  byte *pbVar2;
  char cVar3;
  uint uVar4;
  longlong *plVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined1 *puVar9;
  int iVar10;
  ulonglong uVar11;
  undefined1 auStack_128 [32];
  undefined1 auStack_108 [8];
  byte *pbStack_100;
  int iStack_f8;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined1 *puStack_d8;
  undefined8 uStack_d0;
  undefined4 uStack_c8;
  undefined2 uStack_c4;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  undefined4 uStack_b4;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined1 auStack_98 [16];
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  ulonglong uStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  ulonglong uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  uVar11 = 0;
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  uVar7 = uVar11;
  uVar8 = uVar11;
code_r0x0001806f2a34:
  do {
    pbVar2 = (byte *)*param_1;
    uVar6 = uVar11;
    if (pbVar2 < (byte *)param_1[1]) {
      bVar1 = *pbVar2;
      uVar6 = (ulonglong)bVar1;
      if (0x7f < bVar1) goto code_r0x0001806f2a56;
      *(uint *)(param_1 + 4) = (uint)bVar1;
      *param_1 = pbVar2 + 1;
    }
    else {
code_r0x0001806f2a56:
      uVar4 = FUN_1806f7cc0(param_1,uVar6);
      uVar6 = (ulonglong)uVar4;
      *(uint *)(param_1 + 4) = uVar4;
    }
    iVar10 = (int)uVar6;
    if ((iVar10 == 0) || (iVar10 == 0xc)) goto code_r0x0001806f2d07;
    if (iVar10 == 0x10) {
      pbVar2 = (byte *)*param_1;
      uVar7 = uVar11;
      if ((pbVar2 < (byte *)param_1[1]) && (uVar7 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
        *param_1 = pbVar2 + 1;
      }
      else {
        uVar7 = FUN_1806f7de0(param_1,uVar7);
        if ((longlong)uVar7 < 0) goto code_r0x0001806f2d07;
      }
      uVar8 = (**(code **)(*plVar5 + 0x268))(plVar5,uVar7 & 0xffffffff);
      if (uStack_70 != 0) {
        puVar9 = &uStack_80;
        if (0xf < uStack_68) {
          puVar9 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
        }
        func_0x00018072abb0(auStack_108,puVar9,uStack_70 & 0xffffffff,0xffffffff);
        uStack_e8 = 0;
        uStack_e0 = 0;
        puStack_d8 = auStack_108;
        uStack_d0 = 0;
        uStack_c8 = 0;
        uStack_c4 = 0;
        uStack_c0 = 0x7fffffff;
        uStack_b8 = 0x4000000;
        uStack_b4 = 0x2000000;
        uStack_b0 = uRam0000000180852068;
        uStack_ac = uRam0000000180852068;
        uStack_a8 = 0;
        uStack_a0 = 0;
        FUN_1806f8580(&uStack_e8);
        cVar3 = FUN_1806f28e0(uVar7 & 0xffffffff,uVar8,param_2);
        if (cVar3 == '\0') {
          FUN_1806f7480(&uStack_e8);
          func_0x00018072ac30(auStack_108);
          goto code_r0x0001806f2d07;
        }
        uStack_70 = 0;
        puVar9 = &uStack_80;
        if (0xf < uStack_68) {
          puVar9 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
        }
        *puVar9 = 0;
        FUN_1806f7480(&uStack_e8);
        func_0x00018072ac30(auStack_108);
      }
      goto code_r0x0001806f2a34;
    }
    if (iVar10 == 0x1a) {
      if ((int)uVar7 == 0) {
        uStack_48 = 0xf;
        uStack_50 = 0;
        uStack_60 = (undefined1)uVar7;
        pbVar2 = (byte *)*param_1;
        uVar6 = uVar11;
        if ((pbVar2 < (byte *)param_1[1]) && (uVar6 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
          *param_1 = pbVar2 + 1;
code_r0x0001806f2ae4:
          uVar4 = (uint)uVar6;
          cVar3 = func_0x0001806f7bc0(param_1,&uStack_60,uVar6 & 0xffffffff);
          if (cVar3 != '\0') {
            func_0x00018072ac10(auStack_98,&uStack_80);
            FUN_1806f7400(auStack_108,auStack_98);
            pbVar2 = pbStack_100;
            if (iStack_f8 < 5) {
              FUN_1806f8c00(auStack_108,uVar6 & 0xffffffff);
            }
            else {
              while (0x7f < uVar4) {
                *pbVar2 = (byte)uVar6 | 0x80;
                uVar6 = uVar6 >> 7 & 0x1ffffff;
                pbVar2 = pbVar2 + 1;
                uVar4 = (uint)uVar6;
              }
              *pbVar2 = (byte)uVar6;
              iVar10 = ((int)pbVar2 + 1) - (int)pbStack_100;
              pbStack_100 = pbStack_100 + iVar10;
              iStack_f8 = iStack_f8 - iVar10;
            }
            puVar9 = &uStack_60;
            if (0xf < uStack_48) {
              puVar9 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
            }
            FUN_1806f8ae0(auStack_108,puVar9,uStack_50 & 0xffffffff);
            FUN_1806f7550(auStack_108);
            func_0x00018072ac50(auStack_98);
            if (0xf < uStack_48) {
              func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
            }
            goto code_r0x0001806f2a34;
          }
        }
        else {
          uVar6 = FUN_1806f7de0(param_1,uVar6);
          if (-1 < (longlong)uVar6) goto code_r0x0001806f2ae4;
        }
        if (0xf < uStack_48) {
          func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
        }
        goto code_r0x0001806f2d07;
      }
      cVar3 = FUN_1806f28e0(uVar7 & 0xffffffff,uVar8,param_2);
    }
    else {
      cVar3 = FUN_1806f41f0(param_1,uVar6,0);
    }
    if (cVar3 == '\0') {
code_r0x0001806f2d07:
      if (0xf < uStack_68) {
        func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
      }
      FUN_180745b60(uStack_40 ^ (ulonglong)auStack_128);
      return;
    }
  } while( true );
}

