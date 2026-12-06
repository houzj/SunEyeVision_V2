
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180590e20(undefined4 param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined2 *puVar6;
  undefined1 *puVar7;
  longlong *plVar8;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined8 *puStack_80;
  undefined8 uStack_78;
  undefined2 uStack_70;
  undefined6 uStack_6e;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  ulonglong uStack_40;
  ulonglong uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  plVar8 = (longlong *)**(longlong **)(param_2 + 8);
  if (plVar8 != *(longlong **)(param_2 + 8)) {
    do {
      FUN_180581d00(&uStack_50,plVar8 + 4,0,0xffffffffffffffff);
      FUN_180581e20(&uStack_50,&UNK_1807cb50c);
      FUN_180581d00(&uStack_50,plVar8 + 8);
      param_1 = FUN_180581e20(&uStack_50,&UNK_1807c913c);
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar1 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
          cVar3 = *(char *)(*plVar1 + 0x19);
          plVar8 = plVar1;
          plVar1 = (longlong *)*plVar1;
          while (cVar3 == '\0') {
            cVar3 = *(char *)(*plVar1 + 0x19);
            plVar8 = plVar1;
            plVar1 = (longlong *)*plVar1;
          }
        }
        else {
          cVar3 = *(char *)(plVar8[1] + 0x19);
          plVar2 = (longlong *)plVar8[1];
          plVar1 = plVar8;
          while ((plVar8 = plVar2, cVar3 == '\0' && (plVar1 == (longlong *)plVar8[2]))) {
            cVar3 = *(char *)(plVar8[1] + 0x19);
            plVar2 = (longlong *)plVar8[1];
            plVar1 = plVar8;
          }
        }
      }
    } while (plVar8 != *(longlong **)(param_2 + 8));
  }
  uStack_58 = 7;
  uStack_60 = 0;
  uStack_70 = 0;
  iVar4 = FUN_180590bf0(param_1,&uStack_70);
  if (iVar4 == 0) {
    puVar7 = &uStack_50;
    if (0xf < uStack_38) {
      puVar7 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
    }
    puVar6 = &uStack_70;
    if (7 < uStack_58) {
      puVar6 = (undefined2 *)CONCAT62(uStack_6e,uStack_70);
    }
    cVar3 = FUN_18058e250(puVar6,puVar7,uStack_40 & 0xffffffff);
    if ((cVar3 == '\0') && (cVar3 = FUN_18057a5b0(4), cVar3 != '\0')) {
      puVar6 = &uStack_70;
      if (7 < uStack_58) {
        puVar6 = (undefined2 *)CONCAT62(uStack_6e,uStack_70);
      }
      puStack_80 = (undefined8 *)FUN_1806ab720(auStack_30,puVar6);
      if (0xf < (ulonglong)puStack_80[3]) {
        puStack_80 = (undefined8 *)*puStack_80;
      }
      uVar5 = FUN_18057a310();
      uStack_88 = 0x54;
      FUN_18057a4b0(uVar5,4,&UNK_1807cb538,&UNK_1807cb4e8);
      if (0xf < uStack_18) {
        __3_YAXPEAX_Z(auStack_30[0]);
      }
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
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
      uStack_88 = 0x4e;
      FUN_18057a4b0(0x180879360,4,&UNK_1807cb4b8,&UNK_1807cb4e8);
    }
  }
  if (7 < uStack_58) {
    __3_YAXPEAX_Z(CONCAT62(uStack_6e,uStack_70));
  }
  uStack_58 = 7;
  uStack_60 = 0;
  uStack_70 = 0;
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_a8);
  return;
}

