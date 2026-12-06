
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057a4b0(longlong param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  code *pcVar1;
  uint uVar2;
  undefined8 uStackX_20;
  undefined1 auStack_498 [32];
  undefined8 uStack_478;
  undefined4 uStack_470;
  undefined4 uStack_46c;
  undefined8 uStack_468;
  undefined4 uStack_458;
  undefined4 uStack_454;
  undefined4 uStack_450;
  undefined4 uStack_44c;
  undefined8 uStack_448;
  undefined8 uStack_438;
  undefined1 auStack_428 [1022];
  undefined2 uStack_2a;
  ulonglong uStack_28;
  
  uStack_438 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_498;
  uStackX_20 = param_4;
  if ((*(longlong *)(param_1 + 8) != 0) && (*(int *)(*(longlong *)(param_1 + 8) + 0x40) <= param_2))
  {
    uVar2 = _vsnprintf(auStack_428,0x3fe,param_3,&uStackX_20);
    if (uVar2 < 0x3ff) {
      auStack_428[(int)uVar2] = 10;
      if (0x3ff < (ulonglong)(longlong)(int)(uVar2 + 1)) {
        FUN_180745e70();
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      auStack_428[(int)(uVar2 + 1)] = 0;
    }
    else {
      uStack_2a = 10;
    }
    uStack_478 = 0;
    uStack_470 = 0;
    uStack_468 = 0;
    uStack_458 = 0;
    uStack_454 = 0;
    uStack_450 = 0;
    uStack_44c = uStack_46c;
    uStack_448 = 0;
    FUN_180579fe0(*(undefined8 *)(param_1 + 8),&uStack_458,param_2,auStack_428);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_498);
  return;
}

