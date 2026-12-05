
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180722f10(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong *plVar1;
  ulonglong uVar2;
  bool bVar3;
  char cVar4;
  uint uVar5;
  longlong *plVar6;
  undefined1 *puVar7;
  undefined1 *puVar8;
  uint uVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  undefined1 auStack_c8 [32];
  uint uStack_a8;
  longlong lStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 *puStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  ulonglong uStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  ulonglong uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  uVar9 = 0;
  uStack_a8 = 0;
  plVar1 = (longlong *)(param_1 + 0x30);
  lStack_a0 = param_1;
  uStack_98 = param_2;
  puStack_88 = param_3;
  do {
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    FUN_180577de0(&uStack_60,&UNK_1807ec9f8,1);
    uVar12 = uStack_50;
    uVar9 = uVar9 | 1;
    puVar7 = &uStack_60;
    if (0xf < uStack_48) {
      puVar7 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
    }
    uVar2 = *(ulonglong *)(param_1 + 0x40);
    plVar6 = plVar1;
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      plVar6 = (longlong *)*plVar1;
    }
    uVar10 = uStack_50;
    if (uVar2 < uStack_50) {
      uVar10 = uVar2;
    }
    uStack_a8 = uVar9;
    if (uVar10 == 0) {
      uVar5 = 0;
    }
    else {
      uVar5 = func_0x00018074660a(plVar6,puVar7);
    }
    if (uVar5 == 0) {
      if (uVar2 < uVar12) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(uVar2 != uVar12);
      }
    }
    if (uVar5 == 0) {
      puVar7 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
      uVar12 = uStack_68;
code_r0x000180723093:
      bVar3 = false;
    }
    else {
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
      FUN_180577de0(&uStack_80,&UNK_1807657fc,1);
      uVar12 = uStack_68;
      uVar2 = uStack_70;
      uVar9 = 3;
      puVar7 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
      puVar8 = &uStack_80;
      if (0xf < uStack_68) {
        puVar8 = puVar7;
      }
      uVar10 = *(ulonglong *)(param_1 + 0x40);
      plVar6 = plVar1;
      if (0xf < *(ulonglong *)(param_1 + 0x48)) {
        plVar6 = (longlong *)*plVar1;
      }
      uVar11 = uStack_70;
      if (uVar10 < uStack_70) {
        uVar11 = uVar10;
      }
      if (uVar11 == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = func_0x00018074660a(plVar6,puVar8);
      }
      if (uVar5 == 0) {
        if (uVar10 < uVar2) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(uVar10 != uVar2);
        }
      }
      if (uVar5 == 0) goto code_r0x000180723093;
      bVar3 = true;
    }
    if ((uVar9 & 2) != 0) {
      uVar9 = uVar9 & 0xfffffffd;
      if (0xf < uVar12) {
        func_0x000180745cac(puVar7);
      }
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
    }
    if (((uVar9 & 1) != 0) && (uVar9 = uVar9 & 0xfffffffe, 0xf < uStack_48)) {
      func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
    }
    if (!bVar3) {
      cVar4 = FUN_1807201d0(lStack_a0,param_3);
      if (cVar4 != '\0') {
        if (0xf < (ulonglong)param_3[3]) {
          func_0x000180745cac(*param_3);
        }
        goto code_r0x000180723128;
      }
      goto code_r0x000180723117;
    }
    cVar4 = FUN_180720e10(lStack_a0,uStack_98);
    if (cVar4 == '\0') {
code_r0x000180723117:
      if (0xf < (ulonglong)param_3[3]) {
        func_0x000180745cac(*param_3);
      }
code_r0x000180723128:
      param_3[3] = 0xf;
      param_3[2] = 0;
      *(undefined1 *)param_3 = 0;
      FUN_180745b60(uStack_40 ^ (ulonglong)auStack_c8);
      return;
    }
  } while( true );
}

