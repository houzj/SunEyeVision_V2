
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180649e60(longlong param_1)

{
  longlong lVar1;
  uint uVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined4 *puVar6;
  undefined2 *puVar7;
  undefined8 ***pppuVar8;
  longlong lVar9;
  undefined1 auStack_178 [32];
  undefined8 uStack_158;
  undefined2 uStack_150;
  undefined6 uStack_14e;
  undefined8 uStack_140;
  ulonglong uStack_138;
  undefined8 **appuStack_130 [3];
  ulonglong uStack_118;
  undefined1 auStack_110 [56];
  undefined1 auStack_d8 [32];
  undefined1 auStack_b8 [32];
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [32];
  ulonglong uStack_38;
  
  uStack_158 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  if (*(longlong *)(param_1 + 0x60) != 0) {
    fclose();
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  lVar9 = *(longlong *)(param_1 + 0x48);
  do {
    if (lVar9 == 0) {
code_r0x00018064a070:
      FUN_180640dd0(param_1 + 0x58);
      FUN_180745b60(uStack_38 ^ (ulonglong)auStack_178);
      return;
    }
    lVar1 = lVar9 + -1;
    FUN_18064ad80(appuStack_130,param_1 + 0x20,lVar1);
    pppuVar8 = appuStack_130;
    if (7 < uStack_118) {
      pppuVar8 = (undefined8 ***)appuStack_130[0];
    }
    uVar2 = GetFileAttributesW(pppuVar8);
    if ((uVar2 != 0xffffffff) && ((uVar2 & 0x10) == 0)) {
      FUN_18064ad80(&uStack_150,param_1 + 0x20,lVar9);
      puVar7 = &uStack_150;
      if (7 < uStack_138) {
        puVar7 = (undefined2 *)CONCAT62(uStack_14e,uStack_150);
      }
      _wremove(puVar7);
      puVar7 = &uStack_150;
      if (7 < uStack_138) {
        puVar7 = (undefined2 *)CONCAT62(uStack_14e,uStack_150);
      }
      pppuVar8 = appuStack_130;
      if (7 < uStack_118) {
        pppuVar8 = (undefined8 ***)appuStack_130[0];
      }
      iVar3 = _wrename(pppuVar8,puVar7);
      if (iVar3 != 0) {
        Sleep(100);
        puVar7 = &uStack_150;
        if (7 < uStack_138) {
          puVar7 = (undefined2 *)CONCAT62(uStack_14e,uStack_150);
        }
        _wremove(puVar7);
        puVar7 = &uStack_150;
        if (7 < uStack_138) {
          puVar7 = (undefined2 *)CONCAT62(uStack_14e,uStack_150);
        }
        pppuVar8 = appuStack_130;
        if (7 < uStack_118) {
          pppuVar8 = (undefined8 ***)appuStack_130[0];
        }
        iVar3 = _wrename(pppuVar8,puVar7);
        if (iVar3 != 0) {
          FUN_180640dd0(param_1 + 0x58);
          *(undefined8 *)(param_1 + 0x50) = 0;
          uVar4 = FUN_18063cf50(auStack_58,&uStack_150);
          uVar5 = FUN_18063cf50(auStack_d8,appuStack_130);
          uVar5 = FUN_180596dd0(auStack_78,&UNK_1807e4388,uVar5);
          uVar5 = FUN_180583260(auStack_b8,uVar5,&UNK_1807e4364);
          uVar4 = FUN_1805a1e80(auStack_98,uVar5,uVar4);
          puVar6 = (undefined4 *)_errno();
          FUN_18063ca70(auStack_110,uVar4,*puVar6);
          func_0x0001807464e2(auStack_110,&UNK_18084e428);
          goto code_r0x00018064a070;
        }
      }
      if (7 < uStack_138) {
        __3_YAXPEAX_Z(CONCAT62(uStack_14e,uStack_150));
      }
      uStack_138 = 7;
      uStack_140 = 0;
      uStack_150 = 0;
    }
    lVar9 = lVar1;
    if (7 < uStack_118) {
      __3_YAXPEAX_Z(appuStack_130[0]);
    }
  } while( true );
}

