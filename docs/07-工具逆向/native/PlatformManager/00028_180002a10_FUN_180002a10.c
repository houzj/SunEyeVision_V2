
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180002a10(longlong param_1,int param_2)

{
  int iVar1;
  undefined1 *puVar2;
  ulonglong uVar3;
  undefined1 auStack_148 [32];
  undefined1 uStack_128;
  undefined1 auStack_127 [271];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  uStack_128 = 0;
  func_0x000180746610(auStack_127,0,0x103);
  if (((param_1 != 0) && (param_2 != 0)) && (iVar1 = FUN_18000296c(&uStack_128,0x104), iVar1 == 0))
  {
    puVar2 = (undefined1 *)func_0x0001807466b2(&uStack_128,0x5c);
    if (puVar2 != (undefined1 *)0x0) {
      *puVar2 = 0;
    }
    uVar3 = func_0x00018074668e(&uStack_128);
    if (uVar3 < (ulonglong)(longlong)param_2) {
      func_0x0001807466a6(param_1,&uStack_128);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_148);
  return;
}

