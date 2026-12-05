
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180726990(longlong param_1)

{
  ulonglong uVar1;
  bool bVar2;
  char cVar3;
  uint uVar4;
  longlong lVar5;
  undefined1 *puVar6;
  undefined1 *puVar7;
  uint uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  undefined1 auStack_c8 [32];
  uint uStack_a8;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  ulonglong uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  ulonglong uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  uVar8 = 0;
  uStack_a8 = 0;
  uStack_40 = 0xf;
  uStack_48 = 0;
  uStack_58 = 0;
  cVar3 = FUN_180723160(param_1,&uStack_58);
  do {
    if (cVar3 == '\0') {
code_r0x000180726b9a:
      if (0xf < uStack_40) {
        func_0x000180745cac(CONCAT71(uStack_57,uStack_58));
      }
      FUN_180745b60(uStack_38 ^ (ulonglong)auStack_c8);
      return;
    }
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    FUN_180577de0(&uStack_78,&UNK_1807ec9f8,1);
    uVar11 = uStack_68;
    uVar8 = uVar8 | 1;
    puVar6 = &uStack_78;
    if (0xf < uStack_60) {
      puVar6 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
    }
    uVar1 = *(ulonglong *)(param_1 + 0x40);
    if (*(ulonglong *)(param_1 + 0x48) < 0x10) {
      lVar5 = param_1 + 0x30;
    }
    else {
      lVar5 = *(longlong *)(param_1 + 0x30);
    }
    uVar9 = uStack_68;
    if (uVar1 < uStack_68) {
      uVar9 = uVar1;
    }
    uStack_a8 = uVar8;
    if (uVar9 == 0) {
      uVar4 = 0;
    }
    else {
      uVar4 = func_0x00018074660a(lVar5,puVar6);
    }
    if (uVar4 == 0) {
      if (uVar1 < uVar11) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar1 != uVar11);
      }
    }
    if (uVar4 == 0) {
      puVar6 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
      uVar11 = uStack_80;
code_r0x000180726b27:
      bVar2 = false;
    }
    else {
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
      FUN_180577de0(&uStack_98,&UNK_1807657fc,1);
      uVar11 = uStack_80;
      uVar1 = uStack_88;
      uVar8 = 3;
      puVar6 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
      puVar7 = &uStack_98;
      if (0xf < uStack_80) {
        puVar7 = puVar6;
      }
      uVar9 = *(ulonglong *)(param_1 + 0x40);
      if (*(ulonglong *)(param_1 + 0x48) < 0x10) {
        lVar5 = param_1 + 0x30;
      }
      else {
        lVar5 = *(longlong *)(param_1 + 0x30);
      }
      uVar10 = uStack_88;
      if (uVar9 < uStack_88) {
        uVar10 = uVar9;
      }
      if (uVar10 == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = func_0x00018074660a(lVar5,puVar7);
      }
      if (uVar4 == 0) {
        if (uVar9 < uVar1) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar9 != uVar1);
        }
      }
      if (uVar4 == 0) goto code_r0x000180726b27;
      bVar2 = true;
    }
    if ((uVar8 & 2) != 0) {
      uVar8 = uVar8 & 0xfffffffd;
      if (0xf < uVar11) {
        func_0x000180745cac(puVar6);
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
    }
    if (((uVar8 & 1) != 0) && (uVar8 = uVar8 & 0xfffffffe, 0xf < uStack_60)) {
      func_0x000180745cac(CONCAT71(uStack_77,uStack_78));
    }
    if (!bVar2) {
      FUN_1807201d0(param_1,&uStack_58);
      goto code_r0x000180726b9a;
    }
    cVar3 = FUN_180726430();
  } while( true );
}

