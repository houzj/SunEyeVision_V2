
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805a5a20(undefined8 param_1,undefined4 param_2,undefined8 *param_3)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined8 *puStack_130;
  undefined8 uStack_128;
  char acStack_118 [256];
  ulonglong uStack_18;
  longlong lVar3;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  acStack_118[0] = '\0';
  func_0x000180746610(acStack_118 + 1,0,0xff);
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  uStack_138 = param_2;
  puStack_130 = param_3;
  _snprintf(acStack_118,0xff,&UNK_1807cd860,0x7fb);
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  lVar3 = -1;
  do {
    lVar2 = lVar3 + 1;
    lVar1 = lVar3 + 1;
    lVar3 = lVar2;
  } while (acStack_118[lVar1] != '\0');
  FUN_1806203a0(0x1808f6af0,acStack_118,lVar2,1);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_158);
  return;
}

