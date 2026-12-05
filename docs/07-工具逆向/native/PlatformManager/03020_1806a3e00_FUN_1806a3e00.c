
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a3e00(longlong param_1,undefined4 param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined4 uStack_70;
  int iStack_68;
  undefined4 uStack_60;
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  char acStack_30 [32];
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    iStack_68 = *(int *)(param_1 + 8);
    uStack_70 = *(undefined4 *)(param_1 + -0x78);
    uStack_78 = 0x115;
    uStack_60 = param_2;
    FUN_18057a4b0(uVar4,2,&UNK_1807eb730,&UNK_1807eb700);
  }
  acStack_30[0] = '\0';
  acStack_30[1] = '\0';
  acStack_30[2] = '\0';
  acStack_30[3] = '\0';
  acStack_30[4] = '\0';
  acStack_30[5] = '\0';
  acStack_30[6] = '\0';
  acStack_30[7] = '\0';
  acStack_30[8] = '\0';
  acStack_30[9] = '\0';
  acStack_30[10] = '\0';
  acStack_30[0xb] = '\0';
  acStack_30[0xc] = '\0';
  acStack_30[0xd] = '\0';
  acStack_30[0xe] = '\0';
  acStack_30[0xf] = '\0';
  acStack_30[0x10] = '\0';
  acStack_30[0x11] = '\0';
  acStack_30[0x12] = '\0';
  acStack_30[0x13] = '\0';
  acStack_30[0x14] = '\0';
  acStack_30[0x15] = '\0';
  acStack_30[0x16] = '\0';
  acStack_30[0x17] = '\0';
  acStack_30[0x18] = '\0';
  acStack_30[0x19] = '\0';
  acStack_30[0x1a] = '\0';
  acStack_30[0x1b] = '\0';
  acStack_30[0x1c] = '\0';
  acStack_30[0x1d] = '\0';
  acStack_30[0x1e] = '\0';
  acStack_30[0x1f] = 0;
  _snprintf(acStack_30,0x1f,&UNK_1807c90b0,param_2);
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  if (acStack_30[0] != '\0') {
    lVar5 = -1;
    do {
      lVar1 = lVar5 + 1;
      lVar5 = lVar5 + 1;
    } while (acStack_30[lVar1] != '\0');
  }
  FUN_180577de0(&uStack_50,acStack_30);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar3 = FUN_1805e5c10(0x180879580,*(undefined4 *)(param_1 + -0x78),1,&uStack_50);
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
  }
  if (iVar3 == 0) {
    *(undefined4 *)(param_1 + 8) = param_2;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_78 = 0x120;
      uStack_70 = param_2;
      iStack_68 = iVar3;
      FUN_18057a4b0(uVar4,4,&UNK_1807eb6a8,&UNK_1807eb700);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

