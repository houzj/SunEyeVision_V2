
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180084790(undefined8 param_1,undefined8 param_2)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_c8 [32];
  undefined1 *puStack_a8;
  undefined1 *puStack_a0;
  undefined1 *puStack_98;
  undefined1 *puStack_90;
  undefined1 *puStack_88;
  undefined1 *puStack_80;
  undefined1 *puStack_78;
  undefined1 *puStack_70;
  undefined1 *puStack_68;
  undefined1 auStack_58 [4];
  undefined1 auStack_54 [2];
  undefined1 auStack_52 [2];
  undefined1 uStack_50;
  undefined1 uStack_4f;
  undefined1 uStack_4e;
  undefined1 uStack_4d;
  undefined1 uStack_4c;
  undefined1 uStack_4b;
  undefined1 uStack_4a;
  undefined1 auStack_49 [9];
  undefined1 auStack_40 [40];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  lVar2 = func_0x0001807466d0(auStack_40,param_1,0x25);
  if (lVar2 == 0x24) {
    puStack_68 = auStack_49;
    puStack_70 = &uStack_4a;
    puStack_78 = &uStack_4b;
    puStack_80 = &uStack_4c;
    puStack_88 = &uStack_4d;
    puStack_90 = &uStack_4e;
    puStack_98 = &uStack_4f;
    puStack_a0 = &uStack_50;
    puStack_a8 = auStack_52;
    iVar1 = func_0x000180746088(auStack_40,&UNK_180778520,auStack_58,auStack_54);
    if (iVar1 == 0xb) {
      func_0x000180746604(param_2,auStack_58,0x10);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_c8);
  return;
}

