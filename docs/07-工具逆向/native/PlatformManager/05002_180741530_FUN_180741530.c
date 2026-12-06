
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180741530(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uStackX_10;
  undefined8 uStackX_18;
  undefined8 uStackX_20;
  undefined1 auStack_238 [32];
  undefined1 auStack_218 [512];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_238;
  uStackX_10 = param_2;
  uStackX_18 = param_3;
  uStackX_20 = param_4;
  vsprintf_s(auStack_218,0x200,param_1,&uStackX_10);
  OutputDebugStringA(auStack_218);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_238);
  return;
}

