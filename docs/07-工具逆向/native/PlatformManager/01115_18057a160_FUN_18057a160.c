
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057a160(longlong param_1,undefined8 param_2)

{
  code *pcVar1;
  longlong lVar2;
  undefined1 auStack_e8 [32];
  undefined8 uStack_c8;
  undefined8 uStack_b8;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  undefined4 uStack_a0;
  undefined4 uStack_9c;
  undefined4 uStack_98;
  undefined4 uStack_94;
  undefined4 uStack_90;
  undefined4 uStack_88;
  undefined4 uStack_84;
  undefined4 uStack_80;
  undefined4 uStack_7c;
  undefined4 uStack_78;
  undefined4 uStack_74;
  undefined4 uStack_70;
  undefined4 uStack_6c;
  undefined4 uStack_68;
  undefined1 auStack_58 [64];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  if (*(longlong *)(param_1 + 0x60) == 0) {
    uStack_b8 = _time64(0);
    _localtime64_s(&uStack_b0,&uStack_b8);
    uStack_88 = uStack_b0;
    uStack_84 = uStack_ac;
    uStack_80 = uStack_a8;
    uStack_7c = uStack_a4;
    uStack_78 = uStack_a0;
    uStack_74 = uStack_9c;
    uStack_70 = uStack_98;
    uStack_6c = uStack_94;
    uStack_68 = uStack_90;
    strftime(auStack_58,0x40,&UNK_1807c9280,&uStack_88);
    lVar2 = __iob_func();
    uStack_c8 = param_2;
    FUN_1805832b0(lVar2 + 0x60);
  }
  else {
    if (*(longlong **)(param_1 + 0x60) == (longlong *)0x0) {
      __Xbad_function_call_std__YAXXZ();
      pcVar1 = (code *)swi(3);
      (*pcVar1)();
      return;
    }
    (**(code **)(**(longlong **)(param_1 + 0x60) + 0x10))();
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_e8);
  return;
}

