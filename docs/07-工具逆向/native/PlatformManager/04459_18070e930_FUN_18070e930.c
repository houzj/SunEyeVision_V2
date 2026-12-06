
void FUN_18070e930(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined4 uVar1;
  ulonglong uVar2;
  longlong lVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_18076dfe0,0x130e,param_3,param_4,0xfffffffffffffffe);
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      FUN_1806e6190(param_1 + 0x18,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x18));
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x20);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      *(undefined4 *)(param_1 + 0x20) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x24);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      *(undefined4 *)(param_1 + 0x24) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x38);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
      *(undefined4 *)(param_1 + 0x38) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 4 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
      FUN_1806e6190(param_1 + 0x28,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x28));
    }
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
      FUN_1806e6190(param_1 + 0x30,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x30));
    }
    if ((*(uint *)(param_2 + 0x10) >> 6 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
      FUN_1806e6190(param_1 + 0x40,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x40));
    }
    if ((*(uint *)(param_2 + 0x10) >> 7 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x3c);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x80;
      *(undefined4 *)(param_1 + 0x3c) = uVar1;
    }
  }
  if ((*(uint *)(param_2 + 0x10) & 0xff00) != 0) {
    if ((*(uint *)(param_2 + 0x10) >> 8 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x100;
      FUN_1806e6190(param_1 + 0x48,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x48));
    }
    if ((*(uint *)(param_2 + 0x10) >> 9 & 1) != 0) {
      lVar6 = *(longlong *)(param_2 + 0x50);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(lRam000000018085d120 + 0x50);
      }
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x200;
      if (*(longlong *)(param_1 + 0x50) == 0) {
        lVar3 = func_0x000180745d1e(0x58);
        uVar4 = 0;
        if (lVar3 != 0) {
          uVar4 = FUN_180706c10(lVar3);
        }
        *(undefined8 *)(param_1 + 0x50) = uVar4;
      }
      FUN_18070eb90(*(undefined8 *)(param_1 + 0x50),lVar6);
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar2 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar5 = FUN_180571530();
    }
    else {
      uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar5,uVar2 & 0xfffffffffffffffe);
  }
  return;
}

