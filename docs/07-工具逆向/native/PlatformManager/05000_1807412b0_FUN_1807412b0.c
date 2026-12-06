
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807412b0(int *param_1)

{
  char cVar1;
  int iVar2;
  longlong lVar3;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_44;
  undefined8 uStack_3c;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  byte abStack_20 [16];
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  if (*param_1 == 1) {
    iVar2 = 0;
    uStack_48 = 2;
    abStack_20[0] = 0x82;
    abStack_20[1] = 0xda;
    abStack_20[2] = 199;
    abStack_20[3] = 0x42;
    abStack_20[4] = 0x24;
    abStack_20[5] = 0x89;
    abStack_20[6] = 0x88;
    abStack_20[7] = 0xd7;
    uStack_3c = 0;
    uStack_44 = 0;
    abStack_20[8] = 0x34;
    abStack_20[9] = 0xfe;
    abStack_20[10] = 0xac;
    abStack_20[0xb] = 0x42;
    abStack_20[0xc] = 200;
    abStack_20[0xd] = 0xda;
    abStack_20[0xe] = 0x9a;
    abStack_20[0xf] = 0xb1;
    lVar3 = 0;
    do {
      cVar1 = (char)iVar2;
      iVar2 = iVar2 + 1;
      *(byte *)(lVar3 + 0x18085d210) = ((abStack_20[lVar3] ^ 0x11) - cVar1) + '!';
      lVar3 = lVar3 + 1;
    } while (iVar2 < 0x10);
    _uStack_34 = CONCAT44(uRam000000018085d214,uRam000000018085d210);
    _uStack_2c = CONCAT44(uRam000000018085d21c,uRam000000018085d218);
    iVar2 = FUN_180226000(&uStack_48);
    if (iVar2 == 0) {
      *param_1 = 0;
    }
    FUN_180740a70(param_1,iVar2);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

