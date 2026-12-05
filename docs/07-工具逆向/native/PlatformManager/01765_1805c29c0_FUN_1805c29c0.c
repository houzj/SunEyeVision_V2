
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c29c0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  longlong *plVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined *puStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_58 = 0x54;
      FUN_18057a4b0(uVar5,4,&UNK_1807d1a30,&UNK_1807d1a58);
    }
    FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
    return;
  }
  lVar6 = FUN_1806ac6c0(param_2,&UNK_1807d1a20);
  if (lVar6 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_58 = 0x5b;
      FUN_18057a4b0(uVar5,4,&UNK_1807d1b20,&UNK_1807d1a58);
    }
    FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
    return;
  }
  for (plVar1 = *(longlong **)(lVar6 + 0x28); plVar1 != (longlong *)0x0;
      plVar1 = (longlong *)plVar1[9]) {
    lVar6 = (**(code **)(*plVar1 + 0x30))(plVar1);
    if (lVar6 != 0) {
      lVar6 = (**(code **)(*plVar1 + 0x30))(plVar1);
      if (lVar6 != 0) {
        lVar2 = *(longlong *)(lVar6 + 0x88);
        goto joined_r0x0001805c2b21;
      }
      break;
    }
  }
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    uStack_58 = 99;
    FUN_18057a4b0(uVar5,4,&UNK_1807d1af0,&UNK_1807d1a58);
  }
DAT_1805c2b97:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  return;
joined_r0x0001805c2b21:
  if (lVar2 == lVar6 + 0x50) goto code_r0x0001805c2b4d;
  iVar4 = func_0x0001807466d6(*(longlong *)(lVar2 + 0x20) + 0x10,&UNK_1807d1ae0);
  if (iVar4 == 0) {
    if (*(longlong *)(lVar2 + 0x28) != -0x10) {
      uVar5 = FUN_1806ab400(auStack_48);
      FUN_1805814e0(param_3,uVar5);
      if (0xf < uStack_30) {
        __3_YAXPEAX_Z(auStack_48[0]);
      }
      goto DAT_1805c2b97;
    }
    goto code_r0x0001805c2b4d;
  }
  lVar2 = *(longlong *)(lVar2 + 0x38);
  goto joined_r0x0001805c2b21;
code_r0x0001805c2b4d:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    puStack_50 = &UNK_1807d1ae0;
    uStack_58 = 0x6a;
    FUN_18057a4b0(uVar5,4,&UNK_1807d1aa8,&UNK_1807d1a58);
  }
  goto DAT_1805c2b97;
}

