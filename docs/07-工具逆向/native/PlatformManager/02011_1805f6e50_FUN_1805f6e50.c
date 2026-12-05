
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f6e50(undefined8 param_1,undefined4 param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined *puStack_130;
  undefined4 auStack_128 [2];
  undefined8 uStack_120;
  char acStack_118 [256];
  ulonglong uStack_18;
  longlong lVar6;
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  auStack_128[0] = 0;
  iVar3 = FUN_1806950d0(param_1,param_3,auStack_128);
  if (iVar3 == 0) {
    acStack_118[0] = '\0';
    func_0x000180746610(acStack_118 + 1,0,0xff);
    uStack_138 = auStack_128[0];
    _snprintf(acStack_118,0xff,&UNK_1807cc7a0,param_2);
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    lVar6 = -1;
    do {
      lVar5 = lVar6 + 1;
      lVar1 = lVar6 + 1;
      lVar6 = lVar5;
    } while (acStack_118[lVar1] != '\0');
    FUN_1806203a0(0x1808f6af0,acStack_118,lVar5,1);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_130 = &UNK_1807dbf18;
      uStack_138 = 0x259e;
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807dbee0);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_158);
  return;
}

