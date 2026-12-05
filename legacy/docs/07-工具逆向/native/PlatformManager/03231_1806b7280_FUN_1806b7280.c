
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b7280(undefined8 param_1,undefined8 param_2,undefined4 param_3,undefined8 *param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_178 [32];
  undefined8 *puStack_158;
  undefined4 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  char acStack_128 [256];
  ulonglong uStack_28;
  longlong lVar3;
  
  uStack_140 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  lVar2 = 0;
  uStack_148 = 0;
  uStack_138 = param_2;
  FUN_1806b71c0(param_2);
  uStack_148 = 1;
  FUN_180581e20(param_2,&UNK_1807c95b8,1);
  acStack_128[0] = '\0';
  func_0x000180746610(acStack_128 + 1,0,0xff);
  if (0xf < (ulonglong)param_4[3]) {
    param_4 = (undefined8 *)*param_4;
  }
  puStack_158 = param_4;
  _snprintf(acStack_128,0xff,&UNK_1807eda28,param_3);
  if (acStack_128[0] != '\0') {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (acStack_128[lVar1] != '\0');
  }
  FUN_180581e20(param_2,acStack_128,lVar2);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_178);
  return;
}

