
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a2f50(void)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined4 uStack_60;
  undefined4 uStack_58;
  undefined8 uStack_54;
  undefined8 uStack_4c;
  undefined8 uStack_44;
  undefined8 uStack_3c;
  undefined8 uStack_34;
  undefined8 uStack_2c;
  undefined8 uStack_24;
  undefined4 uStack_1c;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_54 = 0;
  uStack_4c = 0;
  uStack_44 = 0;
  uStack_3c = 0;
  uStack_34 = 0;
  uStack_2c = 0;
  uStack_24 = 0;
  uStack_1c = 0;
  uStack_58 = 0x40;
  iVar2 = GlobalMemoryStatusEx(&uStack_58);
  if (iVar2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = GetLastError();
      uVar4 = FUN_18057a310();
      uStack_68 = 0x20;
      uStack_60 = uVar3;
      FUN_18057a4b0(uVar4,4,&UNK_1807eb368,&UNK_1807eb390);
    }
    FUN_180745b60(uStack_18 ^ (ulonglong)auStack_88);
    return;
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_88);
  return;
}

