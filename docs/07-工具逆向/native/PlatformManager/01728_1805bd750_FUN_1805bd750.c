
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805bd750(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_38;
  char acStack_30 [32];
  ulonglong uStack_10;
  longlong lVar5;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    uStack_48 = 0x8bb;
    FUN_18057a4b0(uVar3,2,&UNK_1807d11d0,&UNK_1807d11a0);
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
  uStack_48 = *(undefined4 *)(param_1 + 0x78);
  _snprintf(acStack_30,0x1f,&UNK_1807cc7a0,0x805);
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  lVar5 = -1;
  do {
    lVar4 = lVar5 + 1;
    lVar1 = lVar5 + 1;
    lVar5 = lVar4;
  } while (acStack_30[lVar1] != '\0');
  FUN_1806203a0(0x1808f6af0,acStack_30,lVar4,1);
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    uStack_48 = 0x8bf;
    FUN_18057a4b0(uVar3,2,&UNK_1807d1280,&UNK_1807d11a0);
  }
  *(undefined1 *)(param_1 + 0x2b0) = 0;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

